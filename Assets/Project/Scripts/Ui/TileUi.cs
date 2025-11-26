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
        set
        {
            _Count = value;
            _CountUi.text = value.ToString();
        }
    }
    private void Awake()
    {
        TileUiList.Add(this);
    }
    private void SetTexture(Material pMat) => _Image.material = pMat;
    public TileUi SetTile(TileData lResource)
    {
        Count = lResource.count;
        SetTexture(LinkTile.GetTexture(lResource.type));
        _Image.rectTransform.eulerAngles = Vector3.forward * lResource.angle;
        Resource = lResource;
        return this;
    }
    public void Click()
    {
        if (Count > 0) OnSelect?.Invoke(this);
    }
    public TileUi GetNext()
    {
        int lIndex = TileUiList.IndexOf(this);
        int lNextIndex = lIndex + 1;
        if (lNextIndex > TileUiList.Count - 1) lNextIndex = 0;
        while(TileUiList[lNextIndex].Count < 1)
        {
            if(lNextIndex == lIndex) return null;
            lNextIndex++;
            if (lNextIndex > TileUiList.Count - 1) lNextIndex = 0;
        }
        return TileUiList[lNextIndex];
    }
    public static TileUi Create(TileData pDate) => Instantiate(PathManager.GetInstance().tileUiPrefab, PathManager.GetInstance().UiTileContainer).SetTile(pDate);

}
