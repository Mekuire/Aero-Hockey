using UnityEngine;

namespace AeroHockey.Field
{
    public class FieldSizeHandler
    {
        private readonly FieldScaleChanger _fieldScaleChanger;
        private readonly float _baseScreenWidth;
        private readonly float _baseScreenHeight;

        public FieldSizeHandler(FieldScaleChanger fieldScaleChanger, float baseScreenWidth, float baseScreenHeight)
        {
            _fieldScaleChanger = fieldScaleChanger;
            _baseScreenWidth = baseScreenWidth;
            _baseScreenHeight = baseScreenHeight;
        }

        public void InitializeScale()
        {
            float baseYAspect = _baseScreenHeight / _baseScreenWidth;
            float currentAspect = (float)Screen.height  / Screen.width;
            float yScaleFactor = currentAspect / baseYAspect;

            _fieldScaleChanger.ChangeScale(1 ,yScaleFactor);
        }
    }
}
