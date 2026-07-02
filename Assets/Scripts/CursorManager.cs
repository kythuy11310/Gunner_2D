using UnityEngine;

public class CursorManager : MonoBehaviour
{
   [SerializeField] private Texture2D cursorNormal;
    [SerializeField] private Texture2D cursorShot;
    [SerializeField] private Texture2D cursorReload;
    private Vector2 hotSpot = new Vector2(16, 48);
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Cursor.SetCursor(cursorShot, hotSpot, CursorMode.Auto);
        }
        else if (Input.GetMouseButton(1))
        {
            Cursor.SetCursor(cursorReload, hotSpot, CursorMode.Auto);
        }
        else
        {
            Cursor.SetCursor(cursorNormal, hotSpot, CursorMode.Auto);
        }
    }
}
