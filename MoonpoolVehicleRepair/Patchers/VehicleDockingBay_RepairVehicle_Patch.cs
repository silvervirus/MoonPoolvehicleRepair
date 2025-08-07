using System;
using HarmonyLib;
using MoonpoolVehicleRepair.option;

namespace MoonpoolVehicleRepair.Patchers
{
	// Token: 0x02000004 RID: 4
	[HarmonyPatch(typeof(VehicleDockingBay))]
	[HarmonyPatch("RepairVehicle")]
	public class VehicleDockingBay_RepairVehicle_Patch
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000021A8 File Offset: 0x000003A8
		private static bool Prefix(VehicleDockingBay __instance)
		{
			bool flag = __instance.GetDockedVehicle() == null || __instance.GetDockedVehicle().liveMixin.IsFullHealth() || !__instance.subRoot.vehicleRepairUpgrade;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				__instance.GetDockedVehicle().liveMixin.AddHealth(MoonpoolRepairConfig.RepairAmount.Value);
				
				result = false;
			}
			return result;
		}
	}
}
