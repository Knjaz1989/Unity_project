using UnityEngine;

[CreateAssetMenu(fileName = "CellPaletteSettings", menuName = "Settings/CellPaletteSettings")]
public class CellPaletteSettings : ScriptableObject
{
    [SerializeField] private Material _selectedMaterial;
    [SerializeField] private Material _canMoveMaterial;
    [SerializeField] private Material _canAttackMaterial;
    [SerializeField] private Material _canMoveAndAttackMaterial;

    public Material SelectedMaterial => _selectedMaterial;
    public Material CanMoveMaterial => _canMoveMaterial;
    public Material CanAttackMaterial => _canAttackMaterial;
    public Material CanMoveAndAttackMaterial => _canMoveAndAttackMaterial;
}