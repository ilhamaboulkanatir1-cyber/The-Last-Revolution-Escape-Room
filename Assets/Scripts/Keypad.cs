using UnityEngine;

public class Keypad : MonoBehaviour, IInteractable
{
    // Code saisi par le joueur
    private string enteredCode = "";

    // Code secret
    private string secretCode = "2580";

    // Etat du Keypad
    private bool isActive = false;

    // Référence vers l'armoire principale
    public CabinetController cabinet;

    // Son de chaque touche du Keypad
    public AudioSource keypadClickAudio;

    // Son joué lorsque le code est correct
    public AudioSource correctAnswerAudio;

    void Start()
    {
        if (cabinet == null)
        {
            Debug.LogError("CabinetController non assigné !");
        }
        else
        {
            Debug.Log("Armoire principale connectée !");
        }
    }

    // Jouer le son d'une touche
    private void PlayClick()
    {
        if (keypadClickAudio != null)
        {
            keypadClickAudio.Play();
        }
    }

    // Activer ou désactiver le Keypad avec E
    public void Interact()
    {
        isActive = !isActive;

        if (isActive)
        {
            enteredCode = "";
            Debug.Log("Keypad activé ! Entrez le code.");
        }
        else
        {
            enteredCode = "";
            Debug.Log("Keypad désactivé.");
        }
    }

    void Update()
    {
        if (!isActive)
            return;

        // Lire les chiffres du clavier
        for (int i = 0; i <= 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + i) ||
                Input.GetKeyDown(KeyCode.Keypad0 + i))
            {
                if (enteredCode.Length < 4)
                {
                    enteredCode += i.ToString();
                    PlayClick();

                    Debug.Log("Code saisi : " + enteredCode);
                }
            }
        }

        // Valider avec Enter
        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            PlayClick();
            SubmitCode();
        }

        // Effacer le dernier chiffre avec Backspace
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            if (enteredCode.Length > 0)
            {
                enteredCode = enteredCode.Substring(
                    0, enteredCode.Length - 1);

                PlayClick();
                Debug.Log("Code saisi : " + enteredCode);
            }
        }

        // Désactiver le Keypad avec Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isActive = false;
            enteredCode = "";
            Debug.Log("Keypad désactivé.");
        }
    }

    // Vérifier le code secret
    private void SubmitCode()
    {
        if (enteredCode == secretCode)
        {
            Debug.Log("Code correct !");

            // Jouer le son de la bonne réponse
            if (correctAnswerAudio != null)
            {
                correctAnswerAudio.Play();
            }

            // Ouvrir l'armoire principale
            if (cabinet != null)
            {
                cabinet.OpenCabinet();

                // Désactiver le Keypad après le succès
                isActive = false;
            }
            else
            {
                Debug.LogError("CabinetController n'est pas assigné !");
            }
        }
        else
        {
            Debug.Log("Code incorrect ! Réessayez.");

            // Effacer le code sans désactiver le Keypad
            enteredCode = "";
        }
    }
}
