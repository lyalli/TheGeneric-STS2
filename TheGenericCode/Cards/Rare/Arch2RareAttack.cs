namespace TheGeneric.Cards.Rare;

// Modeled on Feed: a strike that permanently raises your Max HP on the kill, then Exhausts.
public sealed class Arch2RareAttack() : TheGenericCard(
    1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10m, DamageProps.card), new MaxHpVar(3m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        var result = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(play.Target)
            .WithHitFx(VfxCmd.bitePath).Execute(ctx);
        if (result.Results.SelectMany(r => r).Any(r => r.WasTargetKilled))
        {
            await CreatureCmd.GainMaxHp(Owner.Creature, DynamicVars.MaxHp.IntValue);
        }
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.MaxHp.UpgradeValueBy(2m);
    }
}
