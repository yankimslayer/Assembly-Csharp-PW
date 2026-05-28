using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class EventDates : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_theBestSetStartTimes;

	private static readonly System.IntPtr NativeFieldInfoPtr_theBestSetThemes;

	private static readonly System.IntPtr NativeFieldInfoPtr_petOwnersDayStartDateTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_cincoDeMayoStartDateTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_fourthOfJulyStartDateTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_summerStartDateTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_xmasCalendarStartDateTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_xmasCalendarEndDateTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_miniEventCycleStartDateTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_exactValentinesDate;

	private static readonly System.IntPtr NativeFieldInfoPtr_exactValentinesDateNextYear;

	private static readonly System.IntPtr NativeFieldInfoPtr_exactStPatricksDate;

	private static readonly System.IntPtr NativeFieldInfoPtr_exactStPatricksDateNextYear;

	private static readonly System.IntPtr NativeFieldInfoPtr_exactHalloweenDate;

	private static readonly System.IntPtr NativeFieldInfoPtr_exactHalloweenDateNextYear;

	private static readonly System.IntPtr NativeFieldInfoPtr_chineseNewYearStartDates;

	private static readonly System.IntPtr NativeFieldInfoPtr_easterStartDates;

	private static readonly System.IntPtr NativeFieldInfoPtr_miniEventCycle;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetTheBestSetValues_Public_Static_Void_List_1_DateTime_List_1_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetChineseNewYearStartDateTimeFromYear_Private_Static_DateTime_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEasterStartDateTimeFromYear_Private_Static_DateTime_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldRandomEventType_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldFakeRandomEventType_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsEventActiveWithRunningEventsCheck_Public_Static_Boolean_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventStartDateTime_Public_Static_DateTime_WorldRandomEventType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventStartDateTime_Public_Static_DateTime_WorldFakeRandomEventType_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNextEventEndDateTime_Public_Static_DateTime_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNextEventEndDateTime_Public_Static_DateTime_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCountdownToEventStartInHours_Public_Static_Double_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCountdownToEventStartInHours_Public_Static_Double_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventDurationInHours_Public_Static_Int32_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventDurationInHours_Public_Static_Int32_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventCountdownDurationInHours_Public_Static_Int32_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEventCountdownDurationInHours_Public_Static_Int32_WorldFakeRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPixelWorldsAnniversaryStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetChineseNewYearStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetValentinesStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetStPatricksStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEasterStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHalloweenStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetThanksGivingStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFridayTheThirteenthStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNetherBossWraithStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFishingPiranhaStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFlowersOfSummerStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetXmasSnowFlakesStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNewYearStartDateTime_Private_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMiniEventNextStartTime_Public_Static_DateTime_WorldRandomEventType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTheBestSetStartTime_Public_Static_DateTime_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPreviousTheBestSetStartTime_Public_Static_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentTheBestSetTheme_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTheBestSetThemeFromTicks_Public_Static_String_Int64_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsTheBestSetEntryPhaseRunning_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetHalloweenTowerItemPackByDate_Public_Static_ItemPack_DateTime_0;

	public unsafe static List<Il2CppSystem.DateTime> theBestSetStartTimes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_theBestSetStartTimes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Il2CppSystem.DateTime>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_theBestSetStartTimes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static List<string> theBestSetThemes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_theBestSetThemes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_theBestSetThemes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static Il2CppSystem.DateTime petOwnersDayStartDateTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_petOwnersDayStartDateTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_petOwnersDayStartDateTime, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime cincoDeMayoStartDateTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_cincoDeMayoStartDateTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_cincoDeMayoStartDateTime, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime fourthOfJulyStartDateTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fourthOfJulyStartDateTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fourthOfJulyStartDateTime, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime summerStartDateTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_summerStartDateTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_summerStartDateTime, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime xmasCalendarStartDateTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_xmasCalendarStartDateTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_xmasCalendarStartDateTime, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime xmasCalendarEndDateTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_xmasCalendarEndDateTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_xmasCalendarEndDateTime, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime miniEventCycleStartDateTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miniEventCycleStartDateTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miniEventCycleStartDateTime, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime exactValentinesDate
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_exactValentinesDate, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_exactValentinesDate, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime exactValentinesDateNextYear
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_exactValentinesDateNextYear, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_exactValentinesDateNextYear, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime exactStPatricksDate
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_exactStPatricksDate, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_exactStPatricksDate, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime exactStPatricksDateNextYear
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_exactStPatricksDateNextYear, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_exactStPatricksDateNextYear, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime exactHalloweenDate
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_exactHalloweenDate, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_exactHalloweenDate, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppSystem.DateTime exactHalloweenDateNextYear
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_exactHalloweenDateNextYear, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_exactHalloweenDateNextYear, (void*)(&dateTime));
		}
	}

	public unsafe static Il2CppStructArray<Il2CppSystem.DateTime> chineseNewYearStartDates
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_chineseNewYearStartDates, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Il2CppSystem.DateTime>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_chineseNewYearStartDates, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<Il2CppSystem.DateTime> easterStartDates
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_easterStartDates, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Il2CppSystem.DateTime>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_easterStartDates, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppStructArray<WorldRandomEventType> miniEventCycle
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_miniEventCycle, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<WorldRandomEventType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_miniEventCycle, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static EventDates()
	{
		Il2CppClassPointerStore<EventDates>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "EventDates");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventDates>.NativeClassPtr);
		NativeFieldInfoPtr_theBestSetStartTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "theBestSetStartTimes");
		NativeFieldInfoPtr_theBestSetThemes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "theBestSetThemes");
		NativeFieldInfoPtr_petOwnersDayStartDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "petOwnersDayStartDateTime");
		NativeFieldInfoPtr_cincoDeMayoStartDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "cincoDeMayoStartDateTime");
		NativeFieldInfoPtr_fourthOfJulyStartDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "fourthOfJulyStartDateTime");
		NativeFieldInfoPtr_summerStartDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "summerStartDateTime");
		NativeFieldInfoPtr_xmasCalendarStartDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "xmasCalendarStartDateTime");
		NativeFieldInfoPtr_xmasCalendarEndDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "xmasCalendarEndDateTime");
		NativeFieldInfoPtr_miniEventCycleStartDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "miniEventCycleStartDateTime");
		NativeFieldInfoPtr_exactValentinesDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "exactValentinesDate");
		NativeFieldInfoPtr_exactValentinesDateNextYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "exactValentinesDateNextYear");
		NativeFieldInfoPtr_exactStPatricksDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "exactStPatricksDate");
		NativeFieldInfoPtr_exactStPatricksDateNextYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "exactStPatricksDateNextYear");
		NativeFieldInfoPtr_exactHalloweenDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "exactHalloweenDate");
		NativeFieldInfoPtr_exactHalloweenDateNextYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "exactHalloweenDateNextYear");
		NativeFieldInfoPtr_chineseNewYearStartDates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "chineseNewYearStartDates");
		NativeFieldInfoPtr_easterStartDates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "easterStartDates");
		NativeFieldInfoPtr_miniEventCycle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDates>.NativeClassPtr, "miniEventCycle");
		NativeMethodInfoPtr_SetTheBestSetValues_Public_Static_Void_List_1_DateTime_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668005);
		NativeMethodInfoPtr_GetChineseNewYearStartDateTimeFromYear_Private_Static_DateTime_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668006);
		NativeMethodInfoPtr_GetEasterStartDateTimeFromYear_Private_Static_DateTime_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668007);
		NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668008);
		NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668009);
		NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldRandomEventType_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668010);
		NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldFakeRandomEventType_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668011);
		NativeMethodInfoPtr_IsEventActiveWithRunningEventsCheck_Public_Static_Boolean_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668012);
		NativeMethodInfoPtr_GetEventStartDateTime_Public_Static_DateTime_WorldRandomEventType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668013);
		NativeMethodInfoPtr_GetEventStartDateTime_Public_Static_DateTime_WorldFakeRandomEventType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668014);
		NativeMethodInfoPtr_GetNextEventEndDateTime_Public_Static_DateTime_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668015);
		NativeMethodInfoPtr_GetNextEventEndDateTime_Public_Static_DateTime_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668016);
		NativeMethodInfoPtr_GetCountdownToEventStartInHours_Public_Static_Double_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668017);
		NativeMethodInfoPtr_GetCountdownToEventStartInHours_Public_Static_Double_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668018);
		NativeMethodInfoPtr_GetEventDurationInHours_Public_Static_Int32_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668019);
		NativeMethodInfoPtr_GetEventDurationInHours_Public_Static_Int32_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668020);
		NativeMethodInfoPtr_GetEventCountdownDurationInHours_Public_Static_Int32_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668021);
		NativeMethodInfoPtr_GetEventCountdownDurationInHours_Public_Static_Int32_WorldFakeRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668022);
		NativeMethodInfoPtr_GetPixelWorldsAnniversaryStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668023);
		NativeMethodInfoPtr_GetChineseNewYearStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668024);
		NativeMethodInfoPtr_GetValentinesStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668025);
		NativeMethodInfoPtr_GetStPatricksStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668026);
		NativeMethodInfoPtr_GetEasterStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668027);
		NativeMethodInfoPtr_GetHalloweenStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668028);
		NativeMethodInfoPtr_GetThanksGivingStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668029);
		NativeMethodInfoPtr_GetFridayTheThirteenthStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668030);
		NativeMethodInfoPtr_GetNetherBossWraithStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668031);
		NativeMethodInfoPtr_GetFishingPiranhaStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668032);
		NativeMethodInfoPtr_GetFlowersOfSummerStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668033);
		NativeMethodInfoPtr_GetXmasSnowFlakesStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668034);
		NativeMethodInfoPtr_GetNewYearStartDateTime_Private_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668035);
		NativeMethodInfoPtr_GetMiniEventNextStartTime_Public_Static_DateTime_WorldRandomEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668036);
		NativeMethodInfoPtr_GetTheBestSetStartTime_Public_Static_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668037);
		NativeMethodInfoPtr_GetPreviousTheBestSetStartTime_Public_Static_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668038);
		NativeMethodInfoPtr_GetCurrentTheBestSetTheme_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668039);
		NativeMethodInfoPtr_GetTheBestSetThemeFromTicks_Public_Static_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668040);
		NativeMethodInfoPtr_IsTheBestSetEntryPhaseRunning_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668041);
		NativeMethodInfoPtr_GetHalloweenTowerItemPackByDate_Public_Static_ItemPack_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDates>.NativeClassPtr, 100668042);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 73975, XrefRangeEnd = 73994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetTheBestSetValues(List<Il2CppSystem.DateTime> dates, List<string> themes)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dates);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)themes);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTheBestSetValues_Public_Static_Void_List_1_DateTime_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 73999, RefRangeEnd = 74000, XrefRangeStart = 73994, XrefRangeEnd = 73999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetChineseNewYearStartDateTimeFromYear(int year)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&year);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetChineseNewYearStartDateTimeFromYear_Private_Static_DateTime_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 74004, RefRangeEnd = 74005, XrefRangeStart = 74000, XrefRangeEnd = 74004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetEasterStartDateTimeFromYear(int year)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&year);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEasterStartDateTimeFromYear_Private_Static_DateTime_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 74017, RefRangeEnd = 74025, XrefRangeStart = 74005, XrefRangeEnd = 74017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsEventActive(WorldRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 74037, RefRangeEnd = 74053, XrefRangeStart = 74025, XrefRangeEnd = 74037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsEventActive(WorldFakeRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldFakeRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 74061, RefRangeEnd = 74062, XrefRangeStart = 74053, XrefRangeEnd = 74061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsEventActive(WorldRandomEventType evt, Il2CppSystem.DateTime dateTime)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&evt);
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &dateTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldRandomEventType_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 74070, RefRangeEnd = 74071, XrefRangeStart = 74062, XrefRangeEnd = 74070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsEventActive(WorldFakeRandomEventType evt, Il2CppSystem.DateTime dateTime)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&evt);
		*(Il2CppSystem.DateTime**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &dateTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsEventActive_Public_Static_Boolean_WorldFakeRandomEventType_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 74083, RefRangeEnd = 74085, XrefRangeStart = 74071, XrefRangeEnd = 74083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsEventActiveWithRunningEventsCheck(WorldRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsEventActiveWithRunningEventsCheck_Public_Static_Boolean_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 74096, RefRangeEnd = 74103, XrefRangeStart = 74085, XrefRangeEnd = 74096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetEventStartDateTime(WorldRandomEventType evt, bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&evt);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &getNext;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventStartDateTime_Public_Static_DateTime_WorldRandomEventType_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 74110, RefRangeEnd = 74118, XrefRangeStart = 74103, XrefRangeEnd = 74110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetEventStartDateTime(WorldFakeRandomEventType evt, bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&evt);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &getNext;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventStartDateTime_Public_Static_DateTime_WorldFakeRandomEventType_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 74140, RefRangeEnd = 74143, XrefRangeStart = 74118, XrefRangeEnd = 74140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetNextEventEndDateTime(WorldRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNextEventEndDateTime_Public_Static_DateTime_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 74165, RefRangeEnd = 74175, XrefRangeStart = 74143, XrefRangeEnd = 74165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetNextEventEndDateTime(WorldFakeRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNextEventEndDateTime_Public_Static_DateTime_WorldFakeRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 74205, RefRangeEnd = 74206, XrefRangeStart = 74175, XrefRangeEnd = 74205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static double GetCountdownToEventStartInHours(WorldRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCountdownToEventStartInHours_Public_Static_Double_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 74234, RefRangeEnd = 74237, XrefRangeStart = 74206, XrefRangeEnd = 74234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static double GetCountdownToEventStartInHours(WorldFakeRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCountdownToEventStartInHours_Public_Static_Double_WorldFakeRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 74237, RefRangeEnd = 74249, XrefRangeStart = 74237, XrefRangeEnd = 74237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetEventDurationInHours(WorldRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventDurationInHours_Public_Static_Int32_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 74260, RefRangeEnd = 74264, XrefRangeStart = 74249, XrefRangeEnd = 74260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetEventDurationInHours(WorldFakeRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventDurationInHours_Public_Static_Int32_WorldFakeRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int GetEventCountdownDurationInHours(WorldRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventCountdownDurationInHours_Public_Static_Int32_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static int GetEventCountdownDurationInHours(WorldFakeRandomEventType evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEventCountdownDurationInHours_Public_Static_Int32_WorldFakeRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74264, XrefRangeEnd = 74347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetPixelWorldsAnniversaryStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPixelWorldsAnniversaryStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74347, XrefRangeEnd = 74386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetChineseNewYearStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetChineseNewYearStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74386, XrefRangeEnd = 74405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetValentinesStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetValentinesStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 74479, RefRangeEnd = 74480, XrefRangeStart = 74405, XrefRangeEnd = 74479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetStPatricksStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStPatricksStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 74519, RefRangeEnd = 74520, XrefRangeStart = 74480, XrefRangeEnd = 74519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetEasterStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEasterStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 74594, RefRangeEnd = 74595, XrefRangeStart = 74520, XrefRangeEnd = 74594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetHalloweenStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHalloweenStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74595, XrefRangeEnd = 74687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetThanksGivingStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetThanksGivingStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74687, XrefRangeEnd = 74737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetFridayTheThirteenthStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFridayTheThirteenthStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74737, XrefRangeEnd = 74826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetNetherBossWraithStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNetherBossWraithStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74826, XrefRangeEnd = 74903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetFishingPiranhaStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFishingPiranhaStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74903, XrefRangeEnd = 75028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetFlowersOfSummerStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFlowersOfSummerStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75028, XrefRangeEnd = 75073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetXmasSnowFlakesStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetXmasSnowFlakesStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75073, XrefRangeEnd = 75118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetNewYearStartDateTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNewYearStartDateTime_Private_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75118, XrefRangeEnd = 75184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetMiniEventNextStartTime(WorldRandomEventType miniEvent)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&miniEvent);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMiniEventNextStartTime_Public_Static_DateTime_WorldRandomEventType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 75217, RefRangeEnd = 75229, XrefRangeStart = 75184, XrefRangeEnd = 75217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetTheBestSetStartTime(bool getNext = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&getNext);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTheBestSetStartTime_Public_Static_DateTime_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 75257, RefRangeEnd = 75259, XrefRangeStart = 75229, XrefRangeEnd = 75257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime GetPreviousTheBestSetStartTime()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPreviousTheBestSetStartTime_Public_Static_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 75294, RefRangeEnd = 75299, XrefRangeStart = 75259, XrefRangeEnd = 75294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetCurrentTheBestSetTheme()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentTheBestSetTheme_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75299, XrefRangeEnd = 75392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTheBestSetThemeFromTicks(long ticks)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&ticks);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTheBestSetThemeFromTicks_Public_Static_String_Int64_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75392, XrefRangeEnd = 75411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsTheBestSetEntryPhaseRunning()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsTheBestSetEntryPhaseRunning_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 75446, RefRangeEnd = 75447, XrefRangeStart = 75411, XrefRangeEnd = 75446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ItemPacks.ItemPack GetHalloweenTowerItemPackByDate(Il2CppSystem.DateTime date)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&date);
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetHalloweenTowerItemPackByDate_Public_Static_ItemPack_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new ItemPacks.ItemPack(pointer);
	}

	public EventDates(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
