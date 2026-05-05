using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject Character;
    public Transform spawnposition;
    public Transform playerposition;

    [Header("Spawn Setting")]
    [SerializeField] protected float spawndelay = 2f;
    [SerializeField] protected float spawninterval = 3f;

    void Start()
    {
        InvokeRepeating(nameof(Spawner), spawndelay, spawninterval);
    }

    void Spawner()
    {
         Vector2 direction = new Vector2(playerposition.position.x + 10, playerposition.position.y);

        Instantiate(Character, direction, Quaternion.identity);
    }
}