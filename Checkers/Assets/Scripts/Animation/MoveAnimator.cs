using System.Collections.Generic;
using Checkers.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Checkers.Animation
{
    // Plays a piece along a list of world points. It knows nothing about squares, rules or the board.
    public class MoveAnimator
    {
        private const float SlideSeconds = 0.25f;
        private const float JumpSeconds = 0.35f;
        private const float JumpHeight = 0.15f;   // how high the arc goes above the board
        private const float FlySeconds = 0.4f;
        private const float TurnSeconds = 1.6f;

        // Slides (plain step) or jumps (capture) from point to point. The task finishes when the last point is reached.
        public async UniTask Play(PieceView piece, IReadOnlyList<Vector3> points, bool jump)
        {
            foreach (Vector3 point in points)
            {
                if (jump)
                {
                    await JumpTo(piece, point);
                }
                else
                {
                    await SlideTo(piece, point);
                }
            }
        }

        // A captured piece flies to its spot on the pile (used only for that).
        public UniTask FlyToPile(PieceView piece, Vector3 target)
        {
            var arrived = new UniTaskCompletionSource();
            LeanTween.move(piece.gameObject, target, FlySeconds)
                .setEaseInOutQuad()
                .setOnComplete(() => arrived.TrySetResult());
            return arrived.Task;
        }

        // The camera circles half way around the board centre, so the other player ends up at the bottom.
        public UniTask TurnAround(Transform camera, Vector3 center)
        {
            var arrived = new UniTaskCompletionSource();
            float turned = 0f;
            LeanTween.value(camera.gameObject, 0f, 180f, TurnSeconds)
                .setEaseInOutQuad()
                .setOnUpdate((float angle) =>
                {
                    camera.RotateAround(center, Vector3.up, angle - turned);   // only the new part of the turn
                    turned = angle;
                })
                .setOnComplete(() => arrived.TrySetResult());
            return arrived.Task;
        }

        // A plain step: the piece slides in a straight line.
        private UniTask SlideTo(PieceView piece, Vector3 target)
        {
            var arrived = new UniTaskCompletionSource();
            LeanTween.move(piece.gameObject, target, SlideSeconds)
                .setEaseInOutQuad()
                .setOnComplete(() => arrived.TrySetResult());
            return arrived.Task;
        }

        // A capture hop: the piece moves in an arc, so it looks like it jumps over the enemy.
        private UniTask JumpTo(PieceView piece, Vector3 target)
        {
            var arrived = new UniTaskCompletionSource();
            Vector3 start = piece.transform.position;
            LeanTween.value(piece.gameObject, 0f, 1f, JumpSeconds)
                .setEaseInOutQuad()
                .setOnUpdate((float t) =>
                {
                    Vector3 flat = Vector3.Lerp(start, target, t);
                    float arc = Mathf.Sin(t * Mathf.PI) * JumpHeight;
                    piece.transform.position = flat + Vector3.up * arc;
                })
                .setOnComplete(() => arrived.TrySetResult());
            return arrived.Task;
        }
    }
}
