using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject itemPrefab;
    public int itemCount = 5;
    public float spawnRange = 5f;
    public float minDistanceFromPlayer = 2f;
    public float checkRadius = 1f;
    public Transform player;
    void Start()
    {

        for (int i = 0; i < itemCount; i++)
        {
            Vector3 spawnPosition;
            do
            {
                float randomX = Random.Range(-spawnRange, spawnRange);
                float randomZ = Random.Range(-spawnRange, spawnRange);
                spawnPosition = new Vector3(randomX, 1, randomZ);
            } 
            while (Vector3.Distance(spawnPosition, player.position) < minDistanceFromPlayer || Physics.CheckSphere(spawnPosition, checkRadius));

            Instantiate(itemPrefab, spawnPosition, Quaternion.identity);
        }
        
    }

   
}
