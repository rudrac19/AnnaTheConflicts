using System.Collections.Generic;
using UnityEngine;

public class KeyRandomizer : MonoBehaviour
{
    public List<GameObject> points = new List<GameObject>();
    /*order:
        index 0-3: Out in the open points
        index 4-7: Chests points
        index 8-14: Barrel points
    */

    public List<GameObject> keysToBePlaced = new List<GameObject>();
    /* go in order:
        index 0 -> Axe
        index 1 -> Chest Key
        index 2-5 -> Color Key
    */

    private void Start(){
        for (int i = 0; i<keysToBePlaced.Count; i++){
            int randomIndex;
            if (i == 0){
                randomIndex = Random.Range(0,4);
                
            } else if (i == 1){
                int x = Random.Range(0,2);
                if (x == 0){
                    randomIndex = Random.Range(0,3);
                } else {
                    randomIndex = Random.Range(7,13);
                }
            } else {
                randomIndex = Random.Range(0,points.Count);
            }
            keysToBePlaced[i].transform.SetParent(points[randomIndex].transform);
            if (randomIndex<4){
                keysToBePlaced[i].transform.localPosition =  new Vector3(0f, 0f, 0f);
            } else {
                keysToBePlaced[i].transform.localPosition =  new Vector3(0f, 1f, 0f);
            }
            
            points.RemoveAt(randomIndex);
            
            
        }
    }
}
