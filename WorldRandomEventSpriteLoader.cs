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

public static class WorldRandomEventSpriteLoader : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_loadedSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_loadedPrefabs;

	private static readonly System.IntPtr NativeFieldInfoPtr_stPatricksStartSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_stPatricksEndSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerStartSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerEndSprites;

	private static readonly System.IntPtr NativeFieldInfoPtr_stPatricksAdRewardSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_stPatricksEventRewardSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_stPatricksMainMenuButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerAdRewardSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerEventRewardSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerMainMenuButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenMainMenuButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_superHeroMainMenuButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_PWanniversaryMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_PWanniversaryMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_valentinesMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_valentinesMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_chineseNewYearMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_chineseNewYearMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_stPatricksMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_stPatricksMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_marketMadnessMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_marketMadnessMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_easterEggHuntMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_easterEggHuntMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_xmasSnowflakesMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_xmasSnowflakesMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_friday13thMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_friday13thMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_petOwnersDayMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_petOwnersDayMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_fourthOfJulyMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_fourthOfJulyMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_fireworksMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_cincoDeMayoMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_cincoDeMayoMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_superHeroMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_superHeroMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_flowersOfSummerMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_flowersOfSummerMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_archaeologyBoostMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_archaeologyBoostMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_graffitiBoostMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_graffitiBoostMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_halloweenMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_thanksgivingMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_thanksgivingMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishTournamentMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishTournamentMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_valentinesDaySelfieMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_valentinesDaySelfieMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_treasureBoostMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_treasureBoostMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingPiranhaMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_fishingPiranhaMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherBossWraithMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_netherBossWraithMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_farmingFrenzyMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_farmingFrenzyMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanXPBoostMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanXPBoostMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_goneFishingMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_goneFishingMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionBoostMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_potionBoostMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_butterflySeasonMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_butterflySeasonMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanGemBoostMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_clanGemBoostMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_recycleEventMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_recycleEventMainMenuInfoPopupSprite1;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceDiscountEventMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_jetRaceDiscountEventMainMenuInfoPopupSprite1;

	private static readonly System.IntPtr NativeFieldInfoPtr_theBestSetMainMenuInfoButtonSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_theBestSetMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardSeasonMainMenuInfoPopupSprite;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadSprites_Public_Static_Il2CppReferenceArray_1_Sprite_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadSprite_Public_Static_Sprite_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventStartSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventEndSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadPrefab_Public_Static_GameObject_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UnloadCustomAssets_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventAdRewardSprite_Public_Static_Sprite_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventRewardHeaderSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_ClaimPopupType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventRewardSprite_Public_Static_Sprite_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventResultSprite_Public_Static_Sprite_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventMainMenuButtonSprite_Public_Static_Sprite_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventMainMenuInfoButtonSprite_Public_Static_Sprite_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadEventMainMenuInfoPopupImage_Public_Static_Sprite_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadFakeEventMainMenuInfoButtonSprite_Public_Static_Sprite_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadFakeEventMainMenuInfoPopupImage_Public_Static_Sprite_WorldFakeRandomEventType_0;

	public unsafe static Dictionary<string, Sprite> loadedSprites
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_loadedSprites, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, Sprite>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_loadedSprites, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<string, GameObject> loadedPrefabs
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_loadedPrefabs, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, GameObject>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_loadedPrefabs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Il2CppStringArray stPatricksStartSprites
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_stPatricksStartSprites, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_stPatricksStartSprites, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStringArray stPatricksEndSprites
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_stPatricksEndSprites, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_stPatricksEndSprites, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStringArray summerStartSprites
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_summerStartSprites, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_summerStartSprites, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStringArray summerEndSprites
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_summerEndSprites, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_summerEndSprites, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static string stPatricksAdRewardSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_stPatricksAdRewardSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_stPatricksAdRewardSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string stPatricksEventRewardSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_stPatricksEventRewardSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_stPatricksEventRewardSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string stPatricksMainMenuButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_stPatricksMainMenuButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_stPatricksMainMenuButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string summerAdRewardSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_summerAdRewardSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_summerAdRewardSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string summerEventRewardSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_summerEventRewardSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_summerEventRewardSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string summerMainMenuButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_summerMainMenuButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_summerMainMenuButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string halloweenMainMenuButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_halloweenMainMenuButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_halloweenMainMenuButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string superHeroMainMenuButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_superHeroMainMenuButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_superHeroMainMenuButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string PWanniversaryMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_PWanniversaryMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_PWanniversaryMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string PWanniversaryMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_PWanniversaryMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_PWanniversaryMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string valentinesMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_valentinesMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_valentinesMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string valentinesMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_valentinesMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_valentinesMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string chineseNewYearMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chineseNewYearMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chineseNewYearMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string chineseNewYearMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chineseNewYearMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chineseNewYearMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string stPatricksMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_stPatricksMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_stPatricksMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string stPatricksMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_stPatricksMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_stPatricksMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string marketMadnessMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_marketMadnessMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_marketMadnessMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string marketMadnessMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_marketMadnessMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_marketMadnessMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string easterEggHuntMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_easterEggHuntMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_easterEggHuntMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string easterEggHuntMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_easterEggHuntMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_easterEggHuntMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string xmasSnowflakesMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_xmasSnowflakesMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_xmasSnowflakesMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string xmasSnowflakesMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_xmasSnowflakesMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_xmasSnowflakesMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string friday13thMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_friday13thMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_friday13thMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string friday13thMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_friday13thMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_friday13thMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string petOwnersDayMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petOwnersDayMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petOwnersDayMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string petOwnersDayMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petOwnersDayMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petOwnersDayMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string fourthOfJulyMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fourthOfJulyMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fourthOfJulyMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string fourthOfJulyMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fourthOfJulyMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fourthOfJulyMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string fireworksMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fireworksMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fireworksMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string fireworksMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fireworksMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fireworksMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string cincoDeMayoMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cincoDeMayoMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cincoDeMayoMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string cincoDeMayoMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cincoDeMayoMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cincoDeMayoMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string superHeroMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_superHeroMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_superHeroMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string superHeroMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_superHeroMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_superHeroMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string summerMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_summerMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_summerMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string summerMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_summerMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_summerMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string flowersOfSummerMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_flowersOfSummerMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_flowersOfSummerMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string flowersOfSummerMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_flowersOfSummerMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_flowersOfSummerMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string archaeologyBoostMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_archaeologyBoostMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_archaeologyBoostMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string archaeologyBoostMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_archaeologyBoostMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_archaeologyBoostMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string graffitiBoostMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_graffitiBoostMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_graffitiBoostMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string graffitiBoostMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_graffitiBoostMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_graffitiBoostMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string halloweenMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_halloweenMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_halloweenMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string halloweenMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_halloweenMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_halloweenMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string thanksgivingMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_thanksgivingMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_thanksgivingMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string thanksgivingMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_thanksgivingMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_thanksgivingMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string fishTournamentMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishTournamentMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishTournamentMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string fishTournamentMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishTournamentMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishTournamentMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string valentinesDaySelfieMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_valentinesDaySelfieMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_valentinesDaySelfieMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string valentinesDaySelfieMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_valentinesDaySelfieMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_valentinesDaySelfieMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string treasureBoostMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_treasureBoostMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_treasureBoostMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string treasureBoostMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_treasureBoostMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_treasureBoostMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string fishingPiranhaMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishingPiranhaMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishingPiranhaMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string fishingPiranhaMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fishingPiranhaMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fishingPiranhaMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string netherBossWraithMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_netherBossWraithMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_netherBossWraithMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string netherBossWraithMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_netherBossWraithMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_netherBossWraithMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string farmingFrenzyMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_farmingFrenzyMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_farmingFrenzyMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string farmingFrenzyMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_farmingFrenzyMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_farmingFrenzyMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string clanXPBoostMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_clanXPBoostMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_clanXPBoostMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string clanXPBoostMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_clanXPBoostMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_clanXPBoostMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string goneFishingMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_goneFishingMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_goneFishingMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string goneFishingMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_goneFishingMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_goneFishingMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string potionBoostMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potionBoostMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potionBoostMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string potionBoostMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potionBoostMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potionBoostMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string butterflySeasonMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_butterflySeasonMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_butterflySeasonMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string butterflySeasonMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_butterflySeasonMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_butterflySeasonMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string clanGemBoostMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_clanGemBoostMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_clanGemBoostMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string clanGemBoostMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_clanGemBoostMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_clanGemBoostMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string recycleEventMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_recycleEventMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_recycleEventMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string recycleEventMainMenuInfoPopupSprite1
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_recycleEventMainMenuInfoPopupSprite1, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_recycleEventMainMenuInfoPopupSprite1, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string jetRaceDiscountEventMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jetRaceDiscountEventMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jetRaceDiscountEventMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string jetRaceDiscountEventMainMenuInfoPopupSprite1
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_jetRaceDiscountEventMainMenuInfoPopupSprite1, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_jetRaceDiscountEventMainMenuInfoPopupSprite1, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string theBestSetMainMenuInfoButtonSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_theBestSetMainMenuInfoButtonSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_theBestSetMainMenuInfoButtonSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string theBestSetMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_theBestSetMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_theBestSetMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string cardSeasonMainMenuInfoPopupSprite
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardSeasonMainMenuInfoPopupSprite, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardSeasonMainMenuInfoPopupSprite, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static WorldRandomEventSpriteLoader()
	{
		Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldRandomEventSpriteLoader");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr);
		NativeFieldInfoPtr_loadedSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "loadedSprites");
		NativeFieldInfoPtr_loadedPrefabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "loadedPrefabs");
		NativeFieldInfoPtr_stPatricksStartSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "stPatricksStartSprites");
		NativeFieldInfoPtr_stPatricksEndSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "stPatricksEndSprites");
		NativeFieldInfoPtr_summerStartSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "summerStartSprites");
		NativeFieldInfoPtr_summerEndSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "summerEndSprites");
		NativeFieldInfoPtr_stPatricksAdRewardSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "stPatricksAdRewardSprite");
		NativeFieldInfoPtr_stPatricksEventRewardSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "stPatricksEventRewardSprite");
		NativeFieldInfoPtr_stPatricksMainMenuButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "stPatricksMainMenuButtonSprite");
		NativeFieldInfoPtr_summerAdRewardSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "summerAdRewardSprite");
		NativeFieldInfoPtr_summerEventRewardSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "summerEventRewardSprite");
		NativeFieldInfoPtr_summerMainMenuButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "summerMainMenuButtonSprite");
		NativeFieldInfoPtr_halloweenMainMenuButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "halloweenMainMenuButtonSprite");
		NativeFieldInfoPtr_superHeroMainMenuButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "superHeroMainMenuButtonSprite");
		NativeFieldInfoPtr_PWanniversaryMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "PWanniversaryMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_PWanniversaryMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "PWanniversaryMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_valentinesMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "valentinesMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_valentinesMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "valentinesMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_chineseNewYearMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "chineseNewYearMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_chineseNewYearMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "chineseNewYearMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_stPatricksMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "stPatricksMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_stPatricksMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "stPatricksMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_marketMadnessMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "marketMadnessMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_marketMadnessMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "marketMadnessMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_easterEggHuntMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "easterEggHuntMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_easterEggHuntMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "easterEggHuntMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_xmasSnowflakesMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "xmasSnowflakesMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_xmasSnowflakesMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "xmasSnowflakesMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_friday13thMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "friday13thMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_friday13thMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "friday13thMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_petOwnersDayMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "petOwnersDayMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_petOwnersDayMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "petOwnersDayMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_fourthOfJulyMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "fourthOfJulyMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_fourthOfJulyMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "fourthOfJulyMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_fireworksMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "fireworksMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_fireworksMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "fireworksMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_cincoDeMayoMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "cincoDeMayoMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_cincoDeMayoMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "cincoDeMayoMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_superHeroMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "superHeroMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_superHeroMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "superHeroMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_summerMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "summerMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_summerMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "summerMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_flowersOfSummerMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "flowersOfSummerMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_flowersOfSummerMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "flowersOfSummerMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_archaeologyBoostMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "archaeologyBoostMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_archaeologyBoostMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "archaeologyBoostMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_graffitiBoostMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "graffitiBoostMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_graffitiBoostMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "graffitiBoostMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_halloweenMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "halloweenMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_halloweenMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "halloweenMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_thanksgivingMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "thanksgivingMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_thanksgivingMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "thanksgivingMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_fishTournamentMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "fishTournamentMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_fishTournamentMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "fishTournamentMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_valentinesDaySelfieMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "valentinesDaySelfieMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_valentinesDaySelfieMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "valentinesDaySelfieMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_treasureBoostMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "treasureBoostMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_treasureBoostMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "treasureBoostMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_fishingPiranhaMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "fishingPiranhaMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_fishingPiranhaMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "fishingPiranhaMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_netherBossWraithMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "netherBossWraithMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_netherBossWraithMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "netherBossWraithMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_farmingFrenzyMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "farmingFrenzyMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_farmingFrenzyMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "farmingFrenzyMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_clanXPBoostMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "clanXPBoostMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_clanXPBoostMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "clanXPBoostMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_goneFishingMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "goneFishingMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_goneFishingMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "goneFishingMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_potionBoostMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "potionBoostMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_potionBoostMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "potionBoostMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_butterflySeasonMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "butterflySeasonMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_butterflySeasonMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "butterflySeasonMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_clanGemBoostMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "clanGemBoostMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_clanGemBoostMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "clanGemBoostMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_recycleEventMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "recycleEventMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_recycleEventMainMenuInfoPopupSprite1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "recycleEventMainMenuInfoPopupSprite1");
		NativeFieldInfoPtr_jetRaceDiscountEventMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "jetRaceDiscountEventMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_jetRaceDiscountEventMainMenuInfoPopupSprite1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "jetRaceDiscountEventMainMenuInfoPopupSprite1");
		NativeFieldInfoPtr_theBestSetMainMenuInfoButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "theBestSetMainMenuInfoButtonSprite");
		NativeFieldInfoPtr_theBestSetMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "theBestSetMainMenuInfoPopupSprite");
		NativeFieldInfoPtr_cardSeasonMainMenuInfoPopupSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, "cardSeasonMainMenuInfoPopupSprite");
		NativeMethodInfoPtr_LoadSprites_Public_Static_Il2CppReferenceArray_1_Sprite_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693323);
		NativeMethodInfoPtr_LoadSprite_Public_Static_Sprite_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693324);
		NativeMethodInfoPtr_LoadEventStartSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693325);
		NativeMethodInfoPtr_LoadEventEndSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693326);
		NativeMethodInfoPtr_LoadPrefab_Public_Static_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693327);
		NativeMethodInfoPtr_UnloadCustomAssets_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693328);
		NativeMethodInfoPtr_LoadEventAdRewardSprite_Public_Static_Sprite_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693329);
		NativeMethodInfoPtr_LoadEventRewardHeaderSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_ClaimPopupType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693330);
		NativeMethodInfoPtr_LoadEventRewardSprite_Public_Static_Sprite_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693331);
		NativeMethodInfoPtr_LoadEventResultSprite_Public_Static_Sprite_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693332);
		NativeMethodInfoPtr_LoadEventMainMenuButtonSprite_Public_Static_Sprite_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693333);
		NativeMethodInfoPtr_LoadEventMainMenuInfoButtonSprite_Public_Static_Sprite_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693334);
		NativeMethodInfoPtr_LoadEventMainMenuInfoPopupImage_Public_Static_Sprite_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693335);
		NativeMethodInfoPtr_LoadFakeEventMainMenuInfoButtonSprite_Public_Static_Sprite_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693336);
		NativeMethodInfoPtr_LoadFakeEventMainMenuInfoPopupImage_Public_Static_Sprite_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldRandomEventSpriteLoader>.NativeClassPtr, 100693337);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 547588, RefRangeEnd = 547589, XrefRangeStart = 547546, XrefRangeEnd = 547588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<Sprite> LoadSprites(Il2CppStringArray spritePaths)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spritePaths);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadSprites_Public_Static_Il2CppReferenceArray_1_Sprite_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 547617, RefRangeEnd = 547633, XrefRangeStart = 547589, XrefRangeEnd = 547617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadSprite(string spritePath)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(spritePath);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadSprite_Public_Static_Sprite_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547633, XrefRangeEnd = 547634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<Sprite> LoadEventStartSprites(WorldRandomEventType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventStartSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547634, XrefRangeEnd = 547635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<Sprite> LoadEventEndSprites(WorldRandomEventType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventEndSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 547663, RefRangeEnd = 547665, XrefRangeStart = 547635, XrefRangeEnd = 547663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject LoadPrefab(string prefabPath)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(prefabPath);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadPrefab_Public_Static_GameObject_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 547702, RefRangeEnd = 547708, XrefRangeStart = 547665, XrefRangeEnd = 547702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void UnloadCustomAssets()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UnloadCustomAssets_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547708, XrefRangeEnd = 547709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadEventAdRewardSprite(WorldRandomEventType eventType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&eventType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventAdRewardSprite_Public_Static_Sprite_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547709, XrefRangeEnd = 547710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<Sprite> LoadEventRewardHeaderSprites(WorldRandomEventType eventType, WorldRandomEventRewardClaimUI.ClaimPopupType type = WorldRandomEventRewardClaimUI.ClaimPopupType.Claim)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&eventType);
		*(WorldRandomEventRewardClaimUI.ClaimPopupType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &type;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventRewardHeaderSprites_Public_Static_Il2CppReferenceArray_1_Sprite_WorldRandomEventType_ClaimPopupType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547710, XrefRangeEnd = 547711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadEventRewardSprite(WorldRandomEventType eventType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&eventType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventRewardSprite_Public_Static_Sprite_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547711, XrefRangeEnd = 547714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadEventResultSprite(WorldRandomEventType eventType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&eventType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventResultSprite_Public_Static_Sprite_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 547715, RefRangeEnd = 547716, XrefRangeStart = 547714, XrefRangeEnd = 547715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadEventMainMenuButtonSprite(WorldRandomEventType eventType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&eventType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventMainMenuButtonSprite_Public_Static_Sprite_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 547717, RefRangeEnd = 547719, XrefRangeStart = 547716, XrefRangeEnd = 547717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadEventMainMenuInfoButtonSprite(WorldRandomEventType eventType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&eventType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventMainMenuInfoButtonSprite_Public_Static_Sprite_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 547720, RefRangeEnd = 547721, XrefRangeStart = 547719, XrefRangeEnd = 547720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadEventMainMenuInfoPopupImage(WorldRandomEventType eventType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&eventType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadEventMainMenuInfoPopupImage_Public_Static_Sprite_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547721, XrefRangeEnd = 547722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadFakeEventMainMenuInfoButtonSprite(WorldFakeRandomEventType eventType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&eventType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadFakeEventMainMenuInfoButtonSprite_Public_Static_Sprite_WorldFakeRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547722, XrefRangeEnd = 547723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite LoadFakeEventMainMenuInfoPopupImage(WorldFakeRandomEventType eventType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&eventType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadFakeEventMainMenuInfoPopupImage_Public_Static_Sprite_WorldFakeRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	public WorldRandomEventSpriteLoader(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
