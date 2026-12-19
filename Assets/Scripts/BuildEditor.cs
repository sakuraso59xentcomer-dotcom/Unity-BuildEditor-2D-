using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
public class BuildEditor: MonoBehaviour
{
    public static BuildEditor Instance;  
    [SerializeField] private Color buildColor = new Color(0f, 208f / 255f, 208f / 255f, 155f / 255f);
    [SerializeField] private Grid grid;
    [SerializeField] private LayerMask forbittenZoneLayer;
    [SerializeField] private float maxDistanceBuild;
    [SerializeField] private Dictionary<Vector3Int, GameObject> _occupiedCells = new Dictionary<Vector3Int, GameObject>();
    [SerializeField] private Blocks _blockData;
    [SerializeField] private float speedBuildAnim;
    private SpriteRenderer _spriteRenderer;
    private bool _isOpenBuiuldEditor = false;
    private int _uiLayerID;
    private int _decorLayerID;
    public void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _uiLayerID = SortingLayer.NameToID("UI");
        _decorLayerID = SortingLayer.NameToID("Decor");
        Instance = this;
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
    private Vector3 rotationObj;
    public void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject() && !_isOpenBuiuldEditor) return;
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
        mouseWorldPos.z = 0f;
        Vector3Int cellPos = grid.WorldToCell(mouseWorldPos);
        transform.position = grid.GetCellCenterWorld(cellPos);
        if (Input.GetMouseButtonDown(1))
        {
            RemoveBlock(cellPos);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            rotationObj.z += 90f;
            if (rotationObj.z >= 360) rotationObj.z = 0f;
            transform.rotation = Quaternion.Euler(rotationObj);
        }
        if (!CanPlace(cellPos)) return;
        if (Input.GetMouseButtonDown(0))
        {
            GameObject spawnObj = Instantiate(_blockData.prefab, transform.position, transform.rotation, null);
            Occupied(cellPos, spawnObj);
            StartCoroutine(effectBuild(spawnObj));
        }
    }
    public void OpenBuildEditor(ItemData block)
    {
        if (block is Blocks blockSO) _blockData = blockSO;
        _spriteRenderer.color = buildColor;
        _spriteRenderer.sprite = _blockData._sprite[0];
        _isOpenBuiuldEditor = true;
    }
    public void CloseBuildEditor()
    {
        _spriteRenderer.sprite = null;
        _isOpenBuiuldEditor = false;
    }
    private void RemoveBlock(Vector3Int center)
    {
        if (_occupiedCells.TryGetValue(center, out GameObject obj))
        {
            Destroy(obj);
            _occupiedCells.Remove(center);
        }
    }
    private void Occupied(Vector3Int center, GameObject obj)
    {
        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                if (!_blockData.cells[y * 3 + x]) continue;
                _occupiedCells.Add(center + new Vector3Int(x - 1, y - 1, 0), obj);
            }
        }
    }
    private bool CanPlace(Vector3Int center)
    {
        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                if (!_blockData.cells[y * 3 + x]) continue;
                Vector3Int target = center + new Vector3Int(x - 1, y - 1, 0);
                if (_occupiedCells.TryGetValue(target, out GameObject obj))
                {
                    _spriteRenderer.color = Color.red;
                    return false;
                }
                Vector3 sizeCell = grid.cellSize * 0.9f;
                Vector3 cellWorldCenter = grid.GetCellCenterWorld(target);
                Collider2D hit = Physics2D.OverlapBox(cellWorldCenter, sizeCell, 0f, forbittenZoneLayer);
                if (hit != null)
                {
                    _spriteRenderer.color = Color.red;
                    return false;
                }
            }
        }
        _spriteRenderer.color = buildColor;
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
        while (t < speedBuildAnim)
        {
            t += Time.deltaTime;
            float progress = t / speedBuildAnim;
            childTransform.transform.localScale = Vector3.Lerp(targetScale, startScale, progress);
            yield return null;
        }
        spriteRenderer.sortingLayerID = _decorLayerID;
        spriteRenderer.sortingOrder = 1;
    }
}
