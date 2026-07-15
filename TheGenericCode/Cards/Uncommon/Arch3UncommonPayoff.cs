namespace TheGeneric.Cards.Uncommon;

// Modeled on Ball Lightning: strike and channel a Lightning orb.
public sealed class Arch3UncommonPayoff() : TheGenericCard(
    1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7m, DamageProps.card), new DynamicVar("Magic", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(play.Target)
            .WithHitFx(VfxCmd.heavyBluntPath).Execute(ctx);
        await ChannelCmd.Execute(ctx, ModelDb.Orb<LightningOrb>(), DynamicVars["Magic"].IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
