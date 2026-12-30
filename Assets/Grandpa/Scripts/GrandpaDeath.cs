using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrandpaMod
{
    // The PARRY button. It shows while something is in your hand (and a night is running), and a press opens a
    // short window in which the item knocks away a blast that gets close. After a press it rests for a moment.
    public class ParryButton : MonoBehaviour
    {
        const float OpenFor = 0.3f;
        const float Rest = 0.9f;

        static float openUntil;
        static float readyAt;
        static float landedAt = -10f;

        public static bool Window { get { return Time.time <= openUntil; } }

        public static void Landed()
        {
            landedAt = Time.time;
        }

        Texture2D white;

        void Update()
        {
            bool tapped = Input.GetKeyDown(KeyCode.F);
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began && Area().Contains(new Vector2(t.position.x, Screen.height - t.position.y)))
                {
                    tapped = true;
                }
            }
            if (tapped && PlayerLink.Playing && PlayerLink.HoldsItem && Time.time >= readyAt)
            {
                openUntil = Time.time + OpenFor;
                readyAt = Time.time + Rest;
            }
        }

        // lower right of the screen, above where the thumb rests
        static Rect Area()
        {
            float s = Mathf.Max(1f, Screen.height / 480f);
            float size = 90f * s;
            return new Rect(Screen.width - size - 150f * s, Screen.height - size - 110f * s, size, size);
        }

        void OnGUI()
        {
            if (!PlayerLink.Playing || !PlayerLink.HoldsItem || Chase.Mode == Chase.OnlyGranny)
            {
                return;
            }
            if (white == null)
            {
                white = Texture2D.whiteTexture;
            }
            Rect r = Area();
            bool open = Window;
            bool resting = Time.time < readyAt && !open;
            Color c = open ? new Color(1f, 0.9f, 0.3f, 0.9f) : (resting ? new Color(0.4f, 0.4f, 0.45f, 0.5f) : new Color(0.15f, 0.2f, 0.35f, 0.7f));
            GUI.color = c;
            GUI.DrawTexture(r, white);
            GUI.color = Color.white;
            GUI.skin.label.alignment = TextAnchor.MiddleCenter;
            GUI.skin.label.fontSize = Mathf.RoundToInt(r.height * 0.22f);
            GUI.Label(r, Time.time - landedAt < 0.8f ? "PARRY!" : "PARRY");
            GUI.skin.label.alignment = TextAnchor.UpperLeft;
        }
    }

    // A blast reached you: a red flash, then black, and back to the main menu.
    public class GrandpaDeath : MonoBehaviour
    {
        static bool running;
        float born;

        public static void Begin()
        {
            if (running)
            {
                return;
            }
            running = true;
            Sounds.PlayAt(PlayerLink.Head, Sounds.Boom);
            GameObject go = new GameObject("Grandpa Shot Screen");
            DontDestroyOnLoad(go);
            GrandpaDeath d = go.AddComponent<GrandpaDeath>();
            d.born = Time.unscaledTime;
        }

        void OnGUI()
        {
            float t = Time.unscaledTime - born;
            Color c = t < 0.15f
                ? new Color(0.85f, 0f, 0f, 0.8f)
                : Color.Lerp(new Color(0.85f, 0f, 0f, 0.8f), Color.black, Mathf.Clamp01((t - 0.15f) / 1.2f));
            GUI.depth = -1000;
            GUI.color = c;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            if (t > 1.6f)
            {
                GUI.skin.label.alignment = TextAnchor.MiddleCenter;
                GUI.skin.label.fontSize = Mathf.RoundToInt(Screen.height * 0.08f);
                GUI.Label(new Rect(0f, 0f, Screen.width, Screen.height), "Grandpa got you");
            }
        }

        void Update()
        {
            if (Time.unscaledTime - born > 3.8f)
            {
                running = false;
                Time.timeScale = 1f;
                Destroy(gameObject);
                SceneManager.LoadScene("Menu");
            }
        }
    }
}
