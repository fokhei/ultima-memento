using System;
namespace Server
{

	public static class SettingOverrides
	{
		public static void Initialize()
		{
			SettingOverrides.Apply();
		}


		public static void Configure()
		{
			SettingOverrides.Apply();
		}

		/// <summary>
		/// You may apply explicit overrides `MySettings` overrides here.
		/// This file will never be touched by Memento development.
		/// </summary>
		public static void Apply()
		{
			MySettings.ConsoleLog = true;
			MySettings.S_ServerName = "Local Memento";
			MySettings.S_DeleteDays = 0.0;
			MySettings.S_NoMountsInCertainRegions = false;
			MySettings.S_NoMountBuilding = false;
			MySettings.S_NoMountsInHouses = false;
		}

	}
}