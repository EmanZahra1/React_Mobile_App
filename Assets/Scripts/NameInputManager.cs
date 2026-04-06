using UnityEngine;
using UnityEngine.UI;

public class NameInputManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private InputField nameInputField;
    [SerializeField] private Button submitButton;
    [SerializeField] private Text scoreDisplayText;
    [SerializeField] private Text errorText;

    private int currentScore;
    private bool scoreSubmitted = false;

    void Start()
    {
        // Setup button listener
        if (submitButton != null)
        {
            submitButton.onClick.AddListener(OnSubmitScore);
        }

        // Hide error text initially
        if (errorText != null)
        {
            errorText.gameObject.SetActive(false);
        }
    }

    void OnEnable()
    {
        // Reset when GameOverHandler is enabled
        scoreSubmitted = false;
        if (errorText != null)
        {
            errorText.gameObject.SetActive(false);
        }
    }

    public void ShowNameInput(int finalScore)
    {
        currentScore = finalScore;
        scoreSubmitted = false;

        // Display score
        if (scoreDisplayText != null)
        {
            scoreDisplayText.text = "Your Score: " + finalScore.ToString();
        }

        // Clear input field
        if (nameInputField != null)
        {
            nameInputField.text = "";
            nameInputField.Select();
            nameInputField.ActivateInputField();
        }

        // Hide error text
        if (errorText != null)
        {
            errorText.gameObject.SetActive(false);
        }

        // Enable button
        if (submitButton != null)
        {
            submitButton.interactable = true;
        }
    }

    public void OnSubmitScore()
    {
        if (scoreSubmitted)
        {
            return; // Prevent multiple submissions
        }

        string playerName = nameInputField != null ? nameInputField.text.Trim() : "";

        // Validate name
        if (string.IsNullOrEmpty(playerName))
        {
            ShowError("Please enter your name!");
            return;
        }

        if (playerName.Length > 20)
        {
            ShowError("Name must be 20 characters or less!");
            return;
        }

        // Disable button to prevent multiple clicks
        if (submitButton != null)
        {
            submitButton.interactable = false;
        }

        scoreSubmitted = true;

        // Save to Firebase
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.SaveScore(playerName, currentScore, (success) =>
            {
                if (success)
                {
                    Debug.Log("Score submitted successfully!");
                    if (scoreDisplayText != null)
                    {
                        scoreDisplayText.text = "Score saved!";
                    }
                }
                else
                {
                    ShowError("Failed to submit score. Please try again.");
                    scoreSubmitted = false;
                    if (submitButton != null)
                    {
                        submitButton.interactable = true;
                    }
                }
            });
        }
        else
        {
            Debug.LogError("FirebaseManager instance not found!");
            ShowError("Firebase not initialized. Score not saved.");
            scoreSubmitted = false;
            if (submitButton != null)
            {
                submitButton.interactable = true;
            }
        }
    }

    private void ShowError(string message)
    {
        if (errorText != null)
        {
            errorText.text = message;
            errorText.gameObject.SetActive(true);
        }
        Debug.LogWarning(message);
    }
}

