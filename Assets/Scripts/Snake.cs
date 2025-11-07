
using System.Collections.Generic;
using UnityEngine;

public class Snake : MonoBehaviour
{
    public GridConfig config;
    public GameObject bodyPrefab;
    public Vector2Int headPos;
    public Direction dir = Direction.Right;

    List<Transform> body = new List<Transform>();
    Queue<Vector2Int> tailHistory = new Queue<Vector2Int>();
    bool growPending = false;

    public System.Action<Vector2Int> OnHeadMoved;
    public System.Action OnSelfHit;

    public void Init(Vector2Int start)
    {
        foreach (var t in body) if (t) Destroy(t.gameObject);
        body.Clear();
        tailHistory.Clear();
        growPending = false;
        headPos = start;
        transform.position = ToWorld(headPos);
    }

    public void Turn(Direction nd)
    {
        if ((dir == Direction.Up && nd == Direction.Down) ||
            (dir == Direction.Down && nd == Direction.Up) ||
            (dir == Direction.Left && nd == Direction.Right) ||
            (dir == Direction.Right && nd == Direction.Left)) return;
        dir = nd;
    }

    public void Grow(){ growPending = true; }

    public void Step()
    {
        tailHistory.Enqueue(headPos);
        headPos = NextCell(headPos, dir);
        transform.position = ToWorld(headPos);
        OnHeadMoved?.Invoke(headPos);

        if (growPending || body.Count == 0)
        {
            if (tailHistory.Count > 0)
            {
                var tailCell = tailHistory.Peek();
                var seg = Instantiate(bodyPrefab, ToWorld(tailCell), Quaternion.identity).transform;
                body.Insert(0, seg);
                growPending = false;
            }
        }
        else
        {
            var tailCell = tailHistory.Dequeue();
            body[0].position = ToWorld(tailCell);
            var last = body[body.Count - 1];
            body.RemoveAt(body.Count - 1);
            body.Insert(0, last);
        }

        for (int i = 0; i < body.Count; i++)
            if (ToCell(body[i].position) == headPos) { OnSelfHit?.Invoke(); break; }
    }

    public Vector2Int NextCell(Vector2Int p, Direction d) =>
        d == Direction.Up ? new Vector2Int(p.x, p.y + 1) :
        d == Direction.Right ? new Vector2Int(p.x + 1, p.y) :
        d == Direction.Down ? new Vector2Int(p.x, p.y - 1) :
        new Vector2Int(p.x - 1, p.y);

    public Vector3 ToWorld(Vector2Int c) => new Vector3(c.x, c.y, 0f);
    public Vector2Int ToCell(Vector3 w) => new Vector2Int(Mathf.RoundToInt(w.x), Mathf.RoundToInt(w.y));
}
