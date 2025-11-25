using UnityEngine;
public enum Team { blue, red, purpel, green , yellow }

public static class ColorTeam
{
    private static Color[] _Colors = new Color[5]
    {
        Color.blue, Color.red, Color.magenta,Color.green, Color.yellow,
    };
    public static Color GetTeamColor(Team pTeam)
    {
        return _Colors[(int)pTeam];
    }
}
