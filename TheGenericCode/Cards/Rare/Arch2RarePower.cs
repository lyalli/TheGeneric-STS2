namespace TheGeneric.Cards.Rare;

// Modeled on Corruption: Skills cost 0 but Exhaust when played.
public sealed class Arch2RarePower() : TheGenericCard(
    3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<CorruptionPower>(ctx, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 2;
    }
}
