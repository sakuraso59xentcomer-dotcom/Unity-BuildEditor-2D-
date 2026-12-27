using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using Unity.Scripting.LifecycleManagement;
[RequireComponent(typeof(SpriteRenderer))]
public partial class BuildEditor : MonoBehaviour
{
    public struct PlacedBlock
    {
        public GameObject obj;
        public Blocks blockData;
    }
    [AutoStaticsCleanup] public static BuildEditor Instance;
    [SerializeField] private Color buildColor = new Color(0f, 208f / 255f, 208f / 255f, 155f / 255f);
    [SerializeField] private LayerMask forbittenZoneLayer;
    [SerializeField] private float maxBuildDistance;
    [SerializeField] private float durationAnimBuild;
    [SerializeField] private Grid grid;
    [SerializeField] private GameObject selectionBox;
    private Dictionary<Vector3Int, PlacedBlock> _occupiedCells = new Dictionary<Vector3Int, PlacedBlock>();
    private Blocks _blockData;
    private SpriteRenderer _spriteRenderer;
    private Vector3 rotationObj;
    private Vector3 _startSelectionPos;
    private bool _isOpenBuiuldEditor = false;
    private bool _isDragging = false;
    private int _uiLayerID;
    private int _decorLayerID;
    public void Awake()
    {
        Instance = this;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _uiLayerID = SortingLayer.NameToID("UI");
        _decorLayerID = SortingLayer.NameToID("Default");
    }
    public void Update()
    {
        if (!_isOpenBuiuldEditor) return;
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
        mouseWorldPos.z = 0f;
        Vector3Int cellPos = grid.WorldToCell(mouseWorldPos);
        transform.position = grid.GetCellCenterWorld(cellPos);
        UpdateSelectionBox(mouseWorldPos);
        if (_blockData != null && !_isDragging)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                rotationObj.z += 90f;
                if (rotationObj.z >= 360) rotationObj.z = 0f;
                transform.rotation = Quaternion.Euler(rotationObj);
            }
            if (!CanPlace(cellPos))
            {
                _spriteRenderer.color = Color.red;
                return;
            }
            else _spriteRenderer.color = buildColor;
            if (Input.GetMouseButtonDown(0))
            {
                GameObject spawnObj = Instantiate(_blockData.prefab, transform.position, transform.rotation, null);
                Occupied(cellPos, spawnObj);
                StartCoroutine(effectBuild(spawnObj));
                // External systems: replace these four lines with your own item removal and UI refresh.
                InventoryController_new.Instance.itemContainer.RemoveItem(_blockData, 1);
                BuildHotbarController.Instance.itemContainer.RemoveItem(_blockData, 1);
                InventoryController_new.Instance.UpdateSlot();
                BuildHotbarController.Instance.UpdateSlot();
            }
        }
    }
    private void OnDrawGizmos()
    {
        if (_occupiedCells == null || grid == null) return;
        Gizmos.color = Color.red;
        foreach (Vector3Int cell in _occupiedCells.Keys)
        {
            Vector3 center = grid.GetCellCenterWorld(cell);
            Gizmos.DrawWireCube(center, grid.cellSize);
        }
    }
    public void OpenBuildEditor()
    {
        _isOpenBuiuldEditor = true;
    }
    public void CloseBuildEditor()
    {
        _spriteRenderer.sprite = null;
        _isOpenBuiuldEditor = false;
        selectionBox.SetActive(false);
    }
    // ItemData is an external example class: replace it with your own base item class.
    public void UpdateBlock(ItemData block)
    {
        if (block != null)
        {
            if (block is Blocks blockSO) _blockData = blockSO;
            _spriteRenderer.color = buildColor;
            _spriteRenderer.sprite = _blockData.icon;
            transform.rotation = Quaternion.identity;
        }
        else
        {
            _blockData = null;
            _spriteRenderer.sprite = null;
            _spriteRenderer.color = buildColor;
        }
    }
    private void UpdateSelectionBox(Vector3 mousePos)
    {
        mousePos.z = 0;
        if (Input.GetMouseButtonDown(1))
        {
            _startSelectionPos = mousePos;
            _isDragging = true;
            selectionBox.SetActive(true);
            _spriteRenderer.sprite = null;
        }
        if (_isDragging && Input.GetMouseButton(1))
        {
            Vector3 delta = mousePos - _startSelectionPos;
            selectionBox.transform.position = _startSelectionPos + delta * 0.5f;
            selectionBox.transform.localScale = new Vector3(Mathf.Abs(delta.x), Mathf.Abs(delta.y), 1);
        }
        if (_isDragging && Input.GetMouseButtonUp(1))
        {
            selectionBox.SetActive(false);
            _isDragging = false;
            RemoveSelectedBlock(selectionBox.transform.position, selectionBox.transform.localScale);
            if (_blockData != null) _spriteRenderer.sprite = _blockData.icon;
        }
    }
    private void Occupied(Vector3Int center, GameObject obj)
    {
        int steps = Mathf.RoundToInt(rotationObj.z / 90f) % 4;
        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                if (!_blockData.cells[y * 3 + x]) continue;
                PlacedBlock data = new PlacedBlock { blockData = this._blockData, obj = obj };
                _occupiedCells.Add(center + cellRotate(x - 1, y - 1, steps), data);
            }
        }
    }
    private Vector3Int cellRotate(int ox, int oy, int steps)
    {
        switch (steps)
        {
            case 1: return new Vector3Int(-oy, ox, 0);
            case 2: return new Vector3Int(-ox, -oy);
            case 3: return new Vector3Int(oy, -ox, 0);
            default:
                return new Vector3Int(ox, oy, 0);
        }
    }
    private void RemoveSelectedBlock(Vector3 center, Vector3 size)
    {
        Vector3 halfSize = new Vector3(size.x, size.y, 0f) * 0.5f;
        Vector3Int minCell = grid.WorldToCell(center - halfSize);
        Vector3Int maxCell = grid.WorldToCell(center + halfSize);
        for (int y = minCell.y; y <= maxCell.y; y++)
        {
            for (int x = minCell.x; x <= maxCell.x; x++)
            {
                RemoveBlock(new Vector3Int(x, y, 0));
            }
        }
    }
    private void RemoveBlock(Vector3Int center)
    {
        if (!_occupiedCells.TryGetValue(center, out PlacedBlock target)) return;
        List<Vector3Int> cellToRemove = new List<Vector3Int>();
        foreach (KeyValuePair<Vector3Int, PlacedBlock> pair in _occupiedCells)
            if (pair.Value.obj == target.obj) cellToRemove.Add(pair.Key);
        if (cellToRemove.Count > 0)
        {
            for (int i = 0; i < cellToRemove.Count; i++)
            {
                if (_occupiedCells.TryGetValue(cellToRemove[i], out PlacedBlock data))
                {
                    Destroy(data.obj);
                    _occupiedCells.Remove(cellToRemove[i]);
                }
            }
        }
        BuildHotbarController.Instance.itemContainer.AdditemUnlimited(target.blockData, 1);
        // External systems: replace these four lines with your own item return and UI refresh.
        InventoryController_new.Instance.itemContainer.AdditemUnlimited(target.blockData, 1);
        InventoryController_new.Instance.UpdateSlot();
        BuildHotbarController.Instance.UpdateSlot();
    }
    private bool CanPlace(Vector3Int center)
    {
        if (EventSystem.current.IsPointerOverGameObject()) return false;
        // Player is an external example: pass your own player Transform here.
        var playerPos = Player.Instance.transform.position;
        if (Vector3.Distance(playerPos, transform.position) > maxBuildDistance) return false;
        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                if (!_blockData.cells[y * 3 + x]) continue;
                int steps = Mathf.RoundToInt(rotationObj.z / 90f) % 4;
                Vector3Int target = center + cellRotate(x - 1, y - 1, steps);
                if (_occupiedCells.TryGetValue(target, out PlacedBlock obj)) return false;
                Vector3 sizeCell = grid.cellSize * 0.9f;
                Vector3 cellWorldCenter = grid.GetCellCenterWorld(target);
                Collider2D hit = Physics2D.OverlapBox(cellWorldCenter, sizeCell, 0f, forbittenZoneLayer);
                if (hit != null) return false;
            }
        }
        return true;
    }
    private IEnumerator effectBuild(GameObject block)
    {
        float t = 0;
        SpriteRenderer spriteRenderer = block.GetComponentInChildren<SpriteRenderer>();
        Transform childTransform = spriteRenderer.gameObject.GetComponent<Transform>();
        Vector3 startScale = Vector3.one;
        Vector3 targetScale = Vector3.one * 1.5f;
        spriteRenderer.sortingLayerID = _uiLayerID;
        spriteRenderer.sortingOrder = 1;
        while (t < durationAnimBuild)
        {
            t += Time.deltaTime;
            float progress = t / durationAnimBuild;
            childTransform.transform.localScale = Vector3.Lerp(targetScale, startScale, progress);
            yield return null;
        }
        spriteRenderer.sortingLayerID = _decorLayerID;
        spriteRenderer.sortingOrder = 1;
    }
}
