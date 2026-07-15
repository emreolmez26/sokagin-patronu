using UnityEngine;

public class KitchenOrderManager : MonoBehaviour
{
    [Header("Mutfak Istasyonlari")]
    [SerializeField]
    private KitchenStation[] kitchenStations;

    public void AddOrder(
        ProductData product,
        CustomerMover customer
    )
    {
        if (product == null || customer == null)
        {
            Debug.LogWarning(
                "Mutfaga gecersiz siparis geldi."
            );

            return;
        }

        KitchenStation targetStation =
            FindStation(
                product.RequiredStation
            );

        if (targetStation == null)
        {
            Debug.LogError(
                $"{product.ProductName} icin " +
                $"{product.RequiredStation} " +
                "istasyonu bulunamadi."
            );

            return;
        }

        KitchenOrder newOrder =
            new KitchenOrder(
                product,
                customer
            );

        targetStation.AddOrder(
            newOrder
        );

        Debug.Log(
            $"{product.ProductName} siparisi " +
            $"{product.RequiredStation} " +
            "istasyonuna gonderildi."
        );
    }

    private KitchenStation FindStation(
        PreparationStationType stationType
    )
    {
        foreach (
            KitchenStation station
            in kitchenStations
        )
        {
            if (
                station != null &&
                station.StationType == stationType
            )
            {
                return station;
            }
        }

        return null;
    }
}