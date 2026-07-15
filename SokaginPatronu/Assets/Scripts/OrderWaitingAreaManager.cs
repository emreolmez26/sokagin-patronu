using System.Collections.Generic;
using UnityEngine;

public class OrderWaitingAreaManager : MonoBehaviour
{
    [Header("Siparis Bekleme Noktalari")]
    [SerializeField] private Transform[] waitingPoints;

    private readonly List<CustomerMover> waitingCustomers =
        new List<CustomerMover>();

    public bool HasSpace()
    {
        return waitingCustomers.Count < waitingPoints.Length;
    }

    public void AddCustomer(CustomerMover customer)
    {
        if (customer == null || !HasSpace())
        {
            return;
        }

        waitingCustomers.Add(customer);

        RefreshWaitingPositions();
    }

    public void RemoveCustomer(CustomerMover customer)
    {
        if (customer == null)
        {
            return;
        }

        waitingCustomers.Remove(customer);

        RefreshWaitingPositions();
    }

    private void RefreshWaitingPositions()
    {
        for (int index = 0; index < waitingCustomers.Count; index++)
        {
            waitingCustomers[index].SetWaitingTarget(
                waitingPoints[index]
            );
        }
    }
}