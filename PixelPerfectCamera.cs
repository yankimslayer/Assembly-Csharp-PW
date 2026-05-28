using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class PixelPerfectCamera : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_fitType;

	private static readonly IntPtr NativeFieldInfoPtr_targetPixelHeight;

	private static readonly IntPtr NativeFieldInfoPtr_parallaxLayerCount;

	private static readonly IntPtr NativeFieldInfoPtr_cameraZoom;

	private static readonly IntPtr NativeFieldInfoPtr_pixelatedPostProcessing;

	private static readonly IntPtr NativeFieldInfoPtr_heightError;

	private static readonly IntPtr NativeFieldInfoPtr_showGizmos;

	private static readonly IntPtr NativeFieldInfoPtr_subpixelOffset;

	private static readonly IntPtr NativeFieldInfoPtr_pixelZoomMode;

	private static readonly IntPtr NativeFieldInfoPtr_cameraOrigin;

	private static readonly IntPtr NativeFieldInfoPtr_fixedCameraOrigin;

	private static readonly IntPtr NativeFieldInfoPtr_pixelPerfectPosition;

	private static readonly IntPtr NativeFieldInfoPtr_regularPosition;

	private static readonly IntPtr NativeFieldInfoPtr_resolutionHeight;

	private static readonly IntPtr NativeFieldInfoPtr_camera_;

	private static readonly IntPtr NativeFieldInfoPtr_fitToPixelRoundY;

	private static readonly IntPtr NativeFieldInfoPtr_lastFitToPixelRoundY;

	private static readonly IntPtr NativeFieldInfoPtr_fitToPixelTemp1Y;

	private static readonly IntPtr NativeFieldInfoPtr_fitToPixelTemp2Y;

	private static readonly IntPtr NativeFieldInfoPtr_fitToPixelShakeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_lastFixedCameraOriginY;

	private static readonly IntPtr NativeFieldInfoPtr_fitToPixelFlag;

	private static readonly IntPtr NativeFieldInfoPtr_lastZoom;

	private static readonly IntPtr NativeMethodInfoPtr_get_normalCamera_Public_get_Camera_0;

	private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_OnPreRender_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_OnPostRender_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_CalculatePixelPerfectSize_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_CalculateZoomForClosestResolution_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_CalculatePixelPerfectPosition_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetKukouri_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_VectorToOrigin_Private_Vector2_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_FitToPixelPerfectGrid_Private_Vector2_Vector2_0;

	private static readonly IntPtr NativeMethodInfoPtr_MoveToPixelPerfectPosition_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_MoveBackToRegularPosition_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetParallaxLayerDepth_Public_Single_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetParallaxLayerScale_Public_Single_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetParallaxLayerColor_Private_Color_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCameraDepth_Private_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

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

	public unsafe int targetPixelHeight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetPixelHeight);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetPixelHeight)) = num;
		}
	}

	public unsafe int parallaxLayerCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parallaxLayerCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parallaxLayerCount)) = num;
		}
	}

	public unsafe int cameraZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraZoom)) = num;
		}
	}

	public unsafe bool pixelatedPostProcessing
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelatedPostProcessing);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelatedPostProcessing)) = flag;
		}
	}

	public unsafe int heightError
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_heightError);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_heightError)) = num;
		}
	}

	public unsafe bool showGizmos
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showGizmos);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showGizmos)) = flag;
		}
	}

	public unsafe Vector2 subpixelOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_subpixelOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_subpixelOffset)) = vector;
		}
	}

	public unsafe PixelPerfectZoomMode pixelZoomMode
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelZoomMode);
			return *(PixelPerfectZoomMode*)num;
		}
		set
		{
			*(PixelPerfectZoomMode*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelZoomMode)) = pixelPerfectZoomMode;
		}
	}

	public unsafe Vector2 cameraOrigin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraOrigin);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraOrigin)) = vector;
		}
	}

	public unsafe Vector2 fixedCameraOrigin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fixedCameraOrigin);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fixedCameraOrigin)) = vector;
		}
	}

	public unsafe Vector3 pixelPerfectPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelPerfectPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pixelPerfectPosition)) = vector;
		}
	}

	public unsafe Vector3 regularPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_regularPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_regularPosition)) = vector;
		}
	}

	public unsafe int resolutionHeight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_resolutionHeight);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_resolutionHeight)) = num;
		}
	}

	public unsafe Camera camera_
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_camera_);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Camera>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_camera_)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)camera));
		}
	}

	public unsafe int fitToPixelRoundY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelRoundY);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelRoundY)) = num;
		}
	}

	public unsafe int lastFitToPixelRoundY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastFitToPixelRoundY);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastFitToPixelRoundY)) = num;
		}
	}

	public unsafe int fitToPixelTemp1Y
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelTemp1Y);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelTemp1Y)) = num;
		}
	}

	public unsafe int fitToPixelTemp2Y
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelTemp2Y);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelTemp2Y)) = num;
		}
	}

	public unsafe int fitToPixelShakeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelShakeCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelShakeCounter)) = num;
		}
	}

	public unsafe float lastFixedCameraOriginY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastFixedCameraOriginY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastFixedCameraOriginY)) = num;
		}
	}

	public unsafe bool fitToPixelFlag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelFlag);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fitToPixelFlag)) = flag;
		}
	}

	public unsafe int lastZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastZoom)) = num;
		}
	}

	public unsafe Camera normalCamera
	{
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 554, RefRangeEnd = 563, XrefRangeStart = 542, XrefRangeEnd = 554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IntPtr* ptr = null;
			Unsafe.SkipInit(out IntPtr intPtr2);
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_normalCamera_Public_get_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Camera>(intPtr) : null;
		}
	}

	static PixelPerfectCamera()
	{
		Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PixelPerfectCamera");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr);
		NativeFieldInfoPtr_fitType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "fitType");
		NativeFieldInfoPtr_targetPixelHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "targetPixelHeight");
		NativeFieldInfoPtr_parallaxLayerCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "parallaxLayerCount");
		NativeFieldInfoPtr_cameraZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "cameraZoom");
		NativeFieldInfoPtr_pixelatedPostProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "pixelatedPostProcessing");
		NativeFieldInfoPtr_heightError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "heightError");
		NativeFieldInfoPtr_showGizmos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "showGizmos");
		NativeFieldInfoPtr_subpixelOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "subpixelOffset");
		NativeFieldInfoPtr_pixelZoomMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "pixelZoomMode");
		NativeFieldInfoPtr_cameraOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "cameraOrigin");
		NativeFieldInfoPtr_fixedCameraOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "fixedCameraOrigin");
		NativeFieldInfoPtr_pixelPerfectPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "pixelPerfectPosition");
		NativeFieldInfoPtr_regularPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "regularPosition");
		NativeFieldInfoPtr_resolutionHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "resolutionHeight");
		NativeFieldInfoPtr_camera_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "camera_");
		NativeFieldInfoPtr_fitToPixelRoundY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "fitToPixelRoundY");
		NativeFieldInfoPtr_lastFitToPixelRoundY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "lastFitToPixelRoundY");
		NativeFieldInfoPtr_fitToPixelTemp1Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "fitToPixelTemp1Y");
		NativeFieldInfoPtr_fitToPixelTemp2Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "fitToPixelTemp2Y");
		NativeFieldInfoPtr_fitToPixelShakeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "fitToPixelShakeCounter");
		NativeFieldInfoPtr_lastFixedCameraOriginY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "lastFixedCameraOriginY");
		NativeFieldInfoPtr_fitToPixelFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "fitToPixelFlag");
		NativeFieldInfoPtr_lastZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, "lastZoom");
		NativeMethodInfoPtr_get_normalCamera_Public_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663352);
		NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663353);
		NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663354);
		NativeMethodInfoPtr_OnPreRender_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663355);
		NativeMethodInfoPtr_OnPostRender_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663356);
		NativeMethodInfoPtr_CalculatePixelPerfectSize_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663357);
		NativeMethodInfoPtr_CalculateZoomForClosestResolution_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663358);
		NativeMethodInfoPtr_CalculatePixelPerfectPosition_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663359);
		NativeMethodInfoPtr_ResetKukouri_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663360);
		NativeMethodInfoPtr_VectorToOrigin_Private_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663361);
		NativeMethodInfoPtr_FitToPixelPerfectGrid_Private_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663362);
		NativeMethodInfoPtr_MoveToPixelPerfectPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663363);
		NativeMethodInfoPtr_MoveBackToRegularPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663364);
		NativeMethodInfoPtr_GetParallaxLayerDepth_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663365);
		NativeMethodInfoPtr_GetParallaxLayerScale_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663366);
		NativeMethodInfoPtr_GetParallaxLayerColor_Private_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663367);
		NativeMethodInfoPtr_GetCameraDepth_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663368);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr, 100663369);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563, XrefRangeEnd = 564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564, XrefRangeEnd = 566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LateUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 566, XrefRangeEnd = 570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnPreRender()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnPreRender_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 570, XrefRangeEnd = 574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnPostRender()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnPostRender_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 600, RefRangeEnd = 606, XrefRangeStart = 574, XrefRangeEnd = 600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CalculatePixelPerfectSize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CalculatePixelPerfectSize_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 622, RefRangeEnd = 623, XrefRangeStart = 606, XrefRangeEnd = 622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CalculateZoomForClosestResolution()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CalculateZoomForClosestResolution_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 684, RefRangeEnd = 687, XrefRangeStart = 623, XrefRangeEnd = 684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CalculatePixelPerfectPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CalculatePixelPerfectPosition_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ResetKukouri()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetKukouri_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 699, RefRangeEnd = 702, XrefRangeStart = 687, XrefRangeEnd = 699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 VectorToOrigin(int parallaxLayer = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&parallaxLayer);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_VectorToOrigin_Private_Vector2_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702, XrefRangeEnd = 716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 FitToPixelPerfectGrid(Vector2 vector)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&vector);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FitToPixelPerfectGrid_Private_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MoveToPixelPerfectPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveToPixelPerfectPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MoveBackToRegularPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveBackToRegularPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 716, XrefRangeEnd = 717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetParallaxLayerDepth(int parallaxLayerIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&parallaxLayerIndex);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetParallaxLayerDepth_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetParallaxLayerScale(int parallaxLayerIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&parallaxLayerIndex);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetParallaxLayerScale_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 717, XrefRangeEnd = 718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Color GetParallaxLayerColor(int parallaxLayerIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&parallaxLayerIndex);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetParallaxLayerColor_Private_Color_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 722, RefRangeEnd = 725, XrefRangeStart = 718, XrefRangeEnd = 722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetCameraDepth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCameraDepth_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725, XrefRangeEnd = 732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PixelPerfectCamera()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PixelPerfectCamera>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PixelPerfectCamera(IntPtr pointer)
		: base(pointer)
	{
	}
}
