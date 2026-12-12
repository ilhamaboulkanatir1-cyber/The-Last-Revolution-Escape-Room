using UnityEngine;

public class TreasureChestInteraction : MonoBehaviour, IInteractable
{
    public Inventory inventory;
    public CabinetController cabinetController;
    public GameObject chestBook;

    private bool isUnlocked = false;

    public void Interact()
    {
        if (isUnlocked)
            return;

        if (inventory != null && inventory.HasItem("SmallKey"))
        {
            inventory.RemoveItem("SmallKey");

            // Ouvrir le coffre
            cabinetController.OpenCabinet();

            // Afficher le livre
            chestBook.SetActive(true);

            isUnlocked = true;

            Debug.Log("Coffre ouvert !");
        }
        else
        {
            Debug.Log("Vous avez besoin de la petite clé !");
        }
    }
}