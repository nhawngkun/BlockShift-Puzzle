using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using System;

// -----------------------------------------------------------------
// ĐỊNH NGHĨA ENUM MÀU VÀ LỚP CHUYỂN ĐỔI
// -----------------------------------------------------------------

public enum PuzzleColor
{
    Hong,
    XanhDuong,
    XanhLa,
    Vang
}

public static class ColorConverter
{
    public static Color GetColor(PuzzleColor color)
    {
        switch (color)
        {
            case PuzzleColor.Hong: return Color.magenta;
            case PuzzleColor.XanhDuong: return Color.blue;
            case PuzzleColor.XanhLa: return Color.green;
            case PuzzleColor.Vang: return Color.yellow;
            default: return Color.white;
        }
    }
}

// -----------------------------------------------------------------
// CÁC ĐỊNH NGHĨA CẤU TRÚC (CLASS)
// -----------------------------------------------------------------

[System.Serializable]
public enum GateOrientation
{
    Vertical,
    Horizontal
}

[System.Serializable]
public class ExitGate
{
    public Vector2Int startPosition;
    public GateOrientation orientation = GateOrientation.Vertical;
    public int length = 1;
    public PuzzleColor gateColor;
}


public class BoardManager : MonoBehaviour
{
    [Header("Board Settings")]
    public int cols = 8;
    public int rows = 8;
    public float cellSize = 1f;

    [Header("Exit Gates")]
    public List<ExitGate> exitGates = new List<ExitGate>();

    [Header("References")]
    [SerializeField] private Transform board;
    [SerializeField] private GameObject tilePrefab;

    // Quản lý VFX (dùng Particle System đã đặt sẵn)
    [Header("VFX Settings (Dành cho level này)")]
    [Tooltip("Gán Particle System màu Hồng đã đặt sẵn trong Scene")]
    public ParticleSystem vfxHong;
    [Tooltip("Gán Particle System màu Xanh Dương đã đặt sẵn trong Scene")]
    public ParticleSystem vfxXanhDuong;
    [Tooltip("Gán Particle System màu Xanh Lá đã đặt sẵn trong Scene")]
    public ParticleSystem vfxXanhLa;
    [Tooltip("Gán Particle System màu Vàng đã đặt sẵn trong Scene")]
    public ParticleSystem vfxVang;


    private Tray[,] grid;
    private bool[,] hasTile;
    private Vector2Int offset;

    void Start()
    {
        grid = new Tray[cols, rows];
        hasTile = new bool[cols, rows];
        offset = new Vector2Int(cols / 2, rows / 2);
        GenerateBoard();
    }

    private void GenerateBoard()
    {
        if (tilePrefab == null) return;
        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                hasTile[x, y] = true;
                Vector3 worldPos = GridToWorld(new Vector2Int(x, y));
                GameObject tile = Instantiate(tilePrefab, worldPos, Quaternion.identity, board);
                tile.name = $"Tile_{x}_{y}";
                tile.transform.localScale = new Vector3(cellSize * 0.1f , cellSize * -0.1f, cellSize * 0.1f);
            }
        }
    }
    
    // --- (Các hàm Lưới (Grid) cơ bản giữ nguyên) ---
    #region Core Grid Functions
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x / cellSize) + offset.x;
        int y = Mathf.RoundToInt(worldPos.z / cellSize) + offset.y;
        return new Vector2Int(x, y);
    }

    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        int x = gridPos.x - offset.x;
        int y = gridPos.y - offset.y;
        return new Vector3(x * cellSize, 0, y * cellSize);
    }

    public bool CanPlaceAt(Tray tray, Vector2Int origin, List<Vector2Int> occupiedCells)
    {
        foreach (var cell in occupiedCells)
        {
            int x = origin.x + cell.x;
            int y = origin.y + cell.y;
            if (x < 0 || y < 0 || x >= cols || y >= rows) return false;
            if (!hasTile[x, y]) return false;
            var occupying = grid[x, y];
            if (occupying != null && occupying != tray) return false;
        }
        return true;
    }

    public void PlaceTray(Tray tray, Vector2Int gridPos, List<Vector2Int> occupiedCells)
    {
        foreach (var cell in occupiedCells)
        {
            int x = gridPos.x + cell.x;
            int y = gridPos.y + cell.y;
            grid[x, y] = tray;
        }
    }

    public void ClearTray(Tray tray)
    {
        for (int i = 0; i < cols; i++)
            for (int j = 0; j < rows; j++)
                if (grid[i, j] == tray)
                    grid[i, j] = null;
    }
    #endregion

    // --- (Các hàm Hỗ trợ Cửa (Gate Helpers) giữ nguyên) ---
    #region Gate Helper Functions
    public bool IsWithinBounds(Vector2Int gridPos)
    {
        return gridPos.x >= 0 && gridPos.y >= 0 && gridPos.x < cols && gridPos.y < rows;
    }

    public bool IsCellEmpty(Tray askingTray, Vector2Int gridPos)
    {
        if (!IsWithinBounds(gridPos)) return false;
        if (!hasTile[gridPos.x, gridPos.y]) return false;
        var occupying = grid[gridPos.x, gridPos.y];
        if (occupying != null && occupying != askingTray) return false;
        return true;
    }

    public ExitGate GetGateAt(Vector2Int cellPos)
    {
        foreach (var gate in exitGates)
        {
            if (gate.orientation == GateOrientation.Vertical)
            {
                if (cellPos.x == gate.startPosition.x &&
                    cellPos.y >= gate.startPosition.y &&
                    cellPos.y < gate.startPosition.y + gate.length)
                {
                    return gate;
                }
            }
            else // Horizontal
            {
                if (cellPos.y == gate.startPosition.y &&
                    cellPos.x >= gate.startPosition.x &&
                    cellPos.x < gate.startPosition.x + gate.length)
                {
                    return gate;
                }
            }
        }
        return null;
    }

    public Vector2Int GetTrayDimensions(List<Vector2Int> occupiedCells)
    {
        if (occupiedCells.Count == 0) return Vector2Int.zero;
        Vector2Int min = occupiedCells[0];
        Vector2Int max = occupiedCells[0];
        foreach (var cell in occupiedCells)
        {
            min.x = Mathf.Min(min.x, cell.x);
            min.y = Mathf.Min(min.y, cell.y);
            max.x = Mathf.Max(max.x, cell.x);
            max.y = Mathf.Max(max.y, cell.y);
        }
        return new Vector2Int((max.x - min.x) + 1, (max.y - min.y) + 1);
    }
    #endregion
    
    // --- (Hàm OnDrawGizmos giữ nguyên) ---
    #region Gizmos
    private void OnDrawGizmos()
    {
        Vector2Int gizmoOffset = new Vector2Int(cols / 2, rows / 2);
        Vector3 cell00_center_local = new Vector3( (0 - gizmoOffset.x) * cellSize, 0, (0 - gizmoOffset.y) * cellSize );
        Vector3 gridBottomLeft_local = cell00_center_local - new Vector3(cellSize * 0.5f, 0, cellSize * 0.5f);
        Vector3 cellMax_center_local = new Vector3( ((cols - 1) - gizmoOffset.x) * cellSize, 0, ((rows - 1) - gizmoOffset.y) * cellSize );
        Vector3 gridTopRight_local = cellMax_center_local + new Vector3(cellSize * 0.5f, 0, cellSize * 0.5f);
        Vector3 gridBottomLeft_world = transform.position + gridBottomLeft_local;
        Vector3 gridTopRight_world = transform.position + gridTopRight_local;
        float yPos = transform.position.y;
        
        Gizmos.color = Color.white; 
        for (int i = 0; i <= cols; i++)
        {
            float x = gridBottomLeft_world.x + i * cellSize;
            Vector3 from = new Vector3(x, yPos, gridBottomLeft_world.z);
            Vector3 to = new Vector3(x, yPos, gridTopRight_world.z);
            Gizmos.DrawLine(from, to);
        }
        for (int i = 0; i <= rows; i++)
        {
            float z = gridBottomLeft_world.z + i * cellSize;
            Vector3 from = new Vector3(gridBottomLeft_world.x, yPos, z);
            Vector3 to = new Vector3(gridTopRight_world.x, yPos, z);
            Gizmos.DrawLine(from, to);
        }
        Gizmos.color = Color.yellow;
        Vector3 center = (gridBottomLeft_world + gridTopRight_world) * 0.5f;
        Vector3 size = new Vector3(cols * cellSize, 0.01f, rows * cellSize);
        Gizmos.DrawWireCube(center, size);

        if (exitGates == null) return;
        
        foreach (var gate in exitGates)
        {
            Gizmos.color = ColorConverter.GetColor(gate.gateColor); 
            
            for (int i = 0; i < gate.length; i++)
            {
                Vector2Int cellPos = gate.startPosition;
                if (gate.orientation == GateOrientation.Vertical)
                    cellPos.y += i;
                else
                    cellPos.x += i;
                
                int x = cellPos.x - gizmoOffset.x;
                int y = cellPos.y - gizmoOffset.y;
                Vector3 worldPos = transform.position + new Vector3(x * cellSize, 0, y * cellSize);
                Gizmos.DrawCube(worldPos, new Vector3(cellSize, 0.1f, cellSize) * 0.9f);
            }
        }
    }
    #endregion

    // -----------------------------------------------------------------
    // ✅ HÀM QUẢN LÝ VFX (Đã cập nhật)
    // -----------------------------------------------------------------
    
    /// <summary>
    /// Được gọi bởi Tray để chơi hiệu ứng particle (chạy tại chỗ)
    /// </summary>
    public void PlayParticle(PuzzleColor color) // 👈 Đã xóa Vector3 position
    {
        ParticleSystem vfxToPlay = null;
        switch (color)
        {
            case PuzzleColor.Hong:
                vfxToPlay = vfxHong;
                break;
            case PuzzleColor.XanhDuong:
                vfxToPlay = vfxXanhDuong;
                break;
            case PuzzleColor.XanhLa:
                vfxToPlay = vfxXanhLa;
                break;
            case PuzzleColor.Vang:
                vfxToPlay = vfxVang;
                break;
        }

        if (vfxToPlay != null)
        {
            // ✅ THAY ĐỔI: Chỉ gọi Play(). Không di chuyển vị trí.
            vfxToPlay.Play();
        }
        else
        {
            Debug.LogWarning($"Chưa gán ParticleSystem cho màu: {color} trên BoardManager.");
        }
    }
}