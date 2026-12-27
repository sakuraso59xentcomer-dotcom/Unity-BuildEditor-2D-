// NOT PART OF THIS REPOSITORY'S MAIN SYSTEM (Build Editor and AutoTiling).
// Example inventory UI slot.
// Use your own implementation in your project.

using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class InvSlots : MonoBehaviour
{
    [SerializeField]private Image icon;
    [SerializeField]private TMP_Text text;
    public void UpdateIcon(ItemData itemData, int count)
    {
        if (count <= 0)
        {
            icon.enabled = false;
            icon.sprite = null;
            text.text = "";
        }
        else
        {
            icon.sprite = itemData.icon;
            icon.enabled = true;
        }

        if (count > 1) text.text = "" + count;
        else text.text = "";
    }
}
