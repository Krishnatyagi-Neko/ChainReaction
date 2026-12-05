
using UnityEngine;
using UnityEngine.InputSystem;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int columns = 8;
    [SerializeField] private int rows = 6;

    [Header("Cell Settings")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private float cellSize = 0.85f;
    [SerializeField] private float spacing = 0.08f;


    private GridCell[,] cells;

    private void Start()
    {
        GenerateGrid();
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        Vector2 pointerPosition;
        bool pressed = false;

        // Android touch input
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            pointerPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();

            pressed = true;
        }
        // PC mouse input
        else if (Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame)
        {
            pointerPosition = Mouse.current.position.ReadValue();

            pressed = true;
        }
        else
        {
            return;
        }

        if (!pressed)
            return;

        Camera cam = Camera.main;

        Vector3 screenPosition = new Vector3(
            pointerPosition.x,
            pointerPosition.y,
            -cam.transform.position.z
        );

        Vector3 worldPosition =
            cam.ScreenToWorldPoint(screenPosition);

        Collider2D hit = Physics2D.OverlapPoint(worldPosition);

        if (hit == null)
            return;

        GridCell cell = hit.GetComponent<GridCell>();

        if (cell != null)
        {
            cell.OnSelected();

            int criticalMass =
                GetCriticalMass(cell.X, cell.Y);

            Debug.Log($"Critical Mass: {criticalMass}");
        }
    }


    private void GenerateGrid()
    {
        cells = new GridCell[columns, rows];

        float totalWidth =
            columns * cellSize + (columns - 1) * spacing;

        float totalHeight =
            rows * cellSize + (rows - 1) * spacing;

        float startX = -totalWidth / 2f + cellSize / 2f;
        float startY = -totalHeight / 2f + cellSize / 2f;

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                float posX = startX + x * (cellSize + spacing);
                float posY = startY + y * (cellSize + spacing);

                Vector3 position = new Vector3(posX, posY, 0f);

                GameObject cellObject = Instantiate(
                    cellPrefab,
                    position,
                    Quaternion.identity,
                    transform
                );

                GridCell cell = cellObject.GetComponent<GridCell>();

                cell.Initialize(x, y);

                cells[x, y] = cell;
            }
        }
    }

    public GridCell GetCell(int x, int y)
    {
        if (x < 0 || x >= columns ||
            y < 0 || y >= rows)
        {
            return null;
        }

        return cells[x, y];
    }


    public int GetCriticalMass(int x, int y)
    {
        int neighbours = 0;

        if (x > 0) neighbours++;             // Left
        if (x < columns - 1) neighbours++;  // Right
        if (y > 0) neighbours++;            // Down
        if (y < rows - 1) neighbours++;     // Up

        return neighbours;
    }




}
