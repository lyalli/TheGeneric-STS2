namespace TheGeneric.Cards.Uncommon;

// Modeled on Dark Embrace: draw a card whenever a card is Exhausted.
public sealed class UncommonFillerPowerB() : TheGenericCard(
    2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DarkEmbracePower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<DarkEmbracePower>(ctx, Owner.Creature, DynamicVars["DarkEmbracePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 1;
    }
}
