using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using UnityEngine;

public static class SetSortingOrderStatic : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_Set_Public_Static_Void_Renderer_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetOrderInLayer_Public_Static_Void_Renderer_Int32_0;

	static SetSortingOrderStatic()
	{
		Il2CppClassPointerStore<SetSortingOrderStatic>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SetSortingOrderStatic");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SetSortingOrderStatic>.NativeClassPtr);
		NativeMethodInfoPtr_Set_Public_Static_Void_Renderer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetSortingOrderStatic>.NativeClassPtr, 100676053);
		NativeMethodInfoPtr_SetOrderInLayer_Public_Static_Void_Renderer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetSortingOrderStatic>.NativeClassPtr, 100676054);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 193736, XrefRangeEnd = 193747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Set(Renderer myRenderer, int sortingLayerID, int sortingOrderInLayer)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)myRenderer);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &sortingLayerID;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &sortingOrderInLayer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Set_Public_Static_Void_Renderer_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 193757, RefRangeEnd = 193766, XrefRangeStart = 193747, XrefRangeEnd = 193757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetOrderInLayer(Renderer myRenderer, int sortingOrderInLayer)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)myRenderer);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &sortingOrderInLayer;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetOrderInLayer_Public_Static_Void_Renderer_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SetSortingOrderStatic(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
