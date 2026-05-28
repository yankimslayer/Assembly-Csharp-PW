using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlphaTweenableMenu : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_useAlphaTween;

	private static readonly System.IntPtr NativeFieldInfoPtr_tweenDuration;

	private static readonly System.IntPtr NativeFieldInfoPtr_imageComponents;

	private static readonly System.IntPtr NativeFieldInfoPtr_imageInitialAlphas;

	private static readonly System.IntPtr NativeFieldInfoPtr_tmpComponents;

	private static readonly System.IntPtr NativeFieldInfoPtr_tmpInitialAlphas;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentAlpha;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_Image_Il2CppReferenceArray_1_TextMeshProUGUI_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetupGenericAlphaTweenableMenuComponent_Public_Static_AlphaTweenableMenu_Transform_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UseAlphaTween_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AlphaTweenItems_Private_Void_Single_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetAlphas_Public_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TweenIfRequired_Public_Void_Boolean_0;

	public unsafe bool useAlphaTween
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useAlphaTween);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useAlphaTween)) = flag;
		}
	}

	public unsafe float tweenDuration
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenDuration);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenDuration)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<Image> imageComponents
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_imageComponents);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_imageComponents)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<float> imageInitialAlphas
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_imageInitialAlphas);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_imageInitialAlphas)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TextMeshProUGUI> tmpComponents
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tmpComponents);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextMeshProUGUI>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tmpComponents)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<float> tmpInitialAlphas
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tmpInitialAlphas);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tmpInitialAlphas)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float currentAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAlpha)) = num;
		}
	}

	static AlphaTweenableMenu()
	{
		Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AlphaTweenableMenu");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr);
		NativeFieldInfoPtr_useAlphaTween = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, "useAlphaTween");
		NativeFieldInfoPtr_tweenDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, "tweenDuration");
		NativeFieldInfoPtr_imageComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, "imageComponents");
		NativeFieldInfoPtr_imageInitialAlphas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, "imageInitialAlphas");
		NativeFieldInfoPtr_tmpComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, "tmpComponents");
		NativeFieldInfoPtr_tmpInitialAlphas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, "tmpInitialAlphas");
		NativeFieldInfoPtr_currentAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, "currentAlpha");
		NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_Image_Il2CppReferenceArray_1_TextMeshProUGUI_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, 100679640);
		NativeMethodInfoPtr_SetupGenericAlphaTweenableMenuComponent_Public_Static_AlphaTweenableMenu_Transform_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, 100679641);
		NativeMethodInfoPtr_UseAlphaTween_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, 100679642);
		NativeMethodInfoPtr_AlphaTweenItems_Private_Void_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, 100679643);
		NativeMethodInfoPtr_SetAlphas_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, 100679644);
		NativeMethodInfoPtr_TweenIfRequired_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr, 100679645);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 286998, RefRangeEnd = 286999, XrefRangeStart = 286991, XrefRangeEnd = 286998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AlphaTweenableMenu(Il2CppReferenceArray<Image> imageComponents, Il2CppReferenceArray<TextMeshProUGUI> tmpComponents, float duration, float initialAlpha)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AlphaTweenableMenu>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)imageComponents);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tmpComponents);
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &duration;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &initialAlpha;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_Image_Il2CppReferenceArray_1_TextMeshProUGUI_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 287009, RefRangeEnd = 287023, XrefRangeStart = 286999, XrefRangeEnd = 287009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AlphaTweenableMenu SetupGenericAlphaTweenableMenuComponent(Transform uiElementParent, float fadeDuration, float initialAlpha = 1f)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)uiElementParent);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fadeDuration;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &initialAlpha;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetupGenericAlphaTweenableMenuComponent_Public_Static_AlphaTweenableMenu_Transform_Single_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AlphaTweenableMenu>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe void UseAlphaTween()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UseAlphaTween_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 287034, RefRangeEnd = 287049, XrefRangeStart = 287023, XrefRangeEnd = 287034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AlphaTweenItems(float newAlpha, bool doInstant = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&newAlpha);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &doInstant;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AlphaTweenItems_Private_Void_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 287068, RefRangeEnd = 287087, XrefRangeStart = 287049, XrefRangeEnd = 287068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAlphas(float newAlpha)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newAlpha);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAlphas_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287087, XrefRangeEnd = 287090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void TweenIfRequired(bool hide)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&hide);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TweenIfRequired_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AlphaTweenableMenu(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
