using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class PixelPerfectObject : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_pixelPerfectCamera;

	private static readonly IntPtr NativeFieldInfoPtr_fitType;

	private static readonly IntPtr NativeFieldInfoPtr_parallaxLayer;

	private static readonly IntPtr NativeFieldInfoPtr_pixelScale;

	private static readonly IntPtr NativeFieldInfoPtr_runContinously;

	private static readonly IntPtr NativeFieldInfoPtr_useParentTransform;

	private static readonly IntPtr NativeFieldInfoPtr_displayGrid;

	private static readonly IntPtr NativeFieldInfoPtr_spriteOrigin;

	private static readonly IntPtr NativeFieldInfoPtr_fixedSpriteOrigin;

	private static readonly IntPtr NativeFieldInfoPtr_fixedSpriteCenter;

	private static readonly IntPtr NativeFieldInfoPtr_pixelCorrection;

	private static readonly IntPtr NativeMethodInfoPtr_get_pixelCompoundScale_Protected_get_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Protected_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPixelPerfect_Protected_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_FindPixelPerfectCamera_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPixelPerfectPosition_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPixelPerfectDepth_Private_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPixelPerfectScale_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTransformScaleFactor_Protected_Virtual_New_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPivotToCenter_Protected_Virtual_New_Vector2_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCenterToOrigin_Protected_Virtual_New_Vector2_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPivotToOrigin_Protected_Vector2_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe PixelPerfectCamera pixelPerfectCamera
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelPerfectCamera);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<PixelPerfectCamera>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelPerfectCamera)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pixelPerfectCamera));
		}
	}

	public unsafe PixelPerfectFitType fitType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitType);
			return *(PixelPerfectFitType*)num;
		}
		set
		{
			*(PixelPerfectFitType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitType)) = pixelPerfectFitType;
		}
	}

	public unsafe int parallaxLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parallaxLayer);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parallaxLayer)) = num;
		}
	}

	public unsafe int pixelScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelScale);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelScale)) = num;
		}
	}

	public unsafe bool runContinously
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_runContinously);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_runContinously)) = flag;
		}
	}

	public unsafe bool useParentTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useParentTransform);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useParentTransform)) = flag;
		}
	}

	public unsafe bool displayGrid
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_displayGrid);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_displayGrid)) = flag;
		}
	}

	public unsafe Vector2 spriteOrigin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteOrigin);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteOrigin)) = vector;
		}
	}

	public unsafe Vector2 fixedSpriteOrigin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fixedSpriteOrigin);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fixedSpriteOrigin)) = vector;
		}
	}

	public unsafe Vector2 fixedSpriteCenter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fixedSpriteCenter);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fixedSpriteCenter)) = vector;
		}
	}

	public unsafe Vector2 pixelCorrection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelCorrection);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelCorrection)) = vector;
		}
	}

	public unsafe float pixelCompoundScale
	{
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 297, RefRangeEnd = 298, XrefRangeStart = 287, XrefRangeEnd = 297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = null;
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_pixelCompoundScale_Protected_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	static PixelPerfectObject()
	{
		Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PixelPerfectObject");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr);
		NativeFieldInfoPtr_pixelPerfectCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "pixelPerfectCamera");
		NativeFieldInfoPtr_fitType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "fitType");
		NativeFieldInfoPtr_parallaxLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "parallaxLayer");
		NativeFieldInfoPtr_pixelScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "pixelScale");
		NativeFieldInfoPtr_runContinously = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "runContinously");
		NativeFieldInfoPtr_useParentTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "useParentTransform");
		NativeFieldInfoPtr_displayGrid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "displayGrid");
		NativeFieldInfoPtr_spriteOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "spriteOrigin");
		NativeFieldInfoPtr_fixedSpriteOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "fixedSpriteOrigin");
		NativeFieldInfoPtr_fixedSpriteCenter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "fixedSpriteCenter");
		NativeFieldInfoPtr_pixelCorrection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, "pixelCorrection");
		NativeMethodInfoPtr_get_pixelCompoundScale_Protected_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663339);
		NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663340);
		NativeMethodInfoPtr_LateUpdate_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663341);
		NativeMethodInfoPtr_SetPixelPerfect_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663342);
		NativeMethodInfoPtr_FindPixelPerfectCamera_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663343);
		NativeMethodInfoPtr_SetPixelPerfectPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663344);
		NativeMethodInfoPtr_GetPixelPerfectDepth_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663345);
		NativeMethodInfoPtr_SetPixelPerfectScale_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663346);
		NativeMethodInfoPtr_GetTransformScaleFactor_Protected_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663347);
		NativeMethodInfoPtr_GetPivotToCenter_Protected_Virtual_New_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663348);
		NativeMethodInfoPtr_GetCenterToOrigin_Protected_Virtual_New_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663349);
		NativeMethodInfoPtr_GetPivotToOrigin_Protected_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663350);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr, 100663351);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 298, XrefRangeEnd = 299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 299, XrefRangeEnd = 300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LateUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LateUpdate_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 316, RefRangeEnd = 319, XrefRangeStart = 300, XrefRangeEnd = 316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPixelPerfect()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPixelPerfect_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319, XrefRangeEnd = 333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FindPixelPerfectCamera()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FindPixelPerfectCamera_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 381, RefRangeEnd = 382, XrefRangeStart = 333, XrefRangeEnd = 381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPixelPerfectPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPixelPerfectPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 394, RefRangeEnd = 395, XrefRangeStart = 382, XrefRangeEnd = 394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetPixelPerfectDepth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPixelPerfectDepth_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 418, RefRangeEnd = 419, XrefRangeStart = 395, XrefRangeEnd = 418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPixelPerfectScale()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPixelPerfectScale_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 419, XrefRangeEnd = 437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual float GetTransformScaleFactor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetTransformScaleFactor_Protected_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(100)]
	[CachedScanResults(RefRangeStart = 439, RefRangeEnd = 539, XrefRangeStart = 437, XrefRangeEnd = 439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Vector2 GetPivotToCenter()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetPivotToCenter_Protected_Virtual_New_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(100)]
	[CachedScanResults(RefRangeStart = 439, RefRangeEnd = 539, XrefRangeStart = 439, XrefRangeEnd = 539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Vector2 GetCenterToOrigin()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetCenterToOrigin_Protected_Virtual_New_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Vector2 GetPivotToOrigin()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPivotToOrigin_Protected_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 539, XrefRangeEnd = 542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PixelPerfectObject()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PixelPerfectObject>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PixelPerfectObject(IntPtr pointer)
		: base(pointer)
	{
	}
}
