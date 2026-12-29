using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jump = 3f;

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}
