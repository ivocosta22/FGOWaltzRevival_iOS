// A skill effect on the dancer: Dress.Scenes.Dance.Effects.PasvSkillEffectController with its parts
// (PasvSkillEffectParticle / Light / Trail), from the ISIL and the prefabs (Dance/Effects/Ef1007..Ef1013):
//   - The prefab names the parts: particles, trails, lights, the renderers that fade when it ends
//     (destroyAlphaChangeTargetRenderers) and followTargets (a FollowTarget + its particle + a bone
//     name: Ef1010's step sparks ride the toes). It goes on the bone the skill data names
//     (PasvEffectSetting.AttachTargetName: Hand_L, Chest, IndexFingerEnd_R...).
//   - Show: the parts play (particles Play, lights and trails on), the followers' particles play.
//   - Stop (Hide): the parts stop emitting, the followers stop; over destroyTime the fade renderers'
//     material alpha and the lights' range go to 0 (LateUpdate), then the effect is gone.
// The particles simulate in world space, so what they emit stays in the scene as the dancer moves.
// The original instantiates the effect unparented (at the stage origin, unrotated) and each frame copies
// the bone's pose to the listed parts only (PasvSkillEffectBase.LateUpdate: position + their local
// offset, rotation × their local rotation); the rest of the prefab stays put. Rebuild: the effect is
// parented to its bone; one without such parts (Ef1010: only toe followers) stays on the floor under the
// dancer, unrotated, so its crystals fly along +Z (towards the camera) as in the original.
using System.Collections.Generic;
using Rebuild.Data;
using UnityEngine;

namespace Rebuild.Dance
{
    public class SkillEffect : MonoBehaviour
    {
        ParticleSystem[] particles;
        TrailRenderer[] trails;
        Light[] lights;
        float[] lightRanges;
        readonly List<Material> fadeMaterials = new List<Material>();
        readonly List<Color> fadeColors = new List<Color>();
        readonly List<int> fadeProps = new List<int>();
        struct Follow { public Transform t; public ParticleSystem ps; public string bone; public Vector3 offset; public Transform target; }
        Follow[] follows = new Follow[0];
        float destroyTime = 1f, timer;
        bool shown, fading;
        string attach;
        public bool destroyWhenHidden = true;
        public bool Shown => shown;

        static readonly int ColorId = Shader.PropertyToID("_Color"), TintId = Shader.PropertyToID("_TintColor");

        /// The effect on the dancer's bone (null when the bone or the prefab is missing). It starts hidden.
        public static SkillEffect Spawn(GameObject prefab, Transform dancer, string attachTarget)
        {
            if (!prefab || !dancer) return null;
            var bone = FindBone(dancer, attachTarget);
            if (!bone) { Debug.LogWarning($"[SkillEffect] {prefab.name}: no bone {attachTarget}"); return null; }
            var go = Instantiate(prefab, bone, false);
            DancePostProcess.MarkDancer(go);
            var e = go.AddComponent<SkillEffect>();
            e.attach = attachTarget;
            e.Read(go, dancer);
            return e;
        }

        void Read(GameObject go, Transform dancer)
        {
            // everything off first: Ef1010's particles play on awake
            foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true)) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var c = go.GetComponent<Dress.Scenes.Dance.Effects.PasvSkillEffectController>();
            if (c)
            {
                c.enabled = false;
                particles = GameData.Field<ParticleSystem[]>(c, "particles");
                trails = GameData.Field<TrailRenderer[]>(c, "trails");
                lights = GameData.Field<Light[]>(c, "lights");
                destroyTime = Mathf.Max(0.01f, GameData.Field<float>(c, "destroyTime"));
                var fade = GameData.Field<Renderer[]>(c, "destroyAlphaChangeTargetRenderers");
                if (fade != null)
                    foreach (var r in fade)
                    {
                        if (!r) continue;
                        foreach (var m in r.materials)
                        {
                            int id = m.HasProperty(TintId) ? TintId : m.HasProperty(ColorId) ? ColorId : -1;
                            if (id < 0) continue;
                            fadeMaterials.Add(m); fadeColors.Add(m.GetColor(id)); fadeProps.Add(id);
                        }
                    }
                var list = GameData.Field<System.Collections.IList>(c, "followTargets");
                var fl = new List<Follow>();
                if (list != null)
                    foreach (var item in list)
                    {
                        var ft = GameData.Field<UnityStandardAssets.Utility.FollowTarget>(item, "Follow");
                        if (!ft) continue;
                        ft.enabled = false;
                        fl.Add(new Follow
                        {
                            t = ft.transform, ps = GameData.Field<ParticleSystem>(item, "Particle"),
                            bone = GameData.Field<string>(item, "TargetName"), offset = ft.offset,
                        });
                    }
                follows = fl.ToArray();
            }
            else particles = go.GetComponentsInChildren<ParticleSystem>(true);
            particles ??= new ParticleSystem[0];
            trails ??= new TrailRenderer[0];
            lights ??= new Light[0];
            free = c && particles.Length == 0 && trails.Length == 0 && lights.Length == 0;
            lightRanges = System.Array.ConvertAll(lights, l => l ? l.range : 0f);
            foreach (var t in trails) if (t) { t.emitting = false; t.Clear(); }
            foreach (var l in lights) if (l) l.enabled = false;
            // Ef1010 (the Step skill's sparks): its emitters at the toes bounce their particles off two
            // collision planes, children of the root (particles_Collision_Start at 0.05, _Hit at 0.01),
            // which are floor heights; on the Chest they were at chest height and tilted with it, so the
            // sparks died as they were born. They are held level at the floor (FloorY).
            var fl2 = new List<(Transform t, float y)>();
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith("particles_Collision")) fl2.Add((t, t.localPosition.y));
            floorPlanes = fl2.ToArray();
            ReadStepProbes();
            Retarget(dancer);
        }

        // Ef1010's foot strikes. Each toe's Start_Emitter casts a probe (a particle going 10 cm straight
        // down, 13 a second, in the toe's space) that collides with the Start plane (5 cm); the collision
        // leaves a Hit_Emitter particle there, which then rides the toe; when the foot lands and it reaches
        // the Hit plane (1 cm), its collision bursts partsA_start: the red crystals that fly up in front
        // of the dancer (with their birth and death sparkles). In this Unity a probe that starts below the
        // plane (the toe already on the floor) collides at once and its Hit particle sits above the toe,
        // so the crystals never came. The chain is replayed here with probes born above the plane only.
        class StepProbe
        {
            public Transform toe; public ParticleSystem burst;
            public float planeS, planeH, rate, speed, life, hitLife, acc, prevH = float.NaN;
            public int count;
            public readonly List<float> probes = new List<float>();
            public readonly List<Vector2> hits = new List<Vector2>(); // x: offset from the toe, y: age
        }
        StepProbe[] stepProbes = new StepProbe[0];

        void ReadStepProbes()
        {
            float PlaneY(ParticleSystem ps)
            {
                var t = ps.collision.GetPlane(0);
                foreach (var (pt, y) in floorPlanes) if (pt == t) return y;
                return float.NaN;
            }
            ParticleSystem CollisionSub(ParticleSystem ps)
            {
                if (!ps.collision.enabled || !ps.subEmitters.enabled) return null;
                var sub = ps.subEmitters;
                for (int i = 0; i < sub.subEmittersCount; i++)
                    if (sub.GetSubEmitterType(i) == ParticleSystemSubEmitterType.Collision && sub.GetSubEmitterSystem(i))
                        return sub.GetSubEmitterSystem(i);
                return null;
            }
            var list = new List<StepProbe>();
            foreach (var f in follows)
            {
                if (!f.t) continue;
                foreach (var start in f.t.GetComponentsInChildren<ParticleSystem>(true))
                {
                    var hit = CollisionSub(start);
                    var burst = hit ? CollisionSub(hit) : null;
                    if (!burst) continue;
                    float planeStart = PlaneY(start), planeHit = PlaneY(hit);
                    if (float.IsNaN(planeStart) || float.IsNaN(planeHit)) continue;
                    int count = 0;
                    var bem = burst.emission;
                    for (int i = 0; i < bem.burstCount; i++)
                    {
                        var b = bem.GetBurst(i);
                        count += Mathf.RoundToInt(b.count.constant) * Mathf.Max(1, b.cycleCount);
                    }
                    list.Add(new StepProbe
                    {
                        toe = start.transform, burst = burst, planeS = planeStart, planeH = planeHit,
                        rate = start.emission.rateOverTime.constant, speed = start.main.startSpeed.constant,
                        life = start.main.startLifetime.constant, hitLife = hit.main.startLifetime.constant,
                        count = Mathf.Max(1, count),
                    });
                    var em = start.emission; em.enabled = false; // the replay below stands in for the chain
                    var hs = hit.subEmitters; hs.enabled = false;
                }
            }
            stepProbes = list.ToArray();
        }

        void UpdateStepProbes(float dt)
        {
            foreach (var p in stepProbes)
            {
                if (!p.toe || !p.burst) continue;
                float h = p.toe.position.y - FloorY;
                if (float.IsNaN(p.prevH)) p.prevH = h;
                if (shown)
                    for (p.acc += p.rate * dt; p.acc >= 1; p.acc -= 1) p.probes.Add(0);
                for (int i = p.probes.Count - 1; i >= 0; i--)
                {
                    float a0 = p.probes[i], a1 = Mathf.Min(a0 + dt, p.life);
                    float tip0 = p.prevH - a0 * p.speed, tip1 = h - a1 * p.speed;
                    if (tip0 > p.planeS && tip1 <= p.planeS) { p.hits.Add(new Vector2(p.planeS - h, 0)); p.probes.RemoveAt(i); }
                    else if (a0 + dt >= p.life) p.probes.RemoveAt(i);
                    else p.probes[i] = a0 + dt;
                }
                for (int i = p.hits.Count - 1; i >= 0; i--)
                {
                    var hp = p.hits[i]; hp.y += dt;
                    if (hp.y > p.hitLife) { p.hits.RemoveAt(i); continue; }
                    if (h + hp.x <= p.planeH)
                    {
                        var pos = p.toe.position; pos.y = FloorY + p.planeH;
                        p.burst.Emit(new ParticleSystem.EmitParams { position = pos, applyShapeToPosition = true }, p.count);
                        p.hits.RemoveAt(i); continue;
                    }
                    p.hits[i] = hp;
                }
                p.prevH = h;
            }
        }

        bool free;
        void PlaceFree()
        {
            if (!free || !dancerRoot) return;
            var p = dancerRoot.position; p.y = FloorY;
            transform.SetPositionAndRotation(p, Quaternion.identity);
        }

        (Transform t, float y)[] floorPlanes = new (Transform, float)[0];
        Transform dancerRoot;
        /// The stage floor's height (the dancer stands shoeOffset above it): Ef1010's collision planes are
        /// floor heights.
        public static float FloorY;

        /// The dancer changed (a Trick): the effect moves to the same bones of the new one.
        public void Retarget(Transform dancer)
        {
            if (!dancer) return;
            dancerRoot = dancer;
            var parent = free ? dancer : FindBone(dancer, attach);
            if (parent && transform.parent != parent) transform.SetParent(parent, false);
            PlaceFree();
            for (int i = 0; i < follows.Length; i++) follows[i].target = FindBone(dancer, follows[i].bone);
        }

        public void Show()
        {
            if (!this) return;
            shown = true; fading = false; timer = 0;
            SetAlpha(1);
            for (int i = 0; i < lights.Length; i++) if (lights[i]) { lights[i].range = lightRanges[i]; lights[i].enabled = true; }
            foreach (var p in particles) if (p) p.Play(true);
            foreach (var t in trails) if (t) { t.enabled = true; t.emitting = true; }
            foreach (var f in follows) if (f.ps) f.ps.Play(true);
        }

        public void Hide()
        {
            if (!this || !shown) return;
            shown = false; fading = true; timer = 0;
            foreach (var p in particles) if (p) p.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            foreach (var t in trails) if (t) t.emitting = false;
            foreach (var f in follows) if (f.ps) f.ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        /// PasvSkillEffectController.Pause / Resume (the Master Skill holds the passive skills).
        public void Pause(bool on)
        {
            if (!this) return;
            foreach (var p in GetComponentsInChildren<ParticleSystem>(true))
                if (on) { if (p.isPlaying) p.Pause(true); }
                else if (p.isPaused) p.Play(true);
        }

        void SetAlpha(float a)
        {
            for (int i = 0; i < fadeMaterials.Count; i++)
            {
                if (!fadeMaterials[i]) continue;
                var c = fadeColors[i]; c.a *= a;
                fadeMaterials[i].SetColor(fadeProps[i], c);
            }
        }

        void LateUpdate()
        {
            PlaceFree();
            foreach (var f in follows) if (f.t && f.target) f.t.position = f.target.position + f.offset; // FollowTarget
            if (dancerRoot)
                foreach (var (t, y) in floorPlanes)
                    if (t)
                    {
                        var p = t.position; p.y = FloorY + y;
                        t.SetPositionAndRotation(p, Quaternion.identity);
                    }
            if (shown || fading) UpdateStepProbes(Time.deltaTime);
            if (!fading) return;
            timer += Time.deltaTime;
            float a = 1f - Mathf.Clamp01(timer / destroyTime);
            SetAlpha(a);
            for (int i = 0; i < lights.Length; i++) if (lights[i]) lights[i].range = lightRanges[i] * a;
            if (timer < destroyTime) return;
            fading = false;
            foreach (var l in lights) if (l) l.enabled = false;
            if (destroyWhenHidden) Destroy(gameObject);
        }

        static Transform FindBone(Transform root, string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (root.name == name) return root;
            foreach (Transform c in root) { var r = FindBone(c, name); if (r) return r; }
            return null;
        }

        /// The effects a skill's settings name (PasvEffectSetting: AddressableName + AttachTargetName).
        public static List<SkillEffect> SpawnAll(Dress.PasvSkill.PasvSkillSetting.PasvEffectSetting[] settings, Transform dancer)
        {
            var list = new List<SkillEffect>();
            var cat = ContentCatalog.I;
            if (settings == null || !cat || !dancer) return list;
            foreach (var s in settings)
            {
                if (s == null) continue;
                var e = Spawn(cat.DanceEffect(s.AddressableName), dancer, s.AttachTargetName);
                if (e) list.Add(e);
            }
            return list;
        }
    }
}
