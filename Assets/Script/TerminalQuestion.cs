using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class TerminalQuestion : MonoBehaviour
{
    [TextArea]
    
    public string question;
    public string terminalNumber; // Reference to UI element
    public string[] options;
    public int correctOptionIndex; // 0, 1, 2... etc.
    public string hintNumber;
    public string hint;

    public bool IsCorrect(int selectedOption)
    {
        return selectedOption == correctOptionIndex;
    }
}
