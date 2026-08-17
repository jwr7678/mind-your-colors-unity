using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Archived gameplay prototype, created in 2020.
public class CapsuleController : MonoBehaviour
{
    //Public variables

    // [SerializeField] GameObject explosionObject = null;
    public GameManager gm;
    private Transform playerCamera = null;
    [SerializeField] float mouseSensitivity = 3.0f;

    [SerializeField][Range(0.0f, 0.5f)] float moveSmoothTime = 0.3f;
    [SerializeField][Range(0.0f, 0.5f)] float mouseSmoothTime = 0.03f;
    public float walkSpeed = 6.0f;

    public float pushPower = 2.0f;
    [SerializeField] float gravity = -13.0f;

    float cameraPitch = 0f;
    float velocityY = 0.0f;
    CharacterController controller = null;

    private Vector2 currentDir = Vector2.zero;
    private Vector2 currentDirVelocity = Vector2.zero;

    private Vector2 currentMouseDelta = Vector2.zero;
    private Vector2 currentMouseDeltaVelocity = Vector2.zero;
    public bool flipPlayer = false;
    private bool hasDefaultOrientation = true;
    enum CapsuleColor {
        Red,
        Green,
        White
    }
    [SerializeField] CapsuleColor capsuleColor = CapsuleColor.White;

    //public bool isPlayer = false;
    public bool isLocked = false;
    bool onCeiling = false;

    private Vector3 camPosition;

    private Quaternion camRotation;



    void Start()
    {
        gm = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
        controller = GetComponent<CharacterController>();

        gameObject.tag = capsuleColor.ToString();
        ChangeColor(capsuleColor);
        if(capsuleColor != CapsuleColor.White){
            gm.AddColorCapsule();
        }
        playerCamera = Camera.main.transform;
        if(gameObject == playerCamera.parent.gameObject){
            hasCamera = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        camPosition = playerCamera.localPosition;
        camRotation = playerCamera.localRotation;
    }
    private bool isSelected = false;

    private bool hasCamera = false;

    // Update is called once per frame
    void Update()
    {
        if(!isLocked){
            UpdateMouseLook();
            UpdateMovement();

        }
        ApplyGravity();
        //if(Input.GetKeyDown(KeyCode.H)){
            //flipPlayer = true;
            //gravity = -1 * gravity;
            //print(velocityY);
        //}
        //FlipPlayer();

        UpdateSelectCapsule();
    }

    void FlipPlayer(){
        if(flipPlayer){
            flipPlayer = false;
            if(hasDefaultOrientation){
                transform.Rotate(Vector3.right * 180);
                hasDefaultOrientation = false;
            } else{
                transform.Rotate(Vector3.right * -180);
                hasDefaultOrientation = true;
            }
        }
    }
    void UpdateMouseLook(){
        if(hasCamera){
            Vector2 targetMouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

            currentMouseDelta = Vector2.SmoothDamp(currentMouseDelta, targetMouseDelta, ref currentMouseDeltaVelocity, mouseSmoothTime);

            cameraPitch -= currentMouseDelta.y * mouseSensitivity;

            cameraPitch = Mathf.Clamp(cameraPitch, -90f, 30f);

            playerCamera.localEulerAngles = Vector3.right * cameraPitch;

            transform.Rotate(Vector3.up * currentMouseDelta.x * mouseSensitivity);
        } else{
            Vector2 targetMouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

            currentMouseDelta = Vector2.SmoothDamp(currentMouseDelta, targetMouseDelta, ref currentMouseDeltaVelocity, mouseSmoothTime);
            transform.Rotate(Vector3.up * currentMouseDelta.x * mouseSensitivity);
        }

    }

    void UpdateMovement(){

        Vector2 targetDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        targetDirection.Normalize();

        currentDir = Vector2.SmoothDamp(currentDir, targetDirection, ref currentDirVelocity, moveSmoothTime);



        Vector3 velocity = (transform.forward * currentDir.y + transform.right * currentDir.x ) * walkSpeed + Vector3.up * velocityY;

        controller.Move(velocity * Time.deltaTime);
    }

    void ApplyGravity(){
        if(controller.isGrounded || onCeiling){
            velocityY = 0.0f;
        }
        velocityY += gravity * Time.deltaTime;
    }

    void OnControllerColliderHit(ControllerColliderHit hit){
        //print(hit.collider.tag);
        Rigidbody body = hit.collider.attachedRigidbody;
        //If no rigid body is detected
        if(body == null || body.isKinematic){
            return;
        }
        if(hit.moveDirection.y < -0.3){
            return;
        }
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        //body.velocity = pushDir * pushPower;
        body.AddForce(pushDir * pushPower);
    }

    void OnTriggerEnter(Collider other){
        //print("Trigger");
        //print(other.gameObject);
        if(other.gameObject.tag == "Ceiling"){
            //print("On Ceiling");
            onCeiling = true;

        }
        HandleColor(other.gameObject);
    }

    void OnTriggerExit(Collider other){
        if(other.gameObject.tag == "Ceiling"){
            onCeiling = false;
        }
    }


    void SelfDestruct(){
        //GameObject explosion = Instantiate(explosionObject, transform.position, Quaternion.identity);
        //explosion.GetComponent<ParticleSystem>().Play();
        if(capsuleColor != CapsuleColor.White){
            gm.RemoveColorCapsule();
        }
        if(playerCamera.parent.gameObject == gameObject){
            var coloredCapsules = GameObject.FindObjectsOfType<CapsuleController>();
            for(int i = 0; i < coloredCapsules.Length; i++){
                if(coloredCapsules[i].capsuleColor != CapsuleColor.White){
                    //print("Capsule Changed hands");
                    coloredCapsules[i].GiveMeCamera();
                    Destroy(gameObject);
                    return;
                }
            }
            gm.PlayerDied();
        }

        Destroy(gameObject);

        //Destroy(explosion, 2);
    }

    public void SetHighlighted(bool state){
        //print("TOGGLE Highlighted");
        isSelected = state;

    }

    //Handles the Selection options for this capsule
    void UpdateSelectCapsule(){
        if(isSelected){
            if(Input.GetMouseButtonDown(0)){
                isLocked = !isLocked;
            }
            if(Input.GetMouseButton(1)){
                if(capsuleColor != CapsuleColor.White){
                    GiveMeCamera();
                }
            }
        }
    }

    void HandleColor(GameObject other){
        CapsuleColor collisionColor;
        if(other.tag == "Red"){
            collisionColor = CapsuleColor.Red;
        } else if(other.tag == "Green"){
            collisionColor = CapsuleColor.Green;
        } else if(other.tag == "White"){
            return; //Nothing happens on white, so no check
        } else{
            return;
        }

        if(collisionColor != capsuleColor){
            if(capsuleColor == CapsuleColor.White){
                capsuleColor = collisionColor;
                ChangeColor(capsuleColor);
                gm.AddColorCapsule();
            } else{
                SelfDestruct();
            }
        }
    }

    void ChangeColor(CapsuleColor c){
        var capsuleRenderer = gameObject.GetComponent<Renderer>();
        switch(c){
            case CapsuleColor.Red:
                capsuleRenderer.material.SetColor("_Color", Color.red);
                break;
            case CapsuleColor.Green:
                capsuleRenderer.material.SetColor("_Color", Color.green);
                break;
            case CapsuleColor.White:
                capsuleRenderer.material.SetColor("_Color", Color.white);
                break;
        }

        gameObject.tag = c.ToString();
    }

    void GiveMeCamera(){
        isLocked = false;
        CapsuleController prevController = Camera.main.transform.parent.gameObject.GetComponent<CapsuleController>();
        prevController.UpdateHasCamera(false);
        Camera.main.transform.parent = gameObject.transform;
        Camera.main.transform.localPosition = camPosition;
        Camera.main.transform.localRotation = camRotation;
        UpdateHasCamera(true);
    }

    public void UpdateHasCamera(bool b){
        hasCamera = b;
    }
}
