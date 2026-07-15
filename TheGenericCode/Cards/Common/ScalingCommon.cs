namespace TheGeneric.Cards.Common;

public sealed class ScalingCommon() : TheGenericCard(
    0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3m, DamageProps.card), new DynamicVar("Magic", 2m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(play.Target)
            .WithHitFx(VfxCmd.slashPath).Execute(ctx);

        foreach (var c in Owner.AllCombatCards())
        {
            if (c is ScalingCommon)
            {
                c.DynamicVars.Damage.BaseValue += DynamicVars["Magic"].BaseValue;
            }
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}
