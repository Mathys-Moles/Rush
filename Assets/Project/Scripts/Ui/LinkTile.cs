using UnityEngine;

public class LinkTile
{
    private LinkTile() { }

    private const string MAT_PATH_ROOT = "Tile/Material/";
    private const string PREFAB_PATH_ROOT = "Tile/Prefab/";

    private const string _ARROW_PATH = "Arrow";
    private const string _CONVEYOR_PATH = "Conveyor";
    private const string _STOPPER_PATH = "Stopper";
    private const string _TELEPORTER_PATH = "Teleporter";
    private const string _TURNSTILE_PATH = "Turnstile";
    private static readonly string[] _PATHS = new string[5]
    {
        _ARROW_PATH,
        _CONVEYOR_PATH,
        _STOPPER_PATH,
        _TELEPORTER_PATH,
        _TURNSTILE_PATH,
    };
    public static Material GetTexture(TypeOfTile pType) => Resources.Load<Material>(MAT_PATH_ROOT + _PATHS[(int)pType]);
    public static Transform GetPrefab(TypeOfTile pType) => Resources.Load<Transform>(PREFAB_PATH_ROOT + _PATHS[(int)pType]);


}
