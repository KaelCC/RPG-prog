using UnityEngine;

[CreateAssetMenu(fileName = "NuevaHabilidad", menuName = "RPG/Habilidad")]
public class SkillData : ScriptableObject
{
    public string nombre;
    [TextArea] public string descripcion;

    public int costoTurnos;
    public int daño;
    public int curacion;
    public int turnosRecarga;
}
