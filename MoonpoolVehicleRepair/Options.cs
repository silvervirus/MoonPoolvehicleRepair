
using BepInEx.Configuration;
using Nautilus.Options;
using UnityEngine;
using ConfigFile = BepInEx.Configuration.ConfigFile;

namespace MoonpoolVehicleRepair.option
{
    public class MoonpoolRepairConfig
    {
        public static ConfigEntry<float> RepairAmount;
        public static ConfigEntry<float> ChargeAmount;
        public static ConfigEntry<float> Multiplier;

        public static void SetupConfig(ConfigFile config)
        {
            RepairAmount = config.Bind(
                section: "General",
                key: "RepairAmount",
                defaultValue: 5f,
                new ConfigDescription("Change this to change the amount it repairs.", new AcceptableValueRange<float>(1f, 100f))
            );

            ChargeAmount = config.Bind(
                section: "General",
                key: "ChargeAmount",
                defaultValue: 5f,
                new ConfigDescription("Change this amount to up the charge amount.", new AcceptableValueRange<float>(1f, 100f))
            );

            Multiplier = config.Bind(
                section: "General",
                key: "Multiplier",
                defaultValue: 1f,
                new ConfigDescription("Amount multiplied to the energy charge amount to pull more power for faster speed.", new AcceptableValueRange<float>(1f, 100f))
            );
        }

        public class MoonPoolRepairOptions : ModOptions
        {
            public MoonPoolRepairOptions() : base("Moonpool Repair Options")
            {
                // Ensure these config entries are initialized before using them
                

                // Check for null before proceeding
                if ( RepairAmount!= null)
                {
                    AddItem(RepairAmount.ToModSliderOption(minValue: 1f, maxValue: 100f, step: 1f));
                }
                else
                {
                    Debug.LogError("RepairAmount config entry is null");
                }

                if (ChargeAmount != null)
                {
                    AddItem(ChargeAmount.ToModSliderOption(minValue: 1f, maxValue: 100f, step: 1f));
                }
                else
                {
                    Debug.LogError("ChargeAmount config entry is null");
                }

                if (Multiplier != null)
                {
                    AddItem(Multiplier.ToModSliderOption(minValue: 1f, maxValue: 100f, step: 1f));
                }
                else
                {
                    Debug.LogError("Multiplier config entry is null");
                }
            }
        }
    }
}
