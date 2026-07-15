using System.Collections.Generic;
using UnityEngine;

public class CustomerQueueManager : MonoBehaviour
{
    [Header("Kuyruk Noktalari")]
    [SerializeField] private Transform[] queuePoints;

    private readonly List<CustomerMover> customersInQueue =
        new List<CustomerMover>();

    public bool HasSpace()
    {
        return customersInQueue.Count < queuePoints.Length;
    }

    public void JoinQueue(CustomerMover customer)
    {
        if (!HasSpace())
        {
            return;
        }

        customersInQueue.Add(customer);

        RefreshQueuePositions();
    }

    public void LeaveQueueAfterOrdering(CustomerMover customer)
    {
        if (customersInQueue.Count == 0)
        {
            return;
        }

        if (customersInQueue[0] != customer)
        {
            return;
        }

        customersInQueue.RemoveAt(0);

        RefreshQueuePositions();
    }

    private void RefreshQueuePositions()
    {
        for (int index = 0; index < customersInQueue.Count; index++)
        {
            bool isFirstCustomer = index == 0;

            customersInQueue[index].SetQueueTarget(
                queuePoints[index],
                isFirstCustomer
            );
        }
    }
}