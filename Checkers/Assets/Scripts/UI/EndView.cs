using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Checkers.UI
{
    // The End screen: a title, the two scores and two buttons. It shows what it is told and reports clicks.
    public class EndView : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text whiteText;
        [SerializeField] private TMP_Text blackText;
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button mainMenuButton;

        public event Action PlayAgainClicked;
        public event Action MainMenuClicked;

        private void Awake()
        {
            playAgainButton.onClick.AddListener(() => PlayAgainClicked?.Invoke());
            mainMenuButton.onClick.AddListener(() => MainMenuClicked?.Invoke());
        }

        public void ShowTitle(string title)
        {
            titleText.text = title;
        }

        public void ShowWhite(string line)
        {
            whiteText.text = line;
        }

        public void ShowBlack(string line)
        {
            blackText.text = line;
        }
    }
}
