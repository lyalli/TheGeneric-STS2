namespace TheGeneric.Cards.Rare;

// Modeled on Entrench: double your current Block.
public sealed class Arch1RareWildcardB() : TheGenericCard(
    1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, Owner.Creature.Block, ValueProp.Unpowered | ValueProp.Move, play);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 0;
    }
}
