using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private CellManager _cellManager;
    [SerializeField] private SceneController _controller;
    [SerializeField] private CellPaletteSettings _cellPaletteSettings;

    private Controls _controls;


    public override void InstallBindings()
    {
        _controls = new Controls();
        _controls.Enable();
        Container.Bind<Controls>().FromInstance(_controls).AsSingle();
        Container.Bind<CellManager>().FromInstance(_cellManager).AsSingle();
        Container.Bind<SceneController>().FromInstance(_controller).AsSingle();
        Container.Bind<CellPaletteSettings>().FromInstance(_cellPaletteSettings).AsSingle();
    }

    private void OnDestroy()
    {
        _controls?.Disable();
    }
}