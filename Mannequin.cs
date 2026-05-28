using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class Mannequin : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_spriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_defaultMaleSprites;

	private static readonly IntPtr NativeFieldInfoPtr_defaultFemaleSprites;

	private static readonly IntPtr NativeFieldInfoPtr_defaultMaleShootSprite;

	private static readonly IntPtr NativeFieldInfoPtr_defaultFemaleShootSprite;

	private static readonly IntPtr NativeFieldInfoPtr_defaultMaleHoldMeleeHeavySprite;

	private static readonly IntPtr NativeFieldInfoPtr_defaultFemaleHoldMeleeHeavySprite;

	private static readonly IntPtr NativeFieldInfoPtr_defaultMaleHoldMeleeArcaneSprite;

	private static readonly IntPtr NativeFieldInfoPtr_defaultFemaleHoldMeleeArcaneSprite;

	private static readonly IntPtr NativeFieldInfoPtr_directionalWrapper;

	private static readonly IntPtr NativeFieldInfoPtr_hatChildSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_topEarRingChildSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_eyebrowsChildSpriteRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_pivotHelper;

	private static readonly IntPtr NativeFieldInfoPtr_localPositionHelper;

	private static readonly IntPtr NativeFieldInfoPtr_childTransformsOriginalPositions;

	private static readonly IntPtr NativeFieldInfoPtr_costumeSpecialChildOffsetAdds;

	private static readonly IntPtr NativeFieldInfoPtr_childTransformsDefaultPositions;

	private static readonly IntPtr NativeFieldInfoPtr_defaultShootArmPosition;

	private static readonly IntPtr NativeFieldInfoPtr_shootGlovePosition;

	private static readonly IntPtr NativeFieldInfoPtr_shootItemPosition;

	private static readonly IntPtr NativeFieldInfoPtr_defaultHoldMeleeHeavyArmPosition;

	private static readonly IntPtr NativeFieldInfoPtr_holdMeleeHeavyGlovePosition;

	private static readonly IntPtr NativeFieldInfoPtr_holdMeleeHeavyItemPosition;

	private static readonly IntPtr NativeFieldInfoPtr_defaultHoldMeleeArcaneArmPosition;

	private static readonly IntPtr NativeFieldInfoPtr_holdMeleeArcaneGlovePosition;

	private static readonly IntPtr NativeFieldInfoPtr_holdMeleeArcaneItemPosition;

	private static readonly IntPtr NativeFieldInfoPtr_contactLensesNormalOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmNormalOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmSleeveNormalOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmGloveNormalOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmItemNormalOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmShootOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmSleeveShootOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmGloveShootOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmItemShootOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmHoldMeleeHeavyOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmSleeveHoldMeleeHeavyOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmGloveHoldMeleeHeavyOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmItemHoldMeleeHeavyOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmHoldMeleeArcaneOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmSleeveHoldMeleeArcaneOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmGloveHoldMeleeArcaneOrder;

	private static readonly IntPtr NativeFieldInfoPtr_topArmItemHoldMeleeArcaneOrder;

	private static readonly IntPtr NativeFieldInfoPtr_defaultAnimations;

	private static readonly IntPtr NativeFieldInfoPtr_tempAnimationName;

	private static readonly IntPtr NativeFieldInfoPtr_wearableAnimators;

	private static readonly IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly IntPtr NativeFieldInfoPtr_directionWrapperLocalPosition;

	private static readonly IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateMannequin_Public_Void_IMannequin_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetDirectionWrapperPositionIfNeeded_Private_Void_AnimationHotSpots_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateDirection_Private_Void_WorldItemBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldUseHoldGunAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldUseHoldMeleeHeavyAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldUseHoldMeleeArcaneAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Il2CppReferenceArray<SpriteRenderer> spriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteRenderer>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> defaultMaleSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultMaleSprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultMaleSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> defaultFemaleSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFemaleSprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFemaleSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Sprite defaultMaleShootSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultMaleShootSprite);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultMaleShootSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite defaultFemaleShootSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFemaleShootSprite);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFemaleShootSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite defaultMaleHoldMeleeHeavySprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultMaleHoldMeleeHeavySprite);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultMaleHoldMeleeHeavySprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite defaultFemaleHoldMeleeHeavySprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFemaleHoldMeleeHeavySprite);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFemaleHoldMeleeHeavySprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite defaultMaleHoldMeleeArcaneSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultMaleHoldMeleeArcaneSprite);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultMaleHoldMeleeArcaneSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite defaultFemaleHoldMeleeArcaneSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFemaleHoldMeleeArcaneSprite);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultFemaleHoldMeleeArcaneSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Transform directionalWrapper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionalWrapper);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionalWrapper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe SpriteRenderer hatChildSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hatChildSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hatChildSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer topEarRingChildSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topEarRingChildSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topEarRingChildSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe SpriteRenderer eyebrowsChildSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyebrowsChildSpriteRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyebrowsChildSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe Vector2 pivotHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pivotHelper);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pivotHelper)) = vector;
		}
	}

	public unsafe Vector3 localPositionHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_localPositionHelper);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_localPositionHelper)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> childTransformsOriginalPositions
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_childTransformsOriginalPositions);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_childTransformsOriginalPositions)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<AnimatorKukouri.CostumeSpecialChildOffsetAdd> costumeSpecialChildOffsetAdds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeSpecialChildOffsetAdds);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AnimatorKukouri.CostumeSpecialChildOffsetAdd>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costumeSpecialChildOffsetAdds)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> childTransformsDefaultPositions
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_childTransformsDefaultPositions);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_childTransformsDefaultPositions)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 defaultShootArmPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShootArmPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShootArmPosition)) = vector;
		}
	}

	public unsafe Vector2 shootGlovePosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shootGlovePosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shootGlovePosition)) = vector;
		}
	}

	public unsafe Vector2 shootItemPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shootItemPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shootItemPosition)) = vector;
		}
	}

	public unsafe Vector2 defaultHoldMeleeHeavyArmPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultHoldMeleeHeavyArmPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultHoldMeleeHeavyArmPosition)) = vector;
		}
	}

	public unsafe Vector2 holdMeleeHeavyGlovePosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdMeleeHeavyGlovePosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdMeleeHeavyGlovePosition)) = vector;
		}
	}

	public unsafe Vector2 holdMeleeHeavyItemPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdMeleeHeavyItemPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdMeleeHeavyItemPosition)) = vector;
		}
	}

	public unsafe Vector2 defaultHoldMeleeArcaneArmPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultHoldMeleeArcaneArmPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultHoldMeleeArcaneArmPosition)) = vector;
		}
	}

	public unsafe Vector2 holdMeleeArcaneGlovePosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdMeleeArcaneGlovePosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdMeleeArcaneGlovePosition)) = vector;
		}
	}

	public unsafe Vector2 holdMeleeArcaneItemPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdMeleeArcaneItemPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdMeleeArcaneItemPosition)) = vector;
		}
	}

	public unsafe int contactLensesNormalOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_contactLensesNormalOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_contactLensesNormalOrder)) = num;
		}
	}

	public unsafe int topArmNormalOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmNormalOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmNormalOrder)) = num;
		}
	}

	public unsafe int topArmSleeveNormalOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmSleeveNormalOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmSleeveNormalOrder)) = num;
		}
	}

	public unsafe int topArmGloveNormalOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmGloveNormalOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmGloveNormalOrder)) = num;
		}
	}

	public unsafe int topArmItemNormalOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmItemNormalOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmItemNormalOrder)) = num;
		}
	}

	public unsafe int topArmShootOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmShootOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmShootOrder)) = num;
		}
	}

	public unsafe int topArmSleeveShootOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmSleeveShootOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmSleeveShootOrder)) = num;
		}
	}

	public unsafe int topArmGloveShootOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmGloveShootOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmGloveShootOrder)) = num;
		}
	}

	public unsafe int topArmItemShootOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmItemShootOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmItemShootOrder)) = num;
		}
	}

	public unsafe int topArmHoldMeleeHeavyOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmHoldMeleeHeavyOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmHoldMeleeHeavyOrder)) = num;
		}
	}

	public unsafe int topArmSleeveHoldMeleeHeavyOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmSleeveHoldMeleeHeavyOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmSleeveHoldMeleeHeavyOrder)) = num;
		}
	}

	public unsafe int topArmGloveHoldMeleeHeavyOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmGloveHoldMeleeHeavyOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmGloveHoldMeleeHeavyOrder)) = num;
		}
	}

	public unsafe int topArmItemHoldMeleeHeavyOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmItemHoldMeleeHeavyOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmItemHoldMeleeHeavyOrder)) = num;
		}
	}

	public unsafe int topArmHoldMeleeArcaneOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmHoldMeleeArcaneOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmHoldMeleeArcaneOrder)) = num;
		}
	}

	public unsafe int topArmSleeveHoldMeleeArcaneOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmSleeveHoldMeleeArcaneOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmSleeveHoldMeleeArcaneOrder)) = num;
		}
	}

	public unsafe int topArmGloveHoldMeleeArcaneOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmGloveHoldMeleeArcaneOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmGloveHoldMeleeArcaneOrder)) = num;
		}
	}

	public unsafe int topArmItemHoldMeleeArcaneOrder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmItemHoldMeleeArcaneOrder);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topArmItemHoldMeleeArcaneOrder)) = num;
		}
	}

	public unsafe Il2CppStructArray<AnimationNames> defaultAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultAnimations);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimationNames>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe AnimationNames tempAnimationName
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationName);
			return *(AnimationNames*)num;
		}
		set
		{
			*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempAnimationName)) = animationNames;
		}
	}

	public unsafe Il2CppReferenceArray<WearableAnimatorKukouri> wearableAnimators
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wearableAnimators);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<WearableAnimatorKukouri>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wearableAnimators)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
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

	static Mannequin()
	{
		Il2CppClassPointerStore<Mannequin>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Mannequin");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Mannequin>.NativeClassPtr);
		NativeFieldInfoPtr_spriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "spriteRenderers");
		NativeFieldInfoPtr_defaultMaleSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultMaleSprites");
		NativeFieldInfoPtr_defaultFemaleSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultFemaleSprites");
		NativeFieldInfoPtr_defaultMaleShootSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultMaleShootSprite");
		NativeFieldInfoPtr_defaultFemaleShootSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultFemaleShootSprite");
		NativeFieldInfoPtr_defaultMaleHoldMeleeHeavySprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultMaleHoldMeleeHeavySprite");
		NativeFieldInfoPtr_defaultFemaleHoldMeleeHeavySprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultFemaleHoldMeleeHeavySprite");
		NativeFieldInfoPtr_defaultMaleHoldMeleeArcaneSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultMaleHoldMeleeArcaneSprite");
		NativeFieldInfoPtr_defaultFemaleHoldMeleeArcaneSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultFemaleHoldMeleeArcaneSprite");
		NativeFieldInfoPtr_directionalWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "directionalWrapper");
		NativeFieldInfoPtr_hatChildSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "hatChildSpriteRenderer");
		NativeFieldInfoPtr_topEarRingChildSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topEarRingChildSpriteRenderer");
		NativeFieldInfoPtr_eyebrowsChildSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "eyebrowsChildSpriteRenderer");
		NativeFieldInfoPtr_pivotHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "pivotHelper");
		NativeFieldInfoPtr_localPositionHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "localPositionHelper");
		NativeFieldInfoPtr_childTransformsOriginalPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "childTransformsOriginalPositions");
		NativeFieldInfoPtr_costumeSpecialChildOffsetAdds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "costumeSpecialChildOffsetAdds");
		NativeFieldInfoPtr_childTransformsDefaultPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "childTransformsDefaultPositions");
		NativeFieldInfoPtr_defaultShootArmPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultShootArmPosition");
		NativeFieldInfoPtr_shootGlovePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "shootGlovePosition");
		NativeFieldInfoPtr_shootItemPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "shootItemPosition");
		NativeFieldInfoPtr_defaultHoldMeleeHeavyArmPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultHoldMeleeHeavyArmPosition");
		NativeFieldInfoPtr_holdMeleeHeavyGlovePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "holdMeleeHeavyGlovePosition");
		NativeFieldInfoPtr_holdMeleeHeavyItemPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "holdMeleeHeavyItemPosition");
		NativeFieldInfoPtr_defaultHoldMeleeArcaneArmPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultHoldMeleeArcaneArmPosition");
		NativeFieldInfoPtr_holdMeleeArcaneGlovePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "holdMeleeArcaneGlovePosition");
		NativeFieldInfoPtr_holdMeleeArcaneItemPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "holdMeleeArcaneItemPosition");
		NativeFieldInfoPtr_contactLensesNormalOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "contactLensesNormalOrder");
		NativeFieldInfoPtr_topArmNormalOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmNormalOrder");
		NativeFieldInfoPtr_topArmSleeveNormalOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmSleeveNormalOrder");
		NativeFieldInfoPtr_topArmGloveNormalOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmGloveNormalOrder");
		NativeFieldInfoPtr_topArmItemNormalOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmItemNormalOrder");
		NativeFieldInfoPtr_topArmShootOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmShootOrder");
		NativeFieldInfoPtr_topArmSleeveShootOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmSleeveShootOrder");
		NativeFieldInfoPtr_topArmGloveShootOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmGloveShootOrder");
		NativeFieldInfoPtr_topArmItemShootOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmItemShootOrder");
		NativeFieldInfoPtr_topArmHoldMeleeHeavyOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmHoldMeleeHeavyOrder");
		NativeFieldInfoPtr_topArmSleeveHoldMeleeHeavyOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmSleeveHoldMeleeHeavyOrder");
		NativeFieldInfoPtr_topArmGloveHoldMeleeHeavyOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmGloveHoldMeleeHeavyOrder");
		NativeFieldInfoPtr_topArmItemHoldMeleeHeavyOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmItemHoldMeleeHeavyOrder");
		NativeFieldInfoPtr_topArmHoldMeleeArcaneOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmHoldMeleeArcaneOrder");
		NativeFieldInfoPtr_topArmSleeveHoldMeleeArcaneOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmSleeveHoldMeleeArcaneOrder");
		NativeFieldInfoPtr_topArmGloveHoldMeleeArcaneOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmGloveHoldMeleeArcaneOrder");
		NativeFieldInfoPtr_topArmItemHoldMeleeArcaneOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "topArmItemHoldMeleeArcaneOrder");
		NativeFieldInfoPtr_defaultAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "defaultAnimations");
		NativeFieldInfoPtr_tempAnimationName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "tempAnimationName");
		NativeFieldInfoPtr_wearableAnimators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "wearableAnimators");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_directionWrapperLocalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, "directionWrapperLocalPosition");
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, 100673577);
		NativeMethodInfoPtr_UpdateMannequin_Public_Void_IMannequin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, 100673578);
		NativeMethodInfoPtr_SetDirectionWrapperPositionIfNeeded_Private_Void_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, 100673579);
		NativeMethodInfoPtr_UpdateDirection_Private_Void_WorldItemBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, 100673580);
		NativeMethodInfoPtr_ShouldUseHoldGunAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, 100673581);
		NativeMethodInfoPtr_ShouldUseHoldMeleeHeavyAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, 100673582);
		NativeMethodInfoPtr_ShouldUseHoldMeleeArcaneAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, 100673583);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Mannequin>.NativeClassPtr, 100673584);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 128547, RefRangeEnd = 128548, XrefRangeStart = 128532, XrefRangeEnd = 128547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 128825, RefRangeEnd = 128827, XrefRangeStart = 128548, XrefRangeEnd = 128825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateMannequin(IMannequin iMannequin)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)iMannequin);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateMannequin_Public_Void_IMannequin_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128827, XrefRangeEnd = 128862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 128872, RefRangeEnd = 128873, XrefRangeStart = 128862, XrefRangeEnd = 128872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateDirection(WorldItemBase worldItemBase)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)worldItemBase);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateDirection_Private_Void_WorldItemBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool ShouldUseHoldGunAnimation(PlayerData.HandItemType handItemType, AnimationHotSpots animationHotSpots)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&handItemType);
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &animationHotSpots;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldUseHoldGunAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool ShouldUseHoldMeleeHeavyAnimation(PlayerData.HandItemType handItemType, AnimationHotSpots animationHotSpots)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&handItemType);
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &animationHotSpots;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldUseHoldMeleeHeavyAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool ShouldUseHoldMeleeArcaneAnimation(PlayerData.HandItemType handItemType, AnimationHotSpots animationHotSpots)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&handItemType);
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &animationHotSpots;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldUseHoldMeleeArcaneAnimation_Private_Boolean_HandItemType_AnimationHotSpots_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128873, XrefRangeEnd = 128878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Mannequin()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Mannequin>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public Mannequin(IntPtr pointer)
		: base(pointer)
	{
	}
}
