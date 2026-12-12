using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Paramètres du joueur")]
    public float speed = 5f;

    [Header("Paramètres de gravité")]
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        // Récupérer le composant CharacterController
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Lire les entrées du clavier
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Calculer la direction du déplacement
        Vector3 direction = transform.right * horizontal
                          + transform.forward * vertical;

        // Éviter une vitesse diagonale supérieure
        direction = Vector3.ClampMagnitude(direction, 1f);

        // Appliquer le déplacement horizontal
        controller.Move(direction * speed * Time.deltaTime);

        // Maintenir le joueur au sol
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Appliquer la gravité
        velocity.y += gravity * Time.deltaTime;

        // Appliquer le déplacement vertical
        controller.Move(velocity * Time.deltaTime);
    }
}