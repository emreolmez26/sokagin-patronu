using UnityEngine;

[CreateAssetMenu(
    fileName = "NewProduct",
    menuName = "Sokagin Patronu/Product"
)]
public class ProductData : ScriptableObject
{
    [Header("Urun Bilgileri")]
    [SerializeField] private string productName = "Yeni Ürün";
    [SerializeField] private int sellPrice = 50;
    [SerializeField] private float preparationSeconds = 3f;
    [SerializeField] private Sprite icon;

    [Header("Hazirlama Istasyonu")]
    [SerializeField]
    private PreparationStationType requiredStation;

    public string ProductName => productName;
    public int SellPrice => sellPrice;
    public float PreparationSeconds => preparationSeconds;
    public Sprite Icon => icon;

    public PreparationStationType RequiredStation =>
        requiredStation;
}