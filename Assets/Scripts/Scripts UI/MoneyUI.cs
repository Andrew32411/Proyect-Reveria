using System.Collections;
using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI totalMoneyText;
    [SerializeField] private TextMeshProUGUI gainPopupText;
    [SerializeField] private string currencyPrefix = "$";
    [SerializeField] private float popupDuration = 0.8f;

    private int currentDisplayedMoney;
    private Coroutine popupRoutine;

    private void Awake()
    {
        if (gainPopupText != null)
        {
            gainPopupText.gameObject.SetActive(false);
        }
    }

    public void RefreshMoney(int newTotalMoney)
    {
        int safeTotal = Mathf.Max(0, newTotalMoney);
        int delta = safeTotal - currentDisplayedMoney;
        currentDisplayedMoney = safeTotal;

        if (totalMoneyText != null)
        {
            totalMoneyText.text = $"{currencyPrefix}{currentDisplayedMoney:N0}";
        }

        if (delta > 0 && gainPopupText != null)
        {
            if (popupRoutine != null)
            {
                StopCoroutine(popupRoutine);
            }
            popupRoutine = StartCoroutine(ShowGainPopup(delta));
        }
    }

    private IEnumerator ShowGainPopup(int gainedAmount)
    {
        gainPopupText.text = $"+{currencyPrefix}{gainedAmount:N0}";
        gainPopupText.gameObject.SetActive(true);

        yield return new WaitForSeconds(popupDuration);

        gainPopupText.gameObject.SetActive(false);
        popupRoutine = null;
    }
}