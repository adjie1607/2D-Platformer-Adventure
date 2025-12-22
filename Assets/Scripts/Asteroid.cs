using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class Asteroid : MonoBehaviour
{
    public new Rigidbody2D rigidbody { get; private set; }
    public SpriteRenderer spriteRenderer { get; private set; }
    public Sprite[] sprites;

    public float size = 1f;
    public float minSize = 0.35f;
    public float maxSize = 1.65f;
    public float movementSpeed = 50f;
    public float maxLifetime = 30f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Tetapkan properti acak untuk membuat setiap asteroid terasa unik
        spriteRenderer.sprite = sprites[Random.Range(0, sprites.Length)];
        transform.eulerAngles = new Vector3(0f, 0f, Random.value * 360f);

        // Mengatur skala dan massa asteroid berdasarkan ukuran yang ditetapkan
         // fisikanya lebih realistis
        transform.localScale = Vector3.one * size;
        rigidbody.mass = size;

        // Hancurkan asteroid setelah mencapai umur maksimalnya
        Destroy(gameObject, maxLifetime);
    }

    public void SetTrajectory(Vector2 direction)
    {
        // Asteroid hanya membutuhkan kekuatan yang ditambahkan satu kali karena mereka tidak memilikinya
         // seret untuk menghentikannya bergerak
        rigidbody.AddForce(direction * movementSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            // Periksa apakah asteroid tersebut cukup besar untuk terbelah menjadi dua
             // (kedua bagian harus lebih besar dari ukuran minimum)
            if ((size * 0.5f) >= minSize)
            {
                CreateSplit();
                CreateSplit();
            }

            GameManager.Instance.OnAsteroidDestroyed(this);

            // Hancurkan asteroid saat ini karena akan digantikan oleh dua
             // asteroid baru atau cukup kecil untuk dihancurkan oleh peluru
            Destroy(gameObject);
        }
    }

    private Asteroid CreateSplit()
    {
        // Atur posisi asteroid baru agar sama dengan asteroid saat ini 
        // tetapi dengan sedikit offset agar mereka tidak muncul di dalam satu sama lain
        Vector2 position = transform.position;
        position += Random.insideUnitCircle * 0.5f;

        // Buat asteroid baru dengan ukuran setengah dari ukuran saat ini
        Asteroid half = Instantiate(this, position, transform.rotation);
        half.size = size * 0.5f;

        // Tetapkan lintasan acak
        half.SetTrajectory(Random.insideUnitCircle.normalized);

        return half;
    }

}
