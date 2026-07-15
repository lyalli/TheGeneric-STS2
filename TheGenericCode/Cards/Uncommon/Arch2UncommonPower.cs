namespace TheGeneric.Cards.Uncommon;

// Modeled on Noxious Fumes: apply Poison to every enemy at the start of each turn.
public sealed class Arch2UncommonPower() : TheGenericCard(
    1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<NoxiousFumesPower>(2)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<NoxiousFumesPower>(ctx, Owner.Creature, DynamicVars["NoxiousFumesPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["NoxiousFumesPower"].UpgradeValueBy(1);
    }
}
