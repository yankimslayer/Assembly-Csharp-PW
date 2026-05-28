using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public static class PixelPerfect : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_pixelsPerUnit;

	private static readonly System.IntPtr NativeFieldInfoPtr_mainCamera_;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_worldPixelSize_Public_Static_get_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_mainCamera_Public_Static_get_PixelPerfectCamera_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FitToGrid_Public_Static_Vector3_Vector3_Single_0;

	public unsafe static float pixelsPerUnit
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_pixelsPerUnit, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_pixelsPerUnit, (void*)(&num));
		}
	}

	public unsafe static PixelPerfectCamera mainCamera_
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_mainCamera_, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PixelPerfectCamera>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_mainCamera_, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pixelPerfectCamera));
		}
	}

	public unsafe static float worldPixelSize
	{
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 208, RefRangeEnd = 221, XrefRangeStart = 204, XrefRangeEnd = 208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_worldPixelSize_Public_Static_get_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	public unsafe static PixelPerfectCamera mainCamera
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 221, XrefRangeEnd = 246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_mainCamera_Public_Static_get_PixelPerfectCamera_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PixelPerfectCamera>(intPtr) : null;
		}
	}

	static PixelPerfect()
	{
		Il2CppClassPointerStore<PixelPerfect>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PixelPerfect");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelPerfect>.NativeClassPtr);
		NativeFieldInfoPtr_pixelsPerUnit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfect>.NativeClassPtr, "pixelsPerUnit");
		NativeFieldInfoPtr_mainCamera_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfect>.NativeClassPtr, "mainCamera_");
		NativeMethodInfoPtr_get_worldPixelSize_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfect>.NativeClassPtr, 100663331);
		NativeMethodInfoPtr_get_mainCamera_Public_Static_get_PixelPerfectCamera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfect>.NativeClassPtr, 100663332);
		NativeMethodInfoPtr_FitToGrid_Public_Static_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfect>.NativeClassPtr, 100663333);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 246, XrefRangeEnd = 252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 FitToGrid(Vector3 input, float gridSize = 0f)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&input);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gridSize;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FitToGrid_Public_Static_Vector3_Vector3_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public PixelPerfect(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
