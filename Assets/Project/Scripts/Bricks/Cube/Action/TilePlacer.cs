using UnityEngine;

public class TilePlacer : MonoBehaviour
{
    private TileUi _Tile;
    private void Start()
    {
        TileUi.OnSelect += SetTile;
        CameraControler.OnCollide += OnClick;
    }
    private void SetTile(TileUi pTile)
    {
        _Tile = pTile;
        Debug.Log(_Tile.ToString());
    }
    private void OnClick(RaycastHit pHit)
    {
        if(_Tile == null) return;
       ActionTile lTile = ActionTile.Creat(_Tile.Resource, pHit.collider.transform.position, pHit.transform.rotation, _Tile);
       _Tile.Count--;

        if (_Tile.Count == 0) _Tile = _Tile.GetNext();
    }
}
