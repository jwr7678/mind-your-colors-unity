using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlPanel : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] Transform capsulePrefab;
    private Transform pod;
    private bool isSelected = false;

    private bool noObstructions;

    private LayerMask m_LayerMask;

    public Vector3 offset;

    public Vector3 offsetScale = new Vector3(1,1,1);
    bool m_Started;

    OutlineController myOutlineController;
    public GameManager gm;
    private bool deactivateSpawner;
    void Start()
    {
        pod = gameObject.transform.parent.Find("Pod");
        m_LayerMask = gameObject.layer;
        m_Started = true;
        myOutlineController = gameObject.GetComponent<OutlineController>();
        myOutlineController.OutlineColor = Color.green;
        gm = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
        deactivateSpawner = false;
        //podFloor = gameObject.transform.parent.Find("Pod");

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        InteractWithPanel();
    }

    public void InteractWithPanel(){
        //Collider[] hitColliders = Physics.OverlapBox(spawnZone)
        if(isSelected){
            CheckForSpawns();
            if(!deactivateSpawner){
                CheckCollisions();
                if(noObstructions){
                    if(Input.GetMouseButtonDown(0)){
                        SpawnCapsule();
                    }
                }
            }

        }
    }

    void CheckCollisions(){
        Collider[] hitColliders = Physics.OverlapBox(pod.transform.position + offset, Vector3.Scale(pod.transform.localScale, offsetScale)/2, Quaternion.identity, m_LayerMask);
        if(hitColliders.Length == 0){

            if(noObstructions != true){
                noObstructions = true;
                myOutlineController.OutlineColor = Color.green;
                myOutlineController.ShowOutline();
            }

        } else{
            if(noObstructions != false){
                noObstructions = false;
                myOutlineController.OutlineColor = Color.red;
                myOutlineController.ShowOutline();
            }

        }

        // int i = 0;
        // //Check when there is a new collider coming into contact with the box
        // while (i < hitColliders.Length)
        // {
        //     //Output all of the collider names
        //     Debug.Log("Hit : " + hitColliders[i].name + i);
        //     //Increase the number of Colliders in the array
        //     i++;

        // }
    }

    public void SetHighlighted(bool b){
        isSelected = b;
    }

    // void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.red;
    //     //Check that it is being run in Play Mode, so it doesn't try to draw this in Editor mode
    //     if (m_Started)
    //         //Draw a cube where the OverlapBox is (positioned where your GameObject is as well as a size)
    //         Gizmos.DrawWireCube(pod.transform.position + offset, Vector3.Scale(pod.transform.localScale, offsetScale));
    // }

    void SpawnCapsule(){
        if(gm.getRemainingSpawnCount() > 0){
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(gm.currentLevel.levelName));
            Instantiate(capsulePrefab, pod.transform.position + offset, Quaternion.identity, transform.parent.parent);
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Menus"));
            gm.SpendSpawn();
        }

    }

    void CheckForSpawns(){
        if(deactivateSpawner){
            return;
        }
        if(gm.getRemainingSpawnCount() > 0){
            deactivateSpawner = false;
        } else{
            deactivateSpawner = true;
            myOutlineController.OutlineColor = Color.red;
            myOutlineController.ShowOutline();
        }
    }
}
