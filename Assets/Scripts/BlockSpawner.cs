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

    private void SpawnBlocksOnPlates()
    {
        foreach (Transform plate in plates)
        {
            if (plate == null) continue;

            // Chọn ngẫu nhiên một hình dạng khối
            BlockShape randomShape = (BlockShape)Random.Range(0, System.Enum.GetValues(typeof(BlockShape)).Length);

            // Tạo object khối từ Prefab gốc đặt ngay tại dĩa
            GameObject newBlock = Instantiate(baseBlockPrefab, plate.position, Quaternion.identity);
            newBlock.name = $"Block_{randomShape}";

            // Tìm component visual để chứa các mảnh con
            Transform visualGroup = newBlock.transform.Find("Visual_Group");
            if (visualGroup == null) visualGroup = newBlock.transform;

            // Tiến hành xây dựng các mảnh con dựa vào hình dạng đã chọn
            BuildBlockVisual(randomShape, visualGroup);
        }
    }

    private void BuildBlockVisual(BlockShape shape, Transform parent)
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
                // 1 mảnh chiếm nửa trái, 2 mảnh góc bên phải
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                break;

            case BlockShape.ThreeRight:
                // 1 mảnh chiếm nửa phải, 2 mảnh góc bên trái
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, 0, 0), localScale = new Vector3(0.46f, 0.96f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, 0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                break;

            case BlockShape.ThreeTop:
                // 1 mảnh chiếm nửa trên, 2 mảnh góc bên dưới
                setups.Add(new PieceSetup { localPosition = new Vector3(0, 0.25f, 0), localScale = new Vector3(0.96f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(-0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                setups.Add(new PieceSetup { localPosition = new Vector3(0.25f, -0.25f, 0), localScale = new Vector3(0.46f, 0.46f, 1f) });
                break;

            case BlockShape.ThreeBottom:
                // 1 mảnh chiếm nửa dưới, 2 mảnh góc bên trên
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

        foreach (var setup in setups)
        {
            GameObject pieceCube = GameObject.CreatePrimitive(PrimitiveType.Cube); // Tạo một khối lập phương mới
            pieceCube.transform.SetParent(parent);
            pieceCube.transform.localPosition = setup.localPosition;
            pieceCube.transform.localScale = setup.localScale;

            // Xóa Collider của khối con đi để tránh xung đột Raycast với thằng cha
            if (pieceCube.TryGetComponent<Collider>(out Collider col)) Destroy(col);

            // Chọn ngẫu nhiên một màu từ danh sách có sẵn
            int colorIndex = Random.Range(0, availableColors.Count);
            ColorType selectedColorType = availableColors[colorIndex];

            Material uniqueMaterial = new Material(baseMaterial);
            uniqueMaterial.color = colorPalette[selectedColorType];
            pieceCube.GetComponent<Renderer>().material = uniqueMaterial;
        }


    }

}
