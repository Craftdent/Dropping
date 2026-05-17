using UnityEngine;

public class BackGround : MonoBehaviour
{
    public float Speed;
    public MeshRenderer mesh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        mesh.material.mainTextureOffset += new Vector2(Speed * Time.deltaTime, Speed * Time.deltaTime);
    }
}
