using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class WorldLighting : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_myGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_inverseMaskRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_inverseMaskImage;

	private static readonly IntPtr NativeFieldInfoPtr_darkImageImage;

	private static readonly IntPtr NativeFieldInfoPtr_followTransform;

	private static readonly IntPtr NativeFieldInfoPtr_offset;

	private static readonly IntPtr NativeFieldInfoPtr_wantedPosition;

	private static readonly IntPtr NativeFieldInfoPtr_viewportPosition;

	private static readonly IntPtr NativeFieldInfoPtr_wantedScale;

	private static readonly IntPtr NativeFieldInfoPtr_isLightCrystalStartTimeCooldownInited;

	private static readonly IntPtr NativeFieldInfoPtr_lightCrystalTimeStartCooldown;

	private static readonly IntPtr NativeFieldInfoPtr_lightCrystalTimeCooldown;

	private static readonly IntPtr NativeFieldInfoPtr_playerWearableLightCrystalTimeIncreasePercentage;

	private static readonly IntPtr NativeFieldInfoPtr_playerWearableScaleValueForInverseMaskAndPlayerGlow;

	private static readonly IntPtr NativeFieldInfoPtr_playerWearableScaleValueForInverseMaskAndPlayerGlowDarkerArea;

	private static readonly IntPtr NativeFieldInfoPtr_playerWearableDarknessAlphaDecreasePercentage;

	private static readonly IntPtr NativeFieldInfoPtr_lightCrystalScaleValueForInverseMaskAndPlayerGlow;

	private static readonly IntPtr NativeFieldInfoPtr_lightXResolution;

	private static readonly IntPtr NativeFieldInfoPtr_extraFarXResolution;

	private static readonly IntPtr NativeFieldInfoPtr_extraFarZoomInverseMaskScale;

	private static readonly IntPtr NativeFieldInfoPtr_darknessColor;

	private static readonly IntPtr NativeFieldInfoPtr_miningColorWithoutLightCrystals;

	private static readonly IntPtr NativeFieldInfoPtr_playerLightScale;

	private static readonly IntPtr NativeFieldInfoPtr_playerLightColor;

	private static readonly IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly IntPtr NativeFieldInfoPtr_aiEnemySpawnEffectAnimationPrefab;

	private static readonly IntPtr NativeFieldInfoPtr_aiEnemySpawnEffectAnimations;

	private static readonly IntPtr NativeFieldInfoPtr_aiEnemySpawnEffectAnimationsCount;

	private static readonly IntPtr NativeFieldInfoPtr_aiEnemySpawnEffectAnimationsCurrentIndex;

	private static readonly IntPtr NativeFieldInfoPtr_isAIEnemySpawnEffectAnimationsInited;

	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetExtraScaleValueForInverseMaskAndPlayerGlow_Private_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetExtraScaleValueForInverseMaskAndPlayerGlowDarkerArea_Private_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetWorldLighting_Public_Void_LightingType_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateByZoom_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateByPlayerWearable_Public_Void_LightingType_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerWearableValueForInverseMask_Private_Void_LightingType_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetStartValues_Public_Void_LightingType_0;

	private static readonly IntPtr NativeMethodInfoPtr_InitLightCrystalTimeStartCooldown_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateByCollectable_Public_Void_LightingType_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateByBreakBlock_Public_Void_LightingType_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetLightCrystalValueForInverseMask_Private_Void_LightingType_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetMaxLightCrystalTime_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetLightCrystalTimeLeft_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetLightCrystalTimeLeft_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_InitAIEnemySpawnEffectAnimations_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SpawnAIEnemySpawnEffectAnimation_Public_Void_AIEnemyMonoBehaviourBase_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe RectTransform myRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe GameObject myGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform inverseMaskRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inverseMaskRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inverseMaskRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Image inverseMaskImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inverseMaskImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inverseMaskImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image darkImageImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_darkImageImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_darkImageImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Transform followTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_followTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Vector3 offset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_offset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_offset)) = vector;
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

	public unsafe Vector2 viewportPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_viewportPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_viewportPosition)) = vector;
		}
	}

	public unsafe Vector3 wantedScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedScale);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedScale)) = vector;
		}
	}

	public unsafe bool isLightCrystalStartTimeCooldownInited
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLightCrystalStartTimeCooldownInited);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLightCrystalStartTimeCooldownInited)) = flag;
		}
	}

	public unsafe float lightCrystalTimeStartCooldown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightCrystalTimeStartCooldown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightCrystalTimeStartCooldown)) = num;
		}
	}

	public unsafe float lightCrystalTimeCooldown
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightCrystalTimeCooldown);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightCrystalTimeCooldown)) = num;
		}
	}

	public unsafe float playerWearableLightCrystalTimeIncreasePercentage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWearableLightCrystalTimeIncreasePercentage);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWearableLightCrystalTimeIncreasePercentage)) = num;
		}
	}

	public unsafe float playerWearableScaleValueForInverseMaskAndPlayerGlow
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWearableScaleValueForInverseMaskAndPlayerGlow);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWearableScaleValueForInverseMaskAndPlayerGlow)) = num;
		}
	}

	public unsafe float playerWearableScaleValueForInverseMaskAndPlayerGlowDarkerArea
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWearableScaleValueForInverseMaskAndPlayerGlowDarkerArea);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWearableScaleValueForInverseMaskAndPlayerGlowDarkerArea)) = num;
		}
	}

	public unsafe float playerWearableDarknessAlphaDecreasePercentage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWearableDarknessAlphaDecreasePercentage);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerWearableDarknessAlphaDecreasePercentage)) = num;
		}
	}

	public unsafe float lightCrystalScaleValueForInverseMaskAndPlayerGlow
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightCrystalScaleValueForInverseMaskAndPlayerGlow);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightCrystalScaleValueForInverseMaskAndPlayerGlow)) = num;
		}
	}

	public unsafe float lightXResolution
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightXResolution);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightXResolution)) = num;
		}
	}

	public unsafe float extraFarXResolution
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarXResolution);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarXResolution)) = num;
		}
	}

	public unsafe Il2CppStructArray<float> extraFarZoomInverseMaskScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarZoomInverseMaskScale);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_extraFarZoomInverseMaskScale)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color> darknessColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_darknessColor);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_darknessColor)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Color miningColorWithoutLightCrystals
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_miningColorWithoutLightCrystals);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_miningColorWithoutLightCrystals)) = color;
		}
	}

	public unsafe Il2CppStructArray<float> playerLightScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLightScale);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLightScale)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Color> playerLightColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLightColor);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLightColor)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe bool isStarted
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStarted);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStarted)) = flag;
		}
	}

	public unsafe GameObject aiEnemySpawnEffectAnimationPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnEffectAnimationPrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnEffectAnimationPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<AIEnemySpawnEffectAnimation> aiEnemySpawnEffectAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnEffectAnimations);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AIEnemySpawnEffectAnimation>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnEffectAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int aiEnemySpawnEffectAnimationsCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnEffectAnimationsCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnEffectAnimationsCount)) = num;
		}
	}

	public unsafe int aiEnemySpawnEffectAnimationsCurrentIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnEffectAnimationsCurrentIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemySpawnEffectAnimationsCurrentIndex)) = num;
		}
	}

	public unsafe bool isAIEnemySpawnEffectAnimationsInited
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAIEnemySpawnEffectAnimationsInited);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAIEnemySpawnEffectAnimationsInited)) = flag;
		}
	}

	static WorldLighting()
	{
		Il2CppClassPointerStore<WorldLighting>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldLighting");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr);
		NativeFieldInfoPtr_myRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "myRectTransform");
		NativeFieldInfoPtr_myGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "myGameObject");
		NativeFieldInfoPtr_inverseMaskRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "inverseMaskRectTransform");
		NativeFieldInfoPtr_inverseMaskImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "inverseMaskImage");
		NativeFieldInfoPtr_darkImageImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "darkImageImage");
		NativeFieldInfoPtr_followTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "followTransform");
		NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "offset");
		NativeFieldInfoPtr_wantedPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "wantedPosition");
		NativeFieldInfoPtr_viewportPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "viewportPosition");
		NativeFieldInfoPtr_wantedScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "wantedScale");
		NativeFieldInfoPtr_isLightCrystalStartTimeCooldownInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "isLightCrystalStartTimeCooldownInited");
		NativeFieldInfoPtr_lightCrystalTimeStartCooldown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "lightCrystalTimeStartCooldown");
		NativeFieldInfoPtr_lightCrystalTimeCooldown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "lightCrystalTimeCooldown");
		NativeFieldInfoPtr_playerWearableLightCrystalTimeIncreasePercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "playerWearableLightCrystalTimeIncreasePercentage");
		NativeFieldInfoPtr_playerWearableScaleValueForInverseMaskAndPlayerGlow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "playerWearableScaleValueForInverseMaskAndPlayerGlow");
		NativeFieldInfoPtr_playerWearableScaleValueForInverseMaskAndPlayerGlowDarkerArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "playerWearableScaleValueForInverseMaskAndPlayerGlowDarkerArea");
		NativeFieldInfoPtr_playerWearableDarknessAlphaDecreasePercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "playerWearableDarknessAlphaDecreasePercentage");
		NativeFieldInfoPtr_lightCrystalScaleValueForInverseMaskAndPlayerGlow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "lightCrystalScaleValueForInverseMaskAndPlayerGlow");
		NativeFieldInfoPtr_lightXResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "lightXResolution");
		NativeFieldInfoPtr_extraFarXResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "extraFarXResolution");
		NativeFieldInfoPtr_extraFarZoomInverseMaskScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "extraFarZoomInverseMaskScale");
		NativeFieldInfoPtr_darknessColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "darknessColor");
		NativeFieldInfoPtr_miningColorWithoutLightCrystals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "miningColorWithoutLightCrystals");
		NativeFieldInfoPtr_playerLightScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "playerLightScale");
		NativeFieldInfoPtr_playerLightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "playerLightColor");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_aiEnemySpawnEffectAnimationPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "aiEnemySpawnEffectAnimationPrefab");
		NativeFieldInfoPtr_aiEnemySpawnEffectAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "aiEnemySpawnEffectAnimations");
		NativeFieldInfoPtr_aiEnemySpawnEffectAnimationsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "aiEnemySpawnEffectAnimationsCount");
		NativeFieldInfoPtr_aiEnemySpawnEffectAnimationsCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "aiEnemySpawnEffectAnimationsCurrentIndex");
		NativeFieldInfoPtr_isAIEnemySpawnEffectAnimationsInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, "isAIEnemySpawnEffectAnimationsInited");
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676240);
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676241);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676242);
		NativeMethodInfoPtr_GetExtraScaleValueForInverseMaskAndPlayerGlow_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676243);
		NativeMethodInfoPtr_GetExtraScaleValueForInverseMaskAndPlayerGlowDarkerArea_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676244);
		NativeMethodInfoPtr_SetWorldLighting_Public_Void_LightingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676245);
		NativeMethodInfoPtr_UpdateByZoom_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676246);
		NativeMethodInfoPtr_UpdateByPlayerWearable_Public_Void_LightingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676247);
		NativeMethodInfoPtr_SetPlayerWearableValueForInverseMask_Private_Void_LightingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676248);
		NativeMethodInfoPtr_SetStartValues_Public_Void_LightingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676249);
		NativeMethodInfoPtr_InitLightCrystalTimeStartCooldown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676250);
		NativeMethodInfoPtr_UpdateByCollectable_Public_Void_LightingType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676251);
		NativeMethodInfoPtr_UpdateByBreakBlock_Public_Void_LightingType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676252);
		NativeMethodInfoPtr_SetLightCrystalValueForInverseMask_Private_Void_LightingType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676253);
		NativeMethodInfoPtr_GetMaxLightCrystalTime_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676254);
		NativeMethodInfoPtr_GetLightCrystalTimeLeft_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676255);
		NativeMethodInfoPtr_ResetLightCrystalTimeLeft_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676256);
		NativeMethodInfoPtr_InitAIEnemySpawnEffectAnimations_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676257);
		NativeMethodInfoPtr_SpawnAIEnemySpawnEffectAnimation_Public_Void_AIEnemyMonoBehaviourBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676258);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr, 100676259);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 204615, XrefRangeEnd = 204635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 204635, XrefRangeEnd = 204648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 204648, XrefRangeEnd = 204700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe float GetExtraScaleValueForInverseMaskAndPlayerGlow()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExtraScaleValueForInverseMaskAndPlayerGlow_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetExtraScaleValueForInverseMaskAndPlayerGlowDarkerArea()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExtraScaleValueForInverseMaskAndPlayerGlowDarkerArea_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 204716, RefRangeEnd = 204717, XrefRangeStart = 204700, XrefRangeEnd = 204716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWorldLighting(World.LightingType lightingType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&lightingType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWorldLighting_Public_Void_LightingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 204722, RefRangeEnd = 204729, XrefRangeStart = 204717, XrefRangeEnd = 204722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateByZoom()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateByZoom_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 204734, RefRangeEnd = 204735, XrefRangeStart = 204729, XrefRangeEnd = 204734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateByPlayerWearable(World.LightingType lightingType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&lightingType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateByPlayerWearable_Public_Void_LightingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 204786, RefRangeEnd = 204788, XrefRangeStart = 204735, XrefRangeEnd = 204786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerWearableValueForInverseMask(World.LightingType lightingType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&lightingType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerWearableValueForInverseMask_Private_Void_LightingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 204819, RefRangeEnd = 204822, XrefRangeStart = 204788, XrefRangeEnd = 204819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetStartValues(World.LightingType lightingType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&lightingType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetStartValues_Public_Void_LightingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void InitLightCrystalTimeStartCooldown()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitLightCrystalTimeStartCooldown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 204840, RefRangeEnd = 204845, XrefRangeStart = 204822, XrefRangeEnd = 204840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateByCollectable(World.LightingType lightingType, World.BlockType collectableBlockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&lightingType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &collectableBlockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateByCollectable_Public_Void_LightingType_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 204845, XrefRangeEnd = 204846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateByBreakBlock(World.LightingType lightingType, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&lightingType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateByBreakBlock_Public_Void_LightingType_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 204859, RefRangeEnd = 204860, XrefRangeStart = 204846, XrefRangeEnd = 204859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetLightCrystalValueForInverseMask(World.LightingType lightingType, World.BlockType collectableBlockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&lightingType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &collectableBlockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLightCrystalValueForInverseMask_Private_Void_LightingType_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 204860, XrefRangeEnd = 204864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetMaxLightCrystalTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMaxLightCrystalTime_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetLightCrystalTimeLeft()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLightCrystalTimeLeft_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void ResetLightCrystalTimeLeft()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetLightCrystalTimeLeft_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 204922, RefRangeEnd = 204923, XrefRangeStart = 204864, XrefRangeEnd = 204922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAIEnemySpawnEffectAnimations()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAIEnemySpawnEffectAnimations_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 204923, XrefRangeEnd = 204926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SpawnAIEnemySpawnEffectAnimation(AIEnemyMonoBehaviourBase aiEnemyMonoBehaviourBase)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aiEnemyMonoBehaviourBase);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SpawnAIEnemySpawnEffectAnimation_Public_Void_AIEnemyMonoBehaviourBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 204926, XrefRangeEnd = 204945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldLighting()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldLighting>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WorldLighting(IntPtr pointer)
		: base(pointer)
	{
	}
}
