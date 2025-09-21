using UnityEngine;
using UnityEngine.UI; // Required when Using UI elements.
using TMPro; // Required when Using TextMeshPro UI elements.

public class StartGame : MonoBehaviour
{
    public GameObject startPanel; // assign StartPanel in Inspector

    void Awake()
    {
        if (startPanel) startPanel.SetActive(true);
        Time.timeScale = 0f;   // pause gameplay until Start is clicked
    }

    public void OnStartClicked()
    {
        if (startPanel) startPanel.SetActive(false);
        Time.timeScale = 1f;   // resume gameplay
    }
}
