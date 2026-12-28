using UnityEngine;

public struct SpawnArea
{
    public Rect Top;
    public Rect Bottom;
    public Rect Right;
    public Rect Left;

    public SpawnArea(Rect GameArea, float thickness)
    {
        Top = new Rect(
            GameArea.xMin - thickness,
            GameArea.yMax,
            GameArea.width + thickness * 2,
            thickness
        );

        Bottom = new Rect(
            GameArea.xMin - thickness,
            GameArea.yMin - thickness,
            GameArea.width + thickness * 2,
            thickness
        );

        Right = new Rect(
            GameArea.xMax,
            GameArea.yMin,
            thickness,
            GameArea.height
        );

        Left = new Rect(
            GameArea.xMin - thickness,
            GameArea.yMin,
            thickness,
            GameArea.height
        );
    }
}