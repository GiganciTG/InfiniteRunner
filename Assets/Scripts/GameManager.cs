using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Text scoreText;
    public TMP_Text coinsText;

    public float worldScrollingSpeed = 0.2f;
    public bool inGame;
    public GameObject resetButton;

    private float score;
    private int coins;


    void Start()
    {
        if (instance == null) { instance = this; }

        InitializeGame();
    }

    void InitializeGame()
    {
        inGame = true;
        
        if (PlayerPrefs.HasKey("Coins"))
        {
            coins = PlayerPrefs.GetInt("Coins");
        }
        else
        {
            coins = 0;
            PlayerPrefs.SetInt("Coins", 0);
        }

        UpdateOnScreenScore();
    }

    public void GameOver()
    {
        inGame = false;
        resetButton.SetActive(true);
    }

    void FixedUpdate()
    {
        if (!GameManager.instance.inGame) return;

        score += worldScrollingSpeed;
        UpdateOnScreenScore();
    }
    void UpdateOnScreenScore()
    {
        scoreText.text = score.ToString("0");
        coinsText.text = coins.ToString();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    public void CoinCollected(int value = 1)
    {
        coins += value;
        PlayerPrefs.SetInt("Coins", coins);
        UpdateOnScreenScore();
    }
}