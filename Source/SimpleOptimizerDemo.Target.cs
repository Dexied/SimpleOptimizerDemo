// Copyright (C) 2027 | Created by dexied | DEXIED GAMES | Sultan Sultanov

using UnrealBuildTool;
using System.Collections.Generic;

public class SimpleOptimizerDemoTarget : TargetRules
{
	public SimpleOptimizerDemoTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Game;
		DefaultBuildSettings = BuildSettingsVersion.V8;
		IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_9;

		ExtraModuleNames.AddRange( new string[] { "SimpleOptimizerDemo" } );
	}
}
