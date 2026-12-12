using UnityEngine;

public class MissionManager : MonoBehaviour
{
    [Header("Mission Panel")]
    public GameObject missionPanel;

    // Afficher les missions
    public void OpenMissions()
    {
        missionPanel.SetActive(true);
    }

    // Fermer les missions
    public void CloseMissions()
    {
        missionPanel.SetActive(false);
    }
}