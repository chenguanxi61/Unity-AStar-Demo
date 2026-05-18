using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject square;
    public int col = 10;
    public int row = 10;
    public float stepDelay = 0.05f;   // 每步动画间隔（秒），设为 0 则瞬间完成
    public bool allowDiagonal = true; // 是否允许对角线移动

    private Cell[,] grid;
    private Cell startCell;
    private Cell endCell;

    private void Awake()
    {
        grid = new Cell[row, col];

        for (int x = 0; x < row; x++)
        {
            for (int y = 0; y < col; y++)
            {
                GameObject obj = Instantiate(square, new Vector3(y, -x, 0), Quaternion.identity);
                obj.name = $"Cell ({x}, {y})";

                Cell cell = obj.GetComponent<Cell>();
                cell.Init(x, y, this);
                grid[x, y] = cell;
            }
        }
    }

    public void OnCellClicked(Cell cell)
    {
        if (startCell == null)
        {
            startCell = cell;
            cell.isWall = false;
            cell.SetColor(Color.green);
            return;
        }

        if (endCell == null && cell != startCell)
        {
            endCell = cell;
            cell.isWall = false;
            cell.SetColor(Color.red);
            return;
        }

        if (cell == startCell || cell == endCell)
            return;

        cell.isWall = !cell.isWall;
        cell.SetColor(cell.isWall ? Color.black : Color.white);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StopAllCoroutines();
            StartCoroutine(FindPath());
        }
    }

    private IEnumerator FindPath()
    {
        if (startCell == null || endCell == null)
        {
            Debug.LogWarning("请先设置起点和终点！");
            yield break;
        }

        PriorityQueue<Cell> openQueue = new PriorityQueue<Cell>();
        HashSet<Cell> closedSet = new HashSet<Cell>();

        ResetPathData();

        openQueue.Enqueue(startCell, startCell.fCost, startCell.hCost);

        while (openQueue.Count > 0)
        {
            Cell currentCell = openQueue.Dequeue();

            // 跳过重复入队的旧记录
            if (closedSet.Contains(currentCell))
                continue;

            closedSet.Add(currentCell);

            if (currentCell != startCell && currentCell != endCell)
                currentCell.SetColor(Color.gray);

            if (currentCell == endCell)
            {
                ShowPath();
                yield break;
            }

            foreach (Cell neighbor in GetNeighbours(currentCell))
            {
                if (neighbor.isWall || closedSet.Contains(neighbor))
                    continue;

                int moveCost = (neighbor.row != currentCell.row && neighbor.col != currentCell.col) ? 14 : 10;
                int newCost = currentCell.gCost + moveCost;

                if (newCost < neighbor.gCost || !openQueue.Contains(neighbor))
                {
                    neighbor.gCost = newCost;
                    neighbor.hCost = GetDistance(neighbor, endCell);
                    neighbor.parent = currentCell;

                    openQueue.Enqueue(neighbor, neighbor.fCost, neighbor.hCost);

                    if (neighbor != startCell && neighbor != endCell)
                        neighbor.SetColor(Color.cyan);
                }
            }

            if (stepDelay > 0)
                yield return new WaitForSeconds(stepDelay);
        }

        Debug.LogWarning("找不到路径！");
    }

    public int GetDistance(Cell a, Cell b)
    {
        int rowDistance = System.Math.Abs(a.row - b.row);
        int colDistance = System.Math.Abs(a.col - b.col);

        if (allowDiagonal)
        {
            // 对角距离：先走对角线，再走直线
            int diagonal = System.Math.Min(rowDistance, colDistance);
            int straight = System.Math.Abs(rowDistance - colDistance);
            return diagonal * 14 + straight * 10;
        }

        return (rowDistance + colDistance) * 10;
    }

    private void ResetPathData()
    {
        for (int x = 0; x < row; x++)
        {
            for (int y = 0; y < col; y++)
            {
                Cell cell = grid[x, y];
                cell.gCost = int.MaxValue;
                cell.hCost = 0;
                cell.parent = null;

                if (cell == startCell)
                    cell.SetColor(Color.green);
                else if (cell == endCell)
                    cell.SetColor(Color.red);
                else if (cell.isWall)
                    cell.SetColor(Color.black);
                else
                    cell.SetColor(Color.white);
            }
        }

        startCell.gCost = 0;
        startCell.hCost = GetDistance(startCell, endCell);
    }

    private List<Cell> GetNeighbours(Cell cell)
    {
        List<Cell> neighbours = new List<Cell>();

        // 四方向
        int[,] directions =
        {
            { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 }
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int newRow = cell.row + directions[i, 0];
            int newCol = cell.col + directions[i, 1];
            if (newRow >= 0 && newRow < row && newCol >= 0 && newCol < col)
                neighbours.Add(grid[newRow, newCol]);
        }

        // 对角线方向
        if (allowDiagonal)
        {
            int[,] diagDirections =
            {
                { -1, -1 }, { -1, 1 }, { 1, -1 }, { 1, 1 }
            };

            for (int i = 0; i < diagDirections.GetLength(0); i++)
            {
                int newRow = cell.row + diagDirections[i, 0];
                int newCol = cell.col + diagDirections[i, 1];
                if (newRow >= 0 && newRow < row && newCol >= 0 && newCol < col)
                {
                    // 防止对角线穿墙：两个相邻的直线方向不能都是墙
                    Cell neighborH = grid[cell.row, newCol];  // 水平邻居
                    Cell neighborV = grid[newRow, cell.col];  // 垂直邻居
                    if (!neighborH.isWall || !neighborV.isWall)
                        neighbours.Add(grid[newRow, newCol]);
                }
            }
        }

        return neighbours;
    }

    private void ShowPath()
    {
        Cell currentCell = endCell.parent;

        while (currentCell != null && currentCell != startCell)
        {
            currentCell.SetColor(Color.yellow);
            currentCell = currentCell.parent;
        }
    }
}
