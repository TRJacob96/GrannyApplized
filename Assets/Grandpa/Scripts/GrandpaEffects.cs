using UnityEngine;

namespace GrandpaMod
{
    // a handful of little lights that fly out and fall
    public class GrandpaSparks : MonoBehaviour
    {
        struct Spark
        {
            public Transform t;
            public Vector3 velocity;
        }

        Spark[] sparks;
        float born;
        float life = 0.8f;

        public static void Burst(Vector3 at, Vector3 bias, int count, float speed)
        {
            GameObject go = new GameObject("Sparks");
            go.transform.position = at;
            GrandpaSparks s = go.AddComponent<GrandpaSparks>();
            Material m = Look.Flat(Look.Circle(16, Color.white), new Color(1f, 0.8f, 0.4f, 1f), 3100);
            s.sparks = new Spark[count];
            s.born = Time.time;
            for (int i = 0; i < count; i++)
            {
                GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(go.transform, false);
                q.transform.localScale = Vector3.one * Random.Range(0.025f, 0.05f);
                Renderer r = q.GetComponent<Renderer>();
                r.sharedMaterial = m;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                s.sparks[i].t = q.transform;
                s.sparks[i].velocity = (Random.onUnitSphere + bias) * Random.Range(0.4f, 1f) * speed;
            }
        }

        void Update()
        {
            float age = Time.time - born;
            if (age > life)
            {
                Destroy(gameObject);
                return;
            }
            Transform look = PlayerLink.Eye;
            for (int i = 0; i < sparks.Length; i++)
            {
                sparks[i].velocity += Vector3.down * 9f * Time.deltaTime;
                sparks[i].t.position += sparks[i].velocity * Time.deltaTime;
                if (look != null)
                {
                    sparks[i].t.rotation = Quaternion.LookRotation(sparks[i].t.position - look.position);
                }
                sparks[i].t.localScale *= 1f - 1.2f * Time.deltaTime;
            }
        }
    }

    // sounds made in code, so that no audio file has to go with it
    public static class Sounds
    {
        static AudioClip boom, click, ping;

        public static AudioClip Boom { get { return boom != null ? boom : (boom = MakeBoom()); } }
        public static AudioClip Click { get { return click != null ? click : (click = MakeClick()); } }
        public static AudioClip Ping { get { return ping != null ? ping : (ping = MakePing()); } }

        public static void Play(AudioSource source, AudioClip clip)
        {
            if (source != null && clip != null)
            {
                source.PlayOneShot(clip, 1f);
            }
        }

        public static void PlayAt(Vector3 at, AudioClip clip)
        {
            if (clip != null)
            {
                AudioSource.PlayClipAtPoint(clip, at, 1f);
            }
        }

        const int Rate = 22050;

        static AudioClip Make(string name, float[] data)
        {
            AudioClip c = AudioClip.Create(name, data.Length, 1, Rate, false);
            c.SetData(data, 0);
            return c;
        }

        static AudioClip MakeBoom()
        {
            float[] d = new float[(int)(Rate * 1.1f)];
            System.Random rng = new System.Random(11);
            float low = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                low += (noise - low) * 0.22f;
                float thump = Mathf.Sin(2f * Mathf.PI * (85f - 40f * t) * t);
                d[i] = Mathf.Clamp((low * 1.2f + thump * 0.9f) * Mathf.Exp(-t * 6f), -1f, 1f);
            }
            return Make("grandpa boom", d);
        }

        static AudioClip MakeClick()
        {
            float[] d = new float[(int)(Rate * 0.08f)];
            System.Random rng = new System.Random(5);
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                d[i] = (float)(rng.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 70f) * 0.7f;
            }
            return Make("grandpa click", d);
        }

        static AudioClip MakePing()
        {
            float[] d = new float[(int)(Rate * 0.5f)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float tone = Mathf.Sin(2f * Mathf.PI * 1250f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 1900f * t);
                d[i] = tone * 0.35f * Mathf.Exp(-t * 9f);
            }
            return Make("grandpa ping", d);
        }
    }
}
