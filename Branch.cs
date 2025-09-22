using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Branch : MonoBehaviour
{
 public float bottomY = -20f;
    // Update is called once per frame
    void Update()
    {
        // if a branch falls off-screen, just delete it
        if (transform.position.y < bottomY)
        {
            Destroy(gameObject);
        }

    }
}
