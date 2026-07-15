namespace TheGeneric.Cards.Uncommon;

// Modeled on Clash: a cheap, heavy hit that is only playable when your hand is all Attacks.
public sealed class UncommonFillerAttackB() : TheGenericCard(
    0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(16m, DamageProps.card)];

    protected override bool IsPlayable =>
        PileType.Hand.GetPile(Owner).Cards.All(c => c.Type == CardType.Attack);

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(play.Target)
            .WithHitFx(VfxCmd.slashPath).Execute(ctx);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}
