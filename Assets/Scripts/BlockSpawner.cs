using System.Collections.Generic;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    [Header("Block Settings")]
    [SerializeField] private Transform[] plates;
    [SerializeField] private LayerMask blockLayer;

    [Header("Prefabs & Materials Base")]
    [SerializeField] private GameObject baseBlockPrefab;
    [SerializeField] private Material baseMaterial;

    private Dictionary<ColorType, Color> colorPalette = new Dictionary<ColorType, Color>
    {
        { ColorType.Red, Color.red },
        { ColorType.Yellow, Color.yellow },
        { ColorType.Blue, Color.blue },
        { ColorType.Green, Color.green },
        { ColorType.Orange, new Color(1f, 0.5f, 0f) }, // Màu cam chuẩn
        { ColorType.Purple, new Color(0.5f, 0f, 0.5f) } // Màu tím chuẩn
    };

    public void SpawnBlocksOnPlates(GridCellData[,] gridMatrix, int columns, int rows)
    {
        // Thu thập tất cả các màu gợi ý từ các ô trống và hàng xóm của chúng trên Grid
        List<ColorType> hintColors = GetHintColorsFromGrid(gridMatrix, columns, rows);

        foreach (Transform plate in plates)
        {
            if (plate == null) continue;

            // Chọn ngẫu nhiên một hình dạng khối
            BlockShape randomShape = (BlockShape)Random.Range(0, System.Enum.GetValues(typeof(BlockShape)).Length);

            // Tạo object khối từ Prefab gốc đặt ngay tại khay
            GameObject newBlock = Instantiate(baseBlockPrefab, plate.position, Quaternion.identity, plate);
            newBlock.name = $"TrayBlock_{randomShape}";
            newBlock.layer = Mathf.RoundToInt(Mathf.Log(blockLayer.value, 2)); // Đặt layer cho khối mới

            // Đảm bảo script DraggableBlock được bật để hoạt động kéo thả hoạt động
            if (!newBlock.GetComponent<Collider>())
            {
                BoxCollider boxCol = newBlock.AddComponent<BoxCollider>();
                boxCol.size = new Vector3(1f, 1f, 0.2f);
            }

            if (newBlock.TryGetComponent<DraggableBlock>(out DraggableBlock dragScript))
            {
                dragScript.enabled = true;
                dragScript.SetOriginalPosition(plate.position); // Ép lưu vị trí dĩa này
            }

            // Tìm component visual để chứa các mảnh con
            Transform visualGroup = newBlock.transform.Find("Visual_Group");
            if (visualGroup == null)
            {
                visualGroup = newBlock.transform;
            }

            // Tiến hành xây dựng các mảnh con và gán màu dựa trên bộ màu gợi ý
            BuildBlockVisualWithHints(randomShape, visualGroup, hintColors);

        }
    }

    private void BuildBlockVisualWithHints(BlockShape shape, Transform parent, List<ColorType> hintColors)
    {
        List<PieceSetup> setups = new List<PieceSetup>();

        switch (shape)
        {
            case BlockShape.Full:
                setups.Add(new PieceSetup { localPosition = Vector3.zero, localScale = new Vector3(0.96f, 0.96f, 1f) });
                break;
            case BlockShape.HalfHorizontal:
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) });
                break;
            case BlockShape.HalfVertical:
                setups.Add(new PieceSetup { localPosition = new Vector3(0, 0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0, -0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) });
                break;
            case BlockShape.ThreeLeft:
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                break;
            case BlockShape.ThreeRight:
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                break;
            case BlockShape.ThreeTop:
                setups.Add(new PieceSetup { localPosition = new Vector3(0, 0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                break;
            case BlockShape.ThreeBottom:
                setups.Add(new PieceSetup { localPosition = new Vector3(0, -0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                break;
            case BlockShape.Quarter:
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                break;
        }

        // Tạo danh sách màu có sẵn để bốc ngẫu nhiên không trùng lặp cho khối này
        List<ColorType> availableColors = new List<ColorType>
        {
            ColorType.Red,
            ColorType.Yellow,
            ColorType.Blue,
            ColorType.Green,
            ColorType.Orange,
            ColorType.Purple
        };

        // Nếu có màu gợi ý từ Grid, hãy ưu tiên sử dụng nó cho một mảnh đầu tiên
        ColorType? forcedHintColor = null;
        if (hintColors.Count > 0)
        {
            forcedHintColor = hintColors[Random.Range(0, hintColors.Count)];
        }

        for (int i = 0; i < setups.Count; i++)
        {
            var setup = setups[i];

            GameObject pieceCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pieceCube.transform.SetParent(parent);
            pieceCube.transform.localPosition = setup.localPosition;
            pieceCube.transform.localScale = setup.localScale;

            if (pieceCube.TryGetComponent<Collider>(out Collider col)) Destroy(col);

            ColorType selectedColorType;

            if (i == 0 && forcedHintColor.HasValue && availableColors.Contains(forcedHintColor.Value))
            {
                selectedColorType = forcedHintColor.Value;
                availableColors.Remove(selectedColorType);
            }
            else
            {
                selectedColorType = availableColors[Random.Range(0, availableColors.Count)];
                availableColors.Remove(selectedColorType);
            }

            Material uniqueMaterial = new Material(baseMaterial);
            uniqueMaterial.color = colorPalette[selectedColorType];
            pieceCube.GetComponent<Renderer>().material = uniqueMaterial;
        }
    }

    private List<ColorType> GetHintColorsFromGrid(GridCellData[,] gridMatrix, int columns, int rows)
    {
        HashSet<ColorType> uniqueHints = new HashSet<ColorType>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                GridCellData cell = gridMatrix[c, r];
                if (cell != null && !cell.hasBlock)
                {
                    // Quét 4 hướng xung quanh ô trống này để gom màu
                    AddCellColorsToSet(gridMatrix, c - 1, r, columns, rows, uniqueHints); // Trái
                    AddCellColorsToSet(gridMatrix, c + 1, r, columns, rows, uniqueHints); // Phải
                    AddCellColorsToSet(gridMatrix, c, r + 1, columns, rows, uniqueHints); // Trên
                    AddCellColorsToSet(gridMatrix, c, r - 1, columns, rows, uniqueHints); // Dưới
                }
            }
        }

        return new List<ColorType>(uniqueHints);
    }

    private void AddCellColorsToSet(GridCellData[,] gridMatrix, int x, int y, int columns, int rows, HashSet<ColorType> colorSet)
    {
        if (x >= 0 && x < columns && y >= 0 && y < rows)
        {
            GridCellData neighborCell = gridMatrix[x, y];
            if (neighborCell != null && neighborCell.hasBlock)
            {
                foreach (var piece in neighborCell.piecesData)
                {
                    if (piece.ColorType != ColorType.None)
                    {
                        colorSet.Add(piece.ColorType);
                    }
                }
            }
        }
    }

}
