using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameMan : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text roundLabel;         // Drag your RoundLabel (TMP) here
    public GameObject gameOverPanel;    // Drag your GameOverPanel here
    public TMP_Text gameOverReasonText; // (Optional) TMP text under GameOverPanel to show reason

    [Header("Rounds")]
    public int totalRounds = 4;         // matches your 4 baskets
    private int currentRound = 1;

    [Header("Behavior")]
    public bool pauseOnGameOver = true; // freeze gameplay when game over

    void Start()
    {
        if (gameOverPanel) gameOverPanel.SetActive(false);
        SetRound(1); // show "Round 1" at start
    }

    // Called by ApplePicker after each missed apple
    public void OnBasketsChanged(int basketsRemaining, int totalBaskets)
    {
        // Convert baskets remaining (4..1) into rounds (1..4)
        currentRound = Mathf.Clamp(totalBaskets - basketsRemaining + 1, 1, totalBaskets);
        SetRound(currentRound);

        if (basketsRemaining <= 0)
        {
            ShowGameOver("Out of baskets!");
        }
    }

    // Called by Basket when a Branch is caught
    public void OnBranchCaught()
    {
        ShowGameOver("Caught a branch!");
    }

    public void RestartCurrentScene()
    {
        Time.timeScale = 1f; // unpause if we paused on game over
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.name);
    }

    private void SetRound(int round)
    {
        if (roundLabel != null)
            roundLabel.text = $"Round {round}";
    }

    private void ShowGameOver(string reason = null)
    {
        // Update label
        if (roundLabel != null)
            roundLabel.text = "Game Over";

        // Optional reason text
        if (gameOverReasonText != null)
            gameOverReasonText.text = string.IsNullOrEmpty(reason) ? "" : reason;

        // Show panel
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Pause gameplay if desired (UI still works)
        if (pauseOnGameOver)
            Time.timeScale = 0f;
    }
}
