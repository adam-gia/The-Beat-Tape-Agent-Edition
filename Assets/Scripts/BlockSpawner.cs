using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{

    public GameObject[] blocks;
    public float blockLength = 16f;

    private List<GameObject> spawnedBlocks = new List<GameObject>();
    public void SpawnBlocks()
    {
        foreach (GameObject block in spawnedBlocks)
        {
            Destroy(block);
        }

        spawnedBlocks.Clear();

        List<GameObject> shuffled = new List<GameObject>(blocks);

        for (int i = 0; i < shuffled.Count; i++)
        {
            int randomIndex = Random.Range(i, shuffled.Count);

            GameObject temp = shuffled[i];
            shuffled[i] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }

        // LOCAL position inside each environment
        Vector3 spawnPos = new Vector3(2f, 0f, 10f);

        foreach (GameObject block in shuffled)
        {
            GameObject b = Instantiate(block, transform);

            // Set local position
            b.transform.localPosition = spawnPos;
            b.transform.localRotation = Quaternion.identity;

            spawnedBlocks.Add(b);

            spawnPos += Vector3.forward * blockLength;
        }
    }

}
