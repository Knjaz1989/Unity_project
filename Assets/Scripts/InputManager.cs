using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class InputManager : MonoBehaviour
{
    [SerializeField] private GameObject _restartPanel;
    [SerializeField] private Image _fillImage;
    [SerializeField] private float _fillDuration = 2f;

    private Controls _controls;
    private Coroutine _fillRoutine;

    [Inject]
    private void Construct(Controls controls)
    {
        _controls = controls;
    }

    private void OnEnable()
    {
        _controls.Game.Restart.started += OnRestartStarted;
        _controls.Game.Restart.canceled += OnRestartCanceled;
    }

    private void OnDisable()
    {
        _controls.Game.Restart.started -= OnRestartStarted;
        _controls.Game.Restart.canceled -= OnRestartCanceled;
    }

    private void OnRestartStarted(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        _restartPanel.SetActive(true);
        _fillRoutine = StartCoroutine(FillRoutine());
    }

    private void OnRestartCanceled(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        if (_fillRoutine != null) StopCoroutine(_fillRoutine);
        _restartPanel.SetActive(false);
        _fillImage.fillAmount = 0f;
    }

    private IEnumerator FillRoutine()
    {
        var time = 0f;
        while (time < _fillDuration)
        {
            time += Time.deltaTime;
            _fillImage.fillAmount = time / _fillDuration;
            yield return null;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}