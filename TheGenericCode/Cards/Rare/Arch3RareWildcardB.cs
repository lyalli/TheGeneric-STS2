namespace TheGeneric.Cards.Rare;

// Modeled on Buffer: bank charges that each prevent the next instance of HP loss.
public sealed class Arch3RareWildcardB() : TheGenericCard(
    2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<BufferPower>(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<BufferPower>(ctx, Owner.Creature, DynamicVars["BufferPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["BufferPower"].UpgradeValueBy(1);
    }
}
