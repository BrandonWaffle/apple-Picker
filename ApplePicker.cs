using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ApplePicker : MonoBehaviour
{
    // in ApplePicker
    [Header("Inscribed")]
    public GameObject basketPrefab;
    public int numBaskets = 4;
    public float basketBottomY = -14f;
    public float basketSpacingY = 2f;
    public List<GameObject> basketList;


    void Start()
    {
        basketList = new List<GameObject>();
        for (int i = 0; i < numBaskets; i++)
        {
            GameObject tBasketGO = Instantiate<GameObject>(basketPrefab);
            Vector3 pos = Vector3.zero;
            pos.y = basketBottomY + (basketSpacingY * i);
            tBasketGO.transform.position = pos;
            basketList.Add(tBasketGO);
        }    
    }

    public void AppleMissed(){
        // destroy all of the falling apples
        GameObject[] appleArray=GameObject.FindGameObjectsWithTag("Apple");
        foreach(GameObject tempGO in appleArray){
            Destroy(tempGO);
        }
        // Destroy all of the falling branchs
        GameObject[] branchArray=GameObject.FindGameObjectsWithTag("Branch");
        foreach(GameObject tempGO in branchArray){
            Destroy(tempGO);
        }

    // destroy one of the basket
    // Get the index of the last basket in basketList
    int basketIndex = basketList.Count -1;
    // Get a refernce to that basket GameObject
    GameObject basketGO = basketList[basketIndex];
    // Remove the basket from the list and destroy the GameObject
    basketList.RemoveAt(basketIndex);
    Destroy(basketGO);

    // if there are no basket left, restart the game
    if(basketList.Count == 0)
    {
         if (GameManager.Instance != null)
         {
            GameManager.Instance.GameOver();
         }
         else {
            SceneManager.LoadScene("_Scene_0");
             }
        }
    }
}
        
    

