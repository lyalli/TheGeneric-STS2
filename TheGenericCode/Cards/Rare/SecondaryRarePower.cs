namespace TheGeneric.Cards.Rare;

// Modeled on Afterimage: gain Block every time you play a card.
public sealed class SecondaryRarePower() : TheGenericCard(
    1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<AfterimagePower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<AfterimagePower>(ctx, Owner.Creature, DynamicVars["AfterimagePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["AfterimagePower"].UpgradeValueBy(1);
    }
}
