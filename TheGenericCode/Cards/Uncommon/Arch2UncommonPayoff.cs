namespace TheGeneric.Cards.Uncommon;

// Modeled on Finisher: an attack that lands extra hits the more Attacks you have committed.
// ponytail: counts Attack cards currently in your discard pile (a stand-in for "Attacks played
// this turn") to stay on the confirmed pile API instead of walking combat history.
public sealed class Arch2UncommonPayoff() : TheGenericCard(
    1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6m, DamageProps.card)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        int extraHits = PileType.Discard.GetPile(Owner).Cards.Count(c => c.Type == CardType.Attack);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(1 + extraHits)
            .FromCard(this, play).Targeting(play.Target)
            .WithHitFx(VfxCmd.slashPath).Execute(ctx);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}
