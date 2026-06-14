using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HudManager : MonoBehaviour
{
    [Header("Inventory Text")]
    public TextMeshProUGUI batteryText;
    public TextMeshProUGUI motorText;
    public TextMeshProUGUI sensorText;

    [Header("Game Info")]
    public TextMeshProUGUI levelText;
    public Image[] healthSquares; // Assign your 7 green square images here in the Inspector

    public void UpdateInventory(int batteries, int motors, int sensors)
    {
        batteryText.text = batteries.ToString();
        motorText.text = motors.ToString();
        sensorText.text = sensors.ToString();
    }

    public void UpdateLevel(int level)
    {
        levelText.text = level.ToString();
    }

    public void UpdateHealth(int currentHealth)
    {
        // Loop through all 7 squares. If the index is lower than health, show it. Otherwise, hide it.
        for (int i = 0; i < healthSquares.Length; i++)
        {
            healthSquares[i].enabled = i < currentHealth;
        }
    }
}