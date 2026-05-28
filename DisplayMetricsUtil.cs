using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

public static class DisplayMetricsUtil : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_maxScreenSizeForSmallScreen;

	private static readonly System.IntPtr NativeFieldInfoPtr_screenSizeInches;

	private static readonly System.IntPtr NativeFieldInfoPtr_isScreenSizeInitialized;

	private static readonly System.IntPtr NativeMethodInfoPtr_CalculatePhysicalScreen_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetScale_Public_Static_Vector3_UIElement_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PhysicalScreenSize_Public_Static_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMediumScreen_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsLargeScreen_Public_Static_Boolean_0;

	public unsafe static float maxScreenSizeForSmallScreen
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxScreenSizeForSmallScreen, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxScreenSizeForSmallScreen, (void*)(&num));
		}
	}

	public unsafe static float screenSizeInches
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_screenSizeInches, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_screenSizeInches, (void*)(&num));
		}
	}

	public unsafe static bool isScreenSizeInitialized
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isScreenSizeInitialized, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isScreenSizeInitialized, (void*)(&flag));
		}
	}

	static DisplayMetricsUtil()
	{
		Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DisplayMetricsUtil");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr);
		NativeFieldInfoPtr_maxScreenSizeForSmallScreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr, "maxScreenSizeForSmallScreen");
		NativeFieldInfoPtr_screenSizeInches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr, "screenSizeInches");
		NativeFieldInfoPtr_isScreenSizeInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr, "isScreenSizeInitialized");
		NativeMethodInfoPtr_CalculatePhysicalScreen_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr, 100682278);
		NativeMethodInfoPtr_GetScale_Public_Static_Vector3_UIElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr, 100682279);
		NativeMethodInfoPtr_PhysicalScreenSize_Public_Static_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr, 100682280);
		NativeMethodInfoPtr_IsMediumScreen_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr, 100682281);
		NativeMethodInfoPtr_IsLargeScreen_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayMetricsUtil>.NativeClassPtr, 100682282);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343309, XrefRangeEnd = 343323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CalculatePhysicalScreen()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CalculatePhysicalScreen_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 343335, RefRangeEnd = 343338, XrefRangeStart = 343323, XrefRangeEnd = 343335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 GetScale(UIElement uiElement)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&uiElement);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetScale_Public_Static_Vector3_UIElement_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343338, XrefRangeEnd = 343346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float PhysicalScreenSize()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PhysicalScreenSize_Public_Static_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 343350, RefRangeEnd = 343353, XrefRangeStart = 343346, XrefRangeEnd = 343350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsMediumScreen()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMediumScreen_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 343357, RefRangeEnd = 343360, XrefRangeStart = 343353, XrefRangeEnd = 343357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsLargeScreen()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsLargeScreen_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public DisplayMetricsUtil(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
