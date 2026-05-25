using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public float spawnHeight = 8f;
    public float raycastDistance = 50f;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (GameManager.Instance != null && GameManager.Instance.currentAttempts <= 0)
                return;

            SpawnBall();
        }
    }

    void SpawnBall()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance))
        {
            Vector3 spawnPos = hit.point + Vector3.up * spawnHeight;
            Instantiate(ballPrefab, spawnPos, Quaternion.identity);
            GameManager.Instance.UseAttempt();
        }
    }
}