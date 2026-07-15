namespace TheGeneric.Cards.Uncommon;

// Modeled on Flame Barrier: heavy Block plus a retaliation buff for the turn.
public sealed class BigBlock() : TheGenericCard(
    2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(16, BlockProps.card), new PowerVar<FlameBarrierPower>(4)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<FlameBarrierPower>(ctx, Owner.Creature, DynamicVars["FlameBarrierPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(4);
        DynamicVars["FlameBarrierPower"].UpgradeValueBy(2);
    }
}
