using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExpressionsUI : MonoBehaviour
{
	[System.Serializable]
	public class AnimationConfig : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_animationName;

		private static readonly System.IntPtr NativeFieldInfoPtr_isLocked;

		private static readonly System.IntPtr NativeFieldInfoPtr_isFavorite;

		private static readonly System.IntPtr NativeFieldInfoPtr_unlockValue;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe AnimationNames animationName
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationName);
				return *(AnimationNames*)num;
			}
			set
			{
				*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationName)) = animationNames;
			}
		}

		public unsafe bool isLocked
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLocked);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isLocked)) = flag;
			}
		}

		public unsafe bool isFavorite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isFavorite);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isFavorite)) = flag;
			}
		}

		public unsafe float unlockValue
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_unlockValue);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_unlockValue)) = num;
			}
		}

		static AnimationConfig()
		{
			Il2CppClassPointerStore<AnimationConfig>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "AnimationConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationConfig>.NativeClassPtr);
			NativeFieldInfoPtr_animationName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationConfig>.NativeClassPtr, "animationName");
			NativeFieldInfoPtr_isLocked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationConfig>.NativeClassPtr, "isLocked");
			NativeFieldInfoPtr_isFavorite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationConfig>.NativeClassPtr, "isFavorite");
			NativeFieldInfoPtr_unlockValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationConfig>.NativeClassPtr, "unlockValue");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationConfig>.NativeClassPtr, 100682555);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationConfig()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimationConfig>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public AnimationConfig(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public enum PetScrollListType
	{
		None,
		Main,
		Training,
		Food,
		Medicine
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_buttonPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_selectionRectangle;

	private static readonly System.IntPtr NativeFieldInfoPtr_viewPort;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsButtonPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarButtonPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_expressionsButtonHeight;

	private static readonly System.IntPtr NativeFieldInfoPtr_supportedAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_lockedNotification;

	private static readonly System.IntPtr NativeFieldInfoPtr_expressionsScroll;

	private static readonly System.IntPtr NativeFieldInfoPtr_expressionsGridLayoutGroup;

	private static readonly System.IntPtr NativeFieldInfoPtr_settingsButtonInstance;

	private static readonly System.IntPtr NativeFieldInfoPtr_familiarButtonInstance;

	private static readonly System.IntPtr NativeFieldInfoPtr_isInitialized;

	private static readonly System.IntPtr NativeFieldInfoPtr_petRenderScaleForScrollMenu;

	private static readonly System.IntPtr NativeFieldInfoPtr_petRenderScaleForPopupMenus;

	private static readonly System.IntPtr NativeFieldInfoPtr_petButtonSize;

	private static readonly System.IntPtr NativeFieldInfoPtr_petScrollButtonDynamicPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_petBase;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentPetScrollListType;

	private static readonly System.IntPtr NativeFieldInfoPtr_petContainer;

	private static readonly System.IntPtr NativeFieldInfoPtr_petStaticGroup;

	private static readonly System.IntPtr NativeFieldInfoPtr_petButtonStatic;

	private static readonly System.IntPtr NativeFieldInfoPtr_petProgressBarGroup;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHappinessProgressBar;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHealthProgressBar;

	private static readonly System.IntPtr NativeFieldInfoPtr_petStaticGroupWideWidth;

	private static readonly System.IntPtr NativeFieldInfoPtr_petStaticGroupNarrowWidth;

	private static readonly System.IntPtr NativeFieldInfoPtr_petScrollGroupWideWidth;

	private static readonly System.IntPtr NativeFieldInfoPtr_petScrollGroupNarrowWidth;

	private static readonly System.IntPtr NativeFieldInfoPtr_petSlotPadMagicMultiplier;

	private static readonly System.IntPtr NativeFieldInfoPtr_petScroll;

	private static readonly System.IntPtr NativeFieldInfoPtr_petScrollDynamicButtons;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForPetCommandReply;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForPetTrainReply;

	private static readonly System.IntPtr NativeFieldInfoPtr_buttons;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHelpResource;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateExpressionList_Public_Void_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResizePetList_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentPetScrollListType_Public_PetScrollListType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetBase_Public_AIPetBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetHelpTopic_Public_HelpTopicResource_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdatePetMenu_Public_Void_AIPetBase_PetScrollListType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdatePetButton_Public_Void_MainViewButtonType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InventoryItemAddedOrRemoved_Public_Void_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HidePetRenderImage_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetHappinessProgressBarIfActive_Public_ProgressbarCut_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetHealthProgressBarIfActive_Public_ProgressbarCut_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetScrollButtonIfActive_Public_PetScrollButtonDynamic_MainViewButtonType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearPetSelection_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PetTrainingEnded_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWaitingForPetMessageReply_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWaitingForPetMessage_Public_Void_MainViewButtonType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWaitingForPetMessage_Public_Void_AIPetTrainingType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearWaitingForPetMessage_Public_Void_MainViewButtonType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearWaitingForPetMessage_Public_Void_AIPetTrainingType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAnyWaitingForPetMessage_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAnyWaitingForPetTrainingMessage_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetFamiliarButtonImage_Private_Void_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxWidth_Public_Single_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalHorizontalPadding_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HandleSettingsButtonClick_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HandleFamiliarButtonClick_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HandleDoneClickUpdate_Private_Void_ExpressionSettingsUI_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HandlePetHappinessProgressClicked_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HandlePetHealthProgressClicked_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe GameObject buttonPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject selectionRectangle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectionRectangle);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectionRectangle)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Transform viewPort
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_viewPort);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_viewPort)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe GameObject settingsButtonPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_settingsButtonPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_settingsButtonPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject familiarButtonPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarButtonPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarButtonPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static float expressionsButtonHeight
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_expressionsButtonHeight, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_expressionsButtonHeight, (void*)(&num));
		}
	}

	public unsafe Il2CppReferenceArray<AnimationConfig> supportedAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_supportedAnimations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AnimationConfig>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_supportedAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe GameObject lockedNotification
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockedNotification);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lockedNotification)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe ScrollRect expressionsScroll
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsScroll);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ScrollRect>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsScroll)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)scrollRect));
		}
	}

	public unsafe GridLayoutGroup expressionsGridLayoutGroup
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsGridLayoutGroup);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GridLayoutGroup>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_expressionsGridLayoutGroup)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gridLayoutGroup));
		}
	}

	public unsafe Button settingsButtonInstance
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_settingsButtonInstance);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Button>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_settingsButtonInstance)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)button));
		}
	}

	public unsafe Button familiarButtonInstance
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarButtonInstance);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Button>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_familiarButtonInstance)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)button));
		}
	}

	public unsafe bool isInitialized
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isInitialized);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isInitialized)) = flag;
		}
	}

	public unsafe static float petRenderScaleForScrollMenu
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petRenderScaleForScrollMenu, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petRenderScaleForScrollMenu, (void*)(&num));
		}
	}

	public unsafe static float petRenderScaleForPopupMenus
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petRenderScaleForPopupMenus, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petRenderScaleForPopupMenus, (void*)(&num));
		}
	}

	public unsafe Vector2 petButtonSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petButtonSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petButtonSize)) = vector;
		}
	}

	public unsafe GameObject petScrollButtonDynamicPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollButtonDynamicPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollButtonDynamicPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe AIPetBase petBase
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petBase);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIPetBase>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petBase)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aIPetBase));
		}
	}

	public unsafe PetScrollListType currentPetScrollListType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentPetScrollListType);
			return *(PetScrollListType*)num;
		}
		set
		{
			*(PetScrollListType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentPetScrollListType)) = petScrollListType;
		}
	}

	public unsafe RectTransform petContainer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petContainer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petContainer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform petStaticGroup
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petStaticGroup);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petStaticGroup)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe PetScrollButtonDynamic petButtonStatic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petButtonStatic);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PetScrollButtonDynamic>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petButtonStatic)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)petScrollButtonDynamic));
		}
	}

	public unsafe RectTransform petProgressBarGroup
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petProgressBarGroup);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petProgressBarGroup)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe ProgressbarCut petHappinessProgressBar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHappinessProgressBar);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ProgressbarCut>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHappinessProgressBar)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)progressbarCut));
		}
	}

	public unsafe ProgressbarCut petHealthProgressBar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHealthProgressBar);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ProgressbarCut>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHealthProgressBar)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)progressbarCut));
		}
	}

	public unsafe float petStaticGroupWideWidth
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petStaticGroupWideWidth);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petStaticGroupWideWidth)) = num;
		}
	}

	public unsafe float petStaticGroupNarrowWidth
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petStaticGroupNarrowWidth);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petStaticGroupNarrowWidth)) = num;
		}
	}

	public unsafe float petScrollGroupWideWidth
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollGroupWideWidth);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollGroupWideWidth)) = num;
		}
	}

	public unsafe float petScrollGroupNarrowWidth
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollGroupNarrowWidth);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollGroupNarrowWidth)) = num;
		}
	}

	public unsafe static float petSlotPadMagicMultiplier
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petSlotPadMagicMultiplier, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petSlotPadMagicMultiplier, (void*)(&num));
		}
	}

	public unsafe ScrollRect petScroll
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScroll);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ScrollRect>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScroll)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)scrollRect));
		}
	}

	public unsafe List<PetScrollButtonDynamic> petScrollDynamicButtons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollDynamicButtons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<PetScrollButtonDynamic>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petScrollDynamicButtons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe PetScrollButtonDynamic.MainViewButtonType waitingForPetCommandReply
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPetCommandReply);
			return *(PetScrollButtonDynamic.MainViewButtonType*)num;
		}
		set
		{
			*(PetScrollButtonDynamic.MainViewButtonType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPetCommandReply)) = mainViewButtonType;
		}
	}

	public unsafe AIPetTrainingType waitingForPetTrainReply
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPetTrainReply);
			return *(AIPetTrainingType*)num;
		}
		set
		{
			*(AIPetTrainingType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPetTrainReply)) = aIPetTrainingType;
		}
	}

	public unsafe Dictionary<AnimationNames, FacialExpressionButton> buttons
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttons);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<AnimationNames, FacialExpressionButton>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttons)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe HelpTopics.HelpTopicResource petHelpResource
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHelpResource);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<HelpTopics.HelpTopicResource>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petHelpResource)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)helpTopicResource));
		}
	}

	static ExpressionsUI()
	{
		Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ExpressionsUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr);
		NativeFieldInfoPtr_buttonPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "buttonPrefab");
		NativeFieldInfoPtr_selectionRectangle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "selectionRectangle");
		NativeFieldInfoPtr_viewPort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "viewPort");
		NativeFieldInfoPtr_settingsButtonPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "settingsButtonPrefab");
		NativeFieldInfoPtr_familiarButtonPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "familiarButtonPrefab");
		NativeFieldInfoPtr_expressionsButtonHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "expressionsButtonHeight");
		NativeFieldInfoPtr_supportedAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "supportedAnimations");
		NativeFieldInfoPtr_lockedNotification = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "lockedNotification");
		NativeFieldInfoPtr_expressionsScroll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "expressionsScroll");
		NativeFieldInfoPtr_expressionsGridLayoutGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "expressionsGridLayoutGroup");
		NativeFieldInfoPtr_settingsButtonInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "settingsButtonInstance");
		NativeFieldInfoPtr_familiarButtonInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "familiarButtonInstance");
		NativeFieldInfoPtr_isInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "isInitialized");
		NativeFieldInfoPtr_petRenderScaleForScrollMenu = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petRenderScaleForScrollMenu");
		NativeFieldInfoPtr_petRenderScaleForPopupMenus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petRenderScaleForPopupMenus");
		NativeFieldInfoPtr_petButtonSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petButtonSize");
		NativeFieldInfoPtr_petScrollButtonDynamicPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petScrollButtonDynamicPrefab");
		NativeFieldInfoPtr_petBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petBase");
		NativeFieldInfoPtr_currentPetScrollListType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "currentPetScrollListType");
		NativeFieldInfoPtr_petContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petContainer");
		NativeFieldInfoPtr_petStaticGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petStaticGroup");
		NativeFieldInfoPtr_petButtonStatic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petButtonStatic");
		NativeFieldInfoPtr_petProgressBarGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petProgressBarGroup");
		NativeFieldInfoPtr_petHappinessProgressBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petHappinessProgressBar");
		NativeFieldInfoPtr_petHealthProgressBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petHealthProgressBar");
		NativeFieldInfoPtr_petStaticGroupWideWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petStaticGroupWideWidth");
		NativeFieldInfoPtr_petStaticGroupNarrowWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petStaticGroupNarrowWidth");
		NativeFieldInfoPtr_petScrollGroupWideWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petScrollGroupWideWidth");
		NativeFieldInfoPtr_petScrollGroupNarrowWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petScrollGroupNarrowWidth");
		NativeFieldInfoPtr_petSlotPadMagicMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petSlotPadMagicMultiplier");
		NativeFieldInfoPtr_petScroll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petScroll");
		NativeFieldInfoPtr_petScrollDynamicButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petScrollDynamicButtons");
		NativeFieldInfoPtr_waitingForPetCommandReply = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "waitingForPetCommandReply");
		NativeFieldInfoPtr_waitingForPetTrainReply = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "waitingForPetTrainReply");
		NativeFieldInfoPtr_buttons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "buttons");
		NativeFieldInfoPtr_petHelpResource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, "petHelpResource");
		NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682521);
		NativeMethodInfoPtr_UpdateExpressionList_Public_Void_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682522);
		NativeMethodInfoPtr_ResizePetList_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682523);
		NativeMethodInfoPtr_GetCurrentPetScrollListType_Public_PetScrollListType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682524);
		NativeMethodInfoPtr_GetPetBase_Public_AIPetBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682525);
		NativeMethodInfoPtr_GetPetHelpTopic_Public_HelpTopicResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682526);
		NativeMethodInfoPtr_UpdatePetMenu_Public_Void_AIPetBase_PetScrollListType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682527);
		NativeMethodInfoPtr_UpdatePetButton_Public_Void_MainViewButtonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682528);
		NativeMethodInfoPtr_InventoryItemAddedOrRemoved_Public_Void_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682529);
		NativeMethodInfoPtr_HidePetRenderImage_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682530);
		NativeMethodInfoPtr_GetPetHappinessProgressBarIfActive_Public_ProgressbarCut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682531);
		NativeMethodInfoPtr_GetPetHealthProgressBarIfActive_Public_ProgressbarCut_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682532);
		NativeMethodInfoPtr_GetPetScrollButtonIfActive_Public_PetScrollButtonDynamic_MainViewButtonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682533);
		NativeMethodInfoPtr_ClearPetSelection_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682534);
		NativeMethodInfoPtr_PetTrainingEnded_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682535);
		NativeMethodInfoPtr_IsWaitingForPetMessageReply_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682536);
		NativeMethodInfoPtr_SetWaitingForPetMessage_Public_Void_MainViewButtonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682537);
		NativeMethodInfoPtr_SetWaitingForPetMessage_Public_Void_AIPetTrainingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682538);
		NativeMethodInfoPtr_ClearWaitingForPetMessage_Public_Void_MainViewButtonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682539);
		NativeMethodInfoPtr_ClearWaitingForPetMessage_Public_Void_AIPetTrainingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682540);
		NativeMethodInfoPtr_ClearAnyWaitingForPetMessage_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682541);
		NativeMethodInfoPtr_ClearAnyWaitingForPetTrainingMessage_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682542);
		NativeMethodInfoPtr_SetFamiliarButtonImage_Private_Void_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682543);
		NativeMethodInfoPtr_GetMaxWidth_Public_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682544);
		NativeMethodInfoPtr_GetTotalHorizontalPadding_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682545);
		NativeMethodInfoPtr_HandleSettingsButtonClick_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682546);
		NativeMethodInfoPtr_HandleFamiliarButtonClick_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682547);
		NativeMethodInfoPtr_HandleDoneClickUpdate_Private_Void_ExpressionSettingsUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682548);
		NativeMethodInfoPtr_HandlePetHappinessProgressClicked_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682549);
		NativeMethodInfoPtr_HandlePetHealthProgressClicked_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682550);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682551);
		NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682552);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr, 100682553);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347010, XrefRangeEnd = 347029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 347252, RefRangeEnd = 347256, XrefRangeStart = 347029, XrefRangeEnd = 347252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateExpressionList(World.BlockType familiarType = World.BlockType.None)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateExpressionList_Public_Void_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 347431, RefRangeEnd = 347432, XrefRangeStart = 347256, XrefRangeEnd = 347431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResizePetList()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResizePetList_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe PetScrollListType GetCurrentPetScrollListType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentPetScrollListType_Public_PetScrollListType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PetScrollListType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe AIPetBase GetPetBase()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetBase_Public_AIPetBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIPetBase>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 89184, RefRangeEnd = 89186, XrefRangeStart = 89184, XrefRangeEnd = 89186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe HelpTopics.HelpTopicResource GetPetHelpTopic()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetHelpTopic_Public_HelpTopicResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<HelpTopics.HelpTopicResource>(intPtr) : null;
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 347447, RefRangeEnd = 347457, XrefRangeStart = 347432, XrefRangeEnd = 347447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePetMenu(AIPetBase petBase, PetScrollListType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)petBase);
		*(PetScrollListType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &type;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePetMenu_Public_Void_AIPetBase_PetScrollListType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 347471, RefRangeEnd = 347476, XrefRangeStart = 347457, XrefRangeEnd = 347471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePetButton(PetScrollButtonDynamic.MainViewButtonType button)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&button);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePetButton_Public_Void_MainViewButtonType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347476, XrefRangeEnd = 347485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InventoryItemAddedOrRemoved(PlayerData.InventoryKey ik)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InventoryItemAddedOrRemoved_Public_Void_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347485, XrefRangeEnd = 347496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HidePetRenderImage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HidePetRenderImage_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347496, XrefRangeEnd = 347507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ProgressbarCut GetPetHappinessProgressBarIfActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetHappinessProgressBarIfActive_Public_ProgressbarCut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ProgressbarCut>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347507, XrefRangeEnd = 347518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ProgressbarCut GetPetHealthProgressBarIfActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetHealthProgressBarIfActive_Public_ProgressbarCut_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ProgressbarCut>(intPtr) : null;
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 347541, RefRangeEnd = 347546, XrefRangeStart = 347518, XrefRangeEnd = 347541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PetScrollButtonDynamic GetPetScrollButtonIfActive(PetScrollButtonDynamic.MainViewButtonType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetScrollButtonIfActive_Public_PetScrollButtonDynamic_MainViewButtonType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PetScrollButtonDynamic>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 347550, RefRangeEnd = 347557, XrefRangeStart = 347546, XrefRangeEnd = 347550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearPetSelection()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearPetSelection_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 347581, RefRangeEnd = 347582, XrefRangeStart = 347557, XrefRangeEnd = 347581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PetTrainingEnded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PetTrainingEnded_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool IsWaitingForPetMessageReply()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWaitingForPetMessageReply_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetWaitingForPetMessage(PetScrollButtonDynamic.MainViewButtonType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWaitingForPetMessage_Public_Void_MainViewButtonType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetWaitingForPetMessage(AIPetTrainingType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWaitingForPetMessage_Public_Void_AIPetTrainingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ClearWaitingForPetMessage(PetScrollButtonDynamic.MainViewButtonType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearWaitingForPetMessage_Public_Void_MainViewButtonType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ClearWaitingForPetMessage(AIPetTrainingType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearWaitingForPetMessage_Public_Void_AIPetTrainingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ClearAnyWaitingForPetMessage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAnyWaitingForPetMessage_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ClearAnyWaitingForPetTrainingMessage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAnyWaitingForPetTrainingMessage_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 347631, RefRangeEnd = 347632, XrefRangeStart = 347582, XrefRangeEnd = 347631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetFamiliarButtonImage(World.BlockType familiarType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetFamiliarButtonImage_Private_Void_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 347646, RefRangeEnd = 347648, XrefRangeStart = 347632, XrefRangeEnd = 347646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetMaxWidth(bool familiarSlotPresent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarSlotPresent);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMaxWidth_Public_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 347652, RefRangeEnd = 347654, XrefRangeStart = 347648, XrefRangeEnd = 347652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetTotalHorizontalPadding()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalHorizontalPadding_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347654, XrefRangeEnd = 347677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HandleSettingsButtonClick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HandleSettingsButtonClick_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347677, XrefRangeEnd = 347688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HandleFamiliarButtonClick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HandleFamiliarButtonClick_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347688, XrefRangeEnd = 347697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HandleDoneClickUpdate(ExpressionSettingsUI ui)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ui);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HandleDoneClickUpdate_Private_Void_ExpressionSettingsUI_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347697, XrefRangeEnd = 347719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HandlePetHappinessProgressClicked()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HandlePetHappinessProgressClicked_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347719, XrefRangeEnd = 347741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HandlePetHealthProgressClicked()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HandlePetHealthProgressClicked_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347741, XrefRangeEnd = 347800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347800, XrefRangeEnd = 347805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347805, XrefRangeEnd = 347814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ExpressionsUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionsUI>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ExpressionsUI(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
