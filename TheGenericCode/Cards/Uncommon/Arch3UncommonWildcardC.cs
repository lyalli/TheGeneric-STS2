namespace TheGeneric.Cards.Uncommon;

// Modeled on Glacier: heavy Block plus two channeled Frost orbs.
public sealed class Arch3UncommonWildcardC() : TheGenericCard(
    2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(15, BlockProps.card), new DynamicVar("Magic", 2m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await ChannelCmd.Execute(ctx, ModelDb.Orb<FrostOrb>(), DynamicVars["Magic"].IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(5);
    }
}
