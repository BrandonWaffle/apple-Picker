using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour

{
   public static GameManager Instance {get; private set;}

   [Header("UI (assign in Inspector)")]
   public GameObject startPanel; // panel with start button 
   public GameObject gameOverPanel; // Panel with restart button 
   public Text roundText; // Top-Center label


   [Header("Rounds (score threshholds)")]
   public int round2Score = 500;
   public int round3Score = 1000;
   public int round4Score = 1500;


   [Header("Runtime")]
   public int currentRound = 1;
   private bool gameRunning = false;

   void Awake()
   {

    if(Instance == null) Instance = this;
    else { Destroy(gameObject); return; }

    // Start paused on the screen
    if(startPanel) startPanel.SetActive(true);
    if(gameOverPanel) gameOverPanel.SetActive(false);
    SetRoundLabel("Round 1");
    Time.timeScale = 0f;

   }

   // Called by start button
   public void StartGame()
   {
        gameRunning = true;
        currentRound = 1;
        SetRoundLabel("Round 1");

        // Optional: reset score text if you want a clean start
        var sc = FindObjectOfType<ScoreCounter>();
        if (sc) sc.score = 0;


        if(startPanel) startPanel.SetActive(false);
        if(gameOverPanel) gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
   }

   // call this when score changes
   public void OnScoreChanged(int newScore)
   {
        if(!gameRunning) return;

        int newRound = 1;
        if(newScore >= round4Score) newRound = 4;
        else if (newScore >= round3Score) newRound = 3;
        else if (newScore >= round2Score) newRound = 2;

        if (newRound != currentRound){
            currentRound = newRound;
            SetRoundLabel($"Round {currentRound}");

        }
   }
        // Call this when the player dies / catches a branc/ runs out of basket
        public void GameOver()
        {
            if (!gameRunning) return;
            gameRunning = false;
            Time.timeScale = 0f;
            SetRoundLabel("Game Over");
            if(gameOverPanel) gameOverPanel.SetActive(true);
        }

        // called by restart button
        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void SetRoundLabel(string text){
            if(roundText != null)
            {
                roundText.alignment = TextAnchor.UpperCenter;
                roundText.text = text;
            }
        }
}
