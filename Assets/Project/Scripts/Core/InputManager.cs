using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Describes which gameplay state a player is in. Used to determine what 
/// inputs do and what inputs are active.
/// </summary>
public enum InputMode {
    World, 
    Building, 
    UI
}

/// <summary>
/// Wraps Unity's generated PlayerInputActions to manage active Action Maps
/// based on the current InputMode. Exposes decoupled C# events for button
/// inputs and readable properties for continuous values.
/// </summary>
public class InputManager : 
    MonoBehaviour, 
    PlayerInputActions.ILocomotionActions, 
    PlayerInputActions.IBuildingActionsActions, 
    PlayerInputActions.IWorldActionsActions, 
    PlayerInputActions.IUIActions
{   
    private PlayerInputActions _actions;
    public InputMode CurrentMode { get; private set; }

    // Locomotion
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public event Action OnJumpPressed;
    public event Action OnSprintPressed;
    public event Action OnSprintReleased;

    // Building
    public event Action OnConfirmBuildPlace;
    public event Action OnCancelBuildMode;
    public event Action<float> OnRotateBuildSnapped;  // The float argument differentiates pos/neg on the axis
    public float RotateBuildContinuousInput { get; private set; }

    // World Actions
    public event Action OnPrimaryActionPressed;
    public event Action OnPrimaryActionReleased;
    public event Action OnSecondaryActionPressed;
    public event Action OnSecondaryActionReleased;
    public event Action OnInteractPressed;
    public event Action OnToggleBuildPressed;
    public event Action OnOpenInventoryPressed;
    public event Action OnOpenJournalPressed;
    public event Action<int> OnHotbarSlotPressed;   // The (zero-indexed) int argument indicates the hotbar slot selected
    public event Action<float> OnHotbarScrollInput; // The float argument differentiates pos/neg on the axis

    // UI 
    public event Action OnUICancel;
    public event Action OnCloseInventoryPressed;
    public event Action OnCloseJournalPressed;
    public Vector2 UIPointInput { get; private set; }
    public event Action OnUIClick;
    public Vector2 UINavigateInput { get; private set; }
    public event Action OnUISubmit;
    public Vector2 CursorMoveInput { get; private set; }
    public event Action OnUICursorClick;
    

    private void Awake()
    {
        _actions = new PlayerInputActions();
        _actions.Locomotion.SetCallbacks(this);
        _actions.WorldActions.SetCallbacks(this);
        _actions.BuildingActions.SetCallbacks(this);
        _actions.UI.SetCallbacks(this);
    }
    
    private void OnEnable()
    {
        // Initalize the start mode to World related inputs
        CurrentMode = InputMode.World;
        EnableWorldInputs();
    }

    private void OnDisable()
    {
        _actions.Disable();
    }

    private void OnDestroy()
    {
        _actions.Dispose();
    }

    public void SetMode(InputMode newMode)
    {   
        if (newMode == CurrentMode) return;

        switch (newMode)
        {
            case InputMode.World:
                CurrentMode = InputMode.World;
                EnableWorldInputs();
                break;
            case InputMode.Building:
                CurrentMode = InputMode.Building;
                EnableBuildingInputs();
                break;
            default:    // InputMode.UI
                CurrentMode = InputMode.UI;
                EnableUIInputs();
                break;
        }
    }

    private void EnableWorldInputs()
    {
        // Zero out input value
        RotateBuildContinuousInput = 0f;
        
        // Enabled/Disable input maps
        _actions.Locomotion.Enable();
        _actions.WorldActions.Enable();
        _actions.BuildingActions.Disable();
        _actions.UI.Disable();
    }

    private void EnableBuildingInputs()
    {
        // Zero out input value
        RotateBuildContinuousInput = 0f;

        // Enabled/Disable input maps
        _actions.Locomotion.Enable();
        _actions.BuildingActions.Enable();
        _actions.WorldActions.Disable();
        _actions.UI.Disable();
    }

    private void EnableUIInputs()
    {
        // Zero out input values
        MoveInput = Vector2.zero;
        LookInput = Vector2.zero;
        UIPointInput = Vector2.zero;
        UINavigateInput = Vector2.zero;
        CursorMoveInput = Vector2.zero;

        // Enabled/Disable input maps
        _actions.UI.Enable();
        _actions.Locomotion.Disable();
        _actions.WorldActions.Disable();
        _actions.BuildingActions.Disable();
    }

    public void OnMove(InputAction.CallbackContext context) => MoveInput = context.ReadValue<Vector2>();

    public void OnLook(InputAction.CallbackContext context) => LookInput = context.ReadValue<Vector2>();

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnJumpPressed?.Invoke();
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed) 
        {
            OnSprintPressed?.Invoke();
        }
        if (context.canceled)
        {
            OnSprintReleased?.Invoke();
        }
    }

    public void OnConfirmPlace(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnConfirmBuildPlace?.Invoke();
    }

    public void OnCancelBuild(InputAction.CallbackContext context)
    {
        if (context.performed) 
            OnCancelBuildMode?.Invoke();
    }

    public void OnRotateSnap(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnRotateBuildSnapped?.Invoke(context.ReadValue<float>());
    }

    public void OnRotateContinuous(InputAction.CallbackContext context) => RotateBuildContinuousInput = context.ReadValue<float>();
    
    public void OnPrimaryAction(InputAction.CallbackContext context)
    {
        if (context.performed) 
            OnPrimaryActionPressed?.Invoke();

        if (context.canceled)
            OnPrimaryActionReleased?.Invoke();
    }

    public void OnSecondaryAction(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnSecondaryActionPressed?.Invoke();

        if (context.canceled)
            OnSecondaryActionReleased?.Invoke();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnInteractPressed?.Invoke();
    }

    public void OnToggleBuild(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnToggleBuildPressed?.Invoke();
    }

    public void OnOpenInventory(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnOpenInventoryPressed?.Invoke();
    }

    public void OnOpenJournal(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnOpenJournalPressed?.Invoke();
    }

    public void OnHotbar1(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnHotbarSlotPressed?.Invoke(0);
    }

    public void OnHotbar2(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnHotbarSlotPressed?.Invoke(1);
    }

    public void OnHotbar3(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnHotbarSlotPressed?.Invoke(2);
    }

    public void OnHotbar4(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnHotbarSlotPressed?.Invoke(3);
    }

    public void OnHotbar5(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnHotbarSlotPressed?.Invoke(4);
    }

    public void OnHotbarScroll(InputAction.CallbackContext context)
    {
        if (context.performed) 
            OnHotbarScrollInput?.Invoke(context.ReadValue<float>());
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnUICancel?.Invoke();
    }

    public void OnCloseInventory(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnCloseInventoryPressed?.Invoke();
    }

    public void OnCloseJournal(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnCloseJournalPressed?.Invoke();
    }

    public void OnPoint(InputAction.CallbackContext context) => UIPointInput = context.ReadValue<Vector2>();
    
    public void OnClick(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnUIClick?.Invoke();
    }

    public void OnNavigate(InputAction.CallbackContext context) => UINavigateInput = context.ReadValue<Vector2>();

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnUISubmit?.Invoke();
    }

    public void OnCursorMove(InputAction.CallbackContext context) => CursorMoveInput = context.ReadValue<Vector2>();

    public void OnCursorClick(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnUICursorClick?.Invoke();
    }
}
