using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthSquaresUI : MonoBehaviour
{
    [SerializeField] private List<Image> healthSquares = new List<Image>();
    [SerializeField] private Color filledColor = Color.white;
    [SerializeField] private Color emptyColor = new Color(0.25f, 0.25f, 0.25f, 0.6f);

    public void RefreshHealth(int currentHealth, int maxHealth)
    {
        int clampedMax = Mathf.Max(0, maxHealth);
        int clampedCurrent = Mathf.Clamp(currentHealth, 0, clampedMax);

        for (int i = 0; i < healthSquares.Count; i++)
        {
            Image square = healthSquares[i];
            if (square == null)
            {
                continue;
            }

            bool isUnlocked = i < clampedMax;
            square.gameObject.SetActive(isUnlocked);

            if (!isUnlocked)
            {
                continue;
            }

            square.color = i < clampedCurrent ? filledColor : emptyColor;
        }
    }
}