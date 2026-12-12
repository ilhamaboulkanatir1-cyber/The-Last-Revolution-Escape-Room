using UnityEngine;
using System.Collections;

public class CabinetController : MonoBehaviour
{
    [Header("Portes de l'armoire")]
    public Transform[] doors;

    [Header("Paramètres d'ouverture")]
    public float openAngle = 90f;
    public float openDuration = 1f;

    private Quaternion[] closedRotations;
    private bool isOpen = false;

    void Start()
    {
        // Sauvegarder les rotations initiales des portes
        closedRotations = new Quaternion[doors.Length];

        for (int i = 0; i < doors.Length; i++)
        {
            closedRotations[i] = doors[i].localRotation;
        }
    }

    public void OpenCabinet()
    {
        if (!isOpen)
        {
            isOpen = true;
            StartCoroutine(OpenDoors());
        }
    }

    IEnumerator OpenDoors()
    {
        float elapsedTime = 0f;

        Quaternion[] targetRotations = new Quaternion[doors.Length];

        // Calculer les rotations finales
        for (int i = 0; i < doors.Length; i++)
        {
            float angle = openAngle;

            // Ouvrir cabinet_door_04 dans le sens négatif
            if (doors[i].name == "cabinet_door_04")
            {
                angle = -openAngle;
            }

            targetRotations[i] = closedRotations[i] *
                Quaternion.Euler(0f, angle, 0f);
        }

        // Animer l'ouverture des portes
        while (elapsedTime < openDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsedTime / openDuration);

            for (int i = 0; i < doors.Length; i++)
            {
                doors[i].localRotation = Quaternion.Slerp(
                    closedRotations[i],
                    targetRotations[i],
                    progress
                );
            }

            yield return null;
        }

        // Appliquer les rotations finales
        for (int i = 0; i < doors.Length; i++)
        {
            doors[i].localRotation = targetRotations[i];
        }
    }
}