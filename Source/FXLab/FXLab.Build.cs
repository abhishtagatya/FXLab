// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class FXLab : ModuleRules
{
	public FXLab(ReadOnlyTargetRules Target) : base(Target)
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
			"FXLab",
			"FXLab/Variant_Platforming",
			"FXLab/Variant_Platforming/Animation",
			"FXLab/Variant_Combat",
			"FXLab/Variant_Combat/AI",
			"FXLab/Variant_Combat/Animation",
			"FXLab/Variant_Combat/Gameplay",
			"FXLab/Variant_Combat/Interfaces",
			"FXLab/Variant_Combat/UI",
			"FXLab/Variant_SideScrolling",
			"FXLab/Variant_SideScrolling/AI",
			"FXLab/Variant_SideScrolling/Gameplay",
			"FXLab/Variant_SideScrolling/Interfaces",
			"FXLab/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
