// Copyright 1998-2017 Epic Games, Inc. All Rights Reserved.

using System.IO;
using System.Text.RegularExpressions;
using UnrealBuildTool;
public class SmartValetParking : ModuleRules
{
    bool isLibrarySupported = false;
    string root = @"C:\Users\ThaibuTheKing\Documents\Unreal Projects\SmartValetParking\ThirdParty";
    string boostLibPath = @"Boost\boost\lib64-msvc-14.1";
    string boostIncludePath = @"Boost\boost";

    public SmartValetParking(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(new string[] { "Core", "CoreUObject", "Engine", "InputCore", "PhysXVehicles", "HeadMountedDisplay" });

        if ((Target.Platform == UnrealTargetPlatform.Win64))
        {
            Log.TraceInformation("########### BEGIN ADD LIBRARIES FOLDERS ############");
            isLibrarySupported = true;

            string librariesPath = Path.Combine(root, boostLibPath);
            string[] files = Directory.GetFiles(librariesPath);
            Regex regexPatternLib = new Regex(@"libboost_([a-z0-9_-]+)\-vc141-mt-1_65.lib$", RegexOptions.IgnoreCase);
            int i = 0;
            Log.TraceInformation("########### ADD BOOST LIBRARY FILES ############");
            foreach (string file in files)
            {
                if (regexPatternLib.Match(file).Success)
                {
                    PublicAdditionalLibraries.Add(Path.GetFullPath(file));
                    i++;
                    Log.TraceInformation(file + " boost library added OK");
                }
            }

            Log.TraceInformation(i.ToString() + " boost library added");
            Log.TraceInformation("########### END BOOST LIBRARY FILES ############");
        }

        if (isLibrarySupported)
        {
            Log.TraceInformation("########### BEGIN ADD INCLUDE FOLDERS ############");
            //Boost include,
            string stringDir = Path.Combine(root, boostIncludePath);
            PublicIncludePaths.Add(stringDir);
            Log.TraceInformation(stringDir + " boost include folder added OK");
            Log.TraceInformation("############ END ADD INCLUDE FOLDERS #############");
        }

        bUseRTTI = true;
        bEnableExceptions = true;
        Definitions.Add("HMD_MODULE_INCLUDED=1");
    }
}
