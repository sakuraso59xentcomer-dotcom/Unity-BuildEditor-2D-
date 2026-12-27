// NOT PART OF THIS REPOSITORY'S MAIN SYSTEM (Build Editor and AutoTiling).
// Example build hotbar: opens the Build Editor and passes the selected block to it.
// Use your own implementation in your project.

using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;
public partial class BuildHotbarController : MonoBehaviour
{
    public event Action OpenBuildEditor;
    public event Action CloseBuildEditor;
    [AutoStaticsCleanup] public static BuildHotbarController Instance;
    [SerializeField] private GameObject selectionFrame;
    [SerializeField] private SpriteRenderer visualCellsBuild;
    [SerializeField] private float fadeSpeed;
    [HideInInspector] public ItemContainer_new itemContainer;
    private List<BuildSlot> _buildSlots = new List<BuildSlot>();
    private int selectedIndex = -1;
    private bool isOpen = false;
    private CanvasGroup _canvasGroup;
    private float _targetAlpha;
    private void Awake()
    {
        Instance = this;
        _buildSlots.AddRange(GetComponentsInChildren<BuildSlot>());
        itemContainer = GetComponent<ItemContainer_new>();
        _canvasGroup = GetComponentInParent<CanvasGroup>();
        for (int i = 0; i < _buildSlots.Count; i++) _buildSlots[i].indexSlot = i;
    }
    private void Update()
    {
        if (!Mathf.Approximately(_canvasGroup.alpha, _targetAlpha))
            _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, _targetAlpha, fadeSpeed * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (isOpen) Close();
            else Open();
        }
    }
    public void SelectedSlot(RectTransform rectTransform, int index)
    {
        selectedIndex = index;
        if (selectionFrame.transform.parent == rectTransform) return;
        RectTransform rectTransformFrame = selectionFrame.GetComponent<RectTransform>();
        rectTransformFrame.SetParent(rectTransform, false);
        rectTransformFrame.SetAsFirstSibling();
        Vector2 pos = new Vector2(0.5f, 0.5f);
        rectTransformFrame.anchorMin = pos;
        rectTransformFrame.anchorMax = pos;
        rectTransformFrame.pivot = pos;
        rectTransformFrame.anchoredPosition = Vector2.zero;
        if (!selectionFrame.activeSelf) selectionFrame.SetActive(true);
        BuildEditor.Instance.UpdateBlock(itemContainer.itemStacks[selectedIndex].itemData);
    }
    public virtual void UpdateSlot()
    {
        // The number of UI slots must match the number of stacks in itemContainer, otherwise an error is logged.
        if (itemContainer.itemStacks.Count == _buildSlots.Count)
        {
            for (var i = 0; i < _buildSlots.Count; i++)
            {
                if (itemContainer.itemStacks[i].itemData == null || itemContainer.itemStacks[i].count <= 0)
                {
                    itemContainer.itemStacks[i].itemData = null;
                    itemContainer.itemStacks[i].count = 0;
                    _buildSlots[i].UpdateIcon(null, 0);
                }
                else _buildSlots[i].UpdateIcon(itemContainer.itemStacks[i].itemData, itemContainer.itemStacks[i].count);
            }
            if (selectedIndex >= 0)
            {
                var currentStack = itemContainer.itemStacks[selectedIndex];
                if (currentStack.itemData == null || currentStack.count <= 0)
                {
                    BuildEditor.Instance.UpdateBlock(null);
                    selectedIndex = -1;
                    selectionFrame.transform.SetParent(transform.root);
                    selectionFrame.SetActive(false);
                }
            }
        }
        else Debug.LogError("count slots != count itemStacks");
    }
    private void ClearItemContainer()
    {
        for (int i = 0; i < itemContainer.itemStacks.Count; i++)
        {
            itemContainer.itemStacks[i].count = 0;
            itemContainer.itemStacks[i].itemData = null;
        }
    }
    private void Open()
    {
        ClearItemContainer();
        // Replace with your inventory container reference or item-import method.
        ImportItem(InventoryController_new.Instance.itemContainer);
        OpenBuildEditor?.Invoke();
        isOpen = true;
        BuildEditor.Instance.OpenBuildEditor();
        visualCellsBuild.enabled = true;
        _targetAlpha = 1f;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
    }
    private void Close()
    {
        isOpen = false;
        CloseBuildEditor?.Invoke();
        BuildEditor.Instance.CloseBuildEditor();
        selectedIndex = -1;
        _targetAlpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
        selectionFrame.SetActive(false);
        visualCellsBuild.enabled = false;
        selectionFrame.transform.SetParent(transform.root);
    }
    private void ImportItem(ItemContainer_new itemContainer)
    {
        var stacks = itemContainer.itemStacks;
        for (int i = 0; i < stacks.Count; i++)
        {
            if (stacks[i].itemData is Blocks)
                this.itemContainer.AdditemUnlimited(stacks[i].itemData, stacks[i].count);
        }
        UpdateSlot();
    }
}