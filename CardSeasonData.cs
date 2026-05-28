using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class CardSeasonData : Il2CppSystem.Object
{
	[StructLayout(LayoutKind.Explicit)]
	public struct CardLeagueSeasonReward
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_amount;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockType_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAmount_Public_Int32_0;

		[FieldOffset(0)]
		public World.BlockType blockType;

		[FieldOffset(4)]
		public int amount;

		static CardLeagueSeasonReward()
		{
			Il2CppClassPointerStore<CardLeagueSeasonReward>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "CardLeagueSeasonReward");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardLeagueSeasonReward>.NativeClassPtr);
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardLeagueSeasonReward>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardLeagueSeasonReward>.NativeClassPtr, "amount");
			NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardLeagueSeasonReward>.NativeClassPtr, 100677833);
			NativeMethodInfoPtr_GetBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardLeagueSeasonReward>.NativeClassPtr, 100677834);
			NativeMethodInfoPtr_GetAmount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardLeagueSeasonReward>.NativeClassPtr, 100677835);
		}

		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 251514, RefRangeEnd = 251528, XrefRangeStart = 251514, XrefRangeEnd = 251514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CardLeagueSeasonReward(World.BlockType blockType, int amount)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&blockType);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe World.BlockType GetBlockType()
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockType_Public_BlockType_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetAmount()
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAmount_Public_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CardLeagueSeasonReward>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_nextCacheReloadTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentRules;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentFees;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentDurations;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentPrizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentWinners;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalBattleDaysInSeason;

	private static readonly System.IntPtr NativeFieldInfoPtr_leagueEndRewards;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardSeasonLeagueEndRewards_Public_Static_Il2CppStructArray_1_CardLeagueSeasonReward_CardLeagues_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDustRewardForReachingLeagueFirstTime_Public_Static_Int32_CardLeagues_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDustRewardForWinningSeasonMatch_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardLeagueMinRating_Public_Static_Int32_CardLeagues_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardLeagueMaxRating_Public_Static_Int32_CardLeagues_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardLeagueFromRating_Public_Static_CardLeagues_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardPlayerRankMinScore_Public_Static_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardPlayerRankFromScore_Public_Static_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsCardSeasonAvailable_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsCardSeasonRunning_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBattleHourActive_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPreviousBattleDayStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentBattleHourStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentBattleHourEndTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNextBattleHourStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNextSeasonStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentSeasonStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPreviousSeasonStartTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentSeasonEndTimeTicks_Public_Static_Int64_0;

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

	public unsafe static int totalBattleDaysInSeason
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_totalBattleDaysInSeason, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_totalBattleDaysInSeason, (void*)(&num));
		}
	}

	public unsafe static Il2CppReferenceArray<Il2CppStructArray<CardLeagueSeasonReward>> leagueEndRewards
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_leagueEndRewards, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<CardLeagueSeasonReward>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_leagueEndRewards, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static CardSeasonData()
	{
		Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardSeasonData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr);
		NativeFieldInfoPtr_nextCacheReloadTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "nextCacheReloadTimeTicks");
		NativeFieldInfoPtr_tournamentRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "tournamentRules");
		NativeFieldInfoPtr_tournamentFees = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "tournamentFees");
		NativeFieldInfoPtr_tournamentDurations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "tournamentDurations");
		NativeFieldInfoPtr_tournamentPrizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "tournamentPrizes");
		NativeFieldInfoPtr_tournamentWinners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "tournamentWinners");
		NativeFieldInfoPtr_totalBattleDaysInSeason = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "totalBattleDaysInSeason");
		NativeFieldInfoPtr_leagueEndRewards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, "leagueEndRewards");
		NativeMethodInfoPtr_GetCardSeasonLeagueEndRewards_Public_Static_Il2CppStructArray_1_CardLeagueSeasonReward_CardLeagues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677813);
		NativeMethodInfoPtr_GetDustRewardForReachingLeagueFirstTime_Public_Static_Int32_CardLeagues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677814);
		NativeMethodInfoPtr_GetDustRewardForWinningSeasonMatch_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677815);
		NativeMethodInfoPtr_GetCardLeagueMinRating_Public_Static_Int32_CardLeagues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677816);
		NativeMethodInfoPtr_GetCardLeagueMaxRating_Public_Static_Int32_CardLeagues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677817);
		NativeMethodInfoPtr_GetCardLeagueFromRating_Public_Static_CardLeagues_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677818);
		NativeMethodInfoPtr_GetCardPlayerRankMinScore_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677819);
		NativeMethodInfoPtr_GetCardPlayerRankFromScore_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677820);
		NativeMethodInfoPtr_IsCardSeasonAvailable_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677821);
		NativeMethodInfoPtr_IsCardSeasonRunning_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677822);
		NativeMethodInfoPtr_IsBattleHourActive_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677823);
		NativeMethodInfoPtr_GetPreviousBattleDayStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677824);
		NativeMethodInfoPtr_GetCurrentBattleHourStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677825);
		NativeMethodInfoPtr_GetCurrentBattleHourEndTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677826);
		NativeMethodInfoPtr_GetNextBattleHourStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677827);
		NativeMethodInfoPtr_GetNextSeasonStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677828);
		NativeMethodInfoPtr_GetCurrentSeasonStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677829);
		NativeMethodInfoPtr_GetPreviousSeasonStartTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677830);
		NativeMethodInfoPtr_GetCurrentSeasonEndTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardSeasonData>.NativeClassPtr, 100677831);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 251529, RefRangeEnd = 251532, XrefRangeStart = 251528, XrefRangeEnd = 251529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<CardLeagueSeasonReward> GetCardSeasonLeagueEndRewards(CardLeagues league)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&league);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardSeasonLeagueEndRewards_Public_Static_Il2CppStructArray_1_CardLeagueSeasonReward_CardLeagues_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<CardLeagueSeasonReward>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251532, RefRangeEnd = 251534, XrefRangeStart = 251532, XrefRangeEnd = 251532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDustRewardForReachingLeagueFirstTime(CardLeagues league)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&league);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDustRewardForReachingLeagueFirstTime_Public_Static_Int32_CardLeagues_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int GetDustRewardForWinningSeasonMatch()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDustRewardForWinningSeasonMatch_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 251534, RefRangeEnd = 251544, XrefRangeStart = 251534, XrefRangeEnd = 251534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardLeagueMinRating(CardLeagues league)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&league);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardLeagueMinRating_Public_Static_Int32_CardLeagues_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251544, XrefRangeEnd = 251548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardLeagueMaxRating(CardLeagues league)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&league);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardLeagueMaxRating_Public_Static_Int32_CardLeagues_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 251549, RefRangeEnd = 251563, XrefRangeStart = 251548, XrefRangeEnd = 251549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardLeagues GetCardLeagueFromRating(int rating)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rating);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardLeagueFromRating_Public_Static_CardLeagues_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardLeagues*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251563, RefRangeEnd = 251565, XrefRangeStart = 251563, XrefRangeEnd = 251563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardPlayerRankMinScore(int rank)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rank);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardPlayerRankMinScore_Public_Static_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 251566, RefRangeEnd = 251578, XrefRangeStart = 251565, XrefRangeEnd = 251566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardPlayerRankFromScore(int score)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&score);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardPlayerRankFromScore_Public_Static_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 251588, RefRangeEnd = 251594, XrefRangeStart = 251578, XrefRangeEnd = 251588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsCardSeasonAvailable()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCardSeasonAvailable_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 251631, RefRangeEnd = 251646, XrefRangeStart = 251594, XrefRangeEnd = 251631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsCardSeasonRunning()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCardSeasonRunning_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 251652, RefRangeEnd = 251660, XrefRangeStart = 251646, XrefRangeEnd = 251652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsBattleHourActive()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBattleHourActive_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 251690, RefRangeEnd = 251691, XrefRangeStart = 251660, XrefRangeEnd = 251690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetPreviousBattleDayStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPreviousBattleDayStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251719, RefRangeEnd = 251721, XrefRangeStart = 251691, XrefRangeEnd = 251719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetCurrentBattleHourStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentBattleHourStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 251742, RefRangeEnd = 251743, XrefRangeStart = 251721, XrefRangeEnd = 251742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetCurrentBattleHourEndTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentBattleHourEndTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 251792, RefRangeEnd = 251793, XrefRangeStart = 251743, XrefRangeEnd = 251792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetNextBattleHourStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNextBattleHourStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 251838, RefRangeEnd = 251844, XrefRangeStart = 251793, XrefRangeEnd = 251838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetNextSeasonStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNextSeasonStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 251850, RefRangeEnd = 251856, XrefRangeStart = 251844, XrefRangeEnd = 251850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetCurrentSeasonStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentSeasonStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251892, RefRangeEnd = 251894, XrefRangeStart = 251856, XrefRangeEnd = 251892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetPreviousSeasonStartTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPreviousSeasonStartTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 251899, RefRangeEnd = 251902, XrefRangeStart = 251894, XrefRangeEnd = 251899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetCurrentSeasonEndTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentSeasonEndTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public CardSeasonData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
