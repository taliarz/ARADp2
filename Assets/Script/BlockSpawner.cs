using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Block trianglePrefab;
    [SerializeField] private Block rectanglePrefab;

    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float spawnDistance = 1.5f;
    [SerializeField] private float laneRange = 0.4f;

    [SerializeField, Range(0f, 1f)] private float rectangleChance = 0.3f;
    [SerializeField] private float triangleMinHalfSize = 0.1f;
    [SerializeField] private float triangleMaxHalfSize = 0.3f;
    [SerializeField] private float barMinHalfThickness = 0.05f;
    [SerializeField] private float barMaxHalfThickness = 0.15f;

    private float timer;

    private void Update()
    {
        if (!gameManager.IsPlaying) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnBlock();
            timer = spawnInterval;
        }
    }

    private void SpawnBlock()
    {
        Quaternion yaw = Quaternion.Euler(0f, gameManager.StartRotation.eulerAngles.y, 0f);
        Vector3 forward = yaw * Vector3.forward;
        Vector3 right = yaw * Vector3.right;

        Block prefab;
        Vector2 centre;
        Vector2 halfSize;
        BlockShape shape;
        

        if (Random.value < rectangleChance)
        {
            // Rectangles are only full-width bars at the top or bottom,
            // or full-height bars at the left or right edge
            float thickness = Random.Range(barMinHalfThickness, barMaxHalfThickness);
            float length = laneRange + 0.5f; // reaches past the edges so there's no gap to slip through

            if (Random.value < 0.5f)
            {
                float y = Random.value < 0.5f ? laneRange : -laneRange;
                centre = new Vector2(0f, y);
                halfSize = new Vector2(length, thickness);
            }
            else
            {
                float x = Random.value < 0.5f ? laneRange : -laneRange;
                centre = new Vector2(x, 0f);
                halfSize = new Vector2(thickness, length);
            }

            prefab = rectanglePrefab;
            shape = BlockShape.Rectangle;
        }
        else
        {
            // Triangles float in the play area, with a random size each time
            float size = Random.Range(triangleMinHalfSize, triangleMaxHalfSize);
            centre = new Vector2(Random.Range(-laneRange, laneRange), Random.Range(-laneRange, laneRange));
            halfSize = new Vector2(size, size);

            prefab = trianglePrefab;
            shape = BlockShape.Triangle;
        }

        Vector3 spawnPos = gameManager.StartPosition
                         + forward * spawnDistance
                         + right * centre.x
                         + Vector3.up * centre.y;

        // Triangles get a random roll in 90 degree steps. Rectangles are unchanged.
        Quaternion rotation = Quaternion.LookRotation(-forward, Vector3.up);
        if (shape == BlockShape.Triangle)
        {
            int quarterTurns = Random.Range(0, 4); // 0, 90, 180 or 270 degrees
            rotation *= Quaternion.Euler(0f, 0f, quarterTurns * 90f);
        }

        Block block = Instantiate(prefab, spawnPos, rotation);
        block.Init(gameManager, forward, centre, halfSize, shape);
    }
}