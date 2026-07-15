using TMPro;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    [Header("Baslangic Parasi")]
    [SerializeField] private int startingMoney = 0;

    [Header("Para Arayuzu")]
    [SerializeField] private TMP_Text moneyText;

    private int currentMoney;

    private void Start()
    {
        currentMoney = startingMoney;

        RefreshMoneyUI();
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;

        RefreshMoneyUI();

        Debug.Log(
            $"Kasaya {amount} TL eklendi. " +
            $"Toplam para: {currentMoney} TL"
        );
    }

    private void RefreshMoneyUI()
    {
        if (moneyText == null)
        {
            return;
        }

        moneyText.text = $"₺{currentMoney}";
    }
}