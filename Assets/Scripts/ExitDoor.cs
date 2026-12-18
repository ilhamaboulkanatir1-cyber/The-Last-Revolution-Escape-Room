using System.Collections;
using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    [Header("Références")]
    public Inventory inventory;
    public GameObject wallBehindDoor;
    public Transform doorPivotL;
    public Transform doorPivotR;
    public GameObject victoryPanel;
    public AudioSource victoryAudio;
    public TimerManager timerManager;

    [Header("Paramètres d'ouverture")]
    public float openAngleLeft = 90f;
    public float openAngleRight = -90f;
    public float openDuration = 1f;

    private bool isOpening = false;
    private bool isOpened = false;

    public void Interact()
    {
        // Vérifier si le joueur possède la clé de sortie
        if (inventory != null && inventory.HasItem("ExitKey"))
        {
            if (!isOpening && !isOpened)
            {
                Debug.Log("Porte de sortie ouverte !");
                StartCoroutine(OpenDoor());
            }
        }
        else
        {
            Debug.Log("Il vous faut la clé de sortie !");
        }
    }

    IEnumerator OpenDoor()
    {
        isOpening = true;

        // Récupérer les rotations initiales des deux portes
        Quaternion leftStart = doorPivotL.localRotation;
        Quaternion rightStart = doorPivotR.localRotation;

        // Calculer les rotations finales
        Quaternion leftEnd = Quaternion.Euler(0, openAngleLeft, 0);
        Quaternion rightEnd = Quaternion.Euler(0, openAngleRight, 0);

        float elapsed = 0f;

        // Animer l'ouverture des deux portes
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);

            doorPivotL.localRotation =
                Quaternion.Slerp(leftStart, leftEnd, t);

            doorPivotR.localRotation =
                Quaternion.Slerp(rightStart, rightEnd, t);

            yield return null;
        }

        // Désactiver le visuel et le collider du mur
        if (wallBehindDoor != null)
        {
            MeshRenderer wallRenderer =
                wallBehindDoor.GetComponent<MeshRenderer>();

            if (wallRenderer != null)
                wallRenderer.enabled = false;

            Collider wallCollider =
                wallBehindDoor.GetComponent<Collider>();

            if (wallCollider != null)
                wallCollider.enabled = false;
        }

        // Désactiver les colliders des portes
        Collider[] doorColliders =
            GetComponentsInChildren<Collider>();

        foreach (Collider col in doorColliders)
        {
            col.enabled = false;
        }

        // Arrêter le chronomètre
        if (timerManager != null)
        {
            timerManager.StopTimer();
        }

        // Afficher le message de victoire
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        // Jouer le son de victoire
        if (victoryAudio != null)
        {
            victoryAudio.Play();
        }

        isOpening = false;
        isOpened = true;

        Debug.Log("Bravo ! Vous avez terminé le jeu !");
    }
}