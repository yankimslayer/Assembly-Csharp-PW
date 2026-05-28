using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class DataFactory : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_hasData;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesEnumNeedDataClass_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_WorldItemBase_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_WorldItemBase_BlockType_Int32_0;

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

	static DataFactory()
	{
		Il2CppClassPointerStore<DataFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DataFactory");
		NativeFieldInfoPtr_hasData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataFactory>.NativeClassPtr, "hasData");
		NativeMethodInfoPtr_DoesEnumNeedDataClass_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataFactory>.NativeClassPtr, 100667805);
		NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_WorldItemBase_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataFactory>.NativeClassPtr, 100667806);
		NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_WorldItemBase_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataFactory>.NativeClassPtr, 100667807);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 72303, XrefRangeEnd = 72304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesEnumNeedDataClass(World.BlockType bt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&bt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesEnumNeedDataClass_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 72308, RefRangeEnd = 72312, XrefRangeStart = 72304, XrefRangeEnd = 72308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static WorldItemBase SpawnDataClassForEnum(World.BlockType bt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&bt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_WorldItemBase_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldItemBase>(intPtr) : null;
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 72846, RefRangeEnd = 72851, XrefRangeStart = 72312, XrefRangeEnd = 72846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static WorldItemBase SpawnDataClassForEnum(World.BlockType bt, int itemId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&bt);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemId;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SpawnDataClassForEnum_Public_Static_WorldItemBase_BlockType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldItemBase>(intPtr) : null;
	}

	public DataFactory(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
