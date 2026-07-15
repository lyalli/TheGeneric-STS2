namespace TheGeneric.Cards.Uncommon;

// Modeled on Inflame: a flat, permanent Strength buff.
public sealed class Arch1UncommonPower() : TheGenericCard(
    1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(3)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<StrengthPower>(ctx, Owner.Creature, DynamicVars.Strength.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Strength.UpgradeValueBy(1);
    }
}
