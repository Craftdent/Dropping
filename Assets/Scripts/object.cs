using UnityEngine;
using UnityEngine.SceneManagement;

public class objest : MonoBehaviour
{
    private Shooter shooter;
    private float spawnTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shooter = Object.FindFirstObjectByType<Shooter>();
        spawnTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < -5)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
        if(shooter != null)
        {
            if(shooter.score > 0 && shooter.score % 50 == 0 && Time.time - spawnTime > 1.5f)
            {
                Destroy(gameObject);
            }
        }
    }


}
