// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class UE_Sandbox : ModuleRules
{
	public UE_Sandbox(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"UE_Sandbox",
			"UE_Sandbox/Variant_Platforming",
			"UE_Sandbox/Variant_Platforming/Animation",
			"UE_Sandbox/Variant_Combat",
			"UE_Sandbox/Variant_Combat/AI",
			"UE_Sandbox/Variant_Combat/Animation",
			"UE_Sandbox/Variant_Combat/Gameplay",
			"UE_Sandbox/Variant_Combat/Interfaces",
			"UE_Sandbox/Variant_Combat/UI",
			"UE_Sandbox/Variant_SideScrolling",
			"UE_Sandbox/Variant_SideScrolling/AI",
			"UE_Sandbox/Variant_SideScrolling/Gameplay",
			"UE_Sandbox/Variant_SideScrolling/Interfaces",
			"UE_Sandbox/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
