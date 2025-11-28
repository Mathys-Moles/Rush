using UnityEngine;

public class TilePlacer : MonoBehaviour
{
    private TileUi _Tile;
    private void OnEnable()
    {
        TileUi.OnSelect += SetTile;
        CameraControler.OnCollide += OnClick;
    }
    private void OnDisable()
    {
        TileUi.OnSelect -= SetTile;
        CameraControler.OnCollide -= OnClick;
    }
    private void SetTile(TileUi pTile)
    {
        _Tile = pTile;
    }
    private void OnClick(RaycastHit pHit)
    {
        if (_Tile == null) return;
        ActionTile lTile = ActionTile.Create(_Tile.Resource, pHit.collider.transform.position, pHit.transform.rotation, _Tile);
        _Tile.Consume();
        if (_Tile.Count == 0) _Tile = _Tile.GetNext();
    }
}
