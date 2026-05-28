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

public static class RollDailyBonus : Il2CppSystem.Object
{
	[StructLayout(LayoutKind.Explicit)]
	public struct DailyBonusItem
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_id;

		private static readonly System.IntPtr NativeFieldInfoPtr_rewardCurrencyType;

		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_iit;

		private static readonly System.IntPtr NativeFieldInfoPtr_amount;

		private static readonly System.IntPtr NativeFieldInfoPtr_startRange;

		private static readonly System.IntPtr NativeFieldInfoPtr_endRange;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_DailyBonusRollId_Boolean_Boolean_BlockType_InventoryItemType_Int32_Int32_Int32_0;

		[FieldOffset(0)]
		public DailyBonusRollId id;

		[FieldOffset(4)]
		public PlayerData.Currency rewardCurrencyType;

		[FieldOffset(8)]
		public World.BlockType blockType;

		[FieldOffset(12)]
		public PlayerData.InventoryItemType iit;

		[FieldOffset(16)]
		public int amount;

		[FieldOffset(20)]
		public int startRange;

		[FieldOffset(24)]
		public int endRange;

		static DailyBonusItem()
		{
			Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, "DailyBonusItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr);
			NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, "id");
			NativeFieldInfoPtr_rewardCurrencyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, "rewardCurrencyType");
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_iit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, "iit");
			NativeFieldInfoPtr_amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, "amount");
			NativeFieldInfoPtr_startRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, "startRange");
			NativeFieldInfoPtr_endRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, "endRange");
			NativeMethodInfoPtr__ctor_Public_Void_DailyBonusRollId_Boolean_Boolean_BlockType_InventoryItemType_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, 100678358);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 260293, XrefRangeEnd = 260294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DailyBonusItem(DailyBonusRollId dailyBonusRollId, bool isGem, bool isByteCoin, World.BlockType bt, PlayerData.InventoryItemType inventoryItemType, int winAmount, int start, int end)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[8];
			*ptr = (nint)(&dailyBonusRollId);
			*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isGem;
			*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isByteCoin;
			*(World.BlockType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &bt;
			*(PlayerData.InventoryItemType**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &inventoryItemType;
			*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &winAmount;
			*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &start;
			*(int**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &end;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_DailyBonusRollId_Boolean_Boolean_BlockType_InventoryItemType_Int32_Int32_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DailyBonusItem>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_ourRegularDailyBonusItems;

	private static readonly System.IntPtr NativeFieldInfoPtr_ourVIPDailyBonusItems;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitRollDailyBonus_Public_Static_Void_Il2CppStructArray_1_DailyBonusRollId_Il2CppStructArray_1_Boolean_Il2CppStructArray_1_Boolean_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_InventoryItemType_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddRolledItemToPlayerInventory_Public_Static_Void_DailyBonusRollId_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddToPlayerInventory_Private_Static_Void_DailyBonusItem_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FindIndexOfRegular_Private_Static_Int32_DailyBonusRollId_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FindIndexOfVIP_Private_Static_Int32_DailyBonusRollId_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRegularPrizePool_Public_Static_Il2CppStructArray_1_DailyBonusRollId_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVIPPrizePool_Public_Static_Il2CppStructArray_1_DailyBonusRollId_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsGemReward_Public_Static_Boolean_DailyBonusRollId_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsByteCoinReward_Public_Static_Boolean_DailyBonusRollId_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRewardCurrencyType_Public_Static_Currency_DailyBonusRollId_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRewardAmount_Public_Static_Int32_DailyBonusRollId_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRewardInventoryKey_Public_Static_InventoryKey_DailyBonusRollId_0;

	public unsafe static Il2CppReferenceArray<List<DailyBonusItem>> ourRegularDailyBonusItems
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ourRegularDailyBonusItems, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<DailyBonusItem>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ourRegularDailyBonusItems, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<List<DailyBonusItem>> ourVIPDailyBonusItems
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ourVIPDailyBonusItems, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<DailyBonusItem>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ourVIPDailyBonusItems, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static RollDailyBonus()
	{
		Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RollDailyBonus");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr);
		NativeFieldInfoPtr_ourRegularDailyBonusItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, "ourRegularDailyBonusItems");
		NativeFieldInfoPtr_ourVIPDailyBonusItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, "ourVIPDailyBonusItems");
		NativeMethodInfoPtr_InitRollDailyBonus_Public_Static_Void_Il2CppStructArray_1_DailyBonusRollId_Il2CppStructArray_1_Boolean_Il2CppStructArray_1_Boolean_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_InventoryItemType_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678345);
		NativeMethodInfoPtr_AddRolledItemToPlayerInventory_Public_Static_Void_DailyBonusRollId_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678346);
		NativeMethodInfoPtr_AddToPlayerInventory_Private_Static_Void_DailyBonusItem_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678347);
		NativeMethodInfoPtr_FindIndexOfRegular_Private_Static_Int32_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678348);
		NativeMethodInfoPtr_FindIndexOfVIP_Private_Static_Int32_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678349);
		NativeMethodInfoPtr_GetRegularPrizePool_Public_Static_Il2CppStructArray_1_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678350);
		NativeMethodInfoPtr_GetVIPPrizePool_Public_Static_Il2CppStructArray_1_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678351);
		NativeMethodInfoPtr_IsGemReward_Public_Static_Boolean_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678352);
		NativeMethodInfoPtr_IsByteCoinReward_Public_Static_Boolean_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678353);
		NativeMethodInfoPtr_GetRewardCurrencyType_Public_Static_Currency_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678354);
		NativeMethodInfoPtr_GetRewardAmount_Public_Static_Int32_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678355);
		NativeMethodInfoPtr_GetRewardInventoryKey_Public_Static_InventoryKey_DailyBonusRollId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDailyBonus>.NativeClassPtr, 100678356);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 260327, RefRangeEnd = 260328, XrefRangeStart = 260294, XrefRangeEnd = 260327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitRollDailyBonus(Il2CppStructArray<DailyBonusRollId> ids, Il2CppStructArray<bool> areGems, Il2CppStructArray<bool> areByteCoins, Il2CppStructArray<World.BlockType> blockTypes, Il2CppStructArray<PlayerData.InventoryItemType> iits, Il2CppStructArray<int> amounts, Il2CppStructArray<int> oddMasses)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ids);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)areGems);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)areByteCoins);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)blockTypes);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)iits);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)amounts);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)oddMasses);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitRollDailyBonus_Public_Static_Void_Il2CppStructArray_1_DailyBonusRollId_Il2CppStructArray_1_Boolean_Il2CppStructArray_1_Boolean_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_InventoryItemType_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 260380, RefRangeEnd = 260381, XrefRangeStart = 260328, XrefRangeEnd = 260380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddRolledItemToPlayerInventory(DailyBonusRollId rollId, PlayerData inventoryToAdd)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&rollId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inventoryToAdd);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRolledItemToPlayerInventory_Public_Static_Void_DailyBonusRollId_PlayerData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 260395, RefRangeEnd = 260396, XrefRangeStart = 260381, XrefRangeEnd = 260395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddToPlayerInventory(DailyBonusItem rewardToAdd, PlayerData inventoryToAdd)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&rewardToAdd);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inventoryToAdd);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddToPlayerInventory_Private_Static_Void_DailyBonusItem_PlayerData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 260426, RefRangeEnd = 260430, XrefRangeStart = 260396, XrefRangeEnd = 260426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int FindIndexOfRegular(DailyBonusRollId rollId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rollId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindIndexOfRegular_Private_Static_Int32_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 260460, RefRangeEnd = 260464, XrefRangeStart = 260430, XrefRangeEnd = 260460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int FindIndexOfVIP(DailyBonusRollId rollId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rollId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindIndexOfVIP_Private_Static_Int32_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 260479, RefRangeEnd = 260481, XrefRangeStart = 260464, XrefRangeEnd = 260479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<DailyBonusRollId> GetRegularPrizePool()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRegularPrizePool_Public_Static_Il2CppStructArray_1_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<DailyBonusRollId>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 260496, RefRangeEnd = 260498, XrefRangeStart = 260481, XrefRangeEnd = 260496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<DailyBonusRollId> GetVIPPrizePool()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVIPPrizePool_Public_Static_Il2CppStructArray_1_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<DailyBonusRollId>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 260502, RefRangeEnd = 260503, XrefRangeStart = 260498, XrefRangeEnd = 260502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsGemReward(DailyBonusRollId reward)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&reward);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsGemReward_Public_Static_Boolean_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 260503, XrefRangeEnd = 260507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsByteCoinReward(DailyBonusRollId reward)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&reward);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsByteCoinReward_Public_Static_Boolean_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 260528, RefRangeEnd = 260533, XrefRangeStart = 260507, XrefRangeEnd = 260528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PlayerData.Currency GetRewardCurrencyType(DailyBonusRollId reward)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&reward);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRewardCurrencyType_Public_Static_Currency_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.Currency*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 260554, RefRangeEnd = 260563, XrefRangeStart = 260533, XrefRangeEnd = 260554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetRewardAmount(DailyBonusRollId reward)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&reward);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRewardAmount_Public_Static_Int32_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 260608, RefRangeEnd = 260616, XrefRangeStart = 260563, XrefRangeEnd = 260608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PlayerData.InventoryKey GetRewardInventoryKey(DailyBonusRollId reward)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&reward);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRewardInventoryKey_Public_Static_InventoryKey_DailyBonusRollId_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.InventoryKey*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public RollDailyBonus(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
