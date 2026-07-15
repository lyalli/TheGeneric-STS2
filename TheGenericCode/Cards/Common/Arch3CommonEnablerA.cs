namespace TheGeneric.Cards.Common;

public sealed class Arch3CommonEnablerA() : TheGenericCard(
    1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Flex];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(1), new DynamicVar("Magic", 1m)];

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
