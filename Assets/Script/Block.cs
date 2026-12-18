using UnityEngine;

public enum BlockShape { Rectangle, Triangle }

public class Block : MonoBehaviour
{
    [SerializeField] private float speed = 1.0f;

    private GameManager gameManager;
    private Vector3 forward;
    private bool resolved;

    public void Init(GameManager manager, Vector3 forwardDirection, Vector2 blockCentre, Vector2 blockHalfSize, BlockShape blockShape)
    {
        gameManager = manager;
        forward = forwardDirection;

        // Thin depth so the wide face points at the player
        float depth = Mathf.Min(blockHalfSize.x, blockHalfSize.y) * 0.6f;
        transform.localScale = new Vector3(blockHalfSize.x * 2f, blockHalfSize.y * 2f, depth * 2f);
    }

    private void Update()
    {
        if (resolved || gameManager == null) return;

        transform.position -= forward * speed * Time.deltaTime;

        // The block has gone past the player without touching them, so it's a dodge
        float depthFromPlayer = Vector3.Dot(transform.position - gameManager.PlayerPosition, forward);
        if (depthFromPlayer <= 0f)
        {
            resolved = true;
            gameManager.AddDodge();
            Destroy(gameObject);
        }
    }

    // Unity calls this when the block's collider touches another trigger
    private void OnTriggerEnter(Collider other)
    {
        if (resolved || !other.CompareTag("Player")) return;

        resolved = true;
        gameManager.TakeHit();
        Destroy(gameObject);
    }
}