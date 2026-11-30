using Checkers.Models;
using UnityEngine;

namespace Checkers.UI
{
    // Converts a board square (row, col) to a world position on the 3D board model.
    // Three anchor objects (centres of three corner squares) describe the board,
    // so it works however the model is rotated.
    public class BoardView : MonoBehaviour
    {
        [SerializeField] private Transform topLeft;     // square (row 0, col 0), a LIGHT square
        [SerializeField] private Transform topRight;    // square (row 0, col 7)
        [SerializeField] private Transform bottomLeft;  // square (row 7, col 0)

        // How far above the anchors a piece stands, so it rests ON the board and not inside it.
        [SerializeField] private float pieceLift = 0.02f;

        public Vector3 ToWorld(Position position)
        {
            float last = BoardModel.Size - 1;
            Vector3 colStep = FlatStep(topLeft.position, topRight.position, last);
            Vector3 rowStep = FlatStep(topLeft.position, bottomLeft.position, last);
            return topLeft.position + colStep * position.Col + rowStep * position.Row + Vector3.up * pieceLift;
        }

        // One step from a to b, ignoring height: the board is flat, so all squares share topLeft's height
        // even if the anchors were placed at slightly different heights.
        private static Vector3 FlatStep(Vector3 from, Vector3 to, float steps)
        {
            Vector3 step = (to - from) / steps;
            step.y = 0f;
            return step;
        }
    }
}
