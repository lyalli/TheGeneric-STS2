namespace TheGeneric.Relics;

[Pool(typeof(TheGenericRelicPool))]
public abstract class TheGenericRelic : CustomRelicModel
{
    public override string PackedIconPath => "res://TheGeneric/images/relics/relic.png";
    protected override string PackedIconOutlinePath => "res://TheGeneric/images/relics/relic_outline.png";
    protected override string BigIconPath => "res://TheGeneric/images/relics/relic_big.png";
}
