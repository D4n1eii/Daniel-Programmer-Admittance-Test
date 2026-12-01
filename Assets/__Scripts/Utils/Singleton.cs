using Unity.VisualScripting;
using UnityEngine;


namespace NerdMonkeysPrototype.Utils
{
    public abstract class Singleton<T> : MonoBehaviour where T : Component
    {
        private const string NameSuffix = "-Singleton";
        private static T instance;

        public static T Instance
        {
            get
            {
                if (!instance)
                {
                    instance = Find();

                }
                return instance;
            }
        }



        protected virtual void Awake()
        {
            if (!instance)
            {
                instance = Find();
            }
            else
            {
                Debug.LogWarning($"Duplicated {typeof(T)} destroying.");
                Destroy(gameObject);
            }
        }



        private static T Find()
        {
            var singletonComponent = FindAnyObjectByType<T>();

            if (!singletonComponent)
            {
                GameObject singletonGameObject = new GameObject();

                singletonComponent = singletonGameObject.AddComponent<T>();

                DontDestroyOnLoad(singletonGameObject);
            }

            singletonComponent.gameObject.name = typeof(T).Name + NameSuffix;

            return singletonComponent;
        }
    }
}