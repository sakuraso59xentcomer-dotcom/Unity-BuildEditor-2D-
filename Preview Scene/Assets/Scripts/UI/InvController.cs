// NOT PART OF THIS REPOSITORY'S MAIN SYSTEM (Build Editor and AutoTiling).
// Example inventory controller.
// Use your own implementation in your project.

using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;
public partial class InventoryController_new : MonoBehaviour
{
    [AutoStaticsCleanup] public static InventoryController_new Instance;
    [SerializeField] private float fadeSpeed;
    [HideInInspector] public ItemContainer_new itemContainer;
    private CanvasGroup _canvasGroup;
    private List<InvSlots> _invSlots = new List<InvSlots>();
    private bool _isOpen = false;
    private bool _isOpenBuildEditor = false;
    private float _targetAlpha;
    protected void Awake()
    {
        Instance = this;
        _canvasGroup = GetComponent<CanvasGroup>();
        _invSlots.AddRange(GetComponentsInChildren<InvSlots>());
        itemContainer = GetComponent<ItemContainer_new>();
    }
    public void Start()
    {
        BuildHotbarController.Instance.OpenBuildEditor += BuildHotbarController_Open;
        BuildHotbarController.Instance.CloseBuildEditor += BuildHotbarController_Close;
    }
    private void Update()
    {
        if (!Mathf.Approximately(_canvasGroup.alpha, _targetAlpha))
            _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, _targetAlpha, fadeSpeed * Time.deltaTime);
        if (!_isOpenBuildEditor && Input.GetKeyDown(KeyCode.Tab))
        {
            if (!_isOpen) Open();
            else Close();
        }
    }

    public void Open()
    {
        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.interactable = true;
        _targetAlpha = 1f;
        _isOpen = true;
        UpdateSlot();
    }

    public void Close()
    {
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;
        _targetAlpha = 0f;
        _isOpen = false;
    }
    public void UpdateSlot()
    {
        if (itemContainer.itemStacks.Count == _invSlots.Count)
        {

            for (var i = 0; i < _invSlots.Count; i++)
                if (itemContainer.itemStacks[i].itemData == null || itemContainer.itemStacks[i].count <= 0)
                {
                    itemContainer.itemStacks[i].itemData = null;
                    itemContainer.itemStacks[i].count = 0;
                    _invSlots[i].UpdateIcon(null, 0);
                }
                else _invSlots[i].UpdateIcon(itemContainer.itemStacks[i].itemData, itemContainer.itemStacks[i].count);
        }
        else Debug.Log("count slots != count itemStacks");
    }
    private void BuildHotbarController_Open()
    {
        _targetAlpha = 0f;
        _isOpenBuildEditor = true;
    }
    private void BuildHotbarController_Close() => _isOpenBuildEditor = false;
}