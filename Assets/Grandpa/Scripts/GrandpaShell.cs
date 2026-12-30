using UnityEngine;

namespace GrandpaMod
{
    // One blast from Grandpa's shotgun, flying as a bright cluster you can watch coming.
    //
    // It is slow enough to see (16 m/s). To parry it you hold an item, and press PARRY when the blast is
    // close: the press opens a short window (0.3 s) in which an item in your hand knocks away any blast that
    // comes within 2.5 m of you. Pressing too early closes the window before the blast arrives, and the button
    // then rests for a moment, so it cannot be held down or tapped over and over. A parried blast breaks into
    // sparks. It is not sent back and it cannot hurt him: Grandpa has no health to lose.
    public class GrandpaShell : MonoBehaviour
    {
        public const float Speed = 16f;
        public const float ParryReach = 2.5f;    // how close to you it has to be
        const float HeadRadius = 0.3f;
        const float BodyRadius = 0.4f;
        const float BodyDrop = 0.55f;            // the body is hit this far under the eyes
        const float Life = 3.5f;

        GrandpaAI owner;
        Vector3 direction;
        float born;
        Transform[] pellets;

        public static GrandpaShell Fire(GrandpaAI owner, Vector3 from, Vector3 direction)
        {
            GameObject go = new GameObject("Grandpa Shot");
            go.transform.position = from;
            GrandpaShell s = go.AddComponent<GrandpaShell>();
            s.owner = owner;
            s.direction = direction.normalized;
            s.born = Time.time;
            s.Dress();
            return s;
        }

        // a hot core with a few pellets around it, and a short streak behind
        void Dress()
        {
            Material hot = Look.Flat(Look.Glow(32, new Color(1f, 0.75f, 0.3f, 1f)), new Color(1f, 0.85f, 0.5f, 1f), 3100);
            Material core = Look.Flat(Look.Circle(32, Color.white), new Color(1f, 0.95f, 0.8f, 1f), 3101);

            pellets = new Transform[7];
            for (int i = 0; i < pellets.Length; i++)
            {
                GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(transform, false);
                Vector2 around = i == 0 ? Vector2.zero : Random.insideUnitCircle.normalized * 0.16f;
                q.transform.localPosition = new Vector3(around.x, around.y, -Random.Range(0f, 0.25f));
                float size = i == 0 ? 0.3f : 0.1f;
                q.transform.localScale = new Vector3(size, size, 1f);
                Renderer r = q.GetComponent<Renderer>();
                r.sharedMaterial = i == 0 ? hot : core;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                pellets[i] = q.transform;
            }

            TrailRenderer trail = gameObject.AddComponent<TrailRenderer>();
            trail.time = 0.18f;
            trail.startWidth = 0.14f;
            trail.endWidth = 0f;
            trail.sharedMaterial = Look.Flat(null, new Color(1f, 0.6f, 0.2f, 0.7f), 3099);
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        void Update()
        {
            if (Time.time - born > Life || owner == null)
            {
                Destroy(gameObject);
                return;
            }

            // the pellets always face the camera
            Transform look = PlayerLink.Eye;
            for (int i = 0; look != null && i < pellets.Length; i++)
            {
                pellets[i].rotation = Quaternion.LookRotation(pellets[i].position - look.position);
            }

            Vector3 a = transform.position;
            Vector3 b = a + direction * Speed * Time.deltaTime;

            if (PlayerLink.Playing)
            {
                Vector3 head = PlayerLink.Head;
                if (Near(a, b, head) <= ParryReach && ParryButton.Window && PlayerLink.HoldsItem)
                {
                    Parried(a, b, head);
                    return;
                }
                if (Near(a, b, head) <= HeadRadius || Near(a, b, head + Vector3.down * BodyDrop) <= BodyRadius)
                {
                    Destroy(gameObject);
                    owner.PlayerShot();
                    return;
                }
            }

            if (HitsWorld(a, b))
            {
                GrandpaSparks.Burst(b, Vector3.up * 0.5f, 10, 2.5f);
                Destroy(gameObject);
                return;
            }
            transform.position = b;
        }

        // thrown aside as sparks, and not back along the way it came
        void Parried(Vector3 a, Vector3 b, Vector3 head)
        {
            Vector3 hit = Vector3.Lerp(a, head, 0.5f);
            GrandpaSparks.Burst(hit, -direction * 0.3f + Vector3.up, 26, 4f);
            Sounds.PlayAt(hit, Sounds.Ping);
            ParryButton.Landed();
            Destroy(gameObject);
        }

        // walls, doors and furniture stop it; the player's own body and Grandpa do not
        bool HitsWorld(Vector3 a, Vector3 b)
        {
            Vector3 step = b - a;
            float length = step.magnitude;
            if (length < 0.0001f)
            {
                return false;
            }
            RaycastHit[] hits = Physics.SphereCastAll(a, 0.08f, step / length, length, ~(1 << 2), QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                Transform t = hits[i].collider.transform;
                if (t.IsChildOf(owner.transform))
                {
                    continue;
                }
                if (PlayerLink.Root != null && t.IsChildOf(PlayerLink.Root))
                {
                    continue;
                }
                if (hits[i].distance <= 0f && hits[i].point == Vector3.zero)
                {
                    continue;   // started inside it
                }
                return true;
            }
            return false;
        }

        // distance from a point to the stretch from a to b
        static float Near(Vector3 a, Vector3 b, Vector3 p)
        {
            Vector3 ab = b - a;
            float len = ab.sqrMagnitude;
            float t = len > 0.000001f ? Mathf.Clamp01(Vector3.Dot(p - a, ab) / len) : 0f;
            return (a + ab * t - p).magnitude;
        }
    }
}
