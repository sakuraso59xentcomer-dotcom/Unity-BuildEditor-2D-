// NOT PART OF THIS REPOSITORY'S MAIN SYSTEM (Build Editor and AutoTiling).
// Example hotbar UI slot.
// Use your own implementation in your project.

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;
public class BuildSlot : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _countText;
    [SerializeField] private float fadeSpeed;
    [HideInInspector] public int indexSlot;
    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
    }
    public void OnPointerClick(PointerEventData eventData) => BuildHotbarController.Instance.SelectedSlot(_rectTransform, indexSlot);
    public void UpdateIcon(ItemData item, int count)
    {
        if (item != null || count > 0)
        {
            _icon.sprite = item.icon;
            _icon.enabled = true;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
            gameObject.SetActive(true);
            StartCoroutine(FadeUI(1f));
        }
        else
        {
            _icon.enabled = false;
            _icon.sprite = null;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            if (gameObject.activeInHierarchy) StartCoroutine(FadeUI(0f));
        }
        if (count > 1) _countText.text = "" + count;
        else _countText.text = "";
    }
    private IEnumerator FadeUI(float target)
    {
        while (!Mathf.Approximately(_canvasGroup.alpha, target))
        {
            _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, target, fadeSpeed * Time.deltaTime);
            yield return null;
        }
        if (target == 0) gameObject.SetActive(false);
    }
}
