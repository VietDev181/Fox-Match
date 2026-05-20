using System.Collections.Generic;
using UnityEngine;

public class TrackGenerator : MonoBehaviour
{
    [SerializeField] private GameObject chunkPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float chunkLength = 20f;
    [SerializeField] private int chunksAhead = 4;
    [SerializeField] private int chunksBehind = 1;

    private readonly Queue<GameObject> active = new Queue<GameObject>();
    private float nextZ;

    private void Start()
    {
        nextZ = Mathf.Floor((player.position.z - chunkLength) / chunkLength) * chunkLength;
        for (int i = 0; i < chunksAhead + chunksBehind + 1; i++) SpawnChunk();
    }

    private void Update()
    {
        while (nextZ < player.position.z + chunksAhead * chunkLength) SpawnChunk();

        while (active.Count > 0 &&
               active.Peek().transform.position.z + chunkLength < player.position.z - chunksBehind * chunkLength)
        {
            Destroy(active.Dequeue());
        }
    }

    private void SpawnChunk()
    {
        var chunk = Instantiate(chunkPrefab, new Vector3(0f, 0f, nextZ), Quaternion.identity, transform);
        active.Enqueue(chunk);
        nextZ += chunkLength;
    }
}
