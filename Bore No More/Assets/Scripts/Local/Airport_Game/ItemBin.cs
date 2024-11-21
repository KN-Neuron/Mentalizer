using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBin : MonoBehaviour
{
    private List<GameObject> _items = new List<GameObject>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("ItemBin:OnTriggerEnter2D");
        if (collision.gameObject.CompareTag("SuitcaseItem"))
        {
            Debug.Log("Item entered bin.");
            _items.Add(collision.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SuitcaseItem"))
        {
            Debug.Log("Item exited bin.");
            _items.Remove(collision.gameObject);
        }
    }

    public ref List<GameObject> GetItems()
    {
        return ref _items;
    }
}
