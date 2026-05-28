using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class QuestGivers : Il2CppSystem.Object
{
	public class QuestItem : Il2CppSystem.Object
	{
		public enum QuestItemType
		{
			NONE,
			GEM,
			VIP,
			XP,
			BLOCK,
			SEED,
			CONSUMABLE,
			BLOCKWATER,
			WEAPON,
			THROWABLE,
			BLOCKBACKGROUND,
			WEARABLEITEM,
			FAMILIAR,
			FAMFOOD,
			BLOCKWIRING
		}

		private static readonly System.IntPtr NativeFieldInfoPtr_id;

		private static readonly System.IntPtr NativeFieldInfoPtr_itemType;

		private static readonly System.IntPtr NativeFieldInfoPtr_amount;

		private static readonly System.IntPtr NativeFieldInfoPtr_blockType;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string id
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_id)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe QuestItemType itemType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemType);
				return *(QuestItemType*)num;
			}
			set
			{
				*(QuestItemType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemType)) = questItemType;
			}
		}

		public unsafe int amount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amount)) = num;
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

		static QuestItem()
		{
			Il2CppClassPointerStore<QuestItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, "QuestItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuestItem>.NativeClassPtr);
			NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestItem>.NativeClassPtr, "id");
			NativeFieldInfoPtr_itemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestItem>.NativeClassPtr, "itemType");
			NativeFieldInfoPtr_amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestItem>.NativeClassPtr, "amount");
			NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestItem>.NativeClassPtr, "blockType");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestItem>.NativeClassPtr, 100678299);
		}

		[CallerCount(0)]
		public unsafe QuestItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuestItem>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public QuestItem(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class QuestGiverPhase : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_questGiverID;

		private static readonly System.IntPtr NativeFieldInfoPtr_startTitle;

		private static readonly System.IntPtr NativeFieldInfoPtr_startDescription;

		private static readonly System.IntPtr NativeFieldInfoPtr_shortDescription;

		private static readonly System.IntPtr NativeFieldInfoPtr_endDescription;

		private static readonly System.IntPtr NativeFieldInfoPtr_confirmPopupText;

		private static readonly System.IntPtr NativeFieldInfoPtr_eventRequirement;

		private static readonly System.IntPtr NativeFieldInfoPtr_wave;

		private static readonly System.IntPtr NativeFieldInfoPtr_isWaveStep;

		private static readonly System.IntPtr NativeFieldInfoPtr_myQuestStep;

		private static readonly System.IntPtr NativeFieldInfoPtr_completeRequirements;

		private static readonly System.IntPtr NativeFieldInfoPtr_prizes;

		private static readonly System.IntPtr NativeFieldInfoPtr_xpGiven;

		private static readonly System.IntPtr NativeFieldInfoPtr_requirementsAreAlternative;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetWave_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsWaveStep_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetXP_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_String_QuestItem_QuestItem_QuestItem_Boolean_QuestItem_Int32_Int32_Boolean_WorldRandomEventType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_StartDescription_Private_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_ShortDescription_Private_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_get_EndDescription_Private_get_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetStartTitle_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetStartDescription_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetShortDescription_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetEndDescription_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetCompleteRequirements_Public_Dictionary_2_String_QuestItem_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRequirement_Public_InventoryKey_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItemRequirementAmount_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPrizes_Public_Dictionary_2_String_QuestItem_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_DoesQuestPhaseHaveRequirements_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsCompleted_Public_Boolean_PlayerData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsRequiredEventActive_Public_Boolean_0;

		public unsafe string questGiverID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questGiverID);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questGiverID)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string startTitle
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTitle);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTitle)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string startDescription
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDescription);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDescription)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string shortDescription
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shortDescription);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shortDescription)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string endDescription
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endDescription);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endDescription)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string confirmPopupText
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_confirmPopupText);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_confirmPopupText)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe WorldRandomEventType eventRequirement
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eventRequirement);
				return *(WorldRandomEventType*)num;
			}
			set
			{
				*(WorldRandomEventType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eventRequirement)) = worldRandomEventType;
			}
		}

		public unsafe int wave
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wave);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wave)) = num;
			}
		}

		public unsafe bool isWaveStep
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isWaveStep);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isWaveStep)) = flag;
			}
		}

		public unsafe int myQuestStep
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myQuestStep);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myQuestStep)) = num;
			}
		}

		public unsafe Dictionary<string, QuestItem> completeRequirements
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completeRequirements);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, QuestItem>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_completeRequirements)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
			}
		}

		public unsafe Dictionary<string, QuestItem> prizes
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prizes);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, QuestItem>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_prizes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
			}
		}

		public unsafe int xpGiven
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xpGiven);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xpGiven)) = num;
			}
		}

		public unsafe bool requirementsAreAlternative
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requirementsAreAlternative);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_requirementsAreAlternative)) = flag;
			}
		}

		public unsafe string StartDescription
		{
			[CallerCount(732)]
			[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_StartDescription_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		public unsafe string ShortDescription
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 3104, RefRangeEnd = 3109, XrefRangeStart = 3104, XrefRangeEnd = 3109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_ShortDescription_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		public unsafe string EndDescription
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_EndDescription_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		static QuestGiverPhase()
		{
			Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, "QuestGiverPhase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr);
			NativeFieldInfoPtr_questGiverID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "questGiverID");
			NativeFieldInfoPtr_startTitle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "startTitle");
			NativeFieldInfoPtr_startDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "startDescription");
			NativeFieldInfoPtr_shortDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "shortDescription");
			NativeFieldInfoPtr_endDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "endDescription");
			NativeFieldInfoPtr_confirmPopupText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "confirmPopupText");
			NativeFieldInfoPtr_eventRequirement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "eventRequirement");
			NativeFieldInfoPtr_wave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "wave");
			NativeFieldInfoPtr_isWaveStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "isWaveStep");
			NativeFieldInfoPtr_myQuestStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "myQuestStep");
			NativeFieldInfoPtr_completeRequirements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "completeRequirements");
			NativeFieldInfoPtr_prizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "prizes");
			NativeFieldInfoPtr_xpGiven = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "xpGiven");
			NativeFieldInfoPtr_requirementsAreAlternative = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, "requirementsAreAlternative");
			NativeMethodInfoPtr_GetWave_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678300);
			NativeMethodInfoPtr_IsWaveStep_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678301);
			NativeMethodInfoPtr_GetXP_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678302);
			NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_String_QuestItem_QuestItem_QuestItem_Boolean_QuestItem_Int32_Int32_Boolean_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678303);
			NativeMethodInfoPtr_get_StartDescription_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678304);
			NativeMethodInfoPtr_get_ShortDescription_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678305);
			NativeMethodInfoPtr_get_EndDescription_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678306);
			NativeMethodInfoPtr_GetStartTitle_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678307);
			NativeMethodInfoPtr_GetStartDescription_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678308);
			NativeMethodInfoPtr_GetShortDescription_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678309);
			NativeMethodInfoPtr_GetEndDescription_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678310);
			NativeMethodInfoPtr_GetCompleteRequirements_Public_Dictionary_2_String_QuestItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678311);
			NativeMethodInfoPtr_GetItemRequirement_Public_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678312);
			NativeMethodInfoPtr_GetItemRequirementAmount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678313);
			NativeMethodInfoPtr_GetPrizes_Public_Dictionary_2_String_QuestItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678314);
			NativeMethodInfoPtr_DoesQuestPhaseHaveRequirements_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678315);
			NativeMethodInfoPtr_IsCompleted_Public_Boolean_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678316);
			NativeMethodInfoPtr_IsRequiredEventActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr, 100678317);
		}

		[CallerCount(0)]
		public unsafe int GetWave()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWave_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe bool IsWaveStep()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWaveStep_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetXP()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetXP_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 259633, RefRangeEnd = 259635, XrefRangeStart = 259608, XrefRangeEnd = 259633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuestGiverPhase(string _questGiverID, string _startTitle, string _startDescription, string _endDescription, string _shortDescription, string _confirm, QuestItem requirementItem1, QuestItem requirementItem2, QuestItem requirementItem3, bool altRequirements, QuestItem prizeItem, int xpGiven, int wave, bool isWaveStep, WorldRandomEventType eventRequirement)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuestGiverPhase>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[15];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(_questGiverID);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(_startTitle);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(_startDescription);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(_endDescription);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(_shortDescription);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(_confirm);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)requirementItem1);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)requirementItem2);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)requirementItem3);
			*(bool**)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(System.IntPtr)))) = &altRequirements;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)10u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)prizeItem);
			*(int**)((byte*)ptr + checked((nuint)11u * unchecked((nuint)sizeof(System.IntPtr)))) = &xpGiven;
			*(int**)((byte*)ptr + checked((nuint)12u * unchecked((nuint)sizeof(System.IntPtr)))) = &wave;
			*(bool**)((byte*)ptr + checked((nuint)13u * unchecked((nuint)sizeof(System.IntPtr)))) = &isWaveStep;
			*(WorldRandomEventType**)((byte*)ptr + checked((nuint)14u * unchecked((nuint)sizeof(System.IntPtr)))) = &eventRequirement;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_String_QuestItem_QuestItem_QuestItem_Boolean_QuestItem_Int32_Int32_Boolean_WorldRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 259672, RefRangeEnd = 259673, XrefRangeStart = 259635, XrefRangeEnd = 259672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStartTitle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStartTitle_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259673, XrefRangeEnd = 259768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStartDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStartDescription_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 259841, RefRangeEnd = 259842, XrefRangeStart = 259768, XrefRangeEnd = 259841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetShortDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShortDescription_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259842, XrefRangeEnd = 259863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetEndDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEndDescription_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		public unsafe Dictionary<string, QuestItem> GetCompleteRequirements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCompleteRequirements_Public_Dictionary_2_String_QuestItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, QuestItem>>(intPtr) : null;
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 259877, RefRangeEnd = 259882, XrefRangeStart = 259863, XrefRangeEnd = 259877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerData.InventoryKey GetItemRequirement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRequirement_Public_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(PlayerData.InventoryKey*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 259890, RefRangeEnd = 259894, XrefRangeStart = 259882, XrefRangeEnd = 259890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetItemRequirementAmount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemRequirementAmount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe Dictionary<string, QuestItem> GetPrizes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPrizes_Public_Dictionary_2_String_QuestItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, QuestItem>>(intPtr) : null;
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259894, XrefRangeEnd = 259902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesQuestPhaseHaveRequirements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesQuestPhaseHaveRequirements_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 259928, RefRangeEnd = 259929, XrefRangeStart = 259902, XrefRangeEnd = 259928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCompleted(PlayerData playerData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCompleted_Public_Boolean_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 259942, RefRangeEnd = 259947, XrefRangeStart = 259929, XrefRangeEnd = 259942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRequiredEventActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsRequiredEventActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public QuestGiverPhase(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class QuestGiver : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_ID;

		private static readonly System.IntPtr NativeFieldInfoPtr_unavailableText;

		private static readonly System.IntPtr NativeFieldInfoPtr_isSimpleQuest;

		private static readonly System.IntPtr NativeFieldInfoPtr_questLine;

		private static readonly System.IntPtr NativeFieldInfoPtr_waveCounts;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetWaveCount_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetWaveStepCount_Public_Int32_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetID_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetUnavailableText_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CheckCanPlayerCompletePhase_Public_Boolean_Int32_PlayerData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsSimpleQuest_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetSimpleQuest_Public_Void_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsPermanentQuest_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsRepeatableQuest_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddToQuestLine_Public_Void_QuestGiverPhase_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetQuestlineLength_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPhaseInfo_Public_QuestGiverPhase_Int16_0;

		public unsafe string ID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ID);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ID)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string unavailableText
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_unavailableText);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_unavailableText)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe bool isSimpleQuest
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSimpleQuest);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSimpleQuest)) = flag;
			}
		}

		public unsafe List<QuestGiverPhase> questLine
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questLine);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<QuestGiverPhase>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_questLine)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe List<int> waveCounts
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waveCounts);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waveCounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		static QuestGiver()
		{
			Il2CppClassPointerStore<QuestGiver>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, "QuestGiver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr);
			NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, "ID");
			NativeFieldInfoPtr_unavailableText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, "unavailableText");
			NativeFieldInfoPtr_isSimpleQuest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, "isSimpleQuest");
			NativeFieldInfoPtr_questLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, "questLine");
			NativeFieldInfoPtr_waveCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, "waveCounts");
			NativeMethodInfoPtr_GetWaveCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678318);
			NativeMethodInfoPtr_GetWaveStepCount_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678319);
			NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678320);
			NativeMethodInfoPtr_GetID_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678321);
			NativeMethodInfoPtr_GetUnavailableText_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678322);
			NativeMethodInfoPtr_CheckCanPlayerCompletePhase_Public_Boolean_Int32_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678323);
			NativeMethodInfoPtr_IsSimpleQuest_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678324);
			NativeMethodInfoPtr_SetSimpleQuest_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678325);
			NativeMethodInfoPtr_IsPermanentQuest_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678326);
			NativeMethodInfoPtr_IsRepeatableQuest_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678327);
			NativeMethodInfoPtr_AddToQuestLine_Public_Void_QuestGiverPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678328);
			NativeMethodInfoPtr_GetQuestlineLength_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678329);
			NativeMethodInfoPtr_GetPhaseInfo_Public_QuestGiverPhase_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr, 100678330);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259947, XrefRangeEnd = 259948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetWaveCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWaveCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259948, XrefRangeEnd = 259950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetWaveStepCount(int wave)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&wave);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWaveStepCount_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 259967, RefRangeEnd = 259968, XrefRangeStart = 259950, XrefRangeEnd = 259967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuestGiver(string id)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuestGiver>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe string GetID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetID_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259968, XrefRangeEnd = 259972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetUnavailableText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetUnavailableText_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259972, XrefRangeEnd = 259974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCanPlayerCompletePhase(int phaseID, PlayerData playerData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&phaseID);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckCanPlayerCompletePhase_Public_Boolean_Int32_PlayerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 21175, RefRangeEnd = 21178, XrefRangeStart = 21175, XrefRangeEnd = 21178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSimpleQuest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsSimpleQuest_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe void SetSimpleQuest(bool simple)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&simple);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSimpleQuest_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259974, XrefRangeEnd = 259990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPermanentQuest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsPermanentQuest_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259990, XrefRangeEnd = 259998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRepeatableQuest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsRepeatableQuest_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 260007, RefRangeEnd = 260009, XrefRangeStart = 259998, XrefRangeEnd = 260007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToQuestLine(QuestGiverPhase phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)phase);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddToQuestLine_Public_Void_QuestGiverPhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 260010, RefRangeEnd = 260012, XrefRangeStart = 260009, XrefRangeEnd = 260010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetQuestlineLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetQuestlineLength_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 260014, RefRangeEnd = 260027, XrefRangeStart = 260012, XrefRangeEnd = 260014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuestGiverPhase GetPhaseInfo(short phaseID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&phaseID);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPhaseInfo_Public_QuestGiverPhase_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<QuestGiverPhase>(intPtr) : null;
		}

		public QuestGiver(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_questGiverList;

	private static readonly System.IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetQuestGiver_Public_Static_QuestGiver_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddNewQuestGiver_Public_Static_Void_QuestGiver_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIDs_Public_Static_List_1_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_QuestItemTypeToInventoryType_Public_Static_InventoryItemType_QuestItemType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVisualTypes_Public_Static_List_1_String_0;

	public unsafe static Dictionary<string, QuestGiver> questGiverList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_questGiverList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, QuestGiver>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_questGiverList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static QuestGivers()
	{
		Il2CppClassPointerStore<QuestGivers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "QuestGivers");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr);
		NativeFieldInfoPtr_questGiverList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, "questGiverList");
		NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, 100678292);
		NativeMethodInfoPtr_GetQuestGiver_Public_Static_QuestGiver_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, 100678293);
		NativeMethodInfoPtr_AddNewQuestGiver_Public_Static_Void_QuestGiver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, 100678294);
		NativeMethodInfoPtr_GetIDs_Public_Static_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, 100678295);
		NativeMethodInfoPtr_QuestItemTypeToInventoryType_Public_Static_InventoryItemType_QuestItemType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, 100678296);
		NativeMethodInfoPtr_GetVisualTypes_Public_Static_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuestGivers>.NativeClassPtr, 100678297);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 260027, XrefRangeEnd = 260038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Init()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 260046, RefRangeEnd = 260052, XrefRangeStart = 260038, XrefRangeEnd = 260046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static QuestGiver GetQuestGiver(string id)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetQuestGiver_Public_Static_QuestGiver_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<QuestGiver>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 260059, RefRangeEnd = 260060, XrefRangeStart = 260052, XrefRangeEnd = 260059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddNewQuestGiver(QuestGiver giver)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)giver);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddNewQuestGiver_Public_Static_Void_QuestGiver_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 260084, RefRangeEnd = 260088, XrefRangeStart = 260060, XrefRangeEnd = 260084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<string> GetIDs()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIDs_Public_Static_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 260088, RefRangeEnd = 260097, XrefRangeStart = 260088, XrefRangeEnd = 260088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PlayerData.InventoryItemType QuestItemTypeToInventoryType(QuestItem.QuestItemType questItemType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&questItemType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_QuestItemTypeToInventoryType_Public_Static_InventoryItemType_QuestItemType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.InventoryItemType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 260097, XrefRangeEnd = 260111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<string> GetVisualTypes()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVisualTypes_Public_Static_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
	}

	public QuestGivers(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
