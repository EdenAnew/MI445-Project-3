using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Left stick moves the real mouse cursor; South button clicks whatever UI is under it.
/// Does nothing while the cursor is locked for gameplay.
/// </summary>
public class GamepadCursor : MonoBehaviour
{
    [Tooltip("Cursor speed in pixels per second at full stick.")]
    [SerializeField] float speed = 1000f;

    readonly List<RaycastResult> hits = new List<RaycastResult>();

    void Start()
    {
        // Turn off Unity's selection navigation (stick/d-pad move, South submit, East cancel)
        // so the controller can only interact with UI through this cursor.
        if (EventSystem.current != null)
            EventSystem.current.sendNavigationEvents = false;
    }

    void Update()
    {
        Gamepad pad = Gamepad.current;
        Mouse mouse = Mouse.current;
        // Gameplay locks the cursor; only drive it in menus (main menu, pause, game over).
        if (pad == null || mouse == null || Cursor.lockState == CursorLockMode.Locked)
            return;

        Vector2 stick = pad.leftStick.ReadValue();
        if (stick != Vector2.zero)
            mouse.WarpCursorPosition(mouse.position.ReadValue() + stick * speed * Time.unscaledDeltaTime);

        if (pad.buttonSouth.wasPressedThisFrame)
            Click(mouse.position.ReadValue());
    }

    void Click(Vector2 screenPosition)
    {
        if (EventSystem.current == null)
            return;

        PointerEventData pointer = new PointerEventData(EventSystem.current) { position = screenPosition };
        hits.Clear();
        EventSystem.current.RaycastAll(pointer, hits);
        if (hits.Count == 0)
            return;

        GameObject target = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
        if (target != null)
            ExecuteEvents.Execute(target, pointer, ExecuteEvents.pointerClickHandler);
    }
}
