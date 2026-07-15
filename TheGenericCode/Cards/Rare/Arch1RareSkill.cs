namespace TheGeneric.Cards.Rare;

// Modeled on Impervious: a huge one-shot wall of Block that Exhausts.
public sealed class Arch1RareSkill() : TheGenericCard(
    2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(30, BlockProps.card)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(10);
    }
}
