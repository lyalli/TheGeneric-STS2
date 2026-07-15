namespace TheGeneric.Cards.Uncommon;

// Modeled on Blur: Block that carries over into your next turn.
public sealed class UncommonFillerSkillB() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(5, BlockProps.card), new PowerVar<BlurPower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<BlurPower>(ctx, Owner.Creature, DynamicVars["BlurPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(3);
    }
}
