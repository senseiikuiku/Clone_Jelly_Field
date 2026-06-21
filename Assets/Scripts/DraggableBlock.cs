using DG.Tweening;
using UnityEngine;

public class DraggableBlock : MonoBehaviour
{
    private Vector3 zOffset; // Biến để lưu khoảng cách giữa vị trí chuột và vị trí của khối khi bắt đầu kéo
    private Vector3 originalPosition;
    private bool isDragging = false; // Biến để theo dõi trạng thái kéo thả

    [Header("Jelly Visual Settings")]
    [SerializeField] private Transform visualTransform;

    [Header("Style Animation")]
    [SerializeField] private Ease scaleUpEase = Ease.OutBack;
    [SerializeField] private Ease returnMoveEase = Ease.OutQuad;
    [SerializeField] private Ease jellyReleaseEase = Ease.OutElastic;

    private void Start()
    {
        originalPosition = transform.position;
    }


    public void StartDrag()
    {
        if (isDragging) return;
        isDragging = true;

        // Tính toán zOffset để giữ khoảng cách giữa vị trí chuột và vị trí của khối khi bắt đầu kéo
        zOffset = Camera.main.WorldToScreenPoint(transform.position) - Input.mousePosition;

        if (visualTransform != null)
        {
            visualTransform.DOComplete();
            visualTransform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.15f).SetEase(scaleUpEase);
        }
    }

    // Hàm này được gọi liên tục mỗi khi di chuyển chuột/ngón tay
    public void UpdateDrag()
    {
        if (!isDragging) return;

        // Cập nhật vị trí của khối dựa trên vị trí chuột/ngón tay
        Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, zOffset.z);
        Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint);
        transform.position = curPosition;
    }

    // Hàm này được gọi khi buông tay
    public void EndDrag()
    {
        if (!isDragging) return;
        isDragging = false;

        // Bay về vị trí cũ ở khay chờ
        transform.DOMove(originalPosition, 0.25f).SetEase(returnMoveEase);

        if (visualTransform != null)
        {
            visualTransform.DOComplete();
            visualTransform.DOScale(new Vector3(0.9f, 0.9f, 0.9f), 0.1f)
                .OnComplete(() =>
                {
                    visualTransform.DOScale(Vector3.one, 0.15f).SetEase(jellyReleaseEase);
                });
        }
    }
}