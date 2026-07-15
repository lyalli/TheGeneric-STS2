using Godot;
using MegaCrit.Sts2.Core.Modding;

namespace TheGeneric;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "TheGeneric";

    public static void Initialize()
    {
    }
}
