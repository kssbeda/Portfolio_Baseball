using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    public static class BallisticsUtility
    {
        /// <summary>
        /// Estimates first landing on a flat field using gravity only.
        /// Used only for fielder assignment; the visible ball still uses Rigidbody.
        /// </summary>
        public static Vector3 PredictLanding(
            Vector3 origin,
            Vector3 velocity,
            float groundY,
            float gravityY = -9.81f)
        {
            float a = .5f * gravityY;
            float b = velocity.y;
            float c = origin.y - groundY;

            float discriminant = b * b - 4f * a * c;
            if (discriminant < 0f || Mathf.Abs(a) < .0001f)
                return origin;

            float sqrt = Mathf.Sqrt(discriminant);
            float t1 = (-b + sqrt) / (2f * a);
            float t2 = (-b - sqrt) / (2f * a);
            float time = Mathf.Max(t1, t2);

            if (time < 0f)
                time = Mathf.Min(t1, t2);

            if (time < 0f)
                return origin;

            Vector3 horizontal = new(velocity.x, 0f, velocity.z);
            Vector3 result = origin + horizontal * time;
            result.y = groundY;
            return result;
        }
    }
}
