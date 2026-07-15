namespace TheGeneric.Cards.Rare;

// Modeled on Dualcast: Evoke your next orb, then Evoke it a second time before it leaves.
public sealed class Arch3RareWildcardA() : TheGenericCard(
    1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await OrbCmd.EvokeNext(ctx, Owner, dequeue: false);
        await OrbCmd.EvokeNext(ctx, Owner, dequeue: true);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        Cost = 0;
    }
}
