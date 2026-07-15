namespace TheGeneric.Cards.Uncommon;

// Modeled on Rage: gain Block each time you play an Attack this turn.
public sealed class UtilityPowerB() : TheGenericCard(
    0, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RagePower>(3)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<RagePower>(ctx, Owner.Creature, DynamicVars["RagePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["RagePower"].UpgradeValueBy(2);
    }
}
