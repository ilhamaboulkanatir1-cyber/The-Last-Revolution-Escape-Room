using UnityEngine;

public class ChestKey : MonoBehaviour, IInteractable
{
    public Inventory inventory;

    public void Interact()
    {
        if (inventory != null)
        {
            // Ajouter la petite clé à l'inventaire
            inventory.AddItem("SmallKey");

            Debug.Log("SmallKey récupérée !");

            // Désactiver la clé après récupération
            gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Inventory n'est pas assigné !");
        }
    }
}