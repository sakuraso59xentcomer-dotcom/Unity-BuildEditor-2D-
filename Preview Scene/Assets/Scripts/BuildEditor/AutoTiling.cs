using UnityEngine;

public class AutoTiling : MonoBehaviour
{
    [SerializeField] private Blocks _block;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private LayerMask blockLayer;
    [SerializeField] private float gridSize;
    private void Start()
    {
        UpdateSprite();
        UpdateOffset(false);
    }
    private void OnDestroy() => UpdateOffset(true);
    private void UpdateSprite(AutoTiling ignoredWall = null)
    {
        if (this == null) return;
        int mask = 0;
        if (HasWallAt(transform.up, ignoredWall)) mask += 1;
        if (HasWallAt(transform.right, ignoredWall)) mask += 2;
        if (HasWallAt(-transform.up, ignoredWall)) mask += 4;
        if (HasWallAt(-transform.right, ignoredWall)) mask += 8;
        _spriteRenderer.sprite = _block.sprites[mask];
    }
    private bool HasWallAt(Vector3 direction, AutoTiling ignoredWall)
    {
        AutoTiling wall = GetWallAt(direction);
        if (wall == null || wall == ignoredWall) return false;
        return Quaternion.Angle(wall.transform.rotation, transform.rotation) < 1;
    }
    private void UpdateOffset(bool ignoreThis)
    {
        Vector3[] dirs = { Vector2.up, Vector2.right, Vector2.down, Vector2.left };
        foreach (Vector3 dir in dirs)
        {
            AutoTiling target = GetWallAt(dir);
            if (target != null && target != this)
            {
                if (ignoreThis) target.UpdateSprite(this);
                else target.UpdateSprite();
            }
        }
    }
    private AutoTiling GetWallAt(Vector3 direction)
    {
        Vector3 checkPos = transform.position + direction * gridSize;
        Collider2D hit = Physics2D.OverlapPoint(checkPos, blockLayer);
        if (hit != null && hit.TryGetComponent(out AutoTiling wall)) return wall;
        return null;
    }
}
