using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class IapItems : Il2CppSystem.Object
{
	public sealed class IapItem : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_id;

		private static readonly System.IntPtr NativeFieldInfoPtr_storeID;

		private static readonly System.IntPtr NativeFieldInfoPtr_iapType;

		private static readonly System.IntPtr NativeFieldInfoPtr_limitedOfferType;

		private static readonly System.IntPtr NativeFieldInfoPtr_availability;

		private static readonly System.IntPtr NativeFieldInfoPtr_triggerType;

		private static readonly System.IntPtr NativeFieldInfoPtr_gemAmount;

		private static readonly System.IntPtr NativeFieldInfoPtr_vipAmount;

		private static readonly System.IntPtr NativeFieldInfoPtr_otherAmount;

		private static readonly System.IntPtr NativeFieldInfoPtr_itemTypes;

		private static readonly System.IntPtr NativeFieldInfoPtr_itemAmounts;

		private static readonly System.IntPtr NativeFieldInfoPtr_starterSpot;

		private static readonly System.IntPtr NativeFieldInfoPtr_rotationSpot;

		private static readonly System.IntPtr NativeFieldInfoPtr_localizationKey;

		private static readonly System.IntPtr NativeFieldInfoPtr_steamCentPrice;

		private static readonly System.IntPtr NativeFieldInfoPtr_discountPercentage;

		private static readonly System.IntPtr NativeFieldInfoPtr_startDateTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_endDateTime;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_iapId_String_iapType_LimitedOfferType_Int32_Int32_Int32_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Int32_Int32_iapAvailabilityType_iapTriggerType_String_Int32_Int32_DateTime_DateTime_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsStarterIAP_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsRotatingIAP_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsAvailableByStartAndEndDate_Public_Boolean_DateTime_0;

		public unsafe iapId id
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_id);
				return *(iapId*)num;
			}
			set
			{
				*(iapId*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_id)) = iapId2;
			}
		}

		public unsafe string storeID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_storeID);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_storeID)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe iapType iapType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_iapType);
				return *(iapType*)num;
			}
			set
			{
				*(iapType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_iapType)) = iapType2;
			}
		}

		public unsafe LimitedOfferType limitedOfferType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_limitedOfferType);
				return *(LimitedOfferType*)num;
			}
			set
			{
				*(LimitedOfferType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_limitedOfferType)) = limitedOfferType;
			}
		}

		public unsafe iapAvailabilityType availability
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_availability);
				return *(iapAvailabilityType*)num;
			}
			set
			{
				*(iapAvailabilityType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_availability)) = iapAvailabilityType2;
			}
		}

		public unsafe iapTriggerType triggerType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_triggerType);
				return *(iapTriggerType*)num;
			}
			set
			{
				*(iapTriggerType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_triggerType)) = iapTriggerType2;
			}
		}

		public unsafe int gemAmount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gemAmount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gemAmount)) = num;
			}
		}

		public unsafe int vipAmount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vipAmount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_vipAmount)) = num;
			}
		}

		public unsafe int otherAmount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherAmount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_otherAmount)) = num;
			}
		}

		public unsafe Il2CppStructArray<World.BlockType> itemTypes
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemTypes);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemTypes)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> itemAmounts
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemAmounts);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_itemAmounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe int starterSpot
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterSpot);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_starterSpot)) = num;
			}
		}

		public unsafe int rotationSpot
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotationSpot);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rotationSpot)) = num;
			}
		}

		public unsafe string localizationKey
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_localizationKey);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_localizationKey)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe int steamCentPrice
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_steamCentPrice);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_steamCentPrice)) = num;
			}
		}

		public unsafe int discountPercentage
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_discountPercentage);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_discountPercentage)) = num;
			}
		}

		public unsafe Il2CppSystem.DateTime startDateTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDateTime);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startDateTime)) = dateTime;
			}
		}

		public unsafe Il2CppSystem.DateTime endDateTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endDateTime);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endDateTime)) = dateTime;
			}
		}

		static IapItem()
		{
			Il2CppClassPointerStore<IapItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "IapItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IapItem>.NativeClassPtr);
			NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "id");
			NativeFieldInfoPtr_storeID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "storeID");
			NativeFieldInfoPtr_iapType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "iapType");
			NativeFieldInfoPtr_limitedOfferType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "limitedOfferType");
			NativeFieldInfoPtr_availability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "availability");
			NativeFieldInfoPtr_triggerType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "triggerType");
			NativeFieldInfoPtr_gemAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "gemAmount");
			NativeFieldInfoPtr_vipAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "vipAmount");
			NativeFieldInfoPtr_otherAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "otherAmount");
			NativeFieldInfoPtr_itemTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "itemTypes");
			NativeFieldInfoPtr_itemAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "itemAmounts");
			NativeFieldInfoPtr_starterSpot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "starterSpot");
			NativeFieldInfoPtr_rotationSpot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "rotationSpot");
			NativeFieldInfoPtr_localizationKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "localizationKey");
			NativeFieldInfoPtr_steamCentPrice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "steamCentPrice");
			NativeFieldInfoPtr_discountPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "discountPercentage");
			NativeFieldInfoPtr_startDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "startDateTime");
			NativeFieldInfoPtr_endDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItem>.NativeClassPtr, "endDateTime");
			NativeMethodInfoPtr__ctor_Public_Void_iapId_String_iapType_LimitedOfferType_Int32_Int32_Int32_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Int32_Int32_iapAvailabilityType_iapTriggerType_String_Int32_Int32_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItem>.NativeClassPtr, 100678038);
			NativeMethodInfoPtr_IsStarterIAP_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItem>.NativeClassPtr, 100678039);
			NativeMethodInfoPtr_IsRotatingIAP_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItem>.NativeClassPtr, 100678040);
			NativeMethodInfoPtr_IsAvailableByStartAndEndDate_Public_Boolean_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItem>.NativeClassPtr, 100678041);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254042, RefRangeEnd = 254043, XrefRangeStart = 254042, XrefRangeEnd = 254042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IapItem(iapId iapId, string storeID, iapType iapType, LimitedOfferType limitedType, int gemAmount, int vipAmount, int otherAmount, Il2CppStructArray<World.BlockType> itemTypes, Il2CppStructArray<int> itemAmounts, int starterSpot, int rotationSpot, iapAvailabilityType availability, iapTriggerType trigger, string titleLocalizationKey, int steamCentPrice, int discountPercentage, Il2CppSystem.DateTime startDateTime, Il2CppSystem.DateTime endDateTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IapItem>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[18];
			*ptr = (nint)(&iapId);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(storeID);
			*(iapType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &iapType;
			*(LimitedOfferType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &limitedType;
			*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemAmount;
			*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &vipAmount;
			*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &otherAmount;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)itemTypes);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)itemAmounts);
			*(int**)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(System.IntPtr)))) = &starterSpot;
			*(int**)((byte*)ptr + checked((nuint)10u * unchecked((nuint)sizeof(System.IntPtr)))) = &rotationSpot;
			*(iapAvailabilityType**)((byte*)ptr + checked((nuint)11u * unchecked((nuint)sizeof(System.IntPtr)))) = &availability;
			*(iapTriggerType**)((byte*)ptr + checked((nuint)12u * unchecked((nuint)sizeof(System.IntPtr)))) = &trigger;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)13u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(titleLocalizationKey);
			*(int**)((byte*)ptr + checked((nuint)14u * unchecked((nuint)sizeof(System.IntPtr)))) = &steamCentPrice;
			*(int**)((byte*)ptr + checked((nuint)15u * unchecked((nuint)sizeof(System.IntPtr)))) = &discountPercentage;
			*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)16u * unchecked((nuint)sizeof(System.IntPtr)))) = &startDateTime;
			*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)17u * unchecked((nuint)sizeof(System.IntPtr)))) = &endDateTime;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_iapId_String_iapType_LimitedOfferType_Int32_Int32_Int32_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Int32_Int32_iapAvailabilityType_iapTriggerType_String_Int32_Int32_DateTime_DateTime_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe bool IsStarterIAP()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsStarterIAP_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe bool IsRotatingIAP()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsRotatingIAP_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 254047, RefRangeEnd = 254048, XrefRangeStart = 254043, XrefRangeEnd = 254047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAvailableByStartAndEndDate(Il2CppSystem.DateTime currentDateTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&currentDateTime);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAvailableByStartAndEndDate_Public_Boolean_DateTime_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public IapItem(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public IapItem()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IapItem>.NativeClassPtr))
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_items;

	private static readonly System.IntPtr NativeFieldInfoPtr_itemsByStoreID;

	private static readonly System.IntPtr NativeFieldInfoPtr_starterOfferList;

	private static readonly System.IntPtr NativeFieldInfoPtr_rotatingOfferList;

	private static readonly System.IntPtr NativeFieldInfoPtr_triggeredOfferList;

	private static readonly System.IntPtr NativeFieldInfoPtr_seasonalOfferList;

	private static readonly System.IntPtr NativeFieldInfoPtr_seasonalOfferStartTimes;

	private static readonly System.IntPtr NativeFieldInfoPtr_seasonalOfferEndTimes;

	private static readonly System.IntPtr NativeFieldInfoPtr_errorIAP;

	private static readonly System.IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddSeasonalIAPTime_Public_Static_Void_LimitedOfferType_DateTime_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddNewItem_Public_Static_Void_iapId_String_iapType_LimitedOfferType_Int32_Int32_Int32_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Int32_Int32_iapAvailabilityType_iapTriggerType_String_Int32_Int32_DateTime_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetErrorIAP_Public_Static_IapItem_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFullIAPList_Public_Static_Dictionary_2_iapType_List_1_IapItem_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIAPFromCategory_Public_Static_IapItem_iapType_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemWithId_Public_Static_IapItem_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemWithProductId_Public_Static_IapItem_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetItemWithLimitedOfferType_Public_Static_IapItem_LimitedOfferType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetShopCategoryID_Public_Static_Int32_MainMenuShopLogic_IapItem_byref_String_0;

	public unsafe static Dictionary<iapType, List<IapItem>> items
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_items, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<iapType, List<IapItem>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_items, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<string, IapItem> itemsByStoreID
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_itemsByStoreID, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, IapItem>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_itemsByStoreID, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Il2CppReferenceArray<IapItem> starterOfferList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_starterOfferList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IapItem>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_starterOfferList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<IapItem> rotatingOfferList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_rotatingOfferList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IapItem>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_rotatingOfferList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<IapItem> triggeredOfferList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_triggeredOfferList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IapItem>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_triggeredOfferList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<IapItem> seasonalOfferList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_seasonalOfferList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IapItem>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_seasonalOfferList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Dictionary<LimitedOfferType, Il2CppSystem.DateTime> seasonalOfferStartTimes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_seasonalOfferStartTimes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<LimitedOfferType, Il2CppSystem.DateTime>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_seasonalOfferStartTimes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<LimitedOfferType, Il2CppSystem.DateTime> seasonalOfferEndTimes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_seasonalOfferEndTimes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<LimitedOfferType, Il2CppSystem.DateTime>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_seasonalOfferEndTimes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static IapItem errorIAP
	{
		get
		{
			System.IntPtr intPtr = (nint)stackalloc byte[(int)(uint)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<IapItem>.NativeClassPtr, ref *(uint*)null)];
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_errorIAP, (void*)intPtr);
			return new IapItem(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<IapItem>.NativeClassPtr, intPtr));
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_errorIAP, (void*)IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)iapItem)));
		}
	}

	static IapItems()
	{
		Il2CppClassPointerStore<IapItems>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "IapItems");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IapItems>.NativeClassPtr);
		NativeFieldInfoPtr_items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "items");
		NativeFieldInfoPtr_itemsByStoreID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "itemsByStoreID");
		NativeFieldInfoPtr_starterOfferList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "starterOfferList");
		NativeFieldInfoPtr_rotatingOfferList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "rotatingOfferList");
		NativeFieldInfoPtr_triggeredOfferList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "triggeredOfferList");
		NativeFieldInfoPtr_seasonalOfferList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "seasonalOfferList");
		NativeFieldInfoPtr_seasonalOfferStartTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "seasonalOfferStartTimes");
		NativeFieldInfoPtr_seasonalOfferEndTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "seasonalOfferEndTimes");
		NativeFieldInfoPtr_errorIAP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapItems>.NativeClassPtr, "errorIAP");
		NativeMethodInfoPtr_Initialize_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678027);
		NativeMethodInfoPtr_AddSeasonalIAPTime_Public_Static_Void_LimitedOfferType_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678028);
		NativeMethodInfoPtr_AddNewItem_Public_Static_Void_iapId_String_iapType_LimitedOfferType_Int32_Int32_Int32_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Int32_Int32_iapAvailabilityType_iapTriggerType_String_Int32_Int32_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678029);
		NativeMethodInfoPtr_GetErrorIAP_Public_Static_IapItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678030);
		NativeMethodInfoPtr_GetFullIAPList_Public_Static_Dictionary_2_iapType_List_1_IapItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678031);
		NativeMethodInfoPtr_GetIAPFromCategory_Public_Static_IapItem_iapType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678032);
		NativeMethodInfoPtr_GetItemWithId_Public_Static_IapItem_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678033);
		NativeMethodInfoPtr_GetItemWithProductId_Public_Static_IapItem_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678034);
		NativeMethodInfoPtr_GetItemWithLimitedOfferType_Public_Static_IapItem_LimitedOfferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678035);
		NativeMethodInfoPtr_GetShopCategoryID_Public_Static_Int32_MainMenuShopLogic_IapItem_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapItems>.NativeClassPtr, 100678036);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 254122, RefRangeEnd = 254123, XrefRangeStart = 254048, XrefRangeEnd = 254122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Initialize()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Initialize_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 254170, RefRangeEnd = 254171, XrefRangeStart = 254123, XrefRangeEnd = 254170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddSeasonalIAPTime(LimitedOfferType offer, Il2CppSystem.DateTime start, Il2CppSystem.DateTime end)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&offer);
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &start;
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &end;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddSeasonalIAPTime_Public_Static_Void_LimitedOfferType_DateTime_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 254204, RefRangeEnd = 254205, XrefRangeStart = 254171, XrefRangeEnd = 254204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddNewItem(iapId iapId, string storeID, iapType iapType, LimitedOfferType limitedType, int gemAmount, int vipAmount, int otherAmount, Il2CppStructArray<World.BlockType> itemTypes, Il2CppStructArray<int> itemAmounts, int starterSpot, int rotationSpot, iapAvailabilityType availability, iapTriggerType trigger, string titleLocalizationKey, int steamCentPrice, int discountPercentage, Il2CppSystem.DateTime startDateTime, Il2CppSystem.DateTime endDateTime)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[18];
		*ptr = (nint)(&iapId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(storeID);
		*(iapType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &iapType;
		*(LimitedOfferType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &limitedType;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &gemAmount;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &vipAmount;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &otherAmount;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)itemTypes);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)itemAmounts);
		*(int**)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(System.IntPtr)))) = &starterSpot;
		*(int**)((byte*)ptr + checked((nuint)10u * unchecked((nuint)sizeof(System.IntPtr)))) = &rotationSpot;
		*(iapAvailabilityType**)((byte*)ptr + checked((nuint)11u * unchecked((nuint)sizeof(System.IntPtr)))) = &availability;
		*(iapTriggerType**)((byte*)ptr + checked((nuint)12u * unchecked((nuint)sizeof(System.IntPtr)))) = &trigger;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)13u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(titleLocalizationKey);
		*(int**)((byte*)ptr + checked((nuint)14u * unchecked((nuint)sizeof(System.IntPtr)))) = &steamCentPrice;
		*(int**)((byte*)ptr + checked((nuint)15u * unchecked((nuint)sizeof(System.IntPtr)))) = &discountPercentage;
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)16u * unchecked((nuint)sizeof(System.IntPtr)))) = &startDateTime;
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)17u * unchecked((nuint)sizeof(System.IntPtr)))) = &endDateTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddNewItem_Public_Static_Void_iapId_String_iapType_LimitedOfferType_Int32_Int32_Int32_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Int32_Int32_iapAvailabilityType_iapTriggerType_String_Int32_Int32_DateTime_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254205, XrefRangeEnd = 254209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static IapItem GetErrorIAP()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetErrorIAP_Public_Static_IapItem_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new IapItem(pointer);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 254209, XrefRangeEnd = 254213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Dictionary<iapType, List<IapItem>> GetFullIAPList()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFullIAPList_Public_Static_Dictionary_2_iapType_List_1_IapItem_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<iapType, List<IapItem>>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 254240, RefRangeEnd = 254241, XrefRangeStart = 254213, XrefRangeEnd = 254240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static IapItem GetIAPFromCategory(iapType type, string productID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&type);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(productID);
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIAPFromCategory_Public_Static_IapItem_iapType_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new IapItem(pointer);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 254260, RefRangeEnd = 254262, XrefRangeStart = 254241, XrefRangeEnd = 254260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static IapItem GetItemWithId(byte id)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&id);
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemWithId_Public_Static_IapItem_Byte_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new IapItem(pointer);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 254281, RefRangeEnd = 254290, XrefRangeStart = 254262, XrefRangeEnd = 254281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static IapItem GetItemWithProductId(string productId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemWithProductId_Public_Static_IapItem_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new IapItem(pointer);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 254309, RefRangeEnd = 254315, XrefRangeStart = 254290, XrefRangeEnd = 254309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static IapItem GetItemWithLimitedOfferType(LimitedOfferType limitedOffer)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&limitedOffer);
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetItemWithLimitedOfferType_Public_Static_IapItem_LimitedOfferType_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new IapItem(pointer);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 254347, RefRangeEnd = 254348, XrefRangeStart = 254315, XrefRangeEnd = 254347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetShopCategoryID(MainMenuShopLogic shop, IapItem item, out string fastforwardID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)shop);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)item));
		byte* num = (byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)));
		nint num2 = 0;
		*(nint**)num = &num2;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShopCategoryID_Public_Static_Int32_MainMenuShopLogic_IapItem_byref_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		fastforwardID = IL2CPP.Il2CppStringToManaged((System.IntPtr)num2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public IapItems(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
