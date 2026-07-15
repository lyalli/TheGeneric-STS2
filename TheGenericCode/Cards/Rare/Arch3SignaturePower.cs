namespace TheGeneric.Cards.Rare;

// Modeled on Echo Form: the first card you play each turn is played twice.
public sealed class Arch3SignaturePower() : TheGenericCard(
    3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<EchoFormPower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<EchoFormPower>(ctx, Owner.Creature, DynamicVars["EchoFormPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 2;
    }
}
