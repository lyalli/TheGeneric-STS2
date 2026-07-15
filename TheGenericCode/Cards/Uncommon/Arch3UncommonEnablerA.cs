namespace TheGeneric.Cards.Uncommon;

// Modeled on Coolheaded: channel a Frost orb and draw.
public sealed class Arch3UncommonEnablerA() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Magic", 1m), new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await ChannelCmd.Execute(ctx, ModelDb.Orb<FrostOrb>(), DynamicVars["Magic"].IntValue, Owner);
        await CardPileCmd.Draw(ctx, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Cards.BaseValue += 1;
    }
}
