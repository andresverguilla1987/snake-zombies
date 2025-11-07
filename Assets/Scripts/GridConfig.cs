
using UnityEngine;

[CreateAssetMenu(fileName = "GridConfig", menuName = "SnakeZombies/GridConfig")]
public class GridConfig : ScriptableObject
{
    public int width = 16;
    public int height = 12;
    [Range(0.05f, 1.0f)] public float tick = 0.15f;
    public Color background = new Color(0.1f, 0.1f, 0.12f, 1f);
}
