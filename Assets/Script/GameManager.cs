using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private GameObject _gameOverCanvas;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        } 

        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        _gameOverCanvas.SetActive(true);
    }

    public void RestartGame()
    {
           SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
