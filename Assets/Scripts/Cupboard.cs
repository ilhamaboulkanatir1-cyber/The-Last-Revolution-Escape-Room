using UnityEngine;

public class Cupboard : MonoBehaviour, IInteractable
{
    // Référence vers l'inventaire du joueur
    public Inventory inventory;

    // Vérifier si le joueur possède la clé
    public void Interact()
    {
        if (inventory != null && inventory.HasItem("SmallKey"))
        {
            Debug.Log("La clé est correcte ! Le cupboard est déverrouillé.");

            // Désactiver le collider pour permettre le passage
            Collider col = GetComponent<Collider>();

            if (col != null)
            {
                col.enabled = false;
            }
        }
        else
        {
            Debug.Log("Le cupboard est verrouillé. Il faut trouver la SmallKey !");
        }
    }
}