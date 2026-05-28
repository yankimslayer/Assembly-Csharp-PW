using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class InventoryDataFactory : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_hasData;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesEnumNeedDataClass_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_InventoryItemBase_BlockType_0;

	public unsafe static Il2CppStructArray<bool> hasData
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hasData, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hasData, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static InventoryDataFactory()
	{
		Il2CppClassPointerStore<InventoryDataFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "InventoryDataFactory");
		NativeFieldInfoPtr_hasData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InventoryDataFactory>.NativeClassPtr, "hasData");
		NativeMethodInfoPtr_DoesEnumNeedDataClass_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryDataFactory>.NativeClassPtr, 100673279);
		NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_InventoryItemBase_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InventoryDataFactory>.NativeClassPtr, 100673280);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 122961, RefRangeEnd = 122980, XrefRangeStart = 122960, XrefRangeEnd = 122961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesEnumNeedDataClass(World.BlockType bt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&bt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesEnumNeedDataClass_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(57)]
	[CachedScanResults(RefRangeStart = 124814, RefRangeEnd = 124871, XrefRangeStart = 122980, XrefRangeEnd = 124814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static InventoryItemBase SpawnDataClassForEnum(World.BlockType bt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&bt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_InventoryItemBase_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InventoryItemBase>(intPtr) : null;
	}

	public InventoryDataFactory(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
