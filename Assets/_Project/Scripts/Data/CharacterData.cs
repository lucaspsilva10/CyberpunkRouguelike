using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Game/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterId;
    public string characterName;

    [TextArea]
    public string description;

    public float baseMoveSpeed = 5f;
    public int baseDamage = 1;
    public float baseAttackInterval = 1f;
    public int baseMaxHP = 100;
}