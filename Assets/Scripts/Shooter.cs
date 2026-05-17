using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Shooter : MonoBehaviour
{
    public float speed;
    public GameObject[] gameObjects;
    public int score = 0;
    public Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");

        transform.Translate(new Vector3(h * Time.deltaTime * speed, 0, 0));

        spawner();
    }

    void spawner()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger("State");
            GameObject randomObject = gameObjects[Random.Range(0, gameObjects.Length)];
            Instantiate(randomObject, transform.position, Quaternion.identity);
            score++;
        }
    }

    
}
