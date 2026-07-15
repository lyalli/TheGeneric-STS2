namespace TheGeneric.Cards.Uncommon;

// Modeled on Rupture: gain Strength whenever you lose HP from one of your own cards.
public sealed class UtilityPowerA() : TheGenericCard(
    1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RupturePower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<RupturePower>(ctx, Owner.Creature, DynamicVars["RupturePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["RupturePower"].UpgradeValueBy(1);
    }
}
