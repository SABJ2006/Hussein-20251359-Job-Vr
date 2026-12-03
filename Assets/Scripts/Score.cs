using UnityEngine;
using TMPro;
public class Score : MonoBehaviour
{
    public static Score Instance;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI HighscoreText;
    int score = 0;
    void Awake() => Instance = this;
    void Start()
    {
        LoadHighScore();
    }
    public void addScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }
    
    public void CheckAndSaveHighScore()
    {
        float hs = PlayerPrefs.GetFloat("HighScore", 0f);
        if (score > hs)
        {
            PlayerPrefs.SetFloat("HighScore", score);
            HighscoreText.text = "High Score: " + score;
        }
    }
    void LoadHighScore()
    {
        float hs = PlayerPrefs.GetFloat("HighScore", 0f);
        HighscoreText.text = "High Score: " + hs;
    }
}
