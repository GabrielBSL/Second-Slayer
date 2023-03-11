using UnityEngine;
using UnityEngine.Tilemaps;

public interface IEditorBrush
{
    public void UseTilemapBrush(Tilemap tilemap, RuleTile ruleTile);
}
