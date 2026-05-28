using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;

public class AlienChestData : WorldItemBase
{
	private static readonly IntPtr NativeFieldInfoPtr_storageItemsAsInventoryKeysKey;

	private static readonly IntPtr NativeFieldInfoPtr_storageItemsAmountsKey;

	private static readonly IntPtr NativeFieldInfoPtr_maxStorageItemsKey;

	private static readonly IntPtr NativeFieldInfoPtr_inventoryDatasKey;

	private static readonly IntPtr NativeFieldInfoPtr_storageItemsAsInventoryKeys;

	private static readonly IntPtr NativeFieldInfoPtr_storageItemsAmounts;

	private static readonly IntPtr NativeFieldInfoPtr_maxStorageItems;

	private static readonly IntPtr NativeFieldInfoPtr_inventoryDatas;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetIsSomethingIn_Public_Virtual_Final_New_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetMaxNumberOfItems_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsAllowedToStoreItem_Public_Virtual_Final_New_Boolean_InventoryKey_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetNumberOfItems_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetInventoryKeyOfSlot_Public_Virtual_Final_New_InventoryKey_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetInventoryAmountOfSlot_Public_Virtual_Final_New_Int16_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_AddItemToStorage_Public_Virtual_Final_New_Void_InventoryKey_Int16_InventoryItemBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_AdjustAmountInStorage_Public_Virtual_Final_New_Void_Int32_Int16_0;

	private static readonly IntPtr NativeMethodInfoPtr_RemoveItemFromStorage_Public_Virtual_Final_New_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetInventoryData_Public_Virtual_Final_New_InventoryItemBase_Int32_0;

	public unsafe static string storageItemsAsInventoryKeysKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_storageItemsAsInventoryKeysKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_storageItemsAsInventoryKeysKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string storageItemsAmountsKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_storageItemsAmountsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_storageItemsAmountsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string maxStorageItemsKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxStorageItemsKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxStorageItemsKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string inventoryDatasKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_inventoryDatasKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_inventoryDatasKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe List<int> storageItemsAsInventoryKeys
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_storageItemsAsInventoryKeys);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_storageItemsAsInventoryKeys)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<int> storageItemsAmounts
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_storageItemsAmounts);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_storageItemsAmounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe int maxStorageItems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxStorageItems);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxStorageItems)) = num;
		}
	}

	public unsafe List<InventoryItemBase> inventoryDatas
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryDatas);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<InventoryItemBase>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryDatas)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	static AlienChestData()
	{
		Il2CppClassPointerStore<AlienChestData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AlienChestData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr);
		NativeFieldInfoPtr_storageItemsAsInventoryKeysKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, "storageItemsAsInventoryKeysKey");
		NativeFieldInfoPtr_storageItemsAmountsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, "storageItemsAmountsKey");
		NativeFieldInfoPtr_maxStorageItemsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, "maxStorageItemsKey");
		NativeFieldInfoPtr_inventoryDatasKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, "inventoryDatasKey");
		NativeFieldInfoPtr_storageItemsAsInventoryKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, "storageItemsAsInventoryKeys");
		NativeFieldInfoPtr_storageItemsAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, "storageItemsAmounts");
		NativeFieldInfoPtr_maxStorageItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, "maxStorageItems");
		NativeFieldInfoPtr_inventoryDatas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, "inventoryDatas");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667209);
		NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667210);
		NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667211);
		NativeMethodInfoPtr_GetIsSomethingIn_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667212);
		NativeMethodInfoPtr_GetMaxNumberOfItems_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667213);
		NativeMethodInfoPtr_IsAllowedToStoreItem_Public_Virtual_Final_New_Boolean_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667214);
		NativeMethodInfoPtr_GetNumberOfItems_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667215);
		NativeMethodInfoPtr_GetInventoryKeyOfSlot_Public_Virtual_Final_New_InventoryKey_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667216);
		NativeMethodInfoPtr_GetInventoryAmountOfSlot_Public_Virtual_Final_New_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667217);
		NativeMethodInfoPtr_AddItemToStorage_Public_Virtual_Final_New_Void_InventoryKey_Int16_InventoryItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667218);
		NativeMethodInfoPtr_AdjustAmountInStorage_Public_Virtual_Final_New_Void_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667219);
		NativeMethodInfoPtr_RemoveItemFromStorage_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667220);
		NativeMethodInfoPtr_GetInventoryData_Public_Virtual_Final_New_InventoryItemBase_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr, 100667221);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68461, XrefRangeEnd = 68481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AlienChestData(int itemId)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AlienChestData>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&itemId);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68481, XrefRangeEnd = 68519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68519, XrefRangeEnd = 68574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetViaBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68574, XrefRangeEnd = 68575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool GetIsSomethingIn()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIsSomethingIn_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13, RefRangeEnd = 14, XrefRangeStart = 13, XrefRangeEnd = 14, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual int GetMaxNumberOfItems()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMaxNumberOfItems_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68575, XrefRangeEnd = 68579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool IsAllowedToStoreItem(PlayerData.InventoryKey ik)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAllowedToStoreItem_Public_Virtual_Final_New_Boolean_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68579, XrefRangeEnd = 68580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual int GetNumberOfItems()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNumberOfItems_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68580, XrefRangeEnd = 68581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual PlayerData.InventoryKey GetInventoryKeyOfSlot(int zeroBasedSlotNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&zeroBasedSlotNumber);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInventoryKeyOfSlot_Public_Virtual_Final_New_InventoryKey_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.InventoryKey*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68581, XrefRangeEnd = 68582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual short GetInventoryAmountOfSlot(int zeroBasedSlotNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&zeroBasedSlotNumber);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInventoryAmountOfSlot_Public_Virtual_Final_New_Int16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68582, XrefRangeEnd = 68594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void AddItemToStorage(PlayerData.InventoryKey item, short amount, InventoryItemBase inventoryItemBase)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&item);
		*(short**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inventoryItemBase);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddItemToStorage_Public_Virtual_Final_New_Void_InventoryKey_Int16_InventoryItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68594, XrefRangeEnd = 68595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void AdjustAmountInStorage(int zeroBasedSlotNumber, short newAmount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&zeroBasedSlotNumber);
		*(short**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &newAmount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AdjustAmountInStorage_Public_Virtual_Final_New_Void_Int32_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68595, XrefRangeEnd = 68603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void RemoveItemFromStorage(int zeroBasedSlotNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&zeroBasedSlotNumber);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveItemFromStorage_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 68603, XrefRangeEnd = 68605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual InventoryItemBase GetInventoryData(int zeroBasedSlotNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&zeroBasedSlotNumber);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInventoryData_Public_Virtual_Final_New_InventoryItemBase_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<InventoryItemBase>(intPtr) : null;
	}

	public AlienChestData(IntPtr pointer)
		: base(pointer)
	{
	}
}
