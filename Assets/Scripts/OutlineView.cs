using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutlineView : MonoBehaviour
{
    public Camera cam;
    public float dist;

    private OutlineController prevController;
    private OutlineController currentController;

    //public Transform crosshair;

    private void Update()
    {
        HandleLookAtRay();
    }

    private void HandleLookAtRay()
    {
        //Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, dist))
        {
            //if (hit.collider.CompareTag("Select"))
            if(hit.collider.gameObject.GetComponent<CapsuleController>() || hit.collider.CompareTag("Select"))
            {
                currentController = hit.collider.GetComponent<OutlineController>();

                if(prevController != currentController)
                {
                    HideOutline();

                    ShowOutline();
                }

                prevController = currentController;
            }
            else
            {
                HideOutline();
            }
        }
        else
        {
            HideOutline();
        }
    }

    private void ShowOutline()
    {
        if (currentController != null)
        {
            currentController.ShowOutline();
        }
    }

    private void HideOutline()
    {
        if (prevController != null)
        {
            prevController.HideOutline();
            prevController = null;
        }
    }
}
