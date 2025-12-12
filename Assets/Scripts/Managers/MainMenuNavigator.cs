using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class MainMenuNavigator : MonoBehaviour
{
    [SerializeField] private InputActionReference startAction;
    [SerializeField] private UnityEvent showOptionsToSelect;
    
    private void OnEnable()
    {
        startAction.action.Enable();

        startAction.action.started += OnStartAction;
    }

    private void OnStartAction(InputAction.CallbackContext obj)
    {
        StartCoroutine(WaitToEnableStartAction());
    }

    private IEnumerator WaitToEnableStartAction()
    {
        yield return new WaitForSeconds(0.2f);
        showOptionsToSelect.Invoke();
    }
    
    private void OnDisable()
    {
        startAction.action.Disable();

        startAction.action.started -= OnStartAction;
    }
}
