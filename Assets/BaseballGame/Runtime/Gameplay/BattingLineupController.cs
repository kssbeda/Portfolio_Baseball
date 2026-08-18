using System;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public sealed class BattingLineupController : MonoBehaviour
    {
        public const int LineupSize = 9;

        [Serializable]
        public readonly struct BatterSlot
        {
            public readonly int Order;
            public readonly bool IsLeftHanded;

            public BatterSlot(int order, bool isLeftHanded)
            {
                Order = order;
                IsLeftHanded = isLeftHanded;
            }
        }

        private readonly BatterSlot[] _lineup =
            new BatterSlot[LineupSize];

        private GameObject _visualRoot;
        private Transform _batterBox;
        private Transform _bat;
        private Vector3 _batLeftLocalPosition;
        private Vector3 _batRightLocalPosition;
        private Quaternion _batLeftLocalRotation;
        private Quaternion _batRightLocalRotation;

        private Vector3 _leftHandedPosition;
        private Vector3 _rightHandedPosition;
        private Quaternion _leftHandedRotation;
        private Quaternion _rightHandedRotation;

        private int _currentIndex;

        public int CurrentOrder => _currentIndex + 1;
        public bool CurrentIsLeftHanded =>
            _lineup[_currentIndex].IsLeftHanded;

        public event Action<bool, int> BatterChanged;

        public bool IsLeftHandedAtOrder(int order)
        {
            int index = Mathf.Clamp(order - 1, 0, LineupSize - 1);
            return _lineup[index].IsLeftHanded;
        }

        public void Configure(
            GameObject visualRoot,
            Transform batterBox,
            Transform bat,
            Vector3 leftHandedPosition,
            Vector3 rightHandedPosition,
            Quaternion leftHandedRotation,
            Quaternion rightHandedRotation)
        {
            _visualRoot = visualRoot;
            _batterBox = batterBox;
            _bat = bat;

            if (_bat != null)
            {
                // BuildBlockPlayer creates the initial bat on the left side.
                // Treat that as the left-handed visual pose and mirror it for
                // right-handed hitters.
                _batLeftLocalPosition =
                    new Vector3(
                        -.72f,
                        1.65f,
                        .08f);

                _batRightLocalPosition =
                    new Vector3(
                        .72f,
                        1.65f,
                        .08f);

                _batLeftLocalRotation =
                    Quaternion.Euler(
                        0f,
                        0f,
                        28f);

                _batRightLocalRotation =
                    Quaternion.Euler(
                        0f,
                        0f,
                        -28f);
            }

            _leftHandedPosition = leftHandedPosition;
            _rightHandedPosition = rightHandedPosition;
            _leftHandedRotation = leftHandedRotation;
            _rightHandedRotation = rightHandedRotation;

            // Build a varied nine-player lineup, then shuffle it.
            // Each game's batting order is random while still guaranteeing
            // that both left- and right-handed hitters appear.
            bool[] handedness =
            {
                true, true, true, true,
                false, false, false, false, false
            };

            for (int i = handedness.Length - 1; i > 0; i--)
            {
                int swapIndex =
                    UnityEngine.Random.Range(0, i + 1);

                bool temp = handedness[i];
                handedness[i] = handedness[swapIndex];
                handedness[swapIndex] = temp;
            }

            for (int i = 0; i < LineupSize; i++)
            {
                _lineup[i] =
                    new BatterSlot(
                        i + 1,
                        handedness[i]);
            }

            _currentIndex = 0;
            ApplyCurrentBatter();
        }

        public void Advance()
        {
            _currentIndex =
                (_currentIndex + 1) % LineupSize;

            ApplyCurrentBatter();
        }

        public void RefreshCurrent()
        {
            ApplyCurrentBatter();
        }

        private void ApplyCurrentBatter()
        {
            if (_visualRoot == null)
                return;

            bool leftHanded = CurrentIsLeftHanded;

            Vector3 position =
                leftHanded
                    ? _leftHandedPosition
                    : _rightHandedPosition;

            Quaternion rotation =
                leftHanded
                    ? _leftHandedRotation
                    : _rightHandedRotation;

            _visualRoot.transform.SetPositionAndRotation(
                position,
                rotation);

            if (_batterBox != null)
            {
                _batterBox.SetPositionAndRotation(
                    position,
                    rotation);
            }

            if (_bat != null)
            {
                _bat.gameObject.SetActive(true);

                _bat.localPosition =
                    leftHanded
                        ? _batLeftLocalPosition
                        : _batRightLocalPosition;

                _bat.localRotation =
                    leftHanded
                        ? _batLeftLocalRotation
                        : _batRightLocalRotation;
            }

            BatterChanged?.Invoke(
                leftHanded,
                CurrentOrder);
        }
    }
}
