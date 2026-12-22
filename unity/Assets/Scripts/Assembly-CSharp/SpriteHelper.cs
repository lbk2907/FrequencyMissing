using UnityEngine;

public class SpriteHelper : MonoBehaviour
{
    public string sortingLayer;
    public int sortingOrder;

    // 0xcf3584
    private void Awake()
    {
        FixOrder();
    }

    // 0xcf3588
    [ContextMenu("FixOrder")]
    private void FixOrder()
    {
        if (GetComponent<Renderer>() != null)
        {
            GetComponent<Renderer>().sortingLayerName = sortingLayer;
            GetComponent<Renderer>().sortingOrder = sortingOrder;
        }
    }
}
