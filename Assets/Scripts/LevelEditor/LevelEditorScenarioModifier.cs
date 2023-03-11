using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelEditorScenarioModifier : MonoBehaviour
{
    public GameObject currentHoldingObject;

    [Header("Tilemap")]
    [SerializeField] private RuleTile groundRuleTile;
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Vector2Int bottomLeft;

    [Header("Grid")]
    [SerializeField] private int numColumns = 10;
    [SerializeField] private int numRows = 10;
    [SerializeField] private float lineWidth = 0.03f;

    public PaintMode CurPaintMode { get; set; }

    private bool _modifyGrid;

    private LineRenderer lineRenderer;

    private Vector3 lastColumnPos;
    private Vector3 lastRowPos;

    private bool[,] _groundOccupation;
    private RuleTile[,] _gridTiles;

    private Vector2 _snappedPosition;

    private Vector2 _previousHighlightedTile;
    private bool _highlighting;

    private Vector2Int _currentHighlightedCellAddress;
    private Vector2Int _previousHighlightedCellAddress;

    private Dictionary<PaintMode, RuleTile> _brush;
    private RuleTile _previousHighlightedCellContent;
    private GameObject _previousCellGameObject;

    public IEditorBrush Brush { set; get; }

    private void Awake()
    {
        _brush = new Dictionary<PaintMode, RuleTile>();
        _brush[PaintMode.brush] = groundRuleTile;
        _brush[PaintMode.erase] = null;

        _groundOccupation = new bool[numColumns, numRows];
        _gridTiles = new RuleTile[numColumns, numRows];

        lineRenderer = GetComponentInChildren<LineRenderer>();
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        _previousHighlightedCellContent = null;
        _previousHighlightedTile = Vector2.positiveInfinity;
        _highlighting = false;

        DrawGridLines();
    }

    private void DrawGridLines()
    {
        lineRenderer.positionCount = (numColumns + 1) * 3 + (numRows + 1) * 3;
        lineRenderer.widthCurve.keys = new Keyframe[lineRenderer.positionCount];

        int index = 0;

        for (int i = 0; i <= numColumns; i++)
        {
            Vector3 start = new Vector2(i + bottomLeft.x, bottomLeft.y);
            Vector3 end = new Vector2(i + bottomLeft.x, numRows + bottomLeft.y);

            if (start != lastColumnPos && end != lastColumnPos)
            {
                lineRenderer.SetPosition(index++, start);
                lineRenderer.SetPosition(index++, end);
                lineRenderer.SetPosition(index++, start);
                lastColumnPos = end;
            }
            else
            {
                index += 2;
            }
        }

        for (int i = 0; i <= numRows; i++)
        {
            Vector3 start = new Vector3(bottomLeft.x, i + bottomLeft.y);
            Vector3 end = new Vector3(numColumns + bottomLeft.x, i + bottomLeft.y);

            if (start != lastRowPos && end != lastRowPos)
            {
                lineRenderer.SetPosition(index++, start);
                lineRenderer.SetPosition(index++, end);
                lineRenderer.SetPosition(index++, start);
                lastRowPos = end;
            }
            else
            {
                index += 2;
            }
        }
    }
    public void ClearLevel()
    {
        for (int i = 0; i < numColumns; i++)
        {
            for (int j = 0; j < numRows; j++)
            {
                groundTilemap.SetTile(groundTilemap.WorldToCell(new Vector2(i + bottomLeft.x, j + bottomLeft.y)), null);
                _groundOccupation[i, j] = false;
                _gridTiles[i, j] = null;
            }
        }
    }

    public void SetGridChangePermission(bool permission, Vector2 mousePosition)
    {
        _modifyGrid = permission;

        if (!permission || OffGridLimits(mousePosition))
        {
            return;
        }

        groundTilemap.SetTile(groundTilemap.WorldToCell(_snappedPosition), _brush[CurPaintMode]);
        _groundOccupation[_currentHighlightedCellAddress.x, _currentHighlightedCellAddress.y] = CurPaintMode != PaintMode.erase;
        _gridTiles[_currentHighlightedCellAddress.x, _currentHighlightedCellAddress.y] = _brush[CurPaintMode];
        _previousHighlightedCellContent = null;
    }

    #region Highlight
    public void SetMousePosition(Vector2 mousePosition)
    {
        if (OffGridLimits(mousePosition))
        {
            EraseHighlightedTile();
            _highlighting = false;

            return;
        }

        Vector2Int floorMousePosition = new Vector2Int(Mathf.FloorToInt(mousePosition.x), Mathf.FloorToInt(mousePosition.y));

        _currentHighlightedCellAddress = new Vector2Int(floorMousePosition.x - bottomLeft.x, floorMousePosition.y - bottomLeft.y);
        _snappedPosition = new Vector2(floorMousePosition.x + .5f, floorMousePosition.y + .5f);

        if(_snappedPosition != _previousHighlightedTile || !_highlighting)
        {
            SetNewHighlightedTile(floorMousePosition);
        }
    }

    private void EraseHighlightedTile()
    {
        if ((!_highlighting || _groundOccupation[_previousHighlightedCellAddress.x, _previousHighlightedCellAddress.y]) && CurPaintMode == PaintMode.brush)
        {
            return;
        }

        groundTilemap.SetTile(groundTilemap.WorldToCell(_previousHighlightedTile), _previousHighlightedCellContent);
    }

    private void SetNewHighlightedTile(Vector2Int floorMousePosition)
    {
        groundTilemap.SetTile(groundTilemap.WorldToCell(_snappedPosition), _brush[CurPaintMode]);

        if (_modifyGrid)
        {
            _groundOccupation[_currentHighlightedCellAddress.x, _currentHighlightedCellAddress.y] = CurPaintMode != PaintMode.erase;
            _gridTiles[_currentHighlightedCellAddress.x, _currentHighlightedCellAddress.y] = _brush[CurPaintMode];
        }

        EraseHighlightedTile();

        _previousHighlightedTile = _snappedPosition;
        _previousHighlightedCellAddress = new Vector2Int(floorMousePosition.x - bottomLeft.x, floorMousePosition.y - bottomLeft.y);
        _previousHighlightedCellContent = _gridTiles[_previousHighlightedCellAddress.x, _previousHighlightedCellAddress.y];

        _highlighting = true;
    }

    private bool OffGridLimits(Vector2 mousePosition)
    {
        //Check if mousePosition is below or left to the grid
        if(mousePosition.x < bottomLeft.x || mousePosition.y < bottomLeft.y)
        {
            return true;
        }

        //Check if mousePosition is above or right to the grid
        if(mousePosition.x > (bottomLeft.x + numColumns) || mousePosition.y > (bottomLeft.y + numRows))
        {
            return true;
        }

        return false;
    }
    #endregion

    #region SaveFile
    public void SaveLevel()
    {
        var levelData = new LevelData();

        levelData.numCollums = numColumns;
        levelData.numRows = numRows;
        levelData.groundOccupation = new bool[numColumns * numRows];

        for (int i = 0; i < numColumns; i++)
        {
            for (int j = 0; j < numRows; j++)
            {
                levelData.groundOccupation[(i * numRows) + j] = _groundOccupation[i, j];
            }
        }

        var jsonLevel = JsonUtility.ToJson(levelData);

        File.WriteAllText(Application.persistentDataPath + "/LevelData.txt", jsonLevel);
    }

    public void LoadLevel()
    {
        if(!File.Exists(Application.persistentDataPath + "/LevelData.txt"))
        {
            return;
        }

        var jsonLevel = File.ReadAllText(Application.persistentDataPath + "/LevelData.txt");
        var levelData = JsonUtility.FromJson<LevelData>(jsonLevel);

        SetGridFromLevelData(levelData);
    }

    private void SetGridFromLevelData(LevelData levelData)
    {
        numColumns = levelData.numCollums;
        numRows = levelData.numRows;

        for (int i = 0; i < numColumns; i++)
        {
            for (int j = 0; j < numRows; j++)
            {
                if(!levelData.groundOccupation[(i * numRows) + j])
                {
                    groundTilemap.SetTile(groundTilemap.WorldToCell(new Vector2(i + bottomLeft.x, j + bottomLeft.y)), null);
                    _groundOccupation[i, j] = false;
                    _gridTiles[i, j] = null;

                    continue;
                }

                groundTilemap.SetTile(groundTilemap.WorldToCell(new Vector2(i + bottomLeft.x, j + bottomLeft.y)), groundRuleTile);
                _groundOccupation[i, j] = true;
                _gridTiles[i, j] = groundRuleTile;
            }
        }
    }
    #endregion

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(new Vector2(bottomLeft.x, bottomLeft.y), .5f);
        Gizmos.DrawLine(new Vector2(bottomLeft.x, bottomLeft.y), new Vector2(bottomLeft.x, bottomLeft.y + numRows));
        Gizmos.DrawLine(new Vector2(bottomLeft.x, bottomLeft.y), new Vector2(bottomLeft.x + numColumns, bottomLeft.y));
    }
}
