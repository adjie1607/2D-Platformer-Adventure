using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public new Rigidbody2D rigidbody { get; private set; }
    public float speed = 500f;
    public float maxLifetime = 10f;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    public void Shoot(Vector2 direction)
    {
        // Peluru hanya membutuhkan kekuatan untuk ditambahkan satu kali karena tidak memilikinya
         // seret untuk menghentikannya bergerak
        rigidbody.AddForce(direction * speed);

        // Hancurkan peluru setelah mencapai umur maksimalnya
        Destroy(gameObject, maxLifetime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Hancurkan peluru segera setelah bertabrakan dengan apa pun
        Destroy(gameObject);
    }

}
