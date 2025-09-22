using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleTree : MonoBehaviour
{
    [Header("Inscribed")]
    // Prefab for isntantiating apples
    public GameObject applePrefab;

    // speed at which the AppleTree moves
    public float speed = 1f;

    // prefab for branch
    public GameObject branchPrefab;
    // this will allow it to have a 12 frame percentage chance to drop
    [Range(0f,1f)] public float branchChance = 0.12f;

    // Distance where AppleTree turns around
    public float leftandRightEdge = 10f;

    // Chance that the AppleTree will change directions;
    public float changeDirChance = 0.1f;

    // Seconds between Apples instantiations
    public float appleDropDelay = 1f;

    void Start()
    {
        // Start dropping Apples
        Invoke("DropApple", 2f);
    }

    void DropApple(){
        // prefab chance to drop apple or branch
        GameObject prefabToDrop = (Random.value < branchChance) ? branchPrefab : applePrefab;

        GameObject obj = Instantiate<GameObject>(prefabToDrop);
        obj.transform.position = transform.position;
        Invoke( "DropApple", appleDropDelay);
    }


    void Update()
    {
        // Basic Movenment
        Vector3 pos = transform.position; 
        pos.x += speed * Time.deltaTime;
        transform.position = pos;
        // Changing direction
        if (pos.x < -leftandRightEdge){
            speed = Mathf.Abs(speed); // move right
        } else if (pos.x > leftandRightEdge) {
            speed = -Mathf.Abs(speed); // move left
            //  } else if (Random.value < changeDirChance)   {
        //    speed *= -1; // change direction 
        }
    }

    void FixedUpdate() {
        // random direction changes are now time-based due to FixedUpdates()
        if ( Random.value < changeDirChance) {
            speed *= -1; // change direction
        }
    }
}
