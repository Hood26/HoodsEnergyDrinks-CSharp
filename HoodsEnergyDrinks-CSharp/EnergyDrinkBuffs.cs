
//using SPTarkov.Server.Core.Models.Spt.Tables;

using SPTarkov.Server.Core.Models.Spt.Tables.Globals;

namespace HoodsEnergyDrinks_CSharp;

public class EnergyDrinkBuffs
{
    public required Dictionary<string, IEnumerable<StimulatorBuff>> buffs { get; set; }
}
