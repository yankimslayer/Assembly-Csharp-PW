using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

public class PlayerForUI : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly IntPtr NativeFieldInfoPtr_wrapperDirectionScale;

	private static readonly IntPtr NativeFieldInfoPtr_pupilLeft;

	private static readonly IntPtr NativeFieldInfoPtr_pupilRight;

	private static readonly IntPtr NativeFieldInfoPtr_pupilLeftOriginalPosition;

	private static readonly IntPtr NativeFieldInfoPtr_pupilRightOriginalPosition;

	private static readonly IntPtr NativeFieldInfoPtr_pupilLeftOffset;

	private static readonly IntPtr NativeFieldInfoPtr_pupilRightOffset;

	private static readonly IntPtr NativeFieldInfoPtr_pupilLeftDirection;

	private static readonly IntPtr NativeFieldInfoPtr_pupilRightDirection;

	private static readonly IntPtr NativeFieldInfoPtr_pupilLeftSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_pupilRightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_myPlayerData;

	private static readonly IntPtr NativeFieldInfoPtr_gender;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLashes;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLids;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLidsSpriteRendererMale;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLidsSpriteRendererFemale;

	private static readonly IntPtr NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter;

	private static readonly IntPtr NativeFieldInfoPtr_isBlinking;

	private static readonly IntPtr NativeFieldInfoPtr_skinSpriteMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_normalSpriteMaterial;

	private static readonly IntPtr NativeFieldInfoPtr_eyebrowsHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentEyebrowsHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_skinHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_currentSkinHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_eyeballsHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentEyeballsHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_hairHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentHairHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_topEarRingHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentTopEarRingHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_topEarRingChildHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentTopEarRingChildHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_beardHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentBeardHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_tailHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentTailHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_hatHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentHatHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_hatChildHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentHatChildHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_maskHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentMaskHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_shirtHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentShirtHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_otherHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_currentOtherHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_tempMaterialPropertyBlock;

	private static readonly IntPtr NativeFieldInfoPtr_faceIndexInSkinHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_familiarPrefab;

	private static readonly IntPtr NativeFieldInfoPtr_familiarFollowToPoint;

	private static readonly IntPtr NativeFieldInfoPtr_familiarAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_backParticleSystem;

	private static readonly IntPtr NativeFieldInfoPtr_backDustParticleSystem;

	private static readonly IntPtr NativeFieldInfoPtr_neckParticleSystem;

	private static readonly IntPtr NativeFieldInfoPtr_eyeParticleSystems;

	private static readonly IntPtr NativeFieldInfoPtr_isInited;

	private static readonly IntPtr NativeFieldInfoPtr_setPlayerRenderOrderFlag;

	private static readonly IntPtr NativeFieldInfoPtr_playerRenderOrderLevel;

	private static readonly IntPtr NativeFieldInfoPtr_pupilsOriginalOrderInLayer;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLidsOriginalOrderInLayer;

	private static readonly IntPtr NativeFieldInfoPtr_headAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_headForceAnimationCallDone;

	private static readonly IntPtr NativeFieldInfoPtr_wasThereHeadForceAnimationInLastFrame;

	private static readonly IntPtr NativeFieldInfoPtr_headOverrideKeepAnimationOn;

	private static readonly IntPtr NativeFieldInfoPtr_headForceKeepOnTime;

	private static readonly IntPtr NativeFieldInfoPtr_playerHeadAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerTorsoAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerTopArmAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerBottomArmAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerLegsAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerBackAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnimationTorso;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnimationTopArm;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnimationBottomArm;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnimationLegs;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnimationBack;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_tempHueSaturationBrightnessTintForPlayerSkin;

	private static readonly IntPtr NativeFieldInfoPtr_directionWrapperLocalPosition;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_0;

	private static readonly IntPtr NativeMethodInfoPtr_ReInit_Private_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_0;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSkinColor_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerForUI_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerForUIFixedGear_Public_Void_Gender_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerForUIBestSet_Public_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_AnimationNames_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetPlayerClothesToDefault_Public_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAnimationHotSpots_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAnimationHotSpotsFixedGear_Public_Void_Gender_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerRenderOrder_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetBackParticleRenderOrder_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetNeckParticleRenderOrder_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetEyeParticleRenderOrder_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_Direction_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPupils_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTopArmBlockType_Public_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBackBlockType_Public_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetMaskBlockType_Public_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetFaceBlockType_Public_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetMainAnimationPlayTime_Public_Single_AnimationNames_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayMainAnimation_Public_Void_AnimationNames_Boolean_Single_Single_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayMainAnimationHeadHelper_Private_Void_Boolean_AnimationNames_0;

	private static readonly IntPtr NativeMethodInfoPtr_HeadHelperResetCalls_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ForcePlayMainAnimationAndFrame_Public_Void_AnimationNames_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_ForcePlayHeadAnimationAndFrame_Public_Void_AnimationNames_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAnimationHotSpot_Public_Void_AnimationHotSpots_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAnimationHotSpotHelper_Private_Void_AnimatorKukouri_AnimationHotSpots_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetGender_Public_Void_Gender_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetFacialExpression_Public_Void_AnimationNames_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerEyebrowsHueSatBright_Public_Void_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerSkinHueSatBright_Public_Void_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerHairHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerTopEarRingHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerTopEarRingChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerBeardHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerTailHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerHatHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerHatChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerMaskHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerShirtHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerEyeballsHueSatBright_Public_Void_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerOtherHueSatBright_Public_Void_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetDirectionWrapperPositionIfNeeded_Private_Void_AnimationHotSpots_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateDirectionWrapperPositionAnimation_Public_Void_Int32_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerJumpModeIfNeeded_Private_Void_AnimationHotSpots_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_InstantiateBackParticleSystem_Private_Void_GameObject_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateBackParticleSystem_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateBackParticleSystem_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerNeck_Private_Void_AnimationHotSpots_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateNeckParticleSystem_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateNeckParticleSystem_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_InstantiateNeckParticleSystem_Private_Void_GameObject_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerEyes_Private_Void_AnimationHotSpots_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_InstantiateEyeParticleSystem_Private_Void_GameObject_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateEyeParticleSystem_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateEyeParticleSystem_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_InstantiateFamiliar_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShowFamiliar_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_HideFamiliar_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarAnimationNames_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetFamiliarType_Public_FamiliarType_0;

	private static readonly IntPtr NativeMethodInfoPtr_ForcePlayFamiliarAnimationAndFrame_Public_Void_FamiliarAnimationNames_Int32_0;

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

	public unsafe Transform wrapperDirectionScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperDirectionScale);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperDirectionScale)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Transform pupilLeft
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeft);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeft)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Transform pupilRight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRight);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRight)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Vector2 pupilLeftOriginalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeftOriginalPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeftOriginalPosition)) = vector;
		}
	}

	public unsafe Vector2 pupilRightOriginalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRightOriginalPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRightOriginalPosition)) = vector;
		}
	}

	public unsafe Vector2 pupilLeftOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeftOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeftOffset)) = vector;
		}
	}

	public unsafe Vector2 pupilRightOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRightOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRightOffset)) = vector;
		}
	}

	public unsafe Player.Direction pupilLeftDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeftDirection);
			return *(Player.Direction*)num;
		}
		set
		{
			*(Player.Direction*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeftDirection)) = direction;
		}
	}

	public unsafe Player.Direction pupilRightDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRightDirection);
			return *(Player.Direction*)num;
		}
		set
		{
			*(Player.Direction*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRightDirection)) = direction;
		}
	}

	public unsafe SpriteRenderer pupilLeftSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeftSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilLeftSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer pupilRightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilRightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe PlayerData myPlayerData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myPlayerData);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<PlayerData>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myPlayerData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData));
		}
	}

	public unsafe PlayerData.Gender gender
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender);
			return *(PlayerData.Gender*)num;
		}
		set
		{
			*(PlayerData.Gender*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender)) = gender;
		}
	}

	public unsafe GameObject eyeLashes
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLashes);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLashes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject eyeLids
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLids);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLids)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe SpriteRenderer eyeLidsSpriteRendererMale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSpriteRendererMale);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSpriteRendererMale)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer eyeLidsSpriteRendererFemale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSpriteRendererFemale);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSpriteRendererFemale)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe float doEyeLidsBlinkCooldownCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter)) = num;
		}
	}

	public unsafe bool isBlinking
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlinking);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlinking)) = flag;
		}
	}

	public unsafe Material skinSpriteMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinSpriteMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinSpriteMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material normalSpriteMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalSpriteMaterial);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_normalSpriteMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe SpriteRenderer eyebrowsHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyebrowsHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyebrowsHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentEyebrowsHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentEyebrowsHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentEyebrowsHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe Il2CppReferenceArray<SpriteRenderer> skinHueSatBrightSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinHueSatBrightSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteRenderer>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinHueSatBrightSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe HueSaturationBrightnessTint currentSkinHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentSkinHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentSkinHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer eyeballsHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeballsHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeballsHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentEyeballsHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentEyeballsHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentEyeballsHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer hairHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hairHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hairHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentHairHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentHairHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentHairHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer topEarRingHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topEarRingHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topEarRingHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentTopEarRingHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentTopEarRingHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentTopEarRingHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer topEarRingChildHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topEarRingChildHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topEarRingChildHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentTopEarRingChildHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentTopEarRingChildHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentTopEarRingChildHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer beardHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_beardHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_beardHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentBeardHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBeardHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBeardHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer tailHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tailHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tailHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentTailHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentTailHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentTailHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer hatHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hatHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hatHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentHatHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentHatHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentHatHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer hatChildHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hatChildHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hatChildHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentHatChildHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentHatChildHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentHatChildHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer maskHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maskHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maskHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentMaskHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMaskHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMaskHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe SpriteRenderer shirtHueSatBrightSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shirtHueSatBrightSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shirtHueSatBrightSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe HueSaturationBrightnessTint currentShirtHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentShirtHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentShirtHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe Il2CppReferenceArray<SpriteRenderer> otherHueSatBrightSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherHueSatBrightSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteRenderer>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherHueSatBrightSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe HueSaturationBrightnessTint currentOtherHueSaturationBrightness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOtherHueSaturationBrightness);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOtherHueSaturationBrightness)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe MaterialPropertyBlock tempMaterialPropertyBlock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempMaterialPropertyBlock);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempMaterialPropertyBlock)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)materialPropertyBlock));
		}
	}

	public unsafe int faceIndexInSkinHueSatBrightSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_faceIndexInSkinHueSatBrightSpriteRenderers);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_faceIndexInSkinHueSatBrightSpriteRenderers)) = num;
		}
	}

	public unsafe int maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers)) = num;
		}
	}

	public unsafe int femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers)) = num;
		}
	}

	public unsafe GameObject familiarPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarPrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Transform familiarFollowToPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarFollowToPoint);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarFollowToPoint)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe FamiliarAnimator familiarAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<FamiliarAnimator>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)familiarAnimator));
		}
	}

	public unsafe ParticleSystem backParticleSystem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backParticleSystem);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backParticleSystem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)particleSystem));
		}
	}

	public unsafe ParticleSystem backDustParticleSystem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backDustParticleSystem);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backDustParticleSystem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)particleSystem));
		}
	}

	public unsafe ParticleSystem neckParticleSystem
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_neckParticleSystem);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<ParticleSystem>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_neckParticleSystem)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)particleSystem));
		}
	}

	public unsafe List<ParticleSystem> eyeParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeParticleSystems);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe bool isInited
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isInited);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isInited)) = flag;
		}
	}

	public unsafe bool setPlayerRenderOrderFlag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_setPlayerRenderOrderFlag);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_setPlayerRenderOrderFlag)) = flag;
		}
	}

	public unsafe int playerRenderOrderLevel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRenderOrderLevel);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRenderOrderLevel)) = num;
		}
	}

	public unsafe int pupilsOriginalOrderInLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilsOriginalOrderInLayer);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pupilsOriginalOrderInLayer)) = num;
		}
	}

	public unsafe int eyeLidsOriginalOrderInLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsOriginalOrderInLayer);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsOriginalOrderInLayer)) = num;
		}
	}

	public unsafe AnimationNames headAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headAnimation);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headAnimation)) = animationNames;
		}
	}

	public unsafe bool headForceAnimationCallDone
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headForceAnimationCallDone);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headForceAnimationCallDone)) = flag;
		}
	}

	public unsafe bool wasThereHeadForceAnimationInLastFrame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wasThereHeadForceAnimationInLastFrame);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wasThereHeadForceAnimationInLastFrame)) = flag;
		}
	}

	public unsafe bool headOverrideKeepAnimationOn
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headOverrideKeepAnimationOn);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headOverrideKeepAnimationOn)) = flag;
		}
	}

	public unsafe float headForceKeepOnTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headForceKeepOnTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_headForceKeepOnTime)) = num;
		}
	}

	public unsafe AnimatorKukouri playerHeadAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHeadAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<AnimatorKukouri>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHeadAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)animatorKukouri));
		}
	}

	public unsafe AnimatorKukouri playerTorsoAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerTorsoAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<AnimatorKukouri>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerTorsoAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)animatorKukouri));
		}
	}

	public unsafe AnimatorKukouri playerTopArmAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerTopArmAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<AnimatorKukouri>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerTopArmAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)animatorKukouri));
		}
	}

	public unsafe AnimatorKukouri playerBottomArmAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBottomArmAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<AnimatorKukouri>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBottomArmAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)animatorKukouri));
		}
	}

	public unsafe AnimatorKukouri playerLegsAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLegsAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<AnimatorKukouri>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerLegsAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)animatorKukouri));
		}
	}

	public unsafe AnimatorKukouri playerBackAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBackAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<AnimatorKukouri>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBackAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)animatorKukouri));
		}
	}

	public unsafe AnimationNames tempAnimationTorso
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationTorso);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationTorso)) = animationNames;
		}
	}

	public unsafe AnimationNames tempAnimationTopArm
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationTopArm);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationTopArm)) = animationNames;
		}
	}

	public unsafe AnimationNames tempAnimationBottomArm
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationBottomArm);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationBottomArm)) = animationNames;
		}
	}

	public unsafe AnimationNames tempAnimationLegs
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationLegs);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationLegs)) = animationNames;
		}
	}

	public unsafe AnimationNames tempAnimationBack
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationBack);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationBack)) = animationNames;
		}
	}

	public unsafe AnimationNames tempAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimation);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimation)) = animationNames;
		}
	}

	public unsafe HueSaturationBrightnessTint tempHueSaturationBrightnessTintForPlayerSkin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempHueSaturationBrightnessTintForPlayerSkin);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempHueSaturationBrightnessTintForPlayerSkin)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe Vector3 directionWrapperLocalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionWrapperLocalPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionWrapperLocalPosition)) = vector;
		}
	}

	static PlayerForUI()
	{
		Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerForUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_wrapperDirectionScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "wrapperDirectionScale");
		NativeFieldInfoPtr_pupilLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilLeft");
		NativeFieldInfoPtr_pupilRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilRight");
		NativeFieldInfoPtr_pupilLeftOriginalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilLeftOriginalPosition");
		NativeFieldInfoPtr_pupilRightOriginalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilRightOriginalPosition");
		NativeFieldInfoPtr_pupilLeftOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilLeftOffset");
		NativeFieldInfoPtr_pupilRightOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilRightOffset");
		NativeFieldInfoPtr_pupilLeftDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilLeftDirection");
		NativeFieldInfoPtr_pupilRightDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilRightDirection");
		NativeFieldInfoPtr_pupilLeftSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilLeftSpriteRenderer");
		NativeFieldInfoPtr_pupilRightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilRightSpriteRenderer");
		NativeFieldInfoPtr_myPlayerData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "myPlayerData");
		NativeFieldInfoPtr_gender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "gender");
		NativeFieldInfoPtr_eyeLashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "eyeLashes");
		NativeFieldInfoPtr_eyeLids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "eyeLids");
		NativeFieldInfoPtr_eyeLidsSpriteRendererMale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "eyeLidsSpriteRendererMale");
		NativeFieldInfoPtr_eyeLidsSpriteRendererFemale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "eyeLidsSpriteRendererFemale");
		NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "doEyeLidsBlinkCooldownCounter");
		NativeFieldInfoPtr_isBlinking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "isBlinking");
		NativeFieldInfoPtr_skinSpriteMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "skinSpriteMaterial");
		NativeFieldInfoPtr_normalSpriteMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "normalSpriteMaterial");
		NativeFieldInfoPtr_eyebrowsHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "eyebrowsHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentEyebrowsHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentEyebrowsHueSaturationBrightness");
		NativeFieldInfoPtr_skinHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "skinHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_currentSkinHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentSkinHueSaturationBrightness");
		NativeFieldInfoPtr_eyeballsHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "eyeballsHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentEyeballsHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentEyeballsHueSaturationBrightness");
		NativeFieldInfoPtr_hairHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "hairHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentHairHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentHairHueSaturationBrightness");
		NativeFieldInfoPtr_topEarRingHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "topEarRingHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentTopEarRingHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentTopEarRingHueSaturationBrightness");
		NativeFieldInfoPtr_topEarRingChildHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "topEarRingChildHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentTopEarRingChildHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentTopEarRingChildHueSaturationBrightness");
		NativeFieldInfoPtr_beardHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "beardHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentBeardHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentBeardHueSaturationBrightness");
		NativeFieldInfoPtr_tailHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tailHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentTailHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentTailHueSaturationBrightness");
		NativeFieldInfoPtr_hatHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "hatHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentHatHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentHatHueSaturationBrightness");
		NativeFieldInfoPtr_hatChildHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "hatChildHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentHatChildHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentHatChildHueSaturationBrightness");
		NativeFieldInfoPtr_maskHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "maskHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentMaskHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentMaskHueSaturationBrightness");
		NativeFieldInfoPtr_shirtHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "shirtHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentShirtHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentShirtHueSaturationBrightness");
		NativeFieldInfoPtr_otherHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "otherHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_currentOtherHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "currentOtherHueSaturationBrightness");
		NativeFieldInfoPtr_tempMaterialPropertyBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tempMaterialPropertyBlock");
		NativeFieldInfoPtr_faceIndexInSkinHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "faceIndexInSkinHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_familiarPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "familiarPrefab");
		NativeFieldInfoPtr_familiarFollowToPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "familiarFollowToPoint");
		NativeFieldInfoPtr_familiarAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "familiarAnimator");
		NativeFieldInfoPtr_backParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "backParticleSystem");
		NativeFieldInfoPtr_backDustParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "backDustParticleSystem");
		NativeFieldInfoPtr_neckParticleSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "neckParticleSystem");
		NativeFieldInfoPtr_eyeParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "eyeParticleSystems");
		NativeFieldInfoPtr_isInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "isInited");
		NativeFieldInfoPtr_setPlayerRenderOrderFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "setPlayerRenderOrderFlag");
		NativeFieldInfoPtr_playerRenderOrderLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "playerRenderOrderLevel");
		NativeFieldInfoPtr_pupilsOriginalOrderInLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "pupilsOriginalOrderInLayer");
		NativeFieldInfoPtr_eyeLidsOriginalOrderInLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "eyeLidsOriginalOrderInLayer");
		NativeFieldInfoPtr_headAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "headAnimation");
		NativeFieldInfoPtr_headForceAnimationCallDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "headForceAnimationCallDone");
		NativeFieldInfoPtr_wasThereHeadForceAnimationInLastFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "wasThereHeadForceAnimationInLastFrame");
		NativeFieldInfoPtr_headOverrideKeepAnimationOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "headOverrideKeepAnimationOn");
		NativeFieldInfoPtr_headForceKeepOnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "headForceKeepOnTime");
		NativeFieldInfoPtr_playerHeadAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "playerHeadAnimator");
		NativeFieldInfoPtr_playerTorsoAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "playerTorsoAnimator");
		NativeFieldInfoPtr_playerTopArmAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "playerTopArmAnimator");
		NativeFieldInfoPtr_playerBottomArmAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "playerBottomArmAnimator");
		NativeFieldInfoPtr_playerLegsAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "playerLegsAnimator");
		NativeFieldInfoPtr_playerBackAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "playerBackAnimator");
		NativeFieldInfoPtr_tempAnimationTorso = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tempAnimationTorso");
		NativeFieldInfoPtr_tempAnimationTopArm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tempAnimationTopArm");
		NativeFieldInfoPtr_tempAnimationBottomArm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tempAnimationBottomArm");
		NativeFieldInfoPtr_tempAnimationLegs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tempAnimationLegs");
		NativeFieldInfoPtr_tempAnimationBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tempAnimationBack");
		NativeFieldInfoPtr_tempAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tempAnimation");
		NativeFieldInfoPtr_tempHueSaturationBrightnessTintForPlayerSkin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "tempHueSaturationBrightnessTintForPlayerSkin");
		NativeFieldInfoPtr_directionWrapperLocalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, "directionWrapperLocalPosition");
		NativeMethodInfoPtr_Init_Private_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674112);
		NativeMethodInfoPtr_ReInit_Private_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674113);
		NativeMethodInfoPtr_Init_Private_Void_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674114);
		NativeMethodInfoPtr_UpdateSkinColor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674115);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674116);
		NativeMethodInfoPtr_SetPlayerForUI_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674117);
		NativeMethodInfoPtr_SetPlayerForUIFixedGear_Public_Void_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674118);
		NativeMethodInfoPtr_SetPlayerForUIBestSet_Public_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_AnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674119);
		NativeMethodInfoPtr_ResetPlayerClothesToDefault_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674120);
		NativeMethodInfoPtr_SetAnimationHotSpots_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674121);
		NativeMethodInfoPtr_SetAnimationHotSpotsFixedGear_Public_Void_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674122);
		NativeMethodInfoPtr_SetPlayerRenderOrder_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674123);
		NativeMethodInfoPtr_SetBackParticleRenderOrder_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674124);
		NativeMethodInfoPtr_SetNeckParticleRenderOrder_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674125);
		NativeMethodInfoPtr_SetEyeParticleRenderOrder_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674126);
		NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_Direction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674127);
		NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674128);
		NativeMethodInfoPtr_SetPupils_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674129);
		NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674130);
		NativeMethodInfoPtr_GetTopArmBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674131);
		NativeMethodInfoPtr_GetBackBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674132);
		NativeMethodInfoPtr_GetMaskBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674133);
		NativeMethodInfoPtr_GetFaceBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674134);
		NativeMethodInfoPtr_GetMainAnimationPlayTime_Public_Single_AnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674135);
		NativeMethodInfoPtr_PlayMainAnimation_Public_Void_AnimationNames_Boolean_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674136);
		NativeMethodInfoPtr_PlayMainAnimationHeadHelper_Private_Void_Boolean_AnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674137);
		NativeMethodInfoPtr_HeadHelperResetCalls_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674138);
		NativeMethodInfoPtr_ForcePlayMainAnimationAndFrame_Public_Void_AnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674139);
		NativeMethodInfoPtr_ForcePlayHeadAnimationAndFrame_Public_Void_AnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674140);
		NativeMethodInfoPtr_SetAnimationHotSpot_Public_Void_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674141);
		NativeMethodInfoPtr_SetAnimationHotSpotHelper_Private_Void_AnimatorKukouri_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674142);
		NativeMethodInfoPtr_SetGender_Public_Void_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674143);
		NativeMethodInfoPtr_SetFacialExpression_Public_Void_AnimationNames_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674144);
		NativeMethodInfoPtr_SetPlayerEyebrowsHueSatBright_Public_Void_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674145);
		NativeMethodInfoPtr_SetPlayerSkinHueSatBright_Public_Void_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674146);
		NativeMethodInfoPtr_SetPlayerHairHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674147);
		NativeMethodInfoPtr_SetPlayerTopEarRingHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674148);
		NativeMethodInfoPtr_SetPlayerTopEarRingChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674149);
		NativeMethodInfoPtr_SetPlayerBeardHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674150);
		NativeMethodInfoPtr_SetPlayerTailHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674151);
		NativeMethodInfoPtr_SetPlayerHatHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674152);
		NativeMethodInfoPtr_SetPlayerHatChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674153);
		NativeMethodInfoPtr_SetPlayerMaskHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674154);
		NativeMethodInfoPtr_SetPlayerShirtHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674155);
		NativeMethodInfoPtr_SetPlayerEyeballsHueSatBright_Public_Void_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674156);
		NativeMethodInfoPtr_SetPlayerOtherHueSatBright_Public_Void_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674157);
		NativeMethodInfoPtr_SetDirectionWrapperPositionIfNeeded_Private_Void_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674158);
		NativeMethodInfoPtr_UpdateDirectionWrapperPositionAnimation_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674159);
		NativeMethodInfoPtr_SetPlayerJumpModeIfNeeded_Private_Void_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674160);
		NativeMethodInfoPtr_InstantiateBackParticleSystem_Private_Void_GameObject_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674161);
		NativeMethodInfoPtr_ActivateBackParticleSystem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674162);
		NativeMethodInfoPtr_DeactivateBackParticleSystem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674163);
		NativeMethodInfoPtr_SetPlayerNeck_Private_Void_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674164);
		NativeMethodInfoPtr_ActivateNeckParticleSystem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674165);
		NativeMethodInfoPtr_DeactivateNeckParticleSystem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674166);
		NativeMethodInfoPtr_InstantiateNeckParticleSystem_Private_Void_GameObject_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674167);
		NativeMethodInfoPtr_SetPlayerEyes_Private_Void_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674168);
		NativeMethodInfoPtr_InstantiateEyeParticleSystem_Private_Void_GameObject_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674169);
		NativeMethodInfoPtr_ActivateEyeParticleSystem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674170);
		NativeMethodInfoPtr_DeactivateEyeParticleSystem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674171);
		NativeMethodInfoPtr_InstantiateFamiliar_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674172);
		NativeMethodInfoPtr_ShowFamiliar_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674173);
		NativeMethodInfoPtr_HideFamiliar_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674174);
		NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674175);
		NativeMethodInfoPtr_GetFamiliarType_Public_FamiliarType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674176);
		NativeMethodInfoPtr_ForcePlayFamiliarAnimationAndFrame_Public_Void_FamiliarAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674177);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr, 100674178);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 146778, XrefRangeEnd = 146794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init(Il2CppStructArray<World.BlockType> gear, PlayerData.Gender gender, int skinColorIndex, AnimationNames face)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gear);
		*(PlayerData.Gender**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gender;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &skinColorIndex;
		*(AnimationNames**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &face;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 146834, RefRangeEnd = 146835, XrefRangeStart = 146794, XrefRangeEnd = 146834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ReInit(Il2CppStructArray<World.BlockType> gear, PlayerData.Gender gender, int skinColorIndex, AnimationNames face)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gear);
		*(PlayerData.Gender**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gender;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &skinColorIndex;
		*(AnimationNames**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &face;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReInit_Private_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 146966, RefRangeEnd = 146970, XrefRangeStart = 146835, XrefRangeEnd = 146966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init(PlayerData playerdata)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerdata);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Void_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 146986, RefRangeEnd = 146987, XrefRangeStart = 146970, XrefRangeEnd = 146986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSkinColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSkinColor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 146987, XrefRangeEnd = 146989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 146999, RefRangeEnd = 147001, XrefRangeStart = 146989, XrefRangeEnd = 146999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerForUI()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerForUI_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 147001, XrefRangeEnd = 147025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerForUIFixedGear(PlayerData.Gender gender)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&gender);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerForUIFixedGear_Public_Void_Gender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 147065, RefRangeEnd = 147068, XrefRangeStart = 147025, XrefRangeEnd = 147065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerForUIBestSet(Il2CppStructArray<World.BlockType> gear, PlayerData.Gender gender, int skinColorIndex, AnimationNames face, AnimationNames bodyExpression)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gear);
		*(PlayerData.Gender**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gender;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &skinColorIndex;
		*(AnimationNames**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &face;
		*(AnimationNames**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &bodyExpression;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerForUIBestSet_Public_Void_Il2CppStructArray_1_BlockType_Gender_Int32_AnimationNames_AnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 147085, RefRangeEnd = 147088, XrefRangeStart = 147068, XrefRangeEnd = 147085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetPlayerClothesToDefault(bool setSkinColor)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&setSkinColor);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetPlayerClothesToDefault_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 147106, RefRangeEnd = 147107, XrefRangeStart = 147088, XrefRangeEnd = 147106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAnimationHotSpots()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAnimationHotSpots_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 147114, RefRangeEnd = 147115, XrefRangeStart = 147107, XrefRangeEnd = 147114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAnimationHotSpotsFixedGear(PlayerData.Gender gender)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&gender);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAnimationHotSpotsFixedGear_Public_Void_Gender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 147115, XrefRangeEnd = 147132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerRenderOrder(int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&level);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerRenderOrder_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 147200, RefRangeEnd = 147201, XrefRangeStart = 147132, XrefRangeEnd = 147200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBackParticleRenderOrder()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBackParticleRenderOrder_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 147227, RefRangeEnd = 147228, XrefRangeStart = 147201, XrefRangeEnd = 147227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetNeckParticleRenderOrder()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetNeckParticleRenderOrder_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 147261, RefRangeEnd = 147262, XrefRangeStart = 147228, XrefRangeEnd = 147261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetEyeParticleRenderOrder()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEyeParticleRenderOrder_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetPupilsDirection(Player.Direction directionLeft, Player.Direction directionRight)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&directionLeft);
		*(Player.Direction**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &directionRight;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_Direction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetPupilsDirection(Player.Direction direction)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&direction);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 147298, RefRangeEnd = 147299, XrefRangeStart = 147262, XrefRangeEnd = 147298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPupils()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPupils_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 147356, RefRangeEnd = 147357, XrefRangeStart = 147299, XrefRangeEnd = 147356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateEyeLids()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 147357, RefRangeEnd = 147359, XrefRangeStart = 147357, XrefRangeEnd = 147357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe World.BlockType GetTopArmBlockType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTopArmBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe World.BlockType GetBackBlockType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBackBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe World.BlockType GetMaskBlockType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMaskBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe World.BlockType GetFaceBlockType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFaceBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 147359, XrefRangeEnd = 147361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetMainAnimationPlayTime(AnimationNames animation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&animation);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMainAnimationPlayTime_Public_Single_AnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(24)]
	[CachedScanResults(RefRangeStart = 147425, RefRangeEnd = 147449, XrefRangeStart = 147361, XrefRangeEnd = 147425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayMainAnimation(AnimationNames animation, bool dontCheckCurrentAnimation = false, float targetPositionX = 0f, float targetPositionY = 0f, float rotatingTopArmAngle = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[5];
		*ptr = (nint)(&animation);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &dontCheckCurrentAnimation;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &targetPositionX;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &targetPositionY;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &rotatingTopArmAngle;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayMainAnimation_Public_Void_AnimationNames_Boolean_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 147470, RefRangeEnd = 147471, XrefRangeStart = 147449, XrefRangeEnd = 147470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayMainAnimationHeadHelper(bool didTorsoChangeAnimation, AnimationNames animation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&didTorsoChangeAnimation);
		*(AnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &animation;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayMainAnimationHeadHelper_Private_Void_Boolean_AnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void HeadHelperResetCalls()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HeadHelperResetCalls_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 147496, RefRangeEnd = 147498, XrefRangeStart = 147471, XrefRangeEnd = 147496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForcePlayMainAnimationAndFrame(AnimationNames animation, int frameNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animation);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &frameNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForcePlayMainAnimationAndFrame_Public_Void_AnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 147498, XrefRangeEnd = 147500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForcePlayHeadAnimationAndFrame(AnimationNames animation, int frameNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animation);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &frameNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForcePlayHeadAnimationAndFrame_Public_Void_AnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 147725, RefRangeEnd = 147729, XrefRangeStart = 147500, XrefRangeEnd = 147725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAnimationHotSpot(AnimationHotSpots animationHotSpot, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animationHotSpot);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAnimationHotSpot_Public_Void_AnimationHotSpots_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAnimationHotSpotHelper(AnimatorKukouri animatorKukouri, AnimationHotSpots animationHotSpot, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)animatorKukouri);
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &animationHotSpot;
		*(World.BlockType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAnimationHotSpotHelper_Private_Void_AnimatorKukouri_AnimationHotSpots_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 147765, RefRangeEnd = 147770, XrefRangeStart = 147729, XrefRangeEnd = 147765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetGender(PlayerData.Gender gender)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&gender);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetGender_Public_Void_Gender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 147776, RefRangeEnd = 147780, XrefRangeStart = 147770, XrefRangeEnd = 147776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetFacialExpression(AnimationNames animationName, float forceKeepOnTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animationName);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &forceKeepOnTime;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetFacialExpression_Public_Void_AnimationNames_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 147804, RefRangeEnd = 147816, XrefRangeStart = 147780, XrefRangeEnd = 147804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerEyebrowsHueSatBright(HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&hueSaturationBrightness);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerEyebrowsHueSatBright_Public_Void_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 147895, RefRangeEnd = 147909, XrefRangeStart = 147816, XrefRangeEnd = 147895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerSkinHueSatBright(HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&hueSaturationBrightness);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerSkinHueSatBright_Public_Void_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 147926, RefRangeEnd = 147931, XrefRangeStart = 147909, XrefRangeEnd = 147926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerHairHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerHairHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 147948, RefRangeEnd = 147953, XrefRangeStart = 147931, XrefRangeEnd = 147948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerTopEarRingHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerTopEarRingHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 147970, RefRangeEnd = 147976, XrefRangeStart = 147953, XrefRangeEnd = 147970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerTopEarRingChildHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerTopEarRingChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 147993, RefRangeEnd = 147999, XrefRangeStart = 147976, XrefRangeEnd = 147993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerBeardHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerBeardHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 148016, RefRangeEnd = 148022, XrefRangeStart = 147999, XrefRangeEnd = 148016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerTailHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerTailHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 148039, RefRangeEnd = 148044, XrefRangeStart = 148022, XrefRangeEnd = 148039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerHatHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerHatHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 148061, RefRangeEnd = 148067, XrefRangeStart = 148044, XrefRangeEnd = 148061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerHatChildHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerHatChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 148084, RefRangeEnd = 148090, XrefRangeStart = 148067, XrefRangeEnd = 148084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerMaskHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerMaskHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 148107, RefRangeEnd = 148113, XrefRangeStart = 148090, XrefRangeEnd = 148107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerShirtHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerShirtHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 148129, RefRangeEnd = 148135, XrefRangeStart = 148113, XrefRangeEnd = 148129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerEyeballsHueSatBright(HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&hueSaturationBrightness);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerEyeballsHueSatBright_Public_Void_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 148162, RefRangeEnd = 148168, XrefRangeStart = 148135, XrefRangeEnd = 148162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerOtherHueSatBright(HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&hueSaturationBrightness);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerOtherHueSatBright_Public_Void_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148203, RefRangeEnd = 148204, XrefRangeStart = 148168, XrefRangeEnd = 148203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetDirectionWrapperPositionIfNeeded(AnimationHotSpots animationHotSpot, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animationHotSpot);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDirectionWrapperPositionIfNeeded_Private_Void_AnimationHotSpots_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 148204, XrefRangeEnd = 148221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateDirectionWrapperPositionAnimation(int index, float yOffset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&index);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &yOffset;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateDirectionWrapperPositionAnimation_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148367, RefRangeEnd = 148368, XrefRangeStart = 148221, XrefRangeEnd = 148367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerJumpModeIfNeeded(AnimationHotSpots animationHotSpot, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animationHotSpot);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerJumpModeIfNeeded_Private_Void_AnimationHotSpots_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148419, RefRangeEnd = 148420, XrefRangeStart = 148368, XrefRangeEnd = 148419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateBackParticleSystem(GameObject prefab, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)prefab);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &offset;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateBackParticleSystem_Private_Void_GameObject_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148440, RefRangeEnd = 148441, XrefRangeStart = 148420, XrefRangeEnd = 148440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateBackParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateBackParticleSystem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 148441, XrefRangeEnd = 148464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateBackParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateBackParticleSystem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148479, RefRangeEnd = 148480, XrefRangeStart = 148464, XrefRangeEnd = 148479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerNeck(AnimationHotSpots animationHotSpot, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animationHotSpot);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerNeck_Private_Void_AnimationHotSpots_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 148480, XrefRangeEnd = 148491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateNeckParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateNeckParticleSystem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 148491, XrefRangeEnd = 148502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateNeckParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateNeckParticleSystem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 148502, XrefRangeEnd = 148540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateNeckParticleSystem(GameObject prefab, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)prefab);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &offset;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateNeckParticleSystem_Private_Void_GameObject_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148576, RefRangeEnd = 148577, XrefRangeStart = 148540, XrefRangeEnd = 148576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerEyes(AnimationHotSpots animationHotSpot, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animationHotSpot);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerEyes_Private_Void_AnimationHotSpots_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148639, RefRangeEnd = 148640, XrefRangeStart = 148577, XrefRangeEnd = 148639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateEyeParticleSystem(GameObject prefab, Vector3 offset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)prefab);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &offset;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateEyeParticleSystem_Private_Void_GameObject_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 148660, RefRangeEnd = 148662, XrefRangeStart = 148640, XrefRangeEnd = 148660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateEyeParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateEyeParticleSystem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148682, RefRangeEnd = 148683, XrefRangeStart = 148662, XrefRangeEnd = 148682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateEyeParticleSystem()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateEyeParticleSystem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 148752, RefRangeEnd = 148754, XrefRangeStart = 148683, XrefRangeEnd = 148752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateFamiliar()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateFamiliar_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 148767, RefRangeEnd = 148772, XrefRangeStart = 148754, XrefRangeEnd = 148767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowFamiliar()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowFamiliar_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 148785, RefRangeEnd = 148793, XrefRangeStart = 148772, XrefRangeEnd = 148785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideFamiliar()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideFamiliar_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 148793, XrefRangeEnd = 148803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetFamiliarAnimationFrameCount(FamiliarAnimationNames animation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&animation);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 148803, XrefRangeEnd = 148812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FamiliarType GetFamiliarType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarType_Public_FamiliarType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FamiliarType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 148837, RefRangeEnd = 148838, XrefRangeStart = 148812, XrefRangeEnd = 148837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForcePlayFamiliarAnimationAndFrame(FamiliarAnimationNames animation, int frameNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animation);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &frameNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForcePlayFamiliarAnimationAndFrame_Public_Void_FamiliarAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 148838, XrefRangeEnd = 148859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PlayerForUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerForUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PlayerForUI(IntPtr pointer)
		: base(pointer)
	{
	}
}
