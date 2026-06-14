using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CoinCollection : MonoBehaviour
{
    [Header("Managers & Audio")]
    public HudManager hud;
    public AudioSource coinSound;
    public AudioSource damageSound;
    // --- NEW: Added the Game Over sound variable ---
    public AudioSource gameOverSound;

    [Header("UI Popups")]
    public GameObject[] warningPopups;
    public GameObject[] successPopups;

    public GameObject gameOverPopup;
    public GameObject winPopup;

    [Header("Level Objects")]
    public GameObject[] levelDoors;

    [Header("Player Stats")]
    public int health = 7;
    public int currentLevel = 1;

    // Inventory
    private int batteryCount = 0;
    private int motorCount = 0;
    private int sensorCount = 0;

    // Interaction states
    private bool isNearComputer = false;
    private bool isWarningActive = false;
    private bool isSuccessActive = false;
    private bool isGameEnded = false;

    private ComputerTerminal currentTerminal;

    void Start()
    {
        hud.UpdateInventory(batteryCount, motorCount, sensorCount);
        hud.UpdateLevel(currentLevel);
        hud.UpdateHealth(health);

        foreach (GameObject wp in warningPopups) if (wp != null) wp.SetActive(false);
        foreach (GameObject sp in successPopups) if (sp != null) sp.SetActive(false);

        if (gameOverPopup != null) gameOverPopup.SetActive(false);
        if (winPopup != null) winPopup.SetActive(false);
    }

    void Update()
    {
        if (isGameEnded)
        {
            if (Input.GetKeyDown(KeyCode.E)) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            else if (Input.GetKeyDown(KeyCode.X)) SceneManager.LoadScene("MainMenu");
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isWarningActive)
            {
                foreach (GameObject wp in warningPopups) if (wp != null) wp.SetActive(false);
                isWarningActive = false;
            }
            else if (isSuccessActive)
            {
                foreach (GameObject sp in successPopups) if (sp != null) sp.SetActive(false);
                isSuccessActive = false;
            }
            else if (isNearComputer && currentTerminal != null && !currentTerminal.mySpecificPopup.activeSelf)
            {
                TryAccessComputer();
            }
        }
    }

    private void TryAccessComputer()
    {
        bool hasRequiredItem = false;
        int levelIndex = currentLevel - 1;

        if (currentLevel == 1 && batteryCount > 0) hasRequiredItem = true;
        else if (currentLevel == 2 && motorCount > 0) hasRequiredItem = true;
        else if (currentLevel == 3 && sensorCount > 0) hasRequiredItem = true;

        if (hasRequiredItem)
        {
            currentTerminal.mySpecificPopup.SetActive(true);

            if (currentTerminal.myInteractPrompt != null) currentTerminal.myInteractPrompt.SetActive(false);
        }
        else
        {
            if (levelIndex < warningPopups.Length && warningPopups[levelIndex] != null)
            {
                warningPopups[levelIndex].SetActive(true);
                isWarningActive = true;
            }
        }
    }

    public void TakeDamage()
    {
        health -= 1;
        hud.UpdateHealth(health);

        if (damageSound != null)
        {
            damageSound.Play();
        }

        if (health <= 0)
        {
            if (gameOverPopup != null) gameOverPopup.SetActive(true);
            isGameEnded = true;

            // --- NEW: Play the Game Over sound right as the popup appears! ---
            if (gameOverSound != null)
            {
                gameOverSound.Play();
            }

            if (currentTerminal != null) currentTerminal.mySpecificPopup.SetActive(false);
        }
    }

    public void CorrectAnswerPassed()
    {
        if (currentTerminal != null) currentTerminal.mySpecificPopup.SetActive(false);

        if (currentLevel == 3)
        {
            WinGame();
            return;
        }

        int levelIndex = currentLevel - 1;

        if (levelIndex < successPopups.Length && successPopups[levelIndex] != null)
        {
            successPopups[levelIndex].SetActive(true);
            isSuccessActive = true;
        }

        if (levelIndex < levelDoors.Length && levelDoors[levelIndex] != null)
        {
            levelDoors[levelIndex].SetActive(false);
        }

        currentLevel++;
        hud.UpdateLevel(currentLevel);
    }

    public void WinGame()
    {
        if (winPopup != null) winPopup.SetActive(true);
        isGameEnded = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isGameEnded) return;

        if (other.CompareTag("Battery"))
        {
            batteryCount++;
            CollectItem(other.gameObject);
        }
        else if (other.CompareTag("Motor"))
        {
            motorCount++;
            CollectItem(other.gameObject);
        }
        else if (other.CompareTag("Sensor"))
        {
            sensorCount++;
            CollectItem(other.gameObject);
        }
        else if (other.CompareTag("Terminal"))
        {
            isNearComputer = true;
            currentTerminal = other.GetComponent<ComputerTerminal>();

            if (!isSuccessActive && currentTerminal != null && currentTerminal.myInteractPrompt != null)
            {
                currentTerminal.myInteractPrompt.SetActive(true);
            }
        }
        else if (other.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Terminal"))
        {
            isNearComputer = false;

            if (currentTerminal != null)
            {
                if (currentTerminal.mySpecificPopup != null) currentTerminal.mySpecificPopup.SetActive(false);
                if (currentTerminal.myInteractPrompt != null) currentTerminal.myInteractPrompt.SetActive(false);
            }

            currentTerminal = null;

            foreach (GameObject wp in warningPopups) if (wp != null) wp.SetActive(false);
            foreach (GameObject sp in successPopups) if (sp != null) sp.SetActive(false);

            isWarningActive = false;
            isSuccessActive = false;
        }
    }

    private void CollectItem(GameObject item)
    {
        hud.UpdateInventory(batteryCount, motorCount, sensorCount);
        if (coinSound != null) coinSound.Play();
        Destroy(item);
    }
}