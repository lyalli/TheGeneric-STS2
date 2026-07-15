namespace TheGeneric.Cards.Event;

public sealed class EventAttack() : TheGenericCard(
    1, CardType.Attack, CardRarity.Event, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7m, DamageProps.card), new DynamicVar("Magic", 2m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        var result = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(play.Target)
            .WithHitFx(VfxCmd.bitePath).Execute(ctx);

        if (result.Results.SelectMany(r => r).Sum(r => r.UnblockedDamage) > 0)
        {
            await CreatureCmd.Heal(Owner.Creature, DynamicVars["Magic"].IntValue);
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Damage.UpgradeValueBy(1m);
        DynamicVars["Magic"].BaseValue += 1;
    }
}
