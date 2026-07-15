namespace TheGeneric.Cards.Uncommon;

// Modeled on Envenom: unblocked Attack damage also applies Poison.
public sealed class UncommonFillerPowerC() : TheGenericCard(
    2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<EnvenomPower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<EnvenomPower>(ctx, Owner.Creature, DynamicVars["EnvenomPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["EnvenomPower"].UpgradeValueBy(1);
    }
}
