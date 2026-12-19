using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class StorageContainer : MonoBehaviour
{
    public UnityAction OnItemAdded;
    public UnityAction OnItemRemoved;
    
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
                return;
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
            OnItemAdded?.Invoke();
            return true;
        }

        return false;
    }

    public bool RemoveItem(GameObject go)
    {
        if (go && currentItems.Remove(go))
        {
            OnItemRemoved?.Invoke();
            return true;
        }

        return false;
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
