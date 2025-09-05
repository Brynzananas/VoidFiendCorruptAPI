using BepInEx;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2.Skills;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
[assembly: HG.Reflection.SearchableAttribute.OptIn]
[assembly: HG.Reflection.SearchableAttribute.OptInAttribute]
[module: UnverifiableCode]
#pragma warning disable CS0618
#pragma warning restore CS0618
namespace VoidFiendCorruptAPI
{
    [BepInPlugin(ModGuid, ModName, ModVer)]
    [System.Serializable]
    public class VoidFiendCorruptAPI : BaseUnityPlugin
    {
        public const string ModGuid = "com.brynzananas.voidfiendcorruptapi";
        public const string ModName = "Void Fiend Corrupt API";
        public const string ModVer = "1.0.0";
        public static SkillDef corruptedPrimarySkill;
        public static SkillDef corruptedSecondarySkill;
        public static SkillDef corruptedUtilitySkill;
        public static SkillDef corruptedSpecialSkill;
        private static Dictionary<SkillDef, SkillDef> uncorruptSkillToCorruptSkill = [];
        public void Awake()
        {
            corruptedPrimarySkill = Addressables.LoadAssetAsync<SkillDef>("RoR2/DLC1/VoidSurvivor/FireCorruptBeam.asset").WaitForCompletion();
            corruptedSecondarySkill = Addressables.LoadAssetAsync<SkillDef>("RoR2/DLC1/VoidSurvivor/FireCorruptDisk.asset").WaitForCompletion();
            corruptedUtilitySkill = Addressables.LoadAssetAsync<SkillDef>("RoR2/DLC1/VoidSurvivor/VoidBlinkDown.asset").WaitForCompletion();
            corruptedSpecialSkill = Addressables.LoadAssetAsync<SkillDef>("RoR2/DLC1/VoidSurvivor/CrushHealth.asset").WaitForCompletion();
            //AddCorruptedSkillDef(Addressables.LoadAssetAsync<SkillDef>("RoR2/DLC1/VoidSurvivor/FireHandBeam.asset").WaitForCompletion(), corruptedSpecialSkill);
            //AddCorruptedSkillDef(Addressables.LoadAssetAsync<SkillDef>("RoR2/DLC1/VoidSurvivor/ChargeMegaBlaster.asset").WaitForCompletion(), corruptedUtilitySkill);
            //AddCorruptedSkillDef(Addressables.LoadAssetAsync<SkillDef>("RoR2/DLC1/VoidSurvivor/VoidBlinkUp.asset").WaitForCompletion(), corruptedSecondarySkill);
            //AddCorruptedSkillDef(Addressables.LoadAssetAsync<SkillDef>("RoR2/DLC1/VoidSurvivor/CrushCorruption.asset").WaitForCompletion(), corruptedPrimarySkill);
            SetHooks();
        }
        public void Destroy()
        {
            UnsetHooks();
        }
        #region Hooks
        private bool hooksSet;
        private void SetHooks()
        {
            if (hooksSet) return;
            IL.EntityStates.VoidSurvivor.CorruptMode.CorruptMode.OnEnter += CorruptMode_OnEnter;
            hooksSet = true;
        }
        private void UnsetHooks()
        {
            if (!hooksSet) return;
            IL.EntityStates.VoidSurvivor.CorruptMode.CorruptMode.OnEnter -= CorruptMode_OnEnter;
            hooksSet = false;
        }
        private void CorruptMode_OnEnter(MonoMod.Cil.ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdfld<EntityStates.VoidSurvivor.CorruptMode.CorruptMode>(nameof(EntityStates.VoidSurvivor.CorruptMode.CorruptMode.primaryOverrideSkillDef))
                ))
            {
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate(GetCorruptedPrimarySkill);
            }
            else
            {
                Logger.LogError(il.Method.Name + " IL Hook 1 failed!");
            }
            if (c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdfld<EntityStates.VoidSurvivor.CorruptMode.CorruptMode>(nameof(EntityStates.VoidSurvivor.CorruptMode.CorruptMode.secondaryOverrideSkillDef))
                ))
            {
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate(GetCorruptedSecondarySkill);
            }
            else
            {
                Logger.LogError(il.Method.Name + " IL Hook 2 failed!");
            }
            if (c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdfld<EntityStates.VoidSurvivor.CorruptMode.CorruptMode>(nameof(EntityStates.VoidSurvivor.CorruptMode.CorruptMode.utilityOverrideSkillDef))
                ))
            {
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate(GetCorruptedUtilitySkill);
            }
            else
            {
                Logger.LogError(il.Method.Name + " IL Hook 3 failed!");
            }
            if (c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdfld<EntityStates.VoidSurvivor.CorruptMode.CorruptMode>(nameof(EntityStates.VoidSurvivor.CorruptMode.CorruptMode.specialOverrideSkillDef))
                ))
            {
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate(GetCorruptedSpecialSkill);
            }
            else
            {
                Logger.LogError(il.Method.Name + " IL Hook 4 failed!");
            }
        }
        private void GetCorruptedPrimarySkill(EntityStates.VoidSurvivor.CorruptMode.CorruptMode corruptMode)
        {
            SkillDef skillDef = corruptMode.skillLocator.primary?.baseSkill;
            if (skillDef == null) return;
            if (uncorruptSkillToCorruptSkill.TryGetValue(skillDef, out SkillDef corruptedSkillDef)) corruptMode.primaryOverrideSkillDef = corruptedSkillDef;
        }
        private void GetCorruptedSecondarySkill(EntityStates.VoidSurvivor.CorruptMode.CorruptMode corruptMode)
        {
            SkillDef skillDef = corruptMode.skillLocator.secondary?.baseSkill;
            if (skillDef == null) return;
            if (uncorruptSkillToCorruptSkill.TryGetValue(skillDef, out SkillDef corruptedSkillDef)) corruptMode.secondaryOverrideSkillDef = corruptedSkillDef;
        }
        private void GetCorruptedUtilitySkill(EntityStates.VoidSurvivor.CorruptMode.CorruptMode corruptMode)
        {
            SkillDef skillDef = corruptMode.skillLocator.utility?.baseSkill;
            if (skillDef == null) return;
            if (uncorruptSkillToCorruptSkill.TryGetValue(skillDef, out SkillDef corruptedSkillDef)) corruptMode.utilityOverrideSkillDef = corruptedSkillDef;
        }
        private void GetCorruptedSpecialSkill(EntityStates.VoidSurvivor.CorruptMode.CorruptMode corruptMode)
        {
            SkillDef skillDef = corruptMode.skillLocator.special?.baseSkill;
            if (skillDef == null) return;
            if (uncorruptSkillToCorruptSkill.TryGetValue(skillDef, out SkillDef corruptedSkillDef)) corruptMode.specialOverrideSkillDef = corruptedSkillDef;
        }
        #endregion
        /// <summary>
        /// Set an output SkillDef for input SkillDef on Void Fiend Corrupt
        /// </summary>
        /// <param name="originalSkillDef">Input SkillDef.</param>
        /// <param name="corruptedSkilldef">Output SKillDef on Corrupt.</param>
        public void AddCorruptedSkillDef(SkillDef originalSkillDef, SkillDef corruptedSkilldef)
        {
            if (!uncorruptSkillToCorruptSkill.ContainsKey(originalSkillDef)) uncorruptSkillToCorruptSkill.Add(originalSkillDef, corruptedSkilldef);
        }
    }
}