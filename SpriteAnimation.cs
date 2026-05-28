using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

public class SpriteAnimation : MonoBehaviour
{
	public enum SpriteAnimationType
	{
		None,
		LightWithNoise,
		Basic,
		Effect,
		SteadyLight,
		FadeInOut,
		EffectRandomCooldown,
		BasicNotLooping,
		EffectRandomCooldownWithFadeAndPosition,
		Dice,
		Trap,
		Door,
		Ghost,
		Firefly,
		ButterflyDay,
		ButterflyNight,
		WarningLight
	}

	private static readonly IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly IntPtr NativeFieldInfoPtr_myGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_myParticleSystem;

	private static readonly IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly IntPtr NativeFieldInfoPtr_isShadowStarted;

	private static readonly IntPtr NativeFieldInfoPtr_spriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_parentSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_centerShadowSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_rightShadowSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_bottomShadowSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_cornerShadowSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_blockType;

	private static readonly IntPtr NativeFieldInfoPtr_itemID;

	private static readonly IntPtr NativeFieldInfoPtr_tempBlockType;

	private static readonly IntPtr NativeFieldInfoPtr_mapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_blockDirection;

	private static readonly IntPtr NativeFieldInfoPtr_sprites;

	private static readonly IntPtr NativeFieldInfoPtr_centerShadowSprites;

	private static readonly IntPtr NativeFieldInfoPtr_centerShadowOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_rightShadowSprites;

	private static readonly IntPtr NativeFieldInfoPtr_rightShadowOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_bottomShadowSprites;

	private static readonly IntPtr NativeFieldInfoPtr_bottomShadowOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_cornerShadowSprites;

	private static readonly IntPtr NativeFieldInfoPtr_cornerShadowOffsets;

	private static readonly IntPtr NativeFieldInfoPtr_animationSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_isCenterShadowSprites;

	private static readonly IntPtr NativeFieldInfoPtr_isRightShadowSprites;

	private static readonly IntPtr NativeFieldInfoPtr_isBottomShadowSprites;

	private static readonly IntPtr NativeFieldInfoPtr_isCornerShadowSprites;

	private static readonly IntPtr NativeFieldInfoPtr_isPlaying;

	private static readonly IntPtr NativeFieldInfoPtr_useFixedUpdate;

	private static readonly IntPtr NativeFieldInfoPtr_timer;

	private static readonly IntPtr NativeFieldInfoPtr_frameIndex;

	private static readonly IntPtr NativeFieldInfoPtr_startTimer;

	private static readonly IntPtr NativeFieldInfoPtr_startFrameIndex;

	private static readonly IntPtr NativeFieldInfoPtr_fireTrapLightColor;

	private static readonly IntPtr NativeFieldInfoPtr_spriteAnimationType;

	private static readonly IntPtr NativeFieldInfoPtr_originalSpriteAnimationType;

	private static readonly IntPtr NativeFieldInfoPtr_noiseLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_spriteOriginalColor;

	private static readonly IntPtr NativeFieldInfoPtr_spriteColor;

	private static readonly IntPtr NativeFieldInfoPtr_noiseXValue;

	private static readonly IntPtr NativeFieldInfoPtr_noiseSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_originalSpriteMinAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_originalSpriteMaxAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_spriteMinAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_spriteMaxAlpha;

	private static readonly IntPtr NativeFieldInfoPtr_doEntrancePortalLightAlphaAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_entrancePortalLightAlphaAnimationFlag;

	private static readonly IntPtr NativeFieldInfoPtr_entrancePortalLightAlphaAnimationSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_entrancePortalLightAlphaMinValue;

	private static readonly IntPtr NativeFieldInfoPtr_entrancePortalLightAlphaMaxValue;

	private static readonly IntPtr NativeFieldInfoPtr_teslaSphereLightAlphaMinValue;

	private static readonly IntPtr NativeFieldInfoPtr_teslaSphereLightAlphaMaxValue;

	private static readonly IntPtr NativeFieldInfoPtr_teslaSphereNoiseSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_spriteAlphaInSteadyLight;

	private static readonly IntPtr NativeFieldInfoPtr_spriteAlphaFadeSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_randomCooldownTime;

	private static readonly IntPtr NativeFieldInfoPtr_randomCooldownCounter;

	private static readonly IntPtr NativeFieldInfoPtr_fixedUpdateCounterInAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_cooldownFixedUpdateCount;

	private static readonly IntPtr NativeFieldInfoPtr_cooldownFixedUpdateCounter;

	private static readonly IntPtr NativeFieldInfoPtr_maxLoopCount;

	private static readonly IntPtr NativeFieldInfoPtr_loopCounter;

	private static readonly IntPtr NativeFieldInfoPtr_pingPongLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_pingPongColor;

	private static readonly IntPtr NativeFieldInfoPtr_randomEffectPosition;

	private static readonly IntPtr NativeFieldInfoPtr_minEffectPositionOffset;

	private static readonly IntPtr NativeFieldInfoPtr_maxEffectPositionOffset;

	private static readonly IntPtr NativeFieldInfoPtr_moveUpDownSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_moveUpDownSinLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_moveUpDownLocalPosition;

	private static readonly IntPtr NativeFieldInfoPtr_moveUpDownLocalPositionMin;

	private static readonly IntPtr NativeFieldInfoPtr_moveUpDownLocalPositionMax;

	private static readonly IntPtr NativeFieldInfoPtr_moveRightLeftSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_moveRightLeftSinLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_moveRightLeftLocalPosition;

	private static readonly IntPtr NativeFieldInfoPtr_moveRightLeftLocalPositionMin;

	private static readonly IntPtr NativeFieldInfoPtr_moveRightLeftLocalPositionMax;

	private static readonly IntPtr NativeFieldInfoPtr_moveUpDownRightLeftRandomizeMultiplierMin;

	private static readonly IntPtr NativeFieldInfoPtr_moveUpDownRightLeftRandomizeMultiplierMax;

	private static readonly IntPtr NativeFieldInfoPtr_startDiceSpeedChangeWhenFramesAreOver;

	private static readonly IntPtr NativeFieldInfoPtr_diceMinSpeedFactor;

	private static readonly IntPtr NativeFieldInfoPtr_isClosingDoor;

	private static readonly IntPtr NativeFieldInfoPtr_callOpenAfterTouchDelayDeactivation;

	private static readonly IntPtr NativeFieldInfoPtr_lightGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_lightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_ouijaBoardText;

	private static readonly IntPtr NativeFieldInfoPtr_isNetherExitOpen;

	private static readonly IntPtr NativeFieldInfoPtr_netherExitKeyCount;

	private static readonly IntPtr NativeFieldInfoPtr_basicSpriteAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_warningLightOffset;

	private static readonly IntPtr NativeFieldInfoPtr_beamMapPoints;

	private static readonly IntPtr NativeFieldInfoPtr_oldBeamMapPoints;

	private static readonly IntPtr NativeFieldInfoPtr_isDamageActivatedInThisLoop;

	private static readonly IntPtr NativeFieldInfoPtr_skipTrapVisual;

	private static readonly IntPtr NativeFieldInfoPtr_trapProjectiles;

	private static readonly IntPtr NativeFieldInfoPtr_foundFreeTrapPorjectile;

	private static readonly IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShadowStart_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_BlockType_Int32_Vector2i_BlockDirection_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_StartAnimation_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DoParticleSystem_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateParticleSystem_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateParticleSystem_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateEntrancePortal_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_CloseDoor_Public_Void_BlockType_BlockDirection_0;

	private static readonly IntPtr NativeMethodInfoPtr_StopAnimation_Public_Void_Boolean_BlockType_BlockDirection_0;

	private static readonly IntPtr NativeMethodInfoPtr_SyncTrap_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTimer_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetFrameIndex_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetLoopPercentage_Public_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetOuijaBoardText_Public_Void_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetIsNetherExitOpen_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetNetherExitKeyCount_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateTrapProjectile_Public_Void_Vector2i_0;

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

	public unsafe ParticleSystem myParticleSystem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myParticleSystem);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myParticleSystem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)particleSystem));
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

	public unsafe bool isShadowStarted
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isShadowStarted);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isShadowStarted)) = flag;
		}
	}

	public unsafe SpriteRenderer spriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer parentSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer centerShadowSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerShadowSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerShadowSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer rightShadowSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightShadowSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightShadowSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer bottomShadowSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomShadowSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomShadowSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer cornerShadowSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerShadowSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerShadowSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe World.BlockType blockType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType);
			return *(World.BlockType*)num;
		}
		set
		{
			*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType)) = blockType;
		}
	}

	public unsafe int itemID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemID);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemID)) = num;
		}
	}

	public unsafe World.BlockType tempBlockType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempBlockType);
			return *(World.BlockType*)num;
		}
		set
		{
			*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempBlockType)) = blockType;
		}
	}

	public unsafe Vector2i mapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPoint)) = vector2i;
		}
	}

	public unsafe BlockDirection blockDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockDirection);
			return *(BlockDirection*)num;
		}
		set
		{
			*(BlockDirection*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockDirection)) = blockDirection;
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> sprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> centerShadowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerShadowSprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerShadowSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> centerShadowOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerShadowOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerShadowOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> rightShadowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightShadowSprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightShadowSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> rightShadowOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightShadowOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightShadowOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> bottomShadowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomShadowSprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomShadowSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> bottomShadowOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomShadowOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomShadowOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> cornerShadowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerShadowSprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerShadowSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> cornerShadowOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerShadowOffsets);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerShadowOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float animationSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationSpeed)) = num;
		}
	}

	public unsafe bool isCenterShadowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCenterShadowSprites);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCenterShadowSprites)) = flag;
		}
	}

	public unsafe bool isRightShadowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isRightShadowSprites);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isRightShadowSprites)) = flag;
		}
	}

	public unsafe bool isBottomShadowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBottomShadowSprites);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBottomShadowSprites)) = flag;
		}
	}

	public unsafe bool isCornerShadowSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCornerShadowSprites);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCornerShadowSprites)) = flag;
		}
	}

	public unsafe bool isPlaying
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isPlaying);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isPlaying)) = flag;
		}
	}

	public unsafe bool useFixedUpdate
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useFixedUpdate);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useFixedUpdate)) = flag;
		}
	}

	public unsafe float timer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timer);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timer)) = num;
		}
	}

	public unsafe int frameIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameIndex)) = num;
		}
	}

	public unsafe float startTimer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTimer);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTimer)) = num;
		}
	}

	public unsafe int startFrameIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startFrameIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startFrameIndex)) = num;
		}
	}

	public unsafe Color fireTrapLightColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireTrapLightColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireTrapLightColor)) = color;
		}
	}

	public unsafe SpriteAnimationType spriteAnimationType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteAnimationType);
			return *(SpriteAnimationType*)num;
		}
		set
		{
			*(SpriteAnimationType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteAnimationType)) = spriteAnimationType;
		}
	}

	public unsafe SpriteAnimationType originalSpriteAnimationType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_originalSpriteAnimationType);
			return *(SpriteAnimationType*)num;
		}
		set
		{
			*(SpriteAnimationType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_originalSpriteAnimationType)) = spriteAnimationType;
		}
	}

	public unsafe float noiseLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noiseLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noiseLerpValue)) = num;
		}
	}

	public unsafe Color spriteOriginalColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteOriginalColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteOriginalColor)) = color;
		}
	}

	public unsafe Color spriteColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteColor)) = color;
		}
	}

	public unsafe float noiseXValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noiseXValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noiseXValue)) = num;
		}
	}

	public unsafe float noiseSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noiseSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_noiseSpeed)) = num;
		}
	}

	public unsafe float originalSpriteMinAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_originalSpriteMinAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_originalSpriteMinAlpha)) = num;
		}
	}

	public unsafe float originalSpriteMaxAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_originalSpriteMaxAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_originalSpriteMaxAlpha)) = num;
		}
	}

	public unsafe float spriteMinAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteMinAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteMinAlpha)) = num;
		}
	}

	public unsafe float spriteMaxAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteMaxAlpha);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteMaxAlpha)) = num;
		}
	}

	public unsafe bool doEntrancePortalLightAlphaAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doEntrancePortalLightAlphaAnimation);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doEntrancePortalLightAlphaAnimation)) = flag;
		}
	}

	public unsafe bool entrancePortalLightAlphaAnimationFlag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalLightAlphaAnimationFlag);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalLightAlphaAnimationFlag)) = flag;
		}
	}

	public unsafe float entrancePortalLightAlphaAnimationSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalLightAlphaAnimationSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalLightAlphaAnimationSpeed)) = num;
		}
	}

	public unsafe float entrancePortalLightAlphaMinValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalLightAlphaMinValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalLightAlphaMinValue)) = num;
		}
	}

	public unsafe float entrancePortalLightAlphaMaxValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalLightAlphaMaxValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_entrancePortalLightAlphaMaxValue)) = num;
		}
	}

	public unsafe float teslaSphereLightAlphaMinValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_teslaSphereLightAlphaMinValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_teslaSphereLightAlphaMinValue)) = num;
		}
	}

	public unsafe float teslaSphereLightAlphaMaxValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_teslaSphereLightAlphaMaxValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_teslaSphereLightAlphaMaxValue)) = num;
		}
	}

	public unsafe float teslaSphereNoiseSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_teslaSphereNoiseSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_teslaSphereNoiseSpeed)) = num;
		}
	}

	public unsafe float spriteAlphaInSteadyLight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteAlphaInSteadyLight);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteAlphaInSteadyLight)) = num;
		}
	}

	public unsafe float spriteAlphaFadeSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteAlphaFadeSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteAlphaFadeSpeed)) = num;
		}
	}

	public unsafe float randomCooldownTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomCooldownTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomCooldownTime)) = num;
		}
	}

	public unsafe float randomCooldownCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomCooldownCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomCooldownCounter)) = num;
		}
	}

	public unsafe int fixedUpdateCounterInAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fixedUpdateCounterInAnimation);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fixedUpdateCounterInAnimation)) = num;
		}
	}

	public unsafe int cooldownFixedUpdateCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownFixedUpdateCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownFixedUpdateCount)) = num;
		}
	}

	public unsafe int cooldownFixedUpdateCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownFixedUpdateCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownFixedUpdateCounter)) = num;
		}
	}

	public unsafe int maxLoopCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxLoopCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxLoopCount)) = num;
		}
	}

	public unsafe int loopCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loopCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loopCounter)) = num;
		}
	}

	public unsafe float pingPongLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pingPongLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pingPongLerpValue)) = num;
		}
	}

	public unsafe Color pingPongColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pingPongColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pingPongColor)) = color;
		}
	}

	public unsafe Vector2 randomEffectPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomEffectPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomEffectPosition)) = vector;
		}
	}

	public unsafe Vector2i minEffectPositionOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minEffectPositionOffset);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minEffectPositionOffset)) = vector2i;
		}
	}

	public unsafe Vector2i maxEffectPositionOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxEffectPositionOffset);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxEffectPositionOffset)) = vector2i;
		}
	}

	public unsafe float moveUpDownSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownSpeed)) = num;
		}
	}

	public unsafe float moveUpDownSinLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownSinLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownSinLerpValue)) = num;
		}
	}

	public unsafe Vector3 moveUpDownLocalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownLocalPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownLocalPosition)) = vector;
		}
	}

	public unsafe Vector3 moveUpDownLocalPositionMin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownLocalPositionMin);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownLocalPositionMin)) = vector;
		}
	}

	public unsafe Vector3 moveUpDownLocalPositionMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownLocalPositionMax);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownLocalPositionMax)) = vector;
		}
	}

	public unsafe float moveRightLeftSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftSpeed)) = num;
		}
	}

	public unsafe float moveRightLeftSinLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftSinLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftSinLerpValue)) = num;
		}
	}

	public unsafe Vector3 moveRightLeftLocalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftLocalPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftLocalPosition)) = vector;
		}
	}

	public unsafe Vector3 moveRightLeftLocalPositionMin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftLocalPositionMin);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftLocalPositionMin)) = vector;
		}
	}

	public unsafe Vector3 moveRightLeftLocalPositionMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftLocalPositionMax);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveRightLeftLocalPositionMax)) = vector;
		}
	}

	public unsafe float moveUpDownRightLeftRandomizeMultiplierMin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownRightLeftRandomizeMultiplierMin);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownRightLeftRandomizeMultiplierMin)) = num;
		}
	}

	public unsafe float moveUpDownRightLeftRandomizeMultiplierMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownRightLeftRandomizeMultiplierMax);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveUpDownRightLeftRandomizeMultiplierMax)) = num;
		}
	}

	public unsafe int startDiceSpeedChangeWhenFramesAreOver
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDiceSpeedChangeWhenFramesAreOver);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDiceSpeedChangeWhenFramesAreOver)) = num;
		}
	}

	public unsafe float diceMinSpeedFactor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_diceMinSpeedFactor);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_diceMinSpeedFactor)) = num;
		}
	}

	public unsafe bool isClosingDoor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isClosingDoor);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isClosingDoor)) = flag;
		}
	}

	public unsafe bool callOpenAfterTouchDelayDeactivation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_callOpenAfterTouchDelayDeactivation);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_callOpenAfterTouchDelayDeactivation)) = flag;
		}
	}

	public unsafe GameObject lightGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe SpriteRenderer lightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe string ouijaBoardText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ouijaBoardText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ouijaBoardText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe bool isNetherExitOpen
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isNetherExitOpen);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isNetherExitOpen)) = flag;
		}
	}

	public unsafe int netherExitKeyCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherExitKeyCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_netherExitKeyCount)) = num;
		}
	}

	public unsafe SpriteAnimation basicSpriteAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_basicSpriteAnimation);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteAnimation>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_basicSpriteAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteAnimation));
		}
	}

	public unsafe float warningLightOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_warningLightOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_warningLightOffset)) = num;
		}
	}

	public unsafe List<Vector2i> beamMapPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_beamMapPoints);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_beamMapPoints)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe List<Vector2i> oldBeamMapPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_oldBeamMapPoints);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_oldBeamMapPoints)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe bool isDamageActivatedInThisLoop
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isDamageActivatedInThisLoop);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isDamageActivatedInThisLoop)) = flag;
		}
	}

	public unsafe bool skipTrapVisual
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skipTrapVisual);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skipTrapVisual)) = flag;
		}
	}

	public unsafe List<TrapProjectile> trapProjectiles
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_trapProjectiles);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<TrapProjectile>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_trapProjectiles)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe bool foundFreeTrapPorjectile
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_foundFreeTrapPorjectile);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_foundFreeTrapPorjectile)) = flag;
		}
	}

	static SpriteAnimation()
	{
		Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SpriteAnimation");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_myGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "myGameObject");
		NativeFieldInfoPtr_myParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "myParticleSystem");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_isShadowStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isShadowStarted");
		NativeFieldInfoPtr_spriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "spriteRenderer");
		NativeFieldInfoPtr_parentSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "parentSpriteRenderer");
		NativeFieldInfoPtr_centerShadowSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "centerShadowSpriteRenderer");
		NativeFieldInfoPtr_rightShadowSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "rightShadowSpriteRenderer");
		NativeFieldInfoPtr_bottomShadowSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "bottomShadowSpriteRenderer");
		NativeFieldInfoPtr_cornerShadowSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "cornerShadowSpriteRenderer");
		NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "blockType");
		NativeFieldInfoPtr_itemID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "itemID");
		NativeFieldInfoPtr_tempBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "tempBlockType");
		NativeFieldInfoPtr_mapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "mapPoint");
		NativeFieldInfoPtr_blockDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "blockDirection");
		NativeFieldInfoPtr_sprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "sprites");
		NativeFieldInfoPtr_centerShadowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "centerShadowSprites");
		NativeFieldInfoPtr_centerShadowOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "centerShadowOffsets");
		NativeFieldInfoPtr_rightShadowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "rightShadowSprites");
		NativeFieldInfoPtr_rightShadowOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "rightShadowOffsets");
		NativeFieldInfoPtr_bottomShadowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "bottomShadowSprites");
		NativeFieldInfoPtr_bottomShadowOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "bottomShadowOffsets");
		NativeFieldInfoPtr_cornerShadowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "cornerShadowSprites");
		NativeFieldInfoPtr_cornerShadowOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "cornerShadowOffsets");
		NativeFieldInfoPtr_animationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "animationSpeed");
		NativeFieldInfoPtr_isCenterShadowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isCenterShadowSprites");
		NativeFieldInfoPtr_isRightShadowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isRightShadowSprites");
		NativeFieldInfoPtr_isBottomShadowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isBottomShadowSprites");
		NativeFieldInfoPtr_isCornerShadowSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isCornerShadowSprites");
		NativeFieldInfoPtr_isPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isPlaying");
		NativeFieldInfoPtr_useFixedUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "useFixedUpdate");
		NativeFieldInfoPtr_timer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "timer");
		NativeFieldInfoPtr_frameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "frameIndex");
		NativeFieldInfoPtr_startTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "startTimer");
		NativeFieldInfoPtr_startFrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "startFrameIndex");
		NativeFieldInfoPtr_fireTrapLightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "fireTrapLightColor");
		NativeFieldInfoPtr_spriteAnimationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "spriteAnimationType");
		NativeFieldInfoPtr_originalSpriteAnimationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "originalSpriteAnimationType");
		NativeFieldInfoPtr_noiseLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "noiseLerpValue");
		NativeFieldInfoPtr_spriteOriginalColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "spriteOriginalColor");
		NativeFieldInfoPtr_spriteColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "spriteColor");
		NativeFieldInfoPtr_noiseXValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "noiseXValue");
		NativeFieldInfoPtr_noiseSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "noiseSpeed");
		NativeFieldInfoPtr_originalSpriteMinAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "originalSpriteMinAlpha");
		NativeFieldInfoPtr_originalSpriteMaxAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "originalSpriteMaxAlpha");
		NativeFieldInfoPtr_spriteMinAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "spriteMinAlpha");
		NativeFieldInfoPtr_spriteMaxAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "spriteMaxAlpha");
		NativeFieldInfoPtr_doEntrancePortalLightAlphaAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "doEntrancePortalLightAlphaAnimation");
		NativeFieldInfoPtr_entrancePortalLightAlphaAnimationFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "entrancePortalLightAlphaAnimationFlag");
		NativeFieldInfoPtr_entrancePortalLightAlphaAnimationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "entrancePortalLightAlphaAnimationSpeed");
		NativeFieldInfoPtr_entrancePortalLightAlphaMinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "entrancePortalLightAlphaMinValue");
		NativeFieldInfoPtr_entrancePortalLightAlphaMaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "entrancePortalLightAlphaMaxValue");
		NativeFieldInfoPtr_teslaSphereLightAlphaMinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "teslaSphereLightAlphaMinValue");
		NativeFieldInfoPtr_teslaSphereLightAlphaMaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "teslaSphereLightAlphaMaxValue");
		NativeFieldInfoPtr_teslaSphereNoiseSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "teslaSphereNoiseSpeed");
		NativeFieldInfoPtr_spriteAlphaInSteadyLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "spriteAlphaInSteadyLight");
		NativeFieldInfoPtr_spriteAlphaFadeSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "spriteAlphaFadeSpeed");
		NativeFieldInfoPtr_randomCooldownTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "randomCooldownTime");
		NativeFieldInfoPtr_randomCooldownCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "randomCooldownCounter");
		NativeFieldInfoPtr_fixedUpdateCounterInAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "fixedUpdateCounterInAnimation");
		NativeFieldInfoPtr_cooldownFixedUpdateCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "cooldownFixedUpdateCount");
		NativeFieldInfoPtr_cooldownFixedUpdateCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "cooldownFixedUpdateCounter");
		NativeFieldInfoPtr_maxLoopCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "maxLoopCount");
		NativeFieldInfoPtr_loopCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "loopCounter");
		NativeFieldInfoPtr_pingPongLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "pingPongLerpValue");
		NativeFieldInfoPtr_pingPongColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "pingPongColor");
		NativeFieldInfoPtr_randomEffectPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "randomEffectPosition");
		NativeFieldInfoPtr_minEffectPositionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "minEffectPositionOffset");
		NativeFieldInfoPtr_maxEffectPositionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "maxEffectPositionOffset");
		NativeFieldInfoPtr_moveUpDownSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveUpDownSpeed");
		NativeFieldInfoPtr_moveUpDownSinLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveUpDownSinLerpValue");
		NativeFieldInfoPtr_moveUpDownLocalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveUpDownLocalPosition");
		NativeFieldInfoPtr_moveUpDownLocalPositionMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveUpDownLocalPositionMin");
		NativeFieldInfoPtr_moveUpDownLocalPositionMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveUpDownLocalPositionMax");
		NativeFieldInfoPtr_moveRightLeftSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveRightLeftSpeed");
		NativeFieldInfoPtr_moveRightLeftSinLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveRightLeftSinLerpValue");
		NativeFieldInfoPtr_moveRightLeftLocalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveRightLeftLocalPosition");
		NativeFieldInfoPtr_moveRightLeftLocalPositionMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveRightLeftLocalPositionMin");
		NativeFieldInfoPtr_moveRightLeftLocalPositionMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveRightLeftLocalPositionMax");
		NativeFieldInfoPtr_moveUpDownRightLeftRandomizeMultiplierMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveUpDownRightLeftRandomizeMultiplierMin");
		NativeFieldInfoPtr_moveUpDownRightLeftRandomizeMultiplierMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "moveUpDownRightLeftRandomizeMultiplierMax");
		NativeFieldInfoPtr_startDiceSpeedChangeWhenFramesAreOver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "startDiceSpeedChangeWhenFramesAreOver");
		NativeFieldInfoPtr_diceMinSpeedFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "diceMinSpeedFactor");
		NativeFieldInfoPtr_isClosingDoor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isClosingDoor");
		NativeFieldInfoPtr_callOpenAfterTouchDelayDeactivation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "callOpenAfterTouchDelayDeactivation");
		NativeFieldInfoPtr_lightGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "lightGameObject");
		NativeFieldInfoPtr_lightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "lightSpriteRenderer");
		NativeFieldInfoPtr_ouijaBoardText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "ouijaBoardText");
		NativeFieldInfoPtr_isNetherExitOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isNetherExitOpen");
		NativeFieldInfoPtr_netherExitKeyCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "netherExitKeyCount");
		NativeFieldInfoPtr_basicSpriteAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "basicSpriteAnimation");
		NativeFieldInfoPtr_warningLightOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "warningLightOffset");
		NativeFieldInfoPtr_beamMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "beamMapPoints");
		NativeFieldInfoPtr_oldBeamMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "oldBeamMapPoints");
		NativeFieldInfoPtr_isDamageActivatedInThisLoop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "isDamageActivatedInThisLoop");
		NativeFieldInfoPtr_skipTrapVisual = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "skipTrapVisual");
		NativeFieldInfoPtr_trapProjectiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "trapProjectiles");
		NativeFieldInfoPtr_foundFreeTrapPorjectile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, "foundFreeTrapPorjectile");
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665672);
		NativeMethodInfoPtr_ShadowStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665673);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665674);
		NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665675);
		NativeMethodInfoPtr_Init_Public_Void_BlockType_Int32_Vector2i_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665676);
		NativeMethodInfoPtr_StartAnimation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665677);
		NativeMethodInfoPtr_DoParticleSystem_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665678);
		NativeMethodInfoPtr_ActivateParticleSystem_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665679);
		NativeMethodInfoPtr_DeactivateParticleSystem_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665680);
		NativeMethodInfoPtr_ActivateEntrancePortal_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665681);
		NativeMethodInfoPtr_CloseDoor_Public_Void_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665682);
		NativeMethodInfoPtr_StopAnimation_Public_Void_Boolean_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665683);
		NativeMethodInfoPtr_SyncTrap_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665684);
		NativeMethodInfoPtr_GetTimer_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665685);
		NativeMethodInfoPtr_GetFrameIndex_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665686);
		NativeMethodInfoPtr_GetLoopPercentage_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665687);
		NativeMethodInfoPtr_SetOuijaBoardText_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665688);
		NativeMethodInfoPtr_SetIsNetherExitOpen_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665689);
		NativeMethodInfoPtr_SetNetherExitKeyCount_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665690);
		NativeMethodInfoPtr_ActivateTrapProjectile_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665691);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr, 100665692);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27031, RefRangeEnd = 27032, XrefRangeStart = 26996, XrefRangeEnd = 27031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27109, RefRangeEnd = 27110, XrefRangeStart = 27032, XrefRangeEnd = 27109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShadowStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShadowStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27110, XrefRangeEnd = 27365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27365, XrefRangeEnd = 27588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FixedUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 27595, RefRangeEnd = 27598, XrefRangeStart = 27588, XrefRangeEnd = 27595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init(World.BlockType blockType, int itemID, Vector2i mapPoint, BlockDirection blockDirection, bool useAlternativeSprites)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[5];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &itemID;
		*(Vector2i**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &mapPoint;
		*(BlockDirection**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &useAlternativeSprites;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Void_BlockType_Int32_Vector2i_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27686, RefRangeEnd = 27688, XrefRangeStart = 27598, XrefRangeEnd = 27686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartAnimation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27688, XrefRangeEnd = 27691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoParticleSystem_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27691, XrefRangeEnd = 27702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateParticleSystem_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27702, XrefRangeEnd = 27713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateParticleSystem_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ActivateEntrancePortal()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateEntrancePortal_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27827, RefRangeEnd = 27828, XrefRangeStart = 27713, XrefRangeEnd = 27827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CloseDoor(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CloseDoor_Public_Void_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27842, RefRangeEnd = 27843, XrefRangeStart = 27828, XrefRangeEnd = 27842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopAnimation(bool useAlternativeSprites, World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&useAlternativeSprites);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		*(BlockDirection**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopAnimation_Public_Void_Boolean_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 27856, RefRangeEnd = 27857, XrefRangeStart = 27843, XrefRangeEnd = 27856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SyncTrap()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SyncTrap_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe float GetTimer()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTimer_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetFrameIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFrameIndex_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetLoopPercentage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLoopPercentage_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetOuijaBoardText(string text)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetOuijaBoardText_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetIsNetherExitOpen(bool isOpen)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&isOpen);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsNetherExitOpen_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetNetherExitKeyCount(int count)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&count);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetNetherExitKeyCount_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 27870, RefRangeEnd = 27872, XrefRangeStart = 27857, XrefRangeEnd = 27870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateTrapProjectile(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateTrapProjectile_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 27872, XrefRangeEnd = 27895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SpriteAnimation()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpriteAnimation>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SpriteAnimation(IntPtr pointer)
		: base(pointer)
	{
	}
}
