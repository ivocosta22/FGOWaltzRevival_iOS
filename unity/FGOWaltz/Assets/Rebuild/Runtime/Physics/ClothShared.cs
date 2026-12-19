// Shared pieces of the free MagicaCloth replacement: parameter curves and colliders, read from the
// MagicaCloth components and data the original prefabs carry (stubs in Scripts/MagicaCloth).
using System.Collections.Generic;
using MagicaCloth;
using UnityEngine;

namespace Rebuild.Physics
{
    public static class ClothParamUtil
    {
        // BezierParam: start..end over depth 0..1, bent by curveValue (-1..1). Approximates
        // MagicaCloth's curve with a quadratic Bezier through (0.5, 0.5 + 0.5 * curve).
        public static float Eval(BezierParam p, float depth)
        {
            if (p == null) return 0f;
            if (!p.useEndValue) return p.startValue;
            float t = Mathf.Clamp01(depth);
            if (p.useCurveValue)
            {
                float c = 0.5f + 0.5f * Mathf.Clamp(p.curveValue, -1f, 1f);
                float u = 1f - t;
                t = 2f * u * t * c + t * t;
            }
            return Mathf.Lerp(p.startValue, p.endValue, t);
        }
    }

    // World-space snapshot of one collider, refreshed every frame.
    public struct ClothCollider
    {
        public enum Kind { Sphere, Capsule, Plane }
        public Kind kind;
        public Vector3 a, b;      // sphere centre / capsule start / plane point; capsule end / plane normal
        public float ra, rb;      // radius at a and b

        public static List<ClothCollider> Gather(IEnumerable<ColliderComponent> list, List<ClothCollider> into)
        {
            into.Clear();
            if (list == null) return into;
            foreach (var c in list)
            {
                if (c == null || !c.isActiveAndEnabled) continue;
                var t = c.transform;
                float s = Mathf.Max(Mathf.Abs(t.lossyScale.x), Mathf.Abs(t.lossyScale.y), Mathf.Abs(t.lossyScale.z));
                switch (c)
                {
                    case MagicaSphereCollider sp:
                        into.Add(new ClothCollider { kind = Kind.Sphere, a = t.position, ra = sp.radius * s });
                        break;
                    case MagicaCapsuleCollider cap:
                        var axis = cap.axis == MagicaCapsuleCollider.Axis.X ? t.right : cap.axis == MagicaCapsuleCollider.Axis.Y ? t.up : t.forward;
                        into.Add(new ClothCollider
                        {
                            kind = Kind.Capsule, a = t.position - axis * cap.length * s, b = t.position + axis * cap.length * s,
                            ra = cap.startRadius * s, rb = cap.endRadius * s,
                        });
                        break;
                    case MagicaPlaneCollider _:
                        into.Add(new ClothCollider { kind = Kind.Plane, a = t.position, b = t.up });
                        break;
                }
            }
            return into;
        }

        // Push p (radius r) out of the collider. Returns true if it moved.
        public bool Push(ref Vector3 p, float r)
        {
            switch (kind)
            {
                case Kind.Sphere:
                {
                    var d = p - a; float min = ra + r; float m = d.sqrMagnitude;
                    if (m >= min * min || m < 1e-12f) return false;
                    p = a + d / Mathf.Sqrt(m) * min; return true;
                }
                case Kind.Capsule:
                {
                    var ab = b - a; float len2 = ab.sqrMagnitude;
                    float t = len2 > 1e-12f ? Mathf.Clamp01(Vector3.Dot(p - a, ab) / len2) : 0f;
                    var c = a + ab * t; float min = Mathf.Lerp(ra, rb, t) + r;
                    var d = p - c; float m = d.sqrMagnitude;
                    if (m >= min * min || m < 1e-12f) return false;
                    p = c + d / Mathf.Sqrt(m) * min; return true;
                }
                default:
                {
                    float dist = Vector3.Dot(p - a, b);
                    if (dist >= r) return false;
                    p += b * (r - dist); return true;
                }
            }
        }
    }
}
