// Copyright (C) 2027 | Created by dexied | DEXIED GAMES | Sultan Sultanov

using UnrealBuildTool;
using System.Collections.Generic;

public class SimpleOptimizerDemoEditorTarget : TargetRules
{
	public SimpleOptimizerDemoEditorTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Editor;
		DefaultBuildSettings = BuildSettingsVersion.V8;
		IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_9;

		ExtraModuleNames.AddRange( new string[] { "SimpleOptimizerDemo" } );
	}
}
