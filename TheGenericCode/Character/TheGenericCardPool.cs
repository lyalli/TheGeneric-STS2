using Godot;

namespace TheGeneric.Character;

public sealed class TheGenericCardPool : CustomCardPoolModel
{
    public override string Title => TheGenericCharacter.CharacterId;

    public override float H => 0f;
    public override float S => 0f;
    public override float V => 1.2f;

    public override Color DeckEntryCardColor => TheGenericCharacter.CharColor;

    public override bool IsColorless => false;

    public override string? BigEnergyIconPath => "res://TheGeneric/images/big_energy.png";
    public override string? TextEnergyIconPath => "res://TheGeneric/images/text_energy.png";
}
