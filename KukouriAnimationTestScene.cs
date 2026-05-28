using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class KukouriAnimationTestScene : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_wrapper;

	private static readonly IntPtr NativeFieldInfoPtr_player;

	private static readonly IntPtr NativeFieldInfoPtr_playerTorsoAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerTopArmAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerBottomArmAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerLegsAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerBackAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_playerHeadAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_famialiarAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_animationBody;

	private static readonly IntPtr NativeFieldInfoPtr_currentAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_frameNumberBody;

	private static readonly IntPtr NativeFieldInfoPtr_currentBodyAnimationFrameCount;

	private static readonly IntPtr NativeFieldInfoPtr_currentFrameNumberBody;

	private static readonly IntPtr NativeFieldInfoPtr_animationHead;

	private static readonly IntPtr NativeFieldInfoPtr_currentAnimationHead;

	private static readonly IntPtr NativeFieldInfoPtr_frameNumberHead;

	private static readonly IntPtr NativeFieldInfoPtr_currentHeadAnimationFrameCount;

	private static readonly IntPtr NativeFieldInfoPtr_currentFrameNumberHead;

	private static readonly IntPtr NativeFieldInfoPtr_hueSatAndBright;

	private static readonly IntPtr NativeFieldInfoPtr_skinColor;

	private static readonly IntPtr NativeFieldInfoPtr_skinColorHue;

	private static readonly IntPtr NativeFieldInfoPtr_skinColorSat;

	private static readonly IntPtr NativeFieldInfoPtr_skinColorBright;

	private static readonly IntPtr NativeFieldInfoPtr_lastSkinColor;

	private static readonly IntPtr NativeFieldInfoPtr_lastSkinColorHue;

	private static readonly IntPtr NativeFieldInfoPtr_lastSkinColorSat;

	private static readonly IntPtr NativeFieldInfoPtr_lastSkinColorBright;

	private static readonly IntPtr NativeFieldInfoPtr_gender;

	private static readonly IntPtr NativeFieldInfoPtr_familiarAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_currentFamiliarAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_frameNumberFamiliar;

	private static readonly IntPtr NativeFieldInfoPtr_currentFamiliarAnimationFrameCount;

	private static readonly IntPtr NativeFieldInfoPtr_currentFrameNumberFamiliar;

	private static readonly IntPtr NativeFieldInfoPtr_useFamiliarEyeLids;

	private static readonly IntPtr NativeFieldInfoPtr_isConfigDataInited;

	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayAnimation_Public_Void_AnimationNames_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayAnimationHead_Public_Void_AnimationNames_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCurrentBodyAnimationFrameCount_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCurrentHeadAnimationFrameCount_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCurrentFamiliarAnimationFrameCount_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetGender_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayFamiliarAnimation_Public_Void_FamiliarAnimationNames_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe GameObject wrapper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapper);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Player player
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Player>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)player));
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

	public unsafe FamiliarAnimator famialiarAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_famialiarAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<FamiliarAnimator>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_famialiarAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)familiarAnimator));
		}
	}

	public unsafe AnimationNames animationBody
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationBody);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationBody)) = animationNames;
		}
	}

	public unsafe AnimationNames currentAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAnimation);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAnimation)) = animationNames;
		}
	}

	public unsafe int frameNumberBody
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameNumberBody);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameNumberBody)) = num;
		}
	}

	public unsafe int currentBodyAnimationFrameCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBodyAnimationFrameCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBodyAnimationFrameCount)) = num;
		}
	}

	public unsafe int currentFrameNumberBody
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFrameNumberBody);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFrameNumberBody)) = num;
		}
	}

	public unsafe AnimationNames animationHead
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationHead);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationHead)) = animationNames;
		}
	}

	public unsafe AnimationNames currentAnimationHead
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAnimationHead);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAnimationHead)) = animationNames;
		}
	}

	public unsafe int frameNumberHead
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameNumberHead);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameNumberHead)) = num;
		}
	}

	public unsafe int currentHeadAnimationFrameCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentHeadAnimationFrameCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentHeadAnimationFrameCount)) = num;
		}
	}

	public unsafe int currentFrameNumberHead
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFrameNumberHead);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFrameNumberHead)) = num;
		}
	}

	public unsafe HueSaturationBrightnessTint hueSatAndBright
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hueSatAndBright);
			return *(HueSaturationBrightnessTint*)num;
		}
		set
		{
			*(HueSaturationBrightnessTint*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hueSatAndBright)) = hueSaturationBrightnessTint;
		}
	}

	public unsafe Color skinColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColor)) = color;
		}
	}

	public unsafe int skinColorHue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColorHue);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColorHue)) = num;
		}
	}

	public unsafe int skinColorSat
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColorSat);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColorSat)) = num;
		}
	}

	public unsafe int skinColorBright
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColorBright);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinColorBright)) = num;
		}
	}

	public unsafe Color lastSkinColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSkinColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSkinColor)) = color;
		}
	}

	public unsafe float lastSkinColorHue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSkinColorHue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSkinColorHue)) = num;
		}
	}

	public unsafe float lastSkinColorSat
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSkinColorSat);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSkinColorSat)) = num;
		}
	}

	public unsafe float lastSkinColorBright
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSkinColorBright);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSkinColorBright)) = num;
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

	public unsafe FamiliarAnimationNames familiarAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimation);
			return *(FamiliarAnimationNames*)num;
		}
		set
		{
			*(FamiliarAnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimation)) = familiarAnimationNames;
		}
	}

	public unsafe FamiliarAnimationNames currentFamiliarAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFamiliarAnimation);
			return *(FamiliarAnimationNames*)num;
		}
		set
		{
			*(FamiliarAnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFamiliarAnimation)) = familiarAnimationNames;
		}
	}

	public unsafe int frameNumberFamiliar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameNumberFamiliar);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameNumberFamiliar)) = num;
		}
	}

	public unsafe int currentFamiliarAnimationFrameCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFamiliarAnimationFrameCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFamiliarAnimationFrameCount)) = num;
		}
	}

	public unsafe int currentFrameNumberFamiliar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFrameNumberFamiliar);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFrameNumberFamiliar)) = num;
		}
	}

	public unsafe bool useFamiliarEyeLids
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useFamiliarEyeLids);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useFamiliarEyeLids)) = flag;
		}
	}

	public unsafe static bool isConfigDataInited
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isConfigDataInited, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isConfigDataInited, (void*)(&flag));
		}
	}

	static KukouriAnimationTestScene()
	{
		Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "KukouriAnimationTestScene");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr);
		NativeFieldInfoPtr_wrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "wrapper");
		NativeFieldInfoPtr_player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "player");
		NativeFieldInfoPtr_playerTorsoAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "playerTorsoAnimator");
		NativeFieldInfoPtr_playerTopArmAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "playerTopArmAnimator");
		NativeFieldInfoPtr_playerBottomArmAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "playerBottomArmAnimator");
		NativeFieldInfoPtr_playerLegsAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "playerLegsAnimator");
		NativeFieldInfoPtr_playerBackAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "playerBackAnimator");
		NativeFieldInfoPtr_playerHeadAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "playerHeadAnimator");
		NativeFieldInfoPtr_famialiarAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "famialiarAnimator");
		NativeFieldInfoPtr_animationBody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "animationBody");
		NativeFieldInfoPtr_currentAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentAnimation");
		NativeFieldInfoPtr_frameNumberBody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "frameNumberBody");
		NativeFieldInfoPtr_currentBodyAnimationFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentBodyAnimationFrameCount");
		NativeFieldInfoPtr_currentFrameNumberBody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentFrameNumberBody");
		NativeFieldInfoPtr_animationHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "animationHead");
		NativeFieldInfoPtr_currentAnimationHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentAnimationHead");
		NativeFieldInfoPtr_frameNumberHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "frameNumberHead");
		NativeFieldInfoPtr_currentHeadAnimationFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentHeadAnimationFrameCount");
		NativeFieldInfoPtr_currentFrameNumberHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentFrameNumberHead");
		NativeFieldInfoPtr_hueSatAndBright = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "hueSatAndBright");
		NativeFieldInfoPtr_skinColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "skinColor");
		NativeFieldInfoPtr_skinColorHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "skinColorHue");
		NativeFieldInfoPtr_skinColorSat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "skinColorSat");
		NativeFieldInfoPtr_skinColorBright = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "skinColorBright");
		NativeFieldInfoPtr_lastSkinColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "lastSkinColor");
		NativeFieldInfoPtr_lastSkinColorHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "lastSkinColorHue");
		NativeFieldInfoPtr_lastSkinColorSat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "lastSkinColorSat");
		NativeFieldInfoPtr_lastSkinColorBright = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "lastSkinColorBright");
		NativeFieldInfoPtr_gender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "gender");
		NativeFieldInfoPtr_familiarAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "familiarAnimation");
		NativeFieldInfoPtr_currentFamiliarAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentFamiliarAnimation");
		NativeFieldInfoPtr_frameNumberFamiliar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "frameNumberFamiliar");
		NativeFieldInfoPtr_currentFamiliarAnimationFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentFamiliarAnimationFrameCount");
		NativeFieldInfoPtr_currentFrameNumberFamiliar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "currentFrameNumberFamiliar");
		NativeFieldInfoPtr_useFamiliarEyeLids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "useFamiliarEyeLids");
		NativeFieldInfoPtr_isConfigDataInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, "isConfigDataInited");
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675962);
		NativeMethodInfoPtr_PlayAnimation_Public_Void_AnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675963);
		NativeMethodInfoPtr_PlayAnimationHead_Public_Void_AnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675964);
		NativeMethodInfoPtr_GetCurrentBodyAnimationFrameCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675965);
		NativeMethodInfoPtr_GetCurrentHeadAnimationFrameCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675966);
		NativeMethodInfoPtr_GetCurrentFamiliarAnimationFrameCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675967);
		NativeMethodInfoPtr_SetGender_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675968);
		NativeMethodInfoPtr_PlayFamiliarAnimation_Public_Void_FamiliarAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675969);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr, 100675970);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 191838, XrefRangeEnd = 191840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 191840, XrefRangeEnd = 191869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayAnimation(AnimationNames animation, int frameNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animation);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &frameNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayAnimation_Public_Void_AnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 191869, XrefRangeEnd = 191880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayAnimationHead(AnimationNames animation, int frameNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animation);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &frameNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayAnimationHead_Public_Void_AnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetCurrentBodyAnimationFrameCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentBodyAnimationFrameCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetCurrentHeadAnimationFrameCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentHeadAnimationFrameCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetCurrentFamiliarAnimationFrameCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentFamiliarAnimationFrameCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 191893, RefRangeEnd = 191895, XrefRangeStart = 191880, XrefRangeEnd = 191893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetGender()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetGender_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 191895, XrefRangeEnd = 191918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayFamiliarAnimation(FamiliarAnimationNames animation, int frameNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animation);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &frameNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayFamiliarAnimation_Public_Void_FamiliarAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 191918, XrefRangeEnd = 191921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe KukouriAnimationTestScene()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KukouriAnimationTestScene>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public KukouriAnimationTestScene(IntPtr pointer)
		: base(pointer)
	{
	}
}
