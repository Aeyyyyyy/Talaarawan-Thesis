using UnityEngine;
using UnityEngine.UI;

public class InventoryDragController : MonoBehaviour
{
    public static InventoryDragController Instance;
    public Image ghostIcon;
    public int originalSlotIndex;

    public bool isDragging { get; private set; }
    void Awake()
    {
        Instance = this;
        //debugging checks if ghostIcon is assigned in the inspector
        if (ghostIcon == null)
        {
            Debug.LogError("InventoryDragController: ghostIcon is not assigned!");
        }

        ghostIcon.raycastTarget = false;
        ghostIcon.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        ForceResetDrag();
    }

    public void StartDrag(int index, Sprite icon)
    {
        //if no ghostIcon is assigned stops the drag process
        if (ghostIcon == null) return;
        //Gets the current slot index so that item can return to where it came from incase its drop somewhere invalid also overlay the ghost icon to the item being dragged
        originalSlotIndex = index;
        ghostIcon.sprite = icon;
        ghostIcon.gameObject.SetActive(true);

        isDragging = true;
    }

    public void UpdateDragPosition(Vector2 position)
    {
        if (ghostIcon == null) return;
        //tries to follow the mouse position when dragging
        ghostIcon.transform.position = position;
    }

    public void EndDrag()
    {
        ForceResetDrag();
    }

    public void ForceResetDrag()
    {
        isDragging = false;

        if (ghostIcon != null)
        {
            ghostIcon.gameObject.SetActive(false);
        }
    }
}
