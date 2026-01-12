using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tray : MonoBehaviour
{
    private float moveDuration = 0.05f;
    [SerializeField] private bool onlyX = false, onlyY = false;

    private Camera cam;
    private BoardManager board; 
    private bool isDragging;
    private Vector2Int startGridPos;
    [SerializeField] private List<Vector2Int> occupiedCells;
    private Dictionary<Vector2Int, Transform> cellToTransform = new Dictionary<Vector2Int, Transform>();

    public bool IsDone { get; private set; } = false;
    public bool isMoving { get; private set; } = false;
    private int isArrow = 0;
    Tweener dragTween;

    [Header("Tray Settings")]
    public PuzzleColor trayColor;


    void Start()
    {
        StartCoroutine(SetUp());
    }

    private IEnumerator SetUp()
    {
        yield return null;
        cam = Camera.main;
        board = FindFirstObjectByType<BoardManager>(); 
        if (onlyX || onlyY)
        {
            isArrow = 1;
        }
        UpdateOccupiedCells();
        startGridPos = board.WorldToGrid(transform.position);
        board.PlaceTray(this, startGridPos, occupiedCells);
    }

    // --- (Các hàm Input Handlers giữ nguyên) ---
    #region Input Handlers
    private void Update()
    {
        if (IsDone || isMoving) return;
    }

    public void Down()
    {
        if (IsDone) return;
        isDragging = true;
        UpdateOccupiedCells();
        startGridPos = board.WorldToGrid(transform.position);
        board.ClearTray(this);
    }

    public void Drag()
    {
        if (!isDragging || IsDone) return;

        Vector3 mouseWorld = GetMouseWorldPos();
        Vector2Int gridPos = board.WorldToGrid(mouseWorld);

        if (onlyX) gridPos.y = startGridPos.y;
        if (onlyY) gridPos.x = startGridPos.x;

        if (dragTween != null && dragTween.IsActive()) return;

        Vector2Int delta = gridPos - startGridPos;
        if (delta == Vector2Int.zero) return;

        Vector2Int step = Vector2Int.zero;
        if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
            step = new Vector2Int(Mathf.Clamp(delta.x, -1, 1), 0);
        else
            step = new Vector2Int(0, Mathf.Clamp(delta.y, -1, 1));

        Vector2Int nextPos = startGridPos + step;
        bool moved = TryStepTo(nextPos);

        if (!moved)
        {
            Vector2Int altStep = (step.x != 0)
                ? new Vector2Int(0, Mathf.Clamp(delta.y, -1, 1))
                : new Vector2Int(Mathf.Clamp(delta.x, -1, 1), 0);

            if (altStep != Vector2Int.zero)
            {
                nextPos = startGridPos + altStep;
                moved = TryStepTo(nextPos);
            }
        }
    }

    public void Up()
    {
        if (IsDone) return;
        isDragging = false;
        if (!IsDone)
        {
            startGridPos = board.WorldToGrid(transform.position);
            board.PlaceTray(this, startGridPos, occupiedCells);
        }
    }
    #endregion

    // -----------------------------------------------------------------
    // LOGIC DI CHUYỂN VÀ THOÁT RA
    // -----------------------------------------------------------------

    private bool TryStepTo(Vector2Int targetGrid)
    {
        // 1. Kiểm tra di chuyển bình thường
        if (board.CanPlaceAt(this, targetGrid, occupiedCells))
        {
            Vector3 targetWorld = board.GridToWorld(targetGrid);
            if (dragTween != null && dragTween.IsActive()) dragTween.Kill();
            dragTween = transform.DOMove(targetWorld, moveDuration).SetEase(Ease.OutQuad);
            startGridPos = targetGrid;
            return true;
        }

        // 2. Kiểm tra đi vào cửa
        if (CheckForExit(targetGrid))
        {
            isMoving = true;
            IsDone = true;
            board.ClearTray(this); 
            
            GameManager.Instance.OnTrayExited();

            Vector3 targetWorld = board.GridToWorld(targetGrid);
            if (dragTween != null && dragTween.IsActive()) dragTween.Kill();

            dragTween = transform.DOMove(targetWorld, moveDuration).SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    // ✅ THAY ĐỔI: Gọi hàm PlayParticle (không có vị trí)
                    board.PlayParticle(this.trayColor);

                    transform.DOScale(Vector3.zero, 0.2f).OnComplete(() => gameObject.SetActive(false));
                });
                
            startGridPos = targetGrid;
            return true;
        }
        
        return false;
    }

    // -----------------------------------------------------------------
    // ✅ HÀM KIỂM TRA CỬA (LOGIC ĐÃ SỬA LỖI L-BLOCK)
    // -----------------------------------------------------------------
    private bool CheckForExit(Vector2Int targetGrid)
    {
        List<Vector2Int> onBoardCells = new List<Vector2Int>();
        List<Vector2Int> exitingCells = new List<Vector2Int>();

        // 1. Sắp xếp các ô: ô nào còn trên board, ô nào đi ra ngoài
        foreach (var cellOffset in occupiedCells)
        {
            Vector2Int newCellPos = targetGrid + cellOffset;
            if (board.IsWithinBounds(newCellPos))
            {
                onBoardCells.Add(newCellPos);
            }
            else
            {
                exitingCells.Add(newCellPos);
            }
        }

        // 2. Nếu không có ô nào đi ra ngoài, đây không phải là cử động thoát
        if (exitingCells.Count == 0) return false;

        // 3. Kiểm tra các ô đi ra ngoài (exitingCells):
        // Chúng TẤT CẢ phải nằm trên CÙNG MỘT cửa.
        ExitGate firstGate = null;
        foreach (var cell in exitingCells)
        {
            ExitGate gate = board.GetGateAt(cell);
            
            // Nếu một ô đi ra ngoài mà không trúng cửa nào -> Thất bại
            if (gate == null) 
            {
                return false; 
            }
            
            if (firstGate == null)
            {
                firstGate = gate; // Lưu lại cửa đầu tiên tìm thấy
            }
            // Nếu ô này nằm trên một cửa KHÁC -> Thất bại
            else if (firstGate != gate) 
            {
                return false;
            }
        }

        // 4. Kiểm tra các ô còn lại trên board (onBoardCells):
        // Chúng không được bị chặn bởi khối khác.
        foreach (var cell in onBoardCells)
        {
            if (!board.IsCellEmpty(this, cell)) return false;
        }

        // 5. KIỂM TRA MÀU
        if (firstGate.gateColor != this.trayColor) {
            return false; // Màu không khớp
        }

        // 6. KIỂM TRA KÍCH THƯỚC (Logic đã sửa cho L-Block)
        Vector2Int trayDims = board.GetTrayDimensions(occupiedCells);

        if (firstGate.orientation == GateOrientation.Vertical)
        {
            // Cửa DỌC: Kiểm tra Chiều CAO (Y) của block
            if (trayDims.y > firstGate.length) return false;
        }
        else // Horizontal
        {
            // Cửa NGANG: Kiểm tra Chiều RỘNG (X) của block
            if (trayDims.x > firstGate.length) return false;
        }

        return true; // Hợp lệ!
    }

    // --- (Các hàm Utility: UpdateOccupiedCells, GetMouseWorldPos, Boom, Shrink giữ nguyên) ---
    #region Utility Methods
    void UpdateOccupiedCells()
    {
        occupiedCells = new List<Vector2Int>();
        cellToTransform.Clear();
        Vector2Int trayOrigin = board.WorldToGrid(transform.position);
        for (int i = 0; i < transform.childCount - isArrow; i++)
        {
            Transform child = transform.GetChild(i);
            Vector2Int gridOffset = board.WorldToGrid(child.position) - trayOrigin;
            occupiedCells.Add(gridOffset);
            cellToTransform[gridOffset] = child;
        }
    }

    Vector3 GetMouseWorldPos()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        plane.Raycast(ray, out float enter);
        return ray.GetPoint(enter);
    }

    public void Boom()
    {
        startGridPos = board.WorldToGrid(transform.position);
        board.ClearTray(this);
        transform.DOScale(Vector3.zero, 0.15f).SetEase(Ease.OutBounce).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }

    public void Shrink()
    {
        board.ClearTray(this);
        if (isArrow != 0)
        {
            isArrow = 0;
            onlyX = false;
            onlyY = false;
            Destroy(transform.GetChild(transform.childCount - 1).gameObject);
        }
        int childCount = transform.childCount;
        for (int i = 1; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);
            child.DOScale(Vector3.zero, 0.2f)
                .SetEase(Ease.InBack)
                .OnComplete(() => { Destroy(child.gameObject); });
        }
        DOVirtual.DelayedCall(0.25f, () => { IsDone = true; });
        if (transform.childCount - isArrow >= 1)
        {
            transform.GetChild(0).localPosition = new Vector3(0f, 0.01f, 0f);
        }
        UpdateOccupiedCells();
        startGridPos = board.WorldToGrid(transform.position);
        board.PlaceTray(this, startGridPos, occupiedCells);
    }
    #endregion
}