namespace TheGeneric.Cards.Rare;

public sealed class Arch1RareWildcardA() : TheGenericCard(
    2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7m, DamageProps.card)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        var hand = PileType.Hand.GetPile(Owner);
        int exhausted = hand.Cards.Count;

        foreach (var card in hand.Cards.ToList())
        {
            await CardCmd.Exhaust(ctx, card);
        }

        for (int i = 0; i < exhausted; i++)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, play).Targeting(play.Target)
                .WithHitFx(VfxCmd.slashPath).Execute(ctx);
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
