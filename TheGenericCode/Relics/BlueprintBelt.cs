namespace TheGeneric.Relics;

public sealed class BlueprintBelt : TheGenericRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;


    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
            return;

        Flash();

        await CardPileCmd.Draw(choiceContext, 1, Owner);

        await PlayerCmd.GainEnergy(1, Owner);
    }
}