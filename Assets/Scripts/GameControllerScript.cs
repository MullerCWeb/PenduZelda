using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameControllerScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hiddenWord;
    [SerializeField] private TextMeshProUGUI usedLetters;
    [SerializeField] private TextMeshProUGUI attemptsLeft;
    [SerializeField] private TMP_InputField letterInput;
    [SerializeField] private Button submitButton;

    [SerializeField] private string attemptsLeftLabel = "Tentatives restantes : ";
    private const int MaxErrors = 6;
    private int _attemptsLeftCount;

    private const string WordToFind = "HYLIA";
    private const char HidingCharacter = '_';
    private char[] _guessingWord;
    private string _usedLettersList;

    private int _wordLength;
    
    private void InitializeGame()
    {
        _wordLength = WordToFind.Length;
        _guessingWord = new string(HidingCharacter, _wordLength).ToCharArray();
        hiddenWord.text = new string(_guessingWord);

        _usedLettersList = "";
        usedLetters.text = _usedLettersList;

        _attemptsLeftCount = MaxErrors;
        attemptsLeft.text = attemptsLeftLabel + _attemptsLeftCount;
        
        EmptyLetterInput();
    }

    private void EmptyLetterInput()
    {
        letterInput.text = "";
        letterInput.interactable = true;
        letterInput.ActivateInputField();
    }

    public void CheckLetterFromInput()
    {
        string input = letterInput.text.Trim().ToUpper();
        
        EmptyLetterInput();

        if (!ValidateInput(input))
        {
            return;
        }

        char letter = input[0];
        if (_usedLettersList != "")
        {
            _usedLettersList += ", ";
        }
        _usedLettersList += letter;
        usedLetters.text = _usedLettersList;

        bool letterIsFound = false;
        for (int i = 0; i < _wordLength; i++)
        {
            if (WordToFind[i] == letter)
            {
                letterIsFound = true;
                _guessingWord[i] = letter;
            }
        }

        if (letterIsFound)
        {
            hiddenWord.text = new string(_guessingWord);
        }
        else
        {
            _attemptsLeftCount--;
            attemptsLeft.text = attemptsLeftLabel + _attemptsLeftCount.ToString();
        }
        
        CheckGameOver();
    }

    private bool ValidateInput(string inputString)
    {
        if (string.IsNullOrEmpty(inputString) || inputString.Length != 1)
        {
            Debug.LogWarning("Entrée invalide : veuillez n'entrer qu'une seule lettre");
            return false;
        }

        if (!char.IsLetter(inputString[0]))
        {
            Debug.LogWarning("Entrée invalide : veuillez entrer une lettre alphabétique");
            return false;
        }

        if (_usedLettersList.Contains(inputString[0]))
        {
            Debug.LogWarning("Entrée invalide : la lettre a déjà été utilisée");
            return false;
        }
        
        return true;
    }

    private void CheckGameOver()
    {
        if (_attemptsLeftCount <= 0)
        {
            hiddenWord.text = WordToFind;
            letterInput.interactable = false;
            letterInput.DeactivateInputField();
            submitButton.interactable = false;
            attemptsLeft.color = Color.red;
        } else if (System.Array.IndexOf(_guessingWord, HidingCharacter) == -1)
        {
            letterInput.interactable = false;
            letterInput.DeactivateInputField();
            submitButton.interactable = false;
            attemptsLeft.color = Color.green;
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeGame();
    }
}
