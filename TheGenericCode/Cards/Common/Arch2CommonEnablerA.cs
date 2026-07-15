namespace TheGeneric.Cards.Common;

public sealed class Arch2CommonEnablerA() : TheGenericCard(
    0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(1), new DynamicVar("Magic", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CardPileCmd.Draw(ctx, DynamicVars.Cards.IntValue, Owner);
        await CardActions.DiscardRandomFromHand(ctx, Owner, DynamicVars["Magic"].IntValue);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Cards.BaseValue += 1;
        DynamicVars["Magic"].BaseValue += 1;
    }
}
