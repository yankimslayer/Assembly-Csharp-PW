using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

public static class CardConfigData : Il2CppSystem.Object
{
	public enum CardVariant : byte
	{
		None,
		Golden,
		END_OF_THE_ENUM
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct CollectionCardData
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_variant;

		private static readonly System.IntPtr NativeFieldInfoPtr_count;

		private static readonly System.IntPtr NativeFieldInfoPtr_cardType;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_CollectionCardData_0;

		[FieldOffset(0)]
		public CardVariant variant;

		[FieldOffset(1)]
		public byte count;

		[FieldOffset(4)]
		public Card cardType;

		static CollectionCardData()
		{
			Il2CppClassPointerStore<CollectionCardData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "CollectionCardData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionCardData>.NativeClassPtr);
			NativeFieldInfoPtr_variant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionCardData>.NativeClassPtr, "variant");
			NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionCardData>.NativeClassPtr, "count");
			NativeFieldInfoPtr_cardType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionCardData>.NativeClassPtr, "cardType");
			NativeMethodInfoPtr__ctor_Public_Void_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionCardData>.NativeClassPtr, 100666295);
		}

		[CallerCount(0)]
		public unsafe CollectionCardData(CollectionCardData copyThis)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&copyThis);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_CollectionCardData_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CollectionCardData>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	public class CardImageSetting : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_gears;

		private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyType;

		private static readonly System.IntPtr NativeFieldInfoPtr_infoNPCVisualType;

		private static readonly System.IntPtr NativeFieldInfoPtr_questNPCVisualType;

		private static readonly System.IntPtr NativeFieldInfoPtr_vendorNPCVisualLookType;

		private static readonly System.IntPtr NativeFieldInfoPtr_gender;

		private static readonly System.IntPtr NativeFieldInfoPtr_skinToneIndex;

		private static readonly System.IntPtr NativeFieldInfoPtr_face;

		private static readonly System.IntPtr NativeFieldInfoPtr_bodyExpression;

		private static readonly System.IntPtr NativeFieldInfoPtr_bodyExpressionFrameNumber;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe Il2CppStructArray<World.BlockType> gears
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gears);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gears)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe AIEnemyType aiEnemyType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyType);
				return *(AIEnemyType*)num;
			}
			set
			{
				*(AIEnemyType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyType)) = aIEnemyType;
			}
		}

		public unsafe InfoNPCVisualType infoNPCVisualType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoNPCVisualType);
				return *(InfoNPCVisualType*)num;
			}
			set
			{
				*(InfoNPCVisualType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoNPCVisualType)) = infoNPCVisualType;
			}
		}

		public unsafe QuestNPCVisualType questNPCVisualType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questNPCVisualType);
				return *(QuestNPCVisualType*)num;
			}
			set
			{
				*(QuestNPCVisualType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questNPCVisualType)) = questNPCVisualType;
			}
		}

		public unsafe VendorNPCVisualLookType vendorNPCVisualLookType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCVisualLookType);
				return *(VendorNPCVisualLookType*)num;
			}
			set
			{
				*(VendorNPCVisualLookType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vendorNPCVisualLookType)) = vendorNPCVisualLookType;
			}
		}

		public unsafe PlayerData.Gender gender
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender);
				return *(PlayerData.Gender*)num;
			}
			set
			{
				*(PlayerData.Gender*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gender)) = gender;
			}
		}

		public unsafe int skinToneIndex
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinToneIndex);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_skinToneIndex)) = num;
			}
		}

		public unsafe AnimationNames face
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_face);
				return *(AnimationNames*)num;
			}
			set
			{
				*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_face)) = animationNames;
			}
		}

		public unsafe AnimationNames bodyExpression
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyExpression);
				return *(AnimationNames*)num;
			}
			set
			{
				*(AnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyExpression)) = animationNames;
			}
		}

		public unsafe int bodyExpressionFrameNumber
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyExpressionFrameNumber);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyExpressionFrameNumber)) = num;
			}
		}

		static CardImageSetting()
		{
			Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "CardImageSetting");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr);
			NativeFieldInfoPtr_gears = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "gears");
			NativeFieldInfoPtr_aiEnemyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "aiEnemyType");
			NativeFieldInfoPtr_infoNPCVisualType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "infoNPCVisualType");
			NativeFieldInfoPtr_questNPCVisualType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "questNPCVisualType");
			NativeFieldInfoPtr_vendorNPCVisualLookType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "vendorNPCVisualLookType");
			NativeFieldInfoPtr_gender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "gender");
			NativeFieldInfoPtr_skinToneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "skinToneIndex");
			NativeFieldInfoPtr_face = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "face");
			NativeFieldInfoPtr_bodyExpression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "bodyExpression");
			NativeFieldInfoPtr_bodyExpressionFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, "bodyExpressionFrameNumber");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr, 100666296);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CardImageSetting()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardImageSetting>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public CardImageSetting(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private sealed class MethodInfoStoreGeneric_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppArrayBase_1_T_Int32_0<T>
	{
		internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<CardConfigData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}

	private sealed class MethodInfoStoreGeneric_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppReferenceArray_1_Il2CppArrayBase_1_T_Int32_0<T>
	{
		internal static System.IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)new MethodInfo(IL2CPP.il2cpp_method_get_object(NativeMethodInfoPtr_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppReferenceArray_1_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<CardConfigData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Il2CppSystem.Type>(new Il2CppSystem.Type[1] { Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_isInited;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardName;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardName;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardRuleLocalizationKeys;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardRuleLocalizationKeys;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardType;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardType;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardCharacterSide;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardCharacterSide;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardRarity;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardRarity;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardEdition;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardEdition;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultIsCraftable;

	private static readonly System.IntPtr NativeFieldInfoPtr_isCraftable;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardFire;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardFire;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardAir;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardAir;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardWater;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardWater;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardEarth;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardEarth;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultEffectCardRule;

	private static readonly System.IntPtr NativeFieldInfoPtr_effectCardRules;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultActionCardRule;

	private static readonly System.IntPtr NativeFieldInfoPtr_actionCardRules;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultEffectOrActionCardX1Value;

	private static readonly System.IntPtr NativeFieldInfoPtr_effectOrActionCardX1Value;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultEffectOrActionCardX2Value;

	private static readonly System.IntPtr NativeFieldInfoPtr_effectOrActionCardX2Value;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultEffectOrActionCardX3Value;

	private static readonly System.IntPtr NativeFieldInfoPtr_effectOrActionCardX3Value;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingGears;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingGears;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingAIEnemyType;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingAIEnemyType;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingInfoNPCVisualType;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingInfoNPCVisualType;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingQuestNPCVisualType;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingQuestNPCVisualType;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingVendorNPCVisualLookType;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingVendorNPCVisualLookType;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingGender;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingGender;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingSkinToneIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingSkinToneIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingFace;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingFace;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingBodyExpression;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingBodyExpression;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultCardImageSettingBodyExpressionFrameNumber;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettingBodyExpressionFrameNumber;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerFaceExpressionTimeAtCardGameUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDefaultFaceExpressionAtCardGameUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerFaceExpressionsAtCardGameUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDefaultBodyExpressionAtCardGameUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBodyExpressionsAtCardGameUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardsCountInCardPack;

	private static readonly System.IntPtr NativeFieldInfoPtr_commonCardsWeightInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_uncommonCardsWeightInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_rareCardsWeightInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_ultraRareCardsWeightInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_legendaryCardsWeightInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_goldCardProbabilityInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_atLeastOneRareOrHigherInCardBacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_commonCardsInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_uncommonCardsInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_rareCardsInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_ultraRareCardsInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_legendaryCardsInCardPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_basicCardPackCards;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardImageSettings;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPixelDustAmountFromCard_Public_Static_Int32_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPixelDustCraftingCostForCard_Public_Static_Int32_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameWinnerByteCoinsForWager_Public_Static_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IntToCollectionCardData_Public_Static_CollectionCardData_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CollectionCardDataToInt_Public_Static_Int32_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNoneCardData_Public_Static_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CountCardsInDeck_Public_Static_Int32_List_1_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardName_Public_Static_String_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardName_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardRuleLocalizationKeys_Public_Static_String_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultCardRuleLocalizationKeys_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardRuleLocalizationKeys_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardType_Public_Static_CardType_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardType_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardCharacterSide_Public_Static_CardCharacterSide_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardCharacterSide_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardRarity_Public_Static_CardRarity_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardRarity_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardEdition_Public_Static_CardEdition_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardEdition_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIsCraftable_Public_Static_Boolean_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetIsCraftable_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCollectionCardDataFromInventoryBlockType_Public_Static_CollectionCardData_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCollectionCardDataFromInventoryBlockType_Public_Static_CollectionCardData_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsStarterCard_Public_Static_Boolean_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardFire_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardFire_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardAir_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardAir_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardWater_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardWater_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardEarth_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardEarth_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEffectCardRules_Public_Static_EffectCardRules_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetEffectCardRules_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetActionCardRules_Public_Static_ActionCardRules_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetActionCardRules_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEffectOrActionCardX1Value_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetEffectOrActionCardX1Value_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEffectOrActionCardX2Value_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetEffectOrActionCardX2Value_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEffectOrActionCardX3Value_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetEffectOrActionCardX3Value_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingGears_Public_Static_Il2CppStructArray_1_BlockType_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingAIEnemyType_Public_Static_AIEnemyType_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultCardImageSettingAIEnemyType_Public_Static_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingInfoNPCVisualType_Public_Static_InfoNPCVisualType_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultCardImageSettingInfoNPCVisualType_Public_Static_InfoNPCVisualType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingQuestNPCVisualType_Public_Static_QuestNPCVisualType_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultCardImageSettingQuestNPCVisualType_Public_Static_QuestNPCVisualType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingVendorNPCVisualLookType_Public_Static_VendorNPCVisualLookType_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultCardImageSettingVendorNPCVisualLookType_Public_Static_VendorNPCVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardImageSettingGears_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingGender_Public_Static_Gender_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardImageSettingGender_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingSkinToneIndex_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardImageSettingSkinToneIndex_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingFace_Public_Static_AnimationNames_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardImageSettingFace_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingBodyExpression_Public_Static_AnimationNames_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardImageSettingBodyExpression_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSettingBodyExpressionFrameNumber_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCardImageSettingBodyExpressionFrameNumber_Public_Static_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardCostValue_Public_Static_Int32_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardFire_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardAir_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardWater_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardEarth_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardValueHelper_Private_Static_Int32_Int32_Card_Boolean_Boolean_Card_Card_Int32_Int32_Card_Card_Card_Card_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanCardTargetSpecificBoardSlot_Public_Static_Boolean_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanBeTurnedIntoInventoryItem_Public_Static_Boolean_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardInventoryBlockType_Public_Static_BlockType_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardBlockRarity_Public_Static_ItemRollValuation_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockRarityFromCardRarity_Public_Static_ItemRollValuation_CardRarity_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardPackTypeByBlockType_Public_Static_CardPackType_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsValidCardBackConsumableItem_Public_Static_Boolean_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBlockCardBackConsumableItem_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardBackTypeByBlockType_Public_Static_CardBacks_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockTypeByCardBackType_Public_Static_BlockType_CardBacks_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerBodyExpressionForCardGameUI_Public_Static_AnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPossibleCardsInPack_Public_Static_List_1_CollectionCardData_CardPackType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitCardPackRandomizerHelpers_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsCardInCardPack_Private_Static_Boolean_Card_CardPackType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitCardImageSettings_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardImageSetting_Public_Static_CardImageSetting_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppArrayBase_1_T_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppReferenceArray_1_Il2CppArrayBase_1_T_Int32_0;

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

	public unsafe static string defaultCardName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Il2CppStringArray cardName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardName, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardName, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static string defaultCardRuleLocalizationKeys
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardRuleLocalizationKeys, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardRuleLocalizationKeys, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Il2CppStringArray cardRuleLocalizationKeys
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardRuleLocalizationKeys, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardRuleLocalizationKeys, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static CardType defaultCardType
	{
		get
		{
			Unsafe.SkipInit(out CardType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardType, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardType, (void*)(&cardType));
		}
	}

	public unsafe static Il2CppStructArray<CardType> cardType
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardType, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<CardType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardType, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static CardCharacterSide defaultCardCharacterSide
	{
		get
		{
			Unsafe.SkipInit(out CardCharacterSide result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardCharacterSide, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardCharacterSide, (void*)(&cardCharacterSide));
		}
	}

	public unsafe static Il2CppStructArray<CardCharacterSide> cardCharacterSide
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardCharacterSide, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<CardCharacterSide>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardCharacterSide, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static CardRarity defaultCardRarity
	{
		get
		{
			Unsafe.SkipInit(out CardRarity result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardRarity, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardRarity, (void*)(&cardRarity));
		}
	}

	public unsafe static Il2CppStructArray<CardRarity> cardRarity
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardRarity, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<CardRarity>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardRarity, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static CardEdition defaultCardEdition
	{
		get
		{
			Unsafe.SkipInit(out CardEdition result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardEdition, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardEdition, (void*)(&cardEdition));
		}
	}

	public unsafe static Il2CppStructArray<CardEdition> cardEdition
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardEdition, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<CardEdition>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardEdition, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static bool defaultIsCraftable
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultIsCraftable, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultIsCraftable, (void*)(&flag));
		}
	}

	public unsafe static Il2CppStructArray<bool> isCraftable
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isCraftable, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isCraftable, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultCardFire
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardFire, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardFire, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> cardFire
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardFire, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardFire, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultCardAir
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardAir, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardAir, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> cardAir
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardAir, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardAir, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultCardWater
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardWater, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardWater, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> cardWater
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardWater, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardWater, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultCardEarth
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardEarth, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardEarth, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> cardEarth
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardEarth, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardEarth, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static EffectCardRules defaultEffectCardRule
	{
		get
		{
			Unsafe.SkipInit(out EffectCardRules result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultEffectCardRule, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultEffectCardRule, (void*)(&effectCardRules));
		}
	}

	public unsafe static Il2CppStructArray<EffectCardRules> effectCardRules
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_effectCardRules, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<EffectCardRules>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_effectCardRules, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static ActionCardRules defaultActionCardRule
	{
		get
		{
			Unsafe.SkipInit(out ActionCardRules result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultActionCardRule, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultActionCardRule, (void*)(&actionCardRules));
		}
	}

	public unsafe static Il2CppStructArray<ActionCardRules> actionCardRules
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_actionCardRules, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<ActionCardRules>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_actionCardRules, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultEffectOrActionCardX1Value
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultEffectOrActionCardX1Value, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultEffectOrActionCardX1Value, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> effectOrActionCardX1Value
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_effectOrActionCardX1Value, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_effectOrActionCardX1Value, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultEffectOrActionCardX2Value
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultEffectOrActionCardX2Value, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultEffectOrActionCardX2Value, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> effectOrActionCardX2Value
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_effectOrActionCardX2Value, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_effectOrActionCardX2Value, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultEffectOrActionCardX3Value
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultEffectOrActionCardX3Value, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultEffectOrActionCardX3Value, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> effectOrActionCardX3Value
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_effectOrActionCardX3Value, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_effectOrActionCardX3Value, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static World.BlockType defaultCardImageSettingGears
	{
		get
		{
			Unsafe.SkipInit(out World.BlockType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingGears, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingGears, (void*)(&blockType));
		}
	}

	public unsafe static Il2CppReferenceArray<Il2CppStructArray<World.BlockType>> cardImageSettingGears
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingGears, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<World.BlockType>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingGears, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static AIEnemyType defaultCardImageSettingAIEnemyType
	{
		get
		{
			Unsafe.SkipInit(out AIEnemyType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingAIEnemyType, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingAIEnemyType, (void*)(&aIEnemyType));
		}
	}

	public unsafe static Il2CppStructArray<AIEnemyType> cardImageSettingAIEnemyType
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingAIEnemyType, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AIEnemyType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingAIEnemyType, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static InfoNPCVisualType defaultCardImageSettingInfoNPCVisualType
	{
		get
		{
			Unsafe.SkipInit(out InfoNPCVisualType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingInfoNPCVisualType, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingInfoNPCVisualType, (void*)(&infoNPCVisualType));
		}
	}

	public unsafe static Il2CppStructArray<InfoNPCVisualType> cardImageSettingInfoNPCVisualType
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingInfoNPCVisualType, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<InfoNPCVisualType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingInfoNPCVisualType, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static QuestNPCVisualType defaultCardImageSettingQuestNPCVisualType
	{
		get
		{
			Unsafe.SkipInit(out QuestNPCVisualType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingQuestNPCVisualType, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingQuestNPCVisualType, (void*)(&questNPCVisualType));
		}
	}

	public unsafe static Il2CppStructArray<QuestNPCVisualType> cardImageSettingQuestNPCVisualType
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingQuestNPCVisualType, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<QuestNPCVisualType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingQuestNPCVisualType, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static VendorNPCVisualLookType defaultCardImageSettingVendorNPCVisualLookType
	{
		get
		{
			Unsafe.SkipInit(out VendorNPCVisualLookType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingVendorNPCVisualLookType, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingVendorNPCVisualLookType, (void*)(&vendorNPCVisualLookType));
		}
	}

	public unsafe static Il2CppStructArray<VendorNPCVisualLookType> cardImageSettingVendorNPCVisualLookType
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingVendorNPCVisualLookType, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<VendorNPCVisualLookType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingVendorNPCVisualLookType, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static PlayerData.Gender defaultCardImageSettingGender
	{
		get
		{
			Unsafe.SkipInit(out PlayerData.Gender result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingGender, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingGender, (void*)(&gender));
		}
	}

	public unsafe static Il2CppStructArray<PlayerData.Gender> cardImageSettingGender
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingGender, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.Gender>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingGender, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultCardImageSettingSkinToneIndex
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingSkinToneIndex, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingSkinToneIndex, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> cardImageSettingSkinToneIndex
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingSkinToneIndex, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingSkinToneIndex, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static AnimationNames defaultCardImageSettingFace
	{
		get
		{
			Unsafe.SkipInit(out AnimationNames result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingFace, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingFace, (void*)(&animationNames));
		}
	}

	public unsafe static Il2CppStructArray<AnimationNames> cardImageSettingFace
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingFace, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimationNames>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingFace, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static AnimationNames defaultCardImageSettingBodyExpression
	{
		get
		{
			Unsafe.SkipInit(out AnimationNames result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingBodyExpression, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingBodyExpression, (void*)(&animationNames));
		}
	}

	public unsafe static Il2CppStructArray<AnimationNames> cardImageSettingBodyExpression
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingBodyExpression, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimationNames>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingBodyExpression, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultCardImageSettingBodyExpressionFrameNumber
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultCardImageSettingBodyExpressionFrameNumber, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultCardImageSettingBodyExpressionFrameNumber, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> cardImageSettingBodyExpressionFrameNumber
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettingBodyExpressionFrameNumber, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettingBodyExpressionFrameNumber, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static float playerFaceExpressionTimeAtCardGameUI
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerFaceExpressionTimeAtCardGameUI, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerFaceExpressionTimeAtCardGameUI, (void*)(&num));
		}
	}

	public unsafe static AnimationNames playerDefaultFaceExpressionAtCardGameUI
	{
		get
		{
			Unsafe.SkipInit(out AnimationNames result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerDefaultFaceExpressionAtCardGameUI, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerDefaultFaceExpressionAtCardGameUI, (void*)(&animationNames));
		}
	}

	public unsafe static Il2CppStructArray<AnimationNames> playerFaceExpressionsAtCardGameUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerFaceExpressionsAtCardGameUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimationNames>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerFaceExpressionsAtCardGameUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static AnimationNames playerDefaultBodyExpressionAtCardGameUI
	{
		get
		{
			Unsafe.SkipInit(out AnimationNames result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerDefaultBodyExpressionAtCardGameUI, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerDefaultBodyExpressionAtCardGameUI, (void*)(&animationNames));
		}
	}

	public unsafe static Il2CppStructArray<AnimationNames> playerBodyExpressionsAtCardGameUI
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_playerBodyExpressionsAtCardGameUI, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AnimationNames>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_playerBodyExpressionsAtCardGameUI, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> cardsCountInCardPack
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardsCountInCardPack, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardsCountInCardPack, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> commonCardsWeightInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_commonCardsWeightInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_commonCardsWeightInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> uncommonCardsWeightInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_uncommonCardsWeightInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_uncommonCardsWeightInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> rareCardsWeightInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_rareCardsWeightInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_rareCardsWeightInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> ultraRareCardsWeightInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ultraRareCardsWeightInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ultraRareCardsWeightInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<int> legendaryCardsWeightInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_legendaryCardsWeightInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_legendaryCardsWeightInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<float> goldCardProbabilityInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_goldCardProbabilityInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_goldCardProbabilityInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<bool> atLeastOneRareOrHigherInCardBacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_atLeastOneRareOrHigherInCardBacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_atLeastOneRareOrHigherInCardBacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<List<Card>> commonCardsInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_commonCardsInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<Card>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_commonCardsInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<List<Card>> uncommonCardsInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_uncommonCardsInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<Card>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_uncommonCardsInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<List<Card>> rareCardsInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_rareCardsInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<Card>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_rareCardsInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<List<Card>> ultraRareCardsInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ultraRareCardsInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<Card>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ultraRareCardsInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<List<Card>> legendaryCardsInCardPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_legendaryCardsInCardPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<Card>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_legendaryCardsInCardPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<Card> basicCardPackCards
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_basicCardPackCards, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Card>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_basicCardPackCards, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<CardImageSetting> cardImageSettings
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cardImageSettings, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CardImageSetting>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cardImageSettings, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static CardConfigData()
	{
		Il2CppClassPointerStore<CardConfigData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardConfigData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr);
		NativeFieldInfoPtr_isInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "isInited");
		NativeFieldInfoPtr_defaultCardName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardName");
		NativeFieldInfoPtr_cardName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardName");
		NativeFieldInfoPtr_defaultCardRuleLocalizationKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardRuleLocalizationKeys");
		NativeFieldInfoPtr_cardRuleLocalizationKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardRuleLocalizationKeys");
		NativeFieldInfoPtr_defaultCardType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardType");
		NativeFieldInfoPtr_cardType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardType");
		NativeFieldInfoPtr_defaultCardCharacterSide = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardCharacterSide");
		NativeFieldInfoPtr_cardCharacterSide = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardCharacterSide");
		NativeFieldInfoPtr_defaultCardRarity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardRarity");
		NativeFieldInfoPtr_cardRarity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardRarity");
		NativeFieldInfoPtr_defaultCardEdition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardEdition");
		NativeFieldInfoPtr_cardEdition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardEdition");
		NativeFieldInfoPtr_defaultIsCraftable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultIsCraftable");
		NativeFieldInfoPtr_isCraftable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "isCraftable");
		NativeFieldInfoPtr_defaultCardFire = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardFire");
		NativeFieldInfoPtr_cardFire = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardFire");
		NativeFieldInfoPtr_defaultCardAir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardAir");
		NativeFieldInfoPtr_cardAir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardAir");
		NativeFieldInfoPtr_defaultCardWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardWater");
		NativeFieldInfoPtr_cardWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardWater");
		NativeFieldInfoPtr_defaultCardEarth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardEarth");
		NativeFieldInfoPtr_cardEarth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardEarth");
		NativeFieldInfoPtr_defaultEffectCardRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultEffectCardRule");
		NativeFieldInfoPtr_effectCardRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "effectCardRules");
		NativeFieldInfoPtr_defaultActionCardRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultActionCardRule");
		NativeFieldInfoPtr_actionCardRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "actionCardRules");
		NativeFieldInfoPtr_defaultEffectOrActionCardX1Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultEffectOrActionCardX1Value");
		NativeFieldInfoPtr_effectOrActionCardX1Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "effectOrActionCardX1Value");
		NativeFieldInfoPtr_defaultEffectOrActionCardX2Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultEffectOrActionCardX2Value");
		NativeFieldInfoPtr_effectOrActionCardX2Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "effectOrActionCardX2Value");
		NativeFieldInfoPtr_defaultEffectOrActionCardX3Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultEffectOrActionCardX3Value");
		NativeFieldInfoPtr_effectOrActionCardX3Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "effectOrActionCardX3Value");
		NativeFieldInfoPtr_defaultCardImageSettingGears = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingGears");
		NativeFieldInfoPtr_cardImageSettingGears = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingGears");
		NativeFieldInfoPtr_defaultCardImageSettingAIEnemyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingAIEnemyType");
		NativeFieldInfoPtr_cardImageSettingAIEnemyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingAIEnemyType");
		NativeFieldInfoPtr_defaultCardImageSettingInfoNPCVisualType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingInfoNPCVisualType");
		NativeFieldInfoPtr_cardImageSettingInfoNPCVisualType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingInfoNPCVisualType");
		NativeFieldInfoPtr_defaultCardImageSettingQuestNPCVisualType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingQuestNPCVisualType");
		NativeFieldInfoPtr_cardImageSettingQuestNPCVisualType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingQuestNPCVisualType");
		NativeFieldInfoPtr_defaultCardImageSettingVendorNPCVisualLookType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingVendorNPCVisualLookType");
		NativeFieldInfoPtr_cardImageSettingVendorNPCVisualLookType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingVendorNPCVisualLookType");
		NativeFieldInfoPtr_defaultCardImageSettingGender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingGender");
		NativeFieldInfoPtr_cardImageSettingGender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingGender");
		NativeFieldInfoPtr_defaultCardImageSettingSkinToneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingSkinToneIndex");
		NativeFieldInfoPtr_cardImageSettingSkinToneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingSkinToneIndex");
		NativeFieldInfoPtr_defaultCardImageSettingFace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingFace");
		NativeFieldInfoPtr_cardImageSettingFace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingFace");
		NativeFieldInfoPtr_defaultCardImageSettingBodyExpression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingBodyExpression");
		NativeFieldInfoPtr_cardImageSettingBodyExpression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingBodyExpression");
		NativeFieldInfoPtr_defaultCardImageSettingBodyExpressionFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "defaultCardImageSettingBodyExpressionFrameNumber");
		NativeFieldInfoPtr_cardImageSettingBodyExpressionFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettingBodyExpressionFrameNumber");
		NativeFieldInfoPtr_playerFaceExpressionTimeAtCardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "playerFaceExpressionTimeAtCardGameUI");
		NativeFieldInfoPtr_playerDefaultFaceExpressionAtCardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "playerDefaultFaceExpressionAtCardGameUI");
		NativeFieldInfoPtr_playerFaceExpressionsAtCardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "playerFaceExpressionsAtCardGameUI");
		NativeFieldInfoPtr_playerDefaultBodyExpressionAtCardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "playerDefaultBodyExpressionAtCardGameUI");
		NativeFieldInfoPtr_playerBodyExpressionsAtCardGameUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "playerBodyExpressionsAtCardGameUI");
		NativeFieldInfoPtr_cardsCountInCardPack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardsCountInCardPack");
		NativeFieldInfoPtr_commonCardsWeightInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "commonCardsWeightInCardPacks");
		NativeFieldInfoPtr_uncommonCardsWeightInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "uncommonCardsWeightInCardPacks");
		NativeFieldInfoPtr_rareCardsWeightInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "rareCardsWeightInCardPacks");
		NativeFieldInfoPtr_ultraRareCardsWeightInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "ultraRareCardsWeightInCardPacks");
		NativeFieldInfoPtr_legendaryCardsWeightInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "legendaryCardsWeightInCardPacks");
		NativeFieldInfoPtr_goldCardProbabilityInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "goldCardProbabilityInCardPacks");
		NativeFieldInfoPtr_atLeastOneRareOrHigherInCardBacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "atLeastOneRareOrHigherInCardBacks");
		NativeFieldInfoPtr_commonCardsInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "commonCardsInCardPacks");
		NativeFieldInfoPtr_uncommonCardsInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "uncommonCardsInCardPacks");
		NativeFieldInfoPtr_rareCardsInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "rareCardsInCardPacks");
		NativeFieldInfoPtr_ultraRareCardsInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "ultraRareCardsInCardPacks");
		NativeFieldInfoPtr_legendaryCardsInCardPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "legendaryCardsInCardPacks");
		NativeFieldInfoPtr_basicCardPackCards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "basicCardPackCards");
		NativeFieldInfoPtr_cardImageSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, "cardImageSettings");
		NativeMethodInfoPtr_GetPixelDustAmountFromCard_Public_Static_Int32_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666206);
		NativeMethodInfoPtr_GetPixelDustCraftingCostForCard_Public_Static_Int32_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666207);
		NativeMethodInfoPtr_GetCardGameWinnerByteCoinsForWager_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666208);
		NativeMethodInfoPtr_IntToCollectionCardData_Public_Static_CollectionCardData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666209);
		NativeMethodInfoPtr_CollectionCardDataToInt_Public_Static_Int32_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666210);
		NativeMethodInfoPtr_GetNoneCardData_Public_Static_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666211);
		NativeMethodInfoPtr_CountCardsInDeck_Public_Static_Int32_List_1_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666212);
		NativeMethodInfoPtr_GetCardName_Public_Static_String_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666213);
		NativeMethodInfoPtr_SetCardName_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666214);
		NativeMethodInfoPtr_GetCardRuleLocalizationKeys_Public_Static_String_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666215);
		NativeMethodInfoPtr_GetDefaultCardRuleLocalizationKeys_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666216);
		NativeMethodInfoPtr_SetCardRuleLocalizationKeys_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666217);
		NativeMethodInfoPtr_GetCardType_Public_Static_CardType_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666218);
		NativeMethodInfoPtr_SetCardType_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666219);
		NativeMethodInfoPtr_GetCardCharacterSide_Public_Static_CardCharacterSide_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666220);
		NativeMethodInfoPtr_SetCardCharacterSide_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666221);
		NativeMethodInfoPtr_GetCardRarity_Public_Static_CardRarity_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666222);
		NativeMethodInfoPtr_SetCardRarity_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666223);
		NativeMethodInfoPtr_GetCardEdition_Public_Static_CardEdition_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666224);
		NativeMethodInfoPtr_SetCardEdition_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666225);
		NativeMethodInfoPtr_GetIsCraftable_Public_Static_Boolean_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666226);
		NativeMethodInfoPtr_SetIsCraftable_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666227);
		NativeMethodInfoPtr_GetCollectionCardDataFromInventoryBlockType_Public_Static_CollectionCardData_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666228);
		NativeMethodInfoPtr_GetCollectionCardDataFromInventoryBlockType_Public_Static_CollectionCardData_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666229);
		NativeMethodInfoPtr_IsStarterCard_Public_Static_Boolean_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666230);
		NativeMethodInfoPtr_GetCardFire_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666231);
		NativeMethodInfoPtr_SetCardFire_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666232);
		NativeMethodInfoPtr_GetCardAir_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666233);
		NativeMethodInfoPtr_SetCardAir_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666234);
		NativeMethodInfoPtr_GetCardWater_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666235);
		NativeMethodInfoPtr_SetCardWater_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666236);
		NativeMethodInfoPtr_GetCardEarth_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666237);
		NativeMethodInfoPtr_SetCardEarth_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666238);
		NativeMethodInfoPtr_GetEffectCardRules_Public_Static_EffectCardRules_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666239);
		NativeMethodInfoPtr_SetEffectCardRules_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666240);
		NativeMethodInfoPtr_GetActionCardRules_Public_Static_ActionCardRules_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666241);
		NativeMethodInfoPtr_SetActionCardRules_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666242);
		NativeMethodInfoPtr_GetEffectOrActionCardX1Value_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666243);
		NativeMethodInfoPtr_SetEffectOrActionCardX1Value_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666244);
		NativeMethodInfoPtr_GetEffectOrActionCardX2Value_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666245);
		NativeMethodInfoPtr_SetEffectOrActionCardX2Value_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666246);
		NativeMethodInfoPtr_GetEffectOrActionCardX3Value_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666247);
		NativeMethodInfoPtr_SetEffectOrActionCardX3Value_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666248);
		NativeMethodInfoPtr_GetCardImageSettingGears_Public_Static_Il2CppStructArray_1_BlockType_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666249);
		NativeMethodInfoPtr_GetCardImageSettingAIEnemyType_Public_Static_AIEnemyType_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666250);
		NativeMethodInfoPtr_GetDefaultCardImageSettingAIEnemyType_Public_Static_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666251);
		NativeMethodInfoPtr_GetCardImageSettingInfoNPCVisualType_Public_Static_InfoNPCVisualType_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666252);
		NativeMethodInfoPtr_GetDefaultCardImageSettingInfoNPCVisualType_Public_Static_InfoNPCVisualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666253);
		NativeMethodInfoPtr_GetCardImageSettingQuestNPCVisualType_Public_Static_QuestNPCVisualType_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666254);
		NativeMethodInfoPtr_GetDefaultCardImageSettingQuestNPCVisualType_Public_Static_QuestNPCVisualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666255);
		NativeMethodInfoPtr_GetCardImageSettingVendorNPCVisualLookType_Public_Static_VendorNPCVisualLookType_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666256);
		NativeMethodInfoPtr_GetDefaultCardImageSettingVendorNPCVisualLookType_Public_Static_VendorNPCVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666257);
		NativeMethodInfoPtr_SetCardImageSettingGears_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666258);
		NativeMethodInfoPtr_GetCardImageSettingGender_Public_Static_Gender_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666259);
		NativeMethodInfoPtr_SetCardImageSettingGender_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666260);
		NativeMethodInfoPtr_GetCardImageSettingSkinToneIndex_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666261);
		NativeMethodInfoPtr_SetCardImageSettingSkinToneIndex_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666262);
		NativeMethodInfoPtr_GetCardImageSettingFace_Public_Static_AnimationNames_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666263);
		NativeMethodInfoPtr_SetCardImageSettingFace_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666264);
		NativeMethodInfoPtr_GetCardImageSettingBodyExpression_Public_Static_AnimationNames_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666265);
		NativeMethodInfoPtr_SetCardImageSettingBodyExpression_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666266);
		NativeMethodInfoPtr_GetCardImageSettingBodyExpressionFrameNumber_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666267);
		NativeMethodInfoPtr_SetCardImageSettingBodyExpressionFrameNumber_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666268);
		NativeMethodInfoPtr_GetCardCostValue_Public_Static_Int32_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666269);
		NativeMethodInfoPtr_GetCardFire_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666270);
		NativeMethodInfoPtr_GetCardAir_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666271);
		NativeMethodInfoPtr_GetCardWater_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666272);
		NativeMethodInfoPtr_GetCardEarth_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666273);
		NativeMethodInfoPtr_GetCardValueHelper_Private_Static_Int32_Int32_Card_Boolean_Boolean_Card_Card_Int32_Int32_Card_Card_Card_Card_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666274);
		NativeMethodInfoPtr_CanCardTargetSpecificBoardSlot_Public_Static_Boolean_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666275);
		NativeMethodInfoPtr_CanBeTurnedIntoInventoryItem_Public_Static_Boolean_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666276);
		NativeMethodInfoPtr_GetCardInventoryBlockType_Public_Static_BlockType_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666277);
		NativeMethodInfoPtr_GetCardBlockRarity_Public_Static_ItemRollValuation_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666278);
		NativeMethodInfoPtr_GetBlockRarityFromCardRarity_Public_Static_ItemRollValuation_CardRarity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666279);
		NativeMethodInfoPtr_GetCardPackTypeByBlockType_Public_Static_CardPackType_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666280);
		NativeMethodInfoPtr_IsValidCardBackConsumableItem_Public_Static_Boolean_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666281);
		NativeMethodInfoPtr_IsBlockCardBackConsumableItem_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666282);
		NativeMethodInfoPtr_GetCardBackTypeByBlockType_Public_Static_CardBacks_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666283);
		NativeMethodInfoPtr_GetBlockTypeByCardBackType_Public_Static_BlockType_CardBacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666284);
		NativeMethodInfoPtr_GetPlayerBodyExpressionForCardGameUI_Public_Static_AnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666285);
		NativeMethodInfoPtr_GetPossibleCardsInPack_Public_Static_List_1_CollectionCardData_CardPackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666286);
		NativeMethodInfoPtr_InitCardPackRandomizerHelpers_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666287);
		NativeMethodInfoPtr_IsCardInCardPack_Private_Static_Boolean_Card_CardPackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666288);
		NativeMethodInfoPtr_InitCardImageSettings_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666289);
		NativeMethodInfoPtr_GetCardImageSetting_Public_Static_CardImageSetting_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666290);
		NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666291);
		NativeMethodInfoPtr_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666292);
		NativeMethodInfoPtr_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppReferenceArray_1_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardConfigData>.NativeClassPtr, 100666293);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 57373, RefRangeEnd = 57376, XrefRangeStart = 57363, XrefRangeEnd = 57373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPixelDustAmountFromCard(CollectionCardData card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPixelDustAmountFromCard_Public_Static_Int32_CollectionCardData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 57386, RefRangeEnd = 57390, XrefRangeStart = 57376, XrefRangeEnd = 57386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPixelDustCraftingCostForCard(CollectionCardData card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPixelDustCraftingCostForCard_Public_Static_Int32_CollectionCardData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57390, XrefRangeEnd = 57394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardGameWinnerByteCoinsForWager(int wager, int cutPercentageAsInt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&wager);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cutPercentageAsInt;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameWinnerByteCoinsForWager_Public_Static_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(18)]
	[CachedScanResults(RefRangeStart = 57395, RefRangeEnd = 57413, XrefRangeStart = 57394, XrefRangeEnd = 57395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CollectionCardData IntToCollectionCardData(int rawData)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&rawData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IntToCollectionCardData_Public_Static_CollectionCardData_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CollectionCardData*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int CollectionCardDataToInt(this CollectionCardData data)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&data);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CollectionCardDataToInt_Public_Static_Int32_CollectionCardData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 57413, RefRangeEnd = 57414, XrefRangeStart = 57413, XrefRangeEnd = 57413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CollectionCardData GetNoneCardData()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNoneCardData_Public_Static_CollectionCardData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CollectionCardData*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 57417, RefRangeEnd = 57427, XrefRangeStart = 57414, XrefRangeEnd = 57417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int CountCardsInDeck(List<CollectionCardData> deck)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)deck);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CountCardsInDeck_Public_Static_Int32_List_1_CollectionCardData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 57435, RefRangeEnd = 57439, XrefRangeStart = 57427, XrefRangeEnd = 57435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCardName(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardName_Public_Static_String_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57439, XrefRangeEnd = 57445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardName(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardName_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57445, XrefRangeEnd = 57453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCardRuleLocalizationKeys(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardRuleLocalizationKeys_Public_Static_String_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57453, XrefRangeEnd = 57457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDefaultCardRuleLocalizationKeys()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultCardRuleLocalizationKeys_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57457, XrefRangeEnd = 57463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardRuleLocalizationKeys(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardRuleLocalizationKeys_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(77)]
	[CachedScanResults(RefRangeStart = 57471, RefRangeEnd = 57548, XrefRangeStart = 57463, XrefRangeEnd = 57471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardType GetCardType(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardType_Public_Static_CardType_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57548, XrefRangeEnd = 57553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardType(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardType_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(22)]
	[CachedScanResults(RefRangeStart = 57561, RefRangeEnd = 57583, XrefRangeStart = 57553, XrefRangeEnd = 57561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardCharacterSide GetCardCharacterSide(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardCharacterSide_Public_Static_CardCharacterSide_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardCharacterSide*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57583, XrefRangeEnd = 57588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardCharacterSide(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardCharacterSide_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 57596, RefRangeEnd = 57612, XrefRangeStart = 57588, XrefRangeEnd = 57596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardRarity GetCardRarity(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardRarity_Public_Static_CardRarity_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardRarity*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57612, XrefRangeEnd = 57617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardRarity(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardRarity_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 57625, RefRangeEnd = 57627, XrefRangeStart = 57617, XrefRangeEnd = 57625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardEdition GetCardEdition(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardEdition_Public_Static_CardEdition_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardEdition*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57627, XrefRangeEnd = 57632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardEdition(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardEdition_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 57645, RefRangeEnd = 57651, XrefRangeStart = 57632, XrefRangeEnd = 57645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool GetIsCraftable(CollectionCardData cardData)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIsCraftable_Public_Static_Boolean_CollectionCardData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57651, XrefRangeEnd = 57660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetIsCraftable(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetIsCraftable_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 57661, RefRangeEnd = 57662, XrefRangeStart = 57660, XrefRangeEnd = 57661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CollectionCardData GetCollectionCardDataFromInventoryBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCollectionCardDataFromInventoryBlockType_Public_Static_CollectionCardData_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CollectionCardData*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 57665, RefRangeEnd = 57667, XrefRangeStart = 57662, XrefRangeEnd = 57665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CollectionCardData GetCollectionCardDataFromInventoryBlockType(PlayerData.InventoryKey ik)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ik);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCollectionCardDataFromInventoryBlockType_Public_Static_CollectionCardData_InventoryKey_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CollectionCardData*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsStarterCard(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsStarterCard_Public_Static_Boolean_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(33)]
	[CachedScanResults(RefRangeStart = 57675, RefRangeEnd = 57708, XrefRangeStart = 57667, XrefRangeEnd = 57675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardFire(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardFire_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57708, XrefRangeEnd = 57713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardFire(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardFire_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(33)]
	[CachedScanResults(RefRangeStart = 57721, RefRangeEnd = 57754, XrefRangeStart = 57713, XrefRangeEnd = 57721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardAir(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardAir_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57754, XrefRangeEnd = 57759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardAir(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardAir_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(33)]
	[CachedScanResults(RefRangeStart = 57767, RefRangeEnd = 57800, XrefRangeStart = 57759, XrefRangeEnd = 57767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardWater(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardWater_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57800, XrefRangeEnd = 57805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardWater(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardWater_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(33)]
	[CachedScanResults(RefRangeStart = 57813, RefRangeEnd = 57846, XrefRangeStart = 57805, XrefRangeEnd = 57813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardEarth(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardEarth_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57846, XrefRangeEnd = 57851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardEarth(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardEarth_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 57859, RefRangeEnd = 57865, XrefRangeStart = 57851, XrefRangeEnd = 57859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static EffectCardRules GetEffectCardRules(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEffectCardRules_Public_Static_EffectCardRules_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(EffectCardRules*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57865, XrefRangeEnd = 57870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetEffectCardRules(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEffectCardRules_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(29)]
	[CachedScanResults(RefRangeStart = 57878, RefRangeEnd = 57907, XrefRangeStart = 57870, XrefRangeEnd = 57878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ActionCardRules GetActionCardRules(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetActionCardRules_Public_Static_ActionCardRules_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(ActionCardRules*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57907, XrefRangeEnd = 57912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetActionCardRules(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetActionCardRules_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(18)]
	[CachedScanResults(RefRangeStart = 57920, RefRangeEnd = 57938, XrefRangeStart = 57912, XrefRangeEnd = 57920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetEffectOrActionCardX1Value(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEffectOrActionCardX1Value_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57938, XrefRangeEnd = 57943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetEffectOrActionCardX1Value(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEffectOrActionCardX1Value_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 57951, RefRangeEnd = 57957, XrefRangeStart = 57943, XrefRangeEnd = 57951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetEffectOrActionCardX2Value(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEffectOrActionCardX2Value_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57957, XrefRangeEnd = 57962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetEffectOrActionCardX2Value(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEffectOrActionCardX2Value_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 57970, RefRangeEnd = 57976, XrefRangeStart = 57962, XrefRangeEnd = 57970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetEffectOrActionCardX3Value(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEffectOrActionCardX3Value_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 57976, XrefRangeEnd = 57981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetEffectOrActionCardX3Value(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetEffectOrActionCardX3Value_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 57990, RefRangeEnd = 57992, XrefRangeStart = 57981, XrefRangeEnd = 57990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<World.BlockType> GetCardImageSettingGears(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingGears_Public_Static_Il2CppStructArray_1_BlockType_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58000, RefRangeEnd = 58001, XrefRangeStart = 57992, XrefRangeEnd = 58000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AIEnemyType GetCardImageSettingAIEnemyType(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingAIEnemyType_Public_Static_AIEnemyType_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58001, XrefRangeEnd = 58005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AIEnemyType GetDefaultCardImageSettingAIEnemyType()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultCardImageSettingAIEnemyType_Public_Static_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58013, RefRangeEnd = 58014, XrefRangeStart = 58005, XrefRangeEnd = 58013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static InfoNPCVisualType GetCardImageSettingInfoNPCVisualType(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingInfoNPCVisualType_Public_Static_InfoNPCVisualType_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(InfoNPCVisualType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58014, XrefRangeEnd = 58018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static InfoNPCVisualType GetDefaultCardImageSettingInfoNPCVisualType()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultCardImageSettingInfoNPCVisualType_Public_Static_InfoNPCVisualType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(InfoNPCVisualType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58026, RefRangeEnd = 58027, XrefRangeStart = 58018, XrefRangeEnd = 58026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static QuestNPCVisualType GetCardImageSettingQuestNPCVisualType(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingQuestNPCVisualType_Public_Static_QuestNPCVisualType_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(QuestNPCVisualType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58027, XrefRangeEnd = 58031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static QuestNPCVisualType GetDefaultCardImageSettingQuestNPCVisualType()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultCardImageSettingQuestNPCVisualType_Public_Static_QuestNPCVisualType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(QuestNPCVisualType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58039, RefRangeEnd = 58040, XrefRangeStart = 58031, XrefRangeEnd = 58039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static VendorNPCVisualLookType GetCardImageSettingVendorNPCVisualLookType(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingVendorNPCVisualLookType_Public_Static_VendorNPCVisualLookType_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(VendorNPCVisualLookType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58040, XrefRangeEnd = 58044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static VendorNPCVisualLookType GetDefaultCardImageSettingVendorNPCVisualLookType()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultCardImageSettingVendorNPCVisualLookType_Public_Static_VendorNPCVisualLookType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(VendorNPCVisualLookType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58044, XrefRangeEnd = 58112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardImageSettingGears(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardImageSettingGears_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58120, RefRangeEnd = 58121, XrefRangeStart = 58112, XrefRangeEnd = 58120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PlayerData.Gender GetCardImageSettingGender(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingGender_Public_Static_Gender_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.Gender*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58121, XrefRangeEnd = 58126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardImageSettingGender(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardImageSettingGender_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58134, RefRangeEnd = 58135, XrefRangeStart = 58126, XrefRangeEnd = 58134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardImageSettingSkinToneIndex(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingSkinToneIndex_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58135, XrefRangeEnd = 58140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardImageSettingSkinToneIndex(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardImageSettingSkinToneIndex_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58148, RefRangeEnd = 58149, XrefRangeStart = 58140, XrefRangeEnd = 58148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AnimationNames GetCardImageSettingFace(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingFace_Public_Static_AnimationNames_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58149, XrefRangeEnd = 58154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardImageSettingFace(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardImageSettingFace_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58162, RefRangeEnd = 58163, XrefRangeStart = 58154, XrefRangeEnd = 58162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AnimationNames GetCardImageSettingBodyExpression(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingBodyExpression_Public_Static_AnimationNames_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58163, XrefRangeEnd = 58168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardImageSettingBodyExpression(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardImageSettingBodyExpression_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58176, RefRangeEnd = 58177, XrefRangeStart = 58168, XrefRangeEnd = 58176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardImageSettingBodyExpressionFrameNumber(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSettingBodyExpressionFrameNumber_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58177, XrefRangeEnd = 58182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCardImageSettingBodyExpressionFrameNumber(string newValue, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardImageSettingBodyExpressionFrameNumber_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 58186, RefRangeEnd = 58194, XrefRangeStart = 58182, XrefRangeEnd = 58186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardCostValue(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardCostValue_Public_Static_Int32_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 58255, RefRangeEnd = 58257, XrefRangeStart = 58194, XrefRangeEnd = 58255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardFire(Card card, bool isOpponentCard, bool isOpponentTurn, Card playerEffectCard, Card opponentEffectCard, Card playerThisTurnActionCard, Card playerLastTurnActionCard, Card opponentThisTurnActionCard, Card opponentLastTurnActionCard)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[9];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentCard;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentTurn;
		*(Card**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerLastTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentLastTurnActionCard;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardFire_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 58319, RefRangeEnd = 58321, XrefRangeStart = 58257, XrefRangeEnd = 58319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardAir(Card card, bool isOpponentCard, bool isOpponentTurn, Card playerEffectCard, Card opponentEffectCard, Card playerThisTurnActionCard, Card playerLastTurnActionCard, Card opponentThisTurnActionCard, Card opponentLastTurnActionCard)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[9];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentCard;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentTurn;
		*(Card**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerLastTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentLastTurnActionCard;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardAir_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 58379, RefRangeEnd = 58381, XrefRangeStart = 58321, XrefRangeEnd = 58379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardWater(Card card, bool isOpponentCard, bool isOpponentTurn, Card playerEffectCard, Card opponentEffectCard, Card playerThisTurnActionCard, Card playerLastTurnActionCard, Card opponentThisTurnActionCard, Card opponentLastTurnActionCard)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[9];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentCard;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentTurn;
		*(Card**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerLastTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentLastTurnActionCard;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardWater_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 58442, RefRangeEnd = 58444, XrefRangeStart = 58381, XrefRangeEnd = 58442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardEarth(Card card, bool isOpponentCard, bool isOpponentTurn, Card playerEffectCard, Card opponentEffectCard, Card playerThisTurnActionCard, Card playerLastTurnActionCard, Card opponentThisTurnActionCard, Card opponentLastTurnActionCard)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[9];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentCard;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentTurn;
		*(Card**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerLastTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentLastTurnActionCard;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardEarth_Public_Static_Int32_Card_Boolean_Boolean_Card_Card_Card_Card_Card_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 58561, RefRangeEnd = 58565, XrefRangeStart = 58444, XrefRangeEnd = 58561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetCardValueHelper(int cardValue, Card card, bool isOpponentCard, bool isOpponentTurn, Card playerEffectCard, Card opponentEffectCard, int playerEffectCardElementalValue, int opponentEffectCardElementalValue, Card playerThisTurnActionCard, Card playerLastTurnActionCard, Card opponentThisTurnActionCard, Card opponentLastTurnActionCard, ref bool undoPlayerEffectCardBonusAndAdditionalEffect, ref bool undoPlayerEffectCardAdditionalEffect, ref bool undoOpponentEffectCardBonusAndAdditionalEffect, ref bool undoOpponentEffectCardAdditionalEffect)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[16];
		*ptr = (nint)(&cardValue);
		*(Card**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &card;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentCard;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponentTurn;
		*(Card**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerEffectCard;
		*(Card**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentEffectCard;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerEffectCardElementalValue;
		*(int**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentEffectCardElementalValue;
		*(Card**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerLastTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)10u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentThisTurnActionCard;
		*(Card**)((byte*)ptr + checked((nuint)11u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentLastTurnActionCard;
		*(void**)((byte*)ptr + checked((nuint)12u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref undoPlayerEffectCardBonusAndAdditionalEffect);
		*(void**)((byte*)ptr + checked((nuint)13u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref undoPlayerEffectCardAdditionalEffect);
		*(void**)((byte*)ptr + checked((nuint)14u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref undoOpponentEffectCardBonusAndAdditionalEffect);
		*(void**)((byte*)ptr + checked((nuint)15u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref undoOpponentEffectCardAdditionalEffect);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardValueHelper_Private_Static_Int32_Int32_Card_Boolean_Boolean_Card_Card_Int32_Int32_Card_Card_Card_Card_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58575, RefRangeEnd = 58576, XrefRangeStart = 58565, XrefRangeEnd = 58575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanCardTargetSpecificBoardSlot(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanCardTargetSpecificBoardSlot_Public_Static_Boolean_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58580, RefRangeEnd = 58581, XrefRangeStart = 58576, XrefRangeEnd = 58580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanBeTurnedIntoInventoryItem(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanBeTurnedIntoInventoryItem_Public_Static_Boolean_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 58581, RefRangeEnd = 58587, XrefRangeStart = 58581, XrefRangeEnd = 58581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static World.BlockType GetCardInventoryBlockType(CollectionCardData cardData)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardInventoryBlockType_Public_Static_BlockType_CollectionCardData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58587, XrefRangeEnd = 58594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ItemRollValuation GetCardBlockRarity(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardBlockRarity_Public_Static_ItemRollValuation_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(ItemRollValuation*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static ItemRollValuation GetBlockRarityFromCardRarity(CardRarity cardRarity)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardRarity);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockRarityFromCardRarity_Public_Static_ItemRollValuation_CardRarity_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(ItemRollValuation*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 58594, RefRangeEnd = 58597, XrefRangeStart = 58594, XrefRangeEnd = 58594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardPackType GetCardPackTypeByBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardPackTypeByBlockType_Public_Static_CardPackType_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardPackType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 58597, XrefRangeEnd = 58600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsValidCardBackConsumableItem(PlayerData.InventoryKey backItem)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&backItem);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidCardBackConsumableItem_Public_Static_Boolean_InventoryKey_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsBlockCardBackConsumableItem(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBlockCardBackConsumableItem_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static CardBacks GetCardBackTypeByBlockType(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardBackTypeByBlockType_Public_Static_CardBacks_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardBacks*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static World.BlockType GetBlockTypeByCardBackType(CardBacks back)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&back);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockTypeByCardBackType_Public_Static_BlockType_CardBacks_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 58606, RefRangeEnd = 58610, XrefRangeStart = 58600, XrefRangeEnd = 58606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AnimationNames GetPlayerBodyExpressionForCardGameUI(int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerBodyExpressionForCardGameUI_Public_Static_AnimationNames_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58632, RefRangeEnd = 58633, XrefRangeStart = 58610, XrefRangeEnd = 58632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<CollectionCardData> GetPossibleCardsInPack(CardPackType cardPackType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardPackType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPossibleCardsInPack_Public_Static_List_1_CollectionCardData_CardPackType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<CollectionCardData>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58753, RefRangeEnd = 58754, XrefRangeStart = 58633, XrefRangeEnd = 58753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitCardPackRandomizerHelpers()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitCardPackRandomizerHelpers_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 58756, RefRangeEnd = 58761, XrefRangeStart = 58754, XrefRangeEnd = 58756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsCardInCardPack(Card card, CardPackType cardPackType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&card);
		*(CardPackType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardPackType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCardInCardPack_Private_Static_Boolean_Card_CardPackType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58810, RefRangeEnd = 58811, XrefRangeStart = 58761, XrefRangeEnd = 58810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitCardImageSettings()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitCardImageSettings_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 58821, RefRangeEnd = 58823, XrefRangeStart = 58811, XrefRangeEnd = 58821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardImageSetting GetCardImageSetting(Card card)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardImageSetting_Public_Static_CardImageSetting_Card_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardImageSetting>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58924, RefRangeEnd = 58925, XrefRangeStart = 58823, XrefRangeEnd = 58924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Init()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 58929, RefRangeEnd = 58932, XrefRangeStart = 58925, XrefRangeEnd = 58929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitArrayWithDefaultValue<T>(T defaultValue, ref Il2CppArrayBase<T> array, int amount)
	{
		//IL_0045->IL0048: Incompatible stack types: I vs Ref
		//IL_0038->IL0048: Incompatible stack types: I vs Ref
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		ref T reference;
		if (!typeof(T).IsValueType)
		{
			object obj = defaultValue;
			reference = ref *(_003F*)((!(obj is string)) ? IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)((obj is Il2CppObjectBase) ? obj : null)) : IL2CPP.ManagedStringToIl2Cpp(obj as string));
		}
		else
		{
			reference = ref defaultValue;
		}
		*ptr = (nint)Unsafe.AsPointer(ref reference);
		byte* num = (byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*(System.IntPtr**)num = &intPtr;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, (System.IntPtr)0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppArrayBase<T>(intPtr4));
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 58938, RefRangeEnd = 58939, XrefRangeStart = 58932, XrefRangeEnd = 58938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitArrayWithDefaultValue<T>(T defaultValue, ref Il2CppReferenceArray<Il2CppArrayBase<T>> array, int amount)
	{
		//IL_0045->IL0048: Incompatible stack types: I vs Ref
		//IL_0038->IL0048: Incompatible stack types: I vs Ref
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		ref T reference;
		if (!typeof(T).IsValueType)
		{
			object obj = defaultValue;
			reference = ref *(_003F*)((!(obj is string)) ? IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)((obj is Il2CppObjectBase) ? obj : null)) : IL2CPP.ManagedStringToIl2Cpp(obj as string));
		}
		else
		{
			reference = ref defaultValue;
		}
		*ptr = (nint)Unsafe.AsPointer(ref reference);
		byte* num = (byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)array);
		*(System.IntPtr**)num = &intPtr;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
		Unsafe.SkipInit(out System.IntPtr intPtr3);
		System.IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MethodInfoStoreGeneric_InitArrayWithDefaultValue_Private_Static_Void_T_byref_Il2CppReferenceArray_1_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, (System.IntPtr)0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		System.IntPtr intPtr4 = intPtr;
		array = ((intPtr4 == (System.IntPtr)0) ? null : new Il2CppReferenceArray<Il2CppArrayBase<T>>(intPtr4));
	}

	public CardConfigData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
