using UnityEngine;

public enum BlockShape
{
    Full, // 1 khối chiếm trọn 1 ô
    HalfHorizontal, // 2 khối chia đôi theo chiều ngang (Trái / Phải)
    HalfVertical, // 2 khối chia đôi theo chiều dọc (Trên / Dưới)
    ThreeLeft, // 3 khối: 1 khối chiếm nửa trái, 2 khối góc bên phải
    ThreeRight, // 3 khối: 1 khối chiếm nửa phải, 2 khối góc bên trái
    ThreeTop, // 3 khối: 1 khối chiếm nửa trên, 2 khối góc bên dưới
    ThreeBottom, // 3 khối: 1 khối chiếm nửa dưới, 2 khối góc bên trên
    Quarter, // 4 khối nhỏ nằm ở 4 góc
}

[System.Serializable]
public class PieceSetup // Dữ liệu thiết lập cho từng mảnh trong khối, bao gồm vị trí và kích thước tương đối so với ô lưới
{
    public Vector3 localPosition;
    public Vector3 localScale;
}
