namespace TheGeneric.Cards.Uncommon;

// Modeled on Chill: channel Frost for each enemy present, then leave play.
public sealed class Arch3UncommonWildcardA() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Magic", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        foreach (var _ in CombatState.HittableEnemies.ToList())
        {
            await ChannelCmd.Execute(ctx, ModelDb.Orb<FrostOrb>(), DynamicVars["Magic"].IntValue, Owner);
        }
        await CardCmd.Exhaust(ctx, this);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["Magic"].BaseValue += 1;
    }
}
