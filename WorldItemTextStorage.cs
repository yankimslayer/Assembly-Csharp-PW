using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class WorldItemTextStorage : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_storage;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddOrUpdateItem_Public_Static_Void_Vector2i_String_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddOrUpdateItem_Public_Static_Void_Vector2i_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItem_Public_Static_WorldItemTextContent_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveItem_Public_Static_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAllItems_Public_Static_Void_0;

	public unsafe static Dictionary<Vector2i, WorldItemTextContent> storage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_storage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<Vector2i, WorldItemTextContent>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_storage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static WorldItemTextStorage()
	{
		Il2CppClassPointerStore<WorldItemTextStorage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldItemTextStorage");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldItemTextStorage>.NativeClassPtr);
		NativeFieldInfoPtr_storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldItemTextStorage>.NativeClassPtr, "storage");
		NativeMethodInfoPtr_AddOrUpdateItem_Public_Static_Void_Vector2i_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldItemTextStorage>.NativeClassPtr, 100693201);
		NativeMethodInfoPtr_AddOrUpdateItem_Public_Static_Void_Vector2i_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldItemTextStorage>.NativeClassPtr, 100693202);
		NativeMethodInfoPtr_GetItem_Public_Static_WorldItemTextContent_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldItemTextStorage>.NativeClassPtr, 100693203);
		NativeMethodInfoPtr_RemoveItem_Public_Static_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldItemTextStorage>.NativeClassPtr, 100693204);
		NativeMethodInfoPtr_ClearAllItems_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldItemTextStorage>.NativeClassPtr, 100693205);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 545852, RefRangeEnd = 545856, XrefRangeStart = 545840, XrefRangeEnd = 545852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddOrUpdateItem(Vector2i pos, string text, Il2CppSystem.DateTime time)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&pos);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(text);
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &time;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddOrUpdateItem_Public_Static_Void_Vector2i_String_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 545866, RefRangeEnd = 545870, XrefRangeStart = 545856, XrefRangeEnd = 545866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddOrUpdateItem(Vector2i pos, string text, string text2)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&pos);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(text);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(text2);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddOrUpdateItem_Public_Static_Void_Vector2i_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 545883, RefRangeEnd = 545888, XrefRangeStart = 545870, XrefRangeEnd = 545883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static WorldItemTextContent GetItem(Vector2i pos)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&pos);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItem_Public_Static_WorldItemTextContent_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WorldItemTextContent>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 545901, RefRangeEnd = 545902, XrefRangeStart = 545888, XrefRangeEnd = 545901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RemoveItem(Vector2i pos)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&pos);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveItem_Public_Static_Void_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 545911, RefRangeEnd = 545912, XrefRangeStart = 545902, XrefRangeEnd = 545911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearAllItems()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAllItems_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WorldItemTextStorage(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
