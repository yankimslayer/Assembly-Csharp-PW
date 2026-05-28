using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using UnityEngine;

[StructLayout(LayoutKind.Explicit)]
public struct HueSaturationBrightnessTint
{
	private static readonly System.IntPtr NativeFieldInfoPtr_hue;

	private static readonly System.IntPtr NativeFieldInfoPtr_saturation;

	private static readonly System.IntPtr NativeFieldInfoPtr_brightness;

	private static readonly System.IntPtr NativeFieldInfoPtr_tintR;

	private static readonly System.IntPtr NativeFieldInfoPtr_tintG;

	private static readonly System.IntPtr NativeFieldInfoPtr_tintB;

	private static readonly System.IntPtr NativeFieldInfoPtr_tintA;

	private static readonly System.IntPtr NativeFieldInfoPtr_baseColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_baseColorMultiplier;

	private static readonly System.IntPtr NativeFieldInfoPtr_tintColor;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Color32_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Single_Single_Single_Single_Color32_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_HueSaturationBrightnessTint_HueSaturationBrightnessTint_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_HueSaturationBrightnessTint_HueSaturationBrightnessTint_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetTintColor_Public_Void_Color_0;

	[FieldOffset(0)]
	public int hue;

	[FieldOffset(4)]
	public int saturation;

	[FieldOffset(8)]
	public int brightness;

	[FieldOffset(12)]
	public float tintR;

	[FieldOffset(16)]
	public float tintG;

	[FieldOffset(20)]
	public float tintB;

	[FieldOffset(24)]
	public float tintA;

	[FieldOffset(28)]
	public Color32 baseColor;

	[FieldOffset(32)]
	public float baseColorMultiplier;

	[FieldOffset(36)]
	public Color tintColor;

	static HueSaturationBrightnessTint()
	{
		Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "HueSaturationBrightnessTint");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr);
		NativeFieldInfoPtr_hue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "hue");
		NativeFieldInfoPtr_saturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "saturation");
		NativeFieldInfoPtr_brightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "brightness");
		NativeFieldInfoPtr_tintR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "tintR");
		NativeFieldInfoPtr_tintG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "tintG");
		NativeFieldInfoPtr_tintB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "tintB");
		NativeFieldInfoPtr_tintA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "tintA");
		NativeFieldInfoPtr_baseColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "baseColor");
		NativeFieldInfoPtr_baseColorMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "baseColorMultiplier");
		NativeFieldInfoPtr_tintColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, "tintColor");
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, 100667142);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Color32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, 100667143);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Single_Single_Single_Single_Color32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, 100667144);
		NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_HueSaturationBrightnessTint_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, 100667145);
		NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_HueSaturationBrightnessTint_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, 100667146);
		NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, 100667147);
		NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, 100667148);
		NativeMethodInfoPtr_SetTintColor_Public_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, 100667149);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 67945, RefRangeEnd = 67951, XrefRangeStart = 67896, XrefRangeEnd = 67945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe HueSaturationBrightnessTint(string input)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe HueSaturationBrightnessTint(int hue, int sat, int bright, Color32 baseColor, float baseColorMultiplier)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&hue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &sat;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &bright;
		*(Color32**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &baseColor;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &baseColorMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Color32_Single_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe HueSaturationBrightnessTint(int hue, int sat, int bright, float r, float g, float b, float a, Color32 baseColor, float baseColorMultiplier)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[9];
		*ptr = (nint)(&hue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &sat;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &bright;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &r;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &g;
		*(float**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &b;
		*(float**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &a;
		*(Color32**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &baseColor;
		*(float**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &baseColorMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Single_Single_Single_Single_Color32_Single_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe static bool operator ==(HueSaturationBrightnessTint h1, HueSaturationBrightnessTint h2)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&h1);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &h2;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_HueSaturationBrightnessTint_HueSaturationBrightnessTint_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool operator !=(HueSaturationBrightnessTint h1, HueSaturationBrightnessTint h2)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&h1);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &h2;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_HueSaturationBrightnessTint_HueSaturationBrightnessTint_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 67951, XrefRangeEnd = 67959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Equals(Il2CppSystem.Object obj)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 67959, XrefRangeEnd = 67963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override int GetHashCode()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetTintColor(Color newTintColor)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newTintColor);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTintColor_Public_Void_Color_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public unsafe Il2CppSystem.Object BoxIl2CppObject()
	{
		return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HueSaturationBrightnessTint>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
	}
}
