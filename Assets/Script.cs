using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WordGame : MonoBehaviour
{
    [Header("Game Settings")]
    public string[] words;             // Array of possible words
    private string correctWord;        // The word the player has to guess
    private List<char> lettersGuessed; // List of letters guessed so far
    private int attemptsRemaining;     // Number of wrong guesses allowed

    [Header("UI References")]
    public TMP_Text wordText;          // Shows the word with dashes
    public TMP_Text attemptsText;      // Shows attempts left
    public TMP_InputField guessInput;  // Input field for the player's guess
    public Button submitButton;        // Submit guess button
    public Button resetButton;         // Reset game button

    private void Start()
    {
        lettersGuessed = new List<char>();
        submitButton.onClick.AddListener(SubmitGuess);
        resetButton.onClick.AddListener(ResetGame);
        ResetGame();
    }

    // Pick a random word
    void ChooseWord()
    {
        int randomIndex = Random.Range(0, words.Length);
        correctWord = words[randomIndex].ToUpper(); // Ensure uppercase for consistency
    }

    // Reset game state
    void ResetGame()
    {
        ChooseWord();
        lettersGuessed.Clear();
        attemptsRemaining = 3;
        UpdateText();
        guessInput.text = "";
        guessInput.interactable = true;
        submitButton.interactable = true;
    }

    // Called when player submits a guess
    void SubmitGuess()
    {
        string input = guessInput.text.ToUpper();

        // Validate input
        if (string.IsNullOrEmpty(input) || input.Length != 1)
        {
            Debug.Log("Enter exactly one letter.");
            return;
        }

        char guess = input[0];

        // Already guessed?
        if (lettersGuessed.Contains(guess))
        {
            Debug.Log("Letter already guessed.");
            guessInput.text = "";
            return;
        }

        lettersGuessed.Add(guess);

        // Wrong guess
        if (!correctWord.Contains(guess.ToString()))
        {
            attemptsRemaining--;
        }

        UpdateText();
        guessInput.text = "";

        // Check win
        if (IsWordGuessed())
        {
            wordText.text = correctWord;
            Debug.Log("You Win!");
            EndGame();
        }
        // Check lose
        else if (attemptsRemaining <= 0)
        {
            wordText.text = correctWord;
            Debug.Log("You Lose!");
            EndGame();
        }
    }

    // Update UI text
    void UpdateText()
    {
        // Build displayed word
        string display = "";
        foreach (char c in correctWord)
        {
            if (lettersGuessed.Contains(c))
                display += c;
            else
                display += "-";
        }

        wordText.text = display;
        attemptsText.text = "Attempts Left: " + attemptsRemaining;
    }

    // Check if the entire word has been guessed
    bool IsWordGuessed()
    {
        foreach (char c in correctWord)
        {
            if (!lettersGuessed.Contains(c))
                return false;
        }
        return true;
    }

    // Disable input after game ends
    void EndGame()
    {
        guessInput.interactable = false;
        submitButton.interactable = false;
    }
}
