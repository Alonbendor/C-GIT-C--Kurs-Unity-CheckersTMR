using System.Collections.Generic;
using Checkers.Models;
using UnityEngine;

namespace Checkers.UI
{
    // Two piles beside the board, one per player. A pile holds the pieces that player captured.
    // It only knows where the next piece goes: the pieces are stacked one on top of the other.
    public class CapturedPileView : MonoBehaviour
    {
        [SerializeField] private Transform whitePile;   // where the pieces White captured are stacked
        [SerializeField] private Transform blackPile;   // where the pieces Black captured are stacked
        [SerializeField] private float pieceThickness = 0.03f;   // height of one piece in the stack

        private readonly Dictionary<PlayerColor, int> _counts = new Dictionary<PlayerColor, int>
        {
            [PlayerColor.White] = 0,
            [PlayerColor.Black] = 0
        };

        // Reserves the next free spot on the captor's pile and returns its world position.
        public Vector3 NextSlot(PlayerColor captor)
        {
            Transform pile = captor == PlayerColor.White ? whitePile : blackPile;
            Vector3 slot = pile.position + Vector3.up * (pieceThickness * _counts[captor]);
            _counts[captor]++;
            return slot;
        }
    }
}
