using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class FreeSpaceController : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_isInited;

	private static readonly IntPtr NativeFieldInfoPtr_range;

	private static readonly IntPtr NativeFieldInfoPtr_freeSpaceFrontPrefab;

	private static readonly IntPtr NativeFieldInfoPtr_freeSpaceBackPrefab;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchPrefab;

	private static readonly IntPtr NativeFieldInfoPtr_uiButtonsPrefab;

	private static readonly IntPtr NativeFieldInfoPtr_signBubblePrefab;

	private static readonly IntPtr NativeFieldInfoPtr_speechBubblePrefab;

	private static readonly IntPtr NativeFieldInfoPtr_infoNPCNewIconPrefab;

	private static readonly IntPtr NativeFieldInfoPtr_textBubbleUpdater;

	private static readonly IntPtr NativeFieldInfoPtr_freeSpaceLayer;

	private static readonly IntPtr NativeFieldInfoPtr_freeSpaceLayerFront;

	private static readonly IntPtr NativeFieldInfoPtr_freeSpaceLayerBack;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchLayer;

	private static readonly IntPtr NativeFieldInfoPtr_uiButtonsLayer;

	private static readonly IntPtr NativeFieldInfoPtr_freeSpaceFrontGameObjects;

	private static readonly IntPtr NativeFieldInfoPtr_freeSpaceBackGameObjects;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchGameObjects;

	private static readonly IntPtr NativeFieldInfoPtr_uiButtonsGameObjects;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchBorderSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_recallSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_baitSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_bottleSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_crossBreedSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_crossBreedNewSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_fertilizerSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_freeSpaceFrontSpriteRenderers;

	private static readonly IntPtr NativeFieldInfoPtr_currentPlayerMapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_lastPlayerMapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_currentFreeSpaceMapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_tempFreeSpaceMapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_tempFreeSpaceXCounter;

	private static readonly IntPtr NativeFieldInfoPtr_tempFreeSpaceYCounter;

	private static readonly IntPtr NativeFieldInfoPtr_xAmount;

	private static readonly IntPtr NativeFieldInfoPtr_yAmount;

	private static readonly IntPtr NativeFieldInfoPtr_currentlySelectedTool;

	private static readonly IntPtr NativeFieldInfoPtr_lastSelectedTool;

	private static readonly IntPtr NativeFieldInfoPtr_currentlySelectedBlockType;

	private static readonly IntPtr NativeFieldInfoPtr_lastSelectedBlockType;

	private static readonly IntPtr NativeFieldInfoPtr_isRecallVisible;

	private static readonly IntPtr NativeFieldInfoPtr_isBaitVisible;

	private static readonly IntPtr NativeFieldInfoPtr_isBottleVisible;

	private static readonly IntPtr NativeFieldInfoPtr_isCrossBreedOrFertilizerVisible;

	private static readonly IntPtr NativeFieldInfoPtr_isFrontVisible;

	private static readonly IntPtr NativeFieldInfoPtr_isBackVisible;

	private static readonly IntPtr NativeFieldInfoPtr_isWrenchVisible;

	private static readonly IntPtr NativeFieldInfoPtr_isUIButtonsVisible;

	private static readonly IntPtr NativeFieldInfoPtr_forceUpdate;

	private static readonly IntPtr NativeFieldInfoPtr_sinLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchTweenSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchAlphaMax;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchAlphaMin;

	private static readonly IntPtr NativeFieldInfoPtr_wrenchColor;

	private static readonly IntPtr NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckNormal;

	private static readonly IntPtr NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckShort;

	private static readonly IntPtr NativeFieldInfoPtr_isPlayerMovedOutFromInitMapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_playerInitMapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheck;

	private static readonly IntPtr NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckCounter;

	private static readonly IntPtr NativeFieldInfoPtr_forcedTutorialStepPlaceBlocks;

	private static readonly IntPtr NativeFieldInfoPtr_forcedTutorialStepPlantSeeds;

	private static readonly IntPtr NativeFieldInfoPtr_forcedTutorialStepFertilize;

	private static readonly IntPtr NativeFieldInfoPtr_forcedTutorialStepPlaceLock;

	private static readonly IntPtr NativeFieldInfoPtr_lastUpdateFreeSpacePositionMapPoint;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ModifyRange_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_CheckIsRangeBuilderPerk_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_CheckIsRangeDefault_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetFreeSpace_Private_Void_Int32_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateFreeSpacePosition_Private_Void_Vector2i_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetRecall_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetBait_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetBottle_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCrossBreedAndFertilizer_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetActiveCrossBreedOrFertilizer_Private_Void_GameObject_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetActiveFront_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetActiveBack_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetActiveWrench_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetActiveUIButtons_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetActiveFreeSpace_Private_Void_GameObject_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ForceUpdate_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetPlayerInitMapPoint_Public_Void_Vector2i_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_ForcePlayerIsMovedOutFromInitMapPoint_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateForcedTutorialStep_Public_Void_ForcedTutorialStep_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsForcedTutorialStepPlaceBlocks_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsForcedTutorialStepPlantSeeds_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsForcedTutorialStepFertilize_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsForcedTutorialStepPlaceLock_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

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

	public unsafe int range
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_range);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_range)) = num;
		}
	}

	public unsafe GameObject freeSpaceFrontPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceFrontPrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceFrontPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject freeSpaceBackPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceBackPrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceBackPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wrenchPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchPrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject uiButtonsPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_uiButtonsPrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_uiButtonsPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject signBubblePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubblePrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubblePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject speechBubblePrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubblePrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_speechBubblePrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject infoNPCNewIconPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoNPCNewIconPrefab);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoNPCNewIconPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe TextBubbleUpdater textBubbleUpdater
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_textBubbleUpdater);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextBubbleUpdater>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_textBubbleUpdater)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textBubbleUpdater));
		}
	}

	public unsafe GameObject freeSpaceLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceLayer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceLayer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject freeSpaceLayerFront
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceLayerFront);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceLayerFront)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject freeSpaceLayerBack
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceLayerBack);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceLayerBack)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject wrenchLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchLayer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchLayer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject uiButtonsLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_uiButtonsLayer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_uiButtonsLayer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppObjectBase freeSpaceFrontGameObjects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceFrontGameObjects);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceFrontGameObjects)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase freeSpaceBackGameObjects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceBackGameObjects);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceBackGameObjects)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase wrenchGameObjects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchGameObjects);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchGameObjects)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase uiButtonsGameObjects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_uiButtonsGameObjects);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_uiButtonsGameObjects)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase wrenchSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase wrenchBorderSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchBorderSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchBorderSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase recallSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_recallSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_recallSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase baitSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_baitSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_baitSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase bottleSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottleSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottleSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase crossBreedSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossBreedSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossBreedSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase crossBreedNewSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossBreedNewSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_crossBreedNewSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase fertilizerSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fertilizerSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fertilizerSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Il2CppObjectBase freeSpaceFrontSpriteRenderers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceFrontSpriteRenderers);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppObjectBase>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freeSpaceFrontSpriteRenderers)), IL2CPP.Il2CppObjectBaseToPtr(val));
		}
	}

	public unsafe Vector2i currentPlayerMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentPlayerMapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentPlayerMapPoint)) = vector2i;
		}
	}

	public unsafe Vector2i lastPlayerMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastPlayerMapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastPlayerMapPoint)) = vector2i;
		}
	}

	public unsafe Vector2i currentFreeSpaceMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFreeSpaceMapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFreeSpaceMapPoint)) = vector2i;
		}
	}

	public unsafe Vector2i tempFreeSpaceMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempFreeSpaceMapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempFreeSpaceMapPoint)) = vector2i;
		}
	}

	public unsafe int tempFreeSpaceXCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempFreeSpaceXCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempFreeSpaceXCounter)) = num;
		}
	}

	public unsafe int tempFreeSpaceYCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempFreeSpaceYCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempFreeSpaceYCounter)) = num;
		}
	}

	public unsafe int xAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xAmount)) = num;
		}
	}

	public unsafe int yAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_yAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_yAmount)) = num;
		}
	}

	public unsafe WorldController.SelectedTool currentlySelectedTool
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentlySelectedTool);
			return *(WorldController.SelectedTool*)num;
		}
		set
		{
			*(WorldController.SelectedTool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentlySelectedTool)) = selectedTool;
		}
	}

	public unsafe WorldController.SelectedTool lastSelectedTool
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSelectedTool);
			return *(WorldController.SelectedTool*)num;
		}
		set
		{
			*(WorldController.SelectedTool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSelectedTool)) = selectedTool;
		}
	}

	public unsafe World.BlockType currentlySelectedBlockType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentlySelectedBlockType);
			return *(World.BlockType*)num;
		}
		set
		{
			*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentlySelectedBlockType)) = blockType;
		}
	}

	public unsafe World.BlockType lastSelectedBlockType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSelectedBlockType);
			return *(World.BlockType*)num;
		}
		set
		{
			*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastSelectedBlockType)) = blockType;
		}
	}

	public unsafe bool isRecallVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isRecallVisible);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isRecallVisible)) = flag;
		}
	}

	public unsafe bool isBaitVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBaitVisible);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBaitVisible)) = flag;
		}
	}

	public unsafe bool isBottleVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBottleVisible);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBottleVisible)) = flag;
		}
	}

	public unsafe bool isCrossBreedOrFertilizerVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCrossBreedOrFertilizerVisible);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCrossBreedOrFertilizerVisible)) = flag;
		}
	}

	public unsafe bool isFrontVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isFrontVisible);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isFrontVisible)) = flag;
		}
	}

	public unsafe bool isBackVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBackVisible);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBackVisible)) = flag;
		}
	}

	public unsafe bool isWrenchVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isWrenchVisible);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isWrenchVisible)) = flag;
		}
	}

	public unsafe bool isUIButtonsVisible
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isUIButtonsVisible);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isUIButtonsVisible)) = flag;
		}
	}

	public unsafe bool forceUpdate
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forceUpdate);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forceUpdate)) = flag;
		}
	}

	public unsafe float sinLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sinLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sinLerpValue)) = num;
		}
	}

	public unsafe float wrenchTweenSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchTweenSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchTweenSpeed)) = num;
		}
	}

	public unsafe float wrenchAlphaMax
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchAlphaMax);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchAlphaMax)) = num;
		}
	}

	public unsafe float wrenchAlphaMin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchAlphaMin);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchAlphaMin)) = num;
		}
	}

	public unsafe Color wrenchColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrenchColor)) = color;
		}
	}

	public unsafe static float cooldownToStopIsPlayerMovedOutFromInitMapPointCheckNormal
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckNormal, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckNormal, (void*)(&num));
		}
	}

	public unsafe static float cooldownToStopIsPlayerMovedOutFromInitMapPointCheckShort
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckShort, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckShort, (void*)(&num));
		}
	}

	public unsafe bool isPlayerMovedOutFromInitMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isPlayerMovedOutFromInitMapPoint);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isPlayerMovedOutFromInitMapPoint)) = flag;
		}
	}

	public unsafe Vector2i playerInitMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerInitMapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerInitMapPoint)) = vector2i;
		}
	}

	public unsafe float cooldownToStopIsPlayerMovedOutFromInitMapPointCheck
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheck);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheck)) = num;
		}
	}

	public unsafe float cooldownToStopIsPlayerMovedOutFromInitMapPointCheckCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckCounter)) = num;
		}
	}

	public unsafe bool forcedTutorialStepPlaceBlocks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forcedTutorialStepPlaceBlocks);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forcedTutorialStepPlaceBlocks)) = flag;
		}
	}

	public unsafe bool forcedTutorialStepPlantSeeds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forcedTutorialStepPlantSeeds);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forcedTutorialStepPlantSeeds)) = flag;
		}
	}

	public unsafe bool forcedTutorialStepFertilize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forcedTutorialStepFertilize);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forcedTutorialStepFertilize)) = flag;
		}
	}

	public unsafe bool forcedTutorialStepPlaceLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forcedTutorialStepPlaceLock);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_forcedTutorialStepPlaceLock)) = flag;
		}
	}

	public unsafe Vector2i lastUpdateFreeSpacePositionMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastUpdateFreeSpacePositionMapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastUpdateFreeSpacePositionMapPoint)) = vector2i;
		}
	}

	static FreeSpaceController()
	{
		Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FreeSpaceController");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr);
		NativeFieldInfoPtr_isInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isInited");
		NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "range");
		NativeFieldInfoPtr_freeSpaceFrontPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "freeSpaceFrontPrefab");
		NativeFieldInfoPtr_freeSpaceBackPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "freeSpaceBackPrefab");
		NativeFieldInfoPtr_wrenchPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchPrefab");
		NativeFieldInfoPtr_uiButtonsPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "uiButtonsPrefab");
		NativeFieldInfoPtr_signBubblePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "signBubblePrefab");
		NativeFieldInfoPtr_speechBubblePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "speechBubblePrefab");
		NativeFieldInfoPtr_infoNPCNewIconPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "infoNPCNewIconPrefab");
		NativeFieldInfoPtr_textBubbleUpdater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "textBubbleUpdater");
		NativeFieldInfoPtr_freeSpaceLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "freeSpaceLayer");
		NativeFieldInfoPtr_freeSpaceLayerFront = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "freeSpaceLayerFront");
		NativeFieldInfoPtr_freeSpaceLayerBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "freeSpaceLayerBack");
		NativeFieldInfoPtr_wrenchLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchLayer");
		NativeFieldInfoPtr_uiButtonsLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "uiButtonsLayer");
		NativeFieldInfoPtr_freeSpaceFrontGameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "freeSpaceFrontGameObjects");
		NativeFieldInfoPtr_freeSpaceBackGameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "freeSpaceBackGameObjects");
		NativeFieldInfoPtr_wrenchGameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchGameObjects");
		NativeFieldInfoPtr_uiButtonsGameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "uiButtonsGameObjects");
		NativeFieldInfoPtr_wrenchSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchSpriteRenderers");
		NativeFieldInfoPtr_wrenchBorderSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchBorderSpriteRenderers");
		NativeFieldInfoPtr_recallSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "recallSpriteRenderers");
		NativeFieldInfoPtr_baitSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "baitSpriteRenderers");
		NativeFieldInfoPtr_bottleSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "bottleSpriteRenderers");
		NativeFieldInfoPtr_crossBreedSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "crossBreedSpriteRenderers");
		NativeFieldInfoPtr_crossBreedNewSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "crossBreedNewSpriteRenderers");
		NativeFieldInfoPtr_fertilizerSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "fertilizerSpriteRenderers");
		NativeFieldInfoPtr_freeSpaceFrontSpriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "freeSpaceFrontSpriteRenderers");
		NativeFieldInfoPtr_currentPlayerMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "currentPlayerMapPoint");
		NativeFieldInfoPtr_lastPlayerMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "lastPlayerMapPoint");
		NativeFieldInfoPtr_currentFreeSpaceMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "currentFreeSpaceMapPoint");
		NativeFieldInfoPtr_tempFreeSpaceMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "tempFreeSpaceMapPoint");
		NativeFieldInfoPtr_tempFreeSpaceXCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "tempFreeSpaceXCounter");
		NativeFieldInfoPtr_tempFreeSpaceYCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "tempFreeSpaceYCounter");
		NativeFieldInfoPtr_xAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "xAmount");
		NativeFieldInfoPtr_yAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "yAmount");
		NativeFieldInfoPtr_currentlySelectedTool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "currentlySelectedTool");
		NativeFieldInfoPtr_lastSelectedTool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "lastSelectedTool");
		NativeFieldInfoPtr_currentlySelectedBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "currentlySelectedBlockType");
		NativeFieldInfoPtr_lastSelectedBlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "lastSelectedBlockType");
		NativeFieldInfoPtr_isRecallVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isRecallVisible");
		NativeFieldInfoPtr_isBaitVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isBaitVisible");
		NativeFieldInfoPtr_isBottleVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isBottleVisible");
		NativeFieldInfoPtr_isCrossBreedOrFertilizerVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isCrossBreedOrFertilizerVisible");
		NativeFieldInfoPtr_isFrontVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isFrontVisible");
		NativeFieldInfoPtr_isBackVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isBackVisible");
		NativeFieldInfoPtr_isWrenchVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isWrenchVisible");
		NativeFieldInfoPtr_isUIButtonsVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isUIButtonsVisible");
		NativeFieldInfoPtr_forceUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "forceUpdate");
		NativeFieldInfoPtr_sinLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "sinLerpValue");
		NativeFieldInfoPtr_wrenchTweenSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchTweenSpeed");
		NativeFieldInfoPtr_wrenchAlphaMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchAlphaMax");
		NativeFieldInfoPtr_wrenchAlphaMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchAlphaMin");
		NativeFieldInfoPtr_wrenchColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "wrenchColor");
		NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "cooldownToStopIsPlayerMovedOutFromInitMapPointCheckNormal");
		NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckShort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "cooldownToStopIsPlayerMovedOutFromInitMapPointCheckShort");
		NativeFieldInfoPtr_isPlayerMovedOutFromInitMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "isPlayerMovedOutFromInitMapPoint");
		NativeFieldInfoPtr_playerInitMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "playerInitMapPoint");
		NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "cooldownToStopIsPlayerMovedOutFromInitMapPointCheck");
		NativeFieldInfoPtr_cooldownToStopIsPlayerMovedOutFromInitMapPointCheckCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "cooldownToStopIsPlayerMovedOutFromInitMapPointCheckCounter");
		NativeFieldInfoPtr_forcedTutorialStepPlaceBlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "forcedTutorialStepPlaceBlocks");
		NativeFieldInfoPtr_forcedTutorialStepPlantSeeds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "forcedTutorialStepPlantSeeds");
		NativeFieldInfoPtr_forcedTutorialStepFertilize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "forcedTutorialStepFertilize");
		NativeFieldInfoPtr_forcedTutorialStepPlaceLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "forcedTutorialStepPlaceLock");
		NativeFieldInfoPtr_lastUpdateFreeSpacePositionMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, "lastUpdateFreeSpacePositionMapPoint");
		NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671714);
		NativeMethodInfoPtr_ModifyRange_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671715);
		NativeMethodInfoPtr_CheckIsRangeBuilderPerk_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671716);
		NativeMethodInfoPtr_CheckIsRangeDefault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671717);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671718);
		NativeMethodInfoPtr_SetFreeSpace_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671719);
		NativeMethodInfoPtr_UpdateFreeSpacePosition_Private_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671720);
		NativeMethodInfoPtr_SetRecall_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671721);
		NativeMethodInfoPtr_SetBait_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671722);
		NativeMethodInfoPtr_SetBottle_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671723);
		NativeMethodInfoPtr_SetCrossBreedAndFertilizer_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671724);
		NativeMethodInfoPtr_SetActiveCrossBreedOrFertilizer_Private_Void_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671725);
		NativeMethodInfoPtr_SetActiveFront_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671726);
		NativeMethodInfoPtr_SetActiveBack_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671727);
		NativeMethodInfoPtr_SetActiveWrench_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671728);
		NativeMethodInfoPtr_SetActiveUIButtons_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671729);
		NativeMethodInfoPtr_SetActiveFreeSpace_Private_Void_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671730);
		NativeMethodInfoPtr_ForceUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671731);
		NativeMethodInfoPtr_SetPlayerInitMapPoint_Public_Void_Vector2i_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671732);
		NativeMethodInfoPtr_ForcePlayerIsMovedOutFromInitMapPoint_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671733);
		NativeMethodInfoPtr_ActivateForcedTutorialStep_Public_Void_ForcedTutorialStep_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671734);
		NativeMethodInfoPtr_IsForcedTutorialStepPlaceBlocks_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671735);
		NativeMethodInfoPtr_IsForcedTutorialStepPlantSeeds_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671736);
		NativeMethodInfoPtr_IsForcedTutorialStepFertilize_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671737);
		NativeMethodInfoPtr_IsForcedTutorialStepPlaceLock_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671738);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr, 100671739);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104266, XrefRangeEnd = 104342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 104351, RefRangeEnd = 104354, XrefRangeStart = 104342, XrefRangeEnd = 104351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ModifyRange(int newRange)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&newRange);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ModifyRange_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104354, XrefRangeEnd = 104369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckIsRangeBuilderPerk()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckIsRangeBuilderPerk_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104369, XrefRangeEnd = 104376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckIsRangeDefault()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckIsRangeDefault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 104376, XrefRangeEnd = 105978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106156, RefRangeEnd = 106157, XrefRangeStart = 105978, XrefRangeEnd = 106156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetFreeSpace(int x, int y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&x);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &y;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetFreeSpace_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 106171, RefRangeEnd = 106181, XrefRangeStart = 106157, XrefRangeEnd = 106171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateFreeSpacePosition(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateFreeSpacePosition_Private_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 106183, RefRangeEnd = 106191, XrefRangeStart = 106181, XrefRangeEnd = 106183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRecall(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRecall_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 106193, RefRangeEnd = 106200, XrefRangeStart = 106191, XrefRangeEnd = 106193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBait(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBait_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 106202, RefRangeEnd = 106209, XrefRangeStart = 106200, XrefRangeEnd = 106202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBottle(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBottle_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 106215, RefRangeEnd = 106221, XrefRangeStart = 106209, XrefRangeEnd = 106215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCrossBreedAndFertilizer(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCrossBreedAndFertilizer_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 106225, RefRangeEnd = 106236, XrefRangeStart = 106221, XrefRangeEnd = 106225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetActiveCrossBreedOrFertilizer(GameObject crossBreedGameObject, bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)crossBreedGameObject);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &flag;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetActiveCrossBreedOrFertilizer_Private_Void_GameObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 106240, RefRangeEnd = 106252, XrefRangeStart = 106236, XrefRangeEnd = 106240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetActiveFront(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetActiveFront_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 106256, RefRangeEnd = 106268, XrefRangeStart = 106252, XrefRangeEnd = 106256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetActiveBack(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetActiveBack_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 106272, RefRangeEnd = 106284, XrefRangeStart = 106268, XrefRangeEnd = 106272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetActiveWrench(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetActiveWrench_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 106291, RefRangeEnd = 106302, XrefRangeStart = 106284, XrefRangeEnd = 106291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetActiveUIButtons(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetActiveUIButtons_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 106306, RefRangeEnd = 106327, XrefRangeStart = 106302, XrefRangeEnd = 106306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetActiveFreeSpace(GameObject freeSpaceGameObject, bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)freeSpaceGameObject);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &flag;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetActiveFreeSpace_Private_Void_GameObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 106327, RefRangeEnd = 106331, XrefRangeStart = 106327, XrefRangeEnd = 106327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForceUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106331, RefRangeEnd = 106332, XrefRangeStart = 106331, XrefRangeEnd = 106331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerInitMapPoint(Vector2i mapPoint, float cooldown)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&mapPoint);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &cooldown;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerInitMapPoint_Public_Void_Vector2i_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 106332, RefRangeEnd = 106333, XrefRangeStart = 106332, XrefRangeEnd = 106332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForcePlayerIsMovedOutFromInitMapPoint()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForcePlayerIsMovedOutFromInitMapPoint_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void ActivateForcedTutorialStep(TutorialHelperAnimationsLogic.ForcedTutorialStep forcedTutorialStep)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&forcedTutorialStep);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateForcedTutorialStep_Public_Void_ForcedTutorialStep_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool IsForcedTutorialStepPlaceBlocks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsForcedTutorialStepPlaceBlocks_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsForcedTutorialStepPlantSeeds()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsForcedTutorialStepPlantSeeds_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsForcedTutorialStepFertilize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsForcedTutorialStepFertilize_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsForcedTutorialStepPlaceLock()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsForcedTutorialStepPlaceLock_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 106333, XrefRangeEnd = 106339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FreeSpaceController()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FreeSpaceController>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FreeSpaceController(IntPtr pointer)
		: base(pointer)
	{
	}
}
