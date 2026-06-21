using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private float rows = 5;
    [SerializeField] private float columns = 5;
    [SerializeField] private float cellSize = 1f;

    [Header("Prefabs")]
    [SerializeField] private GameObject cellPrefab;

    private void Start()
    {
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        // Tính toán vị trí gốc để căn giữa lưới
        Vector3 originOffset = new Vector3((columns - 1) * cellSize / 2f, (rows - 1) * cellSize / 2f, 0);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                // Tính toán vị trí của ô hiện tại
                Vector3 cellPosition = new Vector3(c * cellSize, r * cellSize, 0) - originOffset;

                // Sinh ra ô nền
                GameObject newCell = Instantiate(cellPrefab, cellPosition, Quaternion.identity, transform);
                newCell.name = $"Cell_{c}_{r}";
            }
        }
    }
}
