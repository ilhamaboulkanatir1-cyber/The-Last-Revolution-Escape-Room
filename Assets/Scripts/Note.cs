using UnityEngine;

public class Note : MonoBehaviour, IInteractable
{
    public GameObject bookPanel;

    // Références des scripts du joueur et de la caméra
    public PlayerMovement playerMovement;
    public MouseLook mouseLook;

    // Son joué à l'ouverture du livre
    public AudioSource bookOpenAudio;

    void Start()
    {
        // Cacher le livre au début
        bookPanel.SetActive(false);
    }

    public void Interact()
    {
        // Afficher le contenu du livre
        bookPanel.SetActive(true);

        // Jouer le son d'ouverture
        if (bookOpenAudio != null)
        {
            bookOpenAudio.Play();
        }

        // Bloquer le déplacement du joueur
        playerMovement.enabled = false;

        // Bloquer la rotation de la caméra
        mouseLook.enabled = false;

        Debug.Log("Livre ouvert !");
    }

    void Update()
    {
        // Fermer le livre avec Escape
        if (bookPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            bookPanel.SetActive(false);

            // Réactiver le déplacement et la caméra
            playerMovement.enabled = true;
            mouseLook.enabled = true;

            Debug.Log("Livre fermé !");
        }
    }
}
