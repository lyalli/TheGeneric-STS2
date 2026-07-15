namespace TheGeneric.Cards.Uncommon;

// Modeled on Feel No Pain: gain Block whenever a card is Exhausted.
public sealed class UncommonFillerPowerA() : TheGenericCard(
    1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FeelNoPainPower>(3)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<FeelNoPainPower>(ctx, Owner.Creature, DynamicVars["FeelNoPainPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["FeelNoPainPower"].UpgradeValueBy(1);
    }
}
