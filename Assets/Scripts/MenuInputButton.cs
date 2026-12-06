using UnityEngine;
using UnityEngine.InputSystem;

public class MenuInputButton : MonoBehaviour
{
    public MenuController menu;

    // Действие из Input Actions: например, левая кнопка меню или Y
    public InputActionReference toggleAction;

    void OnEnable()
    {
        if (toggleAction == null || toggleAction.action == null) return;

        toggleAction.action.performed += OnPerformed;
        toggleAction.action.Enable();
    }

    void OnDisable()
    {
        if (toggleAction == null || toggleAction.action == null) return;

        toggleAction.action.performed -= OnPerformed;
        toggleAction.action.Disable();
    }

    void OnPerformed(InputAction.CallbackContext ctx)
    {
        if (menu != null) menu.Toggle();
    }
}