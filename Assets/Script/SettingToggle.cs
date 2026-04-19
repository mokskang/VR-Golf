using UnityEngine;
using UnityEngine.InputSystem;

public class SettingToggle : MonoBehaviour
{
    public GameObject settingPanel;
    public InputActionReference toggleAction; 

    void Update()
    {
        // 键盘 ESC
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            Toggle();
        }
    }

    void OnEnable()
    {
        if (toggleAction != null)
        {
            toggleAction.action.Enable();
            toggleAction.action.performed += OnTogglePressed;
        }
    }

    void OnDisable()
    {
        if (toggleAction != null)
        {
            toggleAction.action.performed -= OnTogglePressed;
        }
    }

    void OnTogglePressed(InputAction.CallbackContext ctx)
    {
        Toggle();
    }

    void Toggle()
    {
        if (settingPanel == null) return;
        settingPanel.SetActive(!settingPanel.activeSelf);
    }
}