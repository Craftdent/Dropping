using UnityEngine;
using TMPro;

public class Manager : MonoBehaviour
{
    public static Manager instance;

    public TextMeshProUGUI scoreText;
    public Shooter playerShooter;

    void Awake()
    {
        if(instance == null) instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        if(playerShooter != null && scoreText != null)
        {
            scoreText.text = "Score: " + playerShooter.score;
        }

    }
}
