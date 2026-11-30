using Checkers.Models;
using UnityEngine;

namespace Checkers.UI
{
    // Converts between board squares (row, col) and the 3D board model, in both directions.
    // Three anchor objects (centres of three corner squares) describe the board,
    // so it works however the model is rotated.
    public class BoardView : MonoBehaviour
    {
        [SerializeField] private Transform topLeft;     // square (row 0, col 0), a LIGHT square
        [SerializeField] private Transform topRight;    // square (row 0, col 7)
        [SerializeField] private Transform bottomLeft;  // square (row 7, col 0)

        // How far above the anchors a piece stands, so it rests ON the board and not inside it.
        [SerializeField] private float pieceLift = 0.02f;

        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        // The middle of the board in the world: the camera turns around this point.
        public Vector3 Center => (ToWorld(new Position(0, 0)) + ToWorld(new Position(BoardModel.Size - 1, BoardModel.Size - 1))) / 2f;

        // Square -> world position.
        public Vector3 ToWorld(Position position)
        {
            return topLeft.position + ColStep() * position.Col + RowStep() * position.Row + Vector3.up * pieceLift;
        }

        // Screen position (mouse) -> the square under it. False if the click missed the board.
        public bool TryGetSquare(Vector2 screenPosition, out Position square)
        {
            square = default;

            // The board is flat, so the click ray meets a flat plane at the anchors' height.
            var plane = new Plane(Vector3.up, topLeft.position);
            Ray ray = _camera.ScreenPointToRay(screenPosition);
            if (!plane.Raycast(ray, out float distance))
            {
                return false;
            }

            Vector3 offset = ray.GetPoint(distance) - topLeft.position;
            Vector3 colStep = ColStep();
            Vector3 rowStep = RowStep();

            // How many column-steps and row-steps from the top-left centre is the hit point?
            int col = Mathf.RoundToInt(Vector3.Dot(offset, colStep) / colStep.sqrMagnitude);
            int row = Mathf.RoundToInt(Vector3.Dot(offset, rowStep) / rowStep.sqrMagnitude);

            if (col < 0 || col >= BoardModel.Size || row < 0 || row >= BoardModel.Size)
            {
                return false;
            }

            square = new Position(row, col);
            return true;
        }

        private Vector3 ColStep()
        {
            return FlatStep(topLeft.position, topRight.position);
        }

        private Vector3 RowStep()
        {
            return FlatStep(topLeft.position, bottomLeft.position);
        }

        // One square-step from a to b, ignoring height: the board is flat, so all squares
        // share topLeft's height even if the anchors were placed at slightly different heights.
        private static Vector3 FlatStep(Vector3 from, Vector3 to)
        {
            Vector3 step = (to - from) / (BoardModel.Size - 1);
            step.y = 0f;
            return step;
        }
    }
}
