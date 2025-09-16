using UnityEngine;

public class Player_Collect : MonoBehaviour
{
    [SerializeField] private ScoreDatas _scoreData;

    public void UpdateScore(int value)
    {
        _scoreData.ScoreValue = Mathf.Clamp(_scoreData.ScoreValue+ value,min:0,max:_scoreData.ScoreValue+ value); // mathf clamp pour clamp avec la value, min et max
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
