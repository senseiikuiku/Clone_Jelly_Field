using DG.Tweening;
using UnityEngine;

public class DraggableBlock : MonoBehaviour
{
    private Vector3 zOffset; // Biến để lưu khoảng cách giữa vị trí chuột và vị trí của khối khi bắt đầu kéo
    private Vector3 originalPosition;
    private bool isDragging = false; // Biến để theo dõi trạng thái kéo thả

    private Vector3 lastPosition;
    private Vector3 velocity;

    [Header("Jelly Visual Settings")]
    [SerializeField] private Transform visualTransform;

    [Header("Physics Settings")]
    [Range(0.1f, 5f)]
    [SerializeField] private float jiggleIntensity = 1.5f;
    [Range(1f, 20f)]
    [SerializeField] private float returnSpeed = 8f;

    [Header("Style Animation")]
    [SerializeField] private Ease scaleUpEase = Ease.OutBack;
    [SerializeField] private Ease returnMoveEase = Ease.OutQuad;
    [SerializeField] private Ease jellyReleaseEase = Ease.OutElastic;

    public void SetOriginalPosition(Vector3 pos)
    {
        originalPosition = pos;
        transform.position = pos;
    }


    public void StartDrag()
    {
        if (isDragging) return;
        isDragging = true;

        // Tính toán zOffset để giữ khoảng cách giữa vị trí chuột và vị trí của khối khi bắt đầu kéo
        zOffset = Camera.main.WorldToScreenPoint(transform.position) - Input.mousePosition;
        lastPosition = transform.position;

        if (visualTransform != null)
        {
            visualTransform.DOComplete();
            visualTransform.DOScale(new Vector3(1.15f, 1.15f, 1.15f), 0.15f).SetEase(scaleUpEase);
        }
    }

    // Hàm này được gọi liên tục mỗi khi di chuyển chuột/ngón tay
    public void UpdateDrag()
    {
        if (!isDragging) return;

        // Cập nhật vị trí của khối dựa trên vị trí chuột/ngón tay
        Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, zOffset.z);
        Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint);

        // Đẩy nhẹ Z lên phía trước camera một chút để không bị đè dưới Grid nền
        curPosition.z = originalPosition.z - 0.5f;
        transform.position = curPosition;

        velocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;

        if (visualTransform != null)
        {
            float deformX = velocity.x * 0.005f * jiggleIntensity;
            float deformY = velocity.y * 0.005f * jiggleIntensity;

            deformX = Mathf.Clamp(deformX, -0.3f, 0.3f);
            deformY = Mathf.Clamp(deformY, -0.3f, 0.3f);

            Vector3 targetScale = new Vector3(1.15f + deformX, 1.15f - deformY, 1.15f);

            float targetTilt = -velocity.x * 0.05f * jiggleIntensity;
            targetTilt = Mathf.Clamp(targetTilt, -15f, 15f);

            // Áp dụng mượt mà vào Visual bằng Lerp để tránh bị giật hình
            visualTransform.localScale = Vector3.Lerp(visualTransform.localScale, targetScale, Time.deltaTime * returnSpeed * 2);

            Quaternion targetRotation = Quaternion.Euler(0, 0, targetTilt);
            visualTransform.localRotation = Quaternion.Lerp(visualTransform.localRotation, targetRotation, Time.deltaTime * returnSpeed * 2);
        }
    }

    private void Update()
    {
        if (visualTransform != null)
        {
            if (!isDragging)
            {
                // Trả Rotation về 0 khi không kéo
                visualTransform.localRotation = Quaternion.Lerp(visualTransform.localRotation, Quaternion.identity, Time.deltaTime * returnSpeed);
            }
            else if (velocity.magnitude < 0.1f)
            {
                // Nếu đang kéo nhưng chuột đứng im, trả visual về Scale chuẩn khi nhấc (1.15f) và Rotation về 0
                visualTransform.localScale = Vector3.Lerp(visualTransform.localScale, new Vector3(1.15f, 1.15f, 1.15f), Time.deltaTime * returnSpeed);
                visualTransform.localRotation = Quaternion.Lerp(visualTransform.localRotation, Quaternion.identity, Time.deltaTime * returnSpeed);
            }

            // Cập nhật liên tục vận tốc giảm dần đều
            velocity = Vector3.Lerp(velocity, Vector3.zero, Time.deltaTime * returnSpeed);
        }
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

            // Khi rớt lại vào khay, ép góc nghiêng về 0 ngay lập tức để thực hiện cú nảy chuẩn
            visualTransform.localRotation = Quaternion.identity;

            visualTransform.DOScale(new Vector3(0.85f, 0.85f, 0.85f), 0.08f)
                .OnComplete(() =>
                {
                    visualTransform.DOScale(Vector3.one, 0.25f).SetEase(jellyReleaseEase);
                });
        }
    }
}