using UnityEngine;
[CreateAssetMenu(fileName = "PlayerCharacters", menuName = "Scriptable Objects/PlayerCharacters")]
public class CharacterInfo : ScriptableObject
{
    public string thisCharacterName;
    public int thisCharacterMoveSpeed;
    public int thisCharacterJumpSpeed;

    public Vector2 thisCharSize;

    public enum AttackType
    {
        Unknown,
        Melee,
        Ranged,
    }

    public enum AbilityOneType
    {
        Unknown,
        Punch,
        Glide,
    }

    public enum AbilityTwoType
    {
        Unknown,
    }

    public AttackType AttackForm = AttackType.Unknown;
    public AbilityOneType AbilityOne = AbilityOneType.Unknown;
    public AbilityTwoType AbilityTwo = AbilityTwoType.Unknown;
    public Sprite MyIcon;
}
