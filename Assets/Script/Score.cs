using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public static Score instance;

    [Header("Current Score")]
    [SerializeField] private TextMeshProUGUI _currentScoreText;
    [SerializeField] private TextMeshProUGUI _currentScoreOutline;

    [Header("High Score")]
    [SerializeField] private TextMeshProUGUI _highScoreText;
    [SerializeField] private TextMeshProUGUI _highScoreOutline;

    private int _score;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        SetCurrentScoreText(_score);
        SetHighScoreText(PlayerPrefs.GetInt("HighScore", 0));
    }

    public void UpdateScore()
    {
        _score++;
        SetCurrentScoreText(_score);
        UpdateHighScore();
    }

    private void UpdateHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (_score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", _score);
            SetHighScoreText(_score);
        }
    }

    private void SetCurrentScoreText(int value)
    {
        _currentScoreText.text = value.ToString();
        _currentScoreOutline.text = value.ToString();
    }

    private void SetHighScoreText(int value)
    {
        _highScoreText.text = value.ToString();
        _highScoreOutline.text = value.ToString();
    }
}
