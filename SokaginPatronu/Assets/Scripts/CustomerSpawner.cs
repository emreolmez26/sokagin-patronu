using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Musteri Prefab")]
    [SerializeField] private CustomerMover customerPrefab;

    [Header("Mevcut Menu")]
    [SerializeField] private ProductData[] availableProducts;

    [Header("Hareket Noktalari")]
    [SerializeField] private Transform entrancePoint;
    [SerializeField] private Transform exitPoint;

    [Header("Kuyruk Sistemi")]
    [SerializeField] private CustomerQueueManager queueManager;

    [Header("Siparis Bekleme Sistemi")]
    [SerializeField] private OrderWaitingAreaManager waitingAreaManager;

    [Header("Mutfak Sistemi")]
    [SerializeField] private KitchenOrderManager kitchenOrderManager;

    [Header("Kasa Sistemi")]
    [SerializeField] private CashRegisterManager cashRegisterManager;

    [Header("Ekonomi Sistemi")]
    [SerializeField] private EconomyManager economyManager;

    [Header("Olusturma Ayari")]
    [SerializeField] private float spawnIntervalSeconds = 1.25f;

    private float spawnTimer;

    private void Start()
    {
        // Oyun baþladýðýnda ilk müþteri hemen oluþturulabilsin.
        spawnTimer = 0f;
    }

    private void Update()
    {
        // Her karede zamanlayýcýyý azaltýyoruz.
        spawnTimer -= Time.deltaTime;

        // Yeni müþteri oluþturma zamaný henüz gelmediyse bekle.
        if (spawnTimer > 0f)
        {
            return;
        }

        // Kasa kuyruðunda boþ yer yoksa yeni müþteri oluþturma.
        if (!queueManager.HasSpace())
        {
            return;
        }

        SpawnCustomer();

        // Bir sonraki müþterinin oluþacaðý süreyi yeniden baþlat.
        spawnTimer = spawnIntervalSeconds;
    }

    private void SpawnCustomer()
    {
        // Mevcut menüden rastgele bir ürün seçiyoruz.
        ProductData randomProduct = GetRandomProduct();

        // Menü boþsa müþteri oluþturmanýn anlamý yok.
        if (randomProduct == null)
        {
            Debug.LogWarning(
                "Menude hic urun bulunmuyor."
            );

            return;
        }

        // Customer prefabýndan yeni bir müþteri oluþturuyoruz.
        CustomerMover newCustomer =
            Instantiate(customerPrefab);

        // Yeni müþteriye ihtiyaç duyduðu bütün sistemleri veriyoruz.
        newCustomer.Initialize(
    entrancePoint,
    exitPoint,
    queueManager,
    waitingAreaManager,
    kitchenOrderManager,
    cashRegisterManager,
    economyManager,
    randomProduct
);
    }

    private ProductData GetRandomProduct()
    {
        // Ürün listesi oluþturulmamýþsa veya boþsa null döndür.
        if (
            availableProducts == null ||
            availableProducts.Length == 0
        )
        {
            return null;
        }

        // 0 ile ürün sayýsý arasýnda rastgele bir index seç.
        int randomIndex = Random.Range(
            0,
            availableProducts.Length
        );

        // Seçilen ürünü geri döndür.
        return availableProducts[randomIndex];
    }
}