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

    void Start()
    {
        StartCoroutine(SpawnMonster(monsterPrefab));
    }

   
    private IEnumerator SpawnMonster(GameObject monster)
    {
        yield return new WaitForSeconds(spawnInterval);
        GameObject newMonster = Instantiate(monster, new Vector3(Random.Range(-5f, 5), 0, Random.Range(-6f, 6)), Quaternion.identity);
        StartCoroutine(SpawnMonster(monster));
    }
}
