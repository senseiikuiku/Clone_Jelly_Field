using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum CellSpawnType
{
    Empty,
    SpawnWithBlock,
    SpawnCellOnly
}

[System.Serializable]
public class GridRow
{
    // Mảng các ô trên một hàng
    public CellSpawnType[] columnsType;
}

public class GridManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BlockSpawner blockSpawner;

    [Header("Grid Settings")]
    [SerializeField] private int rows = 5;
    [SerializeField] private int columns = 5;
    [SerializeField] private float cellSize = 1f;

    [Header("Prefabs & Materials Base")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private GameObject baseBlockPrefab; // Kéo BaseBlock_Template (prefab trống) vào đây
    [SerializeField] private Material baseMaterial;       // Material gốc để nhuộm màu

    [Header("Level Design Matrix")]
    [SerializeField] private GridRow[] levelMatrix;

    // Mảng 2 chiều để lưu trữ ma trận các ô đế
    private GridCellData[,] gridMatrix;

    // Bảng màu chuẩn để tô cho Jelly
    private Dictionary<ColorType, Color> colorPalette = new Dictionary<ColorType, Color>
    {
        { ColorType.Red, Color.red },
        { ColorType.Yellow, Color.yellow },
        { ColorType.Blue, Color.blue },
        { ColorType.Green, Color.green },
        { ColorType.Orange, new Color(1f, 0.5f, 0f) },
        { ColorType.Purple, new Color(0.5f, 0f, 0.5f) }
    };

    private void OnValidate()
    {
        if (levelMatrix == null || levelMatrix.Length != rows)
        {
            levelMatrix = new GridRow[rows];
        }
        for (int r = 0; r < rows; r++)
        {
            if (levelMatrix[r] == null || levelMatrix[r].columnsType == null || levelMatrix[r].columnsType.Length != columns)
            {
                levelMatrix[r] = new GridRow { columnsType = new CellSpawnType[columns] };
            }
        }
    }

    private void Start()
    {
        // Khởi tạo mảng ma trận theo đúng kích thước Grid
        gridMatrix = new GridCellData[(int)columns, (int)rows];
        GenerateGrid();

        if (blockSpawner != null)
        {
            blockSpawner.SpawnBlocksOnPlates(gridMatrix, columns, rows);
        }
    }

    private void GenerateGrid()
    {
        // Tính toán vị trí gốc để căn giữa lưới
        Vector3 originOffset = new Vector3((columns - 1) * cellSize / 2f, (rows - 1) * cellSize / 2f, 0);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                CellSpawnType cellType = levelMatrix[r].columnsType[c];

                if (cellType == CellSpawnType.Empty)
                {
                    // Nếu ô này là Empty, bỏ qua không sinh ô đế
                    continue;
                }

                // Tính toán vị trí của ô hiện tại
                Vector3 cellPosition = new Vector3(c * cellSize, r * cellSize, 0) - originOffset;

                // Sinh ra ô nền
                GameObject newCell = Instantiate(cellPrefab, cellPosition, Quaternion.identity, transform);
                newCell.name = $"Cell_{c}_{r}";

                // Lưu dữ liệu ô cờ vào ma trận
                GridCellData cellData = newCell.GetComponent<GridCellData>();
                if (cellData != null)
                {
                    cellData.gridX = c;
                    cellData.gridY = r;
                    gridMatrix[c, r] = cellData;

                    if (cellType == CellSpawnType.SpawnWithBlock)
                    {
                        // Tiến hành sinh khối đè lên trên ô đế này
                        TrySpawnBlockOnCell(cellData);
                    }
                    else if (cellType == CellSpawnType.SpawnCellOnly)
                    {
                        // Chỉ sinh ô đế, không sinh khối
                        cellData.hasBlock = false;

                    }
                }
            }
        }
    }

    // Hàm này sẽ sinh khối vật lý đè lên ô đế, chọn hình dạng ngẫu nhiên và nhuộm màu không trùng lặp với các khối sát vách
    private void TrySpawnBlockOnCell(GridCellData cell)
    {
        cell.hasBlock = true; // Đánh dấu ô này đã có khối

        // Chọn ngẫu nhiên hình dạng khối
        BlockShape randomShape = (BlockShape)Random.Range(0, System.Enum.GetValues(typeof(BlockShape)).Length);
        cell.cellShape = randomShape;

        // Sinh khối vật lý đè ngay lên vị trí của ô đế (cho làm con của ô đế để quản lý cho gọn)
        GameObject newBlock = Instantiate(baseBlockPrefab, cell.transform.position, Quaternion.identity, cell.transform);
        Vector3 localPos = newBlock.transform.localPosition;
        localPos.z = -1f; // Đẩy khối xuống dưới ô đế để tránh che khuất
        newBlock.transform.localPosition = localPos;
        newBlock.name = $"Block_On_Grid_{randomShape}";

        // Khóa di chuyển ở khối trên ma trận không cho kéo đi
        if (newBlock.TryGetComponent<DraggableBlock>(out DraggableBlock dragScript))
        {
            dragScript.enabled = false;
        }
        newBlock.layer = 0;

        // Tìm nhóm Visual_Group bên trong prefab để sinh các mảnh Cube con
        Transform visualGroup = newBlock.transform.Find("Visual_Group");
        if (visualGroup == null) visualGroup = newBlock.transform;

        // Xây dựng cấu trúc hình học và nhuộm màu không trùng lặp láng giềng
        BuildGridBlockVisual(cell.gridX, cell.gridY, randomShape, visualGroup, cell);
    }

    // Hàm này sẽ dựa vào hình dạng khối để định nghĩa vị trí và kích thước của các mảnh con, sau đó chọn màu phù hợp
    private void BuildGridBlockVisual(int x, int y, BlockShape shape, Transform parent, GridCellData currentCell)
    {
        List<PieceSetup> setups = new List<PieceSetup>();
        List<string> subPositions = new List<string>(); // "Full", "Left", "Right", "Top", "Bottom",...

        // Định hình các mảnh con y chang thiết kế hình học ban đầu
        switch (shape)
        {
            case BlockShape.Full:
                setups.Add(new PieceSetup { localPosition = Vector3.zero, localScale = new Vector3(0.96f, 0.96f, 1f) });
                subPositions.Add("Full");
                break;
            case BlockShape.HalfHorizontal:
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) }); subPositions.Add("Left");
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) }); subPositions.Add("Right");
                break;
            case BlockShape.HalfVertical:
                setups.Add(new PieceSetup { localPosition = new Vector3(0, 0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) }); subPositions.Add("Top");
                setups.Add(new PieceSetup { localPosition = new Vector3(0, -0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) }); subPositions.Add("Bottom");
                break;
            case BlockShape.ThreeLeft:
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) }); subPositions.Add("Left");
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("RightTop");
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("RightBottom");
                break;
            case BlockShape.ThreeRight:
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) }); subPositions.Add("Right");
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("LeftTop");
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("LeftBottom");
                break;
            case BlockShape.ThreeTop:
                setups.Add(new PieceSetup { localPosition = new Vector3(0, 0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) }); subPositions.Add("Top");
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("LeftBottom");
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("RightBottom");
                break;
            case BlockShape.ThreeBottom:
                setups.Add(new PieceSetup { localPosition = new Vector3(0, -0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) }); subPositions.Add("Bottom");
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("LeftTop");
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("RightTop");
                break;
            case BlockShape.Quarter:
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("LeftTop");
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("RightTop");
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("LeftBottom");
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) }); subPositions.Add("RightBottom");
                break;
        }

        List<ColorType> generatedColorsInBlock = new List<ColorType>();

        for (int i = 0; i < setups.Count; i++)
        {
            var setup = setups[i];
            string subPos = subPositions[i];

            // Tìm các màu của khối sát vách để đưa vào danh sách cấm
            HashSet<ColorType> bannedColors = GetBannedColorsFromNeighbors(x, y, subPos);

            // Gom các màu hợp lệ
            List<ColorType> validColors = new List<ColorType>();
            foreach (ColorType color in colorPalette.Keys)
            {
                if (!bannedColors.Contains(color) && !generatedColorsInBlock.Contains(color))
                {
                    validColors.Add(color);
                }
            }

            // Fallback phòng trường hợp hy hữu không còn màu nào hợp lệ
            if (validColors.Count == 0)
            {
                foreach (ColorType color in colorPalette.Keys)
                {
                    if (!generatedColorsInBlock.Contains(color)) validColors.Add(color);
                }
            }

            // Chọn màu ngẫu nhiên từ tập hợp hợp lệ
            ColorType selectedColor = validColors[Random.Range(0, validColors.Count)];
            generatedColorsInBlock.Add(selectedColor);

            // Lưu dữ liệu vào GridCellData để ô sinh sau nó có thể tham chiếu ngược lại
            currentCell.piecesData.Add
                (
                    new JellyData
                    {
                        ColorType = selectedColor,
                        sizePercentage = (shape == BlockShape.Full) ? 1f : ((shape == BlockShape.Quarter) ? 0.25f : 0.5f)
                    }
                );

            // Sinh khối Mesh lập phương thực tế
            GameObject pieceCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pieceCube.transform.SetParent(parent);
            pieceCube.transform.localPosition = setup.localPosition;
            pieceCube.transform.localScale = setup.localScale;

            // Xóa collider con để tránh lỗi lệch tâm Raycast
            if (pieceCube.TryGetComponent<Collider>(out Collider col)) Destroy(col);

            // Nhuộm màu thực thể
            Material uniqueMaterial = new Material(baseMaterial);
            uniqueMaterial.color = colorPalette[selectedColor];
            pieceCube.GetComponent<Renderer>().material = uniqueMaterial;
        }
    }

    private HashSet<ColorType> GetBannedColorsFromNeighbors(int targetX, int targetY, string subPos)
    {
        HashSet<ColorType> banned = new HashSet<ColorType>();

        // Quét khối bên TRÁI
        if (targetX > 0 && (subPos == "Left" || subPos == "LeftTop" || subPos == "LeftBottom" || subPos == "Full" || subPos == "Top" || subPos == "Bottom"))
        {
            GridCellData neighbor = gridMatrix[targetX - 1, targetY]; // Lấy dữ liệu ô bên trái
            if (neighbor != null && neighbor.hasBlock)
            {
                foreach (var piece in neighbor.piecesData) banned.Add(piece.ColorType);
            }
        }

        // Quét khối bên PHẢI
        if (targetX < columns - 1 && (subPos == "Right" || subPos == "RightTop" || subPos == "RightBottom" || subPos == "Full" || subPos == "Top" || subPos == "Bottom"))
        {
            GridCellData neighbor = gridMatrix[targetX + 1, targetY];
            if (neighbor != null && neighbor.hasBlock)
            {
                foreach (var piece in neighbor.piecesData) banned.Add(piece.ColorType);
            }
        }

        // Quét khối bên TRÊN
        if (targetY < rows - 1 && (subPos == "Top" || subPos == "LeftTop" || subPos == "RightTop" || subPos == "Full" || subPos == "Left" || subPos == "Right"))
        {
            GridCellData neighbor = gridMatrix[targetX, targetY + 1];
            if (neighbor != null && neighbor.hasBlock)
            {
                foreach (var piece in neighbor.piecesData) banned.Add(piece.ColorType);
            }
        }

        // Quét khối bên DƯỚI
        if (targetY > 0 && (subPos == "Bottom" || subPos == "LeftBottom" || subPos == "RightBottom" || subPos == "Full" || subPos == "Left" || subPos == "Right"))
        {
            GridCellData neighbor = gridMatrix[targetX, targetY - 1];
            if (neighbor != null && neighbor.hasBlock)
            {
                foreach (var piece in neighbor.piecesData) banned.Add(piece.ColorType);
            }
        }

        return banned;
    }
}
