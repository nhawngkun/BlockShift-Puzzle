using UnityEngine;

public class Box : MonoBehaviour
{
    private void OnMouseDown()
    {
        transform.parent.GetComponent<Tray>().Down();
        Debug.Log("Box clicked");
    }

    private void OnMouseDrag()
    {
        transform.parent.GetComponent<Tray>().Drag();
        Debug.Log("Box dragged");
    }

    private void OnMouseUp()
    {
        transform.parent.GetComponent<Tray>().Up();
        Debug.Log("Box released");
    }
}