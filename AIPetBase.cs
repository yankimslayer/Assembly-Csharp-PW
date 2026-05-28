using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class AIPetBase : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_petType;

	private static readonly System.IntPtr NativeFieldInfoPtr_id;

	private static readonly System.IntPtr NativeFieldInfoPtr_width;

	private static readonly System.IntPtr NativeFieldInfoPtr_height;

	private static readonly System.IntPtr NativeFieldInfoPtr_behaviors;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentBehavior;

	private static readonly System.IntPtr NativeFieldInfoPtr_mapPointX;

	private static readonly System.IntPtr NativeFieldInfoPtr_mapPointY;

	private static readonly System.IntPtr NativeFieldInfoPtr_homePointX;

	private static readonly System.IntPtr NativeFieldInfoPtr_xVelocityInBlocksPerSecond;

	private static readonly System.IntPtr NativeFieldInfoPtr_yVelocityInBlocksPerSecond;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalMoveDistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalMoveDistanceModulo;

	private static readonly System.IntPtr NativeFieldInfoPtr_direction;

	private static readonly System.IntPtr NativeFieldInfoPtr_isAlive;

	private static readonly System.IntPtr NativeFieldInfoPtr_targetPlayerID;

	private static readonly System.IntPtr NativeFieldInfoPtr_markedForRemoval;

	private static readonly System.IntPtr NativeFieldInfoPtr_ownerPlayerID;

	private static readonly System.IntPtr NativeFieldInfoPtr_petData;

	private static readonly System.IntPtr NativeFieldInfoPtr_isCleanupDone;

	private static readonly System.IntPtr NativeFieldInfoPtr_wasSick;

	private static readonly System.IntPtr NativeFieldInfoPtr_idleAnimationSeed;

	private static readonly System.IntPtr NativeFieldInfoPtr_idleAnimationState;

	private static readonly System.IntPtr NativeFieldInfoPtr_multipleIdleAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_nextWalkAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_randomizeNextIdleAnimationIntHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsLock;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Spawn_Public_Void_Int32_Single_Single_Single_String_AIPetDirection_World_IPet_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeAdventurePrizes_Public_List_1_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeAdventurePrizes_Public_List_1_BlockType_Int32_Int64_Int64_Double_Double_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHappinessMultiplierForRandomizeAdventurePrizes_Private_Double_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetObedienceMultiplierForRandomizeAdventurePrizes_Private_Double_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeNextIdleAnimation_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeNextIdleAnimationHelper_Private_Void_Random_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIdleAnimationForStateStartOrEnd_Public_AIPetAnimationNames_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeGreetAnimations_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeAggressiveAnimations_Public_Void_IdleAnimationState_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeFollowAnimations_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeLevelUpAnimations_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeFeedAnimations_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeHealAnimations_Public_Void_AIPetType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeCleanAnimations_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizePetAnimations_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationForTraining_Public_AIPetAnimationNames_AIPetType_IdleAnimationState_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeJumpAnimationForTraining_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeTalkAnimationForTraining_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeAngryAnimationForTraining_Public_Void_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RandomizeNextWalkAnimation_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWasSick_Public_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WasSick_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetID_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetType_Public_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetX_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHomePointX_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetY_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDirection_Public_AIPetDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTargetPlayerID_Public_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdatePetData_Public_Void_IPet_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetBlockType_Public_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetData_Public_IPet_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateStats_Public_Void_Double_World_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateStatsHealthHelper_Public_Double_Double_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateStatsHungerHelper_Public_Double_Double_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateStatsHappinessHelper_Public_Double_Double_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateStatsHygieneHelper_Public_Double_Double_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateStatsObedienceHelper_Public_Double_Double_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateStatsExperienceHelper_Public_Double_Double_Int32_Double_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StatsUpdateDone_Public_Void_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanInteractWithPet_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSecondsFromLastStatsUpdate_Public_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetName_Public_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetHealth_Public_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetHunger_Public_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetHappiness_Public_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetHygiene_Public_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetObedience_Public_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAtMaxLevel_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldPetPetChangeValues_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldPetTrainChangeValues_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanClaimAdventurePrize_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanLevelUp_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsSick_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFreezed_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAtAdventure_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAdventureCooldownActive_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBaseColor_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSection1Color_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSection2Color_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSection3Color_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSection4Color_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSection5Color_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentAIBehaviorType_Public_AIPetBehaviorType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentAIBehavior_Public_AIPetBehavior_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIBehaviorByIndex_Public_AIPetBehavior_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIBehaviorIndexByType_Public_Int32_AIPetBehaviorType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVelocityX_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVelocityY_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalMoveDistance_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAnotherAIBehind_Public_Boolean_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnotherAIDistance_Public_Virtual_New_Double_Single_Single_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnotherAIDistanceX_Public_Double_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAlive_Public_Virtual_New_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPosition_Public_Void_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetVelocity_Public_Void_Single_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetVelocity_Public_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetVelocityX_Public_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetX_Public_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetTotalMoveDistance_Public_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IncreaseTotalMoveDistance_Public_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDirection_Public_Void_AIPetDirection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetTargetPlayer_Public_Virtual_New_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Init_Protected_Abstract_Virtual_New_Void_AIPetBehaviorType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UnderstandsBlock_Public_Virtual_New_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanMoveThroughBlock_Public_Virtual_New_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChangeBehavior_Public_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChangeBehavior_Public_Boolean_AIPetBehaviorType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Update_Public_Void_World_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnBehaviorStarted_Public_Virtual_New_Void_AIPetBehavior_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnBehaviorStopped_Public_Virtual_New_Void_AIPetBehavior_0;

	public unsafe AIPetType petType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petType);
			return *(AIPetType*)num;
		}
		set
		{
			*(AIPetType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petType)) = aIPetType;
		}
	}

	public unsafe int id
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_id);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_id)) = num;
		}
	}

	public unsafe int width
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_width);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_width)) = num;
		}
	}

	public unsafe int height
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_height);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_height)) = num;
		}
	}

	public unsafe Il2CppReferenceArray<AIPetBehavior> behaviors
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviors);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AIPetBehavior>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviors)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int currentBehavior
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBehavior);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentBehavior)) = num;
		}
	}

	public unsafe float mapPointX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPointX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPointX)) = num;
		}
	}

	public unsafe float mapPointY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPointY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPointY)) = num;
		}
	}

	public unsafe float homePointX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_homePointX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_homePointX)) = num;
		}
	}

	public unsafe float xVelocityInBlocksPerSecond
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xVelocityInBlocksPerSecond);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xVelocityInBlocksPerSecond)) = num;
		}
	}

	public unsafe float yVelocityInBlocksPerSecond
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_yVelocityInBlocksPerSecond);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_yVelocityInBlocksPerSecond)) = num;
		}
	}

	public unsafe float totalMoveDistance
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalMoveDistance);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalMoveDistance)) = num;
		}
	}

	public unsafe static float totalMoveDistanceModulo
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_totalMoveDistanceModulo, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_totalMoveDistanceModulo, (void*)(&num));
		}
	}

	public unsafe AIPetDirection direction
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_direction);
			return *(AIPetDirection*)num;
		}
		set
		{
			*(AIPetDirection*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_direction)) = aIPetDirection;
		}
	}

	public unsafe bool isAlive
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAlive);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAlive)) = flag;
		}
	}

	public unsafe string targetPlayerID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetPlayerID);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetPlayerID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe bool markedForRemoval
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_markedForRemoval);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_markedForRemoval)) = flag;
		}
	}

	public unsafe string ownerPlayerID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ownerPlayerID);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ownerPlayerID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe IPet petData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petData);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IPet>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_petData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pet));
		}
	}

	public unsafe bool isCleanupDone
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCleanupDone);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isCleanupDone)) = flag;
		}
	}

	public unsafe bool wasSick
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wasSick);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wasSick)) = flag;
		}
	}

	public unsafe int idleAnimationSeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_idleAnimationSeed);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_idleAnimationSeed)) = num;
		}
	}

	public unsafe IdleAnimationState idleAnimationState
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_idleAnimationState);
			return *(IdleAnimationState*)num;
		}
		set
		{
			*(IdleAnimationState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_idleAnimationState)) = idleAnimationState;
		}
	}

	public unsafe List<AIPetAnimationNames> multipleIdleAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_multipleIdleAnimations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<AIPetAnimationNames>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_multipleIdleAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe AIPetAnimationNames nextWalkAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextWalkAnimation);
			return *(AIPetAnimationNames*)num;
		}
		set
		{
			*(AIPetAnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextWalkAnimation)) = aIPetAnimationNames;
		}
	}

	public unsafe int randomizeNextIdleAnimationIntHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomizeNextIdleAnimationIntHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomizeNextIdleAnimationIntHelper)) = num;
		}
	}

	public unsafe Il2CppSystem.Object statsLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_statsLock);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_statsLock)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	static AIPetBase()
	{
		Il2CppClassPointerStore<AIPetBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPetBase");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr);
		NativeFieldInfoPtr_petType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "petType");
		NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "id");
		NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "width");
		NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "height");
		NativeFieldInfoPtr_behaviors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "behaviors");
		NativeFieldInfoPtr_currentBehavior = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "currentBehavior");
		NativeFieldInfoPtr_mapPointX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "mapPointX");
		NativeFieldInfoPtr_mapPointY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "mapPointY");
		NativeFieldInfoPtr_homePointX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "homePointX");
		NativeFieldInfoPtr_xVelocityInBlocksPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "xVelocityInBlocksPerSecond");
		NativeFieldInfoPtr_yVelocityInBlocksPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "yVelocityInBlocksPerSecond");
		NativeFieldInfoPtr_totalMoveDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "totalMoveDistance");
		NativeFieldInfoPtr_totalMoveDistanceModulo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "totalMoveDistanceModulo");
		NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "direction");
		NativeFieldInfoPtr_isAlive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "isAlive");
		NativeFieldInfoPtr_targetPlayerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "targetPlayerID");
		NativeFieldInfoPtr_markedForRemoval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "markedForRemoval");
		NativeFieldInfoPtr_ownerPlayerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "ownerPlayerID");
		NativeFieldInfoPtr_petData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "petData");
		NativeFieldInfoPtr_isCleanupDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "isCleanupDone");
		NativeFieldInfoPtr_wasSick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "wasSick");
		NativeFieldInfoPtr_idleAnimationSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "idleAnimationSeed");
		NativeFieldInfoPtr_idleAnimationState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "idleAnimationState");
		NativeFieldInfoPtr_multipleIdleAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "multipleIdleAnimations");
		NativeFieldInfoPtr_nextWalkAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "nextWalkAnimation");
		NativeFieldInfoPtr_randomizeNextIdleAnimationIntHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "randomizeNextIdleAnimationIntHelper");
		NativeFieldInfoPtr_statsLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, "statsLock");
		NativeMethodInfoPtr__ctor_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677509);
		NativeMethodInfoPtr_Spawn_Public_Void_Int32_Single_Single_Single_String_AIPetDirection_World_IPet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677510);
		NativeMethodInfoPtr_RandomizeAdventurePrizes_Public_List_1_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677511);
		NativeMethodInfoPtr_RandomizeAdventurePrizes_Public_List_1_BlockType_Int32_Int64_Int64_Double_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677512);
		NativeMethodInfoPtr_GetHappinessMultiplierForRandomizeAdventurePrizes_Private_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677513);
		NativeMethodInfoPtr_GetObedienceMultiplierForRandomizeAdventurePrizes_Private_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677514);
		NativeMethodInfoPtr_RandomizeNextIdleAnimation_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677515);
		NativeMethodInfoPtr_RandomizeNextIdleAnimationHelper_Private_Void_Random_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677516);
		NativeMethodInfoPtr_GetIdleAnimationForStateStartOrEnd_Public_AIPetAnimationNames_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677517);
		NativeMethodInfoPtr_RandomizeGreetAnimations_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677518);
		NativeMethodInfoPtr_RandomizeAggressiveAnimations_Public_Void_IdleAnimationState_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677519);
		NativeMethodInfoPtr_RandomizeFollowAnimations_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677520);
		NativeMethodInfoPtr_RandomizeLevelUpAnimations_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677521);
		NativeMethodInfoPtr_RandomizeFeedAnimations_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677522);
		NativeMethodInfoPtr_RandomizeHealAnimations_Public_Void_AIPetType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677523);
		NativeMethodInfoPtr_RandomizeCleanAnimations_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677524);
		NativeMethodInfoPtr_RandomizePetAnimations_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677525);
		NativeMethodInfoPtr_GetAnimationForTraining_Public_AIPetAnimationNames_AIPetType_IdleAnimationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677526);
		NativeMethodInfoPtr_RandomizeJumpAnimationForTraining_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677527);
		NativeMethodInfoPtr_RandomizeTalkAnimationForTraining_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677528);
		NativeMethodInfoPtr_RandomizeAngryAnimationForTraining_Public_Void_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677529);
		NativeMethodInfoPtr_RandomizeNextWalkAnimation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677530);
		NativeMethodInfoPtr_SetWasSick_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677531);
		NativeMethodInfoPtr_WasSick_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677532);
		NativeMethodInfoPtr_GetID_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677533);
		NativeMethodInfoPtr_GetPetType_Public_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677534);
		NativeMethodInfoPtr_GetX_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677535);
		NativeMethodInfoPtr_GetHomePointX_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677536);
		NativeMethodInfoPtr_GetY_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677537);
		NativeMethodInfoPtr_GetDirection_Public_AIPetDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677538);
		NativeMethodInfoPtr_GetTargetPlayerID_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677539);
		NativeMethodInfoPtr_UpdatePetData_Public_Void_IPet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677540);
		NativeMethodInfoPtr_GetPetBlockType_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677541);
		NativeMethodInfoPtr_GetPetData_Public_IPet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677542);
		NativeMethodInfoPtr_UpdateStats_Public_Void_Double_World_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677543);
		NativeMethodInfoPtr_UpdateStatsHealthHelper_Public_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677544);
		NativeMethodInfoPtr_UpdateStatsHungerHelper_Public_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677545);
		NativeMethodInfoPtr_UpdateStatsHappinessHelper_Public_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677546);
		NativeMethodInfoPtr_UpdateStatsHygieneHelper_Public_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677547);
		NativeMethodInfoPtr_UpdateStatsObedienceHelper_Public_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677548);
		NativeMethodInfoPtr_UpdateStatsExperienceHelper_Public_Double_Double_Int32_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677549);
		NativeMethodInfoPtr_StatsUpdateDone_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677550);
		NativeMethodInfoPtr_CanInteractWithPet_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677551);
		NativeMethodInfoPtr_GetSecondsFromLastStatsUpdate_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677552);
		NativeMethodInfoPtr_GetPetName_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677553);
		NativeMethodInfoPtr_GetPetHealth_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677554);
		NativeMethodInfoPtr_GetPetHunger_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677555);
		NativeMethodInfoPtr_GetPetHappiness_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677556);
		NativeMethodInfoPtr_GetPetHygiene_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677557);
		NativeMethodInfoPtr_GetPetObedience_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677558);
		NativeMethodInfoPtr_IsAtMaxLevel_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677559);
		NativeMethodInfoPtr_ShouldPetPetChangeValues_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677560);
		NativeMethodInfoPtr_ShouldPetTrainChangeValues_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677561);
		NativeMethodInfoPtr_CanClaimAdventurePrize_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677562);
		NativeMethodInfoPtr_CanLevelUp_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677563);
		NativeMethodInfoPtr_IsSick_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677564);
		NativeMethodInfoPtr_IsFreezed_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677565);
		NativeMethodInfoPtr_IsAtAdventure_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677566);
		NativeMethodInfoPtr_IsAdventureCooldownActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677567);
		NativeMethodInfoPtr_GetBaseColor_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677568);
		NativeMethodInfoPtr_GetSection1Color_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677569);
		NativeMethodInfoPtr_GetSection2Color_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677570);
		NativeMethodInfoPtr_GetSection3Color_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677571);
		NativeMethodInfoPtr_GetSection4Color_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677572);
		NativeMethodInfoPtr_GetSection5Color_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677573);
		NativeMethodInfoPtr_GetCurrentAIBehaviorType_Public_AIPetBehaviorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677574);
		NativeMethodInfoPtr_GetCurrentAIBehavior_Public_AIPetBehavior_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677575);
		NativeMethodInfoPtr_GetAIBehaviorByIndex_Public_AIPetBehavior_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677576);
		NativeMethodInfoPtr_GetAIBehaviorIndexByType_Public_Int32_AIPetBehaviorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677577);
		NativeMethodInfoPtr_GetVelocityX_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677578);
		NativeMethodInfoPtr_GetVelocityY_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677579);
		NativeMethodInfoPtr_GetTotalMoveDistance_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677580);
		NativeMethodInfoPtr_IsAnotherAIBehind_Public_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677581);
		NativeMethodInfoPtr_GetAnotherAIDistance_Public_Virtual_New_Double_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677582);
		NativeMethodInfoPtr_GetAnotherAIDistanceX_Public_Double_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677583);
		NativeMethodInfoPtr_IsAlive_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677584);
		NativeMethodInfoPtr_SetPosition_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677585);
		NativeMethodInfoPtr_SetVelocity_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677586);
		NativeMethodInfoPtr_SetVelocity_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677587);
		NativeMethodInfoPtr_SetVelocityX_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677588);
		NativeMethodInfoPtr_SetX_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677589);
		NativeMethodInfoPtr_SetTotalMoveDistance_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677590);
		NativeMethodInfoPtr_IncreaseTotalMoveDistance_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677591);
		NativeMethodInfoPtr_SetDirection_Public_Void_AIPetDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677592);
		NativeMethodInfoPtr_SetTargetPlayer_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677593);
		NativeMethodInfoPtr_Init_Protected_Abstract_Virtual_New_Void_AIPetBehaviorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677594);
		NativeMethodInfoPtr_UnderstandsBlock_Public_Virtual_New_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677595);
		NativeMethodInfoPtr_CanMoveThroughBlock_Public_Virtual_New_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677596);
		NativeMethodInfoPtr_ChangeBehavior_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677597);
		NativeMethodInfoPtr_ChangeBehavior_Public_Boolean_AIPetBehaviorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677598);
		NativeMethodInfoPtr_Update_Public_Void_World_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677599);
		NativeMethodInfoPtr_OnBehaviorStarted_Public_Virtual_New_Void_AIPetBehavior_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677600);
		NativeMethodInfoPtr_OnBehaviorStopped_Public_Virtual_New_Void_AIPetBehavior_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr, 100677601);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 248966, RefRangeEnd = 248969, XrefRangeStart = 248957, XrefRangeEnd = 248966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIPetBase(AIPetType objectType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPetBase>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&objectType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 248991, RefRangeEnd = 248992, XrefRangeStart = 248969, XrefRangeEnd = 248991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Spawn(int id, float x, float y, float homePointX, string ownerPlayerID, AIPetDirection direction, World world = null, IPet petData = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&id);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &x;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &homePointX;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(ownerPlayerID);
		*(AIPetDirection**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &direction;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)petData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Spawn_Public_Void_Int32_Single_Single_Single_String_AIPetDirection_World_IPet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 249032, RefRangeEnd = 249033, XrefRangeStart = 248992, XrefRangeEnd = 249032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<World.BlockType> RandomizeAdventurePrizes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeAdventurePrizes_Public_List_1_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<World.BlockType>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 249146, RefRangeEnd = 249147, XrefRangeStart = 249033, XrefRangeEnd = 249146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<World.BlockType> RandomizeAdventurePrizes(int level, long startedTicks, long endedTicks, double happiness, double obedience, int seed)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&level);
		*(long**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &startedTicks;
		*(long**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &endedTicks;
		*(double**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &happiness;
		*(double**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &obedience;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &seed;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeAdventurePrizes_Public_List_1_BlockType_Int32_Int64_Int64_Double_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<World.BlockType>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 249157, RefRangeEnd = 249160, XrefRangeStart = 249147, XrefRangeEnd = 249157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetHappinessMultiplierForRandomizeAdventurePrizes(double happiness)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&happiness);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHappinessMultiplierForRandomizeAdventurePrizes_Private_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 249170, RefRangeEnd = 249173, XrefRangeStart = 249160, XrefRangeEnd = 249170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetObedienceMultiplierForRandomizeAdventurePrizes(double obedience)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&obedience);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetObedienceMultiplierForRandomizeAdventurePrizes_Private_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 249183, RefRangeEnd = 249186, XrefRangeStart = 249173, XrefRangeEnd = 249183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeNextIdleAnimation(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeNextIdleAnimation_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 249365, RefRangeEnd = 249366, XrefRangeStart = 249186, XrefRangeEnd = 249365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeNextIdleAnimationHelper(Il2CppSystem.Random r, AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)r);
		*(AIPetType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeNextIdleAnimationHelper_Private_Void_Random_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 249428, RefRangeEnd = 249439, XrefRangeStart = 249366, XrefRangeEnd = 249428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIPetAnimationNames GetIdleAnimationForStateStartOrEnd(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIdleAnimationForStateStartOrEnd_Public_AIPetAnimationNames_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249439, XrefRangeEnd = 249440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeGreetAnimations(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeGreetAnimations_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 249451, RefRangeEnd = 249452, XrefRangeStart = 249440, XrefRangeEnd = 249451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeAggressiveAnimations(IdleAnimationState idleAnimationState, AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&idleAnimationState);
		*(AIPetType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeAggressiveAnimations_Public_Void_IdleAnimationState_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249452, XrefRangeEnd = 249453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeFollowAnimations(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeFollowAnimations_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249453, XrefRangeEnd = 249464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeLevelUpAnimations(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeLevelUpAnimations_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249464, XrefRangeEnd = 249475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeFeedAnimations(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeFeedAnimations_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249475, XrefRangeEnd = 249502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeHealAnimations(AIPetType aiPetType, bool wasSick)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiPetType);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &wasSick;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeHealAnimations_Public_Void_AIPetType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249502, XrefRangeEnd = 249537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeCleanAnimations(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeCleanAnimations_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 249572, RefRangeEnd = 249573, XrefRangeStart = 249537, XrefRangeEnd = 249572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizePetAnimations(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizePetAnimations_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 249631, RefRangeEnd = 249638, XrefRangeStart = 249573, XrefRangeEnd = 249631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIPetAnimationNames GetAnimationForTraining(AIPetType aiPetType, IdleAnimationState idleAnimationState)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiPetType);
		*(IdleAnimationState**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &idleAnimationState;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationForTraining_Public_AIPetAnimationNames_AIPetType_IdleAnimationState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249638, XrefRangeEnd = 249645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeJumpAnimationForTraining(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeJumpAnimationForTraining_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249645, XrefRangeEnd = 249679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeTalkAnimationForTraining(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeTalkAnimationForTraining_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249679, XrefRangeEnd = 249693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeAngryAnimationForTraining(AIPetType aiPetType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeAngryAnimationForTraining_Public_Void_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 249752, RefRangeEnd = 249753, XrefRangeStart = 249693, XrefRangeEnd = 249752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RandomizeNextWalkAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RandomizeNextWalkAnimation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetWasSick(bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWasSick_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool WasSick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WasSick_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 2, RefRangeEnd = 3, XrefRangeStart = 2, XrefRangeEnd = 3, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetID_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIPetType GetPetType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetType_Public_AIPetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetX()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetX_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetHomePointX()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHomePointX_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetY()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetY_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe AIPetDirection GetDirection()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDirection_Public_AIPetDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetDirection*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe string GetTargetPlayerID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTargetPlayerID_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 249770, RefRangeEnd = 249774, XrefRangeStart = 249753, XrefRangeEnd = 249770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePetData(IPet petData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)petData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePetData_Public_Void_IPet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 249774, XrefRangeEnd = 249775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe World.BlockType GetPetBlockType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetBlockType_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 158676, RefRangeEnd = 158680, XrefRangeStart = 158676, XrefRangeEnd = 158680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IPet GetPetData()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetData_Public_IPet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IPet>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 249828, RefRangeEnd = 249829, XrefRangeStart = 249775, XrefRangeEnd = 249828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateStats(double seconds, World world = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&seconds);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateStats_Public_Void_Double_World_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 249897, RefRangeEnd = 249899, XrefRangeStart = 249829, XrefRangeEnd = 249897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double UpdateStatsHealthHelper(double health, double seconds)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&health);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &seconds;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateStatsHealthHelper_Public_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 249903, RefRangeEnd = 249905, XrefRangeStart = 249899, XrefRangeEnd = 249903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double UpdateStatsHungerHelper(double hunger, double seconds)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&hunger);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &seconds;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateStatsHungerHelper_Public_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 250065, RefRangeEnd = 250067, XrefRangeStart = 249905, XrefRangeEnd = 250065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double UpdateStatsHappinessHelper(double happiness, double seconds)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&happiness);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &seconds;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateStatsHappinessHelper_Public_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 250071, RefRangeEnd = 250073, XrefRangeStart = 250067, XrefRangeEnd = 250071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double UpdateStatsHygieneHelper(double hygiene, double seconds)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&hygiene);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &seconds;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateStatsHygieneHelper_Public_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 250108, RefRangeEnd = 250110, XrefRangeStart = 250073, XrefRangeEnd = 250108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double UpdateStatsObedienceHelper(double obedience, double seconds)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&obedience);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &seconds;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateStatsObedienceHelper_Public_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 250226, RefRangeEnd = 250228, XrefRangeStart = 250110, XrefRangeEnd = 250226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double UpdateStatsExperienceHelper(double experience, int currentExperienceLevel, double seconds, bool useForPerHourValue = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&experience);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &currentExperienceLevel;
		*(double**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &seconds;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &useForPerHourValue;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateStatsExperienceHelper_Public_Double_Double_Int32_Double_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250228, XrefRangeEnd = 250232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StatsUpdateDone(long ticks)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ticks);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StatsUpdateDone_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 250234, RefRangeEnd = 250236, XrefRangeStart = 250232, XrefRangeEnd = 250234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanInteractWithPet()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanInteractWithPet_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250236, XrefRangeEnd = 250250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetSecondsFromLastStatsUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSecondsFromLastStatsUpdate_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 250253, RefRangeEnd = 250259, XrefRangeStart = 250250, XrefRangeEnd = 250253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetPetName()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetName_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 250260, RefRangeEnd = 250272, XrefRangeStart = 250259, XrefRangeEnd = 250260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetPetHealth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetHealth_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 250273, RefRangeEnd = 250274, XrefRangeStart = 250272, XrefRangeEnd = 250273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetPetHunger()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetHunger_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 250275, RefRangeEnd = 250285, XrefRangeStart = 250274, XrefRangeEnd = 250275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetPetHappiness()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetHappiness_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 250286, RefRangeEnd = 250288, XrefRangeStart = 250285, XrefRangeEnd = 250286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetPetHygiene()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetHygiene_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 250289, RefRangeEnd = 250302, XrefRangeStart = 250288, XrefRangeEnd = 250289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetPetObedience()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetObedience_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 250310, RefRangeEnd = 250312, XrefRangeStart = 250302, XrefRangeEnd = 250310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsAtMaxLevel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAtMaxLevel_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 250333, RefRangeEnd = 250336, XrefRangeStart = 250312, XrefRangeEnd = 250333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldPetPetChangeValues()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldPetPetChangeValues_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 250362, RefRangeEnd = 250363, XrefRangeStart = 250336, XrefRangeEnd = 250362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldPetTrainChangeValues()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldPetTrainChangeValues_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 250369, RefRangeEnd = 250378, XrefRangeStart = 250363, XrefRangeEnd = 250369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanClaimAdventurePrize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanClaimAdventurePrize_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 250388, RefRangeEnd = 250399, XrefRangeStart = 250378, XrefRangeEnd = 250388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CanLevelUp()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanLevelUp_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 250401, RefRangeEnd = 250422, XrefRangeStart = 250399, XrefRangeEnd = 250401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsSick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsSick_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 250424, RefRangeEnd = 250439, XrefRangeStart = 250422, XrefRangeEnd = 250424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsFreezed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFreezed_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 250440, RefRangeEnd = 250452, XrefRangeStart = 250439, XrefRangeEnd = 250440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsAtAdventure()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAtAdventure_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250452, XrefRangeEnd = 250455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsAdventureCooldownActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAdventureCooldownActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250455, XrefRangeEnd = 250456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetBaseColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBaseColor_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250456, XrefRangeEnd = 250457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetSection1Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection1Color_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250457, XrefRangeEnd = 250458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetSection2Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection2Color_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250458, XrefRangeEnd = 250459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetSection3Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection3Color_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250459, XrefRangeEnd = 250460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetSection4Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection4Color_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250460, XrefRangeEnd = 250461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetSection5Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection5Color_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 250461, RefRangeEnd = 250480, XrefRangeStart = 250461, XrefRangeEnd = 250461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIPetBehaviorType GetCurrentAIBehaviorType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentAIBehaviorType_Public_AIPetBehaviorType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetBehaviorType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 250480, RefRangeEnd = 250491, XrefRangeStart = 250480, XrefRangeEnd = 250480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIPetBehavior GetCurrentAIBehavior()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentAIBehavior_Public_AIPetBehavior_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIPetBehavior>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe AIPetBehavior GetAIBehaviorByIndex(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIBehaviorByIndex_Public_AIPetBehavior_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIPetBehavior>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250491, XrefRangeEnd = 250492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetAIBehaviorIndexByType(AIPetBehaviorType type)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIBehaviorIndexByType_Public_Int32_AIPetBehaviorType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetVelocityX()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVelocityX_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetVelocityY()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVelocityY_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetTotalMoveDistance()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalMoveDistance_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsAnotherAIBehind(float compareTotalMoveDistance)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&compareTotalMoveDistance);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAnotherAIBehind_Public_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual double GetAnotherAIDistance(float anotherAIVelocityX, float anotherAIVelocityY, float anotherAIMapPointX, float anotherAIMapPointY)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&anotherAIVelocityX);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &anotherAIVelocityY;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &anotherAIMapPointX;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &anotherAIMapPointY;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAnotherAIDistance_Public_Virtual_New_Double_Single_Single_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 250496, RefRangeEnd = 250499, XrefRangeStart = 250492, XrefRangeEnd = 250496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetAnotherAIDistanceX(float anotherAIVelocityX, float anotherAIMapPointX)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&anotherAIVelocityX);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &anotherAIMapPointX;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnotherAIDistanceX_Public_Double_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool IsAlive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_IsAlive_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetPosition(float x, float y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPosition_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetVelocity(float x, float y)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&x);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &y;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetVelocity_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetVelocity(float both)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&both);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetVelocity_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetVelocityX(float x)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&x);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetVelocityX_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetX(float x)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&x);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetX_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetTotalMoveDistance(float newTotalMoveDistance)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newTotalMoveDistance);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTotalMoveDistance_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250499, XrefRangeEnd = 250500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void IncreaseTotalMoveDistance(float newTotalMoveDistance)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newTotalMoveDistance);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IncreaseTotalMoveDistance_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetDirection(AIPetDirection direction)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&direction);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDirection_Public_Void_AIPetDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(20)]
	[CachedScanResults(RefRangeStart = 20912, RefRangeEnd = 20932, XrefRangeStart = 20912, XrefRangeEnd = 20932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void SetTargetPlayer(string playerID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetTargetPlayer_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void Init(AIPetBehaviorType wantedAIPetBehaviorType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wantedAIPetBehaviorType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Init_Protected_Abstract_Virtual_New_Void_AIPetBehaviorType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual bool UnderstandsBlock(World.BlockType block)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&block);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_UnderstandsBlock_Public_Virtual_New_Boolean_BlockType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250500, XrefRangeEnd = 250504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool CanMoveThroughBlock(World.BlockType block)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&block);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_CanMoveThroughBlock_Public_Virtual_New_Boolean_BlockType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool ChangeBehavior(int newBehaviorIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newBehaviorIndex);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangeBehavior_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 250505, RefRangeEnd = 250506, XrefRangeStart = 250504, XrefRangeEnd = 250505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ChangeBehavior(AIPetBehaviorType newBehaviorType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newBehaviorType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChangeBehavior_Public_Boolean_AIPetBehaviorType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 250557, RefRangeEnd = 250562, XrefRangeStart = 250506, XrefRangeEnd = 250557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update(World world, double deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &deltaTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Public_Void_World_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void OnBehaviorStarted(AIPetBehavior aiBehavior)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aiBehavior);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_OnBehaviorStarted_Public_Virtual_New_Void_AIPetBehavior_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 250567, RefRangeEnd = 250570, XrefRangeStart = 250562, XrefRangeEnd = 250567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void OnBehaviorStopped(AIPetBehavior aiBehavior)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aiBehavior);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_OnBehaviorStopped_Public_Virtual_New_Void_AIPetBehavior_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AIPetBase(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
