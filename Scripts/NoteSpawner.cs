using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    public GameObject notePrefab;

    public float spawnInterval = 1f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnNote), 1f, spawnInterval);
    }

    void SpawnNote()
    {
        Vector3 spawnPos = new Vector3(0, 6, 0);
        Instantiate(notePrefab, spawnPos, Quaternion.identity);
    }
}