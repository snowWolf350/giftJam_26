using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance;
    
    private PlayerInput playerInput;

    public static event EventHandler OnShoot;
    
    [SerializeField] LayerMask layerMask;

    private void Awake()
    {
        playerInput = new PlayerInput();
        playerInput.player.Enable();

        Instance = this;
        
        playerInput.player.shoot.performed += ShootOnperformed;
    }

    private void ShootOnperformed(InputAction.CallbackContext obj)
    {
        OnShoot?.Invoke(this, EventArgs.Empty);
    }


    public Vector3 GetInputVectorNormalized()
    {
        Vector2 moveInputVector = playerInput.player.move.ReadValue<Vector2>();

        return new Vector3(moveInputVector.x,0,moveInputVector.y);
    }

    public Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hitObject, float.MaxValue, layerMask))
        {
            return hitObject.point;
        }
        return Vector3.zero;
    }
}
