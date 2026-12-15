using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;

    private void OnEnable()
    {
        BowlingManager.Instance.Score.AddListener(RefreshScoreText);
    }
    
    private void RefreshScoreText(int score)
    {
        _scoreText.text = $"Score : {score}";
    }
}
