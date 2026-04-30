using UnityEngine;

[CreateAssetMenu(fileName = "NewPermanentUpgrade", menuName = "Game/Permanent Upgrade Data")]
public class PermanentUpgradeData : ScriptableObject
{
    [Header("Info")]
    public string upgradeId;
    public string upgradeName;

    [TextArea]
    public string description;

    [Header("Effect")]
    public PermanentUpgradeEffectType effectType;
    public float value;
}