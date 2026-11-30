using UnityEngine;

namespace Checkers.UI
{
    // One coloured disc lying on a square. Dumb view: put it somewhere, give it a colour.
    public class HighlightMarker : MonoBehaviour
    {
        [SerializeField] private Renderer markerRenderer;

        public void Show(Vector3 worldPosition, Color color)
        {
            transform.position = worldPosition;
            markerRenderer.material.color = color;
        }
    }
}
