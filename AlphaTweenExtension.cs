using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Prime31.ZestKit;
using TMPro;
using UnityEngine.UI;

public static class AlphaTweenExtension : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_TMPalphaTo_Public_Static_Void_TextMeshPro_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TMPalphaTo_Public_Static_Void_TextMeshProUGUI_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ImageAlphaTo_Public_Static_ITween_1_Single_Image_Single_Single_0;

	static AlphaTweenExtension()
	{
		Il2CppClassPointerStore<AlphaTweenExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AlphaTweenExtension");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AlphaTweenExtension>.NativeClassPtr);
		NativeMethodInfoPtr_TMPalphaTo_Public_Static_Void_TextMeshPro_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenExtension>.NativeClassPtr, 100681400);
		NativeMethodInfoPtr_TMPalphaTo_Public_Static_Void_TextMeshProUGUI_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenExtension>.NativeClassPtr, 100681401);
		NativeMethodInfoPtr_ImageAlphaTo_Public_Static_ITween_1_Single_Image_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenExtension>.NativeClassPtr, 100681402);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 326885, XrefRangeEnd = 326887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TMPalphaTo(this TextMeshPro self, float to, float duration = 0.15f)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)self);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &to;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &duration;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TMPalphaTo_Public_Static_Void_TextMeshPro_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe static void TMPalphaTo(this TextMeshProUGUI self, float to, float duration = 0.3f)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)self);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &to;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &duration;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TMPalphaTo_Public_Static_Void_TextMeshProUGUI_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 326895, RefRangeEnd = 326916, XrefRangeStart = 326887, XrefRangeEnd = 326895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ITween<float> ImageAlphaTo(this Image self, float to, float duration = 0.3f)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)self);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &to;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &duration;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ImageAlphaTo_Public_Static_ITween_1_Single_Image_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ITween<float>>(intPtr) : null;
	}

	public AlphaTweenExtension(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
