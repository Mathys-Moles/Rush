using System;

public enum TypeOfTile { Arrow, Conveyor, Stopper, Teleporter, TurnStile }

[Serializable]
public struct TileData
{
    public TypeOfTile type;
    public float angle;
    public int count;
}

