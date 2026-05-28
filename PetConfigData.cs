using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public static class PetConfigData : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_isInited;

	private static readonly System.IntPtr NativeFieldInfoPtr_petsMaxCountInWorld;

	private static readonly System.IntPtr NativeFieldInfoPtr_dogSmallPrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_dogMediumPrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_dogLargePrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_catSmallPrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_catMediumPrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_catLargePrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_slimeSmallPrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_slimeMediumPrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_slimeLargePrefabName;

	private static readonly System.IntPtr NativeFieldInfoPtr_dogFoods;

	private static readonly System.IntPtr NativeFieldInfoPtr_catFoods;

	private static readonly System.IntPtr NativeFieldInfoPtr_slimeFoods;

	private static readonly System.IntPtr NativeFieldInfoPtr_medicines;

	private static readonly System.IntPtr NativeFieldInfoPtr_minFreezeTimeInDays;

	private static readonly System.IntPtr NativeFieldInfoPtr_maxFreezeTimeInDays;

	private static readonly System.IntPtr NativeFieldInfoPtr_freezeGemPricePerDay;

	private static readonly System.IntPtr NativeFieldInfoPtr_dogColorSortingOrderForUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_catColorSortingOrderForUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_slimeColorSortingOrderForUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_dogColors;

	private static readonly System.IntPtr NativeFieldInfoPtr_catColors;

	private static readonly System.IntPtr NativeFieldInfoPtr_slimeColors;

	private static readonly System.IntPtr NativeFieldInfoPtr_dogColorMultipliers;

	private static readonly System.IntPtr NativeFieldInfoPtr_catColorMultipliers;

	private static readonly System.IntPtr NativeFieldInfoPtr_slimeColorMultipliers;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationHash;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalExperienceAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_smallPetLevel;

	private static readonly System.IntPtr NativeFieldInfoPtr_mediumPetLevel;

	private static readonly System.IntPtr NativeFieldInfoPtr_largePetLevel;

	private static readonly System.IntPtr NativeFieldInfoPtr_experienceTopAndBottomLimit;

	private static readonly System.IntPtr NativeFieldInfoPtr_experienceCanLevelUpLimit;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHealthValuesMin;

	private static readonly System.IntPtr NativeFieldInfoPtr_petHealthValuesMax;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsAbove50;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsAbove25;

	private static readonly System.IntPtr NativeFieldInfoPtr_talkPossibilityAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_talkPossibilityAbove50;

	private static readonly System.IntPtr NativeFieldInfoPtr_talkPossibilityAbove25;

	private static readonly System.IntPtr NativeFieldInfoPtr_talkPossibility;

	private static readonly System.IntPtr NativeFieldInfoPtr_jumpPossibilityAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_jumpPossibilityAbove50;

	private static readonly System.IntPtr NativeFieldInfoPtr_jumpPossibilityAbove25;

	private static readonly System.IntPtr NativeFieldInfoPtr_jumpPossibility;

	private static readonly System.IntPtr NativeFieldInfoPtr_sleepPossibilityAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_sleepPossibilityAbove50;

	private static readonly System.IntPtr NativeFieldInfoPtr_sleepPossibilityAbove25;

	private static readonly System.IntPtr NativeFieldInfoPtr_sleepPossibility;

	private static readonly System.IntPtr NativeFieldInfoPtr_greetLength;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateCooldownTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateCountPerHour;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateCooldownSeconds;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHealthDefault;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHungerDefault;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessDefault;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHygieneDefault;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateObedienceDefault;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHealthHungerBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHealthHungerBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHealthHungerAt0;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHealthHygieneBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHealthHygieneBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHealthHygieneAt0;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHealthSick;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHealthAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHealthBelow75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHealthBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHealthBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHealthAt0;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHungerAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHungerBelow75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHungerBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHungerBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHungerAt0;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHygieneAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessHygieneAt0;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateHappinessSick;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateObedienceHappinessBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateObedienceHappinessBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateObedienceHappinessAt0;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow75;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessAt0;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessAbove75Sick;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow75Sick;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow50Sick;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow25Sick;

	private static readonly System.IntPtr NativeFieldInfoPtr_statsUpdateExperienceHappinessAt0Sick;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionFeedHygieneBasic;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionFeedHealthPremium;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionFeedHappinessPremium;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionFeedFullHappiness;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionFeedFullHealth;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionCleanHygiene;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionPetHappiness;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionPetHygiene;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionPetCooldown;

	private static readonly System.IntPtr NativeFieldInfoPtr_trainObedienceLeverageObedienceAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow75;

	private static readonly System.IntPtr NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_trainSuccessRateObedience0;

	private static readonly System.IntPtr NativeFieldInfoPtr_trainSuccessRateObedience100;

	private static readonly System.IntPtr NativeFieldInfoPtr_trainCooldown;

	private static readonly System.IntPtr NativeFieldInfoPtr_sicknessDefaultPossibility;

	private static readonly System.IntPtr NativeFieldInfoPtr_sicknessHygieneBelow50Possibility;

	private static readonly System.IntPtr NativeFieldInfoPtr_sicknessHygieneBelow25Possibility;

	private static readonly System.IntPtr NativeFieldInfoPtr_sicknessHygieneAt0Possibility;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureHungerLimit;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureDurationMinutes;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureCooldownDurationMinutes;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureHealthEffect;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureHungerEffect;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureHappinessEffect;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureHygieneEffect;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureObedienceEffect;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeBaseValues;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureWorldRandomEventPrizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureWorldRandomEventPrizeBaseValues;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureWorldRandomEventTypes;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureWorldFakeRandomEventPrizes;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureWorldFakeRandomEventPrizeBaseValues;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureWorldFakeRandomEventTypes;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeMultiplierHappinessAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow75;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeMultiplierObedienceAbove75;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow75;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow50;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow25;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeTimeMultipliers;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeOneLoopTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventurePrizeOneLoopSeconds;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitPetConfigData_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetPrefabName_Public_Static_String_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetTypeByBlockType_Public_Static_AIPetType_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockPet_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsConsumableVirtualPet_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetTypeByVirtualPetBlockType_Public_Static_AIPetType_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetBlockTypeByPetType_Public_Static_BlockType_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetFoods_Public_Static_Il2CppStructArray_1_BlockType_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockPetFood_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetMedicines_Public_Static_Il2CppStructArray_1_BlockType_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFreezePrice_Public_Static_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PetUnderstandTrainingCommand_Public_Static_Boolean_AIPetType_AIPetTrainingType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetColorMin_Public_Static_Int32_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetColorMax_Public_Static_Int32_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetColorSectionsCount_Public_Static_Int32_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDogColorCount_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCatColorCount_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSlimeColorCount_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetColorSortingOrderForUI_Public_Static_Il2CppStructArray_1_Int32_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetColor_Public_Static_Color_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetColorMultiplier_Public_Static_Single_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDogColor_Public_Static_Color_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCatColor_Public_Static_Color_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSlimeColor_Public_Static_Color_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDogColorMultiplier_Public_Static_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCatColorMultiplier_Public_Static_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSlimeColorMultiplier_Public_Static_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationName_Public_Static_String_AIPetAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAnimationHash_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationHash_Public_Static_Int32_AIPetAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetUIAnimationCreate_Public_Static_AIPetAnimationNames_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetUIAnimationSad_Public_Static_AIPetAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetUIAnimationFreeze_Public_Static_AIPetAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetUIAnimationNeutral_Public_Static_AIPetAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetUIAnimationLevelUp_Public_Static_AIPetAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetMaxExperienceLevel_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetExperienceAmountInCurrentLevel_Public_Static_Double_Int32_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetExperienceAmountFromCurrentLevelToNextLevel_Public_Static_Double_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalExperienceAmountToLevel_Public_Static_Double_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetExperienceLevel_Public_Static_Int32_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertStatsUpdateValue_Public_Static_Single_Double_Double_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAdventureDurationMinutes_Public_Static_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAdventureDurationTicks_Public_Static_Int64_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAdventureCooldownDurationTicks_Public_Static_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAdventurePrizeTimeMultiplier_Public_Static_Double_Int32_0;

	public unsafe static bool isInited
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isInited, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isInited, (void*)(&flag));
		}
	}

	public unsafe static int petsMaxCountInWorld
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petsMaxCountInWorld, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petsMaxCountInWorld, (void*)(&num));
		}
	}

	public unsafe static string dogSmallPrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dogSmallPrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dogSmallPrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dogMediumPrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dogMediumPrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dogMediumPrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dogLargePrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dogLargePrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dogLargePrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string catSmallPrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_catSmallPrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_catSmallPrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string catMediumPrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_catMediumPrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_catMediumPrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string catLargePrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_catLargePrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_catLargePrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string slimeSmallPrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slimeSmallPrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slimeSmallPrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string slimeMediumPrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slimeMediumPrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slimeMediumPrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string slimeLargePrefabName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slimeLargePrefabName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slimeLargePrefabName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> dogFoods
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dogFoods, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dogFoods, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> catFoods
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_catFoods, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_catFoods, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> slimeFoods
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slimeFoods, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slimeFoods, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> medicines
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_medicines, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_medicines, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int minFreezeTimeInDays
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minFreezeTimeInDays, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minFreezeTimeInDays, (void*)(&num));
		}
	}

	public unsafe static int maxFreezeTimeInDays
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxFreezeTimeInDays, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxFreezeTimeInDays, (void*)(&num));
		}
	}

	public unsafe static int freezeGemPricePerDay
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_freezeGemPricePerDay, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_freezeGemPricePerDay, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> dogColorSortingOrderForUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dogColorSortingOrderForUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dogColorSortingOrderForUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> catColorSortingOrderForUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_catColorSortingOrderForUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_catColorSortingOrderForUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> slimeColorSortingOrderForUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slimeColorSortingOrderForUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slimeColorSortingOrderForUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Color adventureColor
	{
		get
		{
			Unsafe.SkipInit(out Color result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureColor, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureColor, (void*)(&color));
		}
	}

	public unsafe static Il2CppStructArray<Color> dogColors
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dogColors, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dogColors, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<Color> catColors
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_catColors, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_catColors, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<Color> slimeColors
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slimeColors, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slimeColors, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> dogColorMultipliers
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dogColorMultipliers, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dogColorMultipliers, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> catColorMultipliers
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_catColorMultipliers, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_catColorMultipliers, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> slimeColorMultipliers
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_slimeColorMultipliers, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_slimeColorMultipliers, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> animationHash
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_animationHash, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_animationHash, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<double> totalExperienceAmount
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_totalExperienceAmount, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_totalExperienceAmount, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int smallPetLevel
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_smallPetLevel, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_smallPetLevel, (void*)(&num));
		}
	}

	public unsafe static int mediumPetLevel
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_mediumPetLevel, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_mediumPetLevel, (void*)(&num));
		}
	}

	public unsafe static int largePetLevel
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_largePetLevel, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_largePetLevel, (void*)(&num));
		}
	}

	public unsafe static double experienceTopAndBottomLimit
	{
		get
		{
			Unsafe.SkipInit(out double result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_experienceTopAndBottomLimit, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_experienceTopAndBottomLimit, (void*)(&num));
		}
	}

	public unsafe static double experienceCanLevelUpLimit
	{
		get
		{
			Unsafe.SkipInit(out double result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_experienceCanLevelUpLimit, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_experienceCanLevelUpLimit, (void*)(&num));
		}
	}

	public unsafe static float petHealthValuesMin
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petHealthValuesMin, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petHealthValuesMin, (void*)(&num));
		}
	}

	public unsafe static float petHealthValuesMax
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petHealthValuesMax, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petHealthValuesMax, (void*)(&num));
		}
	}

	public unsafe static float statsAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsAbove75, (void*)(&num));
		}
	}

	public unsafe static float statsAbove50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsAbove50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsAbove50, (void*)(&num));
		}
	}

	public unsafe static float statsAbove25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsAbove25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsAbove25, (void*)(&num));
		}
	}

	public unsafe static float talkPossibilityAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_talkPossibilityAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_talkPossibilityAbove75, (void*)(&num));
		}
	}

	public unsafe static float talkPossibilityAbove50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_talkPossibilityAbove50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_talkPossibilityAbove50, (void*)(&num));
		}
	}

	public unsafe static float talkPossibilityAbove25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_talkPossibilityAbove25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_talkPossibilityAbove25, (void*)(&num));
		}
	}

	public unsafe static float talkPossibility
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_talkPossibility, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_talkPossibility, (void*)(&num));
		}
	}

	public unsafe static float jumpPossibilityAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jumpPossibilityAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jumpPossibilityAbove75, (void*)(&num));
		}
	}

	public unsafe static float jumpPossibilityAbove50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jumpPossibilityAbove50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jumpPossibilityAbove50, (void*)(&num));
		}
	}

	public unsafe static float jumpPossibilityAbove25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jumpPossibilityAbove25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jumpPossibilityAbove25, (void*)(&num));
		}
	}

	public unsafe static float jumpPossibility
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jumpPossibility, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jumpPossibility, (void*)(&num));
		}
	}

	public unsafe static float sleepPossibilityAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sleepPossibilityAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sleepPossibilityAbove75, (void*)(&num));
		}
	}

	public unsafe static float sleepPossibilityAbove50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sleepPossibilityAbove50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sleepPossibilityAbove50, (void*)(&num));
		}
	}

	public unsafe static float sleepPossibilityAbove25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sleepPossibilityAbove25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sleepPossibilityAbove25, (void*)(&num));
		}
	}

	public unsafe static float sleepPossibility
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sleepPossibility, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sleepPossibility, (void*)(&num));
		}
	}

	public unsafe static float greetLength
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_greetLength, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_greetLength, (void*)(&num));
		}
	}

	public unsafe static long statsUpdateCooldownTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateCooldownTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateCooldownTicks, (void*)(&num));
		}
	}

	public unsafe static long statsUpdateCountPerHour
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateCountPerHour, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateCountPerHour, (void*)(&num));
		}
	}

	public unsafe static int statsUpdateCooldownSeconds
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateCooldownSeconds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateCooldownSeconds, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHealthDefault
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHealthDefault, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHealthDefault, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHungerDefault
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHungerDefault, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHungerDefault, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessDefault
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessDefault, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessDefault, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHygieneDefault
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHygieneDefault, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHygieneDefault, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateObedienceDefault
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateObedienceDefault, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateObedienceDefault, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHealthHungerBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHealthHungerBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHealthHungerBelow50, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHealthHungerBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHealthHungerBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHealthHungerBelow25, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHealthHungerAt0
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHealthHungerAt0, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHealthHungerAt0, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHealthHygieneBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHealthHygieneBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHealthHygieneBelow50, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHealthHygieneBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHealthHygieneBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHealthHygieneBelow25, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHealthHygieneAt0
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHealthHygieneAt0, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHealthHygieneAt0, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHealthSick
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHealthSick, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHealthSick, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHealthAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHealthAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHealthAbove75, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHealthBelow75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHealthBelow75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHealthBelow75, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHealthBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHealthBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHealthBelow50, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHealthBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHealthBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHealthBelow25, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHealthAt0
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHealthAt0, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHealthAt0, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHungerAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHungerAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHungerAbove75, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHungerBelow75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHungerBelow75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHungerBelow75, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHungerBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHungerBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHungerBelow50, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHungerBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHungerBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHungerBelow25, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHungerAt0
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHungerAt0, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHungerAt0, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHygieneAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneAbove75, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHygieneBelow75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow75, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHygieneBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow50, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHygieneBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow25, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessHygieneAt0
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneAt0, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessHygieneAt0, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateHappinessSick
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateHappinessSick, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateHappinessSick, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateObedienceHappinessBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateObedienceHappinessBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateObedienceHappinessBelow50, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateObedienceHappinessBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateObedienceHappinessBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateObedienceHappinessBelow25, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateObedienceHappinessAt0
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateObedienceHappinessAt0, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateObedienceHappinessAt0, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessAbove75, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessBelow75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow75, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow50, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow25, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessAt0
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessAt0, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessAt0, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessAbove75Sick
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessAbove75Sick, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessAbove75Sick, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessBelow75Sick
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow75Sick, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow75Sick, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessBelow50Sick
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow50Sick, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow50Sick, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessBelow25Sick
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow25Sick, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow25Sick, (void*)(&num));
		}
	}

	public unsafe static float statsUpdateExperienceHappinessAt0Sick
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessAt0Sick, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statsUpdateExperienceHappinessAt0Sick, (void*)(&num));
		}
	}

	public unsafe static float interactionFeedHygieneBasic
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionFeedHygieneBasic, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionFeedHygieneBasic, (void*)(&num));
		}
	}

	public unsafe static float interactionFeedHealthPremium
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionFeedHealthPremium, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionFeedHealthPremium, (void*)(&num));
		}
	}

	public unsafe static float interactionFeedHappinessPremium
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionFeedHappinessPremium, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionFeedHappinessPremium, (void*)(&num));
		}
	}

	public unsafe static float interactionFeedFullHappiness
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionFeedFullHappiness, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionFeedFullHappiness, (void*)(&num));
		}
	}

	public unsafe static float interactionFeedFullHealth
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionFeedFullHealth, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionFeedFullHealth, (void*)(&num));
		}
	}

	public unsafe static float interactionCleanHygiene
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionCleanHygiene, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionCleanHygiene, (void*)(&num));
		}
	}

	public unsafe static float interactionPetHappiness
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionPetHappiness, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionPetHappiness, (void*)(&num));
		}
	}

	public unsafe static float interactionPetHygiene
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionPetHygiene, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionPetHygiene, (void*)(&num));
		}
	}

	public unsafe static int interactionPetCooldown
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionPetCooldown, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionPetCooldown, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<float> trainObedienceLeverageObedienceAbove75
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_trainObedienceLeverageObedienceAbove75, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_trainObedienceLeverageObedienceAbove75, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> trainObedienceLeverageObedienceBelow75
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow75, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow75, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> trainObedienceLeverageObedienceBelow50
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow50, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow50, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> trainObedienceLeverageObedienceBelow25
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow25, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow25, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static float trainSuccessRateObedience0
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_trainSuccessRateObedience0, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_trainSuccessRateObedience0, (void*)(&num));
		}
	}

	public unsafe static float trainSuccessRateObedience100
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_trainSuccessRateObedience100, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_trainSuccessRateObedience100, (void*)(&num));
		}
	}

	public unsafe static int trainCooldown
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_trainCooldown, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_trainCooldown, (void*)(&num));
		}
	}

	public unsafe static float sicknessDefaultPossibility
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sicknessDefaultPossibility, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sicknessDefaultPossibility, (void*)(&num));
		}
	}

	public unsafe static float sicknessHygieneBelow50Possibility
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sicknessHygieneBelow50Possibility, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sicknessHygieneBelow50Possibility, (void*)(&num));
		}
	}

	public unsafe static float sicknessHygieneBelow25Possibility
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sicknessHygieneBelow25Possibility, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sicknessHygieneBelow25Possibility, (void*)(&num));
		}
	}

	public unsafe static float sicknessHygieneAt0Possibility
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sicknessHygieneAt0Possibility, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sicknessHygieneAt0Possibility, (void*)(&num));
		}
	}

	public unsafe static float adventureHungerLimit
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureHungerLimit, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureHungerLimit, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> adventureDurationMinutes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureDurationMinutes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureDurationMinutes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int adventureCooldownDurationMinutes
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureCooldownDurationMinutes, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureCooldownDurationMinutes, (void*)(&num));
		}
	}

	public unsafe static float adventureHealthEffect
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureHealthEffect, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureHealthEffect, (void*)(&num));
		}
	}

	public unsafe static float adventureHungerEffect
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureHungerEffect, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureHungerEffect, (void*)(&num));
		}
	}

	public unsafe static float adventureHappinessEffect
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureHappinessEffect, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureHappinessEffect, (void*)(&num));
		}
	}

	public unsafe static float adventureHygieneEffect
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureHygieneEffect, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureHygieneEffect, (void*)(&num));
		}
	}

	public unsafe static float adventureObedienceEffect
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureObedienceEffect, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureObedienceEffect, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> adventurePrizes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> adventurePrizeBaseValues
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeBaseValues, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeBaseValues, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> adventureWorldRandomEventPrizes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureWorldRandomEventPrizes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureWorldRandomEventPrizes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> adventureWorldRandomEventPrizeBaseValues
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureWorldRandomEventPrizeBaseValues, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureWorldRandomEventPrizeBaseValues, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<WorldRandomEventType> adventureWorldRandomEventTypes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureWorldRandomEventTypes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<WorldRandomEventType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureWorldRandomEventTypes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> adventureWorldFakeRandomEventPrizes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureWorldFakeRandomEventPrizes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureWorldFakeRandomEventPrizes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> adventureWorldFakeRandomEventPrizeBaseValues
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureWorldFakeRandomEventPrizeBaseValues, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureWorldFakeRandomEventPrizeBaseValues, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<WorldFakeRandomEventType> adventureWorldFakeRandomEventTypes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureWorldFakeRandomEventTypes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<WorldFakeRandomEventType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureWorldFakeRandomEventTypes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static float adventurePrizeMultiplierHappinessAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeMultiplierHappinessAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeMultiplierHappinessAbove75, (void*)(&num));
		}
	}

	public unsafe static float adventurePrizeMultiplierHappinessBelow75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow75, (void*)(&num));
		}
	}

	public unsafe static float adventurePrizeMultiplierHappinessBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow50, (void*)(&num));
		}
	}

	public unsafe static float adventurePrizeMultiplierHappinessBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow25, (void*)(&num));
		}
	}

	public unsafe static float adventurePrizeMultiplierObedienceAbove75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeMultiplierObedienceAbove75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeMultiplierObedienceAbove75, (void*)(&num));
		}
	}

	public unsafe static float adventurePrizeMultiplierObedienceBelow75
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow75, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow75, (void*)(&num));
		}
	}

	public unsafe static float adventurePrizeMultiplierObedienceBelow50
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow50, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow50, (void*)(&num));
		}
	}

	public unsafe static float adventurePrizeMultiplierObedienceBelow25
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow25, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow25, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<double> adventurePrizeTimeMultipliers
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeTimeMultipliers, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeTimeMultipliers, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static long adventurePrizeOneLoopTicks
	{
		get
		{
			Unsafe.SkipInit(out long result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeOneLoopTicks, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeOneLoopTicks, (void*)(&num));
		}
	}

	public unsafe static int adventurePrizeOneLoopSeconds
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventurePrizeOneLoopSeconds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventurePrizeOneLoopSeconds, (void*)(&num));
		}
	}

	static PetConfigData()
	{
		Il2CppClassPointerStore<PetConfigData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PetConfigData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr);
		NativeFieldInfoPtr_isInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "isInited");
		NativeFieldInfoPtr_petsMaxCountInWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "petsMaxCountInWorld");
		NativeFieldInfoPtr_dogSmallPrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "dogSmallPrefabName");
		NativeFieldInfoPtr_dogMediumPrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "dogMediumPrefabName");
		NativeFieldInfoPtr_dogLargePrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "dogLargePrefabName");
		NativeFieldInfoPtr_catSmallPrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "catSmallPrefabName");
		NativeFieldInfoPtr_catMediumPrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "catMediumPrefabName");
		NativeFieldInfoPtr_catLargePrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "catLargePrefabName");
		NativeFieldInfoPtr_slimeSmallPrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "slimeSmallPrefabName");
		NativeFieldInfoPtr_slimeMediumPrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "slimeMediumPrefabName");
		NativeFieldInfoPtr_slimeLargePrefabName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "slimeLargePrefabName");
		NativeFieldInfoPtr_dogFoods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "dogFoods");
		NativeFieldInfoPtr_catFoods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "catFoods");
		NativeFieldInfoPtr_slimeFoods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "slimeFoods");
		NativeFieldInfoPtr_medicines = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "medicines");
		NativeFieldInfoPtr_minFreezeTimeInDays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "minFreezeTimeInDays");
		NativeFieldInfoPtr_maxFreezeTimeInDays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "maxFreezeTimeInDays");
		NativeFieldInfoPtr_freezeGemPricePerDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "freezeGemPricePerDay");
		NativeFieldInfoPtr_dogColorSortingOrderForUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "dogColorSortingOrderForUI");
		NativeFieldInfoPtr_catColorSortingOrderForUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "catColorSortingOrderForUI");
		NativeFieldInfoPtr_slimeColorSortingOrderForUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "slimeColorSortingOrderForUI");
		NativeFieldInfoPtr_adventureColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureColor");
		NativeFieldInfoPtr_dogColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "dogColors");
		NativeFieldInfoPtr_catColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "catColors");
		NativeFieldInfoPtr_slimeColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "slimeColors");
		NativeFieldInfoPtr_dogColorMultipliers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "dogColorMultipliers");
		NativeFieldInfoPtr_catColorMultipliers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "catColorMultipliers");
		NativeFieldInfoPtr_slimeColorMultipliers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "slimeColorMultipliers");
		NativeFieldInfoPtr_animationHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "animationHash");
		NativeFieldInfoPtr_totalExperienceAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "totalExperienceAmount");
		NativeFieldInfoPtr_smallPetLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "smallPetLevel");
		NativeFieldInfoPtr_mediumPetLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "mediumPetLevel");
		NativeFieldInfoPtr_largePetLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "largePetLevel");
		NativeFieldInfoPtr_experienceTopAndBottomLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "experienceTopAndBottomLimit");
		NativeFieldInfoPtr_experienceCanLevelUpLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "experienceCanLevelUpLimit");
		NativeFieldInfoPtr_petHealthValuesMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "petHealthValuesMin");
		NativeFieldInfoPtr_petHealthValuesMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "petHealthValuesMax");
		NativeFieldInfoPtr_statsAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsAbove75");
		NativeFieldInfoPtr_statsAbove50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsAbove50");
		NativeFieldInfoPtr_statsAbove25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsAbove25");
		NativeFieldInfoPtr_talkPossibilityAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "talkPossibilityAbove75");
		NativeFieldInfoPtr_talkPossibilityAbove50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "talkPossibilityAbove50");
		NativeFieldInfoPtr_talkPossibilityAbove25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "talkPossibilityAbove25");
		NativeFieldInfoPtr_talkPossibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "talkPossibility");
		NativeFieldInfoPtr_jumpPossibilityAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "jumpPossibilityAbove75");
		NativeFieldInfoPtr_jumpPossibilityAbove50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "jumpPossibilityAbove50");
		NativeFieldInfoPtr_jumpPossibilityAbove25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "jumpPossibilityAbove25");
		NativeFieldInfoPtr_jumpPossibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "jumpPossibility");
		NativeFieldInfoPtr_sleepPossibilityAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "sleepPossibilityAbove75");
		NativeFieldInfoPtr_sleepPossibilityAbove50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "sleepPossibilityAbove50");
		NativeFieldInfoPtr_sleepPossibilityAbove25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "sleepPossibilityAbove25");
		NativeFieldInfoPtr_sleepPossibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "sleepPossibility");
		NativeFieldInfoPtr_greetLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "greetLength");
		NativeFieldInfoPtr_statsUpdateCooldownTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateCooldownTicks");
		NativeFieldInfoPtr_statsUpdateCountPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateCountPerHour");
		NativeFieldInfoPtr_statsUpdateCooldownSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateCooldownSeconds");
		NativeFieldInfoPtr_statsUpdateHealthDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHealthDefault");
		NativeFieldInfoPtr_statsUpdateHungerDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHungerDefault");
		NativeFieldInfoPtr_statsUpdateHappinessDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessDefault");
		NativeFieldInfoPtr_statsUpdateHygieneDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHygieneDefault");
		NativeFieldInfoPtr_statsUpdateObedienceDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateObedienceDefault");
		NativeFieldInfoPtr_statsUpdateHealthHungerBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHealthHungerBelow50");
		NativeFieldInfoPtr_statsUpdateHealthHungerBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHealthHungerBelow25");
		NativeFieldInfoPtr_statsUpdateHealthHungerAt0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHealthHungerAt0");
		NativeFieldInfoPtr_statsUpdateHealthHygieneBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHealthHygieneBelow50");
		NativeFieldInfoPtr_statsUpdateHealthHygieneBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHealthHygieneBelow25");
		NativeFieldInfoPtr_statsUpdateHealthHygieneAt0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHealthHygieneAt0");
		NativeFieldInfoPtr_statsUpdateHealthSick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHealthSick");
		NativeFieldInfoPtr_statsUpdateHappinessHealthAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHealthAbove75");
		NativeFieldInfoPtr_statsUpdateHappinessHealthBelow75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHealthBelow75");
		NativeFieldInfoPtr_statsUpdateHappinessHealthBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHealthBelow50");
		NativeFieldInfoPtr_statsUpdateHappinessHealthBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHealthBelow25");
		NativeFieldInfoPtr_statsUpdateHappinessHealthAt0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHealthAt0");
		NativeFieldInfoPtr_statsUpdateHappinessHungerAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHungerAbove75");
		NativeFieldInfoPtr_statsUpdateHappinessHungerBelow75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHungerBelow75");
		NativeFieldInfoPtr_statsUpdateHappinessHungerBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHungerBelow50");
		NativeFieldInfoPtr_statsUpdateHappinessHungerBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHungerBelow25");
		NativeFieldInfoPtr_statsUpdateHappinessHungerAt0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHungerAt0");
		NativeFieldInfoPtr_statsUpdateHappinessHygieneAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHygieneAbove75");
		NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHygieneBelow75");
		NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHygieneBelow50");
		NativeFieldInfoPtr_statsUpdateHappinessHygieneBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHygieneBelow25");
		NativeFieldInfoPtr_statsUpdateHappinessHygieneAt0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessHygieneAt0");
		NativeFieldInfoPtr_statsUpdateHappinessSick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateHappinessSick");
		NativeFieldInfoPtr_statsUpdateObedienceHappinessBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateObedienceHappinessBelow50");
		NativeFieldInfoPtr_statsUpdateObedienceHappinessBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateObedienceHappinessBelow25");
		NativeFieldInfoPtr_statsUpdateObedienceHappinessAt0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateObedienceHappinessAt0");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessAbove75");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessBelow75");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessBelow50");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessBelow25");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessAt0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessAt0");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessAbove75Sick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessAbove75Sick");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow75Sick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessBelow75Sick");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow50Sick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessBelow50Sick");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessBelow25Sick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessBelow25Sick");
		NativeFieldInfoPtr_statsUpdateExperienceHappinessAt0Sick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "statsUpdateExperienceHappinessAt0Sick");
		NativeFieldInfoPtr_interactionFeedHygieneBasic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionFeedHygieneBasic");
		NativeFieldInfoPtr_interactionFeedHealthPremium = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionFeedHealthPremium");
		NativeFieldInfoPtr_interactionFeedHappinessPremium = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionFeedHappinessPremium");
		NativeFieldInfoPtr_interactionFeedFullHappiness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionFeedFullHappiness");
		NativeFieldInfoPtr_interactionFeedFullHealth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionFeedFullHealth");
		NativeFieldInfoPtr_interactionCleanHygiene = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionCleanHygiene");
		NativeFieldInfoPtr_interactionPetHappiness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionPetHappiness");
		NativeFieldInfoPtr_interactionPetHygiene = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionPetHygiene");
		NativeFieldInfoPtr_interactionPetCooldown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "interactionPetCooldown");
		NativeFieldInfoPtr_trainObedienceLeverageObedienceAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "trainObedienceLeverageObedienceAbove75");
		NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "trainObedienceLeverageObedienceBelow75");
		NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "trainObedienceLeverageObedienceBelow50");
		NativeFieldInfoPtr_trainObedienceLeverageObedienceBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "trainObedienceLeverageObedienceBelow25");
		NativeFieldInfoPtr_trainSuccessRateObedience0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "trainSuccessRateObedience0");
		NativeFieldInfoPtr_trainSuccessRateObedience100 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "trainSuccessRateObedience100");
		NativeFieldInfoPtr_trainCooldown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "trainCooldown");
		NativeFieldInfoPtr_sicknessDefaultPossibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "sicknessDefaultPossibility");
		NativeFieldInfoPtr_sicknessHygieneBelow50Possibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "sicknessHygieneBelow50Possibility");
		NativeFieldInfoPtr_sicknessHygieneBelow25Possibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "sicknessHygieneBelow25Possibility");
		NativeFieldInfoPtr_sicknessHygieneAt0Possibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "sicknessHygieneAt0Possibility");
		NativeFieldInfoPtr_adventureHungerLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureHungerLimit");
		NativeFieldInfoPtr_adventureDurationMinutes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureDurationMinutes");
		NativeFieldInfoPtr_adventureCooldownDurationMinutes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureCooldownDurationMinutes");
		NativeFieldInfoPtr_adventureHealthEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureHealthEffect");
		NativeFieldInfoPtr_adventureHungerEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureHungerEffect");
		NativeFieldInfoPtr_adventureHappinessEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureHappinessEffect");
		NativeFieldInfoPtr_adventureHygieneEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureHygieneEffect");
		NativeFieldInfoPtr_adventureObedienceEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureObedienceEffect");
		NativeFieldInfoPtr_adventurePrizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizes");
		NativeFieldInfoPtr_adventurePrizeBaseValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeBaseValues");
		NativeFieldInfoPtr_adventureWorldRandomEventPrizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureWorldRandomEventPrizes");
		NativeFieldInfoPtr_adventureWorldRandomEventPrizeBaseValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureWorldRandomEventPrizeBaseValues");
		NativeFieldInfoPtr_adventureWorldRandomEventTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureWorldRandomEventTypes");
		NativeFieldInfoPtr_adventureWorldFakeRandomEventPrizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureWorldFakeRandomEventPrizes");
		NativeFieldInfoPtr_adventureWorldFakeRandomEventPrizeBaseValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureWorldFakeRandomEventPrizeBaseValues");
		NativeFieldInfoPtr_adventureWorldFakeRandomEventTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventureWorldFakeRandomEventTypes");
		NativeFieldInfoPtr_adventurePrizeMultiplierHappinessAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeMultiplierHappinessAbove75");
		NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeMultiplierHappinessBelow75");
		NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeMultiplierHappinessBelow50");
		NativeFieldInfoPtr_adventurePrizeMultiplierHappinessBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeMultiplierHappinessBelow25");
		NativeFieldInfoPtr_adventurePrizeMultiplierObedienceAbove75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeMultiplierObedienceAbove75");
		NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow75 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeMultiplierObedienceBelow75");
		NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeMultiplierObedienceBelow50");
		NativeFieldInfoPtr_adventurePrizeMultiplierObedienceBelow25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeMultiplierObedienceBelow25");
		NativeFieldInfoPtr_adventurePrizeTimeMultipliers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeTimeMultipliers");
		NativeFieldInfoPtr_adventurePrizeOneLoopTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeOneLoopTicks");
		NativeFieldInfoPtr_adventurePrizeOneLoopSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, "adventurePrizeOneLoopSeconds");
		NativeMethodInfoPtr_InitPetConfigData_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677748);
		NativeMethodInfoPtr_GetPetPrefabName_Public_Static_String_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677749);
		NativeMethodInfoPtr_GetPetTypeByBlockType_Public_Static_AIPetType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677750);
		NativeMethodInfoPtr_IsBlockPet_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677751);
		NativeMethodInfoPtr_IsConsumableVirtualPet_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677752);
		NativeMethodInfoPtr_GetPetTypeByVirtualPetBlockType_Public_Static_AIPetType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677753);
		NativeMethodInfoPtr_GetPetBlockTypeByPetType_Public_Static_BlockType_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677754);
		NativeMethodInfoPtr_GetPetFoods_Public_Static_Il2CppStructArray_1_BlockType_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677755);
		NativeMethodInfoPtr_IsBlockPetFood_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677756);
		NativeMethodInfoPtr_GetPetMedicines_Public_Static_Il2CppStructArray_1_BlockType_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677757);
		NativeMethodInfoPtr_GetFreezePrice_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677758);
		NativeMethodInfoPtr_PetUnderstandTrainingCommand_Public_Static_Boolean_AIPetType_AIPetTrainingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677759);
		NativeMethodInfoPtr_GetColorMin_Public_Static_Int32_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677760);
		NativeMethodInfoPtr_GetColorMax_Public_Static_Int32_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677761);
		NativeMethodInfoPtr_GetPetColorSectionsCount_Public_Static_Int32_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677762);
		NativeMethodInfoPtr_GetDogColorCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677763);
		NativeMethodInfoPtr_GetCatColorCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677764);
		NativeMethodInfoPtr_GetSlimeColorCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677765);
		NativeMethodInfoPtr_GetPetColorSortingOrderForUI_Public_Static_Il2CppStructArray_1_Int32_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677766);
		NativeMethodInfoPtr_GetPetColor_Public_Static_Color_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677767);
		NativeMethodInfoPtr_GetPetColorMultiplier_Public_Static_Single_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677768);
		NativeMethodInfoPtr_GetDogColor_Public_Static_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677769);
		NativeMethodInfoPtr_GetCatColor_Public_Static_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677770);
		NativeMethodInfoPtr_GetSlimeColor_Public_Static_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677771);
		NativeMethodInfoPtr_GetDogColorMultiplier_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677772);
		NativeMethodInfoPtr_GetCatColorMultiplier_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677773);
		NativeMethodInfoPtr_GetSlimeColorMultiplier_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677774);
		NativeMethodInfoPtr_GetAnimationName_Public_Static_String_AIPetAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677775);
		NativeMethodInfoPtr_InitAnimationHash_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677776);
		NativeMethodInfoPtr_GetAnimationHash_Public_Static_Int32_AIPetAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677777);
		NativeMethodInfoPtr_GetPetUIAnimationCreate_Public_Static_AIPetAnimationNames_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677778);
		NativeMethodInfoPtr_GetPetUIAnimationSad_Public_Static_AIPetAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677779);
		NativeMethodInfoPtr_GetPetUIAnimationFreeze_Public_Static_AIPetAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677780);
		NativeMethodInfoPtr_GetPetUIAnimationNeutral_Public_Static_AIPetAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677781);
		NativeMethodInfoPtr_GetPetUIAnimationLevelUp_Public_Static_AIPetAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677782);
		NativeMethodInfoPtr_GetPetMaxExperienceLevel_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677783);
		NativeMethodInfoPtr_GetExperienceAmountInCurrentLevel_Public_Static_Double_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677784);
		NativeMethodInfoPtr_GetExperienceAmountFromCurrentLevelToNextLevel_Public_Static_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677785);
		NativeMethodInfoPtr_GetTotalExperienceAmountToLevel_Public_Static_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677786);
		NativeMethodInfoPtr_GetExperienceLevel_Public_Static_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677787);
		NativeMethodInfoPtr_ConvertStatsUpdateValue_Public_Static_Single_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677788);
		NativeMethodInfoPtr_GetAdventureDurationMinutes_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677789);
		NativeMethodInfoPtr_GetAdventureDurationTicks_Public_Static_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677790);
		NativeMethodInfoPtr_GetAdventureCooldownDurationTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677791);
		NativeMethodInfoPtr_GetAdventurePrizeTimeMultiplier_Public_Static_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetConfigData>.NativeClassPtr, 100677792);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251062, RefRangeEnd = 251064, XrefRangeStart = 251025, XrefRangeEnd = 251062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitPetConfigData()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitPetConfigData_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 251073, RefRangeEnd = 251083, XrefRangeStart = 251064, XrefRangeEnd = 251073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPetPrefabName(AIPetType aiPetType, int level)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiPetType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &level;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetPrefabName_Public_Static_String_AIPetType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe static AIPetType GetPetTypeByBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetTypeByBlockType_Public_Static_AIPetType_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsBlockPet(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockPet_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsConsumableVirtualPet(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsConsumableVirtualPet_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static AIPetType GetPetTypeByVirtualPetBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetTypeByVirtualPetBlockType_Public_Static_AIPetType_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static World.BlockType GetPetBlockTypeByPetType(AIPetType petType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&petType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetBlockTypeByPetType_Public_Static_BlockType_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 251090, RefRangeEnd = 251094, XrefRangeStart = 251083, XrefRangeEnd = 251090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<World.BlockType> GetPetFoods(AIPetType petType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&petType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetFoods_Public_Static_Il2CppStructArray_1_BlockType_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 251102, RefRangeEnd = 251105, XrefRangeStart = 251094, XrefRangeEnd = 251102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsBlockPetFood(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockPetFood_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251105, XrefRangeEnd = 251112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<World.BlockType> GetPetMedicines(AIPetType petType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&petType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetMedicines_Public_Static_Il2CppStructArray_1_BlockType_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251116, RefRangeEnd = 251118, XrefRangeStart = 251112, XrefRangeEnd = 251116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetFreezePrice(int timeInDays)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&timeInDays);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFreezePrice_Public_Static_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool PetUnderstandTrainingCommand(AIPetType petType, AIPetTrainingType aiPetTrainingType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&petType);
		*(AIPetTrainingType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &aiPetTrainingType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PetUnderstandTrainingCommand_Public_Static_Boolean_AIPetType_AIPetTrainingType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 57413, RefRangeEnd = 57414, XrefRangeStart = 57413, XrefRangeEnd = 57414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetColorMin(AIPetType petType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&petType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetColorMin_Public_Static_Int32_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251118, XrefRangeEnd = 251119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetColorMax(AIPetType petType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&petType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetColorMax_Public_Static_Int32_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int GetPetColorSectionsCount(AIPetType petType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&petType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetColorSectionsCount_Public_Static_Int32_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int GetDogColorCount()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDogColorCount_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int GetCatColorCount()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCatColorCount_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int GetSlimeColorCount()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSlimeColorCount_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251119, XrefRangeEnd = 251126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<int> GetPetColorSortingOrderForUI(AIPetType petType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&petType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetColorSortingOrderForUI_Public_Static_Il2CppStructArray_1_Int32_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 251157, RefRangeEnd = 251167, XrefRangeStart = 251126, XrefRangeEnd = 251157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Color GetPetColor(AIPetType petType, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&petType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetColor_Public_Static_Color_AIPetType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 251177, RefRangeEnd = 251187, XrefRangeStart = 251167, XrefRangeEnd = 251177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetPetColorMultiplier(AIPetType petType, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&petType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetColorMultiplier_Public_Static_Single_AIPetType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251187, XrefRangeEnd = 251193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Color GetDogColor(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDogColor_Public_Static_Color_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251193, XrefRangeEnd = 251199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Color GetCatColor(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCatColor_Public_Static_Color_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251199, XrefRangeEnd = 251205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Color GetSlimeColor(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSlimeColor_Public_Static_Color_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Color*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251205, XrefRangeEnd = 251211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetDogColorMultiplier(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDogColorMultiplier_Public_Static_Single_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251211, XrefRangeEnd = 251217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetCatColorMultiplier(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCatColorMultiplier_Public_Static_Single_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251217, XrefRangeEnd = 251223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetSlimeColorMultiplier(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSlimeColorMultiplier_Public_Static_Single_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251223, XrefRangeEnd = 251226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetAnimationName(AIPetAnimationNames animation)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&animation);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationName_Public_Static_String_AIPetAnimationNames_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251226, XrefRangeEnd = 251237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitAnimationHash()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAnimationHash_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 251246, RefRangeEnd = 251249, XrefRangeStart = 251237, XrefRangeEnd = 251246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetAnimationHash(AIPetAnimationNames animation)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&animation);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationHash_Public_Static_Int32_AIPetAnimationNames_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static AIPetAnimationNames GetPetUIAnimationCreate(AIPetType aiPetType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiPetType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetUIAnimationCreate_Public_Static_AIPetAnimationNames_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static AIPetAnimationNames GetPetUIAnimationSad()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetUIAnimationSad_Public_Static_AIPetAnimationNames_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static AIPetAnimationNames GetPetUIAnimationFreeze()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetUIAnimationFreeze_Public_Static_AIPetAnimationNames_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static AIPetAnimationNames GetPetUIAnimationNeutral()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetUIAnimationNeutral_Public_Static_AIPetAnimationNames_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static AIPetAnimationNames GetPetUIAnimationLevelUp()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetUIAnimationLevelUp_Public_Static_AIPetAnimationNames_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIPetAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 251253, RefRangeEnd = 251256, XrefRangeStart = 251249, XrefRangeEnd = 251253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPetMaxExperienceLevel()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetMaxExperienceLevel_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251260, RefRangeEnd = 251262, XrefRangeStart = 251256, XrefRangeEnd = 251260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static double GetExperienceAmountInCurrentLevel(int currentExperienceLevel, double experienceAmount)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&currentExperienceLevel);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &experienceAmount;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExperienceAmountInCurrentLevel_Public_Static_Double_Int32_Double_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 251267, RefRangeEnd = 251269, XrefRangeStart = 251262, XrefRangeEnd = 251267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static double GetExperienceAmountFromCurrentLevelToNextLevel(int currentExperienceLevel)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&currentExperienceLevel);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExperienceAmountFromCurrentLevelToNextLevel_Public_Static_Double_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 251275, RefRangeEnd = 251282, XrefRangeStart = 251269, XrefRangeEnd = 251275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static double GetTotalExperienceAmountToLevel(int experienceLevel)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&experienceLevel);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalExperienceAmountToLevel_Public_Static_Double_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(26)]
	[CachedScanResults(RefRangeStart = 251289, RefRangeEnd = 251315, XrefRangeStart = 251282, XrefRangeEnd = 251289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetExperienceLevel(double experienceAmount)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&experienceAmount);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExperienceLevel_Public_Static_Int32_Double_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float ConvertStatsUpdateValue(double seconds, double perHourValue)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&seconds);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &perHourValue;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertStatsUpdateValue_Public_Static_Single_Double_Double_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 251315, XrefRangeEnd = 251321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetAdventureDurationMinutes(int level)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&level);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventureDurationMinutes_Public_Static_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 251341, RefRangeEnd = 251349, XrefRangeStart = 251321, XrefRangeEnd = 251341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetAdventureDurationTicks(int level)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&level);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventureDurationTicks_Public_Static_Int64_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 251360, RefRangeEnd = 251363, XrefRangeStart = 251349, XrefRangeEnd = 251360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static long GetAdventureCooldownDurationTicks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventureCooldownDurationTicks_Public_Static_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 251369, RefRangeEnd = 251370, XrefRangeStart = 251363, XrefRangeEnd = 251369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static double GetAdventurePrizeTimeMultiplier(int level)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&level);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventurePrizeTimeMultiplier_Public_Static_Double_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public PetConfigData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
