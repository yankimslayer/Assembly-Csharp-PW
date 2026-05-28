using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using UnityEngine;

public static class TextManager : Il2CppSystem.Object
{
	public enum LanguageSelection
	{
		English,
		Finnish,
		Polish,
		Swedish,
		Spanish,
		German,
		French,
		Italian,
		Portuguese,
		Turkish,
		Indonesian,
		Debug,
		END_OF_THE_ENUM
	}

	public enum RichTextTags
	{
		Color,
		Bold
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_noLineBreakStart;

	private static readonly System.IntPtr NativeFieldInfoPtr_noLineBreakEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorStartChar;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorEndChar;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockTypeNames;

	private static readonly System.IntPtr NativeFieldInfoPtr_localizedEntries;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockDescriptionKeys;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockDescriptions;

	private static readonly System.IntPtr NativeFieldInfoPtr_tierBlockTypeLists;

	private static readonly System.IntPtr NativeFieldInfoPtr_nfi;

	private static readonly System.IntPtr NativeFieldInfoPtr_redOffColorTag;

	private static readonly System.IntPtr NativeFieldInfoPtr_richTextStartTags;

	private static readonly System.IntPtr NativeFieldInfoPtr_richTextEndTags;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitLocalizedEntries_Public_Static_Void_List_1_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddLocalizedEntry_Private_Static_Void_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitItemEntries_Public_Static_Void_List_1_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitItemDescriptions_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LocalizationKeyExists_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLocalizedText_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLocalizedTextFromMultipleKeys_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLocalizedTextFromMultipleKeys_Public_Static_String_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTimerStringFromMilliseconds_Public_Static_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTimerStringFromSeconds_Public_Static_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SeparateThousandsWithSpaces_Public_Static_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SeparateThousandsWithSpaces_Public_Static_String_Single_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsSystemLanguageSupported_Public_Static_Boolean_SystemLanguage_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLanguageFromSystemLanguage_Public_Static_LanguageSelection_SystemLanguage_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNativeLanguageName_Public_Static_String_LanguageSelection_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldNameByLanguageSelection_Public_Static_Void_byref_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrencyText_Public_Static_String_Currency_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIAPDescription_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIAPTitle_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IAPDescriptionLocalizationKeyExists_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IAPTitleLocalizationKeyExists_Public_Static_Boolean_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeName_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeOrSeedName_Public_Static_String_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeDescription_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemDirectionMenuBodyText_Internal_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemDirectionMenuTitleText_Internal_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddAdditionalDescriptionText_Public_Static_Void_InventoryKey_byref_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTotalTiers_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTierItems_Public_Static_List_1_BlockType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishSpeciesName_Public_Static_String_FishTypes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishSizeClassName_Public_Static_String_FishSizes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishSizeClassNameFull_Public_Static_String_FishSizes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRarityText_Public_Static_String_ShardRarity_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRarityText_Public_Static_String_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardColorRarityText_Public_Static_String_CardRarity_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardEditionText_Public_Static_String_CardEdition_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetShardRarity_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGenericItemRarityText_Public_Static_String_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGenericItemRarityText_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetButterflySignText_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPeoplesChoiceAwardText_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPocketGamerAwardText_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetYoutubeAwardText_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetScreenshotForbiddenText_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWotwSignText_Public_Static_String_ITrophy_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTrophyFishSignText_Public_Static_String_ITrophyFish_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTrophyFishingTournamentBabySignText_Public_Static_String_ITrophyFishingTournament_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTrophyFishingTournamentFishermanSignText_Public_Static_String_ITrophyFishingTournament_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTrophyFishingTournamentProSignText_Public_Static_String_ITrophyFishingTournament_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardSeasonsTrophySignText_Public_Static_String_ICardSeasonsTrophy_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRecyclerSignText_Public_Static_String_IRecycler_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignColorInventoryItemType_Private_Static_String_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetStorageSignText_Public_Static_String_IStorage_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDisplayBlockText_Public_Static_String_IDisplay_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDiplomaText_Public_Static_String_DiplomaData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemPackDesc_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFamiliarShopItemDescription_Private_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemPackItemProbabilityText_Public_Static_String_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemPackCategoryDesc_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemPackCategoryTitle_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemPackTitle_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRecallWarningText_Public_Static_String_BlockType_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetConsumableWarningText_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSelectFromInventoryTopic_Public_Static_String_ItemActionVerb_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSelectFromInventoryBody_Public_Static_String_ItemActionVerb_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAchievementTitle_Public_Static_String_Achievement_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldTagName_Public_Static_String_WorldTag_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDaySuffix_Public_Static_String_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMonthName_Public_Static_String_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMonthName_Public_Static_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOrderSuffix_Public_Static_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ParseTimespan_Public_Static_String_TimeSpan_Int32_Boolean_Boolean_Boolean_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNumberAsRomanNumeral_Public_Static_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAchievementDescription_Public_Static_String_Achievement_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVendorName_Public_Static_String_VendorNPCVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultSpeechTextForVendor_Public_Static_String_VendorNPCVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultSpeechTextForHelpBot_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPotionDescription_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWeaponBrokenText_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBuffTooltip_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCostumeTooltip_Public_Static_String_PlayerCostumeType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLunarNewYearAnimalString_Public_Static_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ElementToString_Public_Static_String_Elements_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetControlNameBasedOnKey_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInventoryMainCategoryTypeName_Public_Static_String_InventoryMainCategoryType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetInventorySubCategoryTypeName_Public_Static_String_InventorySubCategoryType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetUserIdentError_Public_Static_String_UserIdentState_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomFishingTip_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLureBestFor_Public_Static_String_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishingCupName_Public_Static_String_FishingTournamentType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishingTournamentShortRules_Public_Static_Il2CppStringArray_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishingTournamentFullRules_Public_Static_Il2CppStringArray_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPerkName_Public_Static_String_PerksType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPerkDescription_Public_Static_String_PerksType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetClanMemberRank_Public_Static_String_ClanMemberRank_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetClanMemberRankWithColor_Public_Static_String_ClanMemberRank_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetClanMemberRankRights_Public_Static_String_ClanMemberRank_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFactionText_Public_Static_String_ClanFaction_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetClanServerMessageLocalization_Public_Static_String_ClanEvent_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetTypeName_Public_Static_String_AIPetType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetColorSpotName_Public_Static_String_AIPetType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPetGenderText_Public_Static_String_AIPetType_Gender_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardRule_Public_Static_String_Card_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardLeagueName_Public_Static_String_CardLeagues_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerRank_Public_Static_String_PlayerRanks_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBiomeName_Public_Static_String_BasicWorldBiome_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRichTextStartTag_Private_Static_String_RichTextTags_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRichTextEndTag_Private_Static_String_RichTextTags_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddRichTextTag_Public_Static_String_RichTextTags_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLevelRequirementTextWithEmoji_Public_Static_String_BlockType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNetherLevelNameLocalizationKey_Public_Static_String_Int32_0;

	public unsafe static string noLineBreakStart
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_noLineBreakStart, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_noLineBreakStart, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string noLineBreakEnd
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_noLineBreakEnd, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_noLineBreakEnd, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static char colorStartChar
	{
		get
		{
			Unsafe.SkipInit(out char result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_colorStartChar, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_colorStartChar, (void*)(&c));
		}
	}

	public unsafe static char colorEndChar
	{
		get
		{
			Unsafe.SkipInit(out char result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_colorEndChar, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_colorEndChar, (void*)(&c));
		}
	}

	public unsafe static Dictionary<World.BlockType, string> blockTypeNames
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_blockTypeNames, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_blockTypeNames, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<string, string> localizedEntries
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_localizedEntries, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_localizedEntries, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<World.BlockType, string> blockDescriptionKeys
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_blockDescriptionKeys, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_blockDescriptionKeys, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<World.BlockType, string> blockDescriptions
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_blockDescriptions, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<World.BlockType, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_blockDescriptions, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Il2CppReferenceArray<List<World.BlockType>> tierBlockTypeLists
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tierBlockTypeLists, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<World.BlockType>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tierBlockTypeLists, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static NumberFormatInfo nfi
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_nfi, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<NumberFormatInfo>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_nfi, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)numberFormatInfo));
		}
	}

	public unsafe static Color redOffColorTag
	{
		get
		{
			Unsafe.SkipInit(out Color result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_redOffColorTag, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_redOffColorTag, (void*)(&color));
		}
	}

	public unsafe static Il2CppStringArray richTextStartTags
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_richTextStartTags, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_richTextStartTags, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStringArray richTextEndTags
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_richTextEndTags, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_richTextEndTags, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static TextManager()
	{
		Il2CppClassPointerStore<TextManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TextManager");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextManager>.NativeClassPtr);
		NativeFieldInfoPtr_noLineBreakStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "noLineBreakStart");
		NativeFieldInfoPtr_noLineBreakEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "noLineBreakEnd");
		NativeFieldInfoPtr_colorStartChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "colorStartChar");
		NativeFieldInfoPtr_colorEndChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "colorEndChar");
		NativeFieldInfoPtr_blockTypeNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "blockTypeNames");
		NativeFieldInfoPtr_localizedEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "localizedEntries");
		NativeFieldInfoPtr_blockDescriptionKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "blockDescriptionKeys");
		NativeFieldInfoPtr_blockDescriptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "blockDescriptions");
		NativeFieldInfoPtr_tierBlockTypeLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "tierBlockTypeLists");
		NativeFieldInfoPtr_nfi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "nfi");
		NativeFieldInfoPtr_redOffColorTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "redOffColorTag");
		NativeFieldInfoPtr_richTextStartTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "richTextStartTags");
		NativeFieldInfoPtr_richTextEndTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextManager>.NativeClassPtr, "richTextEndTags");
		NativeMethodInfoPtr_InitLocalizedEntries_Public_Static_Void_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676093);
		NativeMethodInfoPtr_AddLocalizedEntry_Private_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676094);
		NativeMethodInfoPtr_InitItemEntries_Public_Static_Void_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676095);
		NativeMethodInfoPtr_InitItemDescriptions_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676096);
		NativeMethodInfoPtr_LocalizationKeyExists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676097);
		NativeMethodInfoPtr_GetLocalizedText_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676098);
		NativeMethodInfoPtr_GetLocalizedTextFromMultipleKeys_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676099);
		NativeMethodInfoPtr_GetLocalizedTextFromMultipleKeys_Public_Static_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676100);
		NativeMethodInfoPtr_GetTimerStringFromMilliseconds_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676101);
		NativeMethodInfoPtr_GetTimerStringFromSeconds_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676102);
		NativeMethodInfoPtr_SeparateThousandsWithSpaces_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676103);
		NativeMethodInfoPtr_SeparateThousandsWithSpaces_Public_Static_String_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676104);
		NativeMethodInfoPtr_IsSystemLanguageSupported_Public_Static_Boolean_SystemLanguage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676105);
		NativeMethodInfoPtr_GetLanguageFromSystemLanguage_Public_Static_LanguageSelection_SystemLanguage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676106);
		NativeMethodInfoPtr_GetNativeLanguageName_Public_Static_String_LanguageSelection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676107);
		NativeMethodInfoPtr_GetWorldNameByLanguageSelection_Public_Static_Void_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676108);
		NativeMethodInfoPtr_GetCurrencyText_Public_Static_String_Currency_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676109);
		NativeMethodInfoPtr_GetIAPDescription_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676110);
		NativeMethodInfoPtr_GetIAPTitle_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676111);
		NativeMethodInfoPtr_IAPDescriptionLocalizationKeyExists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676112);
		NativeMethodInfoPtr_IAPTitleLocalizationKeyExists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676113);
		NativeMethodInfoPtr_GetBlockTypeName_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676114);
		NativeMethodInfoPtr_GetBlockTypeOrSeedName_Public_Static_String_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676115);
		NativeMethodInfoPtr_GetBlockTypeDescription_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676116);
		NativeMethodInfoPtr_GetItemDirectionMenuBodyText_Internal_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676117);
		NativeMethodInfoPtr_GetItemDirectionMenuTitleText_Internal_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676118);
		NativeMethodInfoPtr_AddAdditionalDescriptionText_Public_Static_Void_InventoryKey_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676119);
		NativeMethodInfoPtr_GetTotalTiers_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676120);
		NativeMethodInfoPtr_GetTierItems_Public_Static_List_1_BlockType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676121);
		NativeMethodInfoPtr_GetFishSpeciesName_Public_Static_String_FishTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676122);
		NativeMethodInfoPtr_GetFishSizeClassName_Public_Static_String_FishSizes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676123);
		NativeMethodInfoPtr_GetFishSizeClassNameFull_Public_Static_String_FishSizes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676124);
		NativeMethodInfoPtr_GetRarityText_Public_Static_String_ShardRarity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676125);
		NativeMethodInfoPtr_GetRarityText_Public_Static_String_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676126);
		NativeMethodInfoPtr_GetCardColorRarityText_Public_Static_String_CardRarity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676127);
		NativeMethodInfoPtr_GetCardEditionText_Public_Static_String_CardEdition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676128);
		NativeMethodInfoPtr_GetShardRarity_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676129);
		NativeMethodInfoPtr_GetGenericItemRarityText_Public_Static_String_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676130);
		NativeMethodInfoPtr_GetGenericItemRarityText_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676131);
		NativeMethodInfoPtr_GetButterflySignText_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676132);
		NativeMethodInfoPtr_GetPeoplesChoiceAwardText_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676133);
		NativeMethodInfoPtr_GetPocketGamerAwardText_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676134);
		NativeMethodInfoPtr_GetYoutubeAwardText_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676135);
		NativeMethodInfoPtr_GetScreenshotForbiddenText_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676136);
		NativeMethodInfoPtr_GetWotwSignText_Public_Static_String_ITrophy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676137);
		NativeMethodInfoPtr_GetTrophyFishSignText_Public_Static_String_ITrophyFish_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676138);
		NativeMethodInfoPtr_GetTrophyFishingTournamentBabySignText_Public_Static_String_ITrophyFishingTournament_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676139);
		NativeMethodInfoPtr_GetTrophyFishingTournamentFishermanSignText_Public_Static_String_ITrophyFishingTournament_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676140);
		NativeMethodInfoPtr_GetTrophyFishingTournamentProSignText_Public_Static_String_ITrophyFishingTournament_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676141);
		NativeMethodInfoPtr_GetCardSeasonsTrophySignText_Public_Static_String_ICardSeasonsTrophy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676142);
		NativeMethodInfoPtr_GetRecyclerSignText_Public_Static_String_IRecycler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676143);
		NativeMethodInfoPtr_GetSignColorInventoryItemType_Private_Static_String_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676144);
		NativeMethodInfoPtr_GetStorageSignText_Public_Static_String_IStorage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676145);
		NativeMethodInfoPtr_GetDisplayBlockText_Public_Static_String_IDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676146);
		NativeMethodInfoPtr_GetDiplomaText_Public_Static_String_DiplomaData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676147);
		NativeMethodInfoPtr_GetItemPackDesc_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676148);
		NativeMethodInfoPtr_GetFamiliarShopItemDescription_Private_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676149);
		NativeMethodInfoPtr_GetItemPackItemProbabilityText_Public_Static_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676150);
		NativeMethodInfoPtr_GetItemPackCategoryDesc_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676151);
		NativeMethodInfoPtr_GetItemPackCategoryTitle_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676152);
		NativeMethodInfoPtr_GetItemPackTitle_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676153);
		NativeMethodInfoPtr_GetRecallWarningText_Public_Static_String_BlockType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676154);
		NativeMethodInfoPtr_GetConsumableWarningText_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676155);
		NativeMethodInfoPtr_GetSelectFromInventoryTopic_Public_Static_String_ItemActionVerb_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676156);
		NativeMethodInfoPtr_GetSelectFromInventoryBody_Public_Static_String_ItemActionVerb_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676157);
		NativeMethodInfoPtr_GetAchievementTitle_Public_Static_String_Achievement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676158);
		NativeMethodInfoPtr_GetWorldTagName_Public_Static_String_WorldTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676159);
		NativeMethodInfoPtr_GetDaySuffix_Public_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676160);
		NativeMethodInfoPtr_GetMonthName_Public_Static_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676161);
		NativeMethodInfoPtr_GetMonthName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676162);
		NativeMethodInfoPtr_GetOrderSuffix_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676163);
		NativeMethodInfoPtr_ParseTimespan_Public_Static_String_TimeSpan_Int32_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676164);
		NativeMethodInfoPtr_GetNumberAsRomanNumeral_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676165);
		NativeMethodInfoPtr_GetAchievementDescription_Public_Static_String_Achievement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676166);
		NativeMethodInfoPtr_GetVendorName_Public_Static_String_VendorNPCVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676167);
		NativeMethodInfoPtr_GetDefaultSpeechTextForVendor_Public_Static_String_VendorNPCVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676168);
		NativeMethodInfoPtr_GetDefaultSpeechTextForHelpBot_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676169);
		NativeMethodInfoPtr_GetPotionDescription_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676170);
		NativeMethodInfoPtr_GetWeaponBrokenText_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676171);
		NativeMethodInfoPtr_GetBuffTooltip_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676172);
		NativeMethodInfoPtr_GetCostumeTooltip_Public_Static_String_PlayerCostumeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676173);
		NativeMethodInfoPtr_GetLunarNewYearAnimalString_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676174);
		NativeMethodInfoPtr_ElementToString_Public_Static_String_Elements_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676175);
		NativeMethodInfoPtr_GetControlNameBasedOnKey_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676176);
		NativeMethodInfoPtr_GetInventoryMainCategoryTypeName_Public_Static_String_InventoryMainCategoryType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676177);
		NativeMethodInfoPtr_GetInventorySubCategoryTypeName_Public_Static_String_InventorySubCategoryType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676178);
		NativeMethodInfoPtr_GetUserIdentError_Public_Static_String_UserIdentState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676179);
		NativeMethodInfoPtr_GetRandomFishingTip_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676180);
		NativeMethodInfoPtr_GetLureBestFor_Public_Static_String_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676181);
		NativeMethodInfoPtr_GetFishingCupName_Public_Static_String_FishingTournamentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676182);
		NativeMethodInfoPtr_GetFishingTournamentShortRules_Public_Static_Il2CppStringArray_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676183);
		NativeMethodInfoPtr_GetFishingTournamentFullRules_Public_Static_Il2CppStringArray_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676184);
		NativeMethodInfoPtr_GetPerkName_Public_Static_String_PerksType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676185);
		NativeMethodInfoPtr_GetPerkDescription_Public_Static_String_PerksType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676186);
		NativeMethodInfoPtr_GetClanMemberRank_Public_Static_String_ClanMemberRank_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676187);
		NativeMethodInfoPtr_GetClanMemberRankWithColor_Public_Static_String_ClanMemberRank_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676188);
		NativeMethodInfoPtr_GetClanMemberRankRights_Public_Static_String_ClanMemberRank_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676189);
		NativeMethodInfoPtr_GetFactionText_Public_Static_String_ClanFaction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676190);
		NativeMethodInfoPtr_GetClanServerMessageLocalization_Public_Static_String_ClanEvent_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676191);
		NativeMethodInfoPtr_GetPetTypeName_Public_Static_String_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676192);
		NativeMethodInfoPtr_GetPetColorSpotName_Public_Static_String_AIPetType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676193);
		NativeMethodInfoPtr_GetPetGenderText_Public_Static_String_AIPetType_Gender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676194);
		NativeMethodInfoPtr_GetCardRule_Public_Static_String_Card_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676195);
		NativeMethodInfoPtr_GetCardLeagueName_Public_Static_String_CardLeagues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676196);
		NativeMethodInfoPtr_GetPlayerRank_Public_Static_String_PlayerRanks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676197);
		NativeMethodInfoPtr_GetBiomeName_Public_Static_String_BasicWorldBiome_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676198);
		NativeMethodInfoPtr_GetRichTextStartTag_Private_Static_String_RichTextTags_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676199);
		NativeMethodInfoPtr_GetRichTextEndTag_Private_Static_String_RichTextTags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676200);
		NativeMethodInfoPtr_AddRichTextTag_Public_Static_String_RichTextTags_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676201);
		NativeMethodInfoPtr_GetLevelRequirementTextWithEmoji_Public_Static_String_BlockType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676202);
		NativeMethodInfoPtr_GetNetherLevelNameLocalizationKey_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextManager>.NativeClassPtr, 100676203);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 194756, RefRangeEnd = 194757, XrefRangeStart = 194719, XrefRangeEnd = 194756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitLocalizedEntries(List<string> newEntries)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newEntries);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitLocalizedEntries_Public_Static_Void_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 194798, RefRangeEnd = 194799, XrefRangeStart = 194757, XrefRangeEnd = 194798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddLocalizedEntry(string key, string rawEntry)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(rawEntry);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddLocalizedEntry_Private_Static_Void_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 194891, RefRangeEnd = 194892, XrefRangeStart = 194799, XrefRangeEnd = 194891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitItemEntries(List<string> newEntries)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newEntries);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitItemEntries_Public_Static_Void_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 194959, RefRangeEnd = 194960, XrefRangeStart = 194892, XrefRangeEnd = 194959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitItemDescriptions()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitItemDescriptions_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 194967, RefRangeEnd = 194971, XrefRangeStart = 194960, XrefRangeEnd = 194967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool LocalizationKeyExists(string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LocalizationKeyExists_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3723)]
	[CachedScanResults(RefRangeStart = 194979, RefRangeEnd = 198702, XrefRangeStart = 194971, XrefRangeEnd = 194979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLocalizedText(string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLocalizedText_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 198707, RefRangeEnd = 198709, XrefRangeStart = 198702, XrefRangeEnd = 198707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLocalizedTextFromMultipleKeys(string key)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLocalizedTextFromMultipleKeys_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 198736, RefRangeEnd = 198742, XrefRangeStart = 198709, XrefRangeEnd = 198736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLocalizedTextFromMultipleKeys(Il2CppStringArray keys)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)keys);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLocalizedTextFromMultipleKeys_Public_Static_String_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 198755, RefRangeEnd = 198759, XrefRangeStart = 198742, XrefRangeEnd = 198755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTimerStringFromMilliseconds(int milliseconds)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&milliseconds);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTimerStringFromMilliseconds_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 198773, RefRangeEnd = 198775, XrefRangeStart = 198759, XrefRangeEnd = 198773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTimerStringFromSeconds(int seconds)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&seconds);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTimerStringFromSeconds_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(230)]
	[CachedScanResults(RefRangeStart = 198796, RefRangeEnd = 199026, XrefRangeStart = 198775, XrefRangeEnd = 198796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string SeparateThousandsWithSpaces(int src)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&src);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SeparateThousandsWithSpaces_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 199052, RefRangeEnd = 199060, XrefRangeStart = 199026, XrefRangeEnd = 199052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string SeparateThousandsWithSpaces(float src, bool decimals = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&src);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &decimals;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SeparateThousandsWithSpaces_Public_Static_String_Single_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsSystemLanguageSupported(SystemLanguage systemLanguage)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&systemLanguage);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsSystemLanguageSupported_Public_Static_Boolean_SystemLanguage_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static LanguageSelection GetLanguageFromSystemLanguage(SystemLanguage systemLanguage)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&systemLanguage);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLanguageFromSystemLanguage_Public_Static_LanguageSelection_SystemLanguage_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(LanguageSelection*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 199126, RefRangeEnd = 199128, XrefRangeStart = 199060, XrefRangeEnd = 199126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetNativeLanguageName(LanguageSelection languageSelection)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&languageSelection);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNativeLanguageName_Public_Static_String_LanguageSelection_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 199157, RefRangeEnd = 199159, XrefRangeStart = 199128, XrefRangeEnd = 199157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GetWorldNameByLanguageSelection(ref string worldName)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		System.IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(worldName);
		*ptr = (nint)(&intPtr);
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldNameByLanguageSelection_Public_Static_Void_byref_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		worldName = IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 199180, RefRangeEnd = 199193, XrefRangeStart = 199159, XrefRangeEnd = 199180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCurrencyText(PlayerData.Currency c, int amount)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&c);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrencyText_Public_Static_String_Currency_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 199202, RefRangeEnd = 199206, XrefRangeStart = 199193, XrefRangeEnd = 199202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetIAPDescription(string sku)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIAPDescription_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 199215, RefRangeEnd = 199216, XrefRangeStart = 199206, XrefRangeEnd = 199215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetIAPTitle(string sku)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIAPTitle_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 199225, RefRangeEnd = 199226, XrefRangeStart = 199216, XrefRangeEnd = 199225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IAPDescriptionLocalizationKeyExists(string sku)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IAPDescriptionLocalizationKeyExists_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 199235, RefRangeEnd = 199236, XrefRangeStart = 199226, XrefRangeEnd = 199235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IAPTitleLocalizationKeyExists(string sku)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IAPTitleLocalizationKeyExists_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(220)]
	[CachedScanResults(RefRangeStart = 199246, RefRangeEnd = 199466, XrefRangeStart = 199236, XrefRangeEnd = 199246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBlockTypeName(World.BlockType bt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&bt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeName_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(74)]
	[CachedScanResults(RefRangeStart = 199490, RefRangeEnd = 199564, XrefRangeStart = 199466, XrefRangeEnd = 199490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBlockTypeOrSeedName(PlayerData.InventoryKey ik)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeOrSeedName_Public_Static_String_InventoryKey_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 199572, RefRangeEnd = 199578, XrefRangeStart = 199564, XrefRangeEnd = 199572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBlockTypeDescription(World.BlockType bt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&bt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeDescription_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 199595, RefRangeEnd = 199598, XrefRangeStart = 199578, XrefRangeEnd = 199595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetItemDirectionMenuBodyText(World.BlockType thisMenuBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&thisMenuBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemDirectionMenuBodyText_Internal_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 199618, RefRangeEnd = 199621, XrefRangeStart = 199598, XrefRangeEnd = 199618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetItemDirectionMenuTitleText(World.BlockType thisMenuBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&thisMenuBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemDirectionMenuTitleText_Internal_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 199720, RefRangeEnd = 199721, XrefRangeStart = 199621, XrefRangeEnd = 199720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddAdditionalDescriptionText(PlayerData.InventoryKey ik, ref string originalString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&ik);
		byte* num = (byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(originalString);
		*(System.IntPtr**)num = &intPtr;
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddAdditionalDescriptionText_Public_Static_Void_InventoryKey_byref_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		originalString = IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 199725, RefRangeEnd = 199732, XrefRangeStart = 199721, XrefRangeEnd = 199725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetTotalTiers()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTotalTiers_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 199795, RefRangeEnd = 199802, XrefRangeStart = 199732, XrefRangeEnd = 199795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<World.BlockType> GetTierItems(int tier)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&tier);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTierItems_Public_Static_List_1_BlockType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<World.BlockType>>(intPtr) : null;
	}

	[CallerCount(20)]
	[CachedScanResults(RefRangeStart = 199878, RefRangeEnd = 199898, XrefRangeStart = 199802, XrefRangeEnd = 199878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetFishSpeciesName(FishingData.FishTypes fishSpeciesType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&fishSpeciesType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishSpeciesName_Public_Static_String_FishTypes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 199928, RefRangeEnd = 199935, XrefRangeStart = 199898, XrefRangeEnd = 199928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetFishSizeClassName(FishingData.FishSizes size)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&size);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishSizeClassName_Public_Static_String_FishSizes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 199935, XrefRangeEnd = 199965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetFishSizeClassNameFull(FishingData.FishSizes size)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&size);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishSizeClassNameFull_Public_Static_String_FishSizes_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 199991, RefRangeEnd = 199994, XrefRangeStart = 199965, XrefRangeEnd = 199991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetRarityText(ShardRarity rarity)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRarityText_Public_Static_String_ShardRarity_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(24)]
	[CachedScanResults(RefRangeStart = 200030, RefRangeEnd = 200054, XrefRangeStart = 199994, XrefRangeEnd = 200030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetRarityText(ItemRollValuation rarity)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRarityText_Public_Static_String_ItemRollValuation_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 200088, RefRangeEnd = 200089, XrefRangeStart = 200054, XrefRangeEnd = 200088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCardColorRarityText(CardRarity rarity)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardColorRarityText_Public_Static_String_CardRarity_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200089, XrefRangeEnd = 200106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCardEditionText(CardEdition edition)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&edition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardEditionText_Public_Static_String_CardEdition_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 200114, RefRangeEnd = 200120, XrefRangeStart = 200106, XrefRangeEnd = 200114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetShardRarity(World.BlockType bt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&bt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShardRarity_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200120, XrefRangeEnd = 200128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetGenericItemRarityText(PlayerData.InventoryKey ik)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGenericItemRarityText_Public_Static_String_InventoryKey_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 200140, RefRangeEnd = 200143, XrefRangeStart = 200128, XrefRangeEnd = 200140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetGenericItemRarityText(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGenericItemRarityText_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200143, XrefRangeEnd = 200162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetButterflySignText(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetButterflySignText_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200162, XrefRangeEnd = 200164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPeoplesChoiceAwardText()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPeoplesChoiceAwardText_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200164, XrefRangeEnd = 200166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPocketGamerAwardText()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPocketGamerAwardText_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200166, XrefRangeEnd = 200168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetYoutubeAwardText()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetYoutubeAwardText_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200168, XrefRangeEnd = 200177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetScreenshotForbiddenText()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetScreenshotForbiddenText_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200177, XrefRangeEnd = 200201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetWotwSignText(ITrophy trophy)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)trophy);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWotwSignText_Public_Static_String_ITrophy_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200201, XrefRangeEnd = 200258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTrophyFishSignText(ITrophyFish trophy)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)trophy);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTrophyFishSignText_Public_Static_String_ITrophyFish_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200258, XrefRangeEnd = 200286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTrophyFishingTournamentBabySignText(ITrophyFishingTournament trophy)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)trophy);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTrophyFishingTournamentBabySignText_Public_Static_String_ITrophyFishingTournament_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200286, XrefRangeEnd = 200314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTrophyFishingTournamentFishermanSignText(ITrophyFishingTournament trophy)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)trophy);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTrophyFishingTournamentFishermanSignText_Public_Static_String_ITrophyFishingTournament_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200314, XrefRangeEnd = 200342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTrophyFishingTournamentProSignText(ITrophyFishingTournament trophy)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)trophy);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTrophyFishingTournamentProSignText_Public_Static_String_ITrophyFishingTournament_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 200370, RefRangeEnd = 200371, XrefRangeStart = 200342, XrefRangeEnd = 200370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCardSeasonsTrophySignText(ICardSeasonsTrophy trophy)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)trophy);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardSeasonsTrophySignText_Public_Static_String_ICardSeasonsTrophy_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200371, XrefRangeEnd = 200398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetRecyclerSignText(IRecycler recycler)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)recycler);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRecyclerSignText_Public_Static_String_IRecycler_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 200408, RefRangeEnd = 200410, XrefRangeStart = 200398, XrefRangeEnd = 200408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetSignColorInventoryItemType(PlayerData.InventoryKey ik)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignColorInventoryItemType_Private_Static_String_InventoryKey_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200410, XrefRangeEnd = 200441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetStorageSignText(IStorage storage)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)storage);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStorageSignText_Public_Static_String_IStorage_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 200470, RefRangeEnd = 200471, XrefRangeStart = 200441, XrefRangeEnd = 200470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDisplayBlockText(IDisplay display)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)display);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDisplayBlockText_Public_Static_String_IDisplay_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 200471, XrefRangeEnd = 200479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDiplomaText(DiplomaData diplomaData)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)diplomaData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDiplomaText_Public_Static_String_DiplomaData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 200517, RefRangeEnd = 200520, XrefRangeStart = 200479, XrefRangeEnd = 200517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetItemPackDesc(string itemPackID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPackDesc_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 200602, RefRangeEnd = 200603, XrefRangeStart = 200520, XrefRangeEnd = 200602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetFamiliarShopItemDescription(World.BlockType familiarBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&familiarBlockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFamiliarShopItemDescription_Private_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 200613, RefRangeEnd = 200615, XrefRangeStart = 200603, XrefRangeEnd = 200613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetItemPackItemProbabilityText(float probability)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&probability);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPackItemProbabilityText_Public_Static_String_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(338)]
	[CachedScanResults(RefRangeStart = 200615, RefRangeEnd = 200953, XrefRangeStart = 200615, XrefRangeEnd = 200615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetItemPackCategoryDesc(string categoryID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(categoryID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPackCategoryDesc_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 200962, RefRangeEnd = 200964, XrefRangeStart = 200953, XrefRangeEnd = 200962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetItemPackCategoryTitle(string categoryID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(categoryID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPackCategoryTitle_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 201006, RefRangeEnd = 201014, XrefRangeStart = 200964, XrefRangeEnd = 201006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetItemPackTitle(string itemPackID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPackTitle_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 201014, XrefRangeEnd = 201066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetRecallWarningText(World.BlockType targetBlockType, World.BlockType recallBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&targetBlockType);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &recallBlockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRecallWarningText_Public_Static_String_BlockType_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 201066, XrefRangeEnd = 201087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetConsumableWarningText(World.BlockType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetConsumableWarningText_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 201098, RefRangeEnd = 201103, XrefRangeStart = 201087, XrefRangeEnd = 201098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetSelectFromInventoryTopic(ItemActionVerb verb)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&verb);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSelectFromInventoryTopic_Public_Static_String_ItemActionVerb_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 201133, RefRangeEnd = 201138, XrefRangeStart = 201103, XrefRangeEnd = 201133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetSelectFromInventoryBody(ItemActionVerb verb)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&verb);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSelectFromInventoryBody_Public_Static_String_ItemActionVerb_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 201377, RefRangeEnd = 201380, XrefRangeStart = 201138, XrefRangeEnd = 201377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetAchievementTitle(PlayerData.Achievement achievement, bool isHidden = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&achievement);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isHidden;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAchievementTitle_Public_Static_String_Achievement_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 201461, RefRangeEnd = 201463, XrefRangeStart = 201380, XrefRangeEnd = 201461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetWorldTagName(WorldTag tag)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&tag);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldTagName_Public_Static_String_WorldTag_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(35)]
	[CachedScanResults(RefRangeStart = 201474, RefRangeEnd = 201509, XrefRangeStart = 201463, XrefRangeEnd = 201474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDaySuffix(Il2CppSystem.DateTime datetime)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&datetime);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDaySuffix_Public_Static_String_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(38)]
	[CachedScanResults(RefRangeStart = 201520, RefRangeEnd = 201558, XrefRangeStart = 201509, XrefRangeEnd = 201520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetMonthName(Il2CppSystem.DateTime dateTime)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&dateTime);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMonthName_Public_Static_String_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 201620, RefRangeEnd = 201625, XrefRangeStart = 201558, XrefRangeEnd = 201620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetMonthName(int monthNumberFromOne)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&monthNumberFromOne);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMonthName_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 201636, RefRangeEnd = 201642, XrefRangeStart = 201625, XrefRangeEnd = 201636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetOrderSuffix(int number)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&number);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOrderSuffix_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(64)]
	[CachedScanResults(RefRangeStart = 201690, RefRangeEnd = 201754, XrefRangeStart = 201642, XrefRangeEnd = 201690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string ParseTimespan(Il2CppSystem.TimeSpan timeSpan, int accuracy = 2, bool days = true, bool hours = true, bool minutes = true, bool seconds = true)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&timeSpan);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &accuracy;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &days;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &hours;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &minutes;
		*(bool**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &seconds;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ParseTimespan_Public_Static_String_TimeSpan_Int32_Boolean_Boolean_Boolean_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 201754, XrefRangeEnd = 201868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetNumberAsRomanNumeral(int number)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&number);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNumberAsRomanNumeral_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 202100, RefRangeEnd = 202102, XrefRangeStart = 201868, XrefRangeEnd = 202100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetAchievementDescription(PlayerData.Achievement achievement, bool isHidden = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&achievement);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isHidden;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAchievementDescription_Public_Static_String_Achievement_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 202156, RefRangeEnd = 202158, XrefRangeStart = 202102, XrefRangeEnd = 202156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetVendorName(VendorNPCVisualLookType visualLook)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&visualLook);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVendorName_Public_Static_String_VendorNPCVisualLookType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 202216, RefRangeEnd = 202217, XrefRangeStart = 202158, XrefRangeEnd = 202216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDefaultSpeechTextForVendor(VendorNPCVisualLookType visualLook)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&visualLook);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultSpeechTextForVendor_Public_Static_String_VendorNPCVisualLookType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 202234, RefRangeEnd = 202235, XrefRangeStart = 202217, XrefRangeEnd = 202234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDefaultSpeechTextForHelpBot()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultSpeechTextForHelpBot_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 202257, RefRangeEnd = 202258, XrefRangeStart = 202235, XrefRangeEnd = 202257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPotionDescription(World.BlockType potionType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&potionType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPotionDescription_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 202258, XrefRangeEnd = 202286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetWeaponBrokenText(string parameter)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(parameter);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWeaponBrokenText_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 202302, RefRangeEnd = 202303, XrefRangeStart = 202286, XrefRangeEnd = 202302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBuffTooltip(World.BlockType potionType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&potionType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBuffTooltip_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 202303, XrefRangeEnd = 202308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCostumeTooltip(PlayerCostumeType costumeType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&costumeType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCostumeTooltip_Public_Static_String_PlayerCostumeType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 202378, RefRangeEnd = 202379, XrefRangeStart = 202308, XrefRangeEnd = 202378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLunarNewYearAnimalString(int year)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&year);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLunarNewYearAnimalString_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 202416, RefRangeEnd = 202418, XrefRangeStart = 202379, XrefRangeEnd = 202416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string ElementToString(ItemInfoUI.Elements element)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&element);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ElementToString_Public_Static_String_Elements_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 202552, RefRangeEnd = 202557, XrefRangeStart = 202418, XrefRangeEnd = 202552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetControlNameBasedOnKey(string settingKey)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(settingKey);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetControlNameBasedOnKey_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 202613, RefRangeEnd = 202632, XrefRangeStart = 202557, XrefRangeEnd = 202613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetInventoryMainCategoryTypeName(InventoryMainCategoryType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInventoryMainCategoryTypeName_Public_Static_String_InventoryMainCategoryType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(23)]
	[CachedScanResults(RefRangeStart = 202864, RefRangeEnd = 202887, XrefRangeStart = 202632, XrefRangeEnd = 202864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetInventorySubCategoryTypeName(InventorySubCategoryType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetInventorySubCategoryTypeName_Public_Static_String_InventorySubCategoryType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 202887, XrefRangeEnd = 202913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetUserIdentError(UserIdentState userIdentState)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&userIdentState);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetUserIdentError_Public_Static_String_UserIdentState_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 202941, RefRangeEnd = 202943, XrefRangeStart = 202913, XrefRangeEnd = 202941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetRandomFishingTip()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomFishingTip_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 203010, RefRangeEnd = 203011, XrefRangeStart = 202943, XrefRangeEnd = 203010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLureBestFor(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLureBestFor_Public_Static_String_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 203029, RefRangeEnd = 203038, XrefRangeStart = 203011, XrefRangeEnd = 203029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetFishingCupName(FishingTournamentRules.FishingTournamentType cupType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cupType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishingCupName_Public_Static_String_FishingTournamentType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 203170, RefRangeEnd = 203172, XrefRangeStart = 203038, XrefRangeEnd = 203170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStringArray GetFishingTournamentShortRules(long fishingRules)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&fishingRules);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishingTournamentShortRules_Public_Static_Il2CppStringArray_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 203195, RefRangeEnd = 203196, XrefRangeStart = 203172, XrefRangeEnd = 203195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStringArray GetFishingTournamentFullRules(long fishingRules)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&fishingRules);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishingTournamentFullRules_Public_Static_Il2CppStringArray_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 203201, RefRangeEnd = 203206, XrefRangeStart = 203196, XrefRangeEnd = 203201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPerkName(PerksType perk)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&perk);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPerkName_Public_Static_String_PerksType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 203206, XrefRangeEnd = 203211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPerkDescription(PerksType perk)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&perk);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPerkDescription_Public_Static_String_PerksType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 203244, RefRangeEnd = 203255, XrefRangeStart = 203211, XrefRangeEnd = 203244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetClanMemberRank(ClanMemberRank rank)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rank);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetClanMemberRank_Public_Static_String_ClanMemberRank_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 203284, RefRangeEnd = 203291, XrefRangeStart = 203255, XrefRangeEnd = 203284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetClanMemberRankWithColor(ClanMemberRank rank)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rank);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetClanMemberRankWithColor_Public_Static_String_ClanMemberRank_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 203314, RefRangeEnd = 203317, XrefRangeStart = 203291, XrefRangeEnd = 203314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetClanMemberRankRights(ClanMemberRank rank)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rank);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetClanMemberRankRights_Public_Static_String_ClanMemberRank_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 203330, RefRangeEnd = 203331, XrefRangeStart = 203317, XrefRangeEnd = 203330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetFactionText(ClanFaction clanFaction)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&clanFaction);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFactionText_Public_Static_String_ClanFaction_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 203425, RefRangeEnd = 203427, XrefRangeStart = 203331, XrefRangeEnd = 203425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetClanServerMessageLocalization(ClanEvent evt, Il2CppStringArray data)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&evt);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetClanServerMessageLocalization_Public_Static_String_ClanEvent_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 203449, RefRangeEnd = 203451, XrefRangeStart = 203427, XrefRangeEnd = 203449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPetTypeName(AIPetType petType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&petType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetTypeName_Public_Static_String_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 203497, RefRangeEnd = 203498, XrefRangeStart = 203451, XrefRangeEnd = 203497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPetColorSpotName(AIPetType petType, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&petType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetColorSpotName_Public_Static_String_AIPetType_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 203522, RefRangeEnd = 203525, XrefRangeStart = 203498, XrefRangeEnd = 203522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPetGenderText(AIPetType type, PlayerData.Gender gender)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&type);
		*(PlayerData.Gender**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gender;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPetGenderText_Public_Static_String_AIPetType_Gender_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 203691, RefRangeEnd = 203693, XrefRangeStart = 203525, XrefRangeEnd = 203691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCardRule(Card card, bool isGrayscale = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isGrayscale;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardRule_Public_Static_String_Card_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 203754, RefRangeEnd = 203762, XrefRangeStart = 203693, XrefRangeEnd = 203754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCardLeagueName(CardLeagues playerLeague)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&playerLeague);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardLeagueName_Public_Static_String_CardLeagues_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 203808, RefRangeEnd = 203815, XrefRangeStart = 203762, XrefRangeEnd = 203808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPlayerRank(PlayerRanks playerRank)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&playerRank);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerRank_Public_Static_String_PlayerRanks_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 203815, XrefRangeEnd = 203823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBiomeName(World.BasicWorldBiome biome)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&biome);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBiomeName_Public_Static_String_BasicWorldBiome_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 203823, XrefRangeEnd = 203829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetRichTextStartTag(RichTextTags richTextTag, string color = "")
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&richTextTag);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(color);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRichTextStartTag_Private_Static_String_RichTextTags_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 203829, XrefRangeEnd = 203833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetRichTextEndTag(RichTextTags richTextTag)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&richTextTag);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRichTextEndTag_Private_Static_String_RichTextTags_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 203833, XrefRangeEnd = 203847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string AddRichTextTag(RichTextTags richTextTag, string text, string value = "")
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&richTextTag);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(text);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRichTextTag_Public_Static_String_RichTextTags_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 203880, RefRangeEnd = 203882, XrefRangeStart = 203847, XrefRangeEnd = 203880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLevelRequirementTextWithEmoji(World.BlockType blockType, bool levelHighEnough)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &levelHighEnough;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLevelRequirementTextWithEmoji_Public_Static_String_BlockType_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 203888, RefRangeEnd = 203890, XrefRangeStart = 203882, XrefRangeEnd = 203888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetNetherLevelNameLocalizationKey(int level)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&level);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNetherLevelNameLocalizationKey_Public_Static_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public TextManager(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
