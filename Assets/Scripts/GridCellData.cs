using System.Collections.Generic;
using UnityEngine;

public class GridCellData : MonoBehaviour
{
    public int gridX;
    public int gridY;
    public bool hasBlock = false;
    public BlockShape cellShape;

    // Danh sách lưu dữ liệu màu thực tế của từng phân mảnh trong ô này
    public List<JellyData> piecesData = new List<JellyData>();
}
