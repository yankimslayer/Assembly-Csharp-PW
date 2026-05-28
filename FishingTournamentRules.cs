using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class FishingTournamentRules : Il2CppSystem.Object
{
	public enum FishingTournamentType
	{
		BabyCup,
		FishermansCup,
		ProCup,
		END_OF_THE_ENUM
	}

	public enum FishingTournamentRule
	{
		Unknown,
		TournamentBabyCup,
		TournamentFishermansCup,
		TournamentProCup,
		FishingGearAllowed,
		RodBambooAllowed,
		RodFiberglassAllowed,
		RodCarbonFiberAllowed,
		RodTitaniumAllowed,
		SizeTinyAllowed,
		SizeSmallAllowed,
		SizeMediumAllowed,
		SizeLargeAllowed,
		SizeHugeAllowed,
		TypeHerringAllowed,
		TypeKingfishAllowed,
		TypeButterflyfishAllowed,
		TypeGoldfishAllowed,
		TypeCarpAllowed,
		TypeHalibutAllowed,
		TypeSeaAnglerAllowed,
		TypeTunaAllowed,
		TypeDumbFishAllowed,
		TypeAcidPufferAllowed,
		TypePiranhaAllowed
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_nextCacheReloadTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentRules;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentFees;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentDurations;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentPrizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentWinners;

	private static readonly System.IntPtr NativeFieldInfoPtr_prizeRanges;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasFishingTournamentRotationStarted_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFishingTournamentRunning_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFishingProTournamentRunning_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNextTournamentStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNextProTournamentStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentTournamentStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentTournamentEndTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishTypeRuleBasedOnFishType_Public_Static_FishingTournamentRule_FishTypes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishSizeRuleBasedOnFishSize_Public_Static_FishingTournamentRule_FishSizes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRodTypeRuleBasedOnRodType_Public_Static_FishingTournamentRule_FishingRodTypes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTournamentTypeRuleBasedOnTournamentType_Public_Static_FishingTournamentRule_FishingTournamentType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCupTypeFromRuleSet_Public_Static_FishingTournamentType_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIsRuleEnabled_Public_Static_Boolean_FishingTournamentRule_Int64_0;

	public unsafe static long nextCacheReloadTimeTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_nextCacheReloadTimeTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_nextCacheReloadTimeTicks, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<long> tournamentRules
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tournamentRules, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tournamentRules, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> tournamentFees
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tournamentFees, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tournamentFees, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> tournamentDurations
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tournamentDurations, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tournamentDurations, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<List<int>> tournamentPrizes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tournamentPrizes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<int>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tournamentPrizes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStringArray tournamentWinners
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tournamentWinners, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tournamentWinners, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppObjectBase prizeRanges
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_prizeRanges, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_prizeRanges, (void*)IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	static FishingTournamentRules()
	{
		Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingTournamentRules");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr);
		NativeFieldInfoPtr_nextCacheReloadTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, "nextCacheReloadTimeTicks");
		NativeFieldInfoPtr_tournamentRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, "tournamentRules");
		NativeFieldInfoPtr_tournamentFees = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, "tournamentFees");
		NativeFieldInfoPtr_tournamentDurations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, "tournamentDurations");
		NativeFieldInfoPtr_tournamentPrizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, "tournamentPrizes");
		NativeFieldInfoPtr_tournamentWinners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, "tournamentWinners");
		NativeFieldInfoPtr_prizeRanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, "prizeRanges");
		NativeMethodInfoPtr_HasFishingTournamentRotationStarted_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100677999);
		NativeMethodInfoPtr_IsFishingTournamentRunning_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678000);
		NativeMethodInfoPtr_IsFishingProTournamentRunning_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678001);
		NativeMethodInfoPtr_GetNextTournamentStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678002);
		NativeMethodInfoPtr_GetNextProTournamentStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678003);
		NativeMethodInfoPtr_GetCurrentTournamentStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678004);
		NativeMethodInfoPtr_GetCurrentTournamentEndTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678005);
		NativeMethodInfoPtr_GetFishTypeRuleBasedOnFishType_Public_Static_FishingTournamentRule_FishTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678006);
		NativeMethodInfoPtr_GetFishSizeRuleBasedOnFishSize_Public_Static_FishingTournamentRule_FishSizes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678007);
		NativeMethodInfoPtr_GetRodTypeRuleBasedOnRodType_Public_Static_FishingTournamentRule_FishingRodTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678008);
		NativeMethodInfoPtr_GetTournamentTypeRuleBasedOnTournamentType_Public_Static_FishingTournamentRule_FishingTournamentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678009);
		NativeMethodInfoPtr_GetCupTypeFromRuleSet_Public_Static_FishingTournamentType_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678010);
		NativeMethodInfoPtr_GetIsRuleEnabled_Public_Static_Boolean_FishingTournamentRule_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingTournamentRules>.NativeClassPtr, 100678011);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 253779, RefRangeEnd = 253782, XrefRangeStart = 253769, XrefRangeEnd = 253779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool HasFishingTournamentRotationStarted()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HasFishingTournamentRotationStarted_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 253789, RefRangeEnd = 253802, XrefRangeStart = 253782, XrefRangeEnd = 253789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsFishingTournamentRunning()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFishingTournamentRunning_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 253817, RefRangeEnd = 253820, XrefRangeStart = 253802, XrefRangeEnd = 253817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsFishingProTournamentRunning()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFishingProTournamentRunning_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 253846, RefRangeEnd = 253851, XrefRangeStart = 253820, XrefRangeEnd = 253846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetNextTournamentStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNextTournamentStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 253890, RefRangeEnd = 253893, XrefRangeStart = 253851, XrefRangeEnd = 253890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetNextProTournamentStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNextProTournamentStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 253893, XrefRangeEnd = 253900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetCurrentTournamentStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentTournamentStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 253905, RefRangeEnd = 253909, XrefRangeStart = 253900, XrefRangeEnd = 253905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetCurrentTournamentEndTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentTournamentEndTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 253909, RefRangeEnd = 253911, XrefRangeStart = 253909, XrefRangeEnd = 253909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingTournamentRule GetFishTypeRuleBasedOnFishType(FishingData.FishTypes fishType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&fishType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishTypeRuleBasedOnFishType_Public_Static_FishingTournamentRule_FishTypes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingTournamentRule*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 253911, RefRangeEnd = 253913, XrefRangeStart = 253911, XrefRangeEnd = 253911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingTournamentRule GetFishSizeRuleBasedOnFishSize(FishingData.FishSizes fishSize)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&fishSize);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishSizeRuleBasedOnFishSize_Public_Static_FishingTournamentRule_FishSizes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingTournamentRule*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static FishingTournamentRule GetRodTypeRuleBasedOnRodType(FishingData.FishingRodTypes rodType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rodType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRodTypeRuleBasedOnRodType_Public_Static_FishingTournamentRule_FishingRodTypes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingTournamentRule*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static FishingTournamentRule GetTournamentTypeRuleBasedOnTournamentType(FishingTournamentType tournament)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&tournament);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTournamentTypeRuleBasedOnTournamentType_Public_Static_FishingTournamentRule_FishingTournamentType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingTournamentRule*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 253919, RefRangeEnd = 253923, XrefRangeStart = 253913, XrefRangeEnd = 253919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FishingTournamentType GetCupTypeFromRuleSet(long ruleSet)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ruleSet);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCupTypeFromRuleSet_Public_Static_FishingTournamentType_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FishingTournamentType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool GetIsRuleEnabled(FishingTournamentRule rule, long ruleSet)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&rule);
		*(long**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &ruleSet;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIsRuleEnabled_Public_Static_Boolean_FishingTournamentRule_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public FishingTournamentRules(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
