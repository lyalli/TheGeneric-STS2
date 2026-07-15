namespace TheGeneric.Cards.Rare;

// Modeled on Barricade: your Block is no longer removed at the start of your turn.
public sealed class Arch1RarePower() : TheGenericCard(
    3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<BarricadePower>(ctx, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 2;
    }
}
