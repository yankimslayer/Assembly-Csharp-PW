using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class InventorySlotUpgrades : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_upgradesList;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddUpgradeItem_Public_Static_Void_Int16_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearSlotUpgrades_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsThereUpgradeLevelAvailable_Public_Static_Boolean_Int16_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetUpgradePriceInGems_Public_Static_Int32_Int16_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSlotCountAtStart_Public_Static_Int16_0;

	public unsafe static List<KeyValuePair<short, int>> upgradesList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_upgradesList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<KeyValuePair<short, int>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_upgradesList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	static InventorySlotUpgrades()
	{
		Il2CppClassPointerStore<InventorySlotUpgrades>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "InventorySlotUpgrades");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InventorySlotUpgrades>.NativeClassPtr);
		NativeFieldInfoPtr_upgradesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InventorySlotUpgrades>.NativeClassPtr, "upgradesList");
		NativeMethodInfoPtr_AddUpgradeItem_Public_Static_Void_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventorySlotUpgrades>.NativeClassPtr, 100678051);
		NativeMethodInfoPtr_ClearSlotUpgrades_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventorySlotUpgrades>.NativeClassPtr, 100678052);
		NativeMethodInfoPtr_IsThereUpgradeLevelAvailable_Public_Static_Boolean_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventorySlotUpgrades>.NativeClassPtr, 100678053);
		NativeMethodInfoPtr_GetUpgradePriceInGems_Public_Static_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventorySlotUpgrades>.NativeClassPtr, 100678054);
		NativeMethodInfoPtr_GetSlotCountAtStart_Public_Static_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventorySlotUpgrades>.NativeClassPtr, 100678055);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 254477, RefRangeEnd = 254478, XrefRangeStart = 254469, XrefRangeEnd = 254477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddUpgradeItem(short slotAmount, int priceInGems)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&slotAmount);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &priceInGems;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddUpgradeItem_Public_Static_Void_Int16_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254478, XrefRangeEnd = 254483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearSlotUpgrades()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearSlotUpgrades_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 254493, RefRangeEnd = 254495, XrefRangeStart = 254483, XrefRangeEnd = 254493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsThereUpgradeLevelAvailable(short currentSlotCount)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&currentSlotCount);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsThereUpgradeLevelAvailable_Public_Static_Boolean_Int16_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 254509, RefRangeEnd = 254512, XrefRangeStart = 254495, XrefRangeEnd = 254509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetUpgradePriceInGems(short currentSlotCount)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&currentSlotCount);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetUpgradePriceInGems_Public_Static_Int32_Int16_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 254519, RefRangeEnd = 254524, XrefRangeStart = 254512, XrefRangeEnd = 254519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static short GetSlotCountAtStart()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSlotCountAtStart_Public_Static_Int16_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public InventorySlotUpgrades(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
