using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public class GeneratedMineClientSpecialData : WorldClientSpecialData
{
	private static readonly System.IntPtr NativeFieldInfoPtr_mineLevel;

	private static readonly System.IntPtr NativeFieldInfoPtr_xpCollected;

	private static readonly System.IntPtr NativeFieldInfoPtr_enemiesKilled;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalEnemies;

	private static readonly System.IntPtr NativeFieldInfoPtr_gemstonesBroken;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalGemstones;

	private static readonly System.IntPtr NativeFieldInfoPtr_nuggetsCollected;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalNuggets;

	private static readonly System.IntPtr NativeFieldInfoPtr_exitXPBonus;

	private static readonly System.IntPtr NativeFieldInfoPtr_endPrize1;

	private static readonly System.IntPtr NativeFieldInfoPtr_endPrizeAmount1;

	private static readonly System.IntPtr NativeFieldInfoPtr_endPrize2;

	private static readonly System.IntPtr NativeFieldInfoPtr_endPrizeAmount2;

	private static readonly System.IntPtr NativeFieldInfoPtr_loot;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitializeEventData_Public_Virtual_Final_Void_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMineLevel_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLoot_Public_Void_Il2CppReferenceArray_1_CollectableData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalXPCollected_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddToExperienceTotal_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddPlayerKill_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalEnemiesKilled_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalEnemies_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddNuggetCollected_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNuggetsCollected_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalNuggets_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddGemstoneBroken_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGemstonesBroken_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalGemstones_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLootCollected_Public_Il2CppReferenceArray_1_CollectableData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEndPrize_Public_Il2CppReferenceArray_1_CollectableData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetExitXPBonus_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendMineAnalytics_Public_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe int mineLevel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mineLevel);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mineLevel)) = num;
		}
	}

	public unsafe int xpCollected
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xpCollected);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xpCollected)) = num;
		}
	}

	public unsafe int enemiesKilled
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_enemiesKilled);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_enemiesKilled)) = num;
		}
	}

	public unsafe int totalEnemies
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalEnemies);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalEnemies)) = num;
		}
	}

	public unsafe int gemstonesBroken
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gemstonesBroken);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gemstonesBroken)) = num;
		}
	}

	public unsafe int totalGemstones
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalGemstones);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalGemstones)) = num;
		}
	}

	public unsafe int nuggetsCollected
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nuggetsCollected);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nuggetsCollected)) = num;
		}
	}

	public unsafe int totalNuggets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalNuggets);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalNuggets)) = num;
		}
	}

	public unsafe int exitXPBonus
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_exitXPBonus);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_exitXPBonus)) = num;
		}
	}

	public unsafe PlayerData.InventoryKey endPrize1
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPrize1);
			return *(PlayerData.InventoryKey*)num;
		}
		set
		{
			*(PlayerData.InventoryKey*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPrize1)) = inventoryKey;
		}
	}

	public unsafe short endPrizeAmount1
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPrizeAmount1);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPrizeAmount1)) = num;
		}
	}

	public unsafe PlayerData.InventoryKey endPrize2
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPrize2);
			return *(PlayerData.InventoryKey*)num;
		}
		set
		{
			*(PlayerData.InventoryKey*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPrize2)) = inventoryKey;
		}
	}

	public unsafe short endPrizeAmount2
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPrizeAmount2);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endPrizeAmount2)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<CollectableData> loot
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loot);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CollectableData>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loot)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static GeneratedMineClientSpecialData()
	{
		Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GeneratedMineClientSpecialData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr);
		NativeFieldInfoPtr_mineLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "mineLevel");
		NativeFieldInfoPtr_xpCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "xpCollected");
		NativeFieldInfoPtr_enemiesKilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "enemiesKilled");
		NativeFieldInfoPtr_totalEnemies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "totalEnemies");
		NativeFieldInfoPtr_gemstonesBroken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "gemstonesBroken");
		NativeFieldInfoPtr_totalGemstones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "totalGemstones");
		NativeFieldInfoPtr_nuggetsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "nuggetsCollected");
		NativeFieldInfoPtr_totalNuggets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "totalNuggets");
		NativeFieldInfoPtr_exitXPBonus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "exitXPBonus");
		NativeFieldInfoPtr_endPrize1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "endPrize1");
		NativeFieldInfoPtr_endPrizeAmount1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "endPrizeAmount1");
		NativeFieldInfoPtr_endPrize2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "endPrize2");
		NativeFieldInfoPtr_endPrizeAmount2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "endPrizeAmount2");
		NativeFieldInfoPtr_loot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, "loot");
		NativeMethodInfoPtr_InitializeEventData_Public_Virtual_Final_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675757);
		NativeMethodInfoPtr_GetMineLevel_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675758);
		NativeMethodInfoPtr_SetLoot_Public_Void_Il2CppReferenceArray_1_CollectableData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675759);
		NativeMethodInfoPtr_GetTotalXPCollected_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675760);
		NativeMethodInfoPtr_AddToExperienceTotal_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675761);
		NativeMethodInfoPtr_AddPlayerKill_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675762);
		NativeMethodInfoPtr_GetTotalEnemiesKilled_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675763);
		NativeMethodInfoPtr_GetTotalEnemies_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675764);
		NativeMethodInfoPtr_AddNuggetCollected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675765);
		NativeMethodInfoPtr_GetNuggetsCollected_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675766);
		NativeMethodInfoPtr_GetTotalNuggets_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675767);
		NativeMethodInfoPtr_AddGemstoneBroken_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675768);
		NativeMethodInfoPtr_GetGemstonesBroken_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675769);
		NativeMethodInfoPtr_GetTotalGemstones_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675770);
		NativeMethodInfoPtr_GetLootCollected_Public_Il2CppReferenceArray_1_CollectableData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675771);
		NativeMethodInfoPtr_GetEndPrize_Public_Il2CppReferenceArray_1_CollectableData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675772);
		NativeMethodInfoPtr_GetExitXPBonus_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675773);
		NativeMethodInfoPtr_SendMineAnalytics_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675774);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr, 100675775);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187238, XrefRangeEnd = 187261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void InitializeEventData(Il2CppSystem.Object rawData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rawData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitializeEventData_Public_Virtual_Final_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetMineLevel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMineLevel_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(20)]
	[CachedScanResults(RefRangeStart = 20912, RefRangeEnd = 20932, XrefRangeStart = 20912, XrefRangeEnd = 20932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetLoot(Il2CppReferenceArray<CollectableData> loot)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)loot);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLoot_Public_Void_Il2CppReferenceArray_1_CollectableData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 2, RefRangeEnd = 3, XrefRangeStart = 2, XrefRangeEnd = 3, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetTotalXPCollected()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalXPCollected_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void AddToExperienceTotal(int xp)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&xp);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddToExperienceTotal_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void AddPlayerKill()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddPlayerKill_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetTotalEnemiesKilled()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalEnemiesKilled_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetTotalEnemies()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalEnemies_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void AddNuggetCollected()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddNuggetCollected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 3, RefRangeEnd = 12, XrefRangeStart = 3, XrefRangeEnd = 12, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetNuggetsCollected()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNuggetsCollected_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 12, RefRangeEnd = 13, XrefRangeStart = 12, XrefRangeEnd = 13, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetTotalNuggets()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalNuggets_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void AddGemstoneBroken()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddGemstoneBroken_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetGemstonesBroken()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGemstonesBroken_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetTotalGemstones()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalGemstones_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Il2CppReferenceArray<CollectableData> GetLootCollected()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLootCollected_Public_Il2CppReferenceArray_1_CollectableData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CollectableData>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187261, XrefRangeEnd = 187282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<CollectableData> GetEndPrize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEndPrize_Public_Il2CppReferenceArray_1_CollectableData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CollectableData>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13, RefRangeEnd = 14, XrefRangeStart = 13, XrefRangeEnd = 14, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetExitXPBonus()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExitXPBonus_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 187338, RefRangeEnd = 187340, XrefRangeStart = 187282, XrefRangeEnd = 187338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SendMineAnalytics(bool died)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&died);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendMineAnalytics_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GeneratedMineClientSpecialData()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GeneratedMineClientSpecialData>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public GeneratedMineClientSpecialData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
