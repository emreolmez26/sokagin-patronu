using UnityEngine;

public class CustomerMover : MonoBehaviour
{
    [Header("Hareket Ayarlari")]
    [SerializeField] private float moveSpeed = 2f;

    private ProductData orderedProduct;

    private Transform exitPoint;

    private CustomerQueueManager queueManager;
    private OrderWaitingAreaManager waitingAreaManager;
    private KitchenOrderManager kitchenOrderManager;
    private EconomyManager economyManager;
    private CashRegisterManager cashRegisterManager;

    private Vector3 targetPosition;

    private bool isInitialized;
    private bool isLeaving;
    private bool isFirstInQueue;
    private bool hasPlacedOrder;
    private bool isWaitingForOrder;

    public void Initialize(
        Transform entrance,
        Transform exit,
        CustomerQueueManager customerQueueManager,
        OrderWaitingAreaManager orderWaitingAreaManager,
        KitchenOrderManager kitchenManager,
        CashRegisterManager cashRegister,
        EconomyManager economy,
        ProductData product
    )
    {
        exitPoint = exit;

        queueManager = customerQueueManager;
        waitingAreaManager = orderWaitingAreaManager;
        kitchenOrderManager = kitchenManager;
        economyManager = economy;
        cashRegisterManager = cashRegister;

        orderedProduct = product;

        transform.position = entrance.position;

        isInitialized = true;

        queueManager.JoinQueue(this);
    }

    private void Update()
    {
        if (!isInitialized)
        {
            return;
        }

        if (isLeaving)
        {
            MoveTowards(exitPoint.position);

            if (
                Vector3.Distance(
                    transform.position,
                    exitPoint.position
                ) < 0.05f
            )
            {
                Destroy(gameObject);
            }

            return;
        }

        MoveTowards(targetPosition);

        if (
         isFirstInQueue &&
         HasReachedTarget() &&
         !hasPlacedOrder
           )
        {
            cashRegisterManager.SetCurrentCustomer(this);
        }
    }

    public void SetQueueTarget(
        Transform queuePoint,
        bool shouldBeFirstInQueue
    )
    {
        targetPosition = queuePoint.position;
        isFirstInQueue = shouldBeFirstInQueue;
    }

    public void SetWaitingTarget(
        Transform waitingPoint
    )
    {
        targetPosition = waitingPoint.position;
        isFirstInQueue = false;
    }

    public void OnOrderReady(
        ProductData completedProduct
    )
    {
        if (!isWaitingForOrder)
        {
            return;
        }

        isWaitingForOrder = false;

        Debug.Log(
            $"{gameObject.name} siparisini teslim aldi: " +
            $"{completedProduct.ProductName}"
        );

        if (economyManager != null)
        {
            economyManager.AddMoney(
                completedProduct.SellPrice
            );
        }

        waitingAreaManager.RemoveCustomer(this);

        StartLeaving();
    }

    public void TakeOrderManually()
    {
        if (!isFirstInQueue)
        {
            return;
        }

        if (!HasReachedTarget())
        {
            return;
        }

        if (hasPlacedOrder)
        {
            return;
        }

        PlaceOrder();
    }

    private void PlaceOrder()
    {
        if (waitingAreaManager == null)
        {
            Debug.LogError(
                "OrderWaitingAreaManager baglantisi yapilmamis."
            );

            return;
        }

        if (!waitingAreaManager.HasSpace())
        {
            return;
        }

        if (orderedProduct == null)
        {
            Debug.LogWarning(
                $"{gameObject.name} icin urun secilmemis."
            );

            return;
        }

        if (kitchenOrderManager == null)
        {
            Debug.LogError(
                "KitchenOrderManager baglantisi yapilmamis."
            );

            return;
        }

        hasPlacedOrder = true;
        isWaitingForOrder = true;
        cashRegisterManager.ClearCurrentCustomer(this);

        Debug.Log(
            $"{gameObject.name} siparis verdi: " +
            $"{orderedProduct.ProductName}"
        );

        // Müþteri artýk kasayý boþaltýr.
        queueManager.LeaveQueueAfterOrdering(this);

        // Sipariþ bekleme alanýna geçer.
        waitingAreaManager.AddCustomer(this);

        // Sipariþ doðru mutfak istasyonuna gönderilir.
        kitchenOrderManager.AddOrder(
            orderedProduct,
            this
        );
    }

    private void StartLeaving()
    {
        isLeaving = true;
        isFirstInQueue = false;
    }

    private void MoveTowards(Vector3 target)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );
    }

    private bool HasReachedTarget()
    {
        return Vector3.Distance(
            transform.position,
            targetPosition
        ) < 0.05f;
    }
}