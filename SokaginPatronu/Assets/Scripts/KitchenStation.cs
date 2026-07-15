using System.Collections.Generic;
using UnityEngine;

public class KitchenStation : MonoBehaviour
{
    [Header("Istasyon Bilgisi")]
    [SerializeField]
    private PreparationStationType stationType;

    [Header("Hazirlama Hizi")]
    [SerializeField]
    private float preparationSpeedMultiplier = 1f;

    [Header("Istasyon Arayuzu")]
    [SerializeField]
    private KitchenOrderUI kitchenOrderUI;

    private readonly Queue<KitchenOrder> pendingOrders =
        new Queue<KitchenOrder>();

    private KitchenOrder activeOrder;

    private float preparationTimer;
    private float preparationDuration;

    public PreparationStationType StationType =>
        stationType;

    public void AddOrder(KitchenOrder order)
    {
        if (order == null)
        {
            return;
        }

        pendingOrders.Enqueue(order);

        RefreshPendingCount();

        if (activeOrder == null)
        {
            TryStartNextOrder();
        }
    }

    private void Update()
    {
        if (activeOrder == null)
        {
            return;
        }

        preparationTimer -= Time.deltaTime;

        float progress =
            1f - preparationTimer / preparationDuration;

        if (kitchenOrderUI != null)
        {
            kitchenOrderUI.SetProgress(progress);
        }

        if (preparationTimer <= 0f)
        {
            CompleteActiveOrder();
        }
    }

    private void TryStartNextOrder()
    {
        if (pendingOrders.Count == 0)
        {
            activeOrder = null;

            if (kitchenOrderUI != null)
            {
                kitchenOrderUI.ShowIdle();
            }

            return;
        }

        activeOrder = pendingOrders.Dequeue();

        float safeSpeedMultiplier =
            Mathf.Max(
                preparationSpeedMultiplier,
                0.1f
            );

        preparationDuration =
            activeOrder.Product.PreparationSeconds /
            safeSpeedMultiplier;

        preparationTimer = preparationDuration;

        RefreshPendingCount();

        if (kitchenOrderUI != null)
        {
            kitchenOrderUI.ShowActiveOrder(
                activeOrder.Product
            );
        }

        Debug.Log(
            $"{stationType} hazirlamaya basladi: " +
            $"{activeOrder.Product.ProductName}"
        );
    }

    private void CompleteActiveOrder()
    {
        KitchenOrder completedOrder =
            activeOrder;

        activeOrder = null;

        Debug.Log(
            $"{stationType} siparisi tamamladi: " +
            $"{completedOrder.Product.ProductName}"
        );

        if (completedOrder.Customer != null)
        {
            completedOrder.Customer.OnOrderReady(
                completedOrder.Product
            );
        }

        TryStartNextOrder();
    }

    private void RefreshPendingCount()
    {
        if (kitchenOrderUI == null)
        {
            return;
        }

        kitchenOrderUI.SetPendingCount(
            pendingOrders.Count
        );
    }
}