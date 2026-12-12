using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class MonsterSpawnSystem : MonoBehaviour
{
    [SerializeField]
    private GameObject monsterPrefab;

    [SerializeField]
    private float spawnInterval = 5f;
    public float SpawnRangeX = 5f;
    public float SpawnRangeZ = 6f;

    void Start()
    {
        StartCoroutine(SpawnMonster(monsterPrefab));
    }

   
    private IEnumerator SpawnMonster(GameObject monster)
    {
        yield return new WaitForSeconds(spawnInterval);
        GameObject newMonster = Instantiate(monster, new Vector3(Random.Range(-SpawnRangeX, SpawnRangeX), 0, Random.Range(-SpawnRangeZ, SpawnRangeZ)), Quaternion.identity);
        StartCoroutine(SpawnMonster(monster));
    }
}
