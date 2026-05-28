using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class PlayerForHeadImage : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myTransform;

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

	private static readonly IntPtr NativeFieldInfoPtr_eyeLashes;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLids;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLidsSpriteRendererMale;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLidsSpriteRendererFemale;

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

	private static readonly IntPtr NativeFieldInfoPtr_hatHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentHatHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_hatChildHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentHatChildHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_maskHueSatBrightSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_currentMaskHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_otherHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_currentOtherHueSaturationBrightness;

	private static readonly IntPtr NativeFieldInfoPtr_tempMaterialPropertyBlock;

	private static readonly IntPtr NativeFieldInfoPtr_faceIndexInSkinHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_isInited;

	private static readonly IntPtr NativeFieldInfoPtr_setPlayerRenderOrderFlag;

	private static readonly IntPtr NativeFieldInfoPtr_pupilsOriginalOrderInLayer;

	private static readonly IntPtr NativeFieldInfoPtr_eyeLidsOriginalOrderInLayer;

	private static readonly IntPtr NativeFieldInfoPtr_playerHeadAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_tempHueSaturationBrightnessTintForPlayerSkin;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateSkinColor_Public_Void_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAnimationHotSpots_Public_Void_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerRenderOrder_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_Direction_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPupils_Public_Void_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayHeadAnimation_Public_Void_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAnimationHotSpot_Public_Void_AnimationHotSpots_BlockType_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetAnimationHotSpotHelper_Private_Void_AnimatorKukouri_AnimationHotSpots_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetGender_Public_Void_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerEyebrowsHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerSkinHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerHairHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerTopEarRingHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerTopEarRingChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerBeardHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerHatHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerHatChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerMaskHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerEyeballsHueSatBright_Public_Void_HueSaturationBrightnessTint_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerOtherHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0;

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

	static PlayerForHeadImage()
	{
		Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerForHeadImage");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_pupilLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilLeft");
		NativeFieldInfoPtr_pupilRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilRight");
		NativeFieldInfoPtr_pupilLeftOriginalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilLeftOriginalPosition");
		NativeFieldInfoPtr_pupilRightOriginalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilRightOriginalPosition");
		NativeFieldInfoPtr_pupilLeftOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilLeftOffset");
		NativeFieldInfoPtr_pupilRightOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilRightOffset");
		NativeFieldInfoPtr_pupilLeftDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilLeftDirection");
		NativeFieldInfoPtr_pupilRightDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilRightDirection");
		NativeFieldInfoPtr_pupilLeftSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilLeftSpriteRenderer");
		NativeFieldInfoPtr_pupilRightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilRightSpriteRenderer");
		NativeFieldInfoPtr_eyeLashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "eyeLashes");
		NativeFieldInfoPtr_eyeLids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "eyeLids");
		NativeFieldInfoPtr_eyeLidsSpriteRendererMale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "eyeLidsSpriteRendererMale");
		NativeFieldInfoPtr_eyeLidsSpriteRendererFemale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "eyeLidsSpriteRendererFemale");
		NativeFieldInfoPtr_skinSpriteMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "skinSpriteMaterial");
		NativeFieldInfoPtr_normalSpriteMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "normalSpriteMaterial");
		NativeFieldInfoPtr_eyebrowsHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "eyebrowsHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentEyebrowsHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentEyebrowsHueSaturationBrightness");
		NativeFieldInfoPtr_skinHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "skinHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_currentSkinHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentSkinHueSaturationBrightness");
		NativeFieldInfoPtr_eyeballsHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "eyeballsHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentEyeballsHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentEyeballsHueSaturationBrightness");
		NativeFieldInfoPtr_hairHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "hairHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentHairHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentHairHueSaturationBrightness");
		NativeFieldInfoPtr_topEarRingHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "topEarRingHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentTopEarRingHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentTopEarRingHueSaturationBrightness");
		NativeFieldInfoPtr_topEarRingChildHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "topEarRingChildHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentTopEarRingChildHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentTopEarRingChildHueSaturationBrightness");
		NativeFieldInfoPtr_beardHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "beardHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentBeardHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentBeardHueSaturationBrightness");
		NativeFieldInfoPtr_hatHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "hatHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentHatHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentHatHueSaturationBrightness");
		NativeFieldInfoPtr_hatChildHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "hatChildHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentHatChildHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentHatChildHueSaturationBrightness");
		NativeFieldInfoPtr_maskHueSatBrightSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "maskHueSatBrightSpriteRenderer");
		NativeFieldInfoPtr_currentMaskHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentMaskHueSaturationBrightness");
		NativeFieldInfoPtr_otherHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "otherHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_currentOtherHueSaturationBrightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "currentOtherHueSaturationBrightness");
		NativeFieldInfoPtr_tempMaterialPropertyBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "tempMaterialPropertyBlock");
		NativeFieldInfoPtr_faceIndexInSkinHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "faceIndexInSkinHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "maleEyeLidsIndexInSkinHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "femaleEyeLidsIndexInSkinHueSatBrightSpriteRenderers");
		NativeFieldInfoPtr_isInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "isInited");
		NativeFieldInfoPtr_setPlayerRenderOrderFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "setPlayerRenderOrderFlag");
		NativeFieldInfoPtr_pupilsOriginalOrderInLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "pupilsOriginalOrderInLayer");
		NativeFieldInfoPtr_eyeLidsOriginalOrderInLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "eyeLidsOriginalOrderInLayer");
		NativeFieldInfoPtr_playerHeadAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "playerHeadAnimator");
		NativeFieldInfoPtr_tempHueSaturationBrightnessTintForPlayerSkin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, "tempHueSaturationBrightnessTintForPlayerSkin");
		NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674081);
		NativeMethodInfoPtr_UpdateSkinColor_Public_Void_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674082);
		NativeMethodInfoPtr_SetAnimationHotSpots_Public_Void_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674083);
		NativeMethodInfoPtr_SetPlayerRenderOrder_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674084);
		NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_Direction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674085);
		NativeMethodInfoPtr_SetPupilsDirection_Public_Void_Direction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674086);
		NativeMethodInfoPtr_SetPupils_Public_Void_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674087);
		NativeMethodInfoPtr_PlayHeadAnimation_Public_Void_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674088);
		NativeMethodInfoPtr_SetAnimationHotSpot_Public_Void_AnimationHotSpots_BlockType_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674089);
		NativeMethodInfoPtr_SetAnimationHotSpotHelper_Private_Void_AnimatorKukouri_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674090);
		NativeMethodInfoPtr_SetGender_Public_Void_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674091);
		NativeMethodInfoPtr_SetPlayerEyebrowsHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674092);
		NativeMethodInfoPtr_SetPlayerSkinHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674093);
		NativeMethodInfoPtr_SetPlayerHairHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674094);
		NativeMethodInfoPtr_SetPlayerTopEarRingHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674095);
		NativeMethodInfoPtr_SetPlayerTopEarRingChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674096);
		NativeMethodInfoPtr_SetPlayerBeardHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674097);
		NativeMethodInfoPtr_SetPlayerHatHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674098);
		NativeMethodInfoPtr_SetPlayerHatChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674099);
		NativeMethodInfoPtr_SetPlayerMaskHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674100);
		NativeMethodInfoPtr_SetPlayerEyeballsHueSatBright_Public_Void_HueSaturationBrightnessTint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674101);
		NativeMethodInfoPtr_SetPlayerOtherHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674102);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr, 100674103);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 145645, RefRangeEnd = 145646, XrefRangeStart = 145551, XrefRangeEnd = 145645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 145646, XrefRangeEnd = 145662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSkinColor(PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateSkinColor_Public_Void_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 145662, XrefRangeEnd = 145669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAnimationHotSpots(PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAnimationHotSpots_Public_Void_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 145669, XrefRangeEnd = 145681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerRenderOrder(int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&level);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerRenderOrder_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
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
	[CachedScanResults(RefRangeStart = 145709, RefRangeEnd = 145710, XrefRangeStart = 145681, XrefRangeEnd = 145709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPupils(PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPupils_Public_Void_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 145710, XrefRangeEnd = 145775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayHeadAnimation(PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayHeadAnimation_Public_Void_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 145959, RefRangeEnd = 145961, XrefRangeStart = 145775, XrefRangeEnd = 145959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAnimationHotSpot(AnimationHotSpots animationHotSpot, World.BlockType blockType, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&animationHotSpot);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &blockType;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAnimationHotSpot_Public_Void_AnimationHotSpots_BlockType_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 145961, XrefRangeEnd = 145963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 145999, RefRangeEnd = 146000, XrefRangeStart = 145963, XrefRangeEnd = 145999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetGender(PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetGender_Public_Void_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 146024, RefRangeEnd = 146027, XrefRangeStart = 146000, XrefRangeEnd = 146024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerEyebrowsHueSatBright(HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&hueSaturationBrightness);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerEyebrowsHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 146104, RefRangeEnd = 146109, XrefRangeStart = 146027, XrefRangeEnd = 146104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerSkinHueSatBright(HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&hueSaturationBrightness);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerSkinHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 146126, RefRangeEnd = 146131, XrefRangeStart = 146109, XrefRangeEnd = 146126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerHairHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerHairHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 146148, RefRangeEnd = 146153, XrefRangeStart = 146131, XrefRangeEnd = 146148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerTopEarRingHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerTopEarRingHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 146170, RefRangeEnd = 146176, XrefRangeStart = 146153, XrefRangeEnd = 146170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerTopEarRingChildHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerTopEarRingChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 146193, RefRangeEnd = 146199, XrefRangeStart = 146176, XrefRangeEnd = 146193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerBeardHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerBeardHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 146216, RefRangeEnd = 146221, XrefRangeStart = 146199, XrefRangeEnd = 146216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerHatHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerHatHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 146238, RefRangeEnd = 146244, XrefRangeStart = 146221, XrefRangeEnd = 146238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerHatChildHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerHatChildHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 146261, RefRangeEnd = 146267, XrefRangeStart = 146244, XrefRangeEnd = 146261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerMaskHueSatBright(bool isBySkin, HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&isBySkin);
		*(HueSaturationBrightnessTint**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &hueSaturationBrightness;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerMaskHueSatBright_Private_Void_Boolean_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 146283, RefRangeEnd = 146286, XrefRangeStart = 146267, XrefRangeEnd = 146283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerEyeballsHueSatBright(HueSaturationBrightnessTint hueSaturationBrightness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&hueSaturationBrightness);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerEyeballsHueSatBright_Public_Void_HueSaturationBrightnessTint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 146311, RefRangeEnd = 146314, XrefRangeStart = 146286, XrefRangeEnd = 146311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerOtherHueSatBright(HueSaturationBrightnessTint hueSaturationBrightness, PlayerData playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&hueSaturationBrightness);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerOtherHueSatBright_Public_Void_HueSaturationBrightnessTint_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 146314, XrefRangeEnd = 146331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PlayerForHeadImage()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerForHeadImage>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PlayerForHeadImage(IntPtr pointer)
		: base(pointer)
	{
	}
}
