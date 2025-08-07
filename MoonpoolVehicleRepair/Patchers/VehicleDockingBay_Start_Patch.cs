using System;
using HarmonyLib;

namespace MoonpoolVehicleRepair.Patchers
{
	// Token: 0x02000003 RID: 3
	[HarmonyPatch(typeof(VehicleDockingBay))]
	[HarmonyPatch("Start")]
	public class VehicleDockingBay_Start_Patch
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002158 File Offset: 0x00000358
		private static void Postfix(VehicleDockingBay __instance)
		{
			bool flag = __instance.subRoot is BaseRoot;
			if (flag)
			{
				__instance.subRoot.vehicleRepairUpgrade = true;
				__instance.CancelInvoke("RepairVehicle");
				__instance.InvokeRepeating("RepairVehicle", 0f, 5f);
			}
		}
	}
}
