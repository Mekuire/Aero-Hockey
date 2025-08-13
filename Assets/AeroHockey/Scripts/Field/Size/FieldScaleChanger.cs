using UnityEngine;

namespace AeroHockey.Field
{
    public class FieldScaleChanger : MonoBehaviour
    {
        [SerializeField] private Transform[] _stretchObjects;
        [SerializeField] private Transform[] _displaceObjects;

        public void ChangeScale(float xScale, float yScale)
        {
            if (Mathf.Approximately(yScale, 1f)) return;

            foreach (Transform stretchObject in _stretchObjects)
            {
                Vector3 newScale = stretchObject.localScale;
                newScale.y *= yScale;
                stretchObject.localScale = newScale;
            }

            foreach (Transform displaceObject in _displaceObjects)
            {
                Vector3 newPosition = displaceObject.localPosition;
                newPosition.y *= yScale;
                displaceObject.localPosition = newPosition;
            }
        }
    }
}
