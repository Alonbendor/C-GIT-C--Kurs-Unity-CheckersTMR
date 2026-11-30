using Checkers.Models;
using UnityEngine;

namespace Checkers.UI
{
    // Sits on the Main Camera. It only remembers which player the camera is currently facing
    // (whose side is at the bottom of the screen). The turning itself is done by the animator.
    public class CameraView : MonoBehaviour
    {
        // White starts at the bottom of the screen.
        public PlayerColor Facing { get; set; } = PlayerColor.White;
    }
}
