using System;
using UnityEngine;
using PortfolioBaseball.Presentation;

namespace PortfolioBaseball.Gameplay
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class Baseball : MonoBehaviour
    {
        [SerializeField] private Rigidbody body;
        private BaseballHitTrail _hitTrail;

        public Rigidbody Body => body;

        public void Initialize(Rigidbody rigidbody)
        {
            body = rigidbody;
            EnsureTrail();
        }
        public event Action<Baseball, Collision> CollisionEntered;

        private void Reset()
        {
            body = GetComponent<Rigidbody>();
            EnsureTrail();
        }

        private void Awake()
        {
            EnsureTrail();
        }

        private void OnCollisionEnter(Collision collision) =>
            CollisionEntered?.Invoke(this, collision);

        public void PrepareForPitch()
        {
            _hitTrail?.StopTrail();

            if (body == null)
                body = GetComponent<Rigidbody>();

            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            body.useGravity = false;
            body.isKinematic = true;
        }

        public void PrepareForBattedContact(
            Vector3 contactPosition)
        {
            if (body == null)
                body = GetComponent<Rigidbody>();

            _hitTrail?.StopTrail();

            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            body.useGravity = false;
            body.isKinematic = true;

            // Rigidbody.position is authoritative once physics takes over.
            body.position = contactPosition;
            transform.position = contactPosition;

            Physics.SyncTransforms();
        }

        public void Launch(Vector3 velocity, Vector3 angularVelocity)
        {
            body.isKinematic = false;
            body.useGravity = true;
            body.linearVelocity = velocity;
            body.angularVelocity = angularVelocity;
        }

        public void PlayBattedBallTrail(
            ContactQuality quality)
        {
            EnsureTrail();
            _hitTrail?.Play(quality);
        }

        private void EnsureTrail()
        {
            if (_hitTrail == null)
            {
                _hitTrail =
                    GetComponent<BaseballHitTrail>();

                if (_hitTrail == null)
                {
                    _hitTrail =
                        gameObject.AddComponent<
                            BaseballHitTrail>();
                }
            }
        }

        public void Stop()
        {
            _hitTrail?.StopTrail();

            if (body == null)
                body = GetComponent<Rigidbody>();

            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            body.useGravity = false;
            body.isKinematic = true;
        }
    }
}
