using UnityEngine;

[CreateAssetMenu(fileName = "New Nitro Definition", menuName = "Scriptable Object/Nitro Definiton")]
public class NitroDefinition : ScriptableObject
{
    public const int MAX_STAT = 5;

    //public KartEntity prefab;
    [SerializeField, Range(1, MAX_STAT)] private int duratStat;
    [SerializeField, Range(1, MAX_STAT)] private int recursionStat;
    
    public float AccelStat => (float)duratStat / MAX_STAT;
    public float TurnStat => (float)recursionStat / MAX_STAT;
}
