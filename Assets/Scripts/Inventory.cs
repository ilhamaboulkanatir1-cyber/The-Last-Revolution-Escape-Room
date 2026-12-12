using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    // Dictionnaire pour stocker les objets collectés
    private Dictionary<string, int> items = new Dictionary<string, int>();

    // Ajouter un objet à l'inventaire
    public void AddItem(string itemName)
    {
        if (items.ContainsKey(itemName))
        {
            items[itemName]++;
        }
        else
        {
            items.Add(itemName, 1);
        }

        Debug.Log("Objet ajouté à l'inventaire : " + itemName);
    }

    // Vérifier si un objet existe dans l'inventaire
    public bool HasItem(string itemName)
    {
        return items.ContainsKey(itemName) && items[itemName] > 0;
    }

    // Supprimer un objet de l'inventaire
    public void RemoveItem(string itemName)
    {
        if (HasItem(itemName))
        {
            items[itemName]--;

            if (items[itemName] == 0)
            {
                items.Remove(itemName);
            }
        }
    }
}