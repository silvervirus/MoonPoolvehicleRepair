using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using MoonpoolVehicleRepair.option;
using UnityEngine;

namespace MoonpoolVehicleRepair.Patchers
{
    

    [HarmonyPatch(typeof(Vehicle), "AddEnergy")]
    internal class Vehicle_UpdateEnergyRecharge_Patch
    {
        public static float AddEnergy(float a)
        {
            return Mathf.Min(a * MoonpoolRepairConfig.ChargeAmount.Value); ;
        }

        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> codes = new List<CodeInstruction>(instructions);

            //start at second opcode as we are comparing current and last code.
            for (int i = 1; i < instructions.Count(); i++)
            {
                CodeInstruction lastOpcode = codes[i - 1];
                CodeInstruction currentCode = codes[i];
                if (currentCode.opcode == OpCodes.Call && lastOpcode.opcode == OpCodes.Mul)
                {
                    codes[i] = new CodeInstruction(OpCodes.Call, typeof(Vehicle_UpdateEnergyRecharge_Patch).GetMethod("AddEnergy"));
                    break;
                }
            }
            return codes.AsEnumerable();
        }
    }
}
