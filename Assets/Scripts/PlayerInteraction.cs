using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Paramètres d'interaction")]
    public float interactionDistance = 2.5f;

    [Header("Interface")]
    public TextMeshProUGUI interactionPrompt;

    void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Camera.main == null)
            return;

        bool objectDetected = Physics.Raycast(
            Camera.main.transform.position,
            Camera.main.transform.forward,
            out RaycastHit hit,
            interactionDistance
        );

        if (objectDetected)
        {
            IInteractable interactable =
                hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                if (interactionPrompt != null)
                    interactionPrompt.gameObject.SetActive(true);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    interactable.Interact();
                }

                return;
            }
        }

        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);
    }
}
