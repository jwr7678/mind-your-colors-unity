using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutlineController : MonoBehaviour
{
    private MeshRenderer renderer;

    public float maxOutlineWidth = 0.04f;

    public Color OutlineColor;



    private void Start()
    {
        renderer = GetComponent<MeshRenderer>();
    }

    public void ShowOutline()
    {

        foreach (var mat in renderer.materials)
        {

            mat.SetFloat("_OutlineWidth", maxOutlineWidth);
            mat.SetColor("_OutlineColor", OutlineColor);
            gameObject.SendMessage("SetHighlighted", true);

        }
    }

    public void HideOutline()
    {
        foreach (var mat in renderer.materials)
        {
            mat.SetFloat("_OutlineWidth", 0f);
            gameObject.SendMessage("SetHighlighted", false);
        }
    }
}
