public enum ColorType
{
    None = 0,
    Red = 1,
    Yellow = 2,
    Blue = 3,
    Green = 4,
    Orange = 5,
    Purple = 6,
}

[System.Serializable]
public class JellyData
{
    public ColorType ColorType;
    public float sizePercentage; // 1.0 = nguyên ô, 0.5 = nữa ô, 0.25 = 1/4 ô
}
