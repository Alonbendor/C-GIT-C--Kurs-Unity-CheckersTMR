using Checkers.Models;
using UnityEngine;

namespace Checkers.UI
{
    // Dumb view of one piece: it only knows how to look and where to stand.
    public class PieceView : MonoBehaviour
    {
        [SerializeField] private Renderer pieceRenderer;
        [SerializeField] private GameObject crown;   // a small disc on top, shown only for kings
        [SerializeField] private Color whiteColor = new Color(0.95f, 0.95f, 0.95f);
        [SerializeField] private Color blackColor = new Color(0.12f, 0.12f, 0.12f);

        public void Show(PlayerColor color, Vector3 worldPosition)
        {
            LeanTween.cancel(gameObject);   // a pooled view must not keep an old tween
            transform.position = worldPosition;
            pieceRenderer.material.color = color == PlayerColor.White ? whiteColor : blackColor;
        }

        public void SetKing(bool isKing)
        {
            crown.SetActive(isKing);
        }

        // Instant move, no animation (used until the animator takes over).
        public void MoveTo(Vector3 worldPosition)
        {
            transform.position = worldPosition;
        }
    }
}
