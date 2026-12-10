using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private List<GameObject> _cans;
    private int _score = 0;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        _cans = new List<GameObject>(GameObject.FindGameObjectsWithTag("Cans"));

        if (scoreText == null)
        {
            GameObject scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null)
            {
                scoreText = scoreObj.GetComponent<TextMeshProUGUI>();
            }
        }

        if (scoreText != null)
        {
            scoreText.text = "Score: " + _score;
        }
    }

    public void TargetHit(GameObject go)
    {
        if (go == null) return;

        if (_cans.Contains(go))
        {
            _score += 10;
            _cans.Remove(go);
            Debug.Log("Score: " + _score);

            if (scoreText != null)
            {
                scoreText.text = "Score: " + _score;
            }

            Destroy(go, 5f);
        }
    }
}