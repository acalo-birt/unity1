using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AparecerDesaparecer:MonoBehaviour
 {
    public GameObject foodPrefab;
    public float spawnInterval = 3f;
    public float foodLifetime = 5f;
    private Vector3 spawnAreaSize = new Vector3(-7f, 0f, -21f);

    private void Start()
    {
        StartCoroutine(SpawnFood());
    }

    private IEnumerator SpawnFood()
    {
        while (true)
        {
            Vector3 randomPosition = new Vector3
                (
                Random.Range(spawnAreaSize.x - 4, spawnAreaSize.x + 4),
                0f,
                Random.Range(spawnAreaSize.z - 4, spawnAreaSize.z + 4)
                );

            GameObject food = Instantiate(foodPrefab, randomPosition, Quaternion.identity);

            Destroy(food, foodLifetime);

            yield return new WaitForSeconds(spawnInterval);
        }
    }

}


