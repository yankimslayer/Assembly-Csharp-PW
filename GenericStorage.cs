using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public class GenericStorage : MonoBehaviour
{
	[System.Serializable]
	public class TreeShadowsArray : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_centerSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_rightSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_bottomSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_cornerSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_centerOffset;

		private static readonly System.IntPtr NativeFieldInfoPtr_rightOffset;

		private static readonly System.IntPtr NativeFieldInfoPtr_bottomOffset;

		private static readonly System.IntPtr NativeFieldInfoPtr_cornerOffset;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe Sprite centerSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite rightSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite bottomSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite cornerSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Vector2 centerOffset
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerOffset);
				return *(Vector2*)num;
			}
			set
			{
				*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_centerOffset)) = vector;
			}
		}

		public unsafe Vector2 rightOffset
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightOffset);
				return *(Vector2*)num;
			}
			set
			{
				*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rightOffset)) = vector;
			}
		}

		public unsafe Vector2 bottomOffset
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomOffset);
				return *(Vector2*)num;
			}
			set
			{
				*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomOffset)) = vector;
			}
		}

		public unsafe Vector2 cornerOffset
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerOffset);
				return *(Vector2*)num;
			}
			set
			{
				*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cornerOffset)) = vector;
			}
		}

		static TreeShadowsArray()
		{
			Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "TreeShadowsArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr);
			NativeFieldInfoPtr_centerSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, "centerSprite");
			NativeFieldInfoPtr_rightSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, "rightSprite");
			NativeFieldInfoPtr_bottomSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, "bottomSprite");
			NativeFieldInfoPtr_cornerSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, "cornerSprite");
			NativeFieldInfoPtr_centerOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, "centerOffset");
			NativeFieldInfoPtr_rightOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, "rightOffset");
			NativeFieldInfoPtr_bottomOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, "bottomOffset");
			NativeFieldInfoPtr_cornerOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, "cornerOffset");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr, 100671926);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreeShadowsArray()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeShadowsArray>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public TreeShadowsArray(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[System.Serializable]
	public sealed class WaterFallArray : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_helper;

		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeFieldInfoPtr_animations;

		public unsafe string helper
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper)), IL2CPP.ManagedStringToIl2Cpp(text));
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

		public unsafe Il2CppReferenceArray<WaterFallAnimationArray> animations
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animations);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<WaterFallAnimationArray>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		static WaterFallArray()
		{
			Il2CppClassPointerStore<WaterFallArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "WaterFallArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterFallArray>.NativeClassPtr);
			NativeFieldInfoPtr_helper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterFallArray>.NativeClassPtr, "helper");
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterFallArray>.NativeClassPtr, "blockType");
			NativeFieldInfoPtr_animations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterFallArray>.NativeClassPtr, "animations");
		}

		public WaterFallArray(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public WaterFallArray()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterFallArray>.NativeClassPtr))
		{
		}
	}

	[System.Serializable]
	public sealed class WaterFallAnimationArray : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_helper;

		private static readonly System.IntPtr NativeFieldInfoPtr_waterFallAnimationType;

		private static readonly System.IntPtr NativeFieldInfoPtr_sprites;

		public unsafe string helper
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe WaterFallAnimation.WaterFallAnimationType waterFallAnimationType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterFallAnimationType);
				return *(WaterFallAnimation.WaterFallAnimationType*)num;
			}
			set
			{
				*(WaterFallAnimation.WaterFallAnimationType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterFallAnimationType)) = waterFallAnimationType;
			}
		}

		public unsafe Il2CppReferenceArray<Sprite> sprites
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprites);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		static WaterFallAnimationArray()
		{
			Il2CppClassPointerStore<WaterFallAnimationArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "WaterFallAnimationArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterFallAnimationArray>.NativeClassPtr);
			NativeFieldInfoPtr_helper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterFallAnimationArray>.NativeClassPtr, "helper");
			NativeFieldInfoPtr_waterFallAnimationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterFallAnimationArray>.NativeClassPtr, "waterFallAnimationType");
			NativeFieldInfoPtr_sprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterFallAnimationArray>.NativeClassPtr, "sprites");
		}

		public WaterFallAnimationArray(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public WaterFallAnimationArray()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterFallAnimationArray>.NativeClassPtr))
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_abc;

	private static readonly System.IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly System.IntPtr NativeFieldInfoPtr_spriteStoragePrefabs;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationStoragePrefabs;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarStoragePrefabs;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyStoragePrefabs;

	private static readonly System.IntPtr NativeFieldInfoPtr_spriteGems;

	private static readonly System.IntPtr NativeFieldInfoPtr_spriteSeeds;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeTops;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeBottoms;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeTopOffsets;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeBottomOffsets;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeBlockImagePositions;

	private static readonly System.IntPtr NativeFieldInfoPtr_treeShadows;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterGeneric;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCenterGenericOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightGeneric;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowRightGenericOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomGeneric;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowBottomGenericOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerGeneric;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadowCornerGenericOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockImageBackgrounds;

	private static readonly System.IntPtr NativeFieldInfoPtr_stackNumberSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_ratingAvarageNumberSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockUISprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockAnotherStateSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShouldRotateEffectByDirection;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteOffsets;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockEffectOffsets;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightOffsets;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockLightScaleFactors;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockAlternativeSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockUseGenericShadow;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockShadows;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSharedMaterials;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockAlternativeSharedMaterials;

	private static readonly System.IntPtr NativeFieldInfoPtr_animalAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockDirectionSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationUISprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationPivots;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationFemaleSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationFemalePivots;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationHotSpots;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationDefaultSpriteIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationDefaultAlternativeSpriteIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationSpritesIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTypeIndexHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_hotSpotIndexHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationIndexHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarNextAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationUISprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationEyeLidsSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationPivots;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationOffsets;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationEyeLidsPivots;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationDefaultSpriteIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationDefaultEyeLidsSpriteIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationLoops;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationMaxLoopCounts;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationPlayToEnds;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationFrameRates;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationUseEyeLidsBlink;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationSpritesIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationFrameCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarTypeIndexHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarAnimationIndexHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyNextAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationUISprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationEyeLidsSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationPivots;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationOffsets;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationEyeLidsPivots;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationDefaultSpriteIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationDefaultEyeLidsSpriteIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationLoops;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationMaxLoopCounts;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationPlayToEnds;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationFrameRates;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationUseEyeLidsBlink;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationSpritesIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationFrameCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationSoundType;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyTypeIndexHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAnimationIndexHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_infoNPC;

	private static readonly System.IntPtr NativeFieldInfoPtr_questNPC;

	private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPC;

	private static readonly System.IntPtr NativeFieldInfoPtr_waterFallArray;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanTotemLevelSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanTotemLevelSpriteOffsets;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationSprite_Public_Sprite_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationSpritePivot_Public_Vector2_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationShouldHideSprite_Public_Boolean_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationHotSpots_Public_Il2CppStructArray_1_AnimationHotSpots_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesAnimationHotSpotsContainHotSpot_Public_Boolean_BlockType_AnimationHotSpots_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationEyeLidsSprite_Public_Sprite_FamiliarType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationSprite_Public_Sprite_FamiliarType_FamiliarAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationSpritePivot_Public_Vector2_FamiliarType_FamiliarAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationOffset_Public_Vector2_FamiliarType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationSpriteEyeLidsPivot_Public_Vector2_FamiliarType_FamiliarAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarType_FamiliarAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarType_FamiliarAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationLoop_Public_Boolean_FamiliarType_FamiliarAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationMaxLoopCount_Public_Int32_FamiliarType_FamiliarAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationPlayToEnd_Public_Boolean_FamiliarType_FamiliarAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationFrameRate_Public_Int32_FamiliarType_FamiliarAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationUseEyeLidsBlink_Public_Boolean_FamiliarType_FamiliarAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimations_Public_Il2CppStructArray_1_FamiliarAnimationNames_FamiliarType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarNextAnimation_Public_FamiliarAnimationNames_FamiliarType_FamiliarAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationEyeLidsSprite_Public_Sprite_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyUISprite_Public_Sprite_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationSprite_Public_Sprite_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationSpritePivot_Public_Vector2_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationOffset_Public_Vector2_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationSpriteEyeLidsPivot_Public_Vector2_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationFrameCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationFrameCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationSoundType_Public_SoundType_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationLoop_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationMaxLoopCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationPlayToEnd_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationFrameRate_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimationUseEyeLidsBlink_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesAIEnemyHaveAnimation_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyAnimations_Public_Il2CppStructArray_1_AIEnemyAnimationAnimationNames_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyNextAnimation_Public_AIEnemyAnimationAnimationNames_AIEnemyType_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationUISprite_Public_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarAnimationUISprite_Public_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItempackCoverImage_Public_Sprite_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockUISprite_Public_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDirectionUISprite_Public_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockSprite_Private_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockSpriteOffset_Public_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockSpriteOffset_Public_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockEffectSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockEffectSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockEffectSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockEffectSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRotateEffectByDirection_Public_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockAnotherStateSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockAnotherStateSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockLightSprite_Public_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockEffectOffset_Public_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockEffectOffset_Public_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockLightOffset_Public_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockLightOffset_Public_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockLightScaleFactor_Public_Single_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockAlternativeSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockAlternativeSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowCenterSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowCenterSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowCenterOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowCenterOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowRightSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowRightSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowRightOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowRightOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowBottomSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowBottomSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowBottomOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowBottomOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowCornerSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowCornerSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowCornerOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperGetBlockShadowCornerOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightAnotherStateSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightAnotherStateOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockAnimalAnimations_Public_AnimalAnimations_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockDirectionSpriteOffset_Public_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockDirectionEffectOffset_Public_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockDirectionLightOffset_Public_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockEffectDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockEffectDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockAnotherStateDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockAnotherStateDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCenterDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowRightDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowBottomDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockShadowCornerDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGemSprite_Public_Sprite_GemType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSeedSprite_Public_Sprite_BlockType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeTop_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeTop_Public_Sprite_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeBot_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeBot_Public_Sprite_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeTopOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeTopOffset_Public_Vector2_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeBotOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeBotOffset_Public_Vector2_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeBlockImagePosition_Public_Vector2_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowCenterSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowCenterSprite_Public_Sprite_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowRightSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowRightSprite_Public_Sprite_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowBottomSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowBottomSprite_Public_Sprite_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowCornerSprite_Public_Sprite_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowCornerSprite_Public_Sprite_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowCenterOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowCenterOffset_Public_Vector2_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowRightOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowRightOffset_Public_Vector2_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowBottomOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowBottomOffset_Public_Vector2_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowCornerOffset_Public_Vector2_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTreeShadowCornerOffset_Public_Vector2_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpriteForUI_Public_Sprite_InventoryKey_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpriteForUI_Public_Sprite_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCustomSpriteForUI_Public_Sprite_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_InventoryKey_BlockDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_InfoNPCVisualType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_QuestNPCVisualType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_VendorNPCVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockImageBackground_Public_Sprite_InventoryItemType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetStackNumberSprite_Public_Sprite_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetStackNumberBySprite_Public_Int32_Sprite_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRatingAvarageNumberSprite_Public_Sprite_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSharedMaterial_Public_Material_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAlternativeSharedMaterial_Public_Material_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWaterFallAnimationSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_WaterFallAnimationType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyStartEditor_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe bool abc
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_abc);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_abc)) = flag;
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

	public unsafe Il2CppReferenceArray<GameObject> spriteStoragePrefabs
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteStoragePrefabs);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteStoragePrefabs)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> animationStoragePrefabs
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationStoragePrefabs);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationStoragePrefabs)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> familiarStoragePrefabs
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarStoragePrefabs);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarStoragePrefabs)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> aiEnemyStoragePrefabs
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStoragePrefabs);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyStoragePrefabs)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> spriteGems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteGems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteGems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> spriteSeeds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteSeeds);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spriteSeeds)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> treeTops
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeTops);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeTops)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> treeBottoms
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeBottoms);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeBottoms)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> treeTopOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeTopOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeTopOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> treeBottomOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeBottomOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeBottomOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> treeBlockImagePositions
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeBlockImagePositions);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeBlockImagePositions)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TreeShadowsArray> treeShadows
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadows);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TreeShadowsArray>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_treeShadows)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Sprite blockShadowCenterGeneric
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterGeneric);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterGeneric)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Vector2 blockShadowCenterGenericOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterGenericOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCenterGenericOffset)) = vector;
		}
	}

	public unsafe Sprite blockShadowRightGeneric
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightGeneric);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightGeneric)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Vector2 blockShadowRightGenericOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightGenericOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowRightGenericOffset)) = vector;
		}
	}

	public unsafe Sprite blockShadowBottomGeneric
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomGeneric);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomGeneric)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Vector2 blockShadowBottomGenericOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomGenericOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowBottomGenericOffset)) = vector;
		}
	}

	public unsafe Sprite blockShadowCornerGeneric
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerGeneric);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerGeneric)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Vector2 blockShadowCornerGenericOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerGenericOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadowCornerGenericOffset)) = vector;
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> blockImageBackgrounds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockImageBackgrounds);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockImageBackgrounds)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> stackNumberSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stackNumberSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stackNumberSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> ratingAvarageNumberSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ratingAvarageNumberSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ratingAvarageNumberSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> blockUISprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockUISprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockUISprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sprite>> blockSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sprite>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sprite>> blockAnotherStateSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockAnotherStateSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sprite>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockAnotherStateSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sprite>> blockEffectSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sprite>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<bool> blockShouldRotateEffectByDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShouldRotateEffectByDirection);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShouldRotateEffectByDirection)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> blockLightSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightSprite);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> blockSpriteOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> blockEffectOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockEffectOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> blockLightOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<float> blockLightScaleFactors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightScaleFactors);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockLightScaleFactors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sprite>> blockAlternativeSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockAlternativeSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sprite>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockAlternativeSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<bool> blockUseGenericShadow
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockUseGenericShadow);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockUseGenericShadow)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<SpriteStorage.ShadowsArray>> blockShadows
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadows);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<SpriteStorage.ShadowsArray>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockShadows)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Material> blockSharedMaterials
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSharedMaterials);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSharedMaterials)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Material> blockAlternativeSharedMaterials
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockAlternativeSharedMaterials);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockAlternativeSharedMaterials)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<SpriteStorage.AnimalAnimations> animalAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animalAnimations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteStorage.AnimalAnimations>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animalAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<SpriteStorage.DirectionSprites> blockDirectionSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockDirectionSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpriteStorage.DirectionSprites>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockDirectionSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> animationUISprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationUISprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationUISprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sprite>> animationSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sprite>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector2>> animationPivots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationPivots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector2>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationPivots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sprite>> animationFemaleSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationFemaleSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sprite>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationFemaleSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector2>> animationFemalePivots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationFemalePivots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector2>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationFemalePivots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<AnimationHotSpots>> animationHotSpots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationHotSpots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<AnimationHotSpots>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationHotSpots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> animationDefaultSpriteIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationDefaultSpriteIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationDefaultSpriteIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> animationDefaultAlternativeSpriteIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationDefaultAlternativeSpriteIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationDefaultAlternativeSpriteIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>>> animationSpritesIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationSpritesIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationSpritesIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int blockTypeIndexHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTypeIndexHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockTypeIndexHelper)) = num;
		}
	}

	public unsafe int hotSpotIndexHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hotSpotIndexHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hotSpotIndexHelper)) = num;
		}
	}

	public unsafe int animationIndexHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationIndexHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationIndexHelper)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<FamiliarAnimationNames>> familiarAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<FamiliarAnimationNames>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<FamiliarAnimationNames>> familiarNextAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarNextAnimations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<FamiliarAnimationNames>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarNextAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> familiarAnimationUISprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationUISprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationUISprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> familiarAnimationEyeLidsSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationEyeLidsSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationEyeLidsSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sprite>> familiarAnimationSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sprite>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector2>> familiarAnimationPivots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationPivots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector2>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationPivots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> familiarAnimationOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector2>> familiarAnimationEyeLidsPivots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationEyeLidsPivots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector2>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationEyeLidsPivots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<int> familiarAnimationDefaultSpriteIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationDefaultSpriteIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationDefaultSpriteIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<int> familiarAnimationDefaultEyeLidsSpriteIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationDefaultEyeLidsSpriteIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationDefaultEyeLidsSpriteIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<bool>> familiarAnimationLoops
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationLoops);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<bool>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationLoops)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> familiarAnimationMaxLoopCounts
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationMaxLoopCounts);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationMaxLoopCounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<bool>> familiarAnimationPlayToEnds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationPlayToEnds);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<bool>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationPlayToEnds)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> familiarAnimationFrameRates
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationFrameRates);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationFrameRates)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<bool>> familiarAnimationUseEyeLidsBlink
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationUseEyeLidsBlink);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<bool>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationUseEyeLidsBlink)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>> familiarAnimationSpritesIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationSpritesIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationSpritesIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>> familiarAnimationFrameCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationFrameCount);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationFrameCount)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int familiarTypeIndexHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarTypeIndexHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarTypeIndexHelper)) = num;
		}
	}

	public unsafe int familiarAnimationIndexHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationIndexHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarAnimationIndexHelper)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<AIEnemyAnimationAnimationNames>> aiEnemyAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<AIEnemyAnimationAnimationNames>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<AIEnemyAnimationAnimationNames>> aiEnemyNextAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyNextAnimations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<AIEnemyAnimationAnimationNames>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyNextAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> aiEnemyAnimationUISprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationUISprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationUISprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> aiEnemyAnimationEyeLidsSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationEyeLidsSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationEyeLidsSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sprite>> aiEnemyAnimationSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sprite>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector2>> aiEnemyAnimationPivots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationPivots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector2>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationPivots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> aiEnemyAnimationOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<Vector2>> aiEnemyAnimationEyeLidsPivots
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationEyeLidsPivots);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<Vector2>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationEyeLidsPivots)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<int> aiEnemyAnimationDefaultSpriteIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationDefaultSpriteIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationDefaultSpriteIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<int> aiEnemyAnimationDefaultEyeLidsSpriteIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationDefaultEyeLidsSpriteIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationDefaultEyeLidsSpriteIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<bool>> aiEnemyAnimationLoops
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationLoops);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<bool>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationLoops)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> aiEnemyAnimationMaxLoopCounts
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationMaxLoopCounts);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationMaxLoopCounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<bool>> aiEnemyAnimationPlayToEnds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationPlayToEnds);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<bool>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationPlayToEnds)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> aiEnemyAnimationFrameRates
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationFrameRates);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationFrameRates)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppStructArray<bool>> aiEnemyAnimationUseEyeLidsBlink
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationUseEyeLidsBlink);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<bool>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationUseEyeLidsBlink)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>> aiEnemyAnimationSpritesIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationSpritesIndex);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationSpritesIndex)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>> aiEnemyAnimationFrameCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationFrameCount);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<int>>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationFrameCount)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<AudioManager.SoundType>>> aiEnemyAnimationSoundType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationSoundType);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppStructArray<AudioManager.SoundType>>>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationSoundType)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int aiEnemyTypeIndexHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyTypeIndexHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyTypeIndexHelper)) = num;
		}
	}

	public unsafe int aiEnemyAnimationIndexHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationIndexHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimationIndexHelper)) = num;
		}
	}

	public unsafe InfoNPC infoNPC
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoNPC);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<InfoNPC>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoNPC)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)infoNPC));
		}
	}

	public unsafe QuestNPC questNPC
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questNPC);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<QuestNPC>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questNPC)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)questNPC));
		}
	}

	public unsafe VendorNPC vendorNPC
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPC);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<VendorNPC>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPC)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)vendorNPC));
		}
	}

	public unsafe Il2CppReferenceArray<WaterFallArray> waterFallArray
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterFallArray);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<WaterFallArray>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waterFallArray)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> clanTotemLevelSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelSprites);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> clanTotemLevelSpriteOffsets
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelSpriteOffsets);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanTotemLevelSpriteOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static GenericStorage()
	{
		Il2CppClassPointerStore<GenericStorage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GenericStorage");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr);
		NativeFieldInfoPtr_abc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "abc");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_spriteStoragePrefabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "spriteStoragePrefabs");
		NativeFieldInfoPtr_animationStoragePrefabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationStoragePrefabs");
		NativeFieldInfoPtr_familiarStoragePrefabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarStoragePrefabs");
		NativeFieldInfoPtr_aiEnemyStoragePrefabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyStoragePrefabs");
		NativeFieldInfoPtr_spriteGems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "spriteGems");
		NativeFieldInfoPtr_spriteSeeds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "spriteSeeds");
		NativeFieldInfoPtr_treeTops = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "treeTops");
		NativeFieldInfoPtr_treeBottoms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "treeBottoms");
		NativeFieldInfoPtr_treeTopOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "treeTopOffsets");
		NativeFieldInfoPtr_treeBottomOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "treeBottomOffsets");
		NativeFieldInfoPtr_treeBlockImagePositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "treeBlockImagePositions");
		NativeFieldInfoPtr_treeShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "treeShadows");
		NativeFieldInfoPtr_blockShadowCenterGeneric = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadowCenterGeneric");
		NativeFieldInfoPtr_blockShadowCenterGenericOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadowCenterGenericOffset");
		NativeFieldInfoPtr_blockShadowRightGeneric = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadowRightGeneric");
		NativeFieldInfoPtr_blockShadowRightGenericOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadowRightGenericOffset");
		NativeFieldInfoPtr_blockShadowBottomGeneric = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadowBottomGeneric");
		NativeFieldInfoPtr_blockShadowBottomGenericOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadowBottomGenericOffset");
		NativeFieldInfoPtr_blockShadowCornerGeneric = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadowCornerGeneric");
		NativeFieldInfoPtr_blockShadowCornerGenericOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadowCornerGenericOffset");
		NativeFieldInfoPtr_blockImageBackgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockImageBackgrounds");
		NativeFieldInfoPtr_stackNumberSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "stackNumberSprites");
		NativeFieldInfoPtr_ratingAvarageNumberSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "ratingAvarageNumberSprites");
		NativeFieldInfoPtr_blockUISprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockUISprites");
		NativeFieldInfoPtr_blockSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockSprites");
		NativeFieldInfoPtr_blockAnotherStateSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockAnotherStateSprites");
		NativeFieldInfoPtr_blockEffectSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockEffectSprites");
		NativeFieldInfoPtr_blockShouldRotateEffectByDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShouldRotateEffectByDirection");
		NativeFieldInfoPtr_blockLightSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockLightSprite");
		NativeFieldInfoPtr_blockSpriteOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockSpriteOffsets");
		NativeFieldInfoPtr_blockEffectOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockEffectOffsets");
		NativeFieldInfoPtr_blockLightOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockLightOffsets");
		NativeFieldInfoPtr_blockLightScaleFactors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockLightScaleFactors");
		NativeFieldInfoPtr_blockAlternativeSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockAlternativeSprites");
		NativeFieldInfoPtr_blockUseGenericShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockUseGenericShadow");
		NativeFieldInfoPtr_blockShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockShadows");
		NativeFieldInfoPtr_blockSharedMaterials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockSharedMaterials");
		NativeFieldInfoPtr_blockAlternativeSharedMaterials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockAlternativeSharedMaterials");
		NativeFieldInfoPtr_animalAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animalAnimations");
		NativeFieldInfoPtr_blockDirectionSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockDirectionSprites");
		NativeFieldInfoPtr_animationUISprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationUISprites");
		NativeFieldInfoPtr_animationSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationSprites");
		NativeFieldInfoPtr_animationPivots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationPivots");
		NativeFieldInfoPtr_animationFemaleSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationFemaleSprites");
		NativeFieldInfoPtr_animationFemalePivots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationFemalePivots");
		NativeFieldInfoPtr_animationHotSpots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationHotSpots");
		NativeFieldInfoPtr_animationDefaultSpriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationDefaultSpriteIndex");
		NativeFieldInfoPtr_animationDefaultAlternativeSpriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationDefaultAlternativeSpriteIndex");
		NativeFieldInfoPtr_animationSpritesIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationSpritesIndex");
		NativeFieldInfoPtr_blockTypeIndexHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "blockTypeIndexHelper");
		NativeFieldInfoPtr_hotSpotIndexHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "hotSpotIndexHelper");
		NativeFieldInfoPtr_animationIndexHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "animationIndexHelper");
		NativeFieldInfoPtr_familiarAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimations");
		NativeFieldInfoPtr_familiarNextAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarNextAnimations");
		NativeFieldInfoPtr_familiarAnimationUISprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationUISprites");
		NativeFieldInfoPtr_familiarAnimationEyeLidsSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationEyeLidsSprites");
		NativeFieldInfoPtr_familiarAnimationSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationSprites");
		NativeFieldInfoPtr_familiarAnimationPivots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationPivots");
		NativeFieldInfoPtr_familiarAnimationOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationOffsets");
		NativeFieldInfoPtr_familiarAnimationEyeLidsPivots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationEyeLidsPivots");
		NativeFieldInfoPtr_familiarAnimationDefaultSpriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationDefaultSpriteIndex");
		NativeFieldInfoPtr_familiarAnimationDefaultEyeLidsSpriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationDefaultEyeLidsSpriteIndex");
		NativeFieldInfoPtr_familiarAnimationLoops = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationLoops");
		NativeFieldInfoPtr_familiarAnimationMaxLoopCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationMaxLoopCounts");
		NativeFieldInfoPtr_familiarAnimationPlayToEnds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationPlayToEnds");
		NativeFieldInfoPtr_familiarAnimationFrameRates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationFrameRates");
		NativeFieldInfoPtr_familiarAnimationUseEyeLidsBlink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationUseEyeLidsBlink");
		NativeFieldInfoPtr_familiarAnimationSpritesIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationSpritesIndex");
		NativeFieldInfoPtr_familiarAnimationFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationFrameCount");
		NativeFieldInfoPtr_familiarTypeIndexHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarTypeIndexHelper");
		NativeFieldInfoPtr_familiarAnimationIndexHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "familiarAnimationIndexHelper");
		NativeFieldInfoPtr_aiEnemyAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimations");
		NativeFieldInfoPtr_aiEnemyNextAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyNextAnimations");
		NativeFieldInfoPtr_aiEnemyAnimationUISprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationUISprites");
		NativeFieldInfoPtr_aiEnemyAnimationEyeLidsSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationEyeLidsSprites");
		NativeFieldInfoPtr_aiEnemyAnimationSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationSprites");
		NativeFieldInfoPtr_aiEnemyAnimationPivots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationPivots");
		NativeFieldInfoPtr_aiEnemyAnimationOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationOffsets");
		NativeFieldInfoPtr_aiEnemyAnimationEyeLidsPivots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationEyeLidsPivots");
		NativeFieldInfoPtr_aiEnemyAnimationDefaultSpriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationDefaultSpriteIndex");
		NativeFieldInfoPtr_aiEnemyAnimationDefaultEyeLidsSpriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationDefaultEyeLidsSpriteIndex");
		NativeFieldInfoPtr_aiEnemyAnimationLoops = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationLoops");
		NativeFieldInfoPtr_aiEnemyAnimationMaxLoopCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationMaxLoopCounts");
		NativeFieldInfoPtr_aiEnemyAnimationPlayToEnds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationPlayToEnds");
		NativeFieldInfoPtr_aiEnemyAnimationFrameRates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationFrameRates");
		NativeFieldInfoPtr_aiEnemyAnimationUseEyeLidsBlink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationUseEyeLidsBlink");
		NativeFieldInfoPtr_aiEnemyAnimationSpritesIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationSpritesIndex");
		NativeFieldInfoPtr_aiEnemyAnimationFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationFrameCount");
		NativeFieldInfoPtr_aiEnemyAnimationSoundType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationSoundType");
		NativeFieldInfoPtr_aiEnemyTypeIndexHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyTypeIndexHelper");
		NativeFieldInfoPtr_aiEnemyAnimationIndexHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "aiEnemyAnimationIndexHelper");
		NativeFieldInfoPtr_infoNPC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "infoNPC");
		NativeFieldInfoPtr_questNPC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "questNPC");
		NativeFieldInfoPtr_vendorNPC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "vendorNPC");
		NativeFieldInfoPtr_waterFallArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "waterFallArray");
		NativeFieldInfoPtr_clanTotemLevelSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "clanTotemLevelSprites");
		NativeFieldInfoPtr_clanTotemLevelSpriteOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, "clanTotemLevelSpriteOffsets");
		NativeMethodInfoPtr_GetAnimationSprite_Public_Sprite_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671741);
		NativeMethodInfoPtr_GetAnimationSpritePivot_Public_Vector2_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671742);
		NativeMethodInfoPtr_GetAnimationShouldHideSprite_Public_Boolean_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671743);
		NativeMethodInfoPtr_GetAnimationHotSpots_Public_Il2CppStructArray_1_AnimationHotSpots_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671744);
		NativeMethodInfoPtr_DoesAnimationHotSpotsContainHotSpot_Public_Boolean_BlockType_AnimationHotSpots_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671745);
		NativeMethodInfoPtr_GetFamiliarAnimationEyeLidsSprite_Public_Sprite_FamiliarType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671746);
		NativeMethodInfoPtr_GetFamiliarAnimationSprite_Public_Sprite_FamiliarType_FamiliarAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671747);
		NativeMethodInfoPtr_GetFamiliarAnimationSpritePivot_Public_Vector2_FamiliarType_FamiliarAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671748);
		NativeMethodInfoPtr_GetFamiliarAnimationOffset_Public_Vector2_FamiliarType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671749);
		NativeMethodInfoPtr_GetFamiliarAnimationSpriteEyeLidsPivot_Public_Vector2_FamiliarType_FamiliarAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671750);
		NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarType_FamiliarAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671751);
		NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarType_FamiliarAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671752);
		NativeMethodInfoPtr_GetFamiliarAnimationLoop_Public_Boolean_FamiliarType_FamiliarAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671753);
		NativeMethodInfoPtr_GetFamiliarAnimationMaxLoopCount_Public_Int32_FamiliarType_FamiliarAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671754);
		NativeMethodInfoPtr_GetFamiliarAnimationPlayToEnd_Public_Boolean_FamiliarType_FamiliarAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671755);
		NativeMethodInfoPtr_GetFamiliarAnimationFrameRate_Public_Int32_FamiliarType_FamiliarAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671756);
		NativeMethodInfoPtr_GetFamiliarAnimationUseEyeLidsBlink_Public_Boolean_FamiliarType_FamiliarAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671757);
		NativeMethodInfoPtr_GetFamiliarAnimations_Public_Il2CppStructArray_1_FamiliarAnimationNames_FamiliarType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671758);
		NativeMethodInfoPtr_GetFamiliarNextAnimation_Public_FamiliarAnimationNames_FamiliarType_FamiliarAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671759);
		NativeMethodInfoPtr_GetAIEnemyAnimationEyeLidsSprite_Public_Sprite_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671760);
		NativeMethodInfoPtr_GetAIEnemyUISprite_Public_Sprite_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671761);
		NativeMethodInfoPtr_GetAIEnemyAnimationSprite_Public_Sprite_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671762);
		NativeMethodInfoPtr_GetAIEnemyAnimationSpritePivot_Public_Vector2_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671763);
		NativeMethodInfoPtr_GetAIEnemyAnimationOffset_Public_Vector2_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671764);
		NativeMethodInfoPtr_GetAIEnemyAnimationSpriteEyeLidsPivot_Public_Vector2_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671765);
		NativeMethodInfoPtr_GetAIEnemyAnimationFrameCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671766);
		NativeMethodInfoPtr_GetAIEnemyAnimationFrameCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671767);
		NativeMethodInfoPtr_GetAIEnemyAnimationSoundType_Public_SoundType_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671768);
		NativeMethodInfoPtr_GetAIEnemyAnimationLoop_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671769);
		NativeMethodInfoPtr_GetAIEnemyAnimationMaxLoopCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671770);
		NativeMethodInfoPtr_GetAIEnemyAnimationPlayToEnd_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671771);
		NativeMethodInfoPtr_GetAIEnemyAnimationFrameRate_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671772);
		NativeMethodInfoPtr_GetAIEnemyAnimationUseEyeLidsBlink_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671773);
		NativeMethodInfoPtr_DoesAIEnemyHaveAnimation_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671774);
		NativeMethodInfoPtr_GetAIEnemyAnimations_Public_Il2CppStructArray_1_AIEnemyAnimationAnimationNames_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671775);
		NativeMethodInfoPtr_GetAIEnemyNextAnimation_Public_AIEnemyAnimationAnimationNames_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671776);
		NativeMethodInfoPtr_GetAnimationUISprite_Public_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671777);
		NativeMethodInfoPtr_GetFamiliarAnimationUISprite_Public_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671778);
		NativeMethodInfoPtr_GetItempackCoverImage_Public_Sprite_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671779);
		NativeMethodInfoPtr_GetBlockUISprite_Public_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671780);
		NativeMethodInfoPtr_GetDirectionUISprite_Public_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671781);
		NativeMethodInfoPtr_GetBlockSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671782);
		NativeMethodInfoPtr_HelperGetBlockSprite_Private_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671783);
		NativeMethodInfoPtr_GetBlockSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671784);
		NativeMethodInfoPtr_HelperGetBlockSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671785);
		NativeMethodInfoPtr_GetBlockSpriteOffset_Public_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671786);
		NativeMethodInfoPtr_HelperGetBlockSpriteOffset_Public_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671787);
		NativeMethodInfoPtr_GetBlockEffectSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671788);
		NativeMethodInfoPtr_HelperGetBlockEffectSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671789);
		NativeMethodInfoPtr_GetBlockEffectSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671790);
		NativeMethodInfoPtr_HelperGetBlockEffectSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671791);
		NativeMethodInfoPtr_GetRotateEffectByDirection_Public_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671792);
		NativeMethodInfoPtr_GetBlockAnotherStateSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671793);
		NativeMethodInfoPtr_HelperGetBlockAnotherStateSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671794);
		NativeMethodInfoPtr_GetBlockAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671795);
		NativeMethodInfoPtr_HelperGetBlockAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671796);
		NativeMethodInfoPtr_GetBlockLightSprite_Public_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671797);
		NativeMethodInfoPtr_GetBlockEffectOffset_Public_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671798);
		NativeMethodInfoPtr_HelperGetBlockEffectOffset_Public_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671799);
		NativeMethodInfoPtr_GetBlockLightOffset_Public_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671800);
		NativeMethodInfoPtr_HelperGetBlockLightOffset_Public_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671801);
		NativeMethodInfoPtr_GetBlockLightScaleFactor_Public_Single_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671802);
		NativeMethodInfoPtr_GetBlockAlternativeSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671803);
		NativeMethodInfoPtr_GetBlockAlternativeSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671804);
		NativeMethodInfoPtr_GetBlockShadowCenterSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671805);
		NativeMethodInfoPtr_HelperGetBlockShadowCenterSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671806);
		NativeMethodInfoPtr_GetBlockShadowCenterSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671807);
		NativeMethodInfoPtr_HelperGetBlockShadowCenterSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671808);
		NativeMethodInfoPtr_GetBlockShadowCenterOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671809);
		NativeMethodInfoPtr_HelperGetBlockShadowCenterOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671810);
		NativeMethodInfoPtr_GetBlockShadowCenterOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671811);
		NativeMethodInfoPtr_HelperGetBlockShadowCenterOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671812);
		NativeMethodInfoPtr_GetBlockShadowRightSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671813);
		NativeMethodInfoPtr_HelperGetBlockShadowRightSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671814);
		NativeMethodInfoPtr_GetBlockShadowRightSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671815);
		NativeMethodInfoPtr_HelperGetBlockShadowRightSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671816);
		NativeMethodInfoPtr_GetBlockShadowRightOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671817);
		NativeMethodInfoPtr_HelperGetBlockShadowRightOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671818);
		NativeMethodInfoPtr_GetBlockShadowRightOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671819);
		NativeMethodInfoPtr_HelperGetBlockShadowRightOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671820);
		NativeMethodInfoPtr_GetBlockShadowBottomSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671821);
		NativeMethodInfoPtr_HelperGetBlockShadowBottomSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671822);
		NativeMethodInfoPtr_GetBlockShadowBottomSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671823);
		NativeMethodInfoPtr_HelperGetBlockShadowBottomSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671824);
		NativeMethodInfoPtr_GetBlockShadowBottomOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671825);
		NativeMethodInfoPtr_HelperGetBlockShadowBottomOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671826);
		NativeMethodInfoPtr_GetBlockShadowBottomOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671827);
		NativeMethodInfoPtr_HelperGetBlockShadowBottomOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671828);
		NativeMethodInfoPtr_GetBlockShadowCornerSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671829);
		NativeMethodInfoPtr_HelperGetBlockShadowCornerSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671830);
		NativeMethodInfoPtr_GetBlockShadowCornerSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671831);
		NativeMethodInfoPtr_HelperGetBlockShadowCornerSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671832);
		NativeMethodInfoPtr_GetBlockShadowCornerOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671833);
		NativeMethodInfoPtr_HelperGetBlockShadowCornerOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671834);
		NativeMethodInfoPtr_GetBlockShadowCornerOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671835);
		NativeMethodInfoPtr_HelperGetBlockShadowCornerOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671836);
		NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671837);
		NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671838);
		NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671839);
		NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671840);
		NativeMethodInfoPtr_GetBlockShadowRightAnotherStateSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671841);
		NativeMethodInfoPtr_GetBlockShadowRightAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671842);
		NativeMethodInfoPtr_GetBlockShadowRightAnotherStateOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671843);
		NativeMethodInfoPtr_GetBlockShadowRightAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671844);
		NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671845);
		NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671846);
		NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671847);
		NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671848);
		NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671849);
		NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671850);
		NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671851);
		NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671852);
		NativeMethodInfoPtr_GetBlockAnimalAnimations_Public_AnimalAnimations_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671853);
		NativeMethodInfoPtr_GetBlockDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671854);
		NativeMethodInfoPtr_GetBlockDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671855);
		NativeMethodInfoPtr_GetBlockDirectionSpriteOffset_Public_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671856);
		NativeMethodInfoPtr_GetBlockDirectionEffectOffset_Public_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671857);
		NativeMethodInfoPtr_GetBlockDirectionLightOffset_Public_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671858);
		NativeMethodInfoPtr_GetBlockEffectDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671859);
		NativeMethodInfoPtr_GetBlockEffectDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671860);
		NativeMethodInfoPtr_GetBlockAnotherStateDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671861);
		NativeMethodInfoPtr_GetBlockAnotherStateDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671862);
		NativeMethodInfoPtr_GetBlockShadowCenterDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671863);
		NativeMethodInfoPtr_GetBlockShadowCenterDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671864);
		NativeMethodInfoPtr_GetBlockShadowCenterDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671865);
		NativeMethodInfoPtr_GetBlockShadowCenterDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671866);
		NativeMethodInfoPtr_GetBlockShadowRightDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671867);
		NativeMethodInfoPtr_GetBlockShadowRightDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671868);
		NativeMethodInfoPtr_GetBlockShadowRightDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671869);
		NativeMethodInfoPtr_GetBlockShadowRightDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671870);
		NativeMethodInfoPtr_GetBlockShadowBottomDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671871);
		NativeMethodInfoPtr_GetBlockShadowBottomDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671872);
		NativeMethodInfoPtr_GetBlockShadowBottomDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671873);
		NativeMethodInfoPtr_GetBlockShadowBottomDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671874);
		NativeMethodInfoPtr_GetBlockShadowCornerDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671875);
		NativeMethodInfoPtr_GetBlockShadowCornerDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671876);
		NativeMethodInfoPtr_GetBlockShadowCornerDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671877);
		NativeMethodInfoPtr_GetBlockShadowCornerDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671878);
		NativeMethodInfoPtr_GetGemSprite_Public_Sprite_GemType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671879);
		NativeMethodInfoPtr_GetSeedSprite_Public_Sprite_BlockType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671880);
		NativeMethodInfoPtr_GetTreeTop_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671881);
		NativeMethodInfoPtr_GetTreeTop_Public_Sprite_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671882);
		NativeMethodInfoPtr_GetTreeBot_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671883);
		NativeMethodInfoPtr_GetTreeBot_Public_Sprite_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671884);
		NativeMethodInfoPtr_GetTreeTopOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671885);
		NativeMethodInfoPtr_GetTreeTopOffset_Public_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671886);
		NativeMethodInfoPtr_GetTreeBotOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671887);
		NativeMethodInfoPtr_GetTreeBotOffset_Public_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671888);
		NativeMethodInfoPtr_GetTreeBlockImagePosition_Public_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671889);
		NativeMethodInfoPtr_GetTreeShadowCenterSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671890);
		NativeMethodInfoPtr_GetTreeShadowCenterSprite_Public_Sprite_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671891);
		NativeMethodInfoPtr_GetTreeShadowRightSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671892);
		NativeMethodInfoPtr_GetTreeShadowRightSprite_Public_Sprite_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671893);
		NativeMethodInfoPtr_GetTreeShadowBottomSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671894);
		NativeMethodInfoPtr_GetTreeShadowBottomSprite_Public_Sprite_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671895);
		NativeMethodInfoPtr_GetTreeShadowCornerSprite_Public_Sprite_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671896);
		NativeMethodInfoPtr_GetTreeShadowCornerSprite_Public_Sprite_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671897);
		NativeMethodInfoPtr_GetTreeShadowCenterOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671898);
		NativeMethodInfoPtr_GetTreeShadowCenterOffset_Public_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671899);
		NativeMethodInfoPtr_GetTreeShadowRightOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671900);
		NativeMethodInfoPtr_GetTreeShadowRightOffset_Public_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671901);
		NativeMethodInfoPtr_GetTreeShadowBottomOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671902);
		NativeMethodInfoPtr_GetTreeShadowBottomOffset_Public_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671903);
		NativeMethodInfoPtr_GetTreeShadowCornerOffset_Public_Vector2_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671904);
		NativeMethodInfoPtr_GetTreeShadowCornerOffset_Public_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671905);
		NativeMethodInfoPtr_GetSpriteForUI_Public_Sprite_InventoryKey_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671906);
		NativeMethodInfoPtr_GetSpriteForUI_Public_Sprite_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671907);
		NativeMethodInfoPtr_GetCustomSpriteForUI_Public_Sprite_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671908);
		NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_InventoryKey_BlockDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671909);
		NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671910);
		NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_InfoNPCVisualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671911);
		NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_QuestNPCVisualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671912);
		NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_VendorNPCVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671913);
		NativeMethodInfoPtr_GetBlockImageBackground_Public_Sprite_InventoryItemType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671914);
		NativeMethodInfoPtr_GetStackNumberSprite_Public_Sprite_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671915);
		NativeMethodInfoPtr_GetStackNumberBySprite_Public_Int32_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671916);
		NativeMethodInfoPtr_GetRatingAvarageNumberSprite_Public_Sprite_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671917);
		NativeMethodInfoPtr_GetSharedMaterial_Public_Material_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671918);
		NativeMethodInfoPtr_GetAlternativeSharedMaterial_Public_Material_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671919);
		NativeMethodInfoPtr_GetWaterFallAnimationSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_WaterFallAnimationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671920);
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671921);
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671922);
		NativeMethodInfoPtr_MyStartEditor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671923);
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671924);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr, 100671925);
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 106373, RefRangeEnd = 106387, XrefRangeStart = 106339, XrefRangeEnd = 106373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetAnimationSprite(PlayerData.Gender gender, World.BlockType blockType, AnimationHotSpots hotSpot, AnimationNames animationName, int frameIndex, bool useAlternative = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&gender);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &hotSpot;
		*(AnimationNames**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAlternative;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationSprite_Public_Sprite_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 106420, RefRangeEnd = 106434, XrefRangeStart = 106387, XrefRangeEnd = 106420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetAnimationSpritePivot(PlayerData.Gender gender, World.BlockType blockType, AnimationHotSpots hotSpot, AnimationNames animationName, int frameIndex, bool useAlternative = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&gender);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &hotSpot;
		*(AnimationNames**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAlternative;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationSpritePivot_Public_Vector2_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106449, RefRangeEnd = 106451, XrefRangeStart = 106434, XrefRangeEnd = 106449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetAnimationShouldHideSprite(PlayerData.Gender gender, World.BlockType blockType, AnimationHotSpots hotSpot, AnimationNames animationName, int frameIndex, bool useAlternative = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&gender);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &hotSpot;
		*(AnimationNames**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAlternative;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationShouldHideSprite_Public_Boolean_Gender_BlockType_AnimationHotSpots_AnimationNames_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 106455, RefRangeEnd = 106466, XrefRangeStart = 106451, XrefRangeEnd = 106455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<AnimationHotSpots> GetAnimationHotSpots(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationHotSpots_Public_Il2CppStructArray_1_AnimationHotSpots_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimationHotSpots>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106468, RefRangeEnd = 106470, XrefRangeStart = 106466, XrefRangeEnd = 106468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesAnimationHotSpotsContainHotSpot(World.BlockType blockType, AnimationHotSpots animationHotSpot)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(AnimationHotSpots**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationHotSpot;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesAnimationHotSpotsContainHotSpot_Public_Boolean_BlockType_AnimationHotSpots_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106470, XrefRangeEnd = 106471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetFamiliarAnimationEyeLidsSprite(FamiliarType familiarType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationEyeLidsSprite_Public_Sprite_FamiliarType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106474, RefRangeEnd = 106475, XrefRangeStart = 106471, XrefRangeEnd = 106474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetFamiliarAnimationSprite(FamiliarType familiarType, FamiliarAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationSprite_Public_Sprite_FamiliarType_FamiliarAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106482, RefRangeEnd = 106483, XrefRangeStart = 106475, XrefRangeEnd = 106482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetFamiliarAnimationSpritePivot(FamiliarType familiarType, FamiliarAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationSpritePivot_Public_Vector2_FamiliarType_FamiliarAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106484, RefRangeEnd = 106486, XrefRangeStart = 106483, XrefRangeEnd = 106484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetFamiliarAnimationOffset(FamiliarType familiarType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationOffset_Public_Vector2_FamiliarType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106493, RefRangeEnd = 106495, XrefRangeStart = 106486, XrefRangeEnd = 106493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetFamiliarAnimationSpriteEyeLidsPivot(FamiliarType familiarType, FamiliarAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationSpriteEyeLidsPivot_Public_Vector2_FamiliarType_FamiliarAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106495, XrefRangeEnd = 106497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetFamiliarAnimationFrameCount(FamiliarType familiarType, FamiliarAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarType_FamiliarAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106497, XrefRangeEnd = 106498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetFamiliarAnimationFrameCount(FamiliarType familiarType, FamiliarAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationFrameCount_Public_Int32_FamiliarType_FamiliarAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106498, XrefRangeEnd = 106499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetFamiliarAnimationLoop(FamiliarType familiarType, FamiliarAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationLoop_Public_Boolean_FamiliarType_FamiliarAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106499, XrefRangeEnd = 106500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetFamiliarAnimationMaxLoopCount(FamiliarType familiarType, FamiliarAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationMaxLoopCount_Public_Int32_FamiliarType_FamiliarAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106500, XrefRangeEnd = 106501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetFamiliarAnimationPlayToEnd(FamiliarType familiarType, FamiliarAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationPlayToEnd_Public_Boolean_FamiliarType_FamiliarAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106501, XrefRangeEnd = 106502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetFamiliarAnimationFrameRate(FamiliarType familiarType, FamiliarAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationFrameRate_Public_Int32_FamiliarType_FamiliarAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106502, XrefRangeEnd = 106503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetFamiliarAnimationUseEyeLidsBlink(FamiliarType familiarType, FamiliarAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationUseEyeLidsBlink_Public_Boolean_FamiliarType_FamiliarAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106507, RefRangeEnd = 106509, XrefRangeStart = 106503, XrefRangeEnd = 106507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<FamiliarAnimationNames> GetFamiliarAnimations(FamiliarType familiarType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimations_Public_Il2CppStructArray_1_FamiliarAnimationNames_FamiliarType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<FamiliarAnimationNames>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106509, XrefRangeEnd = 106510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FamiliarAnimationNames GetFamiliarNextAnimation(FamiliarType familiarType, FamiliarAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&familiarType);
		*(FamiliarAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarNextAnimation_Public_FamiliarAnimationNames_FamiliarType_FamiliarAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FamiliarAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106510, XrefRangeEnd = 106511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetAIEnemyAnimationEyeLidsSprite(AIEnemyType aiEnemyType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationEyeLidsSprite_Public_Sprite_AIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106511, XrefRangeEnd = 106521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetAIEnemyUISprite(AIEnemyType aiEnemyType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyUISprite_Public_Sprite_AIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106524, RefRangeEnd = 106525, XrefRangeStart = 106521, XrefRangeEnd = 106524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetAIEnemyAnimationSprite(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationSprite_Public_Sprite_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106532, RefRangeEnd = 106533, XrefRangeStart = 106525, XrefRangeEnd = 106532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetAIEnemyAnimationSpritePivot(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationSpritePivot_Public_Vector2_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106533, XrefRangeEnd = 106534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetAIEnemyAnimationOffset(AIEnemyType aiEnemyType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationOffset_Public_Vector2_AIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106541, RefRangeEnd = 106543, XrefRangeStart = 106534, XrefRangeEnd = 106541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetAIEnemyAnimationSpriteEyeLidsPivot(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationSpriteEyeLidsPivot_Public_Vector2_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106543, XrefRangeEnd = 106545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetAIEnemyAnimationFrameCount(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationFrameCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 106546, RefRangeEnd = 106551, XrefRangeStart = 106545, XrefRangeEnd = 106546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetAIEnemyAnimationFrameCount(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationFrameCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106551, XrefRangeEnd = 106553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioManager.SoundType GetAIEnemyAnimationSoundType(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName, int frameIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationSoundType_Public_SoundType_AIEnemyType_AIEnemyAnimationAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AudioManager.SoundType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106553, XrefRangeEnd = 106554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetAIEnemyAnimationLoop(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationLoop_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106554, XrefRangeEnd = 106555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetAIEnemyAnimationMaxLoopCount(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationMaxLoopCount_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106555, XrefRangeEnd = 106556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetAIEnemyAnimationPlayToEnd(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationPlayToEnd_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 106557, RefRangeEnd = 106562, XrefRangeStart = 106556, XrefRangeEnd = 106557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetAIEnemyAnimationFrameRate(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationFrameRate_Public_Int32_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106562, XrefRangeEnd = 106563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetAIEnemyAnimationUseEyeLidsBlink(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimationUseEyeLidsBlink_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106563, XrefRangeEnd = 106565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesAIEnemyHaveAnimation(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animation;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesAIEnemyHaveAnimation_Public_Boolean_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106569, RefRangeEnd = 106571, XrefRangeStart = 106565, XrefRangeEnd = 106569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<AIEnemyAnimationAnimationNames> GetAIEnemyAnimations(AIEnemyType aiEnemyType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyAnimations_Public_Il2CppStructArray_1_AIEnemyAnimationAnimationNames_AIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AIEnemyAnimationAnimationNames>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106571, XrefRangeEnd = 106572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIEnemyAnimationAnimationNames GetAIEnemyNextAnimation(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyType);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyNextAnimation_Public_AIEnemyAnimationAnimationNames_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyAnimationAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106572, XrefRangeEnd = 106582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetAnimationUISprite(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationUISprite_Public_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106596, RefRangeEnd = 106597, XrefRangeStart = 106582, XrefRangeEnd = 106596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetFamiliarAnimationUISprite(World.BlockType familiarBlockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarAnimationUISprite_Public_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 57413, RefRangeEnd = 57414, XrefRangeStart = 57413, XrefRangeEnd = 57414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetItempackCoverImage(string imageName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(imageName);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItempackCoverImage_Public_Sprite_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(23)]
	[CachedScanResults(RefRangeStart = 106607, RefRangeEnd = 106630, XrefRangeStart = 106597, XrefRangeEnd = 106607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockUISprite(World.BlockType blockType, BlockDirection blockDirection = BlockDirection.None)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockUISprite_Public_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(178)]
	[CachedScanResults(RefRangeStart = 106643, RefRangeEnd = 106821, XrefRangeStart = 106630, XrefRangeEnd = 106643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetDirectionUISprite(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDirectionUISprite_Public_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 106823, RefRangeEnd = 106828, XrefRangeStart = 106821, XrefRangeEnd = 106823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(22)]
	[CachedScanResults(RefRangeStart = 106829, RefRangeEnd = 106851, XrefRangeStart = 106828, XrefRangeEnd = 106829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite HelperGetBlockSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockSprite_Private_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106851, XrefRangeEnd = 106853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106854, RefRangeEnd = 106856, XrefRangeStart = 106853, XrefRangeEnd = 106854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> HelperGetBlockSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 106860, RefRangeEnd = 106870, XrefRangeStart = 106856, XrefRangeEnd = 106860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockSpriteOffset(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockSpriteOffset_Public_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 106871, RefRangeEnd = 106875, XrefRangeStart = 106870, XrefRangeEnd = 106871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 HelperGetBlockSpriteOffset(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockSpriteOffset_Public_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106875, XrefRangeEnd = 106877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockEffectSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockEffectSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 106878, RefRangeEnd = 106885, XrefRangeStart = 106877, XrefRangeEnd = 106878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite HelperGetBlockEffectSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockEffectSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106885, XrefRangeEnd = 106887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockEffectSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockEffectSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106888, RefRangeEnd = 106889, XrefRangeStart = 106887, XrefRangeEnd = 106888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> HelperGetBlockEffectSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockEffectSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106890, RefRangeEnd = 106891, XrefRangeStart = 106889, XrefRangeEnd = 106890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool GetRotateEffectByDirection(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRotateEffectByDirection_Public_Boolean_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106891, XrefRangeEnd = 106893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockAnotherStateSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockAnotherStateSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 106894, RefRangeEnd = 106902, XrefRangeStart = 106893, XrefRangeEnd = 106894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite HelperGetBlockAnotherStateSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockAnotherStateSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106902, XrefRangeEnd = 106904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockAnotherStateSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106905, RefRangeEnd = 106906, XrefRangeStart = 106904, XrefRangeEnd = 106905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> HelperGetBlockAnotherStateSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106907, RefRangeEnd = 106908, XrefRangeStart = 106906, XrefRangeEnd = 106907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockLightSprite(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockLightSprite_Public_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 106912, RefRangeEnd = 106919, XrefRangeStart = 106908, XrefRangeEnd = 106912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockEffectOffset(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockEffectOffset_Public_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106920, RefRangeEnd = 106922, XrefRangeStart = 106919, XrefRangeEnd = 106920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 HelperGetBlockEffectOffset(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockEffectOffset_Public_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 106926, RefRangeEnd = 106929, XrefRangeStart = 106922, XrefRangeEnd = 106926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockLightOffset(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockLightOffset_Public_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106930, RefRangeEnd = 106932, XrefRangeStart = 106929, XrefRangeEnd = 106930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 HelperGetBlockLightOffset(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockLightOffset_Public_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106933, RefRangeEnd = 106934, XrefRangeStart = 106932, XrefRangeEnd = 106933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetBlockLightScaleFactor(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockLightScaleFactor_Public_Single_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 106935, RefRangeEnd = 106963, XrefRangeStart = 106934, XrefRangeEnd = 106935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockAlternativeSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockAlternativeSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106963, XrefRangeEnd = 106964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockAlternativeSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockAlternativeSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 106967, RefRangeEnd = 106973, XrefRangeStart = 106964, XrefRangeEnd = 106967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowCenterSprite(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 106974, RefRangeEnd = 106976, XrefRangeStart = 106973, XrefRangeEnd = 106974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite HelperGetBlockShadowCenterSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowCenterSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106976, XrefRangeEnd = 106979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowCenterSprites(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 106989, RefRangeEnd = 106993, XrefRangeStart = 106979, XrefRangeEnd = 106989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> HelperGetBlockShadowCenterSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowCenterSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 106996, RefRangeEnd = 107000, XrefRangeStart = 106993, XrefRangeEnd = 106996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowCenterOffset(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107002, RefRangeEnd = 107004, XrefRangeStart = 107000, XrefRangeEnd = 107002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 HelperGetBlockShadowCenterOffset(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowCenterOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107004, XrefRangeEnd = 107007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowCenterOffsets(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107011, RefRangeEnd = 107014, XrefRangeStart = 107007, XrefRangeEnd = 107011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> HelperGetBlockShadowCenterOffsets(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowCenterOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 107017, RefRangeEnd = 107023, XrefRangeStart = 107014, XrefRangeEnd = 107017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowRightSprite(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107024, RefRangeEnd = 107026, XrefRangeStart = 107023, XrefRangeEnd = 107024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite HelperGetBlockShadowRightSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowRightSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107026, XrefRangeEnd = 107029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowRightSprites(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107039, RefRangeEnd = 107043, XrefRangeStart = 107029, XrefRangeEnd = 107039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> HelperGetBlockShadowRightSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowRightSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107046, RefRangeEnd = 107050, XrefRangeStart = 107043, XrefRangeEnd = 107046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowRightOffset(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107052, RefRangeEnd = 107054, XrefRangeStart = 107050, XrefRangeEnd = 107052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 HelperGetBlockShadowRightOffset(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowRightOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107054, XrefRangeEnd = 107057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowRightOffsets(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107061, RefRangeEnd = 107064, XrefRangeStart = 107057, XrefRangeEnd = 107061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> HelperGetBlockShadowRightOffsets(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowRightOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 107067, RefRangeEnd = 107073, XrefRangeStart = 107064, XrefRangeEnd = 107067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowBottomSprite(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107074, RefRangeEnd = 107076, XrefRangeStart = 107073, XrefRangeEnd = 107074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite HelperGetBlockShadowBottomSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowBottomSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107076, XrefRangeEnd = 107079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowBottomSprites(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107089, RefRangeEnd = 107093, XrefRangeStart = 107079, XrefRangeEnd = 107089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> HelperGetBlockShadowBottomSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowBottomSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107096, RefRangeEnd = 107100, XrefRangeStart = 107093, XrefRangeEnd = 107096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowBottomOffset(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107102, RefRangeEnd = 107104, XrefRangeStart = 107100, XrefRangeEnd = 107102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 HelperGetBlockShadowBottomOffset(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowBottomOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107104, XrefRangeEnd = 107107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowBottomOffsets(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107111, RefRangeEnd = 107114, XrefRangeStart = 107107, XrefRangeEnd = 107111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> HelperGetBlockShadowBottomOffsets(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowBottomOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 107117, RefRangeEnd = 107123, XrefRangeStart = 107114, XrefRangeEnd = 107117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowCornerSprite(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerSprite_Public_Sprite_BlockType_BlockDirection_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107124, RefRangeEnd = 107126, XrefRangeStart = 107123, XrefRangeEnd = 107124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite HelperGetBlockShadowCornerSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowCornerSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107126, XrefRangeEnd = 107129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowCornerSprites(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107139, RefRangeEnd = 107143, XrefRangeStart = 107129, XrefRangeEnd = 107139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> HelperGetBlockShadowCornerSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowCornerSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107146, RefRangeEnd = 107150, XrefRangeStart = 107143, XrefRangeEnd = 107146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowCornerOffset(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerOffset_Public_Vector2_BlockType_BlockDirection_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107152, RefRangeEnd = 107154, XrefRangeStart = 107150, XrefRangeEnd = 107152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 HelperGetBlockShadowCornerOffset(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowCornerOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107154, XrefRangeEnd = 107157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowCornerOffsets(World.BlockType blockType, BlockDirection blockDirection, bool useAnotherState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useAnotherState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107161, RefRangeEnd = 107164, XrefRangeStart = 107157, XrefRangeEnd = 107161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> HelperGetBlockShadowCornerOffsets(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperGetBlockShadowCornerOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107164, XrefRangeEnd = 107165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowCenterAnotherStateSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107175, RefRangeEnd = 107177, XrefRangeStart = 107165, XrefRangeEnd = 107175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowCenterAnotherStateSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107177, XrefRangeEnd = 107178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowCenterAnotherStateOffset(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107183, RefRangeEnd = 107184, XrefRangeStart = 107178, XrefRangeEnd = 107183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowCenterAnotherStateOffsets(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107184, XrefRangeEnd = 107185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowRightAnotherStateSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightAnotherStateSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107195, RefRangeEnd = 107197, XrefRangeStart = 107185, XrefRangeEnd = 107195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowRightAnotherStateSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107197, XrefRangeEnd = 107198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowRightAnotherStateOffset(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightAnotherStateOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107203, RefRangeEnd = 107204, XrefRangeStart = 107198, XrefRangeEnd = 107203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowRightAnotherStateOffsets(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107204, XrefRangeEnd = 107205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowBottomAnotherStateSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107215, RefRangeEnd = 107217, XrefRangeStart = 107205, XrefRangeEnd = 107215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowBottomAnotherStateSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107217, XrefRangeEnd = 107218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowBottomAnotherStateOffset(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107223, RefRangeEnd = 107224, XrefRangeStart = 107218, XrefRangeEnd = 107223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowBottomAnotherStateOffsets(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107224, XrefRangeEnd = 107225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowCornerAnotherStateSprite(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107235, RefRangeEnd = 107237, XrefRangeStart = 107225, XrefRangeEnd = 107235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowCornerAnotherStateSprites(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107237, XrefRangeEnd = 107238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowCornerAnotherStateOffset(World.BlockType blockType, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107243, RefRangeEnd = 107244, XrefRangeStart = 107238, XrefRangeEnd = 107243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowCornerAnotherStateOffsets(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerAnotherStateOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107244, XrefRangeEnd = 107245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SpriteStorage.AnimalAnimations GetBlockAnimalAnimations(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockAnimalAnimations_Public_AnimalAnimations_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteStorage.AnimalAnimations>(intPtr) : null;
	}

	[CallerCount(17)]
	[CachedScanResults(RefRangeStart = 107249, RefRangeEnd = 107266, XrefRangeStart = 107245, XrefRangeEnd = 107249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockDirectionSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107270, RefRangeEnd = 107272, XrefRangeStart = 107266, XrefRangeEnd = 107270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockDirectionSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107272, XrefRangeEnd = 107276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockDirectionSpriteOffset(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockDirectionSpriteOffset_Public_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107276, XrefRangeEnd = 107280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockDirectionEffectOffset(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockDirectionEffectOffset_Public_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107280, XrefRangeEnd = 107284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockDirectionLightOffset(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockDirectionLightOffset_Public_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 107288, RefRangeEnd = 107294, XrefRangeStart = 107284, XrefRangeEnd = 107288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockEffectDirectionSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockEffectDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107298, RefRangeEnd = 107299, XrefRangeStart = 107294, XrefRangeEnd = 107298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockEffectDirectionSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockEffectDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 107303, RefRangeEnd = 107309, XrefRangeStart = 107299, XrefRangeEnd = 107303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockAnotherStateDirectionSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockAnotherStateDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107313, RefRangeEnd = 107314, XrefRangeStart = 107309, XrefRangeEnd = 107313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockAnotherStateDirectionSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockAnotherStateDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107318, RefRangeEnd = 107319, XrefRangeStart = 107314, XrefRangeEnd = 107318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowCenterDirectionSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107328, RefRangeEnd = 107331, XrefRangeStart = 107319, XrefRangeEnd = 107328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowCenterDirectionSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107335, RefRangeEnd = 107336, XrefRangeStart = 107331, XrefRangeEnd = 107335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowCenterDirectionOffset(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107344, RefRangeEnd = 107346, XrefRangeStart = 107336, XrefRangeEnd = 107344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowCenterDirectionOffsets(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCenterDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107350, RefRangeEnd = 107351, XrefRangeStart = 107346, XrefRangeEnd = 107350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowRightDirectionSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107360, RefRangeEnd = 107363, XrefRangeStart = 107351, XrefRangeEnd = 107360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowRightDirectionSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107367, RefRangeEnd = 107368, XrefRangeStart = 107363, XrefRangeEnd = 107367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowRightDirectionOffset(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107376, RefRangeEnd = 107378, XrefRangeStart = 107368, XrefRangeEnd = 107376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowRightDirectionOffsets(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowRightDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107382, RefRangeEnd = 107383, XrefRangeStart = 107378, XrefRangeEnd = 107382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowBottomDirectionSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107392, RefRangeEnd = 107395, XrefRangeStart = 107383, XrefRangeEnd = 107392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowBottomDirectionSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107399, RefRangeEnd = 107400, XrefRangeStart = 107395, XrefRangeEnd = 107399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowBottomDirectionOffset(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107408, RefRangeEnd = 107410, XrefRangeStart = 107400, XrefRangeEnd = 107408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowBottomDirectionOffsets(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowBottomDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107414, RefRangeEnd = 107415, XrefRangeStart = 107410, XrefRangeEnd = 107414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetBlockShadowCornerDirectionSprite(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerDirectionSprite_Public_Sprite_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107424, RefRangeEnd = 107427, XrefRangeStart = 107415, XrefRangeEnd = 107424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetBlockShadowCornerDirectionSprites(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerDirectionSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107431, RefRangeEnd = 107432, XrefRangeStart = 107427, XrefRangeEnd = 107431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetBlockShadowCornerDirectionOffset(World.BlockType blockType, BlockDirection blockDirection, int frameIndex = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerDirectionOffset_Public_Vector2_BlockType_BlockDirection_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107440, RefRangeEnd = 107442, XrefRangeStart = 107432, XrefRangeEnd = 107440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Vector2> GetBlockShadowCornerDirectionOffsets(World.BlockType blockType, BlockDirection blockDirection)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockShadowCornerDirectionOffsets_Public_Il2CppStructArray_1_Vector2_BlockType_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107442, XrefRangeEnd = 107443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetGemSprite(World.GemType gemType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gemType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGemSprite_Public_Sprite_GemType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 107462, RefRangeEnd = 107467, XrefRangeStart = 107443, XrefRangeEnd = 107462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetSeedSprite(World.BlockType blockType, bool isThrow)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isThrow;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSeedSprite_Public_Sprite_BlockType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107473, RefRangeEnd = 107475, XrefRangeStart = 107467, XrefRangeEnd = 107473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeTop(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeTop_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107476, RefRangeEnd = 107478, XrefRangeStart = 107475, XrefRangeEnd = 107476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeTop(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeTop_Public_Sprite_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107484, RefRangeEnd = 107488, XrefRangeStart = 107478, XrefRangeEnd = 107484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeBot(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeBot_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107489, RefRangeEnd = 107492, XrefRangeStart = 107488, XrefRangeEnd = 107489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeBot(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeBot_Public_Sprite_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107497, RefRangeEnd = 107498, XrefRangeStart = 107492, XrefRangeEnd = 107497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeTopOffset(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeTopOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107498, RefRangeEnd = 107502, XrefRangeStart = 107498, XrefRangeEnd = 107498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeTopOffset(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeTopOffset_Public_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107507, RefRangeEnd = 107509, XrefRangeStart = 107502, XrefRangeEnd = 107507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeBotOffset(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeBotOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107509, RefRangeEnd = 107512, XrefRangeStart = 107509, XrefRangeEnd = 107509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeBotOffset(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeBotOffset_Public_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107512, XrefRangeEnd = 107514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeBlockImagePosition(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeBlockImagePosition_Public_Vector2_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107514, XrefRangeEnd = 107518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeShadowCenterSprite(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowCenterSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107518, RefRangeEnd = 107519, XrefRangeStart = 107518, XrefRangeEnd = 107518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeShadowCenterSprite(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowCenterSprite_Public_Sprite_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107519, XrefRangeEnd = 107523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeShadowRightSprite(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowRightSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107523, RefRangeEnd = 107524, XrefRangeStart = 107523, XrefRangeEnd = 107523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeShadowRightSprite(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowRightSprite_Public_Sprite_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107524, XrefRangeEnd = 107528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeShadowBottomSprite(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowBottomSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107528, RefRangeEnd = 107529, XrefRangeStart = 107528, XrefRangeEnd = 107528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeShadowBottomSprite(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowBottomSprite_Public_Sprite_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107529, XrefRangeEnd = 107533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeShadowCornerSprite(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowCornerSprite_Public_Sprite_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 107533, RefRangeEnd = 107534, XrefRangeStart = 107533, XrefRangeEnd = 107533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetTreeShadowCornerSprite(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowCornerSprite_Public_Sprite_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107534, XrefRangeEnd = 107539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeShadowCenterOffset(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowCenterOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107539, RefRangeEnd = 107543, XrefRangeStart = 107539, XrefRangeEnd = 107539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeShadowCenterOffset(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowCenterOffset_Public_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107543, XrefRangeEnd = 107548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeShadowRightOffset(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowRightOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107548, RefRangeEnd = 107552, XrefRangeStart = 107548, XrefRangeEnd = 107548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeShadowRightOffset(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowRightOffset_Public_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107552, XrefRangeEnd = 107557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeShadowBottomOffset(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowBottomOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107557, RefRangeEnd = 107561, XrefRangeStart = 107557, XrefRangeEnd = 107557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeShadowBottomOffset(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowBottomOffset_Public_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107561, XrefRangeEnd = 107566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeShadowCornerOffset(World.BlockType blockType, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowCornerOffset_Public_Vector2_BlockType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 107566, RefRangeEnd = 107570, XrefRangeStart = 107566, XrefRangeEnd = 107566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2 GetTreeShadowCornerOffset(int index, int step)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &step;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTreeShadowCornerOffset_Public_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(95)]
	[CachedScanResults(RefRangeStart = 107581, RefRangeEnd = 107676, XrefRangeStart = 107570, XrefRangeEnd = 107581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetSpriteForUI(PlayerData.InventoryKey key, BlockDirection blockDirection = BlockDirection.None)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&key);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpriteForUI_Public_Sprite_InventoryKey_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetSpriteForUI(AIEnemyType aiEnemyType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpriteForUI_Public_Sprite_AIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 57413, RefRangeEnd = 57414, XrefRangeStart = 57413, XrefRangeEnd = 57414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetCustomSpriteForUI(PlayerData.InventoryKey ik)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCustomSpriteForUI_Public_Sprite_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107676, XrefRangeEnd = 107677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetSpriteForCard(PlayerData.InventoryKey key, BlockDirection blockDirection = BlockDirection.None)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&key);
		*(BlockDirection**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockDirection;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_InventoryKey_BlockDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetSpriteForCard(AIEnemyType aiEnemyType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_AIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107677, XrefRangeEnd = 107721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetSpriteForCard(InfoNPCVisualType infoNPCVisualType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&infoNPCVisualType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_InfoNPCVisualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107721, XrefRangeEnd = 107765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetSpriteForCard(QuestNPCVisualType questNPCVisualType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&questNPCVisualType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_QuestNPCVisualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107765, XrefRangeEnd = 107809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetSpriteForCard(VendorNPCVisualLookType vendorNPCVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&vendorNPCVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpriteForCard_Public_Sprite_VendorNPCVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe Sprite GetBlockImageBackground(PlayerData.InventoryItemType inventoryItemType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&inventoryItemType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockImageBackground_Public_Sprite_InventoryItemType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 107809, RefRangeEnd = 107811, XrefRangeStart = 107809, XrefRangeEnd = 107809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Sprite GetStackNumberSprite(int number)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&number);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStackNumberSprite_Public_Sprite_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107811, XrefRangeEnd = 107825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetStackNumberBySprite(Sprite stackNumberSprite)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)stackNumberSprite);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStackNumberBySprite_Public_Int32_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe Sprite GetRatingAvarageNumberSprite(int number)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&number);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRatingAvarageNumberSprite_Public_Sprite_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 107826, RefRangeEnd = 107833, XrefRangeStart = 107825, XrefRangeEnd = 107826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Material GetSharedMaterial(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSharedMaterial_Public_Material_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107834, RefRangeEnd = 107837, XrefRangeStart = 107833, XrefRangeEnd = 107834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Material GetAlternativeSharedMaterial(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAlternativeSharedMaterial_Public_Material_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 107839, RefRangeEnd = 107842, XrefRangeStart = 107837, XrefRangeEnd = 107839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<Sprite> GetWaterFallAnimationSprites(World.BlockType blockType, WaterFallAnimation.WaterFallAnimationType waterFallAnimationType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(WaterFallAnimation.WaterFallAnimationType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &waterFallAnimationType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWaterFallAnimationSprites_Public_Il2CppReferenceArray_1_Sprite_BlockType_WaterFallAnimationType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107842, XrefRangeEnd = 107851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107851, XrefRangeEnd = 107852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 107852, XrefRangeEnd = 110630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStartEditor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStartEditor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(190)]
	[CachedScanResults(RefRangeStart = 112400, RefRangeEnd = 112590, XrefRangeStart = 110630, XrefRangeEnd = 112400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 112590, XrefRangeEnd = 112593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GenericStorage()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericStorage>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public GenericStorage(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
