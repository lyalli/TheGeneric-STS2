namespace TheGeneric.Cards.Rare;

// Modeled on Meteor Strike: a heavy hit that also channels several Lightning orbs.
public sealed class Arch3RareAttack() : TheGenericCard(
    3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(24m, DamageProps.card), new DynamicVar("Magic", 3m)];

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
        DynamicVars.Damage.UpgradeValueBy(6m);
    }
}
