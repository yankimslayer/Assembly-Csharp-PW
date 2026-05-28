using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class KukouriCamera : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly IntPtr NativeFieldInfoPtr_pixelPerfectCamera;

	private static readonly IntPtr NativeFieldInfoPtr_isZooming;

	private static readonly IntPtr NativeFieldInfoPtr_targetTransform;

	private static readonly IntPtr NativeFieldInfoPtr_widthOrthographicSize;

	private static readonly IntPtr NativeFieldInfoPtr_yOffsetLerp;

	private static readonly IntPtr NativeFieldInfoPtr_minYOffsetInventoryControl;

	private static readonly IntPtr NativeFieldInfoPtr_maxYOffsetInventoryControl;

	private static readonly IntPtr NativeFieldInfoPtr_minYOffsetLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_blackBordersLeftOffset;

	private static readonly IntPtr NativeFieldInfoPtr_blackBordersRightOffset;

	private static readonly IntPtr NativeFieldInfoPtr_wantedPosition;

	private static readonly IntPtr NativeFieldInfoPtr_wantedOffset;

	private static readonly IntPtr NativeFieldInfoPtr_jetRaceCameraXOffsetPercentage;

	private static readonly IntPtr NativeFieldInfoPtr_useMaxMinZoom;

	private static readonly IntPtr NativeFieldInfoPtr_maxZoom;

	private static readonly IntPtr NativeFieldInfoPtr_defaultZoom;

	private static readonly IntPtr NativeFieldInfoPtr_minZoom;

	private static readonly IntPtr NativeFieldInfoPtr_maxZoomBlockCount;

	private static readonly IntPtr NativeFieldInfoPtr_minZoomBlockCount;

	private static readonly IntPtr NativeFieldInfoPtr_maxZoomValue;

	private static readonly IntPtr NativeFieldInfoPtr_minZoomValue;

	private static readonly IntPtr NativeFieldInfoPtr_nearZoom;

	private static readonly IntPtr NativeFieldInfoPtr_normalZoom;

	private static readonly IntPtr NativeFieldInfoPtr_farZoom;

	private static readonly IntPtr NativeFieldInfoPtr_extraFarZoom;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundZoomBlockCount;

	private static readonly IntPtr NativeFieldInfoPtr_nearZoomBlockCount;

	private static readonly IntPtr NativeFieldInfoPtr_normalZoomBlockCount;

	private static readonly IntPtr NativeFieldInfoPtr_farZoomBlockCount;

	private static readonly IntPtr NativeFieldInfoPtr_extraFarZoomBlockCount;

	private static readonly IntPtr NativeFieldInfoPtr_nearZoomValue;

	private static readonly IntPtr NativeFieldInfoPtr_normalZoomValue;

	private static readonly IntPtr NativeFieldInfoPtr_farZoomValue;

	private static readonly IntPtr NativeFieldInfoPtr_extraFarZoomValue;

	private static readonly IntPtr NativeFieldInfoPtr_blockSize;

	private static readonly IntPtr NativeFieldInfoPtr_myOldPosition;

	private static readonly IntPtr NativeFieldInfoPtr_targetOldPosition;

	private static readonly IntPtr NativeFieldInfoPtr_lerpRate;

	private static readonly IntPtr NativeFieldInfoPtr_shoulUpdateParallax;

	private static readonly IntPtr NativeFieldInfoPtr_levelEditorPanSpeedExtraFar;

	private static readonly IntPtr NativeFieldInfoPtr_levelEditorPanSpeedFar;

	private static readonly IntPtr NativeFieldInfoPtr_levelEditorPanSpeedNormal;

	private static readonly IntPtr NativeFieldInfoPtr_levelEditorPanSpeedNear;

	private static readonly IntPtr NativeFieldInfoPtr_levelEditorPanSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_levelEditorLastTouchCount;

	private static readonly IntPtr NativeFieldInfoPtr_levelEditorTouchLastPosition;

	private static readonly IntPtr NativeFieldInfoPtr_levelEditorTouchDeltaPosition;

	private static readonly IntPtr NativeFieldInfoPtr_isMovingLevelEditorCamera;

	private static readonly IntPtr NativeFieldInfoPtr_cameraZoomLevel;

	private static readonly IntPtr NativeFieldInfoPtr_zoomValue;

	private static readonly IntPtr NativeFieldInfoPtr_originalBackgroundCameraOrthographicSize;

	private static readonly IntPtr NativeFieldInfoPtr_mouseScrollWheelRotationZoomSpeed;

	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetWantedZoomLevel_Private_Int32_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetWantedBackgroundZoomLevel_Private_Int32_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetPixelPerfectZoomLevel_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetZoomLevel_Public_CameraZoomLevel_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetMaxZoom_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetMinZoom_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraPosition_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_InitCameraParallax_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ForceUpdatePosition_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SuperSmoothLerp_Private_Void_Vector3_Vector3_Vector3_Single_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateZoomByZoomValue_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ZoomIn_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ZoomOut_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ChangeZoomLevel_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_ChangeZoomLevel_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ZoomHelper_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetZoomValueTo_Public_Void_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetZoomLevelTo_Public_Void_CameraZoomLevel_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetBackgroundCameraOrthographicSize_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCameraOffsetsX_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCameraOffsetY_Public_Void_Single_Single_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_CheckCameraBounds_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Transform myTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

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

	public unsafe bool isZooming
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isZooming);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isZooming)) = flag;
		}
	}

	public unsafe Transform targetTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe float widthOrthographicSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_widthOrthographicSize);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_widthOrthographicSize)) = num;
		}
	}

	public unsafe float yOffsetLerp
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_yOffsetLerp);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_yOffsetLerp)) = num;
		}
	}

	public unsafe static float minYOffsetInventoryControl
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minYOffsetInventoryControl, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minYOffsetInventoryControl, (void*)(&num));
		}
	}

	public unsafe static float maxYOffsetInventoryControl
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxYOffsetInventoryControl, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxYOffsetInventoryControl, (void*)(&num));
		}
	}

	public unsafe static float minYOffsetLerpValue
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minYOffsetLerpValue, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minYOffsetLerpValue, (void*)(&num));
		}
	}

	public unsafe float blackBordersLeftOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackBordersLeftOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackBordersLeftOffset)) = num;
		}
	}

	public unsafe float blackBordersRightOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackBordersRightOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackBordersRightOffset)) = num;
		}
	}

	public unsafe Vector3 wantedPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedPosition)) = vector;
		}
	}

	public unsafe Vector3 wantedOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedOffset)) = vector;
		}
	}

	public unsafe float jetRaceCameraXOffsetPercentage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCameraXOffsetPercentage);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jetRaceCameraXOffsetPercentage)) = num;
		}
	}

	public unsafe static bool useMaxMinZoom
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_useMaxMinZoom, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_useMaxMinZoom, (void*)(&flag));
		}
	}

	public unsafe int maxZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxZoom)) = num;
		}
	}

	public unsafe int defaultZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultZoom)) = num;
		}
	}

	public unsafe int minZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minZoom)) = num;
		}
	}

	public unsafe int maxZoomBlockCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxZoomBlockCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxZoomBlockCount)) = num;
		}
	}

	public unsafe int minZoomBlockCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minZoomBlockCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minZoomBlockCount)) = num;
		}
	}

	public unsafe float maxZoomValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxZoomValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxZoomValue)) = num;
		}
	}

	public unsafe float minZoomValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minZoomValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minZoomValue)) = num;
		}
	}

	public unsafe int nearZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearZoom)) = num;
		}
	}

	public unsafe int normalZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalZoom)) = num;
		}
	}

	public unsafe int farZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_farZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_farZoom)) = num;
		}
	}

	public unsafe int extraFarZoom
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarZoom);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarZoom)) = num;
		}
	}

	public unsafe int backgroundZoomBlockCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundZoomBlockCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundZoomBlockCount)) = num;
		}
	}

	public unsafe int nearZoomBlockCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearZoomBlockCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearZoomBlockCount)) = num;
		}
	}

	public unsafe int normalZoomBlockCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalZoomBlockCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalZoomBlockCount)) = num;
		}
	}

	public unsafe int farZoomBlockCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_farZoomBlockCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_farZoomBlockCount)) = num;
		}
	}

	public unsafe int extraFarZoomBlockCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarZoomBlockCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarZoomBlockCount)) = num;
		}
	}

	public unsafe float nearZoomValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearZoomValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nearZoomValue)) = num;
		}
	}

	public unsafe float normalZoomValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalZoomValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalZoomValue)) = num;
		}
	}

	public unsafe float farZoomValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_farZoomValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_farZoomValue)) = num;
		}
	}

	public unsafe float extraFarZoomValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarZoomValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarZoomValue)) = num;
		}
	}

	public unsafe int blockSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSize);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSize)) = num;
		}
	}

	public unsafe Vector3 myOldPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myOldPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myOldPosition)) = vector;
		}
	}

	public unsafe Vector3 targetOldPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetOldPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetOldPosition)) = vector;
		}
	}

	public unsafe float lerpRate
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lerpRate);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lerpRate)) = num;
		}
	}

	public unsafe bool shoulUpdateParallax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shoulUpdateParallax);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shoulUpdateParallax)) = flag;
		}
	}

	public unsafe float levelEditorPanSpeedExtraFar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeedExtraFar);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeedExtraFar)) = num;
		}
	}

	public unsafe float levelEditorPanSpeedFar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeedFar);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeedFar)) = num;
		}
	}

	public unsafe float levelEditorPanSpeedNormal
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeedNormal);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeedNormal)) = num;
		}
	}

	public unsafe float levelEditorPanSpeedNear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeedNear);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeedNear)) = num;
		}
	}

	public unsafe float levelEditorPanSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorPanSpeed)) = num;
		}
	}

	public unsafe int levelEditorLastTouchCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorLastTouchCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorLastTouchCount)) = num;
		}
	}

	public unsafe Vector2 levelEditorTouchLastPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorTouchLastPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorTouchLastPosition)) = vector;
		}
	}

	public unsafe Vector2 levelEditorTouchDeltaPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorTouchDeltaPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_levelEditorTouchDeltaPosition)) = vector;
		}
	}

	public unsafe bool isMovingLevelEditorCamera
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isMovingLevelEditorCamera);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isMovingLevelEditorCamera)) = flag;
		}
	}

	public unsafe CameraZoomLevel cameraZoomLevel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraZoomLevel);
			return *(CameraZoomLevel*)num;
		}
		set
		{
			*(CameraZoomLevel*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cameraZoomLevel)) = cameraZoomLevel;
		}
	}

	public unsafe float zoomValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_zoomValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_zoomValue)) = num;
		}
	}

	public unsafe float originalBackgroundCameraOrthographicSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_originalBackgroundCameraOrthographicSize);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_originalBackgroundCameraOrthographicSize)) = num;
		}
	}

	public unsafe float mouseScrollWheelRotationZoomSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mouseScrollWheelRotationZoomSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mouseScrollWheelRotationZoomSpeed)) = num;
		}
	}

	static KukouriCamera()
	{
		Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "KukouriCamera");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_pixelPerfectCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "pixelPerfectCamera");
		NativeFieldInfoPtr_isZooming = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "isZooming");
		NativeFieldInfoPtr_targetTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "targetTransform");
		NativeFieldInfoPtr_widthOrthographicSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "widthOrthographicSize");
		NativeFieldInfoPtr_yOffsetLerp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "yOffsetLerp");
		NativeFieldInfoPtr_minYOffsetInventoryControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "minYOffsetInventoryControl");
		NativeFieldInfoPtr_maxYOffsetInventoryControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "maxYOffsetInventoryControl");
		NativeFieldInfoPtr_minYOffsetLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "minYOffsetLerpValue");
		NativeFieldInfoPtr_blackBordersLeftOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "blackBordersLeftOffset");
		NativeFieldInfoPtr_blackBordersRightOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "blackBordersRightOffset");
		NativeFieldInfoPtr_wantedPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "wantedPosition");
		NativeFieldInfoPtr_wantedOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "wantedOffset");
		NativeFieldInfoPtr_jetRaceCameraXOffsetPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "jetRaceCameraXOffsetPercentage");
		NativeFieldInfoPtr_useMaxMinZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "useMaxMinZoom");
		NativeFieldInfoPtr_maxZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "maxZoom");
		NativeFieldInfoPtr_defaultZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "defaultZoom");
		NativeFieldInfoPtr_minZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "minZoom");
		NativeFieldInfoPtr_maxZoomBlockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "maxZoomBlockCount");
		NativeFieldInfoPtr_minZoomBlockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "minZoomBlockCount");
		NativeFieldInfoPtr_maxZoomValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "maxZoomValue");
		NativeFieldInfoPtr_minZoomValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "minZoomValue");
		NativeFieldInfoPtr_nearZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "nearZoom");
		NativeFieldInfoPtr_normalZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "normalZoom");
		NativeFieldInfoPtr_farZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "farZoom");
		NativeFieldInfoPtr_extraFarZoom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "extraFarZoom");
		NativeFieldInfoPtr_backgroundZoomBlockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "backgroundZoomBlockCount");
		NativeFieldInfoPtr_nearZoomBlockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "nearZoomBlockCount");
		NativeFieldInfoPtr_normalZoomBlockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "normalZoomBlockCount");
		NativeFieldInfoPtr_farZoomBlockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "farZoomBlockCount");
		NativeFieldInfoPtr_extraFarZoomBlockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "extraFarZoomBlockCount");
		NativeFieldInfoPtr_nearZoomValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "nearZoomValue");
		NativeFieldInfoPtr_normalZoomValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "normalZoomValue");
		NativeFieldInfoPtr_farZoomValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "farZoomValue");
		NativeFieldInfoPtr_extraFarZoomValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "extraFarZoomValue");
		NativeFieldInfoPtr_blockSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "blockSize");
		NativeFieldInfoPtr_myOldPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "myOldPosition");
		NativeFieldInfoPtr_targetOldPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "targetOldPosition");
		NativeFieldInfoPtr_lerpRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "lerpRate");
		NativeFieldInfoPtr_shoulUpdateParallax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "shoulUpdateParallax");
		NativeFieldInfoPtr_levelEditorPanSpeedExtraFar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "levelEditorPanSpeedExtraFar");
		NativeFieldInfoPtr_levelEditorPanSpeedFar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "levelEditorPanSpeedFar");
		NativeFieldInfoPtr_levelEditorPanSpeedNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "levelEditorPanSpeedNormal");
		NativeFieldInfoPtr_levelEditorPanSpeedNear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "levelEditorPanSpeedNear");
		NativeFieldInfoPtr_levelEditorPanSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "levelEditorPanSpeed");
		NativeFieldInfoPtr_levelEditorLastTouchCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "levelEditorLastTouchCount");
		NativeFieldInfoPtr_levelEditorTouchLastPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "levelEditorTouchLastPosition");
		NativeFieldInfoPtr_levelEditorTouchDeltaPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "levelEditorTouchDeltaPosition");
		NativeFieldInfoPtr_isMovingLevelEditorCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "isMovingLevelEditorCamera");
		NativeFieldInfoPtr_cameraZoomLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "cameraZoomLevel");
		NativeFieldInfoPtr_zoomValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "zoomValue");
		NativeFieldInfoPtr_originalBackgroundCameraOrthographicSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "originalBackgroundCameraOrthographicSize");
		NativeFieldInfoPtr_mouseScrollWheelRotationZoomSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, "mouseScrollWheelRotationZoomSpeed");
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665840);
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665841);
		NativeMethodInfoPtr_GetWantedZoomLevel_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665842);
		NativeMethodInfoPtr_GetWantedBackgroundZoomLevel_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665843);
		NativeMethodInfoPtr_GetPixelPerfectZoomLevel_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665844);
		NativeMethodInfoPtr_GetZoomLevel_Public_CameraZoomLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665845);
		NativeMethodInfoPtr_GetMaxZoom_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665846);
		NativeMethodInfoPtr_GetMinZoom_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665847);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665848);
		NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665849);
		NativeMethodInfoPtr_UpdateCameraPosition_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665850);
		NativeMethodInfoPtr_InitCameraParallax_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665851);
		NativeMethodInfoPtr_ForceUpdatePosition_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665852);
		NativeMethodInfoPtr_SuperSmoothLerp_Private_Void_Vector3_Vector3_Vector3_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665853);
		NativeMethodInfoPtr_UpdateZoomByZoomValue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665854);
		NativeMethodInfoPtr_ZoomIn_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665855);
		NativeMethodInfoPtr_ZoomOut_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665856);
		NativeMethodInfoPtr_ChangeZoomLevel_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665857);
		NativeMethodInfoPtr_ChangeZoomLevel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665858);
		NativeMethodInfoPtr_ZoomHelper_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665859);
		NativeMethodInfoPtr_SetZoomValueTo_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665860);
		NativeMethodInfoPtr_SetZoomLevelTo_Public_Void_CameraZoomLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665861);
		NativeMethodInfoPtr_SetBackgroundCameraOrthographicSize_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665862);
		NativeMethodInfoPtr_SetCameraOffsetsX_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665863);
		NativeMethodInfoPtr_SetCameraOffsetY_Public_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665864);
		NativeMethodInfoPtr_CheckCameraBounds_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665865);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr, 100665866);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29664, XrefRangeEnd = 29668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29668, XrefRangeEnd = 29724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 29729, RefRangeEnd = 29737, XrefRangeStart = 29724, XrefRangeEnd = 29729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetWantedZoomLevel(int blockCount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&blockCount);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWantedZoomLevel_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29737, XrefRangeEnd = 29742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetWantedBackgroundZoomLevel(int blockCount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&blockCount);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWantedBackgroundZoomLevel_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetPixelPerfectZoomLevel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPixelPerfectZoomLevel_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 29746, RefRangeEnd = 29748, XrefRangeStart = 29742, XrefRangeEnd = 29746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CameraZoomLevel GetZoomLevel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetZoomLevel_Public_CameraZoomLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CameraZoomLevel*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetMaxZoom()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMaxZoom_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetMinZoom()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMinZoom_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29748, XrefRangeEnd = 29794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29794, XrefRangeEnd = 29824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FixedUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29843, RefRangeEnd = 29844, XrefRangeStart = 29824, XrefRangeEnd = 29843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateCameraPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateCameraPosition_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29845, RefRangeEnd = 29846, XrefRangeStart = 29844, XrefRangeEnd = 29845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitCameraParallax()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitCameraParallax_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 29931, RefRangeEnd = 29937, XrefRangeStart = 29846, XrefRangeEnd = 29931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForceUpdatePosition(bool doForceLoop)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&doForceLoop);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceUpdatePosition_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 29938, RefRangeEnd = 29940, XrefRangeStart = 29937, XrefRangeEnd = 29938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SuperSmoothLerp(Vector3 x0, Vector3 y0, Vector3 yt, float t, float k)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[5];
		*ptr = (nint)(&x0);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &y0;
		*(Vector3**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &yt;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &t;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &k;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SuperSmoothLerp_Private_Void_Vector3_Vector3_Vector3_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29948, RefRangeEnd = 29949, XrefRangeStart = 29940, XrefRangeEnd = 29948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateZoomByZoomValue()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateZoomByZoomValue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29964, RefRangeEnd = 29965, XrefRangeStart = 29949, XrefRangeEnd = 29964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ZoomIn()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ZoomIn_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29980, RefRangeEnd = 29981, XrefRangeStart = 29965, XrefRangeEnd = 29980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ZoomOut()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ZoomOut_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29981, XrefRangeEnd = 29996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangeZoomLevel(int zoom)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&zoom);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangeZoomLevel_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 29996, XrefRangeEnd = 30016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ChangeZoomLevel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangeZoomLevel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 30119, RefRangeEnd = 30123, XrefRangeStart = 30016, XrefRangeEnd = 30119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ZoomHelper()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ZoomHelper_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 30148, RefRangeEnd = 30150, XrefRangeStart = 30123, XrefRangeEnd = 30148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetZoomValueTo(float value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetZoomValueTo_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 30181, RefRangeEnd = 30183, XrefRangeStart = 30150, XrefRangeEnd = 30181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetZoomLevelTo(CameraZoomLevel cameraZoomLevel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&cameraZoomLevel);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetZoomLevelTo_Public_Void_CameraZoomLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 30189, RefRangeEnd = 30194, XrefRangeStart = 30183, XrefRangeEnd = 30189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBackgroundCameraOrthographicSize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBackgroundCameraOrthographicSize_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 30202, RefRangeEnd = 30204, XrefRangeStart = 30194, XrefRangeEnd = 30202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCameraOffsetsX()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCameraOffsetsX_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 30204, XrefRangeEnd = 30207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCameraOffsetY(float lerpValue, float min = 2.3f, float max = -2.3f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&lerpValue);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &min;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &max;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCameraOffsetY_Public_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 30221, RefRangeEnd = 30224, XrefRangeStart = 30207, XrefRangeEnd = 30221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckCameraBounds()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckCameraBounds_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 30224, XrefRangeEnd = 30229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe KukouriCamera()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KukouriCamera>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public KukouriCamera(IntPtr pointer)
		: base(pointer)
	{
	}
}
