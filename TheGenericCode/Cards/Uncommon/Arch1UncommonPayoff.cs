namespace TheGeneric.Cards.Uncommon;

// Modeled on Body Slam: deal damage equal to your current Block via a CalculatedDamageVar.
public sealed class Arch1UncommonPayoff() : TheGenericCard(
    1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0m),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((c, _) => c.Owner.Creature.Block)
    ];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, play).Targeting(play.Target)
            .WithHitFx(VfxCmd.heavyBluntPath).Execute(ctx);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 0;
    }
}
