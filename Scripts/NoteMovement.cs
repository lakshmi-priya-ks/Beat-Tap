using UnityEngine;

public class NoteMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (transform.position.y < -6)
        {
            GameManager.instance.Miss();
            Destroy(gameObject);
        }
    }
}