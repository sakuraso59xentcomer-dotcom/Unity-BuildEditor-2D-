using UnityEngine;
[CreateAssetMenu(fileName = "ItemBlock", menuName = "Inventory/Blocks")]
// ItemData is an external example class: replace it with your own base item class.
public class Blocks : ItemData
{
  [Header("Block Settings")]
  public bool useAutoTile = false;
  public Sprite[] sprites = new Sprite[16];
  public Sprite sprite;
  public bool[] cells =
    {
        false, false, false,
        false, true,  false,
        false, false, false
    };

}

