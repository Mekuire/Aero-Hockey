using System;
using UnityEngine;

namespace AeroHockey.UI
{
    public interface IFieldChangePanel
    {
        public void Initialize();

        public void SetFieldImage(Sprite sprite);
        public void SetPuckImage(Sprite sprite);
        public void SetBatsImages(Sprite firstBat, Sprite secondBat);

        public event Action OnChangeFieldLeftButtonPressed;
        public event Action OnChangeFieldRightButtonPressed;
    }
}
