using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KitchenOrderUI : MonoBehaviour
{
    [Header("Yazi Alanlari")]
    [SerializeField] private TMP_Text productNameText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text pendingCountText;

    [Header("Ilerleme Cubugu")]
    [SerializeField] private Slider progressSlider;

    private void Awake()
    {
        ShowIdle();
    }

    public void ShowActiveOrder(ProductData product)
    {
        productNameText.text = product.ProductName;
        statusText.text = "Hazýrlanýyor...";

        progressSlider.value = 0f;
    }

    public void SetProgress(float progress)
    {
        progressSlider.value = Mathf.Clamp01(progress);
    }

    public void SetPendingCount(int count)
    {
        pendingCountText.text = $"Bekleyen: {count}";
    }

    public void ShowIdle()
    {
        productNameText.text = "Sipariþ yok";
        statusText.text = "Mutfak boþ";
        pendingCountText.text = "Bekleyen: 0";

        progressSlider.value = 0f;
    }
}