using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace NeverLoseLevels;

[BepInPlugin(ModGUID, ModName, ModVersion)]
public class Plugin : BaseUnityPlugin
{
	public const string ModGUID = "zopthemop.neverloselevels";
	public const string ModName = "Never Lose Levels";
	public const string ModVersion = "1.0.0";
	public const string ModDescription = "Never lose levels when dying, only progress towards next level";

    private void Awake()
    {
        Harmony harmony = new(ModGUID);
        harmony.PatchAll();
    }

	[HarmonyPatch(typeof(Skills), nameof(Skills.LowerAllSkills))]
	public static class Skills_LowerAllSkills_Transpiler
	{
		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			var mLevelField = AccessTools.Field(typeof(Skills.Skill), nameof(Skills.Skill.m_level));

			foreach (var instruction in instructions)
			{
				if (instruction.StoresField(mLevelField))
				{
					// Original instruction:
					//
					//   stfld float32 Skills/Skill::m_level
					//
					// At this point the stack contains:
					//
					//   ..., skillInstance, newLevelValue
					//
					// We want to discard both instead of assigning.

					yield return new CodeInstruction(OpCodes.Pop); // pop newLevelValue
					yield return new CodeInstruction(OpCodes.Pop); // pop skillInstance

					continue;
				}

				yield return instruction;
			}
		}
	}
}
