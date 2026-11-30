using Checkers.Models;
using TMPro;
using UnityEngine;

namespace Checkers.UI
{
    // Dumb score board: two texts, one per player. It shows what it is told.
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TMP_Text whiteText;
        [SerializeField] private TMP_Text blackText;

        public void Show(PlayerColor color, string playerName, int score)
        {
            TMP_Text text = color == PlayerColor.White ? whiteText : blackText;
            text.text = $"{playerName}: {score}";
        }
    }
}
