using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;

public class LevelEditorManager : MonoBehaviour
{
    public InputAction placeConfirmation;

    private Vector2 _mouseWorldPosition;
    private Camera _mainCam;

    private LevelEditorScenarioModifier _scenarioModifier;
    private List<ObjectIdentifier> availableObjects;

    // Start is called before the first frame update
    void Awake()
    {
        _mainCam = Camera.main;

        _scenarioModifier = GetComponentInChildren<LevelEditorScenarioModifier>();

        placeConfirmation.performed += _ => PlaceObject(true);
        placeConfirmation.canceled += _ => PlaceObject(false);

        availableObjects = Resources.FindObjectsOfTypeAll<ObjectIdentifier>().ToList();
        availableObjects = availableObjects.OrderBy(x => x.objectID).ToList();
    }

    private void OnEnable()
    {
        placeConfirmation.Enable();
    }
    private void OnDisable()
    {
        placeConfirmation.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        _mouseWorldPosition = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        _scenarioModifier.SetMousePosition(_mouseWorldPosition);
    }

    private void PlaceObject(bool actionContext)
    {
        _scenarioModifier.SetGridChangePermission(actionContext, _mouseWorldPosition);
    }

    public void SaveLevel()
    {
        _scenarioModifier.SaveLevel();
    }

    public void LoadLevel()
    {
        _scenarioModifier.LoadLevel();
    }

    public void ClearLevel()
    {
        _scenarioModifier.ClearLevel();
    }

    public void SetPaintModeToBrush()
    {
        _scenarioModifier.Brush = new PaintBrush();
        _scenarioModifier.CurPaintMode = PaintMode.brush;
    }

    public void SetPaintModeToErase()
    {
        _scenarioModifier.Brush = new EraserBrush();
        _scenarioModifier.CurPaintMode = PaintMode.erase;
    }
}
