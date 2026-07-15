using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CashRegisterManager : MonoBehaviour
{
    [Header("Arayuz")]
    [SerializeField] private Button takeOrderButton;
    [SerializeField] private TMP_Text buttonText;

    private CustomerMover currentCustomer;

    private void Start()
    {
        takeOrderButton.onClick.AddListener(TakeCurrentOrder);

        RefreshButton();
    }

    public void SetCurrentCustomer(CustomerMover customer)
    {
        currentCustomer = customer;

        RefreshButton();
    }

    public void ClearCurrentCustomer(CustomerMover customer)
    {
        if (currentCustomer != customer)
        {
            return;
        }

        currentCustomer = null;

        RefreshButton();
    }

    private void TakeCurrentOrder()
    {
        if (currentCustomer == null)
        {
            return;
        }

        currentCustomer.TakeOrderManually();
    }

    private void RefreshButton()
    {
        bool hasCustomer = currentCustomer != null;

        takeOrderButton.interactable = hasCustomer;

        if (buttonText != null)
        {
            buttonText.text = hasCustomer
                ? "SÝPARÝÞ AL"
                : "MÜÞTERÝ BEKLENÝYOR";
        }
    }
}