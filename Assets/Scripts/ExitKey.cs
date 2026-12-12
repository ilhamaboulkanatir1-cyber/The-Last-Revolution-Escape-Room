using UnityEngine;

public class ExitKey : MonoBehaviour, IInteractable
{
    public Inventory inventory;

    // Son joué lors de la récupération de la clé
    public AudioSource keySoundAudio;

    public void Interact()
    {
        if (inventory != null)
        {
            inventory.AddItem("ExitKey");
            Debug.Log("Clé de sortie récupérée !");

            // Jouer le son de récupération
            if (keySoundAudio != null)
            {
                AudioSource.PlayClipAtPoint(
                keySoundAudio.clip,
                transform.position
            );
            }

            // Désactiver la clé après sa récupération
            gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Inventory n'est pas assigné !");
        }
    }
}
