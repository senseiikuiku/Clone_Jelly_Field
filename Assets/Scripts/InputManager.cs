using UnityEngine;

public class InputManager : MonoBehaviour
{
    private DraggableBlock currentTargetBlock;

    [Header("Raycast")]
    [SerializeField] private LayerMask blockLayerMask;

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, blockLayerMask))
            {
                DraggableBlock block = hit.collider.GetComponent<DraggableBlock>();

                if (block != null)
                {
                    currentTargetBlock = block;
                    currentTargetBlock.StartDrag(); // Bắt đầu kéo block
                }
            }
        }

        if (Input.GetMouseButton(0))
        {
            if (currentTargetBlock != null)
            {
                currentTargetBlock.UpdateDrag(); // Cập nhật vị trí của block khi kéo
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (currentTargetBlock != null)
            {
                currentTargetBlock.EndDrag(); // Kết thúc kéo block
                currentTargetBlock = null;
            }
        }
    }
}