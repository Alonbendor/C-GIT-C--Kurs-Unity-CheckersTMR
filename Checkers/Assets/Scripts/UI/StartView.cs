using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Checkers.UI
{
    // The Start screen: two name fields and a Start button. It reports the click with what was typed.
    public class StartView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField whiteNameField;
        [SerializeField] private TMP_InputField blackNameField;
        [SerializeField] private Button startButton;

        public event Action<string, string> StartClicked;   // white name, black name

        private void Awake()
        {
            startButton.onClick.AddListener(() => StartClicked?.Invoke(whiteNameField.text, blackNameField.text));
        }

        // Fill the fields when the screen opens (for example with the names of the last game).
        public void ShowNames(string whiteName, string blackName)
        {
            whiteNameField.text = whiteName;
            blackNameField.text = blackName;
        }
    }
}
