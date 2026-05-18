using UnityEngine;

public class Cell : MonoBehaviour
{
    public int row;
    public int col;
    public bool isWall;

    private SpriteRenderer spriteRenderer;
    private Spawn spawn;
    
    public int gCost;//起点到目标点的距离
    public int hCost;//目标点到终点的距离

    public int fCost//起点到终点的距离
    {
        get { return gCost + hCost; }
    }
    public Cell parent;//从哪个格子走到当前格子
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(int row, int col, Spawn spawn)
    {
        this.row = row;
        this.col = col;
        this.spawn = spawn;
        isWall = false;
        SetColor(Color.white);
    }

    private void OnMouseDown()
    {
        spawn.OnCellClicked(this);
    }

    public void SetColor(Color color)
    {
        spriteRenderer.color = color;
    }
}
