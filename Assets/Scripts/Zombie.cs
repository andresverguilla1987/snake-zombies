
using UnityEngine;

public class Zombie : MonoBehaviour
{
    public Vector2Int cell;
    public void SetCell(Vector2Int c){ cell = c; transform.position = new Vector3(c.x, c.y, 0f); }
}
