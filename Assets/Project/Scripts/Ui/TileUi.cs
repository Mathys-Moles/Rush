using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TileUi : MonoBehaviour
{
    [SerializeField] private Text _CountUi;
    [SerializeField] private Image _Image;
    public TileData Resource { get; private set; }
    public static Action<TileUi> OnSelect;
    private static List<TileUi> TileUiList = new();
    private int _Count;
    public int Count
    {
        get { return _Count; }
        private set
        {
            _Count = value;
            _CountUi.text = value.ToString();
        }
    }
    private void Awake() => TileUiList.Add(this);
    public void Release() => Count++;
    public void Consume() => Count--;
    public void Click()
    {
        if (Count > 0) OnSelect?.Invoke(this);
    }
    public TileUi GetNext()
    {
        int lIndex = TileUiList.IndexOf(this);
        int lNextIndex = lIndex + 1;
        if (lNextIndex > TileUiList.Count - 1) lNextIndex = 0;
        while (TileUiList[lNextIndex].Count < 1)
        {
            if (lNextIndex == lIndex) return null;
            lNextIndex++;
            lNextIndex = WrapIndex(lNextIndex, TileUiList.Count);
        }
        return TileUiList[lNextIndex];
    }
    private int WrapIndex(int pIndex ,int pListCount) => (pIndex > pListCount - 1) ? 0 : pIndex;
    public TileUi SetTile(TileData lResource)
    {
        Count = lResource.count;
        _Image.material = LinkTile.GetTexture(lResource.type);
        _Image.rectTransform.eulerAngles = Vector3.forward * lResource.angle;
        Resource = lResource;
        return this;
    }
    public static TileUi Create(TileData pDate) => Instantiate(PathManager.GetInstance().tileUiPrefab, PathManager.GetInstance().UiTileContainer).SetTile(pDate);
}
