using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] GameObject obstablePrefab;
    [SerializeField] float obstacleSpawnTime = 2f;
    int obstaclesSpawned = 0;



    void Start()
    {
        StartCoroutine(ObstacleSpawnDelayed());
    }

    IEnumerator ObstacleSpawnDelayed()
    {

        while (true)
        {
            yield return new WaitForSeconds(obstacleSpawnTime);
            Instantiate(obstablePrefab, transform.position, Random.rotation);
            obstaclesSpawned++;
        }
        
    }
}
