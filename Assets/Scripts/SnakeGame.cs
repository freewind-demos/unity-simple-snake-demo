using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 最简单版贪吃蛇：网格移动、立方体表示蛇身与食物，WASD/方向键控制。
/// 挂在空物体上即可；运行时会自动生成蛇、食物与网格范围内的游戏逻辑。
/// </summary>
public class SnakeGame : MonoBehaviour
{
    [Header("网格")]
    public int width = 16;
    public int height = 16;
    public float cellSize = 0.5f;
    public float moveInterval = 0.18f;

    [Header("颜色")]
    public Color headColor = new Color(0.2f, 1f, 0.3f);
    public Color bodyColor = new Color(0.2f, 0.65f, 0.25f);
    public Color foodColor = new Color(1f, 0.25f, 0.2f);

    private readonly List<Vector2Int> _snake = new List<Vector2Int>();
    private readonly List<GameObject> _segments = new List<GameObject>();

    private Vector2Int _dir = Vector2Int.right;
    private Vector2Int _nextDir = Vector2Int.right;
    private Vector2Int _food;
    private GameObject _foodObject;
    private float _moveTimer;
    private bool _gameOver;

    private void Start()
    {
        ResetGame();
    }

    private void Update()
    {
        if (_gameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
                ResetGame();
            return;
        }

        ReadInput();

        _moveTimer += Time.deltaTime;
        if (_moveTimer < moveInterval)
            return;

        _moveTimer = 0f;
        _dir = _nextDir;
        Step();
    }

    private void ReadInput()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (_dir != Vector2Int.down)
                _nextDir = Vector2Int.up;
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (_dir != Vector2Int.up)
                _nextDir = Vector2Int.down;
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (_dir != Vector2Int.right)
                _nextDir = Vector2Int.left;
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (_dir != Vector2Int.left)
                _nextDir = Vector2Int.right;
        }
    }

    private void Step()
    {
        Vector2Int head = _snake[0];
        Vector2Int newHead = head + _dir;

        if (newHead.x < 0 || newHead.x >= width || newHead.y < 0 || newHead.y >= height)
        {
            GameOver();
            return;
        }

        for (int i = 0; i < _snake.Count - 1; i++)
        {
            if (_snake[i] == newHead)
            {
                GameOver();
                return;
            }
        }

        bool eat = newHead == _food;

        _snake.Insert(0, newHead);
        GameObject newSeg = CreateCube(newHead, headColor);
        _segments[0].GetComponent<Renderer>().material.color = bodyColor;
        _segments.Insert(0, newSeg);

        if (eat)
        {
            SpawnFood();
        }
        else
        {
            _snake.RemoveAt(_snake.Count - 1);
            Destroy(_segments[_segments.Count - 1]);
            _segments.RemoveAt(_segments.Count - 1);
        }
    }

    private void GameOver()
    {
        _gameOver = true;
        Debug.Log("Game Over — 按空格重新开始");
    }

    private void ResetGame()
    {
        foreach (GameObject go in _segments)
        {
            if (go != null)
                Destroy(go);
        }

        _segments.Clear();
        _snake.Clear();

        if (_foodObject != null)
        {
            Destroy(_foodObject);
            _foodObject = null;
        }

        int cx = width / 2;
        int cy = height / 2;
        _snake.Add(new Vector2Int(cx, cy));
        _snake.Add(new Vector2Int(cx - 1, cy));
        _snake.Add(new Vector2Int(cx - 2, cy));

        _dir = Vector2Int.right;
        _nextDir = Vector2Int.right;
        _moveTimer = 0f;
        _gameOver = false;

        foreach (Vector2Int cell in _snake)
            _segments.Add(CreateCube(cell, bodyColor));

        _segments[0].GetComponent<Renderer>().material.color = headColor;

        SpawnFood();
    }

    private void SpawnFood()
    {
        if (_foodObject != null)
        {
            Destroy(_foodObject);
            _foodObject = null;
        }

        var occupied = new HashSet<Vector2Int>(_snake);
        var candidates = new List<Vector2Int>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var p = new Vector2Int(x, y);
                if (!occupied.Contains(p))
                    candidates.Add(p);
            }
        }

        if (candidates.Count == 0)
        {
            Debug.Log("胜利：吃满整屏！");
            _gameOver = true;
            return;
        }

        _food = candidates[Random.Range(0, candidates.Count)];
        _foodObject = CreateCube(_food, foodColor);
        _foodObject.name = "Food";
    }

    private GameObject CreateCube(Vector2Int grid, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.SetParent(transform, false);
        cube.transform.position = GridToWorld(grid);
        float s = cellSize * 0.92f;
        cube.transform.localScale = new Vector3(s, s * 0.6f, s);
        cube.GetComponent<Renderer>().material.color = color;
        return cube;
    }

    /// <summary>网格 (x,y) 映射到 XZ 平面，原点在场地中心。</summary>
    private Vector3 GridToWorld(Vector2Int g)
    {
        float ox = -(width - 1) * cellSize * 0.5f;
        float oz = -(height - 1) * cellSize * 0.5f;
        float y = cellSize * 0.35f;
        return new Vector3(ox + g.x * cellSize, y, oz + g.y * cellSize);
    }
}
