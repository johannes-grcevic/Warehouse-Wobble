using System.Collections.Generic;
using UnityEngine;

public class StorageContainer : MonoBehaviour
{
    [SerializeField] private string itemTag;
    [SerializeField] private int maxCapacity = 5;

    private readonly List<GameObject> currentItems = new();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(itemTag))
        {
            if (currentItems.Count < maxCapacity)
            {
                currentItems.Add(other.gameObject);
            }
            else
            {
                Destroy(other.gameObject, 1f);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(itemTag))
        {
            currentItems.Remove(other.gameObject);
        }
    }

    public void Empty()
    {
        foreach (GameObject item in currentItems)
        {
            Destroy(item);
        }

        currentItems.Clear();
    }

    public bool IsFull() => currentItems.Count >= maxCapacity;

    public int GetMaxCapacity() => maxCapacity;

    public List<GameObject> GetItems() => currentItems;
}
