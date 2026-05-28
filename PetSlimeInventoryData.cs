using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Kernys.Bson;

public class PetSlimeInventoryData : InventoryItemBase
{
	private static readonly System.IntPtr NativeFieldInfoPtr_ownerPlayerIDKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_nameKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_dateOfBirthTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_genderKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_baseColorKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_section1ColorKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_section2ColorKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_section3ColorKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_section4ColorKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_section5ColorKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_offsetLastMapPointXFromHomeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionTrainCounterKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureRandomizePrizeSeedKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalAdventurePrizesCountKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_happinessWhenAdventureStartedKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_obedienceWhenAdventureStartedKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_experienceAmountKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_healthKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_hungerKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_happinessKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_hygieneKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_obedienceKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastInteractionPetDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastInteractionTrainDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_sicknessStartDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_freezeStartDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_freezeEndDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureStartDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureCooldownStartDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalAdventureDateTimeTicksKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_isAtAdventureKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_ownerPlayerID;

	private static readonly System.IntPtr NativeFieldInfoPtr_name;

	private static readonly System.IntPtr NativeFieldInfoPtr_dateOfBirthTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_gender;

	private static readonly System.IntPtr NativeFieldInfoPtr_baseColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_section1Color;

	private static readonly System.IntPtr NativeFieldInfoPtr_section2Color;

	private static readonly System.IntPtr NativeFieldInfoPtr_section3Color;

	private static readonly System.IntPtr NativeFieldInfoPtr_section4Color;

	private static readonly System.IntPtr NativeFieldInfoPtr_section5Color;

	private static readonly System.IntPtr NativeFieldInfoPtr_offsetLastMapPointXFromHome;

	private static readonly System.IntPtr NativeFieldInfoPtr_interactionTrainCounter;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureRandomizePrizeSeed;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalAdventurePrizesCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_happinessWhenAdventureStarted;

	private static readonly System.IntPtr NativeFieldInfoPtr_obedienceWhenAdventureStarted;

	private static readonly System.IntPtr NativeFieldInfoPtr_experienceAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_health;

	private static readonly System.IntPtr NativeFieldInfoPtr_hunger;

	private static readonly System.IntPtr NativeFieldInfoPtr_happiness;

	private static readonly System.IntPtr NativeFieldInfoPtr_hygiene;

	private static readonly System.IntPtr NativeFieldInfoPtr_obedience;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastInteractionPetDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastInteractionTrainDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_sicknessStartDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_freezeStartDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_freezeEndDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureStartDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_adventureCooldownStartDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalAdventureDateTimeTicks;

	private static readonly System.IntPtr NativeFieldInfoPtr_isAtAdventure;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetName_Public_Virtual_Final_New_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetGender_Public_Virtual_Final_New_Void_Gender_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGender_Public_Virtual_Final_New_Gender_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetBaseColor_Public_Virtual_Final_New_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSection1Color_Public_Virtual_Final_New_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSection2Color_Public_Virtual_Final_New_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSection3Color_Public_Virtual_Final_New_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSection4Color_Public_Virtual_Final_New_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSection5Color_Public_Virtual_Final_New_Void_Int32_0;

	public unsafe static string ownerPlayerIDKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			Unsafe.SkipInit(out System.IntPtr intPtr);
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
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ownerPlayerID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string name
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_name)), IL2CPP.ManagedStringToIl2Cpp(text));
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

	static PetSlimeInventoryData()
	{
		Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PetSlimeInventoryData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr);
		NativeFieldInfoPtr_ownerPlayerIDKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "ownerPlayerIDKey");
		NativeFieldInfoPtr_nameKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "nameKey");
		NativeFieldInfoPtr_dateOfBirthTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "dateOfBirthTicksKey");
		NativeFieldInfoPtr_genderKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "genderKey");
		NativeFieldInfoPtr_baseColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "baseColorKey");
		NativeFieldInfoPtr_section1ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section1ColorKey");
		NativeFieldInfoPtr_section2ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section2ColorKey");
		NativeFieldInfoPtr_section3ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section3ColorKey");
		NativeFieldInfoPtr_section4ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section4ColorKey");
		NativeFieldInfoPtr_section5ColorKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section5ColorKey");
		NativeFieldInfoPtr_offsetLastMapPointXFromHomeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "offsetLastMapPointXFromHomeKey");
		NativeFieldInfoPtr_interactionTrainCounterKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "interactionTrainCounterKey");
		NativeFieldInfoPtr_adventureRandomizePrizeSeedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "adventureRandomizePrizeSeedKey");
		NativeFieldInfoPtr_totalAdventurePrizesCountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "totalAdventurePrizesCountKey");
		NativeFieldInfoPtr_happinessWhenAdventureStartedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "happinessWhenAdventureStartedKey");
		NativeFieldInfoPtr_obedienceWhenAdventureStartedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "obedienceWhenAdventureStartedKey");
		NativeFieldInfoPtr_experienceAmountKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "experienceAmountKey");
		NativeFieldInfoPtr_healthKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "healthKey");
		NativeFieldInfoPtr_hungerKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "hungerKey");
		NativeFieldInfoPtr_happinessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "happinessKey");
		NativeFieldInfoPtr_hygieneKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "hygieneKey");
		NativeFieldInfoPtr_obedienceKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "obedienceKey");
		NativeFieldInfoPtr_lastInteractionPetDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "lastInteractionPetDateTimeTicksKey");
		NativeFieldInfoPtr_lastInteractionTrainDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "lastInteractionTrainDateTimeTicksKey");
		NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "lastStatsUpdatedDateTimeTicksKey");
		NativeFieldInfoPtr_sicknessStartDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "sicknessStartDateTimeTicksKey");
		NativeFieldInfoPtr_freezeStartDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "freezeStartDateTimeTicksKey");
		NativeFieldInfoPtr_freezeEndDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "freezeEndDateTimeTicksKey");
		NativeFieldInfoPtr_adventureStartDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "adventureStartDateTimeTicksKey");
		NativeFieldInfoPtr_adventureCooldownStartDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "adventureCooldownStartDateTimeTicksKey");
		NativeFieldInfoPtr_totalAdventureDateTimeTicksKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "totalAdventureDateTimeTicksKey");
		NativeFieldInfoPtr_isAtAdventureKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "isAtAdventureKey");
		NativeFieldInfoPtr_ownerPlayerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "ownerPlayerID");
		NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "name");
		NativeFieldInfoPtr_dateOfBirthTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "dateOfBirthTicks");
		NativeFieldInfoPtr_gender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "gender");
		NativeFieldInfoPtr_baseColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "baseColor");
		NativeFieldInfoPtr_section1Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section1Color");
		NativeFieldInfoPtr_section2Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section2Color");
		NativeFieldInfoPtr_section3Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section3Color");
		NativeFieldInfoPtr_section4Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section4Color");
		NativeFieldInfoPtr_section5Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "section5Color");
		NativeFieldInfoPtr_offsetLastMapPointXFromHome = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "offsetLastMapPointXFromHome");
		NativeFieldInfoPtr_interactionTrainCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "interactionTrainCounter");
		NativeFieldInfoPtr_adventureRandomizePrizeSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "adventureRandomizePrizeSeed");
		NativeFieldInfoPtr_totalAdventurePrizesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "totalAdventurePrizesCount");
		NativeFieldInfoPtr_happinessWhenAdventureStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "happinessWhenAdventureStarted");
		NativeFieldInfoPtr_obedienceWhenAdventureStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "obedienceWhenAdventureStarted");
		NativeFieldInfoPtr_experienceAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "experienceAmount");
		NativeFieldInfoPtr_health = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "health");
		NativeFieldInfoPtr_hunger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "hunger");
		NativeFieldInfoPtr_happiness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "happiness");
		NativeFieldInfoPtr_hygiene = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "hygiene");
		NativeFieldInfoPtr_obedience = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "obedience");
		NativeFieldInfoPtr_lastInteractionPetDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "lastInteractionPetDateTimeTicks");
		NativeFieldInfoPtr_lastInteractionTrainDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "lastInteractionTrainDateTimeTicks");
		NativeFieldInfoPtr_lastStatsUpdatedDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "lastStatsUpdatedDateTimeTicks");
		NativeFieldInfoPtr_sicknessStartDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "sicknessStartDateTimeTicks");
		NativeFieldInfoPtr_freezeStartDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "freezeStartDateTimeTicks");
		NativeFieldInfoPtr_freezeEndDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "freezeEndDateTimeTicks");
		NativeFieldInfoPtr_adventureStartDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "adventureStartDateTimeTicks");
		NativeFieldInfoPtr_adventureCooldownStartDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "adventureCooldownStartDateTimeTicks");
		NativeFieldInfoPtr_totalAdventureDateTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "totalAdventureDateTimeTicks");
		NativeFieldInfoPtr_isAtAdventure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, "isAtAdventure");
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673322);
		NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673323);
		NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673324);
		NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673325);
		NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673326);
		NativeMethodInfoPtr_SetName_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673327);
		NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673328);
		NativeMethodInfoPtr_SetGender_Public_Virtual_Final_New_Void_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673329);
		NativeMethodInfoPtr_GetGender_Public_Virtual_Final_New_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673330);
		NativeMethodInfoPtr_SetBaseColor_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673331);
		NativeMethodInfoPtr_SetSection1Color_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673332);
		NativeMethodInfoPtr_SetSection2Color_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673333);
		NativeMethodInfoPtr_SetSection3Color_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673334);
		NativeMethodInfoPtr_SetSection4Color_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673335);
		NativeMethodInfoPtr_SetSection5Color_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr, 100673336);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126129, XrefRangeEnd = 126135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PetSlimeInventoryData()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PetSlimeInventoryData>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126135, XrefRangeEnd = 126268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126268, XrefRangeEnd = 126494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetViaBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126494, XrefRangeEnd = 126499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool Equals(Il2CppSystem.Object obj)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe override int GetHashCode()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(127)]
	[CachedScanResults(RefRangeStart = 6228, RefRangeEnd = 6355, XrefRangeStart = 6228, XrefRangeEnd = 6355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void SetName(string name)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetName_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(732)]
	[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual string GetName()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual void SetGender(PlayerData.Gender gender)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gender);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetGender_Public_Virtual_Final_New_Void_Gender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13, RefRangeEnd = 14, XrefRangeStart = 13, XrefRangeEnd = 14, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual PlayerData.Gender GetGender()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGender_Public_Virtual_Final_New_Gender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.Gender*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual void SetBaseColor(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetBaseColor_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetSection1Color(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSection1Color_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetSection2Color(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSection2Color_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetSection3Color(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSection3Color_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetSection4Color(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSection4Color_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual void SetSection5Color(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSection5Color_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PetSlimeInventoryData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
