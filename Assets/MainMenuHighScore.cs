using UnityEngine;
using TMPro;

public class MainMenuHighScore : MonoBehaviour
{
    TextMeshProUGUI text;
    
    void Start()
    {
        Debug.Log(GameManager.highscore);
        text = GetComponent<TextMeshProUGUI>();
        if (GameManager.highscore == 0) text.text = "No score set for this session!";
        else text.text = "This session's high score: " + (GameManager.highscore - GameManager.highscore % 0.1).ToString();
    }

    
    
}
