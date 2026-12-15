// -----------------------------------------------------------------------------
// File: Assets/RocketSim/Scripts/Core/Physics/FinAerodynamicsModel.cs
// Purpose: Calculates approximate lift and drag from one grid fin using its
// position, deflection, air-relative velocity, density, and area.
// -----------------------------------------------------------------------------

using UnityEngine;

namespace RocketSim
{
    /// <summary>
    /// Approximates each grid fin as a planar lifting surface: thin-airfoil lift
    /// (2π·sin α) with a linear fade after the stall angle, plus a quadratic drag
    /// rise. Real grid fins have higher drag and no sharp stall, so this is a
    /// control-authority approximation, not a grid-fin aerodynamic model.
    /// </summary>
    internal static class FinAerodynamicsModel
    {
        /// <summary>Effective angle of attack (rad, about 23°) where lift starts to fade.</summary>
        const float StallStartRad = 0.4f;

        /// <summary>Angle range (rad, about 17°) over which lift fades from full to zero.</summary>
        const float StallFadeWidthRad = 0.3f;

        /// <summary>Fin drag coefficient at zero angle of attack.</summary>
        const float ZeroLiftDragCoefficient = 0.05f;

        /// <summary>Drag rise with angle of attack, multiplied by sin²α.</summary>
        const float DragRiseCoefficient = 1.8f;

        /// <summary>
        /// Calculates the world-space lift and drag force for one grid fin from local deflection, air density, and air-relative velocity.
        /// </summary>
        public static Vector3 CalculateForce(
            Transform rocketTransform,
            Transform finTransform,
            float finAngleDeg,
            float rho,
            Vector3 effVelWorld,
            float finArea,
            float liftScale)
        {
            // Build a frame for this fin: radial points away from the body and
            // tangent points around it. Steering force acts mainly along tangent.
            Vector3 radialWorld = Vector3.ProjectOnPlane(finTransform.position - rocketTransform.position, rocketTransform.up);
            if (radialWorld.sqrMagnitude < 0.000001f)
            {
                radialWorld = Vector3.ProjectOnPlane(finTransform.right, rocketTransform.up);
            }
            radialWorld = radialWorld.normalized;

            Vector3 tangentWorld = Vector3.Cross(rocketTransform.up, radialWorld).normalized;

            float vSpine = Vector3.Dot(effVelWorld, rocketTransform.up);
            float vTangent = Vector3.Dot(effVelWorld, tangentWorld);

            float deflectionRad = finAngleDeg * Mathf.Deg2Rad;
            float sideslipRad = Mathf.Abs(vSpine) > 0.5f ? Mathf.Atan2(vTangent, Mathf.Abs(vSpine)) : 0f;
            float effectiveAoARad = deflectionRad + sideslipRad;

            float qFin = 0.5f * rho * vSpine * Mathf.Abs(vSpine);

            // Lift rises with angle at first, then fades after roughly 23 degrees
            // to approximate stall instead of allowing unlimited steering force.
            float clRaw = 2f * Mathf.PI * Mathf.Sin(effectiveAoARad);
            float stallFade = Mathf.Clamp01(1f - (Mathf.Abs(effectiveAoARad) - StallStartRad) / StallFadeWidthRad);
            float cl = liftScale * clRaw * stallFade;

            Vector3 liftDir = Mathf.Sign(qFin) * tangentWorld;
            Vector3 liftForce = liftDir * (Mathf.Abs(qFin) * finArea * cl);

            float cdInduced = ZeroLiftDragCoefficient + DragRiseCoefficient * Mathf.Sin(effectiveAoARad) * Mathf.Sin(effectiveAoARad);
            float dragMag = Mathf.Abs(qFin) * finArea * cdInduced;
            Vector3 dragForce = -rocketTransform.up * (Mathf.Sign(vSpine) * dragMag);

            return liftForce + dragForce;
        }
    }
}
