using System;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using MoonpoolVehicleRepair.option;
using Nautilus.Handlers;
using UnityEngine;

namespace MoonpoolVehicleRepair.main
{
    [BepInPlugin(Main.PLUGIN_GUID, Main.PLUGIN_NAME, Main.PLUGIN_VERSION)]
    public class Main : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "SN.MoonpoolVehicleRepair";
        public const string PLUGIN_NAME = "SNMoonpoolVehicleRepair";
        public const string PLUGIN_VERSION = "1.1.7";

        public static Main Instance { get; private set; }
       

        public void Awake()
        {
            // Enforce singleton pattern
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(gameObject);
                return;
            }


              MoonpoolRepairConfig.SetupConfig(Config);

            // Register mod options
            OptionsPanelHandler.RegisterModOptions(new MoonpoolRepairConfig.MoonPoolRepairOptions());
        }

        public void Start()
        {
            Harmony harmonyInstance = new Harmony("com.ahk1221.moonpoolvehiclerepair");
            harmonyInstance.PatchAll(Assembly.GetExecutingAssembly());
            Debug.Log("[MoonpoolVehicleRepair] Successfully patched.");
        }
    }
}
