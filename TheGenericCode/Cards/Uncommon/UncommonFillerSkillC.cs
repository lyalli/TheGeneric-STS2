namespace TheGeneric.Cards.Uncommon;

// Modeled on Escape Plan: draw a card, and if it's a Skill, gain Block.
public sealed class UncommonFillerSkillC() : TheGenericCard(
    0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(1), new BlockVar(5, BlockProps.card)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var drawn = await CardPileCmd.Draw(ctx, DynamicVars.Cards.IntValue, Owner);
        if (drawn.FirstOrDefault()?.Type == CardType.Skill)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(3);
    }
}
