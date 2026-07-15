namespace TheGeneric.Cards.Uncommon;

// Modeled on Skim/Acrobatics: refill your hand up to a target size.
public sealed class Arch2UncommonEnablerA() : TheGenericCard(
    1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [TheGenericKeywords.Core];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Magic", 4m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        int have = PileType.Hand.GetPile(Owner).Cards.Count;
        int need = DynamicVars["Magic"].IntValue - have;
        if (need > 0)
        {
            await CardPileCmd.Draw(ctx, need, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars["Magic"].BaseValue += 1;
    }
}
