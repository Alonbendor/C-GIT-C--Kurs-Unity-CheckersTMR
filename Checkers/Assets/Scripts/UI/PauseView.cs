using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Checkers.UI
{
    // A Pause button that is always visible, and a menu (Resume / Resign) that opens on top of the game.
    public class PauseView : MonoBehaviour
    {
        [SerializeField] private Button pauseButton;
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button resignButton;
        [SerializeField] private TMP_Text resignLabel;

        public event Action PauseClicked;
        public event Action ResumeClicked;
        public event Action ResignClicked;

        private void Awake()
        {
            pauseButton.onClick.AddListener(() => PauseClicked?.Invoke());
            resumeButton.onClick.AddListener(() => ResumeClicked?.Invoke());
            resignButton.onClick.AddListener(() => ResignClicked?.Invoke());
            menuPanel.SetActive(false);
        }

        public void ShowMenu(string resignText)
        {
            resignLabel.text = resignText;
            menuPanel.SetActive(true);
        }

        public void HideMenu()
        {
            menuPanel.SetActive(false);
        }
    }
}
