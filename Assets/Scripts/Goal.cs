using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goal : MonoBehaviour
{
    // Start is called before the first frame update
    public bool hasReached = false;
    public GameManager gm;
    void Start()
    {
        gm = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
    }


    // Update is called once per frame
    void Update()
    {
    }
    void OnTriggerEnter(Collider other){
        if(other.gameObject.GetComponent<CapsuleController>()){
            gm.hasReachedLevelGoal = true;
        }
    }
}
