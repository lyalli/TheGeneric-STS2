namespace TheGeneric.Cards.Rare;

// Modeled on Rampage: an attack whose damage permanently grows each time you play it.
public sealed class RareFillerAttack() : TheGenericCard(
    1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8m, DamageProps.card), new DynamicVar("Magic", 5m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(play.Target)
            .WithHitFx(VfxCmd.slashPath).Execute(ctx);
        DynamicVars.Damage.BaseValue += DynamicVars["Magic"].BaseValue;
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["Magic"].BaseValue += 3;
    }
}
