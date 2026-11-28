using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Scene_MessHall4 : MonoBehaviour
{
    public GameObject[] microwaveGoodies = new GameObject[]{};

    void Start(){
        // dunno if i'm going to leave these visible, so set both states
        int jars = Bookkeeper.bk.getJarCount();
        for (int i=0; i< microwaveGoodies.Length; i++){
            if (i < jars){
                microwaveGoodies[i].SetActive(true);
            }
            else{
                microwaveGoodies[i].SetActive(false);
            }
        }
    }
}