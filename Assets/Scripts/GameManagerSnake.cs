
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GameManagerSnake : MonoBehaviour
{
    public GridConfig grid;
    public Snake snake;
    public SnakeInput snakeInput;
    public ZombieSpawner spawner;
    public Camera cam;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public GameObject snakeHeadPrefab;
    public GameObject snakeBodyPrefab;
    public GameObject zombiePrefab;

    float t; int score; bool dead;

    void Start(){ if (!cam) cam = Camera.main; SetupCamera(); ResetGame(); }

    void SetupCamera()
    {
        cam.backgroundColor = grid.background;
        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(grid.height, grid.width) * 0.55f;
        cam.transform.position = new Vector3((grid.width-1)/2f, (grid.height-1)/2f, -10f);
    }

    public void ResetGame()
    {
        if (gameOverPanel) gameOverPanel.SetActive(false);
        score = 0; dead = false; UpdateScore();

        if (!snake){ var head = Instantiate(snakeHeadPrefab, Vector3.zero, Quaternion.identity); snake = head.AddComponent<Snake>(); }
        snake.config = grid; snake.bodyPrefab = snakeBodyPrefab; snake.OnHeadMoved = OnSnakeHeadMoved; snake.OnSelfHit = OnSnakeDead;
        var start = new Vector2Int(grid.width/2, grid.height/2); snake.Init(start); snake.dir = Direction.Right;

        if (!snakeInput) snakeInput = gameObject.AddComponent<SnakeInput>(); snakeInput.snake = snake;

        if (!spawner) spawner = new GameObject("ZombieSpawner").AddComponent<ZombieSpawner>();
        spawner.config = grid; spawner.zombiePrefab = zombiePrefab; spawner.OnZombieEaten = OnZombieEaten; spawner.ClearAll(); spawner.EnsureZombies(ForbiddenCells());
    }

    void Update()
    {
        if (dead) return;
        t += Time.deltaTime;
        if (t >= grid.tick){ t = 0f; snake.Step(); spawner.EnsureZombies(ForbiddenCells()); }
    }

    HashSet<Vector2Int> ForbiddenCells(){ var set = new HashSet<Vector2Int>(); set.Add(snake.headPos); return set; }

    void OnSnakeHeadMoved(Vector2Int head)
    {
        if (head.x < 0 || head.x >= grid.width || head.y < 0 || head.y >= grid.height){ OnSnakeDead(); return; }
        if (spawner.TryEatAt(head)){ snake.Grow(); score += 10; UpdateScore(); }
    }

    void OnZombieEaten(Vector2Int c){}
    void OnSnakeDead(){ if (dead) return; dead = true; if (gameOverPanel) gameOverPanel.SetActive(true); }
    void UpdateScore(){ if (scoreText) scoreText.text = "Puntos: " + score; }
    public void Restart(){ ResetGame(); }
}
