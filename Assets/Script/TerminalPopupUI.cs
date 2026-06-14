using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TerminalPopupUI : MonoBehaviour
{
    public TextMeshProUGUI terminalNumber;
    public TextMeshProUGUI questionText;
    public Button[] optionButtons;

    private TerminalQuestion currentQuestion;
    private CoinCollection playerLogic; // Reference to the player

    // Notice we added the playerLogic reference here so the UI knows who to damage/reward
    public void DisplayQuestion(TerminalQuestion tq, CoinCollection player)
    {
        currentQuestion = tq;
        playerLogic = player;

        terminalNumber.text = "Terminal  " + tq.terminalNumber;
        questionText.text = tq.question;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            if (i < tq.options.Length)
            {
                optionButtons[i].gameObject.SetActive(true);
                optionButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = tq.options[i];

                int index = i;
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].onClick.AddListener(() => CheckAnswer(index));
                optionButtons[i].GetComponent<Image>().color = Color.white; // reset color
            }
            else
            {
                optionButtons[i].gameObject.SetActive(false);
            }
        }
    }

    private void CheckAnswer(int index)
    {
        if (currentQuestion.IsCorrect(index))
        {
            // Correct! Tell the player script they passed.
            playerLogic.CorrectAnswerPassed();
        }
        else
        {
            // Wrong! Turn button red and damage the player.
            optionButtons[index].GetComponent<Image>().color = Color.red;
            playerLogic.TakeDamage();
        }
    }
}