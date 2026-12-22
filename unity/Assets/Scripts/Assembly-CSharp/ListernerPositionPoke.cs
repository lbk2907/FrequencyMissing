using UnityEngine;

public class ListernerPositionPoke : MonoBehaviour
{
    public Transform listener;
    private Vector3 startPos;

    // 0xcd6464
    private void Awake()
    {
        startPos = new Vector3(0f, 0f, -6f);
    }

    // 0xcd6474
    private void Update()
    {
        if (Input.GetButton("Fire1"))
        {
            listener.position = GetComponent<Camera>().ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));
        }
        else
        {
            listener.position = startPos;
        }
    }
}
