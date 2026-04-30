using UnityEngine;

[CreateAssetMenu(fileName = "NewChip", menuName = "Game/Chip Data")]
public class ChipData : ScriptableObject
{
    [Header("Info")]
    public string chipId;
    public string chipName;
    [TextArea] public string description;

    [Header("Type")]
    public ChipType chipType;
    public ChipEffectType effectType;

    [Header("Rules")]
    public int maxLevel = 6;

    [Header("Values Per Level")]
    public float[] valuesPerLevel;

    public float GetValueForLevel(int level)
    {
        if (valuesPerLevel == null || valuesPerLevel.Length == 0)
            return 0f;

        int index = Mathf.Clamp(level - 1, 0, valuesPerLevel.Length - 1);
        return valuesPerLevel[index];
    }
}