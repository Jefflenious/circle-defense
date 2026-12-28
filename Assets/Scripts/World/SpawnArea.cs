using UnityEngine;

[System.Serializable]
public struct SpawnArea
{
    [field: SerializeField] public Rect Top;
    [field: SerializeField] public Rect Bottom;
    [field: SerializeField] public Rect Right;
    [field: SerializeField] public Rect Left;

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