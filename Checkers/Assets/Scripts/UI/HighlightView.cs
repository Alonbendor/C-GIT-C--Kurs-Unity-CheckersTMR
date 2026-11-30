using System.Collections.Generic;
using Checkers.Models;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;

namespace Checkers.UI
{
    public enum HighlightKind
    {
        Movable,   // a piece that is allowed to move (or must capture)
        Selected,  // the piece the player picked
        Target     // a square the selected piece can go to
    }

    // Lights up squares. It does not decide WHICH squares: the presenter tells it.
    public class HighlightView : MonoBehaviour
    {
        [SerializeField] private HighlightMarker markerPrefab;
        [SerializeField] private Color movableColor = new Color(0.2f, 0.8f, 0.3f);
        [SerializeField] private Color selectedColor = new Color(1f, 0.85f, 0.1f);
        [SerializeField] private Color targetColor = new Color(0.2f, 0.5f, 1f);
        [SerializeField] private float markerHeightOffset = -0.015f;

        private BoardView _board;
        private ObjectPool<HighlightMarker> _pool;
        private Dictionary<HighlightKind, Color> _colors;
        private readonly List<HighlightMarker> _active = new List<HighlightMarker>();

        [Inject]
        public void Construct(BoardView board)
        {
            _board = board;
        }

        private void Awake()
        {
            _colors = new Dictionary<HighlightKind, Color>
            {
                { HighlightKind.Movable, movableColor },
                { HighlightKind.Selected, selectedColor },
                { HighlightKind.Target, targetColor }
            };

            _pool = new ObjectPool<HighlightMarker>(
                () => Instantiate(markerPrefab, transform),
                marker => marker.gameObject.SetActive(true),
                marker => marker.gameObject.SetActive(false));
        }

        public void Show(IEnumerable<Position> squares, HighlightKind kind)
        {
            foreach (Position square in squares)
            {
                HighlightMarker marker = _pool.Get();
                Vector3 position = _board.ToWorld(square) + Vector3.up * markerHeightOffset;
                marker.Show(position, _colors[kind]);
                _active.Add(marker);
            }
        }

        public void Clear()
        {
            foreach (HighlightMarker marker in _active)
            {
                _pool.Release(marker);
            }
            _active.Clear();
        }
    }
}
