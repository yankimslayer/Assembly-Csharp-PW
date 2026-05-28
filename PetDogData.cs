using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Kernys.Bson;

public class PetDogData : WorldItemBase
{
	private static readonly IntPtr NativeFieldInfoPtr_ownerPlayerIDKey;

	private static readonly IntPtr NativeFieldInfoPtr_nameKey;

	private static readonly IntPtr NativeFieldInfoPtr_dateOfBirthTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_genderKey;

	private static readonly IntPtr NativeFieldInfoPtr_baseColorKey;

	private static readonly IntPtr NativeFieldInfoPtr_section1ColorKey;

	private static readonly IntPtr NativeFieldInfoPtr_section2ColorKey;

	private static readonly IntPtr NativeFieldInfoPtr_section3ColorKey;

	private static readonly IntPtr NativeFieldInfoPtr_section4ColorKey;

	private static readonly IntPtr NativeFieldInfoPtr_section5ColorKey;

	private static readonly IntPtr NativeFieldInfoPtr_offsetLastMapPointXFromHomeKey;

	private static readonly IntPtr NativeFieldInfoPtr_interactionTrainCounterKey;

	private static readonly IntPtr NativeFieldInfoPtr_adventureRandomizePrizeSeedKey;

	private static readonly IntPtr NativeFieldInfoPtr_totalAdventurePrizesCountKey;

	private static readonly IntPtr NativeFieldInfoPtr_happinessWhenAdventureStartedKey;

	private static readonly IntPtr NativeFieldInfoPtr_obedienceWhenAdventureStartedKey;

	private static readonly IntPtr NativeFieldInfoPtr_experienceAmountKey;

	private static readonly IntPtr NativeFieldInfoPtr_healthKey;

	private static readonly IntPtr NativeFieldInfoPtr_hungerKey;

	private static readonly IntPtr NativeFieldInfoPtr_happinessKey;

	private static readonly IntPtr NativeFieldInfoPtr_hygieneKey;

	private static readonly IntPtr NativeFieldInfoPtr_obedienceKey;

	private static readonly IntPtr NativeFieldInfoPtr_lastInteractionPetDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_lastInteractionTrainDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_sicknessStartDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_freezeStartDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_freezeEndDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_adventureStartDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_adventureCooldownStartDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_totalAdventureDateTimeTicksKey;

	private static readonly IntPtr NativeFieldInfoPtr_isAtAdventureKey;

	private static readonly IntPtr NativeFieldInfoPtr_ownerPlayerID;

	private static readonly IntPtr NativeFieldInfoPtr_name;

	private static readonly IntPtr NativeFieldInfoPtr_dateOfBirthTicks;

	private static readonly IntPtr NativeFieldInfoPtr_gender;

	private static readonly IntPtr NativeFieldInfoPtr_baseColor;

	private static readonly IntPtr NativeFieldInfoPtr_section1Color;

	private static readonly IntPtr NativeFieldInfoPtr_section2Color;

	private static readonly IntPtr NativeFieldInfoPtr_section3Color;

	private static readonly IntPtr NativeFieldInfoPtr_section4Color;

	private static readonly IntPtr NativeFieldInfoPtr_section5Color;

	private static readonly IntPtr NativeFieldInfoPtr_offsetLastMapPointXFromHome;

	private static readonly IntPtr NativeFieldInfoPtr_interactionTrainCounter;

	private static readonly IntPtr NativeFieldInfoPtr_adventureRandomizePrizeSeed;

	private static readonly IntPtr NativeFieldInfoPtr_totalAdventurePrizesCount;

	private static readonly IntPtr NativeFieldInfoPtr_happinessWhenAdventureStarted;

	private static readonly IntPtr NativeFieldInfoPtr_obedienceWhenAdventureStarted;

	private static readonly IntPtr NativeFieldInfoPtr_experienceAmount;

	private static readonly IntPtr NativeFieldInfoPtr_health;

	private static readonly IntPtr NativeFieldInfoPtr_hunger;

	private static readonly IntPtr NativeFieldInfoPtr_happiness;

	private static readonly IntPtr NativeFieldInfoPtr_hygiene;

	private static readonly IntPtr NativeFieldInfoPtr_obedience;

	private static readonly IntPtr NativeFieldInfoPtr_lastInteractionPetDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_lastInteractionTrainDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_sicknessStartDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_freezeStartDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_freezeEndDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_adventureStartDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_adventureCooldownStartDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_totalAdventureDateTimeTicks;

	private static readonly IntPtr NativeFieldInfoPtr_isAtAdventure;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_ClonePet_Public_Virtual_Final_New_Void_IPet_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetOwnerPlayerID_Public_Virtual_Final_New_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetDateOfBirthTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetGender_Public_Virtual_Final_New_Gender_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBaseColor_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSection1Color_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSection2Color_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSection3Color_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSection4Color_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSection5Color_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetOffsetLastMapPointXFromHome_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetInteractionTrainCounter_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAdventureRandomizePrizeSeed_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTotalAdventurePrizesCount_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetHappinessWhenAdventureStarted_Public_Virtual_Final_New_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetObedienceWhenAdventureStarted_Public_Virtual_Final_New_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetExperienceAmount_Public_Virtual_Final_New_Void_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetExperienceAmount_Public_Virtual_Final_New_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_ValidateHealthValues_Public_Virtual_Final_New_Double_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetHealth_Public_Virtual_Final_New_Void_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetHealth_Public_Virtual_Final_New_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_ValidateHealth_Public_Virtual_Final_New_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetHunger_Public_Virtual_Final_New_Void_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetHunger_Public_Virtual_Final_New_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_ValidateHunger_Public_Virtual_Final_New_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetHappiness_Public_Virtual_Final_New_Void_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetHappiness_Public_Virtual_Final_New_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_ValidateHappiness_Public_Virtual_Final_New_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetHygiene_Public_Virtual_Final_New_Void_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetHygiene_Public_Virtual_Final_New_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_ValidateHygiene_Public_Virtual_Final_New_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetObedience_Public_Virtual_Final_New_Void_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetObedience_Public_Virtual_Final_New_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_ValidateObedience_Public_Virtual_Final_New_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetLastInteractionPetDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetLastInteractionTrainDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetLastStatsUpdatedDateTimeTicks_Public_Virtual_Final_New_Void_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetLastStatsUpdatedDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetSicknessStartDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetFreezeStartDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetFreezeEndDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAdventureStartDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAdventureEndDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAdventureCooldownStartDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAdventureCooldownEndDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTotalAdventureDateTimeTicks_Public_Virtual_Final_New_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetIsAtAdventure_Public_Virtual_Final_New_Boolean_0;

	public unsafe static string ownerPlayerIDKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ownerPlayerIDKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ownerPlayerIDKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string nameKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_nameKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_nameKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dateOfBirthTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dateOfBirthTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dateOfBirthTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string genderKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_genderKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_genderKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string baseColorKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_baseColorKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_baseColorKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string section1ColorKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_section1ColorKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_section1ColorKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string section2ColorKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_section2ColorKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_section2ColorKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string section3ColorKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_section3ColorKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_section3ColorKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string section4ColorKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_section4ColorKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_section4ColorKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string section5ColorKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_section5ColorKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_section5ColorKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string offsetLastMapPointXFromHomeKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_offsetLastMapPointXFromHomeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_offsetLastMapPointXFromHomeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string interactionTrainCounterKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_interactionTrainCounterKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_interactionTrainCounterKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string adventureRandomizePrizeSeedKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureRandomizePrizeSeedKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureRandomizePrizeSeedKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string totalAdventurePrizesCountKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_totalAdventurePrizesCountKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_totalAdventurePrizesCountKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string happinessWhenAdventureStartedKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_happinessWhenAdventureStartedKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_happinessWhenAdventureStartedKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string obedienceWhenAdventureStartedKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_obedienceWhenAdventureStartedKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_obedienceWhenAdventureStartedKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string experienceAmountKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_experienceAmountKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_experienceAmountKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string healthKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_healthKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_healthKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string hungerKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hungerKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hungerKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string happinessKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_happinessKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_happinessKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string hygieneKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hygieneKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hygieneKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string obedienceKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_obedienceKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_obedienceKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string lastInteractionPetDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastInteractionPetDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastInteractionPetDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string lastInteractionTrainDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastInteractionTrainDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastInteractionTrainDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string lastStatsUpdatedDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string sicknessStartDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_sicknessStartDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_sicknessStartDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string freezeStartDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_freezeStartDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_freezeStartDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string freezeEndDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_freezeEndDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_freezeEndDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string adventureStartDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureStartDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureStartDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string adventureCooldownStartDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_adventureCooldownStartDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_adventureCooldownStartDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string totalAdventureDateTimeTicksKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_totalAdventureDateTimeTicksKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_totalAdventureDateTimeTicksKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string isAtAdventureKey
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isAtAdventureKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isAtAdventureKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string ownerPlayerID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ownerPlayerID);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ownerPlayerID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string name
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe long dateOfBirthTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dateOfBirthTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dateOfBirthTicks)) = num;
		}
	}

	public unsafe int gender
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender)) = num;
		}
	}

	public unsafe int baseColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_baseColor);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_baseColor)) = num;
		}
	}

	public unsafe int section1Color
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section1Color);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section1Color)) = num;
		}
	}

	public unsafe int section2Color
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section2Color);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section2Color)) = num;
		}
	}

	public unsafe int section3Color
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section3Color);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section3Color)) = num;
		}
	}

	public unsafe int section4Color
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section4Color);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section4Color)) = num;
		}
	}

	public unsafe int section5Color
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section5Color);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_section5Color)) = num;
		}
	}

	public unsafe int offsetLastMapPointXFromHome
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_offsetLastMapPointXFromHome);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_offsetLastMapPointXFromHome)) = num;
		}
	}

	public unsafe int interactionTrainCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_interactionTrainCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_interactionTrainCounter)) = num;
		}
	}

	public unsafe int adventureRandomizePrizeSeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adventureRandomizePrizeSeed);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adventureRandomizePrizeSeed)) = num;
		}
	}

	public unsafe int totalAdventurePrizesCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalAdventurePrizesCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalAdventurePrizesCount)) = num;
		}
	}

	public unsafe double happinessWhenAdventureStarted
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_happinessWhenAdventureStarted);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_happinessWhenAdventureStarted)) = num;
		}
	}

	public unsafe double obedienceWhenAdventureStarted
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_obedienceWhenAdventureStarted);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_obedienceWhenAdventureStarted)) = num;
		}
	}

	public unsafe double experienceAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_experienceAmount);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_experienceAmount)) = num;
		}
	}

	public unsafe double health
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_health);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_health)) = num;
		}
	}

	public unsafe double hunger
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hunger);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hunger)) = num;
		}
	}

	public unsafe double happiness
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_happiness);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_happiness)) = num;
		}
	}

	public unsafe double hygiene
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hygiene);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hygiene)) = num;
		}
	}

	public unsafe double obedience
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_obedience);
			return *(double*)num;
		}
		set
		{
			*(double*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_obedience)) = num;
		}
	}

	public unsafe long lastInteractionPetDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastInteractionPetDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastInteractionPetDateTimeTicks)) = num;
		}
	}

	public unsafe long lastInteractionTrainDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastInteractionTrainDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastInteractionTrainDateTimeTicks)) = num;
		}
	}

	public unsafe long lastStatsUpdatedDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicks)) = num;
		}
	}

	public unsafe long sicknessStartDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sicknessStartDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sicknessStartDateTimeTicks)) = num;
		}
	}

	public unsafe long freezeStartDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freezeStartDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freezeStartDateTimeTicks)) = num;
		}
	}

	public unsafe long freezeEndDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freezeEndDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_freezeEndDateTimeTicks)) = num;
		}
	}

	public unsafe long adventureStartDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adventureStartDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adventureStartDateTimeTicks)) = num;
		}
	}

	public unsafe long adventureCooldownStartDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adventureCooldownStartDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adventureCooldownStartDateTimeTicks)) = num;
		}
	}

	public unsafe long totalAdventureDateTimeTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalAdventureDateTimeTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalAdventureDateTimeTicks)) = num;
		}
	}

	public unsafe bool isAtAdventure
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAtAdventure);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isAtAdventure)) = flag;
		}
	}

	static PetDogData()
	{
		Il2CppClassPointerStore<PetDogData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PetDogData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PetDogData>.NativeClassPtr);
		NativeFieldInfoPtr_ownerPlayerIDKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "ownerPlayerIDKey");
		NativeFieldInfoPtr_nameKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "nameKey");
		NativeFieldInfoPtr_dateOfBirthTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "dateOfBirthTicksKey");
		NativeFieldInfoPtr_genderKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "genderKey");
		NativeFieldInfoPtr_baseColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "baseColorKey");
		NativeFieldInfoPtr_section1ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section1ColorKey");
		NativeFieldInfoPtr_section2ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section2ColorKey");
		NativeFieldInfoPtr_section3ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section3ColorKey");
		NativeFieldInfoPtr_section4ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section4ColorKey");
		NativeFieldInfoPtr_section5ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section5ColorKey");
		NativeFieldInfoPtr_offsetLastMapPointXFromHomeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "offsetLastMapPointXFromHomeKey");
		NativeFieldInfoPtr_interactionTrainCounterKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "interactionTrainCounterKey");
		NativeFieldInfoPtr_adventureRandomizePrizeSeedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "adventureRandomizePrizeSeedKey");
		NativeFieldInfoPtr_totalAdventurePrizesCountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "totalAdventurePrizesCountKey");
		NativeFieldInfoPtr_happinessWhenAdventureStartedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "happinessWhenAdventureStartedKey");
		NativeFieldInfoPtr_obedienceWhenAdventureStartedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "obedienceWhenAdventureStartedKey");
		NativeFieldInfoPtr_experienceAmountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "experienceAmountKey");
		NativeFieldInfoPtr_healthKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "healthKey");
		NativeFieldInfoPtr_hungerKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "hungerKey");
		NativeFieldInfoPtr_happinessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "happinessKey");
		NativeFieldInfoPtr_hygieneKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "hygieneKey");
		NativeFieldInfoPtr_obedienceKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "obedienceKey");
		NativeFieldInfoPtr_lastInteractionPetDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "lastInteractionPetDateTimeTicksKey");
		NativeFieldInfoPtr_lastInteractionTrainDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "lastInteractionTrainDateTimeTicksKey");
		NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "lastStatsUpdatedDateTimeTicksKey");
		NativeFieldInfoPtr_sicknessStartDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "sicknessStartDateTimeTicksKey");
		NativeFieldInfoPtr_freezeStartDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "freezeStartDateTimeTicksKey");
		NativeFieldInfoPtr_freezeEndDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "freezeEndDateTimeTicksKey");
		NativeFieldInfoPtr_adventureStartDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "adventureStartDateTimeTicksKey");
		NativeFieldInfoPtr_adventureCooldownStartDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "adventureCooldownStartDateTimeTicksKey");
		NativeFieldInfoPtr_totalAdventureDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "totalAdventureDateTimeTicksKey");
		NativeFieldInfoPtr_isAtAdventureKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "isAtAdventureKey");
		NativeFieldInfoPtr_ownerPlayerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "ownerPlayerID");
		NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "name");
		NativeFieldInfoPtr_dateOfBirthTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "dateOfBirthTicks");
		NativeFieldInfoPtr_gender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "gender");
		NativeFieldInfoPtr_baseColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "baseColor");
		NativeFieldInfoPtr_section1Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section1Color");
		NativeFieldInfoPtr_section2Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section2Color");
		NativeFieldInfoPtr_section3Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section3Color");
		NativeFieldInfoPtr_section4Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section4Color");
		NativeFieldInfoPtr_section5Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "section5Color");
		NativeFieldInfoPtr_offsetLastMapPointXFromHome = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "offsetLastMapPointXFromHome");
		NativeFieldInfoPtr_interactionTrainCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "interactionTrainCounter");
		NativeFieldInfoPtr_adventureRandomizePrizeSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "adventureRandomizePrizeSeed");
		NativeFieldInfoPtr_totalAdventurePrizesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "totalAdventurePrizesCount");
		NativeFieldInfoPtr_happinessWhenAdventureStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "happinessWhenAdventureStarted");
		NativeFieldInfoPtr_obedienceWhenAdventureStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "obedienceWhenAdventureStarted");
		NativeFieldInfoPtr_experienceAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "experienceAmount");
		NativeFieldInfoPtr_health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "health");
		NativeFieldInfoPtr_hunger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "hunger");
		NativeFieldInfoPtr_happiness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "happiness");
		NativeFieldInfoPtr_hygiene = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "hygiene");
		NativeFieldInfoPtr_obedience = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "obedience");
		NativeFieldInfoPtr_lastInteractionPetDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "lastInteractionPetDateTimeTicks");
		NativeFieldInfoPtr_lastInteractionTrainDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "lastInteractionTrainDateTimeTicks");
		NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "lastStatsUpdatedDateTimeTicks");
		NativeFieldInfoPtr_sicknessStartDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "sicknessStartDateTimeTicks");
		NativeFieldInfoPtr_freezeStartDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "freezeStartDateTimeTicks");
		NativeFieldInfoPtr_freezeEndDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "freezeEndDateTimeTicks");
		NativeFieldInfoPtr_adventureStartDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "adventureStartDateTimeTicks");
		NativeFieldInfoPtr_adventureCooldownStartDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "adventureCooldownStartDateTimeTicks");
		NativeFieldInfoPtr_totalAdventureDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "totalAdventureDateTimeTicks");
		NativeFieldInfoPtr_isAtAdventure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, "isAtAdventure");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669766);
		NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669767);
		NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669768);
		NativeMethodInfoPtr_ClonePet_Public_Virtual_Final_New_Void_IPet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669769);
		NativeMethodInfoPtr_GetOwnerPlayerID_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669770);
		NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669771);
		NativeMethodInfoPtr_GetDateOfBirthTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669772);
		NativeMethodInfoPtr_GetGender_Public_Virtual_Final_New_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669773);
		NativeMethodInfoPtr_GetBaseColor_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669774);
		NativeMethodInfoPtr_GetSection1Color_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669775);
		NativeMethodInfoPtr_GetSection2Color_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669776);
		NativeMethodInfoPtr_GetSection3Color_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669777);
		NativeMethodInfoPtr_GetSection4Color_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669778);
		NativeMethodInfoPtr_GetSection5Color_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669779);
		NativeMethodInfoPtr_GetOffsetLastMapPointXFromHome_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669780);
		NativeMethodInfoPtr_GetInteractionTrainCounter_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669781);
		NativeMethodInfoPtr_GetAdventureRandomizePrizeSeed_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669782);
		NativeMethodInfoPtr_GetTotalAdventurePrizesCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669783);
		NativeMethodInfoPtr_GetHappinessWhenAdventureStarted_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669784);
		NativeMethodInfoPtr_GetObedienceWhenAdventureStarted_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669785);
		NativeMethodInfoPtr_SetExperienceAmount_Public_Virtual_Final_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669786);
		NativeMethodInfoPtr_GetExperienceAmount_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669787);
		NativeMethodInfoPtr_ValidateHealthValues_Public_Virtual_Final_New_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669788);
		NativeMethodInfoPtr_SetHealth_Public_Virtual_Final_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669789);
		NativeMethodInfoPtr_GetHealth_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669790);
		NativeMethodInfoPtr_ValidateHealth_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669791);
		NativeMethodInfoPtr_SetHunger_Public_Virtual_Final_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669792);
		NativeMethodInfoPtr_GetHunger_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669793);
		NativeMethodInfoPtr_ValidateHunger_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669794);
		NativeMethodInfoPtr_SetHappiness_Public_Virtual_Final_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669795);
		NativeMethodInfoPtr_GetHappiness_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669796);
		NativeMethodInfoPtr_ValidateHappiness_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669797);
		NativeMethodInfoPtr_SetHygiene_Public_Virtual_Final_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669798);
		NativeMethodInfoPtr_GetHygiene_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669799);
		NativeMethodInfoPtr_ValidateHygiene_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669800);
		NativeMethodInfoPtr_SetObedience_Public_Virtual_Final_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669801);
		NativeMethodInfoPtr_GetObedience_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669802);
		NativeMethodInfoPtr_ValidateObedience_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669803);
		NativeMethodInfoPtr_GetLastInteractionPetDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669804);
		NativeMethodInfoPtr_GetLastInteractionTrainDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669805);
		NativeMethodInfoPtr_SetLastStatsUpdatedDateTimeTicks_Public_Virtual_Final_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669806);
		NativeMethodInfoPtr_GetLastStatsUpdatedDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669807);
		NativeMethodInfoPtr_GetSicknessStartDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669808);
		NativeMethodInfoPtr_GetFreezeStartDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669809);
		NativeMethodInfoPtr_GetFreezeEndDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669810);
		NativeMethodInfoPtr_GetAdventureStartDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669811);
		NativeMethodInfoPtr_GetAdventureEndDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669812);
		NativeMethodInfoPtr_GetAdventureCooldownStartDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669813);
		NativeMethodInfoPtr_GetAdventureCooldownEndDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669814);
		NativeMethodInfoPtr_GetTotalAdventureDateTimeTicks_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669815);
		NativeMethodInfoPtr_GetIsAtAdventure_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetDogData>.NativeClassPtr, 100669816);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84497, XrefRangeEnd = 84504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PetDogData(int itemId)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PetDogData>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&itemId);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84504, XrefRangeEnd = 84637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84637, XrefRangeEnd = 84863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetViaBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84863, XrefRangeEnd = 84934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void ClonePet(IPet pet)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pet);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClonePet_Public_Virtual_Final_New_Void_IPet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(732)]
	[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual string GetOwnerPlayerID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOwnerPlayerID_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 3104, RefRangeEnd = 3109, XrefRangeStart = 3104, XrefRangeEnd = 3109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual string GetName()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual long GetDateOfBirthTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDateOfBirthTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual PlayerData.Gender GetGender()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGender_Public_Virtual_Final_New_Gender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.Gender*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetBaseColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBaseColor_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetSection1Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection1Color_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetSection2Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection2Color_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetSection3Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection3Color_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetSection4Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection4Color_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetSection5Color()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSection5Color_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetOffsetLastMapPointXFromHome()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOffsetLastMapPointXFromHome_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetInteractionTrainCounter()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInteractionTrainCounter_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 14, RefRangeEnd = 29, XrefRangeStart = 14, XrefRangeEnd = 29, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual int GetAdventureRandomizePrizeSeed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventureRandomizePrizeSeed_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual int GetTotalAdventurePrizesCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalAdventurePrizesCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual double GetHappinessWhenAdventureStarted()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHappinessWhenAdventureStarted_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual double GetObedienceWhenAdventureStarted()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetObedienceWhenAdventureStarted_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual void SetExperienceAmount(double experience)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&experience);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetExperienceAmount_Public_Virtual_Final_New_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual double GetExperienceAmount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetExperienceAmount_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 84940, RefRangeEnd = 84945, XrefRangeStart = 84934, XrefRangeEnd = 84940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual double ValidateHealthValues(double value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateHealthValues_Public_Virtual_Final_New_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual void SetHealth(double value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetHealth_Public_Virtual_Final_New_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual double GetHealth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHealth_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84945, XrefRangeEnd = 84946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void ValidateHealth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateHealth_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetHunger(double value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetHunger_Public_Virtual_Final_New_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual double GetHunger()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHunger_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84946, XrefRangeEnd = 84947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void ValidateHunger()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateHunger_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetHappiness(double value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetHappiness_Public_Virtual_Final_New_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual double GetHappiness()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHappiness_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84947, XrefRangeEnd = 84948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void ValidateHappiness()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateHappiness_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetHygiene(double value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetHygiene_Public_Virtual_Final_New_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual double GetHygiene()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHygiene_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84948, XrefRangeEnd = 84949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void ValidateHygiene()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateHygiene_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetObedience(double value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetObedience_Public_Virtual_Final_New_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual double GetObedience()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetObedience_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84949, XrefRangeEnd = 84950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void ValidateObedience()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ValidateObedience_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual long GetLastInteractionPetDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastInteractionPetDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual long GetLastInteractionTrainDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastInteractionTrainDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual void SetLastStatsUpdatedDateTimeTicks(long value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLastStatsUpdatedDateTimeTicks_Public_Virtual_Final_New_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual long GetLastStatsUpdatedDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastStatsUpdatedDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual long GetSicknessStartDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSicknessStartDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual long GetFreezeStartDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFreezeStartDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual long GetFreezeEndDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFreezeEndDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual long GetAdventureStartDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventureStartDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84950, XrefRangeEnd = 84955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual long GetAdventureEndDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventureEndDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 84482, RefRangeEnd = 84493, XrefRangeStart = 84482, XrefRangeEnd = 84493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual long GetAdventureCooldownStartDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventureCooldownStartDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 84955, XrefRangeEnd = 84959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual long GetAdventureCooldownEndDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAdventureCooldownEndDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual long GetTotalAdventureDateTimeTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalAdventureDateTimeTicks_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool GetIsAtAdventure()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIsAtAdventure_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public PetDogData(IntPtr pointer)
		: base(pointer)
	{
	}
}
