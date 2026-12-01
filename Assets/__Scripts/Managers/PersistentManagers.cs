using UnityEngine;

namespace NerdMonkeysPrototype.Managers
{
    public class NewMonoBehaviourScript : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}