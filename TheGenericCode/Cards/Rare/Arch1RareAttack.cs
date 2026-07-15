namespace TheGeneric.Cards.Rare;

// Modeled on Reaper: hit every enemy and heal for the unblocked damage dealt.
public sealed class Arch1RareAttack() : TheGenericCard(
    2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, DamageProps.card)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var result = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).TargetingAllOpponents(CombatState)
            .WithHitFx(VfxCmd.slashPath).Execute(ctx);
        int healed = result.Results.SelectMany(r => r).Sum(r => r.UnblockedDamage);
        if (healed > 0)
        {
            await CreatureCmd.Heal(Owner.Creature, healed);
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Damage.UpgradeValueBy(1m);
    }
}
