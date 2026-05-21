using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public LayerMask noteLayer;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Collider2D hit = Physics2D.OverlapBox(
                new Vector2(0, -3.5f),
                new Vector2(5, 1),
                0,
                noteLayer
            );

            if (hit != null)
            {
                GameManager.instance.Hit();
                Destroy(hit.gameObject);
            }
            else
            {
                GameManager.instance.Miss();
            }
        }
    }
}