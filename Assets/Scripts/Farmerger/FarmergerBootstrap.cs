using UnityEngine;

namespace Farmerger
{
    /// <summary>
    /// Creates the gameplay root at runtime so we can keep scene edits minimal.
    /// </summary>
    public sealed class FarmergerBootstrap : MonoBehaviour
    {
        private static FarmergerBootstrap _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrap()
        {
            if (_instance != null)
            {
                return;
            }

            FarmergerBootstrap existing = FindFirstObjectByType<FarmergerBootstrap>();
            if (existing != null)
            {
                _instance = existing;
                return;
            }

            GameObject root = new GameObject(nameof(FarmergerBootstrap));
            _instance = root.AddComponent<FarmergerBootstrap>();
            DontDestroyOnLoad(root);
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (FindFirstObjectByType<FarmergerGame>() != null)
            {
                return;
            }

            GameObject gameRoot = new GameObject(nameof(FarmergerGame));
            gameRoot.transform.SetParent(transform);
            gameRoot.AddComponent<FarmergerGame>();
        }
    }
}
