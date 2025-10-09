using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    public void UpdateScore(int Newscore)
    {
        _scoreText.text = "Score : " + Newscore.ToString();
        // ou _scoreText.text = $"Score : {Newscore.ToString()}";
    }
    private void Start()
    {
        UpdateScore(0);
    }
    private void OnEnable()
    {
        Player_Collect.OnTargetCollected += UpdateScore;
    }
    private void OnDisable()
    {
        Player_Collect.OnTargetCollected -= UpdateScore;
    }
}

