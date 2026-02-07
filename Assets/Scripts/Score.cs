using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Score : MonoBehaviour
{
    private float elapsedTime = 0f;
    private float score = 0f;
    public float scoreMultiplier = 10f;
    public TextMeshProUGUI scoreText;
    public bool isGameOver = false;
    [SerializeField] private GameObject restartButton;

    private void Update()
    {
        if (!isGameOver)
        {
            elapsedTime += Time.deltaTime;
            score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
            scoreText.text = "Score: " + score;
            
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        restartButton.SetActive(true);
    }
    public void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
