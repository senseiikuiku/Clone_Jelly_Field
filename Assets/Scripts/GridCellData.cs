using System.Collections.Generic;
using UnityEngine;

public class GridCellData : MonoBehaviour
{
    public int gridX; // Vị trí X của ô trong lưới
    public int gridY;// Vị trí Y của ô trong lưới
    public bool hasBlock = false; // Có khối nào đang chiếm ô này không
    public BlockShape cellShape; // Hình dạng của khối đang chiếm ô này

    // Danh sách lưu dữ liệu màu thực tế của từng phân mảnh trong ô này
    public List<JellyData> piecesData = new List<JellyData>();
}
