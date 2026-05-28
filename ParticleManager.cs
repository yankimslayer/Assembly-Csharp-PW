using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
	[ObfuscatedName("ParticleManager+<WaitForSummonEffectAppear>d__252")]
	public sealed class _WaitForSummonEffectAppear_d__252 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

		private static readonly System.IntPtr NativeFieldInfoPtr___2__current;

		private static readonly System.IntPtr NativeFieldInfoPtr_seconds;

		private static readonly System.IntPtr NativeFieldInfoPtr_playerId;

		private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

		private static readonly System.IntPtr NativeFieldInfoPtr_position;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		public unsafe int __1__state
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state)) = num;
			}
		}

		public unsafe Il2CppSystem.Object __2__current
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
			}
		}

		public unsafe float seconds
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_seconds);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_seconds)) = num;
			}
		}

		public unsafe string playerId
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerId);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerId)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe ParticleManager __4__this
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleManager>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)particleManager));
			}
		}

		public unsafe Vector3 position
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_position);
				return *(Vector3*)num;
			}
			set
			{
				*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_position)) = vector;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		static _WaitForSummonEffectAppear_d__252()
		{
			Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "<WaitForSummonEffectAppear>d__252");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr);
			NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, "<>1__state");
			NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, "<>2__current");
			NativeFieldInfoPtr_seconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, "seconds");
			NativeFieldInfoPtr_playerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, "playerId");
			NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, "<>4__this");
			NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, "position");
			NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, 100677316);
			NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, 100677317);
			NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, 100677318);
			NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, 100677319);
			NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, 100677320);
			NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr, 100677321);
		}

		[CallerCount(0)]
		public unsafe _WaitForSummonEffectAppear_d__252(int _003C_003E1__state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_WaitForSummonEffectAppear_d__252>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&_003C_003E1__state);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 243484, XrefRangeEnd = 243492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 243492, XrefRangeEnd = 243497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public _WaitForSummonEffectAppear_d__252(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly System.IntPtr NativeFieldInfoPtr_changeBackgroundParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_changeWeatherParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_changeLightingParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_changePlayerCostumeParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_diceFlashParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectItemEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_levelUpStarsPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_levelUpFlyEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeLeafsPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeVisualizationPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_claimPrize1;

	private static readonly System.IntPtr NativeFieldInfoPtr_claimPrize2;

	private static readonly System.IntPtr NativeFieldInfoPtr_claimPrizeGem;

	private static readonly System.IntPtr NativeFieldInfoPtr_achiementStar;

	private static readonly System.IntPtr NativeFieldInfoPtr_claimReplicatorItem;

	private static readonly System.IntPtr NativeFieldInfoPtr_roulettePrize;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceChestPrize;

	private static readonly System.IntPtr NativeFieldInfoPtr_blueprintTransformEffect;

	private static readonly System.IntPtr NativeFieldInfoPtr_potOfGemsEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_breakableItemQuestSummerEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemPackLegendaryPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_explosionParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDyingExplosionParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDyingFlyingMountExplosionParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerSpecialDyingFrozenParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerSpecialDyingBurnedParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeFrostParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeLeprechaunParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeDarkParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeMidnightWalkerParachuteParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeLoveParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeSuperHeroPurpleParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeSuperHeroBlackParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capePurpleHeroGlideParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capePoseidonParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeThousandDaysParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_shirtBirdTribeParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeAchievement120ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeNecromancerParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeUndeadParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_capeDoggoParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_tailPeafowlParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_necklaceGlimmerParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_necklaceFrostParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_necklaceSpectralParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_necklaceRainbowParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_neckAmuletBirdTribeShamanParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_necklaceGlimmerLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_necklaceFrostLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_necklaceSpectralLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_necklaceRainbowLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_neckAmuletBirdTribeShamanLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_contactLensesFrostParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_contactLensesFrostLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarPhoenix1AParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarPhoenix1ALocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerPoisonedParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerPoisonedLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackPlasmaParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackPlasmaRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackSodaParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackSodaRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackDarkParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackDarkRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackSnowParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackSnowRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackSpectralParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackSpectralRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkBlueParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkBlueRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkRedParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkRedRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkGreenParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkGreenRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkBlackParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkBlackRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkPinkParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkPinkRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkYellowParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkYellowRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkWhiteParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_suitSuperheroHulkWhiteRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingJetRedParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingJetRedRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingUfoBasicParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingUfoBasicRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingRocketSkullParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingRocketSkullRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingPropellerWoodenParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingPropellerWoodenRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingBathtubParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingBathtubRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingRocketBombParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingRocketBombRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingEasterEggParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingEasterEggRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingHotRodParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingHotRodRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingPropellerYellowParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingPropellerYellowRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingPropellerFighterParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingPropellerFighterRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingPropellerBlueParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingPropellerBlueRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingStarFighterParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingStarFighterRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingJetBlueParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingJetBlueRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingRocketSpaceParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingRocketSpaceRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingSantaSledgeParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingSantaSledgeRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingTurboSledgeParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingTurboSledgeRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingJetSpaceWarriorParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_mountFlyingJetSpaceWarriorRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpAchievementParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpAchievementRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpPumpkinParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpPumpkinRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpRetributorParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpRetributorRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpAncientGolemParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpAncientGolemRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpHelpingHandsParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpHelpingHandsRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpExplosiveParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpExplosiveRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpDimensionArmsParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetPackLongJumpDimensionArmsRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_weaponDualNetherBladesParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_weaponDualNetherBladesRightLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_summonEffectAppearPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_summonEffectDisappearPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_entrancePortalEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsSongoParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsMechanicalGoldenParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsSpectralParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsValkyriaParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsGoldNBlackParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsFlamingParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsGhostParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsDarkIfritParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsScorcherParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsNightmareParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsIceBladeParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_useScrollParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_spawnButterflyEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_destroyButterflyEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_questNPCButterflyParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherGroupPortalParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_riftPortalParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_destroyPinataEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_spawnRiftPortalEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_destroyRiftPortalEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_labExitPortalParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_bluePortalParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_labBossDyingSmallParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_labBossDyingLargeParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_labBossCrashParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_gotWeaponSwordCaliburParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_noobLockUpgradeParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_portalCrypticParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceGroupPortalParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_bestSetWinnerParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_bestSetClaimTrophyParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_weaponSwordInfernoParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_weaponMaceFrostGiantsParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsOneWingParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsSinisterMothParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsKitsuneTailParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsWaterParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wingsPhoenixParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackOpenUncommonParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackOpenRareParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackOpenUltraRareParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackOpenLegendaryParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackOpenGoldParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackOpenBurstParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPackBackgroundParticlePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringDisconnectParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wiringDisconnectParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_soapBubbleMachineParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_soapBubbleMachineParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_soapBubbleMachineFrogParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_soapBubbleMachineFrogParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_soapBubbleMachineSunParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_soapBubbleMachineSunParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableEasterParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableEasterParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableHalloweenParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableHalloweenParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableXmasParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableXmasParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableCard160ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableCard160ParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableCard160GoldParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceCollectableCard160GoldParticleSystemOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_badBowelsEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_badBowelsEffectLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_potOfGemsEffectOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_breakableItemQuestSummerEffectOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_spawnButterflyEffectOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_spawnRiftPortalEffectOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_destroyButterflyEffectOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_destroyPinataEffectOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_destroyRiftPortalEffectOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeLeafsTransfroms;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeLeafsLocalPosition;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeLeafsAnimationIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeLeafsAnimationCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeLeafsAnimationMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_increaseTreeLeafsAnimationIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeVisualizations;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeVisualizationsCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeVisualizationsMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_cooldownToDoSummonEffectAppear;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastTimeSummonEffectAppear;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectableEffects;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectableEffectsCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_collectableEffectsMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize1ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize1Offset;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize2ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize2Offset;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize3ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize3Offset;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize4ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize4Offset;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize5ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize5Offset;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize6ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize6Offset;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize7ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_wishingWellPrize7Offset;

	private static readonly System.IntPtr NativeFieldInfoPtr_coinFlyEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_gemBurstParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_adTVGemBurstOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_thrownMessagePrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionHealingEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionDamageBlocksEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionDamageBlocksElixirOfFlameEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionDamageFightingEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionDamageFightingNetherMiniboss1EffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionWarpToExitEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionWarpToKeyEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionSpeechBubbleElfEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionSpeechBubbleOrcEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionSpeechBubbleCrescentTongueEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionSpeechBubbleChristmasEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionCureLycanthropyEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_usePotionHealingExtraEffectPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionDamageBlocksEffectOnPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionDamageBlocksEffectOnLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionDamageBlocksElixirOfFlameEffectOnPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionDamageBlocksElixirOfFlameEffectOnLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionDamageFightingEffectOnPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionDamageFightingEffectOnLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionDamageFightingNetherMiniboss1EffectOnPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionDamageFightingNetherMiniboss1EffectOnLocalOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleSystemPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksSmall1Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksSmall2Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksSmall3Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksSmall4Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksMedium1Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksMedium2Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksMedium3Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksLarge1Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksLarge2Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksHuge1Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksHuge2Prefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanTotemLevelParticles;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanTotemLevelParticleOffsets;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanTotemLevelUpParticle;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanTotemLevelUpParticleOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_petQuestionMarkParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_petQuestionMarkTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_petQuestionMarkCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_petQuestionMarkMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_petCleanParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_petCleanTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_petCleanCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_petCleanMaxCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHeartParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHeartTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHeartCurrentIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHeartMaxCount;

	private static readonly System.IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoTreeLeafsAnimation_Public_Void_Transform_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoTradeVisualization_Public_Void_String_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoClaimPrize1Effect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoItemPackLegendaryEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoClaimPrize2Effect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoClaimPrizeGemEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoAchievementStarEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoReplicatorClaimEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoRoulettePrizeEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoJetRaceChestPrizeEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoBlueprintTransformEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoChangeBackgroundEffect_Public_Void_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoChangeWeatherEffect_Public_Void_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoChangeLightingEffect_Public_Void_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoUseScrollEffect_Public_Void_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoChangePlayerCostumeEffect_Public_Void_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoBlockParticleEffect_Public_ParticleSystem_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoBlockInstantiateEffect_Public_Void_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoBlockDestroyEffect_Public_Void_BlockType_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoPlayerDyingExplosionParticleSystem_Public_Void_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoPlayerDyingFlyingMountExplosionParticleSystem_Public_Void_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoPlayerSpecialDyingParticleSystem_Public_Void_SpecialDyingType_Vector3_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoExplosionParticleSystem_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoOtherPlayerSummonEffectAppear_Public_Void_Vector3_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WaitForSummonEffectAppear_Private_IEnumerator_Single_Vector3_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoOtherPlayerSummonEffectDisappear_Public_Void_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoCollectableEffect_Public_Void_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateSwordInStoneSuccessEffect_Public_Void_Vector2i_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateNoobLockUpgradeEffect_Public_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateWiringDisconnectParticle_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateWishingWellPrize1ParticleEffect_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateWishingWellPrize2ParticleEffect_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateWishingWellPrize3ParticleEffect_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateWishingWellPrize4ParticleEffect_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateWishingWellPrize5ParticleEffect_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateWishingWellPrize6ParticleEffect_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateWishingWellPrize7ParticleEffect_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoCoinFlyEffect_Public_Void_Vector3_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateADTVGemBurstParticleEffect_Public_Void_Vector2i_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoThrownMessage_Public_Void_Vector3_Vector2i_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoUsePotionEffect_Public_Void_BlockType_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoUsePotionExtraEffect_Public_Void_BlockType_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateUsePotionEffect_Private_GameObject_BlockType_GameObject_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoJetRaceAwardGateActivationParticle_Public_Void_Vector2i_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoJetRaceAwardGateActivationParticle_Private_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoJetRaceAwardGateEasterActivationParticle_Private_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoJetRaceAwardGateHalloweenActivationParticle_Private_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoJetRaceAwardGateXmasActivationParticle_Private_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoJetRaceAwardGateCard160ActivationParticle_Private_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoJetRaceAwardGateCard160GoldActivationParticle_Private_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanDoFireworks_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoFireworks_Public_Void_BlockType_Player_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiateFireworks_Private_Void_BlockType_GameObject_Player_Vector3_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoPetQuestionMarkParticle_Public_Void_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetQuestionMarkParticles_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetQuestionMarkParticle_Private_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoPetCleanParticle_Public_Void_Transform_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetCleanParticles_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetCleanParticle_Private_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetCleanParticleOffset_Private_Vector2_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoPetHeartParticle_Public_Void_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetHeartParticles_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetHeartParticle_Private_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetSleepParticle_Public_ParticleSystem_Transform_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetDirtyParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetDirtyParticleOffset_Private_Vector2_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetFreezeParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetAdventureStartEndParticle_Public_ParticleSystem_Transform_Transform_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetAdventureParticle_Public_ParticleSystem_Transform_Transform_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetCanClaimAdventurePrizeParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetCanLevelUpParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InstantiatePetLevelUpParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoBestSetWinnerParticleEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoBestSetClaimTrophyParticleEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoOpenCardRarityParticleEffect_Public_GameObject_Transform_Vector3_CardRarity_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoOpenCardPackBurstParticleEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoStarfallBGParticleEffect_Public_GameObject_Transform_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe bool isStarted
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStarted);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStarted)) = flag;
		}
	}

	public unsafe GameObject changeBackgroundParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeBackgroundParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeBackgroundParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject changeWeatherParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeWeatherParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeWeatherParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject changeLightingParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeLightingParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changeLightingParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject changePlayerCostumeParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changePlayerCostumeParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_changePlayerCostumeParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject diceFlashParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_diceFlashParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_diceFlashParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject collectItemEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectItemEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject levelUpStarsPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelUpStarsPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelUpStarsPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject levelUpFlyEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelUpFlyEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelUpFlyEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject treeLeafsPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject tradeVisualizationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizationPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject claimPrize1
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimPrize1);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimPrize1)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject claimPrize2
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimPrize2);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimPrize2)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject claimPrizeGem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimPrizeGem);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimPrizeGem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject achiementStar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_achiementStar);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_achiementStar)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject claimReplicatorItem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimReplicatorItem);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_claimReplicatorItem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject roulettePrize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrize);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_roulettePrize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject jetRaceChestPrize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceChestPrize);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceChestPrize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject blueprintTransformEffect
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blueprintTransformEffect);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blueprintTransformEffect)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject potOfGemsEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potOfGemsEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potOfGemsEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject breakableItemQuestSummerEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakableItemQuestSummerEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakableItemQuestSummerEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject itemPackLegendaryPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemPackLegendaryPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemPackLegendaryPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject explosionParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_explosionParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_explosionParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject playerDyingExplosionParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingExplosionParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingExplosionParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject playerDyingFlyingMountExplosionParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingFlyingMountExplosionParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDyingFlyingMountExplosionParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject playerSpecialDyingFrozenParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSpecialDyingFrozenParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSpecialDyingFrozenParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject playerSpecialDyingBurnedParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSpecialDyingBurnedParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerSpecialDyingBurnedParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeFrostParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeFrostParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeFrostParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeLeprechaunParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeLeprechaunParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeLeprechaunParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeDarkParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeDarkParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeDarkParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeMidnightWalkerParachuteParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeMidnightWalkerParachuteParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeMidnightWalkerParachuteParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeLoveParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeLoveParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeLoveParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeSuperHeroPurpleParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeSuperHeroPurpleParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeSuperHeroPurpleParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeSuperHeroBlackParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeSuperHeroBlackParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeSuperHeroBlackParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capePurpleHeroGlideParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capePurpleHeroGlideParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capePurpleHeroGlideParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capePoseidonParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capePoseidonParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capePoseidonParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeThousandDaysParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeThousandDaysParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeThousandDaysParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject shirtBirdTribeParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shirtBirdTribeParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shirtBirdTribeParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeAchievement120ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeAchievement120ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeAchievement120ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeNecromancerParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeNecromancerParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeNecromancerParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeUndeadParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeUndeadParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeUndeadParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject capeDoggoParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeDoggoParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capeDoggoParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject tailPeafowlParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tailPeafowlParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tailPeafowlParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject necklaceGlimmerParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceGlimmerParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceGlimmerParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject necklaceFrostParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceFrostParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceFrostParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject necklaceSpectralParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceSpectralParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceSpectralParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject necklaceRainbowParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceRainbowParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceRainbowParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject neckAmuletBirdTribeShamanParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_neckAmuletBirdTribeShamanParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_neckAmuletBirdTribeShamanParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 necklaceGlimmerLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceGlimmerLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceGlimmerLocalOffset)) = vector;
		}
	}

	public unsafe Vector3 necklaceFrostLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceFrostLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceFrostLocalOffset)) = vector;
		}
	}

	public unsafe Vector3 necklaceSpectralLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceSpectralLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceSpectralLocalOffset)) = vector;
		}
	}

	public unsafe Vector3 necklaceRainbowLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceRainbowLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_necklaceRainbowLocalOffset)) = vector;
		}
	}

	public unsafe Vector3 neckAmuletBirdTribeShamanLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_neckAmuletBirdTribeShamanLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_neckAmuletBirdTribeShamanLocalOffset)) = vector;
		}
	}

	public unsafe GameObject contactLensesFrostParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_contactLensesFrostParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_contactLensesFrostParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 contactLensesFrostLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_contactLensesFrostLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_contactLensesFrostLocalOffset)) = vector;
		}
	}

	public unsafe GameObject familiarPhoenix1AParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarPhoenix1AParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarPhoenix1AParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 familiarPhoenix1ALocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarPhoenix1ALocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarPhoenix1ALocalOffset)) = vector;
		}
	}

	public unsafe GameObject playerPoisonedParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerPoisonedParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerPoisonedParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 playerPoisonedLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerPoisonedLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerPoisonedLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackPlasmaParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackPlasmaParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackPlasmaParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackPlasmaRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackPlasmaRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackPlasmaRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackSodaParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSodaParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSodaParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackSodaRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSodaRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSodaRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackDarkParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackDarkParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackDarkParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackDarkRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackDarkRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackDarkRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackSnowParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSnowParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSnowParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackSnowRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSnowRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSnowRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackSpectralParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSpectralParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSpectralParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackSpectralRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSpectralRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackSpectralRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject suitSuperheroHulkBlueParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkBlueParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkBlueParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 suitSuperheroHulkBlueRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkBlueRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkBlueRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject suitSuperheroHulkRedParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkRedParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkRedParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 suitSuperheroHulkRedRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkRedRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkRedRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject suitSuperheroHulkGreenParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkGreenParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkGreenParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 suitSuperheroHulkGreenRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkGreenRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkGreenRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject suitSuperheroHulkBlackParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkBlackParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkBlackParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 suitSuperheroHulkBlackRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkBlackRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkBlackRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject suitSuperheroHulkPinkParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkPinkParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkPinkParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 suitSuperheroHulkPinkRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkPinkRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkPinkRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject suitSuperheroHulkYellowParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkYellowParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkYellowParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 suitSuperheroHulkYellowRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkYellowRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkYellowRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject suitSuperheroHulkWhiteParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkWhiteParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkWhiteParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 suitSuperheroHulkWhiteRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkWhiteRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_suitSuperheroHulkWhiteRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingJetRedParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetRedParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetRedParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingJetRedRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetRedRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetRedRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingUfoBasicParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingUfoBasicParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingUfoBasicParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingUfoBasicRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingUfoBasicRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingUfoBasicRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingRocketSkullParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketSkullParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketSkullParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingRocketSkullRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketSkullRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketSkullRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingPropellerWoodenParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerWoodenParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerWoodenParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingPropellerWoodenRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerWoodenRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerWoodenRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingBathtubParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingBathtubParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingBathtubParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingBathtubRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingBathtubRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingBathtubRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingRocketBombParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketBombParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketBombParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingRocketBombRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketBombRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketBombRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingEasterEggParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingEasterEggParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingEasterEggParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingEasterEggRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingEasterEggRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingEasterEggRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingHotRodParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingHotRodParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingHotRodParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingHotRodRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingHotRodRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingHotRodRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingPropellerYellowParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerYellowParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerYellowParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingPropellerYellowRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerYellowRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerYellowRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingPropellerFighterParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerFighterParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerFighterParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingPropellerFighterRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerFighterRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerFighterRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingPropellerBlueParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerBlueParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerBlueParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingPropellerBlueRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerBlueRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingPropellerBlueRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingStarFighterParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingStarFighterParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingStarFighterParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingStarFighterRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingStarFighterRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingStarFighterRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingJetBlueParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetBlueParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetBlueParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingJetBlueRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetBlueRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetBlueRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingRocketSpaceParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketSpaceParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketSpaceParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingRocketSpaceRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketSpaceRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingRocketSpaceRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingSantaSledgeParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingSantaSledgeParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingSantaSledgeParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingSantaSledgeRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingSantaSledgeRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingSantaSledgeRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingTurboSledgeParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingTurboSledgeParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingTurboSledgeParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingTurboSledgeRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingTurboSledgeRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingTurboSledgeRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject mountFlyingJetSpaceWarriorParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetSpaceWarriorParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetSpaceWarriorParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 mountFlyingJetSpaceWarriorRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetSpaceWarriorRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mountFlyingJetSpaceWarriorRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackLongJumpParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackLongJumpRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackLongJumpAchievementParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpAchievementParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpAchievementParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackLongJumpAchievementRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpAchievementRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpAchievementRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackLongJumpPumpkinParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpPumpkinParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpPumpkinParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackLongJumpPumpkinRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpPumpkinRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpPumpkinRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackLongJumpRetributorParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpRetributorParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpRetributorParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackLongJumpRetributorRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpRetributorRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpRetributorRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackLongJumpAncientGolemParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpAncientGolemParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpAncientGolemParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackLongJumpAncientGolemRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpAncientGolemRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpAncientGolemRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackLongJumpHelpingHandsParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpHelpingHandsParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpHelpingHandsParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackLongJumpHelpingHandsRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpHelpingHandsRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpHelpingHandsRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackLongJumpExplosiveParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpExplosiveParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpExplosiveParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackLongJumpExplosiveRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpExplosiveRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpExplosiveRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject jetPackLongJumpDimensionArmsParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpDimensionArmsParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpDimensionArmsParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetPackLongJumpDimensionArmsRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpDimensionArmsRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetPackLongJumpDimensionArmsRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject weaponDualNetherBladesParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponDualNetherBladesParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponDualNetherBladesParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 weaponDualNetherBladesRightLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponDualNetherBladesRightLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponDualNetherBladesRightLocalOffset)) = vector;
		}
	}

	public unsafe GameObject summonEffectAppearPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summonEffectAppearPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summonEffectAppearPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject summonEffectDisappearPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summonEffectDisappearPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_summonEffectDisappearPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject entrancePortalEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsSongoParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsSongoParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsSongoParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsMechanicalGoldenParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsMechanicalGoldenParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsMechanicalGoldenParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsSpectralParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsSpectralParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsSpectralParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsValkyriaParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsValkyriaParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsValkyriaParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsGoldNBlackParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsGoldNBlackParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsGoldNBlackParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsFlamingParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsFlamingParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsFlamingParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsGhostParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsGhostParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsGhostParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsDarkIfritParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsDarkIfritParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsDarkIfritParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsScorcherParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsScorcherParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsScorcherParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsNightmareParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsNightmareParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsNightmareParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsIceBladeParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsIceBladeParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsIceBladeParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject useScrollParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useScrollParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useScrollParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject spawnButterflyEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnButterflyEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnButterflyEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject destroyButterflyEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyButterflyEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyButterflyEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject questNPCButterflyParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questNPCButterflyParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questNPCButterflyParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject netherGroupPortalParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherGroupPortalParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherGroupPortalParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject riftPortalParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_riftPortalParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_riftPortalParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject destroyPinataEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyPinataEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyPinataEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject spawnRiftPortalEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnRiftPortalEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnRiftPortalEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject destroyRiftPortalEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyRiftPortalEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyRiftPortalEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject labExitPortalParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labExitPortalParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labExitPortalParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject bluePortalParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bluePortalParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bluePortalParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject labBossDyingSmallParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossDyingSmallParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossDyingSmallParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject labBossDyingLargeParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossDyingLargeParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossDyingLargeParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject labBossCrashParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossCrashParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_labBossCrashParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject gotWeaponSwordCaliburParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gotWeaponSwordCaliburParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gotWeaponSwordCaliburParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject noobLockUpgradeParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noobLockUpgradeParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noobLockUpgradeParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject portalCrypticParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_portalCrypticParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_portalCrypticParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject jetRaceGroupPortalParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceGroupPortalParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceGroupPortalParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject bestSetWinnerParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetWinnerParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetWinnerParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject bestSetClaimTrophyParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetClaimTrophyParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bestSetClaimTrophyParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject weaponSwordInfernoParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponSwordInfernoParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponSwordInfernoParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject weaponMaceFrostGiantsParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponMaceFrostGiantsParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_weaponMaceFrostGiantsParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsOneWingParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsOneWingParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsOneWingParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsSinisterMothParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsSinisterMothParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsSinisterMothParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsKitsuneTailParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsKitsuneTailParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsKitsuneTailParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsWaterParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsWaterParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsWaterParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wingsPhoenixParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsPhoenixParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wingsPhoenixParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject cardPackOpenUncommonParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenUncommonParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenUncommonParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject cardPackOpenRareParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenRareParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenRareParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject cardPackOpenUltraRareParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenUltraRareParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenUltraRareParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject cardPackOpenLegendaryParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenLegendaryParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenLegendaryParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject cardPackOpenGoldParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenGoldParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenGoldParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject cardPackOpenBurstParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenBurstParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackOpenBurstParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject cardPackBackgroundParticlePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackBackgroundParticlePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPackBackgroundParticlePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wiringDisconnectParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringDisconnectParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringDisconnectParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 wiringDisconnectParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringDisconnectParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wiringDisconnectParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject soapBubbleMachineParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 soapBubbleMachineParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject soapBubbleMachineFrogParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineFrogParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineFrogParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 soapBubbleMachineFrogParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineFrogParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineFrogParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject soapBubbleMachineSunParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineSunParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineSunParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 soapBubbleMachineSunParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineSunParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_soapBubbleMachineSunParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject jetRaceCollectableParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetRaceCollectableParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject jetRaceCollectableEasterParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableEasterParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableEasterParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetRaceCollectableEasterParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableEasterParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableEasterParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject jetRaceCollectableHalloweenParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableHalloweenParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableHalloweenParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetRaceCollectableHalloweenParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableHalloweenParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableHalloweenParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject jetRaceCollectableXmasParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableXmasParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableXmasParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetRaceCollectableXmasParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableXmasParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableXmasParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject jetRaceCollectableCard160ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableCard160ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableCard160ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetRaceCollectableCard160ParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableCard160ParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableCard160ParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject jetRaceCollectableCard160GoldParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableCard160GoldParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableCard160GoldParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 jetRaceCollectableCard160GoldParticleSystemOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableCard160GoldParticleSystemOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCollectableCard160GoldParticleSystemOffset)) = vector;
		}
	}

	public unsafe GameObject badBowelsEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_badBowelsEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_badBowelsEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 badBowelsEffectLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_badBowelsEffectLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_badBowelsEffectLocalOffset)) = vector;
		}
	}

	public unsafe Vector3 potOfGemsEffectOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potOfGemsEffectOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potOfGemsEffectOffset)) = vector;
		}
	}

	public unsafe Vector3 breakableItemQuestSummerEffectOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakableItemQuestSummerEffectOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakableItemQuestSummerEffectOffset)) = vector;
		}
	}

	public unsafe Vector3 spawnButterflyEffectOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnButterflyEffectOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnButterflyEffectOffset)) = vector;
		}
	}

	public unsafe Vector3 spawnRiftPortalEffectOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnRiftPortalEffectOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spawnRiftPortalEffectOffset)) = vector;
		}
	}

	public unsafe Vector3 destroyButterflyEffectOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyButterflyEffectOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyButterflyEffectOffset)) = vector;
		}
	}

	public unsafe Vector3 destroyPinataEffectOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyPinataEffectOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyPinataEffectOffset)) = vector;
		}
	}

	public unsafe Vector3 destroyRiftPortalEffectOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyRiftPortalEffectOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_destroyRiftPortalEffectOffset)) = vector;
		}
	}

	public unsafe Il2CppReferenceArray<Transform> treeLeafsTransfroms
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsTransfroms);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Transform>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsTransfroms)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector3 treeLeafsLocalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsLocalPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsLocalPosition)) = vector;
		}
	}

	public unsafe int treeLeafsAnimationIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsAnimationIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsAnimationIndex)) = num;
		}
	}

	public unsafe int treeLeafsAnimationCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsAnimationCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsAnimationCurrentIndex)) = num;
		}
	}

	public unsafe int treeLeafsAnimationMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsAnimationMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeLeafsAnimationMaxCount)) = num;
		}
	}

	public unsafe bool increaseTreeLeafsAnimationIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_increaseTreeLeafsAnimationIndex);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_increaseTreeLeafsAnimationIndex)) = flag;
		}
	}

	public unsafe Il2CppReferenceArray<TradeVisualization> tradeVisualizations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TradeVisualization>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int tradeVisualizationsCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizationsCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizationsCurrentIndex)) = num;
		}
	}

	public unsafe int tradeVisualizationsMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizationsMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizationsMaxCount)) = num;
		}
	}

	public unsafe float cooldownToDoSummonEffectAppear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownToDoSummonEffectAppear);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownToDoSummonEffectAppear)) = num;
		}
	}

	public unsafe float lastTimeSummonEffectAppear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTimeSummonEffectAppear);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastTimeSummonEffectAppear)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<HideCollectableEffect> collectableEffects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectableEffects);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HideCollectableEffect>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectableEffects)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int collectableEffectsCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectableEffectsCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectableEffectsCurrentIndex)) = num;
		}
	}

	public unsafe int collectableEffectsMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectableEffectsMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectableEffectsMaxCount)) = num;
		}
	}

	public unsafe GameObject wishingWellPrize1ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize1ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize1ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 wishingWellPrize1Offset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize1Offset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize1Offset)) = vector;
		}
	}

	public unsafe GameObject wishingWellPrize2ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize2ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize2ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 wishingWellPrize2Offset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize2Offset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize2Offset)) = vector;
		}
	}

	public unsafe GameObject wishingWellPrize3ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize3ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize3ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 wishingWellPrize3Offset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize3Offset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize3Offset)) = vector;
		}
	}

	public unsafe GameObject wishingWellPrize4ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize4ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize4ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 wishingWellPrize4Offset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize4Offset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize4Offset)) = vector;
		}
	}

	public unsafe GameObject wishingWellPrize5ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize5ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize5ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 wishingWellPrize5Offset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize5Offset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize5Offset)) = vector;
		}
	}

	public unsafe GameObject wishingWellPrize6ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize6ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize6ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 wishingWellPrize6Offset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize6Offset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize6Offset)) = vector;
		}
	}

	public unsafe GameObject wishingWellPrize7ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize7ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize7ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 wishingWellPrize7Offset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize7Offset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wishingWellPrize7Offset)) = vector;
		}
	}

	public unsafe GameObject coinFlyEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_coinFlyEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_coinFlyEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject gemBurstParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gemBurstParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gemBurstParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 adTVGemBurstOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adTVGemBurstOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adTVGemBurstOffset)) = vector;
		}
	}

	public unsafe GameObject thrownMessagePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_thrownMessagePrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_thrownMessagePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionHealingEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionHealingEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionHealingEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionDamageBlocksEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionDamageBlocksEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionDamageBlocksEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionDamageBlocksElixirOfFlameEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionDamageBlocksElixirOfFlameEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionDamageBlocksElixirOfFlameEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionDamageFightingEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionDamageFightingEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionDamageFightingEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionDamageFightingNetherMiniboss1EffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionDamageFightingNetherMiniboss1EffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionDamageFightingNetherMiniboss1EffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionWarpToExitEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionWarpToExitEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionWarpToExitEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionWarpToKeyEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionWarpToKeyEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionWarpToKeyEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionSpeechBubbleElfEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionSpeechBubbleElfEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionSpeechBubbleElfEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionSpeechBubbleOrcEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionSpeechBubbleOrcEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionSpeechBubbleOrcEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionSpeechBubbleCrescentTongueEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionSpeechBubbleCrescentTongueEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionSpeechBubbleCrescentTongueEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionSpeechBubbleChristmasEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionSpeechBubbleChristmasEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionSpeechBubbleChristmasEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionCureLycanthropyEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionCureLycanthropyEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionCureLycanthropyEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject usePotionHealingExtraEffectPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionHealingExtraEffectPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_usePotionHealingExtraEffectPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject potionDamageBlocksEffectOnPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageBlocksEffectOnPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageBlocksEffectOnPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 potionDamageBlocksEffectOnLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageBlocksEffectOnLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageBlocksEffectOnLocalOffset)) = vector;
		}
	}

	public unsafe GameObject potionDamageBlocksElixirOfFlameEffectOnPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageBlocksElixirOfFlameEffectOnPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageBlocksElixirOfFlameEffectOnPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 potionDamageBlocksElixirOfFlameEffectOnLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageBlocksElixirOfFlameEffectOnLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageBlocksElixirOfFlameEffectOnLocalOffset)) = vector;
		}
	}

	public unsafe GameObject potionDamageFightingEffectOnPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageFightingEffectOnPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageFightingEffectOnPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 potionDamageFightingEffectOnLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageFightingEffectOnLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageFightingEffectOnLocalOffset)) = vector;
		}
	}

	public unsafe GameObject potionDamageFightingNetherMiniboss1EffectOnPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageFightingNetherMiniboss1EffectOnPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageFightingNetherMiniboss1EffectOnPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 potionDamageFightingNetherMiniboss1EffectOnLocalOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageFightingNetherMiniboss1EffectOnLocalOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potionDamageFightingNetherMiniboss1EffectOnLocalOffset)) = vector;
		}
	}

	public unsafe GameObject playerActivatedJetRaceAwardGateParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerActivatedJetRaceAwardGateParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateParticleCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleCurrentIndex)) = num;
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateParticleMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleMaxCount)) = num;
		}
	}

	public unsafe GameObject playerActivatedJetRaceAwardGateEasterParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerActivatedJetRaceAwardGateEasterParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateEasterParticleCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleCurrentIndex)) = num;
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateEasterParticleMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleMaxCount)) = num;
		}
	}

	public unsafe GameObject playerActivatedJetRaceAwardGateHalloweenParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerActivatedJetRaceAwardGateHalloweenParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateHalloweenParticleCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleCurrentIndex)) = num;
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateHalloweenParticleMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleMaxCount)) = num;
		}
	}

	public unsafe GameObject playerActivatedJetRaceAwardGateXmasParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerActivatedJetRaceAwardGateXmasParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateXmasParticleCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleCurrentIndex)) = num;
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateXmasParticleMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleMaxCount)) = num;
		}
	}

	public unsafe GameObject playerActivatedJetRaceAwardGateCard160ParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerActivatedJetRaceAwardGateCard160ParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateCard160ParticleCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleCurrentIndex)) = num;
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateCard160ParticleMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleMaxCount)) = num;
		}
	}

	public unsafe GameObject playerActivatedJetRaceAwardGateCard160GoldParticleSystemPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleSystemPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleSystemPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerActivatedJetRaceAwardGateCard160GoldParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateCard160GoldParticleCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleCurrentIndex)) = num;
		}
	}

	public unsafe int playerActivatedJetRaceAwardGateCard160GoldParticleMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleMaxCount)) = num;
		}
	}

	public unsafe GameObject fireworksSmall1Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksSmall1Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksSmall1Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksSmall2Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksSmall2Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksSmall2Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksSmall3Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksSmall3Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksSmall3Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksSmall4Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksSmall4Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksSmall4Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksMedium1Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksMedium1Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksMedium1Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksMedium2Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksMedium2Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksMedium2Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksMedium3Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksMedium3Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksMedium3Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksLarge1Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLarge1Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLarge1Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksLarge2Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLarge2Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksLarge2Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksHuge1Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksHuge1Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksHuge1Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject fireworksHuge2Prefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksHuge2Prefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireworksHuge2Prefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> clanTotemLevelParticles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelParticles);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelParticles)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> clanTotemLevelParticleOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelParticleOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelParticleOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe GameObject clanTotemLevelUpParticle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelUpParticle);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelUpParticle)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector2 clanTotemLevelUpParticleOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelUpParticleOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelUpParticleOffset)) = vector;
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> petQuestionMarkParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petQuestionMarkParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petQuestionMarkParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Transform> petQuestionMarkTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petQuestionMarkTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Transform>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petQuestionMarkTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int petQuestionMarkCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petQuestionMarkCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petQuestionMarkCurrentIndex)) = num;
		}
	}

	public unsafe int petQuestionMarkMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petQuestionMarkMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petQuestionMarkMaxCount)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> petCleanParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Transform> petCleanTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Transform>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int petCleanCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanCurrentIndex)) = num;
		}
	}

	public unsafe int petCleanMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petCleanMaxCount)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> petHeartParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHeartParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHeartParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Transform> petHeartTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHeartTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Transform>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHeartTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int petHeartCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHeartCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHeartCurrentIndex)) = num;
		}
	}

	public unsafe int petHeartMaxCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHeartMaxCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHeartMaxCount)) = num;
		}
	}

	static ParticleManager()
	{
		Il2CppClassPointerStore<ParticleManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ParticleManager");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr);
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_changeBackgroundParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "changeBackgroundParticlePrefab");
		NativeFieldInfoPtr_changeWeatherParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "changeWeatherParticlePrefab");
		NativeFieldInfoPtr_changeLightingParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "changeLightingParticlePrefab");
		NativeFieldInfoPtr_changePlayerCostumeParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "changePlayerCostumeParticlePrefab");
		NativeFieldInfoPtr_diceFlashParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "diceFlashParticlePrefab");
		NativeFieldInfoPtr_collectItemEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "collectItemEffectPrefab");
		NativeFieldInfoPtr_levelUpStarsPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "levelUpStarsPrefab");
		NativeFieldInfoPtr_levelUpFlyEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "levelUpFlyEffectPrefab");
		NativeFieldInfoPtr_treeLeafsPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "treeLeafsPrefab");
		NativeFieldInfoPtr_tradeVisualizationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "tradeVisualizationPrefab");
		NativeFieldInfoPtr_claimPrize1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "claimPrize1");
		NativeFieldInfoPtr_claimPrize2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "claimPrize2");
		NativeFieldInfoPtr_claimPrizeGem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "claimPrizeGem");
		NativeFieldInfoPtr_achiementStar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "achiementStar");
		NativeFieldInfoPtr_claimReplicatorItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "claimReplicatorItem");
		NativeFieldInfoPtr_roulettePrize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "roulettePrize");
		NativeFieldInfoPtr_jetRaceChestPrize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceChestPrize");
		NativeFieldInfoPtr_blueprintTransformEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "blueprintTransformEffect");
		NativeFieldInfoPtr_potOfGemsEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potOfGemsEffectPrefab");
		NativeFieldInfoPtr_breakableItemQuestSummerEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "breakableItemQuestSummerEffectPrefab");
		NativeFieldInfoPtr_itemPackLegendaryPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "itemPackLegendaryPrefab");
		NativeFieldInfoPtr_explosionParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "explosionParticleSystemPrefab");
		NativeFieldInfoPtr_playerDyingExplosionParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerDyingExplosionParticleSystemPrefab");
		NativeFieldInfoPtr_playerDyingFlyingMountExplosionParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerDyingFlyingMountExplosionParticleSystemPrefab");
		NativeFieldInfoPtr_playerSpecialDyingFrozenParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerSpecialDyingFrozenParticleSystemPrefab");
		NativeFieldInfoPtr_playerSpecialDyingBurnedParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerSpecialDyingBurnedParticleSystemPrefab");
		NativeFieldInfoPtr_capeFrostParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeFrostParticleSystemPrefab");
		NativeFieldInfoPtr_capeLeprechaunParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeLeprechaunParticleSystemPrefab");
		NativeFieldInfoPtr_capeDarkParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeDarkParticleSystemPrefab");
		NativeFieldInfoPtr_capeMidnightWalkerParachuteParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeMidnightWalkerParachuteParticleSystemPrefab");
		NativeFieldInfoPtr_capeLoveParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeLoveParticleSystemPrefab");
		NativeFieldInfoPtr_capeSuperHeroPurpleParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeSuperHeroPurpleParticleSystemPrefab");
		NativeFieldInfoPtr_capeSuperHeroBlackParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeSuperHeroBlackParticleSystemPrefab");
		NativeFieldInfoPtr_capePurpleHeroGlideParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capePurpleHeroGlideParticleSystemPrefab");
		NativeFieldInfoPtr_capePoseidonParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capePoseidonParticleSystemPrefab");
		NativeFieldInfoPtr_capeThousandDaysParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeThousandDaysParticleSystemPrefab");
		NativeFieldInfoPtr_shirtBirdTribeParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "shirtBirdTribeParticleSystemPrefab");
		NativeFieldInfoPtr_capeAchievement120ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeAchievement120ParticleSystemPrefab");
		NativeFieldInfoPtr_capeNecromancerParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeNecromancerParticleSystemPrefab");
		NativeFieldInfoPtr_capeUndeadParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeUndeadParticleSystemPrefab");
		NativeFieldInfoPtr_capeDoggoParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "capeDoggoParticleSystemPrefab");
		NativeFieldInfoPtr_tailPeafowlParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "tailPeafowlParticleSystemPrefab");
		NativeFieldInfoPtr_necklaceGlimmerParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "necklaceGlimmerParticleSystemPrefab");
		NativeFieldInfoPtr_necklaceFrostParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "necklaceFrostParticleSystemPrefab");
		NativeFieldInfoPtr_necklaceSpectralParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "necklaceSpectralParticleSystemPrefab");
		NativeFieldInfoPtr_necklaceRainbowParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "necklaceRainbowParticleSystemPrefab");
		NativeFieldInfoPtr_neckAmuletBirdTribeShamanParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "neckAmuletBirdTribeShamanParticleSystemPrefab");
		NativeFieldInfoPtr_necklaceGlimmerLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "necklaceGlimmerLocalOffset");
		NativeFieldInfoPtr_necklaceFrostLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "necklaceFrostLocalOffset");
		NativeFieldInfoPtr_necklaceSpectralLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "necklaceSpectralLocalOffset");
		NativeFieldInfoPtr_necklaceRainbowLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "necklaceRainbowLocalOffset");
		NativeFieldInfoPtr_neckAmuletBirdTribeShamanLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "neckAmuletBirdTribeShamanLocalOffset");
		NativeFieldInfoPtr_contactLensesFrostParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "contactLensesFrostParticleSystemPrefab");
		NativeFieldInfoPtr_contactLensesFrostLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "contactLensesFrostLocalOffset");
		NativeFieldInfoPtr_familiarPhoenix1AParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "familiarPhoenix1AParticleSystemPrefab");
		NativeFieldInfoPtr_familiarPhoenix1ALocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "familiarPhoenix1ALocalOffset");
		NativeFieldInfoPtr_playerPoisonedParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerPoisonedParticleSystemPrefab");
		NativeFieldInfoPtr_playerPoisonedLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerPoisonedLocalOffset");
		NativeFieldInfoPtr_jetPackPlasmaParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackPlasmaParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackPlasmaRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackPlasmaRightLocalOffset");
		NativeFieldInfoPtr_jetPackSodaParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackSodaParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackSodaRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackSodaRightLocalOffset");
		NativeFieldInfoPtr_jetPackDarkParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackDarkParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackDarkRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackDarkRightLocalOffset");
		NativeFieldInfoPtr_jetPackSnowParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackSnowParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackSnowRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackSnowRightLocalOffset");
		NativeFieldInfoPtr_jetPackSpectralParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackSpectralParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackSpectralRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackSpectralRightLocalOffset");
		NativeFieldInfoPtr_suitSuperheroHulkBlueParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkBlueParticleSystemPrefab");
		NativeFieldInfoPtr_suitSuperheroHulkBlueRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkBlueRightLocalOffset");
		NativeFieldInfoPtr_suitSuperheroHulkRedParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkRedParticleSystemPrefab");
		NativeFieldInfoPtr_suitSuperheroHulkRedRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkRedRightLocalOffset");
		NativeFieldInfoPtr_suitSuperheroHulkGreenParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkGreenParticleSystemPrefab");
		NativeFieldInfoPtr_suitSuperheroHulkGreenRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkGreenRightLocalOffset");
		NativeFieldInfoPtr_suitSuperheroHulkBlackParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkBlackParticleSystemPrefab");
		NativeFieldInfoPtr_suitSuperheroHulkBlackRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkBlackRightLocalOffset");
		NativeFieldInfoPtr_suitSuperheroHulkPinkParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkPinkParticleSystemPrefab");
		NativeFieldInfoPtr_suitSuperheroHulkPinkRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkPinkRightLocalOffset");
		NativeFieldInfoPtr_suitSuperheroHulkYellowParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkYellowParticleSystemPrefab");
		NativeFieldInfoPtr_suitSuperheroHulkYellowRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkYellowRightLocalOffset");
		NativeFieldInfoPtr_suitSuperheroHulkWhiteParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkWhiteParticleSystemPrefab");
		NativeFieldInfoPtr_suitSuperheroHulkWhiteRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "suitSuperheroHulkWhiteRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingJetRedParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingJetRedParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingJetRedRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingJetRedRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingUfoBasicParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingUfoBasicParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingUfoBasicRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingUfoBasicRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingRocketSkullParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingRocketSkullParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingRocketSkullRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingRocketSkullRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingPropellerWoodenParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingPropellerWoodenParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingPropellerWoodenRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingPropellerWoodenRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingBathtubParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingBathtubParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingBathtubRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingBathtubRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingRocketBombParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingRocketBombParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingRocketBombRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingRocketBombRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingEasterEggParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingEasterEggParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingEasterEggRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingEasterEggRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingHotRodParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingHotRodParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingHotRodRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingHotRodRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingPropellerYellowParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingPropellerYellowParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingPropellerYellowRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingPropellerYellowRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingPropellerFighterParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingPropellerFighterParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingPropellerFighterRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingPropellerFighterRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingPropellerBlueParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingPropellerBlueParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingPropellerBlueRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingPropellerBlueRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingStarFighterParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingStarFighterParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingStarFighterRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingStarFighterRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingJetBlueParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingJetBlueParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingJetBlueRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingJetBlueRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingRocketSpaceParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingRocketSpaceParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingRocketSpaceRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingRocketSpaceRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingSantaSledgeParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingSantaSledgeParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingSantaSledgeRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingSantaSledgeRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingTurboSledgeParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingTurboSledgeParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingTurboSledgeRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingTurboSledgeRightLocalOffset");
		NativeFieldInfoPtr_mountFlyingJetSpaceWarriorParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingJetSpaceWarriorParticleSystemPrefab");
		NativeFieldInfoPtr_mountFlyingJetSpaceWarriorRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "mountFlyingJetSpaceWarriorRightLocalOffset");
		NativeFieldInfoPtr_jetPackLongJumpParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackLongJumpRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpRightLocalOffset");
		NativeFieldInfoPtr_jetPackLongJumpAchievementParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpAchievementParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackLongJumpAchievementRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpAchievementRightLocalOffset");
		NativeFieldInfoPtr_jetPackLongJumpPumpkinParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpPumpkinParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackLongJumpPumpkinRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpPumpkinRightLocalOffset");
		NativeFieldInfoPtr_jetPackLongJumpRetributorParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpRetributorParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackLongJumpRetributorRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpRetributorRightLocalOffset");
		NativeFieldInfoPtr_jetPackLongJumpAncientGolemParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpAncientGolemParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackLongJumpAncientGolemRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpAncientGolemRightLocalOffset");
		NativeFieldInfoPtr_jetPackLongJumpHelpingHandsParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpHelpingHandsParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackLongJumpHelpingHandsRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpHelpingHandsRightLocalOffset");
		NativeFieldInfoPtr_jetPackLongJumpExplosiveParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpExplosiveParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackLongJumpExplosiveRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpExplosiveRightLocalOffset");
		NativeFieldInfoPtr_jetPackLongJumpDimensionArmsParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpDimensionArmsParticleSystemPrefab");
		NativeFieldInfoPtr_jetPackLongJumpDimensionArmsRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetPackLongJumpDimensionArmsRightLocalOffset");
		NativeFieldInfoPtr_weaponDualNetherBladesParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "weaponDualNetherBladesParticleSystemPrefab");
		NativeFieldInfoPtr_weaponDualNetherBladesRightLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "weaponDualNetherBladesRightLocalOffset");
		NativeFieldInfoPtr_summonEffectAppearPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "summonEffectAppearPrefab");
		NativeFieldInfoPtr_summonEffectDisappearPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "summonEffectDisappearPrefab");
		NativeFieldInfoPtr_entrancePortalEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "entrancePortalEffectPrefab");
		NativeFieldInfoPtr_wingsSongoParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsSongoParticleSystemPrefab");
		NativeFieldInfoPtr_wingsMechanicalGoldenParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsMechanicalGoldenParticleSystemPrefab");
		NativeFieldInfoPtr_wingsSpectralParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsSpectralParticleSystemPrefab");
		NativeFieldInfoPtr_wingsValkyriaParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsValkyriaParticleSystemPrefab");
		NativeFieldInfoPtr_wingsGoldNBlackParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsGoldNBlackParticleSystemPrefab");
		NativeFieldInfoPtr_wingsFlamingParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsFlamingParticleSystemPrefab");
		NativeFieldInfoPtr_wingsGhostParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsGhostParticleSystemPrefab");
		NativeFieldInfoPtr_wingsDarkIfritParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsDarkIfritParticleSystemPrefab");
		NativeFieldInfoPtr_wingsScorcherParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsScorcherParticleSystemPrefab");
		NativeFieldInfoPtr_wingsNightmareParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsNightmareParticleSystemPrefab");
		NativeFieldInfoPtr_wingsIceBladeParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsIceBladeParticleSystemPrefab");
		NativeFieldInfoPtr_useScrollParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "useScrollParticlePrefab");
		NativeFieldInfoPtr_spawnButterflyEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "spawnButterflyEffectPrefab");
		NativeFieldInfoPtr_destroyButterflyEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "destroyButterflyEffectPrefab");
		NativeFieldInfoPtr_questNPCButterflyParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "questNPCButterflyParticleSystemPrefab");
		NativeFieldInfoPtr_netherGroupPortalParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "netherGroupPortalParticleSystemPrefab");
		NativeFieldInfoPtr_riftPortalParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "riftPortalParticleSystemPrefab");
		NativeFieldInfoPtr_destroyPinataEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "destroyPinataEffectPrefab");
		NativeFieldInfoPtr_spawnRiftPortalEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "spawnRiftPortalEffectPrefab");
		NativeFieldInfoPtr_destroyRiftPortalEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "destroyRiftPortalEffectPrefab");
		NativeFieldInfoPtr_labExitPortalParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "labExitPortalParticleSystemPrefab");
		NativeFieldInfoPtr_bluePortalParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "bluePortalParticleSystemPrefab");
		NativeFieldInfoPtr_labBossDyingSmallParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "labBossDyingSmallParticleSystemPrefab");
		NativeFieldInfoPtr_labBossDyingLargeParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "labBossDyingLargeParticleSystemPrefab");
		NativeFieldInfoPtr_labBossCrashParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "labBossCrashParticleSystemPrefab");
		NativeFieldInfoPtr_gotWeaponSwordCaliburParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "gotWeaponSwordCaliburParticleSystemPrefab");
		NativeFieldInfoPtr_noobLockUpgradeParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "noobLockUpgradeParticleSystemPrefab");
		NativeFieldInfoPtr_portalCrypticParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "portalCrypticParticleSystemPrefab");
		NativeFieldInfoPtr_jetRaceGroupPortalParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceGroupPortalParticleSystemPrefab");
		NativeFieldInfoPtr_bestSetWinnerParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "bestSetWinnerParticlePrefab");
		NativeFieldInfoPtr_bestSetClaimTrophyParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "bestSetClaimTrophyParticlePrefab");
		NativeFieldInfoPtr_weaponSwordInfernoParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "weaponSwordInfernoParticleSystemPrefab");
		NativeFieldInfoPtr_weaponMaceFrostGiantsParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "weaponMaceFrostGiantsParticleSystemPrefab");
		NativeFieldInfoPtr_wingsOneWingParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsOneWingParticleSystemPrefab");
		NativeFieldInfoPtr_wingsSinisterMothParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsSinisterMothParticleSystemPrefab");
		NativeFieldInfoPtr_wingsKitsuneTailParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsKitsuneTailParticleSystemPrefab");
		NativeFieldInfoPtr_wingsWaterParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsWaterParticleSystemPrefab");
		NativeFieldInfoPtr_wingsPhoenixParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wingsPhoenixParticleSystemPrefab");
		NativeFieldInfoPtr_cardPackOpenUncommonParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "cardPackOpenUncommonParticlePrefab");
		NativeFieldInfoPtr_cardPackOpenRareParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "cardPackOpenRareParticlePrefab");
		NativeFieldInfoPtr_cardPackOpenUltraRareParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "cardPackOpenUltraRareParticlePrefab");
		NativeFieldInfoPtr_cardPackOpenLegendaryParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "cardPackOpenLegendaryParticlePrefab");
		NativeFieldInfoPtr_cardPackOpenGoldParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "cardPackOpenGoldParticlePrefab");
		NativeFieldInfoPtr_cardPackOpenBurstParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "cardPackOpenBurstParticlePrefab");
		NativeFieldInfoPtr_cardPackBackgroundParticlePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "cardPackBackgroundParticlePrefab");
		NativeFieldInfoPtr_wiringDisconnectParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wiringDisconnectParticleSystemPrefab");
		NativeFieldInfoPtr_wiringDisconnectParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wiringDisconnectParticleSystemOffset");
		NativeFieldInfoPtr_soapBubbleMachineParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "soapBubbleMachineParticleSystemPrefab");
		NativeFieldInfoPtr_soapBubbleMachineParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "soapBubbleMachineParticleSystemOffset");
		NativeFieldInfoPtr_soapBubbleMachineFrogParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "soapBubbleMachineFrogParticleSystemPrefab");
		NativeFieldInfoPtr_soapBubbleMachineFrogParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "soapBubbleMachineFrogParticleSystemOffset");
		NativeFieldInfoPtr_soapBubbleMachineSunParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "soapBubbleMachineSunParticleSystemPrefab");
		NativeFieldInfoPtr_soapBubbleMachineSunParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "soapBubbleMachineSunParticleSystemOffset");
		NativeFieldInfoPtr_jetRaceCollectableParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableParticleSystemPrefab");
		NativeFieldInfoPtr_jetRaceCollectableParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableParticleSystemOffset");
		NativeFieldInfoPtr_jetRaceCollectableEasterParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableEasterParticleSystemPrefab");
		NativeFieldInfoPtr_jetRaceCollectableEasterParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableEasterParticleSystemOffset");
		NativeFieldInfoPtr_jetRaceCollectableHalloweenParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableHalloweenParticleSystemPrefab");
		NativeFieldInfoPtr_jetRaceCollectableHalloweenParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableHalloweenParticleSystemOffset");
		NativeFieldInfoPtr_jetRaceCollectableXmasParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableXmasParticleSystemPrefab");
		NativeFieldInfoPtr_jetRaceCollectableXmasParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableXmasParticleSystemOffset");
		NativeFieldInfoPtr_jetRaceCollectableCard160ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableCard160ParticleSystemPrefab");
		NativeFieldInfoPtr_jetRaceCollectableCard160ParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableCard160ParticleSystemOffset");
		NativeFieldInfoPtr_jetRaceCollectableCard160GoldParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableCard160GoldParticleSystemPrefab");
		NativeFieldInfoPtr_jetRaceCollectableCard160GoldParticleSystemOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "jetRaceCollectableCard160GoldParticleSystemOffset");
		NativeFieldInfoPtr_badBowelsEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "badBowelsEffectPrefab");
		NativeFieldInfoPtr_badBowelsEffectLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "badBowelsEffectLocalOffset");
		NativeFieldInfoPtr_potOfGemsEffectOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potOfGemsEffectOffset");
		NativeFieldInfoPtr_breakableItemQuestSummerEffectOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "breakableItemQuestSummerEffectOffset");
		NativeFieldInfoPtr_spawnButterflyEffectOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "spawnButterflyEffectOffset");
		NativeFieldInfoPtr_spawnRiftPortalEffectOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "spawnRiftPortalEffectOffset");
		NativeFieldInfoPtr_destroyButterflyEffectOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "destroyButterflyEffectOffset");
		NativeFieldInfoPtr_destroyPinataEffectOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "destroyPinataEffectOffset");
		NativeFieldInfoPtr_destroyRiftPortalEffectOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "destroyRiftPortalEffectOffset");
		NativeFieldInfoPtr_treeLeafsTransfroms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "treeLeafsTransfroms");
		NativeFieldInfoPtr_treeLeafsLocalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "treeLeafsLocalPosition");
		NativeFieldInfoPtr_treeLeafsAnimationIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "treeLeafsAnimationIndex");
		NativeFieldInfoPtr_treeLeafsAnimationCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "treeLeafsAnimationCurrentIndex");
		NativeFieldInfoPtr_treeLeafsAnimationMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "treeLeafsAnimationMaxCount");
		NativeFieldInfoPtr_increaseTreeLeafsAnimationIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "increaseTreeLeafsAnimationIndex");
		NativeFieldInfoPtr_tradeVisualizations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "tradeVisualizations");
		NativeFieldInfoPtr_tradeVisualizationsCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "tradeVisualizationsCurrentIndex");
		NativeFieldInfoPtr_tradeVisualizationsMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "tradeVisualizationsMaxCount");
		NativeFieldInfoPtr_cooldownToDoSummonEffectAppear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "cooldownToDoSummonEffectAppear");
		NativeFieldInfoPtr_lastTimeSummonEffectAppear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "lastTimeSummonEffectAppear");
		NativeFieldInfoPtr_collectableEffects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "collectableEffects");
		NativeFieldInfoPtr_collectableEffectsCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "collectableEffectsCurrentIndex");
		NativeFieldInfoPtr_collectableEffectsMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "collectableEffectsMaxCount");
		NativeFieldInfoPtr_wishingWellPrize1ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize1ParticleSystemPrefab");
		NativeFieldInfoPtr_wishingWellPrize1Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize1Offset");
		NativeFieldInfoPtr_wishingWellPrize2ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize2ParticleSystemPrefab");
		NativeFieldInfoPtr_wishingWellPrize2Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize2Offset");
		NativeFieldInfoPtr_wishingWellPrize3ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize3ParticleSystemPrefab");
		NativeFieldInfoPtr_wishingWellPrize3Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize3Offset");
		NativeFieldInfoPtr_wishingWellPrize4ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize4ParticleSystemPrefab");
		NativeFieldInfoPtr_wishingWellPrize4Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize4Offset");
		NativeFieldInfoPtr_wishingWellPrize5ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize5ParticleSystemPrefab");
		NativeFieldInfoPtr_wishingWellPrize5Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize5Offset");
		NativeFieldInfoPtr_wishingWellPrize6ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize6ParticleSystemPrefab");
		NativeFieldInfoPtr_wishingWellPrize6Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize6Offset");
		NativeFieldInfoPtr_wishingWellPrize7ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize7ParticleSystemPrefab");
		NativeFieldInfoPtr_wishingWellPrize7Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "wishingWellPrize7Offset");
		NativeFieldInfoPtr_coinFlyEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "coinFlyEffectPrefab");
		NativeFieldInfoPtr_gemBurstParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "gemBurstParticleSystemPrefab");
		NativeFieldInfoPtr_adTVGemBurstOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "adTVGemBurstOffset");
		NativeFieldInfoPtr_thrownMessagePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "thrownMessagePrefab");
		NativeFieldInfoPtr_usePotionHealingEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionHealingEffectPrefab");
		NativeFieldInfoPtr_usePotionDamageBlocksEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionDamageBlocksEffectPrefab");
		NativeFieldInfoPtr_usePotionDamageBlocksElixirOfFlameEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionDamageBlocksElixirOfFlameEffectPrefab");
		NativeFieldInfoPtr_usePotionDamageFightingEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionDamageFightingEffectPrefab");
		NativeFieldInfoPtr_usePotionDamageFightingNetherMiniboss1EffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionDamageFightingNetherMiniboss1EffectPrefab");
		NativeFieldInfoPtr_usePotionWarpToExitEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionWarpToExitEffectPrefab");
		NativeFieldInfoPtr_usePotionWarpToKeyEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionWarpToKeyEffectPrefab");
		NativeFieldInfoPtr_usePotionSpeechBubbleElfEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionSpeechBubbleElfEffectPrefab");
		NativeFieldInfoPtr_usePotionSpeechBubbleOrcEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionSpeechBubbleOrcEffectPrefab");
		NativeFieldInfoPtr_usePotionSpeechBubbleCrescentTongueEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionSpeechBubbleCrescentTongueEffectPrefab");
		NativeFieldInfoPtr_usePotionSpeechBubbleChristmasEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionSpeechBubbleChristmasEffectPrefab");
		NativeFieldInfoPtr_usePotionCureLycanthropyEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionCureLycanthropyEffectPrefab");
		NativeFieldInfoPtr_usePotionHealingExtraEffectPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "usePotionHealingExtraEffectPrefab");
		NativeFieldInfoPtr_potionDamageBlocksEffectOnPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potionDamageBlocksEffectOnPrefab");
		NativeFieldInfoPtr_potionDamageBlocksEffectOnLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potionDamageBlocksEffectOnLocalOffset");
		NativeFieldInfoPtr_potionDamageBlocksElixirOfFlameEffectOnPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potionDamageBlocksElixirOfFlameEffectOnPrefab");
		NativeFieldInfoPtr_potionDamageBlocksElixirOfFlameEffectOnLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potionDamageBlocksElixirOfFlameEffectOnLocalOffset");
		NativeFieldInfoPtr_potionDamageFightingEffectOnPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potionDamageFightingEffectOnPrefab");
		NativeFieldInfoPtr_potionDamageFightingEffectOnLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potionDamageFightingEffectOnLocalOffset");
		NativeFieldInfoPtr_potionDamageFightingNetherMiniboss1EffectOnPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potionDamageFightingNetherMiniboss1EffectOnPrefab");
		NativeFieldInfoPtr_potionDamageFightingNetherMiniboss1EffectOnLocalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "potionDamageFightingNetherMiniboss1EffectOnLocalOffset");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateParticleSystemPrefab");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateParticleSystems");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateParticleCurrentIndex");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateParticleMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateParticleMaxCount");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateEasterParticleSystemPrefab");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateEasterParticleSystems");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateEasterParticleCurrentIndex");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateEasterParticleMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateEasterParticleMaxCount");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateHalloweenParticleSystemPrefab");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateHalloweenParticleSystems");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateHalloweenParticleCurrentIndex");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateHalloweenParticleMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateHalloweenParticleMaxCount");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateXmasParticleSystemPrefab");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateXmasParticleSystems");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateXmasParticleCurrentIndex");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateXmasParticleMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateXmasParticleMaxCount");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateCard160ParticleSystemPrefab");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateCard160ParticleSystems");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateCard160ParticleCurrentIndex");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160ParticleMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateCard160ParticleMaxCount");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleSystemPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateCard160GoldParticleSystemPrefab");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateCard160GoldParticleSystems");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateCard160GoldParticleCurrentIndex");
		NativeFieldInfoPtr_playerActivatedJetRaceAwardGateCard160GoldParticleMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "playerActivatedJetRaceAwardGateCard160GoldParticleMaxCount");
		NativeFieldInfoPtr_fireworksSmall1Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksSmall1Prefab");
		NativeFieldInfoPtr_fireworksSmall2Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksSmall2Prefab");
		NativeFieldInfoPtr_fireworksSmall3Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksSmall3Prefab");
		NativeFieldInfoPtr_fireworksSmall4Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksSmall4Prefab");
		NativeFieldInfoPtr_fireworksMedium1Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksMedium1Prefab");
		NativeFieldInfoPtr_fireworksMedium2Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksMedium2Prefab");
		NativeFieldInfoPtr_fireworksMedium3Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksMedium3Prefab");
		NativeFieldInfoPtr_fireworksLarge1Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksLarge1Prefab");
		NativeFieldInfoPtr_fireworksLarge2Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksLarge2Prefab");
		NativeFieldInfoPtr_fireworksHuge1Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksHuge1Prefab");
		NativeFieldInfoPtr_fireworksHuge2Prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "fireworksHuge2Prefab");
		NativeFieldInfoPtr_clanTotemLevelParticles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "clanTotemLevelParticles");
		NativeFieldInfoPtr_clanTotemLevelParticleOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "clanTotemLevelParticleOffsets");
		NativeFieldInfoPtr_clanTotemLevelUpParticle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "clanTotemLevelUpParticle");
		NativeFieldInfoPtr_clanTotemLevelUpParticleOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "clanTotemLevelUpParticleOffset");
		NativeFieldInfoPtr_petQuestionMarkParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petQuestionMarkParticleSystems");
		NativeFieldInfoPtr_petQuestionMarkTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petQuestionMarkTransform");
		NativeFieldInfoPtr_petQuestionMarkCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petQuestionMarkCurrentIndex");
		NativeFieldInfoPtr_petQuestionMarkMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petQuestionMarkMaxCount");
		NativeFieldInfoPtr_petCleanParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petCleanParticleSystems");
		NativeFieldInfoPtr_petCleanTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petCleanTransform");
		NativeFieldInfoPtr_petCleanCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petCleanCurrentIndex");
		NativeFieldInfoPtr_petCleanMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petCleanMaxCount");
		NativeFieldInfoPtr_petHeartParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petHeartParticleSystems");
		NativeFieldInfoPtr_petHeartTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petHeartTransform");
		NativeFieldInfoPtr_petHeartCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petHeartCurrentIndex");
		NativeFieldInfoPtr_petHeartMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, "petHeartMaxCount");
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677236);
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677237);
		NativeMethodInfoPtr_DoTreeLeafsAnimation_Public_Void_Transform_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677238);
		NativeMethodInfoPtr_DoTradeVisualization_Public_Void_String_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677239);
		NativeMethodInfoPtr_DoClaimPrize1Effect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677240);
		NativeMethodInfoPtr_DoItemPackLegendaryEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677241);
		NativeMethodInfoPtr_DoClaimPrize2Effect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677242);
		NativeMethodInfoPtr_DoClaimPrizeGemEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677243);
		NativeMethodInfoPtr_DoAchievementStarEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677244);
		NativeMethodInfoPtr_DoReplicatorClaimEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677245);
		NativeMethodInfoPtr_DoRoulettePrizeEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677246);
		NativeMethodInfoPtr_DoJetRaceChestPrizeEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677247);
		NativeMethodInfoPtr_DoBlueprintTransformEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677248);
		NativeMethodInfoPtr_DoChangeBackgroundEffect_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677249);
		NativeMethodInfoPtr_DoChangeWeatherEffect_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677250);
		NativeMethodInfoPtr_DoChangeLightingEffect_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677251);
		NativeMethodInfoPtr_DoUseScrollEffect_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677252);
		NativeMethodInfoPtr_DoChangePlayerCostumeEffect_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677253);
		NativeMethodInfoPtr_DoBlockParticleEffect_Public_ParticleSystem_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677254);
		NativeMethodInfoPtr_DoBlockInstantiateEffect_Public_Void_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677255);
		NativeMethodInfoPtr_DoBlockDestroyEffect_Public_Void_BlockType_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677256);
		NativeMethodInfoPtr_DoPlayerDyingExplosionParticleSystem_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677257);
		NativeMethodInfoPtr_DoPlayerDyingFlyingMountExplosionParticleSystem_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677258);
		NativeMethodInfoPtr_DoPlayerSpecialDyingParticleSystem_Public_Void_SpecialDyingType_Vector3_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677259);
		NativeMethodInfoPtr_DoExplosionParticleSystem_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677260);
		NativeMethodInfoPtr_DoOtherPlayerSummonEffectAppear_Public_Void_Vector3_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677261);
		NativeMethodInfoPtr_WaitForSummonEffectAppear_Private_IEnumerator_Single_Vector3_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677262);
		NativeMethodInfoPtr_DoOtherPlayerSummonEffectDisappear_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677263);
		NativeMethodInfoPtr_DoCollectableEffect_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677264);
		NativeMethodInfoPtr_InstantiateSwordInStoneSuccessEffect_Public_Void_Vector2i_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677265);
		NativeMethodInfoPtr_InstantiateNoobLockUpgradeEffect_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677266);
		NativeMethodInfoPtr_InstantiateWiringDisconnectParticle_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677267);
		NativeMethodInfoPtr_InstantiateWishingWellPrize1ParticleEffect_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677268);
		NativeMethodInfoPtr_InstantiateWishingWellPrize2ParticleEffect_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677269);
		NativeMethodInfoPtr_InstantiateWishingWellPrize3ParticleEffect_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677270);
		NativeMethodInfoPtr_InstantiateWishingWellPrize4ParticleEffect_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677271);
		NativeMethodInfoPtr_InstantiateWishingWellPrize5ParticleEffect_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677272);
		NativeMethodInfoPtr_InstantiateWishingWellPrize6ParticleEffect_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677273);
		NativeMethodInfoPtr_InstantiateWishingWellPrize7ParticleEffect_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677274);
		NativeMethodInfoPtr_DoCoinFlyEffect_Public_Void_Vector3_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677275);
		NativeMethodInfoPtr_InstantiateADTVGemBurstParticleEffect_Public_Void_Vector2i_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677276);
		NativeMethodInfoPtr_DoThrownMessage_Public_Void_Vector3_Vector2i_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677277);
		NativeMethodInfoPtr_DoUsePotionEffect_Public_Void_BlockType_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677278);
		NativeMethodInfoPtr_DoUsePotionExtraEffect_Public_Void_BlockType_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677279);
		NativeMethodInfoPtr_InstantiateUsePotionEffect_Private_GameObject_BlockType_GameObject_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677280);
		NativeMethodInfoPtr_DoJetRaceAwardGateActivationParticle_Public_Void_Vector2i_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677281);
		NativeMethodInfoPtr_DoJetRaceAwardGateActivationParticle_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677282);
		NativeMethodInfoPtr_DoJetRaceAwardGateEasterActivationParticle_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677283);
		NativeMethodInfoPtr_DoJetRaceAwardGateHalloweenActivationParticle_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677284);
		NativeMethodInfoPtr_DoJetRaceAwardGateXmasActivationParticle_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677285);
		NativeMethodInfoPtr_DoJetRaceAwardGateCard160ActivationParticle_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677286);
		NativeMethodInfoPtr_DoJetRaceAwardGateCard160GoldActivationParticle_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677287);
		NativeMethodInfoPtr_CanDoFireworks_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677288);
		NativeMethodInfoPtr_DoFireworks_Public_Void_BlockType_Player_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677289);
		NativeMethodInfoPtr_InstantiateFireworks_Private_Void_BlockType_GameObject_Player_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677290);
		NativeMethodInfoPtr_DoPetQuestionMarkParticle_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677291);
		NativeMethodInfoPtr_InstantiatePetQuestionMarkParticles_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677292);
		NativeMethodInfoPtr_InstantiatePetQuestionMarkParticle_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677293);
		NativeMethodInfoPtr_DoPetCleanParticle_Public_Void_Transform_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677294);
		NativeMethodInfoPtr_InstantiatePetCleanParticles_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677295);
		NativeMethodInfoPtr_InstantiatePetCleanParticle_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677296);
		NativeMethodInfoPtr_GetPetCleanParticleOffset_Private_Vector2_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677297);
		NativeMethodInfoPtr_DoPetHeartParticle_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677298);
		NativeMethodInfoPtr_InstantiatePetHeartParticles_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677299);
		NativeMethodInfoPtr_InstantiatePetHeartParticle_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677300);
		NativeMethodInfoPtr_InstantiatePetSleepParticle_Public_ParticleSystem_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677301);
		NativeMethodInfoPtr_InstantiatePetDirtyParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677302);
		NativeMethodInfoPtr_GetPetDirtyParticleOffset_Private_Vector2_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677303);
		NativeMethodInfoPtr_InstantiatePetFreezeParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677304);
		NativeMethodInfoPtr_InstantiatePetAdventureStartEndParticle_Public_ParticleSystem_Transform_Transform_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677305);
		NativeMethodInfoPtr_InstantiatePetAdventureParticle_Public_ParticleSystem_Transform_Transform_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677306);
		NativeMethodInfoPtr_InstantiatePetCanClaimAdventurePrizeParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677307);
		NativeMethodInfoPtr_InstantiatePetCanLevelUpParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677308);
		NativeMethodInfoPtr_InstantiatePetLevelUpParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677309);
		NativeMethodInfoPtr_DoBestSetWinnerParticleEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677310);
		NativeMethodInfoPtr_DoBestSetClaimTrophyParticleEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677311);
		NativeMethodInfoPtr_DoOpenCardRarityParticleEffect_Public_GameObject_Transform_Vector3_CardRarity_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677312);
		NativeMethodInfoPtr_DoOpenCardPackBurstParticleEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677313);
		NativeMethodInfoPtr_DoStarfallBGParticleEffect_Public_GameObject_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677314);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr, 100677315);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 243497, XrefRangeEnd = 243498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 243507, RefRangeEnd = 243511, XrefRangeStart = 243498, XrefRangeEnd = 243507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 243570, RefRangeEnd = 243572, XrefRangeStart = 243511, XrefRangeEnd = 243570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoTreeLeafsAnimation(Transform parentTransform, int effectIndex, int currentStep)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &effectIndex;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &currentStep;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoTreeLeafsAnimation_Public_Void_Transform_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 243600, RefRangeEnd = 243601, XrefRangeStart = 243572, XrefRangeEnd = 243600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoTradeVisualization(string player1ID, string player2ID, Il2CppStructArray<PlayerData.InventoryKey> player1Items, Il2CppStructArray<PlayerData.InventoryKey> player2Items)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(player1ID);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(player2ID);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)player1Items);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)player2Items);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoTradeVisualization_Public_Void_String_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 243611, RefRangeEnd = 243618, XrefRangeStart = 243601, XrefRangeEnd = 243611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoClaimPrize1Effect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoClaimPrize1Effect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 243618, XrefRangeEnd = 243635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoItemPackLegendaryEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoItemPackLegendaryEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 243645, RefRangeEnd = 243648, XrefRangeStart = 243635, XrefRangeEnd = 243645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoClaimPrize2Effect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoClaimPrize2Effect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 243658, RefRangeEnd = 243662, XrefRangeStart = 243648, XrefRangeEnd = 243658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoClaimPrizeGemEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoClaimPrizeGemEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 243662, XrefRangeEnd = 243672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoAchievementStarEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoAchievementStarEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 243682, RefRangeEnd = 243684, XrefRangeStart = 243672, XrefRangeEnd = 243682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoReplicatorClaimEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoReplicatorClaimEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 243684, XrefRangeEnd = 243694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoRoulettePrizeEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoRoulettePrizeEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 243694, XrefRangeEnd = 243704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoJetRaceChestPrizeEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoJetRaceChestPrizeEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 243714, RefRangeEnd = 243716, XrefRangeStart = 243704, XrefRangeEnd = 243714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoBlueprintTransformEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoBlueprintTransformEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 243749, RefRangeEnd = 243750, XrefRangeStart = 243716, XrefRangeEnd = 243749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoChangeBackgroundEffect(Transform playerTransfrom)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerTransfrom);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoChangeBackgroundEffect_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 243783, RefRangeEnd = 243784, XrefRangeStart = 243750, XrefRangeEnd = 243783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoChangeWeatherEffect(Transform playerTransfrom)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerTransfrom);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoChangeWeatherEffect_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 243817, RefRangeEnd = 243818, XrefRangeStart = 243784, XrefRangeEnd = 243817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoChangeLightingEffect(Transform playerTransfrom)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerTransfrom);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoChangeLightingEffect_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 243851, RefRangeEnd = 243852, XrefRangeStart = 243818, XrefRangeEnd = 243851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoUseScrollEffect(Transform playerTransfrom)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerTransfrom);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoUseScrollEffect_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 243885, RefRangeEnd = 243887, XrefRangeStart = 243852, XrefRangeEnd = 243885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoChangePlayerCostumeEffect(Transform playerTransfrom)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerTransfrom);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoChangePlayerCostumeEffect_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 243887, XrefRangeEnd = 243922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem DoBlockParticleEffect(World.BlockType blockType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoBlockParticleEffect_Public_ParticleSystem_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 243952, RefRangeEnd = 243953, XrefRangeStart = 243922, XrefRangeEnd = 243952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoBlockInstantiateEffect(World.BlockType blockType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoBlockInstantiateEffect_Public_Void_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 243983, RefRangeEnd = 243984, XrefRangeStart = 243953, XrefRangeEnd = 243983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoBlockDestroyEffect(World.BlockType blockType, Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoBlockDestroyEffect_Public_Void_BlockType_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 244002, RefRangeEnd = 244004, XrefRangeStart = 243984, XrefRangeEnd = 244002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoPlayerDyingExplosionParticleSystem(Vector3 position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoPlayerDyingExplosionParticleSystem_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 244022, RefRangeEnd = 244024, XrefRangeStart = 244004, XrefRangeEnd = 244022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoPlayerDyingFlyingMountExplosionParticleSystem(Vector3 position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoPlayerDyingFlyingMountExplosionParticleSystem_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 244072, RefRangeEnd = 244074, XrefRangeStart = 244024, XrefRangeEnd = 244072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoPlayerSpecialDyingParticleSystem(SpecialDyingType specialDyingType, Vector3 position, Transform targetTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&specialDyingType);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoPlayerSpecialDyingParticleSystem_Public_Void_SpecialDyingType_Vector3_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 244098, RefRangeEnd = 244100, XrefRangeStart = 244074, XrefRangeEnd = 244098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoExplosionParticleSystem(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoExplosionParticleSystem_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244100, XrefRangeEnd = 244104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoOtherPlayerSummonEffectAppear(Vector3 position, string playerId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&position);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoOtherPlayerSummonEffectAppear_Public_Void_Vector3_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244104, XrefRangeEnd = 244107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator WaitForSummonEffectAppear(float seconds, Vector3 position, string playerId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&seconds);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(playerId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WaitForSummonEffectAppear_Private_IEnumerator_Single_Vector3_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 244135, RefRangeEnd = 244137, XrefRangeStart = 244107, XrefRangeEnd = 244135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoOtherPlayerSummonEffectDisappear(Vector3 position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoOtherPlayerSummonEffectDisappear_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244161, RefRangeEnd = 244162, XrefRangeStart = 244137, XrefRangeEnd = 244161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoCollectableEffect(Vector3 position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoCollectableEffect_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244193, RefRangeEnd = 244194, XrefRangeStart = 244162, XrefRangeEnd = 244193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateSwordInStoneSuccessEffect(Vector2i mapPoint, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateSwordInStoneSuccessEffect_Public_Void_Vector2i_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244228, RefRangeEnd = 244229, XrefRangeStart = 244194, XrefRangeEnd = 244228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateNoobLockUpgradeEffect(int positionX, int positionY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&positionX);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateNoobLockUpgradeEffect_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244229, XrefRangeEnd = 244253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateWiringDisconnectParticle(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateWiringDisconnectParticle_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244253, XrefRangeEnd = 244287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateWishingWellPrize1ParticleEffect(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateWishingWellPrize1ParticleEffect_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244287, XrefRangeEnd = 244321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateWishingWellPrize2ParticleEffect(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateWishingWellPrize2ParticleEffect_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244321, XrefRangeEnd = 244355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateWishingWellPrize3ParticleEffect(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateWishingWellPrize3ParticleEffect_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244355, XrefRangeEnd = 244389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateWishingWellPrize4ParticleEffect(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateWishingWellPrize4ParticleEffect_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244389, XrefRangeEnd = 244423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateWishingWellPrize5ParticleEffect(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateWishingWellPrize5ParticleEffect_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244423, XrefRangeEnd = 244457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateWishingWellPrize6ParticleEffect(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateWishingWellPrize6ParticleEffect_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244457, XrefRangeEnd = 244491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateWishingWellPrize7ParticleEffect(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateWishingWellPrize7ParticleEffect_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244491, XrefRangeEnd = 244521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoCoinFlyEffect(Vector3 startPosition, Vector2i targetMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&startPosition);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &targetMapPoint;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoCoinFlyEffect_Public_Void_Vector3_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244565, RefRangeEnd = 244566, XrefRangeStart = 244521, XrefRangeEnd = 244565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateADTVGemBurstParticleEffect(Vector2i mapPoint, int gemAmount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemAmount;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateADTVGemBurstParticleEffect_Public_Void_Vector2i_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244596, RefRangeEnd = 244597, XrefRangeStart = 244566, XrefRangeEnd = 244596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoThrownMessage(Vector3 startPosition, Vector2i targetMapPoint, PlayerData.InventoryKey ik)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&startPosition);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &targetMapPoint;
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &ik;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoThrownMessage_Public_Void_Vector3_Vector2i_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244598, RefRangeEnd = 244599, XrefRangeStart = 244597, XrefRangeEnd = 244598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoUsePotionEffect(World.BlockType blockType, Transform playerTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoUsePotionEffect_Public_Void_BlockType_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244599, XrefRangeEnd = 244611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoUsePotionExtraEffect(World.BlockType blockType, Transform playerTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoUsePotionExtraEffect_Public_Void_BlockType_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 244640, RefRangeEnd = 244643, XrefRangeStart = 244611, XrefRangeEnd = 244640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject InstantiateUsePotionEffect(World.BlockType blockType, GameObject prefab, Transform playerTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)prefab);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateUsePotionEffect_Private_GameObject_BlockType_GameObject_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244649, RefRangeEnd = 244650, XrefRangeStart = 244643, XrefRangeEnd = 244649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoJetRaceAwardGateActivationParticle(Vector2i mapPoint, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoJetRaceAwardGateActivationParticle_Public_Void_Vector2i_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244705, RefRangeEnd = 244706, XrefRangeStart = 244650, XrefRangeEnd = 244705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoJetRaceAwardGateActivationParticle(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoJetRaceAwardGateActivationParticle_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244761, RefRangeEnd = 244762, XrefRangeStart = 244706, XrefRangeEnd = 244761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoJetRaceAwardGateEasterActivationParticle(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoJetRaceAwardGateEasterActivationParticle_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244817, RefRangeEnd = 244818, XrefRangeStart = 244762, XrefRangeEnd = 244817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoJetRaceAwardGateHalloweenActivationParticle(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoJetRaceAwardGateHalloweenActivationParticle_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244873, RefRangeEnd = 244874, XrefRangeStart = 244818, XrefRangeEnd = 244873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoJetRaceAwardGateXmasActivationParticle(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoJetRaceAwardGateXmasActivationParticle_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244929, RefRangeEnd = 244930, XrefRangeStart = 244874, XrefRangeEnd = 244929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoJetRaceAwardGateCard160ActivationParticle(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoJetRaceAwardGateCard160ActivationParticle_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 244985, RefRangeEnd = 244986, XrefRangeStart = 244930, XrefRangeEnd = 244985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoJetRaceAwardGateCard160GoldActivationParticle(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoJetRaceAwardGateCard160GoldActivationParticle_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 244986, XrefRangeEnd = 244993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanDoFireworks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanDoFireworks_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245019, RefRangeEnd = 245020, XrefRangeStart = 244993, XrefRangeEnd = 245019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoFireworks(World.BlockType blockType, Player playerScript)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerScript);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoFireworks_Public_Void_BlockType_Player_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245055, RefRangeEnd = 245056, XrefRangeStart = 245020, XrefRangeEnd = 245055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateFireworks(World.BlockType blockType, GameObject prefab, Player playerScript, Vector3 position, bool shouldSetParentToPlayer = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&blockType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)prefab);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerScript);
		*(Vector3**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &shouldSetParentToPlayer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateFireworks_Private_Void_BlockType_GameObject_Player_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245056, XrefRangeEnd = 245103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoPetQuestionMarkParticle(Transform targetTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoPetQuestionMarkParticle_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245103, XrefRangeEnd = 245110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiatePetQuestionMarkParticles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetQuestionMarkParticles_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 245144, RefRangeEnd = 245147, XrefRangeStart = 245110, XrefRangeEnd = 245144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiatePetQuestionMarkParticle(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetQuestionMarkParticle_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245147, XrefRangeEnd = 245271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoPetCleanParticle(Transform targetTransform, AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetTransform);
		*(AIPetType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoPetCleanParticle_Public_Void_Transform_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245271, XrefRangeEnd = 245278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiatePetCleanParticles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetCleanParticles_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 245312, RefRangeEnd = 245316, XrefRangeStart = 245278, XrefRangeEnd = 245312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiatePetCleanParticle(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetCleanParticle_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245316, XrefRangeEnd = 245332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetPetCleanParticleOffset(AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiPetType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetCleanParticleOffset_Private_Vector2_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245332, XrefRangeEnd = 245379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoPetHeartParticle(Transform targetTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoPetHeartParticle_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245379, XrefRangeEnd = 245386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiatePetHeartParticles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetHeartParticles_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 245420, RefRangeEnd = 245423, XrefRangeStart = 245386, XrefRangeEnd = 245420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiatePetHeartParticle(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetHeartParticle_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245459, RefRangeEnd = 245460, XrefRangeStart = 245423, XrefRangeEnd = 245459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem InstantiatePetSleepParticle(Transform parentTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetSleepParticle_Public_ParticleSystem_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245505, RefRangeEnd = 245506, XrefRangeStart = 245460, XrefRangeEnd = 245505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem InstantiatePetDirtyParticle(Transform parentTransform, AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(AIPetType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetDirtyParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 245522, RefRangeEnd = 245526, XrefRangeStart = 245506, XrefRangeEnd = 245522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetPetDirtyParticleOffset(AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiPetType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetDirtyParticleOffset_Private_Vector2_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245579, RefRangeEnd = 245580, XrefRangeStart = 245526, XrefRangeEnd = 245579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem InstantiatePetFreezeParticle(Transform parentTransform, AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(AIPetType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetFreezeParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245634, RefRangeEnd = 245635, XrefRangeStart = 245580, XrefRangeEnd = 245634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem InstantiatePetAdventureStartEndParticle(Transform positionTransform, Transform parentTransform, AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)positionTransform);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(AIPetType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetAdventureStartEndParticle_Public_ParticleSystem_Transform_Transform_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245681, RefRangeEnd = 245682, XrefRangeStart = 245635, XrefRangeEnd = 245681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem InstantiatePetAdventureParticle(Transform positionTransform, Transform parentTransform, AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)positionTransform);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(AIPetType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetAdventureParticle_Public_ParticleSystem_Transform_Transform_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245718, RefRangeEnd = 245719, XrefRangeStart = 245682, XrefRangeEnd = 245718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem InstantiatePetCanClaimAdventurePrizeParticle(Transform parentTransform, AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(AIPetType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetCanClaimAdventurePrizeParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245755, RefRangeEnd = 245756, XrefRangeStart = 245719, XrefRangeEnd = 245755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem InstantiatePetCanLevelUpParticle(Transform parentTransform, AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(AIPetType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetCanLevelUpParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 245808, RefRangeEnd = 245809, XrefRangeStart = 245756, XrefRangeEnd = 245808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleSystem InstantiatePetLevelUpParticle(Transform parentTransform, AIPetType aiPetType, int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentTransform);
		*(AIPetType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiatePetLevelUpParticle_Public_ParticleSystem_Transform_AIPetType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245809, XrefRangeEnd = 245819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoBestSetWinnerParticleEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoBestSetWinnerParticleEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245819, XrefRangeEnd = 245829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoBestSetClaimTrophyParticleEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoBestSetClaimTrophyParticleEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245829, XrefRangeEnd = 245850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoOpenCardRarityParticleEffect(Transform target, Vector3 offset, CardRarity rarity, bool isGold = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		*(CardRarity**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &rarity;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isGold;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoOpenCardRarityParticleEffect_Public_GameObject_Transform_Vector3_CardRarity_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245850, XrefRangeEnd = 245860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoOpenCardPackBurstParticleEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoOpenCardPackBurstParticleEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245860, XrefRangeEnd = 245870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject DoStarfallBGParticleEffect(Transform target, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)target);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &offset;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoStarfallBGParticleEffect_Public_GameObject_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 245870, XrefRangeEnd = 245873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ParticleManager()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParticleManager>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ParticleManager(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
