using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Paramètres d'interaction")]
    public float interactionDistance = 3f;

    void Update()
    {
        // Vérifier si la caméra principale existe
        if (Camera.main == null)
            return;

        // Détecter un objet devant la caméra
        if (Physics.Raycast(
            Camera.main.transform.position,
            Camera.main.transform.forward,
            out RaycastHit hit,
            interactionDistance))
        {
            // Afficher le nom de l'objet détecté
            Debug.Log("Objet détecté : " + hit.collider.name);

            // Vérifier si la touche E est pressée
            if (Input.GetKeyDown(KeyCode.E))
            {
                // Chercher le composant IInteractable sur l'objet ou son parent
                IInteractable interactable =
                    hit.collider.GetComponentInParent<IInteractable>();

                if (interactable != null)
                {
                    // Exécuter l'interaction
                    interactable.Interact();
                }
                else
                {
                    Debug.Log("Cet objet n'est pas interactif : " +
                              hit.collider.name);
                }
            }
        }
    }
}