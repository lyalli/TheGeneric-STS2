namespace TheGeneric.Cards.Uncommon;

// Modeled on Defragment: gain Focus, which strengthens your orbs.
public sealed class Arch3UncommonPower() : TheGenericCard(
    1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FocusPower>(2)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<FocusPower>(ctx, Owner.Creature, DynamicVars["FocusPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["FocusPower"].UpgradeValueBy(1);
    }
}
