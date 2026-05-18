using UnityEngine;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject square;
    public int col = 10;
    public int row = 10;

    private Cell[,] grid;
    private Cell startCell;
    private Cell endCell;

    private void Awake()
    {
        grid = new Cell[row, col];

        for (int x = 0; x < row; x++)
        {
            for (int j = 0; j < col; j++)
            {
                GameObject obj = Instantiate(square, new Vector3(j, -x, 0), Quaternion.identity);
                obj.name = $"Cell ({x}, {j})";

                Cell cell = obj.GetComponent<Cell>();
                cell.Init(x, j, this);
                grid[x, j] = cell;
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
        {
            return;
        }

        cell.isWall = !cell.isWall;
        cell.SetColor(cell.isWall ? Color.black : Color.white);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            FindPath();
        }
    }

    public void FindPath()
    {
        List<Cell> openList = new List<Cell>(); //要进行检查的节点
        HashSet<Cell> closedList = new HashSet<Cell>(); //检查过的节点
        
        ResetPathData();//重置
        
        openList.Add(startCell);
        while (openList.Count > 0)
        {
            Cell currentCell = openList[0];

            for (int i = 1; i < openList.Count; i++)//从待检查的列表中找到fcost最小的格子 如果两个格子 fCost 一样，就选 hCost 更小的，因为它离终点更近
            {
                if (openList[i].fCost < currentCell.fCost ||
                    openList[i].fCost == currentCell.fCost && openList[i].hCost < currentCell.hCost)
                {
                    currentCell = openList[i];
                }
            }
            openList.Remove(currentCell);//检查完移除
            closedList.Add(currentCell);//加入检查完队列

            if (currentCell != startCell && currentCell != endCell)
            {
                currentCell.SetColor(Color.gray);//置为灰色代表检查过了
            }
            
            if (currentCell == endCell)//如果这个格子就是我要检查的格子 那么就结束
            {
                ShowPath();
                return;
            }

            foreach (Cell neighbor in GetNeighbours(currentCell))
            {
                if (neighbor.isWall || closedList.Contains(neighbor))
                {
                    continue;
                }
                int newCost = currentCell.gCost + GetDistance(currentCell, neighbor);

                if (newCost < neighbor.gCost || !openList.Contains(neighbor))
                {
                    neighbor.gCost = newCost;
                    neighbor.hCost = GetDistance(neighbor, endCell);
                    neighbor.parent = currentCell;

                    if (!openList.Contains(neighbor))
                    {
                        openList.Add(neighbor);

                        if (neighbor != startCell && neighbor != endCell)
                        {
                            neighbor.SetColor(Color.cyan);
                        }
                    }
                }
            }   
        }
        
        
        
    }

    public int GetDistance(Cell a, Cell b)
    {
        int rowDistance = Mathf.Abs(a.row - b.row); //X距离
        int colDistance = Mathf.Abs(a.col - b.col); //Y距离
        return rowDistance + colDistance;
    }

    public void ResetPathData()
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
                {
                    cell.SetColor(Color.green);
                }
                else if (cell == endCell)
                {
                    cell.SetColor(Color.red);
                }
                else if (cell.isWall)
                {
                    cell.SetColor(Color.black);
                }
                else
                {
                    cell.SetColor(Color.white);
                }
            }
        }

        startCell.gCost = 0;
        startCell.hCost = GetDistance(startCell, endCell);
    }

    public List<Cell> GetNeighbours(Cell cell)
    {
        List<Cell> neighbours = new List<Cell>(); //存储上下左右四个格子
        int[,] directions =  //方向
        {
            { -1, 0 },//上 当前格子行数-1 ，y不变
            { 1, 0 },//下 当前格子行数+1 ，y不变
            { 0, -1 },//左当前格子列-1 x不变
            { 0, 1 }//当前格子列+1 x不变
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int newRow = cell.row + directions[i, 0];
            int newCol = cell.col + directions[i, 1];
            if (newRow >= 0 && newRow < row && newCol >= 0 && newCol < col)
            {
                neighbours.Add(grid[newRow, newCol]);//加上下左右4个格子进去，超出地图范围的不加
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
