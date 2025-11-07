
using UnityEngine;

public class SnakeInput : MonoBehaviour
{
    public Snake snake;
    void Update()
    {
        if (!snake) return;
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) snake.Turn(Direction.Up);
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) snake.Turn(Direction.Right);
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) snake.Turn(Direction.Down);
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) snake.Turn(Direction.Left);

        if (Input.GetMouseButtonDown(0))
        {
            var world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var delta = world - snake.transform.position;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y)) snake.Turn(delta.x > 0 ? Direction.Right : Direction.Left);
            else snake.Turn(delta.y > 0 ? Direction.Up : Direction.Down);
        }
    }
}
