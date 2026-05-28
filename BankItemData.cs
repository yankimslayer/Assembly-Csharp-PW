using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;

public class BankItemData : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_ik;

	private static readonly System.IntPtr NativeFieldInfoPtr_dataClass;

	private static readonly System.IntPtr NativeFieldInfoPtr_amount;

	private static readonly System.IntPtr NativeFieldInfoPtr_enumToSerialization;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int16_InventoryItemBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_BankItemData_BSONObject_byref_Boolean_0;

	public unsafe PlayerData.InventoryKey ik
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ik);
			return *(PlayerData.InventoryKey*)num;
		}
		set
		{
			*(PlayerData.InventoryKey*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ik)) = inventoryKey;
		}
	}

	public unsafe InventoryItemBase dataClass
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dataClass);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InventoryItemBase>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dataClass)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inventoryItemBase));
		}
	}

	public unsafe short amount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amount);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amount)) = num;
		}
	}

	public unsafe static Dictionary<byte, string> enumToSerialization
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_enumToSerialization, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<byte, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_enumToSerialization, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static BankItemData()
	{
		Il2CppClassPointerStore<BankItemData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BankItemData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BankItemData>.NativeClassPtr);
		NativeFieldInfoPtr_ik = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BankItemData>.NativeClassPtr, "ik");
		NativeFieldInfoPtr_dataClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BankItemData>.NativeClassPtr, "dataClass");
		NativeFieldInfoPtr_amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BankItemData>.NativeClassPtr, "amount");
		NativeFieldInfoPtr_enumToSerialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BankItemData>.NativeClassPtr, "enumToSerialization");
		NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int16_InventoryItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BankItemData>.NativeClassPtr, 100667420);
		NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_BankItemData_BSONObject_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BankItemData>.NativeClassPtr, 100667421);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 69666, RefRangeEnd = 69667, XrefRangeStart = 69666, XrefRangeEnd = 69666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BankItemData(PlayerData.InventoryKey ik, short amount, InventoryItemBase data)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BankItemData>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&ik);
		*(short**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_InventoryKey_Int16_InventoryItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 69740, RefRangeEnd = 69741, XrefRangeStart = 69667, XrefRangeEnd = 69740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<BankItemData> ParseRawValueArrayFromBSON(BSONObject message, out bool success)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)message);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref success);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ParseRawValueArrayFromBSON_Public_Static_Il2CppReferenceArray_1_BankItemData_BSONObject_byref_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<BankItemData>>(intPtr) : null;
	}

	public BankItemData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
