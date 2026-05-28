using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class RollRoulettePrize : Il2CppSystem.Object
{
	public enum PrizePoolType
	{
		None,
		Mining,
		JetRace,
		JetRaceFTUE,
		END_OF_THE_ENUM
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct RoulettePrize
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_category;

		private static readonly System.IntPtr NativeFieldInfoPtr_amount;

		private static readonly System.IntPtr NativeFieldInfoPtr_rarity;

		private static readonly System.IntPtr NativeFieldInfoPtr_ik;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_RoulettePrizeCategory_Int32_ItemRollValuation_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetCategory_Public_RoulettePrizeCategory_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetAmount_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetRarity_Public_ItemRollValuation_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetIK_Public_InventoryKey_0;

		[FieldOffset(0)]
		public RoulettePrizeCategory category;

		[FieldOffset(4)]
		public int amount;

		[FieldOffset(8)]
		public ItemRollValuation rarity;

		[FieldOffset(12)]
		public PlayerData.InventoryKey ik;

		static RoulettePrize()
		{
			Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "RoulettePrize");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr);
			NativeFieldInfoPtr_category = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, "category");
			NativeFieldInfoPtr_amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, "amount");
			NativeFieldInfoPtr_rarity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, "rarity");
			NativeFieldInfoPtr_ik = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, "ik");
			NativeMethodInfoPtr__ctor_Public_Void_RoulettePrizeCategory_Int32_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, 100678367);
			NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, 100678368);
			NativeMethodInfoPtr_GetCategory_Public_RoulettePrizeCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, 100678369);
			NativeMethodInfoPtr_GetAmount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, 100678370);
			NativeMethodInfoPtr_GetRarity_Public_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, 100678371);
			NativeMethodInfoPtr_GetIK_Public_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, 100678372);
		}

		[CallerCount(0)]
		public unsafe RoulettePrize(RoulettePrizeCategory category, int amount, ItemRollValuation rarity = ItemRollValuation.None)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&category);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			*(ItemRollValuation**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &rarity;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_RoulettePrizeCategory_Int32_ItemRollValuation_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe RoulettePrize(PlayerData.InventoryKey ik, int amount)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&ik);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe RoulettePrizeCategory GetCategory()
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCategory_Public_RoulettePrizeCategory_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(RoulettePrizeCategory*)IL2CPP.il2cpp_object_unbox(intPtr);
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

		[CallerCount(0)]
		public unsafe ItemRollValuation GetRarity()
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRarity_Public_ItemRollValuation_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(ItemRollValuation*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe PlayerData.InventoryKey GetIK()
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIK_Public_InventoryKey_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(PlayerData.InventoryKey*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RoulettePrize>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	public enum RoulettePrizeCategory
	{
		Gem,
		ByteCoin,
		VIP,
		Item,
		RandomLure,
		RandomMiningIngredient,
		MainPrize
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_miningRouletteMainPrizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_miningRouletteMainPrizeStartTimes;

	private static readonly System.IntPtr NativeFieldInfoPtr_miningRouletteMainPrizeEndTimes;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceRouletteMainPrizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceRouletteMainPrizeStartTimes;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceRouletteMainPrizeEndTimes;

	private static readonly System.IntPtr NativeFieldInfoPtr_miningPrizePools;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRacePrizePools;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceFTUEPrizePools;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockMiningRouletteMainPrize_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentMiningRouletteMainPrizeBlockType_Public_Static_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentMiningRouletteMainPrizeEndTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockJetRaceMainPrize_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentJetRaceMainPrizeBlockType_Public_Static_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentJetRaceMainPrizeEndTimeTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPrizeListingForSector_Public_Static_Il2CppStructArray_1_RoulettePrize_PrizePoolType_RewardLevel_0;

	public unsafe static Il2CppStructArray<World.BlockType> miningRouletteMainPrizes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningRouletteMainPrizes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningRouletteMainPrizes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<long> miningRouletteMainPrizeStartTimes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningRouletteMainPrizeStartTimes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningRouletteMainPrizeStartTimes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<long> miningRouletteMainPrizeEndTimes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningRouletteMainPrizeEndTimes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningRouletteMainPrizeEndTimes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> jetRaceRouletteMainPrizes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jetRaceRouletteMainPrizes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jetRaceRouletteMainPrizes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<long> jetRaceRouletteMainPrizeStartTimes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jetRaceRouletteMainPrizeStartTimes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jetRaceRouletteMainPrizeStartTimes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<long> jetRaceRouletteMainPrizeEndTimes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jetRaceRouletteMainPrizeEndTimes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jetRaceRouletteMainPrizeEndTimes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<Il2CppStructArray<RoulettePrize>> miningPrizePools
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miningPrizePools, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<RoulettePrize>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miningPrizePools, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<Il2CppStructArray<RoulettePrize>> jetRacePrizePools
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jetRacePrizePools, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<RoulettePrize>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jetRacePrizePools, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<Il2CppStructArray<RoulettePrize>> jetRaceFTUEPrizePools
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jetRaceFTUEPrizePools, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<RoulettePrize>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jetRaceFTUEPrizePools, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static RollRoulettePrize()
	{
		Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RollRoulettePrize");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr);
		NativeFieldInfoPtr_miningRouletteMainPrizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "miningRouletteMainPrizes");
		NativeFieldInfoPtr_miningRouletteMainPrizeStartTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "miningRouletteMainPrizeStartTimes");
		NativeFieldInfoPtr_miningRouletteMainPrizeEndTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "miningRouletteMainPrizeEndTimes");
		NativeFieldInfoPtr_jetRaceRouletteMainPrizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "jetRaceRouletteMainPrizes");
		NativeFieldInfoPtr_jetRaceRouletteMainPrizeStartTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "jetRaceRouletteMainPrizeStartTimes");
		NativeFieldInfoPtr_jetRaceRouletteMainPrizeEndTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "jetRaceRouletteMainPrizeEndTimes");
		NativeFieldInfoPtr_miningPrizePools = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "miningPrizePools");
		NativeFieldInfoPtr_jetRacePrizePools = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "jetRacePrizePools");
		NativeFieldInfoPtr_jetRaceFTUEPrizePools = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, "jetRaceFTUEPrizePools");
		NativeMethodInfoPtr_IsBlockMiningRouletteMainPrize_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, 100678359);
		NativeMethodInfoPtr_GetCurrentMiningRouletteMainPrizeBlockType_Public_Static_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, 100678360);
		NativeMethodInfoPtr_GetCurrentMiningRouletteMainPrizeEndTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, 100678361);
		NativeMethodInfoPtr_IsBlockJetRaceMainPrize_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, 100678362);
		NativeMethodInfoPtr_GetCurrentJetRaceMainPrizeBlockType_Public_Static_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, 100678363);
		NativeMethodInfoPtr_GetCurrentJetRaceMainPrizeEndTimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, 100678364);
		NativeMethodInfoPtr_GetPrizeListingForSector_Public_Static_Il2CppStructArray_1_RoulettePrize_PrizePoolType_RewardLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollRoulettePrize>.NativeClassPtr, 100678365);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 260616, XrefRangeEnd = 260623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsBlockMiningRouletteMainPrize(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockMiningRouletteMainPrize_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 260644, RefRangeEnd = 260646, XrefRangeStart = 260623, XrefRangeEnd = 260644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BlockType GetCurrentMiningRouletteMainPrizeBlockType()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentMiningRouletteMainPrizeBlockType_Public_Static_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 260667, RefRangeEnd = 260668, XrefRangeStart = 260646, XrefRangeEnd = 260667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetCurrentMiningRouletteMainPrizeEndTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentMiningRouletteMainPrizeEndTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 260668, XrefRangeEnd = 260675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsBlockJetRaceMainPrize(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockJetRaceMainPrize_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 260696, RefRangeEnd = 260697, XrefRangeStart = 260675, XrefRangeEnd = 260696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BlockType GetCurrentJetRaceMainPrizeBlockType()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentJetRaceMainPrizeBlockType_Public_Static_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 260718, RefRangeEnd = 260719, XrefRangeStart = 260697, XrefRangeEnd = 260718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetCurrentJetRaceMainPrizeEndTimeTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentJetRaceMainPrizeEndTimeTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 260779, RefRangeEnd = 260781, XrefRangeStart = 260719, XrefRangeEnd = 260779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<RoulettePrize> GetPrizeListingForSector(PrizePoolType poolType, RewardLevel rewardLevel)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&poolType);
		*(RewardLevel**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &rewardLevel;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPrizeListingForSector_Public_Static_Il2CppStructArray_1_RoulettePrize_PrizePoolType_RewardLevel_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<RoulettePrize>>(intPtr) : null;
	}

	public RollRoulettePrize(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
