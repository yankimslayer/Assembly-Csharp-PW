using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class MainMenuSpecialEventData : Il2CppSystem.Object
{
	public class FakeEventInfo : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_fakeEventType;

		private static readonly System.IntPtr NativeFieldInfoPtr_startTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_endTime;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldFakeRandomEventType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetFakeEventSaveKey_Public_Static_String_WorldFakeRandomEventType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetEventType_Public_WorldFakeRandomEventType_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetEndTime_Public_DateTime_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsRunning_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetCountdownInHours_Public_Int32_0;

		public unsafe WorldFakeRandomEventType fakeEventType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fakeEventType);
				return *(WorldFakeRandomEventType*)num;
			}
			set
			{
				*(WorldFakeRandomEventType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fakeEventType)) = worldFakeRandomEventType;
			}
		}

		public unsafe Il2CppSystem.DateTime startTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTime);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTime)) = dateTime;
			}
		}

		public unsafe Il2CppSystem.DateTime endTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTime);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTime)) = dateTime;
			}
		}

		static FakeEventInfo()
		{
			Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, "FakeEventInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr);
			NativeFieldInfoPtr_fakeEventType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, "fakeEventType");
			NativeFieldInfoPtr_startTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, "startTime");
			NativeFieldInfoPtr_endTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, "endTime");
			NativeMethodInfoPtr__ctor_Public_Void_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, 100687829);
			NativeMethodInfoPtr_GetFakeEventSaveKey_Public_Static_String_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, 100687830);
			NativeMethodInfoPtr_GetEventType_Public_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, 100687831);
			NativeMethodInfoPtr_GetEndTime_Public_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, 100687832);
			NativeMethodInfoPtr_IsRunning_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, 100687833);
			NativeMethodInfoPtr_GetCountdownInHours_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr, 100687834);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 450080, RefRangeEnd = 450081, XrefRangeStart = 450053, XrefRangeEnd = 450080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeEventInfo(WorldFakeRandomEventType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeEventInfo>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&type);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_WorldFakeRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 450110, RefRangeEnd = 450117, XrefRangeStart = 450081, XrefRangeEnd = 450110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFakeEventSaveKey(WorldFakeRandomEventType evt)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&evt);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFakeEventSaveKey_Public_Static_String_WorldFakeRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 2, XrefRangeStart = 0, XrefRangeEnd = 2, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldFakeRandomEventType GetEventType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventType_Public_WorldFakeRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(WorldFakeRandomEventType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(732)]
		[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppSystem.DateTime GetEndTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEndTime_Public_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 450133, RefRangeEnd = 450137, XrefRangeStart = 450117, XrefRangeEnd = 450133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsRunning_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 450157, RefRangeEnd = 450159, XrefRangeStart = 450137, XrefRangeEnd = 450157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCountdownInHours()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCountdownInHours_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public FakeEventInfo(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_mainMenuWorldsLogic;

	private static readonly System.IntPtr NativeFieldInfoPtr_fakeEventData;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetMainMenuWorldsLogic_Public_Void_MainMenuWorlds_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_QueryForCurrentEvents_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFakeEventInfo_Public_Il2CppReferenceArray_1_FakeEventInfo_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCurrentEvent_Public_Void_Il2CppStructArray_1_WorldRandomEventType_Il2CppStructArray_1_DateTime_Il2CppStructArray_1_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EventRequiresPopup_Public_Boolean_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentEvents_Public_Il2CppStructArray_1_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventEndTimes_Public_Il2CppStructArray_1_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCountdownEventsAndTimes_Public_Void_byref_List_1_WorldRandomEventType_byref_List_1_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasSeenEvent_Public_Boolean_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasSeenEvent_Public_Boolean_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasSeenAllEvents_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MarkEventAsInformed_Public_Boolean_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MarkEventAsInformed_Public_Boolean_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckInformedOfEventMessage_Private_Boolean_WorldRandomEventType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearMiniEvents_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearFakeEventInformed_Public_Void_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe MainMenuWorlds mainMenuWorldsLogic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuWorldsLogic);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MainMenuWorlds>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mainMenuWorldsLogic)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)mainMenuWorlds));
		}
	}

	public unsafe Il2CppReferenceArray<FakeEventInfo> fakeEventData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fakeEventData);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FakeEventInfo>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fakeEventData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static MainMenuSpecialEventData()
	{
		Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MainMenuSpecialEventData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr);
		NativeFieldInfoPtr_mainMenuWorldsLogic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, "mainMenuWorldsLogic");
		NativeFieldInfoPtr_fakeEventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, "fakeEventData");
		NativeMethodInfoPtr_SetMainMenuWorldsLogic_Public_Void_MainMenuWorlds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687812);
		NativeMethodInfoPtr_QueryForCurrentEvents_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687813);
		NativeMethodInfoPtr_GetFakeEventInfo_Public_Il2CppReferenceArray_1_FakeEventInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687814);
		NativeMethodInfoPtr_SetCurrentEvent_Public_Void_Il2CppStructArray_1_WorldRandomEventType_Il2CppStructArray_1_DateTime_Il2CppStructArray_1_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687815);
		NativeMethodInfoPtr_EventRequiresPopup_Public_Boolean_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687816);
		NativeMethodInfoPtr_GetCurrentEvents_Public_Il2CppStructArray_1_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687817);
		NativeMethodInfoPtr_GetEventEndTimes_Public_Il2CppStructArray_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687818);
		NativeMethodInfoPtr_GetCountdownEventsAndTimes_Public_Void_byref_List_1_WorldRandomEventType_byref_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687819);
		NativeMethodInfoPtr_HasSeenEvent_Public_Boolean_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687820);
		NativeMethodInfoPtr_HasSeenEvent_Public_Boolean_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687821);
		NativeMethodInfoPtr_HasSeenAllEvents_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687822);
		NativeMethodInfoPtr_MarkEventAsInformed_Public_Boolean_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687823);
		NativeMethodInfoPtr_MarkEventAsInformed_Public_Boolean_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687824);
		NativeMethodInfoPtr_CheckInformedOfEventMessage_Private_Boolean_WorldRandomEventType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687825);
		NativeMethodInfoPtr_ClearMiniEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687826);
		NativeMethodInfoPtr_ClearFakeEventInformed_Public_Void_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687827);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr, 100687828);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 450168, RefRangeEnd = 450169, XrefRangeStart = 450159, XrefRangeEnd = 450168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMainMenuWorldsLogic(MainMenuWorlds menu)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)menu);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetMainMenuWorldsLogic_Public_Void_MainMenuWorlds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 450210, RefRangeEnd = 450211, XrefRangeStart = 450169, XrefRangeEnd = 450210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void QueryForCurrentEvents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_QueryForCurrentEvents_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<FakeEventInfo> GetFakeEventInfo()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFakeEventInfo_Public_Il2CppReferenceArray_1_FakeEventInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FakeEventInfo>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 450211, XrefRangeEnd = 450273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCurrentEvent(Il2CppStructArray<WorldRandomEventType> runningEvents, Il2CppStructArray<Il2CppSystem.DateTime> eventEndTimes, Il2CppStructArray<WorldFakeRandomEventType> serverFakeEvents)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)runningEvents);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)eventEndTimes);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)serverFakeEvents);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCurrentEvent_Public_Void_Il2CppStructArray_1_WorldRandomEventType_Il2CppStructArray_1_DateTime_Il2CppStructArray_1_WorldFakeRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool EventRequiresPopup(WorldRandomEventType evt)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EventRequiresPopup_Public_Boolean_WorldRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 450273, XrefRangeEnd = 450277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<WorldRandomEventType> GetCurrentEvents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentEvents_Public_Il2CppStructArray_1_WorldRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<WorldRandomEventType>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 450277, XrefRangeEnd = 450281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<Il2CppSystem.DateTime> GetEventEndTimes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventEndTimes_Public_Il2CppStructArray_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Il2CppSystem.DateTime>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 450318, RefRangeEnd = 450320, XrefRangeStart = 450281, XrefRangeEnd = 450318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GetCountdownEventsAndTimes(out List<WorldRandomEventType> countdownEvents, out List<int> countdownRemainingHours)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		nint num = 0;
		*ptr = (nint)(&num);
		byte* num2 = (byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)));
		nint num3 = 0;
		*(nint**)num2 = &num3;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCountdownEventsAndTimes_Public_Void_byref_List_1_WorldRandomEventType_byref_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		nint num4 = num;
		countdownEvents = ((num4 == 0) ? null : new List<WorldRandomEventType>(num4));
		nint num5 = num3;
		countdownRemainingHours = ((num5 == 0) ? null : new List<int>(num5));
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 450320, XrefRangeEnd = 450321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool HasSeenEvent(WorldRandomEventType evt)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HasSeenEvent_Public_Boolean_WorldRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 450325, RefRangeEnd = 450328, XrefRangeStart = 450321, XrefRangeEnd = 450325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool HasSeenEvent(WorldFakeRandomEventType evt)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HasSeenEvent_Public_Boolean_WorldFakeRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 450343, RefRangeEnd = 450344, XrefRangeStart = 450328, XrefRangeEnd = 450343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool HasSeenAllEvents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HasSeenAllEvents_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 450344, XrefRangeEnd = 450345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool MarkEventAsInformed(WorldRandomEventType evt)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MarkEventAsInformed_Public_Boolean_WorldRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 450354, RefRangeEnd = 450355, XrefRangeStart = 450345, XrefRangeEnd = 450354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool MarkEventAsInformed(WorldFakeRandomEventType evt)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MarkEventAsInformed_Public_Boolean_WorldFakeRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 450385, RefRangeEnd = 450391, XrefRangeStart = 450355, XrefRangeEnd = 450385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckInformedOfEventMessage(WorldRandomEventType evt, bool markAsInformed = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&evt);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &markAsInformed;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckInformedOfEventMessage_Private_Boolean_WorldRandomEventType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 450456, RefRangeEnd = 450457, XrefRangeStart = 450391, XrefRangeEnd = 450456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearMiniEvents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearMiniEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 450462, RefRangeEnd = 450463, XrefRangeStart = 450457, XrefRangeEnd = 450462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearFakeEventInformed(WorldFakeRandomEventType evt)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearFakeEventInformed_Public_Void_WorldFakeRandomEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MainMenuSpecialEventData()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MainMenuSpecialEventData>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MainMenuSpecialEventData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
