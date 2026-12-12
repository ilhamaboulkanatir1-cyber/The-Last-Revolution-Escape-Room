using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Paramètres de la caméra")]
    public float sensitivity = 100f;

    private float rotationX = 0f;

    void Start()
    {
        // Bloquer le curseur au centre de l'écran
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Récupérer le mouvement de la souris
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // Calculer la rotation verticale de la caméra
        rotationX -= mouseY;

        // Limiter la rotation verticale pour éviter un retournement
        rotationX = Mathf.Clamp(rotationX, -80f, 80f);

        // Appliquer la rotation verticale à la caméra
        transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

        // Appliquer la rotation horizontale au joueur
        transform.parent.Rotate(Vector3.up * mouseX);
    }
}