using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;

public static class ItemPacks : Il2CppSystem.Object
{
	public enum AdSupportType
	{
		NONE,
		REROLL,
		EXTRA_ITEMS,
		FREE_WITH_AD
	}

	public sealed class ItemPack : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_id;

		private static readonly System.IntPtr NativeFieldInfoPtr_categoryId;

		private static readonly System.IntPtr NativeFieldInfoPtr_pictureURL;

		private static readonly System.IntPtr NativeFieldInfoPtr_isVIPOnly;

		private static readonly System.IntPtr NativeFieldInfoPtr_numberOfRandomDropsBucket1;

		private static readonly System.IntPtr NativeFieldInfoPtr_numberOfRandomDropsBucket2;

		private static readonly System.IntPtr NativeFieldInfoPtr_priceInGems;

		private static readonly System.IntPtr NativeFieldInfoPtr_discountInGems;

		private static readonly System.IntPtr NativeFieldInfoPtr_ftueSoldItemID;

		private static readonly System.IntPtr NativeFieldInfoPtr_sureDrops;

		private static readonly System.IntPtr NativeFieldInfoPtr_sureDropAmounts;

		private static readonly System.IntPtr NativeFieldInfoPtr_randomDropsBucket1;

		private static readonly System.IntPtr NativeFieldInfoPtr_randomDropAmountsBucket1;

		private static readonly System.IntPtr NativeFieldInfoPtr_randomDropWeightsBucket1;

		private static readonly System.IntPtr NativeFieldInfoPtr_randomDropValuationsBucket1;

		private static readonly System.IntPtr NativeFieldInfoPtr_randomDropsBucket2;

		private static readonly System.IntPtr NativeFieldInfoPtr_randomDropAmountsBucket2;

		private static readonly System.IntPtr NativeFieldInfoPtr_randomDropWeightsBucket2;

		private static readonly System.IntPtr NativeFieldInfoPtr_randomDropValuationsBucket2;

		private static readonly System.IntPtr NativeFieldInfoPtr_adSupportType;

		private static readonly System.IntPtr NativeFieldInfoPtr_howManyWeGive;

		private static readonly System.IntPtr NativeFieldInfoPtr_limitedTimeStart;

		private static readonly System.IntPtr NativeFieldInfoPtr_limitedTimeEnd;

		private static readonly System.IntPtr NativeFieldInfoPtr_isExclusiveRandom;

		private static readonly System.IntPtr NativeFieldInfoPtr_isSteamOnly;

		private static readonly System.IntPtr NativeFieldInfoPtr_isOneTimeOnly;

		private static readonly System.IntPtr NativeFieldInfoPtr_minClanMemberLevel;

		private static readonly System.IntPtr NativeFieldInfoPtr_clanFactionRequirement;

		private static readonly System.IntPtr NativeFieldInfoPtr_worldRandomEventTypes;

		private static readonly System.IntPtr NativeFieldInfoPtr_worldFakeRandomEventTypes;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Boolean_AdSupportType_Int32_Int16_Int16_Int32_Int32_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_DateTime_DateTime_Boolean_Boolean_Boolean_Int32_ClanFaction_FTUESoldItemID_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_HasValidID_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetFTUESoldItemID_Public_FTUESoldItemID_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ShouldEventsOrOnceAYearActivateItemPack_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ShouldEventsOrOnceAYearActivateItemPack_Public_Boolean_byref_DateTime_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_NotYet_Public_Boolean_DateTime_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_NotAnymore_Public_Boolean_DateTime_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveSureDrop_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveSureDropAmount_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRandomDropsBucket1_Public_Void_InventoryKey_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropsBucket1_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRandomDropAmountsBucket1_Public_Void_Int16_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropAmountsBucket1_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRandomDropWeightsBucket1_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropWeightsBucket1_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddRandomDropValuationsBucket1_Public_Void_ItemRollValuation_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropValuationsBucket1_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropsBucket2_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropAmountsBucket2_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropWeightsBucket2_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropValuationsBucket2_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomDropPossibilityBucket1_Public_Single_Int32_0;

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

		public unsafe string categoryId
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_categoryId);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_categoryId)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string pictureURL
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pictureURL);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pictureURL)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe bool isVIPOnly
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isVIPOnly);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isVIPOnly)) = flag;
			}
		}

		public unsafe short numberOfRandomDropsBucket1
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_numberOfRandomDropsBucket1);
				return *(short*)num;
			}
			set
			{
				*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_numberOfRandomDropsBucket1)) = num;
			}
		}

		public unsafe short numberOfRandomDropsBucket2
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_numberOfRandomDropsBucket2);
				return *(short*)num;
			}
			set
			{
				*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_numberOfRandomDropsBucket2)) = num;
			}
		}

		public unsafe int priceInGems
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_priceInGems);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_priceInGems)) = num;
			}
		}

		public unsafe int discountInGems
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_discountInGems);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_discountInGems)) = num;
			}
		}

		public unsafe FTUESoldItemID ftueSoldItemID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ftueSoldItemID);
				return *(FTUESoldItemID*)num;
			}
			set
			{
				*(FTUESoldItemID*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ftueSoldItemID)) = fTUESoldItemID;
			}
		}

		public unsafe Il2CppStructArray<PlayerData.InventoryKey> sureDrops
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sureDrops);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sureDrops)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<short> sureDropAmounts
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sureDropAmounts);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sureDropAmounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<PlayerData.InventoryKey> randomDropsBucket1
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropsBucket1);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropsBucket1)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<short> randomDropAmountsBucket1
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropAmountsBucket1);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropAmountsBucket1)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> randomDropWeightsBucket1
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropWeightsBucket1);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropWeightsBucket1)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<ItemRollValuation> randomDropValuationsBucket1
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropValuationsBucket1);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<ItemRollValuation>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropValuationsBucket1)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<PlayerData.InventoryKey> randomDropsBucket2
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropsBucket2);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropsBucket2)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<short> randomDropAmountsBucket2
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropAmountsBucket2);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropAmountsBucket2)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> randomDropWeightsBucket2
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropWeightsBucket2);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropWeightsBucket2)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<ItemRollValuation> randomDropValuationsBucket2
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropValuationsBucket2);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<ItemRollValuation>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_randomDropValuationsBucket2)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe AdSupportType adSupportType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adSupportType);
				return *(AdSupportType*)num;
			}
			set
			{
				*(AdSupportType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_adSupportType)) = adSupportType;
			}
		}

		public unsafe int howManyWeGive
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_howManyWeGive);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_howManyWeGive)) = num;
			}
		}

		public unsafe Il2CppSystem.DateTime limitedTimeStart
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_limitedTimeStart);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_limitedTimeStart)) = dateTime;
			}
		}

		public unsafe Il2CppSystem.DateTime limitedTimeEnd
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_limitedTimeEnd);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_limitedTimeEnd)) = dateTime;
			}
		}

		public unsafe bool isExclusiveRandom
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isExclusiveRandom);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isExclusiveRandom)) = flag;
			}
		}

		public unsafe bool isSteamOnly
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSteamOnly);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSteamOnly)) = flag;
			}
		}

		public unsafe bool isOneTimeOnly
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isOneTimeOnly);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isOneTimeOnly)) = flag;
			}
		}

		public unsafe int minClanMemberLevel
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minClanMemberLevel);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minClanMemberLevel)) = num;
			}
		}

		public unsafe ClanFaction clanFactionRequirement
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanFactionRequirement);
				return *(ClanFaction*)num;
			}
			set
			{
				*(ClanFaction*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clanFactionRequirement)) = clanFaction;
			}
		}

		public unsafe List<WorldRandomEventType> worldRandomEventTypes
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldRandomEventTypes);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<WorldRandomEventType>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldRandomEventTypes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe List<WorldFakeRandomEventType> worldFakeRandomEventTypes
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldFakeRandomEventTypes);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<WorldFakeRandomEventType>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_worldFakeRandomEventTypes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		static ItemPack()
		{
			Il2CppClassPointerStore<ItemPack>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "ItemPack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ItemPack>.NativeClassPtr);
			NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "id");
			NativeFieldInfoPtr_categoryId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "categoryId");
			NativeFieldInfoPtr_pictureURL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "pictureURL");
			NativeFieldInfoPtr_isVIPOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "isVIPOnly");
			NativeFieldInfoPtr_numberOfRandomDropsBucket1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "numberOfRandomDropsBucket1");
			NativeFieldInfoPtr_numberOfRandomDropsBucket2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "numberOfRandomDropsBucket2");
			NativeFieldInfoPtr_priceInGems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "priceInGems");
			NativeFieldInfoPtr_discountInGems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "discountInGems");
			NativeFieldInfoPtr_ftueSoldItemID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "ftueSoldItemID");
			NativeFieldInfoPtr_sureDrops = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "sureDrops");
			NativeFieldInfoPtr_sureDropAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "sureDropAmounts");
			NativeFieldInfoPtr_randomDropsBucket1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "randomDropsBucket1");
			NativeFieldInfoPtr_randomDropAmountsBucket1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "randomDropAmountsBucket1");
			NativeFieldInfoPtr_randomDropWeightsBucket1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "randomDropWeightsBucket1");
			NativeFieldInfoPtr_randomDropValuationsBucket1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "randomDropValuationsBucket1");
			NativeFieldInfoPtr_randomDropsBucket2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "randomDropsBucket2");
			NativeFieldInfoPtr_randomDropAmountsBucket2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "randomDropAmountsBucket2");
			NativeFieldInfoPtr_randomDropWeightsBucket2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "randomDropWeightsBucket2");
			NativeFieldInfoPtr_randomDropValuationsBucket2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "randomDropValuationsBucket2");
			NativeFieldInfoPtr_adSupportType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "adSupportType");
			NativeFieldInfoPtr_howManyWeGive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "howManyWeGive");
			NativeFieldInfoPtr_limitedTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "limitedTimeStart");
			NativeFieldInfoPtr_limitedTimeEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "limitedTimeEnd");
			NativeFieldInfoPtr_isExclusiveRandom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "isExclusiveRandom");
			NativeFieldInfoPtr_isSteamOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "isSteamOnly");
			NativeFieldInfoPtr_isOneTimeOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "isOneTimeOnly");
			NativeFieldInfoPtr_minClanMemberLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "minClanMemberLevel");
			NativeFieldInfoPtr_clanFactionRequirement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "clanFactionRequirement");
			NativeFieldInfoPtr_worldRandomEventTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "worldRandomEventTypes");
			NativeFieldInfoPtr_worldFakeRandomEventTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, "worldFakeRandomEventTypes");
			NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678093);
			NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Boolean_AdSupportType_Int32_Int16_Int16_Int32_Int32_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_DateTime_DateTime_Boolean_Boolean_Boolean_Int32_ClanFaction_FTUESoldItemID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678094);
			NativeMethodInfoPtr_HasValidID_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678095);
			NativeMethodInfoPtr_GetFTUESoldItemID_Public_FTUESoldItemID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678096);
			NativeMethodInfoPtr_ShouldEventsOrOnceAYearActivateItemPack_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678097);
			NativeMethodInfoPtr_ShouldEventsOrOnceAYearActivateItemPack_Public_Boolean_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678098);
			NativeMethodInfoPtr_NotYet_Public_Boolean_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678099);
			NativeMethodInfoPtr_NotAnymore_Public_Boolean_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678100);
			NativeMethodInfoPtr_RemoveSureDrop_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678101);
			NativeMethodInfoPtr_RemoveSureDropAmount_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678102);
			NativeMethodInfoPtr_AddRandomDropsBucket1_Public_Void_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678103);
			NativeMethodInfoPtr_RemoveRandomDropsBucket1_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678104);
			NativeMethodInfoPtr_AddRandomDropAmountsBucket1_Public_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678105);
			NativeMethodInfoPtr_RemoveRandomDropAmountsBucket1_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678106);
			NativeMethodInfoPtr_AddRandomDropWeightsBucket1_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678107);
			NativeMethodInfoPtr_RemoveRandomDropWeightsBucket1_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678108);
			NativeMethodInfoPtr_AddRandomDropValuationsBucket1_Public_Void_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678109);
			NativeMethodInfoPtr_RemoveRandomDropValuationsBucket1_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678110);
			NativeMethodInfoPtr_RemoveRandomDropsBucket2_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678111);
			NativeMethodInfoPtr_RemoveRandomDropAmountsBucket2_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678112);
			NativeMethodInfoPtr_RemoveRandomDropWeightsBucket2_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678113);
			NativeMethodInfoPtr_RemoveRandomDropValuationsBucket2_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678114);
			NativeMethodInfoPtr_GetRandomDropPossibilityBucket1_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPack>.NativeClassPtr, 100678115);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 254543, RefRangeEnd = 254545, XrefRangeStart = 254524, XrefRangeEnd = 254543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ItemPack(string itemPackId)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ItemPack>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254588, RefRangeEnd = 254589, XrefRangeStart = 254545, XrefRangeEnd = 254588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ItemPack(string itemPackId, string categoryID, string imageURL, bool isVIPOnly, AdSupportType adSupportType, int howManyWeGiveAfterAd, short randomDropsAmountBucket1, short randomDropsAmountBucket2, int price, int discount, Il2CppStructArray<PlayerData.InventoryKey> guaranteedDrops, Il2CppStructArray<short> guaranteedAmounts, Il2CppStructArray<PlayerData.InventoryKey> lotteryDrops1, Il2CppStructArray<short> lotteryAmounts1, Il2CppStructArray<int> lotteryWeights1, Il2CppStructArray<ItemRollValuation> lotteryItemRollValuations1, Il2CppStructArray<PlayerData.InventoryKey> lotteryDrops2, Il2CppStructArray<short> lotteryAmounts2, Il2CppStructArray<int> lotteryWeights2, Il2CppStructArray<ItemRollValuation> lotteryItemRollValuations2, Il2CppSystem.DateTime startTime, Il2CppSystem.DateTime endTime, bool isExclusiveRandom, bool isSteamOnly, bool isOneTimeOnly, int minClanMemberLevel, ClanFaction clanFactionRequirement, FTUESoldItemID ftueSoldItemID)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ItemPack>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[28];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(categoryID);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(imageURL);
			*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isVIPOnly;
			*(AdSupportType**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &adSupportType;
			*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &howManyWeGiveAfterAd;
			*(short**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &randomDropsAmountBucket1;
			*(short**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &randomDropsAmountBucket2;
			*(int**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &price;
			*(int**)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(System.IntPtr)))) = &discount;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)10u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)guaranteedDrops);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)11u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)guaranteedAmounts);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)12u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryDrops1);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)13u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryAmounts1);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)14u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryWeights1);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)15u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryItemRollValuations1);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)16u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryDrops2);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)17u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryAmounts2);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)18u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryWeights2);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)19u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryItemRollValuations2);
			*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)20u * unchecked((nuint)sizeof(System.IntPtr)))) = &startTime;
			*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)21u * unchecked((nuint)sizeof(System.IntPtr)))) = &endTime;
			*(bool**)((byte*)ptr + checked((nuint)22u * unchecked((nuint)sizeof(System.IntPtr)))) = &isExclusiveRandom;
			*(bool**)((byte*)ptr + checked((nuint)23u * unchecked((nuint)sizeof(System.IntPtr)))) = &isSteamOnly;
			*(bool**)((byte*)ptr + checked((nuint)24u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOneTimeOnly;
			*(int**)((byte*)ptr + checked((nuint)25u * unchecked((nuint)sizeof(System.IntPtr)))) = &minClanMemberLevel;
			*(ClanFaction**)((byte*)ptr + checked((nuint)26u * unchecked((nuint)sizeof(System.IntPtr)))) = &clanFactionRequirement;
			*(FTUESoldItemID**)((byte*)ptr + checked((nuint)27u * unchecked((nuint)sizeof(System.IntPtr)))) = &ftueSoldItemID;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Boolean_AdSupportType_Int32_Int16_Int16_Int32_Int32_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_DateTime_DateTime_Boolean_Boolean_Boolean_Int32_ClanFaction_FTUESoldItemID_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 254592, RefRangeEnd = 254595, XrefRangeStart = 254589, XrefRangeEnd = 254592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasValidID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HasValidID_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 3, RefRangeEnd = 12, XrefRangeStart = 3, XrefRangeEnd = 12, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FTUESoldItemID GetFTUESoldItemID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFTUESoldItemID_Public_FTUESoldItemID_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(FTUESoldItemID*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254595, XrefRangeEnd = 254600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldEventsOrOnceAYearActivateItemPack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldEventsOrOnceAYearActivateItemPack_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 254628, RefRangeEnd = 254632, XrefRangeStart = 254600, XrefRangeEnd = 254628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldEventsOrOnceAYearActivateItemPack(ref Il2CppSystem.DateTime limitedTimeEnd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)Unsafe.AsPointer(ref limitedTimeEnd);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldEventsOrOnceAYearActivateItemPack_Public_Boolean_byref_DateTime_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 254643, RefRangeEnd = 254646, XrefRangeStart = 254632, XrefRangeEnd = 254643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool NotYet(Il2CppSystem.DateTime dateTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&dateTime);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_NotYet_Public_Boolean_DateTime_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 254657, RefRangeEnd = 254660, XrefRangeStart = 254646, XrefRangeEnd = 254657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool NotAnymore(Il2CppSystem.DateTime dateTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&dateTime);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_NotAnymore_Public_Boolean_DateTime_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254675, RefRangeEnd = 254676, XrefRangeStart = 254660, XrefRangeEnd = 254675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveSureDrop(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveSureDrop_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254692, RefRangeEnd = 254693, XrefRangeStart = 254676, XrefRangeEnd = 254692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveSureDropAmount(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveSureDropAmount_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254693, XrefRangeEnd = 254696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRandomDropsBucket1(PlayerData.InventoryKey ik)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&ik);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRandomDropsBucket1_Public_Void_InventoryKey_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254711, RefRangeEnd = 254712, XrefRangeStart = 254696, XrefRangeEnd = 254711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRandomDropsBucket1(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropsBucket1_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254712, XrefRangeEnd = 254715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRandomDropAmountsBucket1(short amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&amount);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRandomDropAmountsBucket1_Public_Void_Int16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254731, RefRangeEnd = 254732, XrefRangeStart = 254715, XrefRangeEnd = 254731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRandomDropAmountsBucket1(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropAmountsBucket1_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254732, XrefRangeEnd = 254735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRandomDropWeightsBucket1(int weight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&weight);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRandomDropWeightsBucket1_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254751, RefRangeEnd = 254752, XrefRangeStart = 254735, XrefRangeEnd = 254751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRandomDropWeightsBucket1(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropWeightsBucket1_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254752, XrefRangeEnd = 254755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRandomDropValuationsBucket1(ItemRollValuation itemRollValuation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&itemRollValuation);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRandomDropValuationsBucket1_Public_Void_ItemRollValuation_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254771, RefRangeEnd = 254772, XrefRangeStart = 254755, XrefRangeEnd = 254771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRandomDropValuationsBucket1(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropValuationsBucket1_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254787, RefRangeEnd = 254788, XrefRangeStart = 254772, XrefRangeEnd = 254787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRandomDropsBucket2(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropsBucket2_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254804, RefRangeEnd = 254805, XrefRangeStart = 254788, XrefRangeEnd = 254804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRandomDropAmountsBucket2(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropAmountsBucket2_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254821, RefRangeEnd = 254822, XrefRangeStart = 254805, XrefRangeEnd = 254821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRandomDropWeightsBucket2(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropWeightsBucket2_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254838, RefRangeEnd = 254839, XrefRangeStart = 254822, XrefRangeEnd = 254838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRandomDropValuationsBucket2(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropValuationsBucket2_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 254840, RefRangeEnd = 254842, XrefRangeStart = 254839, XrefRangeEnd = 254840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetRandomDropPossibilityBucket1(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&index);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomDropPossibilityBucket1_Public_Single_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public ItemPack(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public ItemPack()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ItemPack>.NativeClassPtr))
		{
		}
	}

	public class ByteCoinShopItem : Il2CppSystem.Object
	{
		public enum ErrorType
		{
			None,
			Unknown,
			InvalidID,
			NotFound,
			NotAvailable,
			Timeout,
			VIPOnly,
			OneTimeOnly,
			InventoryFull,
			StackFull,
			CantAfford
		}

		private static readonly System.IntPtr NativeFieldInfoPtr_orderNumber;

		private static readonly System.IntPtr NativeFieldInfoPtr_item;

		private static readonly System.IntPtr NativeFieldInfoPtr_itemPackID;

		private static readonly System.IntPtr NativeFieldInfoPtr_itemAmount;

		private static readonly System.IntPtr NativeFieldInfoPtr_byteCoinPrice;

		private static readonly System.IntPtr NativeFieldInfoPtr_startTimeTicks;

		private static readonly System.IntPtr NativeFieldInfoPtr_endTimeTicks;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetBSON_Public_BSONObject_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsItem_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsItemPack_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItem_Public_BlockType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItemPackID_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetItemAmount_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPrice_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetStartTimeTicks_Public_Int64_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetEndTimeTicks_Public_Int64_0;

		public unsafe int orderNumber
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_orderNumber);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_orderNumber)) = num;
			}
		}

		public unsafe World.BlockType item
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_item);
				return *(World.BlockType*)num;
			}
			set
			{
				*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_item)) = blockType;
			}
		}

		public unsafe string itemPackID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemPackID);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemPackID)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe int itemAmount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemAmount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemAmount)) = num;
			}
		}

		public unsafe int byteCoinPrice
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_byteCoinPrice);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_byteCoinPrice)) = num;
			}
		}

		public unsafe long startTimeTicks
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTimeTicks);
				return *(long*)num;
			}
			set
			{
				*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTimeTicks)) = num;
			}
		}

		public unsafe long endTimeTicks
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTimeTicks);
				return *(long*)num;
			}
			set
			{
				*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTimeTicks)) = num;
			}
		}

		static ByteCoinShopItem()
		{
			Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "ByteCoinShopItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr);
			NativeFieldInfoPtr_orderNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, "orderNumber");
			NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, "item");
			NativeFieldInfoPtr_itemPackID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, "itemPackID");
			NativeFieldInfoPtr_itemAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, "itemAmount");
			NativeFieldInfoPtr_byteCoinPrice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, "byteCoinPrice");
			NativeFieldInfoPtr_startTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, "startTimeTicks");
			NativeFieldInfoPtr_endTimeTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, "endTimeTicks");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678116);
			NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678117);
			NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678118);
			NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678119);
			NativeMethodInfoPtr_GetBSON_Public_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678120);
			NativeMethodInfoPtr_IsItem_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678121);
			NativeMethodInfoPtr_IsItemPack_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678122);
			NativeMethodInfoPtr_GetItem_Public_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678123);
			NativeMethodInfoPtr_GetItemPackID_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678124);
			NativeMethodInfoPtr_GetItemAmount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678125);
			NativeMethodInfoPtr_GetPrice_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678126);
			NativeMethodInfoPtr_GetStartTimeTicks_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678127);
			NativeMethodInfoPtr_GetEndTimeTicks_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr, 100678128);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254842, XrefRangeEnd = 254843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByteCoinShopItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254843, XrefRangeEnd = 254846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Il2CppSystem.Object other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)other);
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

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254897, RefRangeEnd = 254898, XrefRangeStart = 254846, XrefRangeEnd = 254897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByteCoinShopItem(BSONObject bson)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByteCoinShopItem>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 254941, RefRangeEnd = 254943, XrefRangeStart = 254898, XrefRangeEnd = 254941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BSONObject GetBSON()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBSON_Public_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
		}

		[CallerCount(0)]
		public unsafe bool IsItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsItem_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe bool IsItemPack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsItemPack_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 2, RefRangeEnd = 3, XrefRangeStart = 2, XrefRangeEnd = 3, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe World.BlockType GetItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItem_Public_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(World.BlockType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetItemPackID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPackID_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetItemAmount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemAmount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetPrice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPrice_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 3104, RefRangeEnd = 3109, XrefRangeStart = 3104, XrefRangeEnd = 3109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetStartTimeTicks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStartTimeTicks_Public_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe long GetEndTimeTicks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEndTimeTicks_Public_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public ByteCoinShopItem(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr__itemRarities_k__BackingField;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemPacks;

	private static readonly System.IntPtr NativeFieldInfoPtr_iapItemPackIDs;

	private static readonly System.IntPtr NativeFieldInfoPtr_byteCoinShopItems;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemPackInfoSeenFirstTimeSaveKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemPackInfoSeenSaveKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_newItemPacks;

	private static readonly System.IntPtr NativeMethodInfoPtr_set_itemRarities_Private_Static_set_Void_Dictionary_2_InventoryKey_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_itemRarities_Public_Static_get_Dictionary_2_InventoryKey_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddNewItemPack_Public_Static_Void_String_String_String_Boolean_AdSupportType_Int32_Int16_Int16_Int32_Int32_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_DateTime_DateTime_Boolean_Boolean_Boolean_Int32_ClanFaction_FTUESoldItemID_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitIsOnceAYearItemPack_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitIsWorldRandomEventItemPack_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitIsWorldFakeRandomEventItemPack_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddRandomDropBucket1IntoItemPack_Public_Static_Void_byref_ItemPack_BlockType_Byte_Int32_ItemRollValuation_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropBucket1FromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveRandomDropBucket2FromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveSureDropFromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearItemPacks_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetByteCoinShop_Public_Static_List_1_ByteCoinShopItem_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearByteCoinShop_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddByteCoinShopItem_Public_Static_Void_ByteCoinShopItem_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNumberOfRandomDropsOfBucket1_Public_Static_Int16_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNumberOfRandomDropsOfBucket2_Public_Static_Int16_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CouldPackFitToInventory_Public_Static_ItemPackFitResult_String_PlayerData_byref_Int32_byref_InventoryKey_AdSupportType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesItemPackFitInExistingStacks_Public_Static_Boolean_String_byref_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemPack_Public_Static_ItemPack_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemPacksList_Public_Static_List_1_ItemPack_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCategoryIDs_Public_Static_List_1_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerPickItemCorrectly_Private_Static_Boolean_PickUpResult_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckNewItems_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SaveItemPackInfoSeen_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSeenItemPacks_Public_Static_List_1_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitItemPackInfoSeen_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFTUESoldItemID_Public_Static_FTUESoldItemID_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSureDrops_Public_Static_Il2CppStructArray_1_InventoryKey_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSureDropAmounts_Public_Static_Il2CppStructArray_1_Int16_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomDropsOfBucket1_Public_Static_Il2CppStructArray_1_InventoryKey_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomDropAmountsOfBucket1_Public_Static_Il2CppStructArray_1_Int16_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomDropRollValuationsOfBucket1_Public_Static_Il2CppStructArray_1_ItemRollValuation_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomDropsOfBucket2_Public_Static_Il2CppStructArray_1_InventoryKey_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomDropAmountsOfBucket2_Public_Static_Il2CppStructArray_1_Int16_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetRandomDropRollValuationsOfBucket2_Public_Static_Il2CppStructArray_1_ItemRollValuation_String_0;

	public unsafe static Dictionary<PlayerData.InventoryKey, ItemRollValuation> _itemRarities_k__BackingField
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr__itemRarities_k__BackingField, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<PlayerData.InventoryKey, ItemRollValuation>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr__itemRarities_k__BackingField, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<string, List<ItemPack>> itemPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_itemPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, List<ItemPack>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_itemPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<string, string> iapItemPackIDs
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_iapItemPackIDs, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_iapItemPackIDs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static List<ByteCoinShopItem> byteCoinShopItems
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_byteCoinShopItems, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ByteCoinShopItem>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_byteCoinShopItems, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static string itemPackInfoSeenFirstTimeSaveKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_itemPackInfoSeenFirstTimeSaveKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_itemPackInfoSeenFirstTimeSaveKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string itemPackInfoSeenSaveKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_itemPackInfoSeenSaveKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_itemPackInfoSeenSaveKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Dictionary<string, List<string>> newItemPacks
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_newItemPacks, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, List<string>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_newItemPacks, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<PlayerData.InventoryKey, ItemRollValuation> itemRarities
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254948, XrefRangeEnd = 254952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_itemRarities_Public_Static_get_Dictionary_2_InventoryKey_ItemRollValuation_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<PlayerData.InventoryKey, ItemRollValuation>>(intPtr) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254943, XrefRangeEnd = 254948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_itemRarities_Private_Static_set_Void_Dictionary_2_InventoryKey_ItemRollValuation_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	static ItemPacks()
	{
		Il2CppClassPointerStore<ItemPacks>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ItemPacks");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr);
		NativeFieldInfoPtr__itemRarities_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "<itemRarities>k__BackingField");
		NativeFieldInfoPtr_itemPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "itemPacks");
		NativeFieldInfoPtr_iapItemPackIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "iapItemPackIDs");
		NativeFieldInfoPtr_byteCoinShopItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "byteCoinShopItems");
		NativeFieldInfoPtr_itemPackInfoSeenFirstTimeSaveKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "itemPackInfoSeenFirstTimeSaveKey");
		NativeFieldInfoPtr_itemPackInfoSeenSaveKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "itemPackInfoSeenSaveKey");
		NativeFieldInfoPtr_newItemPacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, "newItemPacks");
		NativeMethodInfoPtr_set_itemRarities_Private_Static_set_Void_Dictionary_2_InventoryKey_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678057);
		NativeMethodInfoPtr_get_itemRarities_Public_Static_get_Dictionary_2_InventoryKey_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678058);
		NativeMethodInfoPtr_AddNewItemPack_Public_Static_Void_String_String_String_Boolean_AdSupportType_Int32_Int16_Int16_Int32_Int32_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_DateTime_DateTime_Boolean_Boolean_Boolean_Int32_ClanFaction_FTUESoldItemID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678059);
		NativeMethodInfoPtr_InitIsOnceAYearItemPack_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678060);
		NativeMethodInfoPtr_InitIsWorldRandomEventItemPack_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678061);
		NativeMethodInfoPtr_InitIsWorldFakeRandomEventItemPack_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678062);
		NativeMethodInfoPtr_AddRandomDropBucket1IntoItemPack_Public_Static_Void_byref_ItemPack_BlockType_Byte_Int32_ItemRollValuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678063);
		NativeMethodInfoPtr_RemoveRandomDropBucket1FromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678064);
		NativeMethodInfoPtr_RemoveRandomDropBucket2FromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678065);
		NativeMethodInfoPtr_RemoveSureDropFromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678066);
		NativeMethodInfoPtr_ClearItemPacks_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678067);
		NativeMethodInfoPtr_GetByteCoinShop_Public_Static_List_1_ByteCoinShopItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678068);
		NativeMethodInfoPtr_ClearByteCoinShop_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678069);
		NativeMethodInfoPtr_AddByteCoinShopItem_Public_Static_Void_ByteCoinShopItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678070);
		NativeMethodInfoPtr_GetNumberOfRandomDropsOfBucket1_Public_Static_Int16_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678071);
		NativeMethodInfoPtr_GetNumberOfRandomDropsOfBucket2_Public_Static_Int16_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678072);
		NativeMethodInfoPtr_CouldPackFitToInventory_Public_Static_ItemPackFitResult_String_PlayerData_byref_Int32_byref_InventoryKey_AdSupportType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678073);
		NativeMethodInfoPtr_DoesItemPackFitInExistingStacks_Public_Static_Boolean_String_byref_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678074);
		NativeMethodInfoPtr_GetItemPack_Public_Static_ItemPack_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678075);
		NativeMethodInfoPtr_GetItemPacksList_Public_Static_List_1_ItemPack_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678076);
		NativeMethodInfoPtr_GetCategoryIDs_Public_Static_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678077);
		NativeMethodInfoPtr_CanPlayerPickItemCorrectly_Private_Static_Boolean_PickUpResult_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678078);
		NativeMethodInfoPtr_CheckNewItems_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678079);
		NativeMethodInfoPtr_SaveItemPackInfoSeen_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678080);
		NativeMethodInfoPtr_GetSeenItemPacks_Public_Static_List_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678081);
		NativeMethodInfoPtr_InitItemPackInfoSeen_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678082);
		NativeMethodInfoPtr_GetFTUESoldItemID_Public_Static_FTUESoldItemID_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678083);
		NativeMethodInfoPtr_GetSureDrops_Public_Static_Il2CppStructArray_1_InventoryKey_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678084);
		NativeMethodInfoPtr_GetSureDropAmounts_Public_Static_Il2CppStructArray_1_Int16_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678085);
		NativeMethodInfoPtr_GetRandomDropsOfBucket1_Public_Static_Il2CppStructArray_1_InventoryKey_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678086);
		NativeMethodInfoPtr_GetRandomDropAmountsOfBucket1_Public_Static_Il2CppStructArray_1_Int16_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678087);
		NativeMethodInfoPtr_GetRandomDropRollValuationsOfBucket1_Public_Static_Il2CppStructArray_1_ItemRollValuation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678088);
		NativeMethodInfoPtr_GetRandomDropsOfBucket2_Public_Static_Il2CppStructArray_1_InventoryKey_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678089);
		NativeMethodInfoPtr_GetRandomDropAmountsOfBucket2_Public_Static_Il2CppStructArray_1_Int16_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678090);
		NativeMethodInfoPtr_GetRandomDropRollValuationsOfBucket2_Public_Static_Il2CppStructArray_1_ItemRollValuation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemPacks>.NativeClassPtr, 100678091);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254952, XrefRangeEnd = 254977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddNewItemPack(string itemPackId, string categoryID, string imageURL, bool isVIPOnly, AdSupportType adSupportType, int howManyWeGiveAfterAd, short randomDropsAmount1, short randomDropsAmount2, int price, int discount, Il2CppStructArray<PlayerData.InventoryKey> guaranteedDrops, Il2CppStructArray<short> guaranteedAmounts, Il2CppStructArray<PlayerData.InventoryKey> lotteryDrops1, Il2CppStructArray<short> lotteryAmounts1, Il2CppStructArray<int> lotteryWeights1, Il2CppStructArray<ItemRollValuation> lotteryItemRollValuations1, Il2CppStructArray<PlayerData.InventoryKey> lotteryDrops2, Il2CppStructArray<short> lotteryAmounts2, Il2CppStructArray<int> lotteryWeights2, Il2CppStructArray<ItemRollValuation> lotteryItemRollValuations2, Il2CppSystem.DateTime startTime, Il2CppSystem.DateTime endTime, bool isExclusiveRandom, bool isSteamOnly, bool isOneTimeOnly, int minClanMemberLevel, ClanFaction clanFactionRequirement, FTUESoldItemID ftueSoldItemID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[28];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(categoryID);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(imageURL);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isVIPOnly;
		*(AdSupportType**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &adSupportType;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &howManyWeGiveAfterAd;
		*(short**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &randomDropsAmount1;
		*(short**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &randomDropsAmount2;
		*(int**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = &price;
		*(int**)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(System.IntPtr)))) = &discount;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)10u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)guaranteedDrops);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)11u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)guaranteedAmounts);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)12u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryDrops1);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)13u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryAmounts1);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)14u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryWeights1);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)15u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryItemRollValuations1);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)16u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryDrops2);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)17u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryAmounts2);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)18u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryWeights2);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)19u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lotteryItemRollValuations2);
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)20u * unchecked((nuint)sizeof(System.IntPtr)))) = &startTime;
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)21u * unchecked((nuint)sizeof(System.IntPtr)))) = &endTime;
		*(bool**)((byte*)ptr + checked((nuint)22u * unchecked((nuint)sizeof(System.IntPtr)))) = &isExclusiveRandom;
		*(bool**)((byte*)ptr + checked((nuint)23u * unchecked((nuint)sizeof(System.IntPtr)))) = &isSteamOnly;
		*(bool**)((byte*)ptr + checked((nuint)24u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOneTimeOnly;
		*(int**)((byte*)ptr + checked((nuint)25u * unchecked((nuint)sizeof(System.IntPtr)))) = &minClanMemberLevel;
		*(ClanFaction**)((byte*)ptr + checked((nuint)26u * unchecked((nuint)sizeof(System.IntPtr)))) = &clanFactionRequirement;
		*(FTUESoldItemID**)((byte*)ptr + checked((nuint)27u * unchecked((nuint)sizeof(System.IntPtr)))) = &ftueSoldItemID;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddNewItemPack_Public_Static_Void_String_String_String_Boolean_AdSupportType_Int32_Int16_Int16_Int32_Int32_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_Int16_Il2CppStructArray_1_Int32_Il2CppStructArray_1_ItemRollValuation_DateTime_DateTime_Boolean_Boolean_Boolean_Int32_ClanFaction_FTUESoldItemID_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 255004, RefRangeEnd = 255006, XrefRangeStart = 254977, XrefRangeEnd = 255004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitIsOnceAYearItemPack()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitIsOnceAYearItemPack_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 255034, RefRangeEnd = 255036, XrefRangeStart = 255006, XrefRangeEnd = 255034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitIsWorldRandomEventItemPack()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitIsWorldRandomEventItemPack_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 255064, RefRangeEnd = 255066, XrefRangeStart = 255036, XrefRangeEnd = 255064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitIsWorldFakeRandomEventItemPack()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitIsWorldFakeRandomEventItemPack_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 255084, RefRangeEnd = 255086, XrefRangeStart = 255066, XrefRangeEnd = 255084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddRandomDropBucket1IntoItemPack(ref ItemPack itemPack, World.BlockType blockType, byte amount, int weight, ItemRollValuation itemRollValuation)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)itemPack);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		*(byte**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &amount;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &weight;
		*(ItemRollValuation**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &itemRollValuation;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddRandomDropBucket1IntoItemPack_Public_Static_Void_byref_ItemPack_BlockType_Byte_Int32_ItemRollValuation_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 255092, RefRangeEnd = 255095, XrefRangeStart = 255086, XrefRangeEnd = 255092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RemoveRandomDropBucket1FromItemPack(ref ItemPack itemPack, World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)itemPack);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropBucket1FromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255101, RefRangeEnd = 255102, XrefRangeStart = 255095, XrefRangeEnd = 255101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RemoveRandomDropBucket2FromItemPack(ref ItemPack itemPack, World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)itemPack);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveRandomDropBucket2FromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255106, RefRangeEnd = 255107, XrefRangeStart = 255102, XrefRangeEnd = 255106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RemoveSureDropFromItemPack(ref ItemPack itemPack, World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)itemPack);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveSureDropFromItemPack_Public_Static_Void_byref_ItemPack_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 255107, XrefRangeEnd = 255115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearItemPacks()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearItemPacks_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 255115, XrefRangeEnd = 255119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<ByteCoinShopItem> GetByteCoinShop()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetByteCoinShop_Public_Static_List_1_ByteCoinShopItem_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ByteCoinShopItem>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255125, RefRangeEnd = 255126, XrefRangeStart = 255119, XrefRangeEnd = 255125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearByteCoinShop()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearByteCoinShop_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 255126, XrefRangeEnd = 255135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddByteCoinShopItem(ByteCoinShopItem newItem)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newItem);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddByteCoinShopItem_Public_Static_Void_ByteCoinShopItem_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255153, RefRangeEnd = 255154, XrefRangeStart = 255135, XrefRangeEnd = 255153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static short GetNumberOfRandomDropsOfBucket1(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNumberOfRandomDropsOfBucket1_Public_Static_Int16_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255171, RefRangeEnd = 255172, XrefRangeStart = 255154, XrefRangeEnd = 255171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static short GetNumberOfRandomDropsOfBucket2(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNumberOfRandomDropsOfBucket2_Public_Static_Int16_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 255234, RefRangeEnd = 255236, XrefRangeStart = 255172, XrefRangeEnd = 255234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ItemPackFitResult CouldPackFitToInventory(string itemPackId, PlayerData inventoryToCheck, out int emptySlotsNeeded, out PlayerData.InventoryKey problematicItem, AdSupportType supportType = AdSupportType.NONE)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)inventoryToCheck);
		*(void**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref emptySlotsNeeded);
		*(void**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref problematicItem);
		*(AdSupportType**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &supportType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CouldPackFitToInventory_Public_Static_ItemPackFitResult_String_PlayerData_byref_Int32_byref_InventoryKey_AdSupportType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(ItemPackFitResult*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255279, RefRangeEnd = 255280, XrefRangeStart = 255236, XrefRangeEnd = 255279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesItemPackFitInExistingStacks(string itemPackId, out PlayerData.InventoryKey problematicItem)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref problematicItem);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesItemPackFitInExistingStacks_Public_Static_Boolean_String_byref_InventoryKey_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(34)]
	[CachedScanResults(RefRangeStart = 255329, RefRangeEnd = 255363, XrefRangeStart = 255280, XrefRangeEnd = 255329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ItemPack GetItemPack(string itempackID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itempackID);
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPack_Public_Static_ItemPack_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new ItemPack(pointer);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 255376, RefRangeEnd = 255378, XrefRangeStart = 255363, XrefRangeEnd = 255376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<ItemPack> GetItemPacksList(string categoryID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(categoryID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemPacksList_Public_Static_List_1_ItemPack_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<ItemPack>>(intPtr) : null;
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 255391, RefRangeEnd = 255404, XrefRangeStart = 255378, XrefRangeEnd = 255391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<string> GetCategoryIDs()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCategoryIDs_Public_Static_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe static bool CanPlayerPickItemCorrectly(PickUpResult pr, PlayerData.InventoryKey ik)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&pr);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &ik;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerPickItemCorrectly_Private_Static_Boolean_PickUpResult_InventoryKey_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 255494, RefRangeEnd = 255496, XrefRangeStart = 255404, XrefRangeEnd = 255494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CheckNewItems()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckNewItems_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255572, RefRangeEnd = 255573, XrefRangeStart = 255496, XrefRangeEnd = 255572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SaveItemPackInfoSeen(string itemPackID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SaveItemPackInfoSeen_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 255573, XrefRangeEnd = 255586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<string> GetSeenItemPacks(string category)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(category);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSeenItemPacks_Public_Static_List_1_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255681, RefRangeEnd = 255682, XrefRangeStart = 255586, XrefRangeEnd = 255681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitItemPackInfoSeen()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitItemPackInfoSeen_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 255699, RefRangeEnd = 255701, XrefRangeStart = 255682, XrefRangeEnd = 255699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static FTUESoldItemID GetFTUESoldItemID(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFTUESoldItemID_Public_Static_FTUESoldItemID_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(FTUESoldItemID*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 255720, RefRangeEnd = 255723, XrefRangeStart = 255701, XrefRangeEnd = 255720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<PlayerData.InventoryKey> GetSureDrops(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSureDrops_Public_Static_Il2CppStructArray_1_InventoryKey_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 255740, RefRangeEnd = 255743, XrefRangeStart = 255723, XrefRangeEnd = 255740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<short> GetSureDropAmounts(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSureDropAmounts_Public_Static_Il2CppStructArray_1_Int16_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 255760, RefRangeEnd = 255764, XrefRangeStart = 255743, XrefRangeEnd = 255760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<PlayerData.InventoryKey> GetRandomDropsOfBucket1(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomDropsOfBucket1_Public_Static_Il2CppStructArray_1_InventoryKey_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255781, RefRangeEnd = 255782, XrefRangeStart = 255764, XrefRangeEnd = 255781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<short> GetRandomDropAmountsOfBucket1(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomDropAmountsOfBucket1_Public_Static_Il2CppStructArray_1_Int16_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255799, RefRangeEnd = 255800, XrefRangeStart = 255782, XrefRangeEnd = 255799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<ItemRollValuation> GetRandomDropRollValuationsOfBucket1(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomDropRollValuationsOfBucket1_Public_Static_Il2CppStructArray_1_ItemRollValuation_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<ItemRollValuation>>(intPtr) : null;
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 255817, RefRangeEnd = 255821, XrefRangeStart = 255800, XrefRangeEnd = 255817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<PlayerData.InventoryKey> GetRandomDropsOfBucket2(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomDropsOfBucket2_Public_Static_Il2CppStructArray_1_InventoryKey_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<PlayerData.InventoryKey>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255838, RefRangeEnd = 255839, XrefRangeStart = 255821, XrefRangeEnd = 255838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<short> GetRandomDropAmountsOfBucket2(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomDropAmountsOfBucket2_Public_Static_Il2CppStructArray_1_Int16_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255856, RefRangeEnd = 255857, XrefRangeStart = 255839, XrefRangeEnd = 255856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<ItemRollValuation> GetRandomDropRollValuationsOfBucket2(string itemPackId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPackId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetRandomDropRollValuationsOfBucket2_Public_Static_Il2CppStructArray_1_ItemRollValuation_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<ItemRollValuation>>(intPtr) : null;
	}

	public ItemPacks(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
