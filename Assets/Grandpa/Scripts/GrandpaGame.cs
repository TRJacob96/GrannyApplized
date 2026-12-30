using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityStandardAssets.Characters.FirstPerson;

namespace GrandpaMod
{
    // Everything Grandpa needs to know about the game's own player, in one place.
    public static class PlayerLink
    {
        static FirstPersonController_Egen controller;
        static handObjectMoves holder;

        public static Transform Eye
        {
            get { return Camera.main != null ? Camera.main.transform : null; }
        }

        public static Vector3 Head
        {
            get { return Eye != null ? Eye.position : Vector3.zero; }
        }

        public static Transform Root
        {
            get { return Controller() != null ? controller.transform : null; }
        }

        // the player is walking around: not in a cut scene, a menu or a game over
        public static bool Playing
        {
            get
            {
                FirstPersonController_Egen c = Controller();
                if (c == null || !c.gameObject.activeInHierarchy || Eye == null)
                {
                    return false;
                }
                return Time.timeScale > 0.5f && !c.menuEnabled;
            }
        }

        // something is in the hand: one of the game's hand models (not the drop point) is switched on
        public static bool HoldsItem
        {
            get
            {
                if (holder == null)
                {
                    holder = Object.FindObjectOfType<handObjectMoves>();
                    if (holder == null)
                    {
                        return false;
                    }
                }
                Transform drop = holder.transform.Find("DropPoint");
                for (int i = 0; i < holder.transform.childCount; i++)
                {
                    Transform c = holder.transform.GetChild(i);
                    if (c != drop && c.gameObject.activeSelf)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        static FirstPersonController_Egen Controller()
        {
            if (controller == null)
            {
                controller = Object.FindObjectOfType<FirstPersonController_Egen>();
            }
            return controller;
        }

        public static void Forget()
        {
            controller = null;
            holder = null;
        }
    }

    // Tiny drawing helpers, so that no art has to go with the scripts.
    public static class Look
    {
        public static Material Flat(Texture2D tex, Color tint, int queue)
        {
            Material m = new Material(Shader.Find("Sprites/Default"));
            m.mainTexture = tex;
            m.color = tint;
            m.renderQueue = queue;
            return m;
        }

        public static Texture2D Circle(int size, Color color)
        {
            return Soft(size, color, 0.9f, 0.08f);
        }

        public static Texture2D Glow(int size, Color color)
        {
            return Soft(size, color, 0f, 1f);
        }

        // a disc that is solid out to "solid" (0..1 of the radius) and fades out over "fade"
        static Texture2D Soft(int size, Color color, float solid, float fade)
        {
            Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f;
                    float dy = (y + 0.5f) / size * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((1f - d) / Mathf.Max(0.001f, fade));
                    if (d < solid)
                    {
                        a = 1f;
                    }
                    Color c = color;
                    c.a = color.a * a * (solid > 0f ? 1f : a);
                    px[y * size + x] = c;
                }
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }
    }

    // Who hunts you, chosen on the main menu: Granny, Grandpa or both.
    public static class Chase
    {
        public const int OnlyGranny = 0;
        public const int OnlyGrandpa = 1;
        public const int Both = 2;
        public static readonly string[] Names = { "Granny", "Grandpa", "Both" };
        const string Key = "Grandpa.Chasers";

        public static int Mode
        {
            get { return Mathf.Clamp(PlayerPrefs.GetInt(Key, Both), 0, Names.Length - 1); }
            set { PlayerPrefs.SetInt(Key, value); PlayerPrefs.Save(); }
        }
    }

    // Starts the parts that go with each scene.
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            SceneManager.sceneLoaded += OnLoaded;
            OnLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        static void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single)
            {
                return;
            }
            PlayerLink.Forget();
            if (scene.name == "Menu")
            {
                new GameObject("Grandpa Menu").AddComponent<MenuChoice>();
            }
            else if (scene.name == "Scene")
            {
                new GameObject("Grandpa Chasers").AddComponent<Chasers>();
                new GameObject("Grandpa Parry").AddComponent<ParryButton>();
            }
        }
    }

    // The three buttons on the main menu.
    public class MenuChoice : MonoBehaviour
    {
        void OnGUI()
        {
            float s = Mathf.Max(1f, Screen.height / 480f);
            float w = 110f * s, h = 36f * s, gap = 8f * s;
            float total = w * 3 + gap * 2;
            float x = (Screen.width - total) * 0.5f;
            float y = Screen.height - h - 14f * s;

            GUI.skin.label.fontSize = Mathf.RoundToInt(14f * s);
            GUI.skin.button.fontSize = Mathf.RoundToInt(15f * s);
            GUI.Label(new Rect(x, y - 24f * s, total, 24f * s), "Who chases you");
            for (int i = 0; i < Chase.Names.Length; i++)
            {
                bool on = Chase.Mode == i;
                GUI.backgroundColor = on ? new Color(0.35f, 0.9f, 0.45f) : Color.white;
                if (GUI.Button(new Rect(x + i * (w + gap), y, w, h), Chase.Names[i]))
                {
                    Chase.Mode = i;
                }
            }
            GUI.backgroundColor = Color.white;
        }
    }

    // Puts Grandpa in the house, and keeps Granny away when only he was chosen.
    public class Chasers : MonoBehaviour
    {
        const float FirstDelay = 25f;
        const float MinSpawnDistance = 16f;

        GrandpaAI grandpa;
        EnemyAIGranny granny;
        float playingSince = -1f;
        float nextCheck;
        bool gaveUp;

        void Update()
        {
            int mode = Chase.Mode;
            if (mode == Chase.OnlyGrandpa)
            {
                KeepGrannyAway();
            }
            if (mode == Chase.OnlyGranny || gaveUp || grandpa != null || !PlayerLink.Playing)
            {
                return;
            }
            if (playingSince < 0f)
            {
                playingSince = Time.time;
            }
            if (Time.time - playingSince < FirstDelay)
            {
                return;
            }
            Vector3 at;
            if (!FindSpawnPoint(PlayerLink.Head, out at))
            {
                Debug.LogWarning("Grandpa: no place on the nav mesh to start from");
                gaveUp = true;
                return;
            }
            GameObject go = new GameObject("Grandpa");
            go.transform.position = at;
            grandpa = go.AddComponent<GrandpaAI>();
            grandpa.Setup(FindGranny());
        }

        EnemyAIGranny FindGranny()
        {
            if (granny == null)
            {
                foreach (EnemyAIGranny g in Resources.FindObjectsOfTypeAll<EnemyAIGranny>())
                {
                    if (g.gameObject.scene.IsValid())
                    {
                        granny = g;
                        break;
                    }
                }
            }
            return granny;
        }

        // the game switches her on at the start of a night and at other moments, so look now and then
        void KeepGrannyAway()
        {
            if (Time.time < nextCheck)
            {
                return;
            }
            nextCheck = Time.time + 0.5f;
            EnemyAIGranny g = FindGranny();
            if (g != null && g.gameObject.activeSelf)
            {
                g.gameObject.SetActive(false);
            }
        }

        // somewhere walkable, a good way from the player and connected to where the player is
        static bool FindSpawnPoint(Vector3 player, out Vector3 point)
        {
            point = Vector3.zero;
            NavMeshTriangulation mesh = NavMesh.CalculateTriangulation();
            if (mesh.vertices == null || mesh.vertices.Length == 0)
            {
                return false;
            }
            NavMeshHit onMesh;
            bool playerOnMesh = NavMesh.SamplePosition(player, out onMesh, 5f, NavMesh.AllAreas);
            NavMeshPath path = new NavMeshPath();
            for (int i = 0; i < 80; i++)
            {
                Vector3 v = mesh.vertices[Random.Range(0, mesh.vertices.Length)];
                NavMeshHit hit;
                if (!NavMesh.SamplePosition(v, out hit, 1.5f, NavMesh.AllAreas))
                {
                    continue;
                }
                float away = Vector3.Distance(hit.position, player);
                if (away < MinSpawnDistance || away > 80f)
                {
                    continue;
                }
                if (playerOnMesh && (!NavMesh.CalculatePath(hit.position, onMesh.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete))
                {
                    continue;
                }
                point = hit.position;
                return true;
            }
            return false;
        }
    }
}
