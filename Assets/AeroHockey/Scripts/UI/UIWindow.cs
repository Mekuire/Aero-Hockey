using UnityEngine;

namespace AeroHockey.UI
{
    public abstract class UIWindow : MonoBehaviour, IUIWindow, IInitializableWindow, IUIObject
    {
        public GameObject GameObject => gameObject;

        public abstract void Initialize();

        public virtual void Show()
        {
            GameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            GameObject.SetActive(false);
        }

        protected abstract void OnDestroy();
    }
}
