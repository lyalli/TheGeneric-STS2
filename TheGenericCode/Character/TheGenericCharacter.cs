using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using TheGeneric.Cards.Basic;

namespace TheGeneric.Character;

public sealed class TheGenericCharacter : PlaceholderCharacterModel
{
    public const string CharacterId = "TheGeneric";

    public static readonly Color CharColor = new("999999");

    public override Color NameColor => CharColor;
    public override Color EnergyLabelOutlineColor => CharColor;
    public override Color MapDrawingColor => CharColor;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 75;

    // Enables the tertiary (Defect-style) archetype: cards that Channel orbs need slots to hold them.
    public override int BaseOrbSlotCount => 3;

    public override string PlaceholderID => "ironclad";

    public override string? CustomCharacterSelectIconPath => "res://TheGeneric/images/char_select_pic.png";
    public override string? CustomCharacterSelectLockedIconPath => "res://TheGeneric/images/char_select_pic.png";
    public override string CustomCharacterSelectBg => "res://TheGeneric/scenes/char_select_bg.tscn";
    public override string CustomIconPath => "res://TheGeneric/scenes/character_icon.tscn";
    public override string? CustomIconTexturePath => "res://TheGeneric/images/character_icon.png";
    public override string? CustomIconOutlineTexturePath => "res://TheGeneric/images/character_icon_outline.png";
    public override string? CustomMapMarkerPath => "res://TheGeneric/images/map_marker.png";
    public override string CustomArmPointingTexturePath => "res://TheGeneric/images/hand_point.png";
    public override string CustomArmRockTexturePath => "res://TheGeneric/images/hand_rock.png";
    public override string CustomArmPaperTexturePath => "res://TheGeneric/images/hand_paper.png";
    public override string CustomArmScissorsTexturePath => "res://TheGeneric/images/hand_scissors.png";


    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StarterStrike>(),
        ModelDb.Card<StarterStrike>(),
        ModelDb.Card<StarterStrike>(),
        ModelDb.Card<StarterStrike>(),
        ModelDb.Card<StarterDefend>(),
        ModelDb.Card<StarterDefend>(),
        ModelDb.Card<StarterDefend>(),
        ModelDb.Card<StarterDefend>(),
        ModelDb.Card<StarterSignatureAtk>(),
        ModelDb.Card<StarterSignatureSkill>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<BlueprintBelt>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<TheGenericCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<TheGenericRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<TheGenericPotionPool>();
}
