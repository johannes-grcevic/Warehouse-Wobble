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
            if (!AddItem(other.gameObject))
            {
                Destroy(other.gameObject, 1f);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(itemTag))
        {
            RemoveItem(other.gameObject);
        }
    }

    public bool AddItem(GameObject go)
    {
        if (currentItems.Count < maxCapacity)
        {
            currentItems.Add(go);
            return true;
        }

        return false;
    }

    public bool RemoveItem(GameObject go)
    {
        return go && currentItems.Remove(go);
    }

    public void Empty()
    {
        foreach (GameObject item in currentItems)
        {
            Destroy(item);
        }

        currentItems.Clear();
    }

    public List<GameObject> GetCurrentItems() => currentItems;

    public bool IsFull() => currentItems.Count >= maxCapacity;

    public int GetMaxCapacity() => maxCapacity;
}
