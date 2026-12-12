using UnityEngine;

public class SmallKey : MonoBehaviour, IInteractable
{
    // Référence vers l'inventaire du joueur
    public Inventory inventory;

    // Méthode appelée lorsque le joueur récupère la clé
    public void Interact()
    {
        if (inventory != null)
        {
            // Ajouter la clé à l'inventaire
            inventory.AddItem("SmallKey");

            Debug.Log("SmallKey récupérée et ajoutée à l'inventaire !");

            // Désactiver la clé dans la scène
            gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Inventory n'est pas assigné !");
        }
    }
}