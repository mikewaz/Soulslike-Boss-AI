// Copyright Epic Games, Inc. All Rights Reserved.
// Use of this file is governed by the Unreal Engine End User License Agreement in LICENSE.txt (https://www.unrealengine.com/eula), unless a custom license from Epic governs your use.

using UnrealBuildTool;

public class SoulslikeBossAI : ModuleRules
{
	public SoulslikeBossAI(ReadOnlyTargetRules Target) : base(Target)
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
			"SoulslikeBossAI",
			"SoulslikeBossAI/Variant_Platforming",
			"SoulslikeBossAI/Variant_Platforming/Animation",
			"SoulslikeBossAI/Variant_Combat",
			"SoulslikeBossAI/Variant_Combat/AI",
			"SoulslikeBossAI/Variant_Combat/Animation",
			"SoulslikeBossAI/Variant_Combat/Gameplay",
			"SoulslikeBossAI/Variant_Combat/Interfaces",
			"SoulslikeBossAI/Variant_Combat/UI",
			"SoulslikeBossAI/Variant_SideScrolling",
			"SoulslikeBossAI/Variant_SideScrolling/AI",
			"SoulslikeBossAI/Variant_SideScrolling/Gameplay",
			"SoulslikeBossAI/Variant_SideScrolling/Interfaces",
			"SoulslikeBossAI/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
