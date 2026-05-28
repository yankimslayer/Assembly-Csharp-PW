using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Kernys.Bson;

public static class KukouriTime : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_timeOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_timeOffsetComparison;

	private static readonly System.IntPtr NativeFieldInfoPtr_allowedInaccuracyInMilliseconds;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastInaccurateTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentAccuracyCorrectionTries;

	private static readonly System.IntPtr NativeFieldInfoPtr_lag;

	private static readonly System.IntPtr NativeFieldInfoPtr_syncTimeKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_syncTimeServerSleepKey;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetTimeOffset_Public_Static_Boolean_DateTime_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetServerTimeOffset_Public_Static_TimeSpan_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Get_Public_Static_DateTime_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ParseServerTimeFromBSON_Public_Static_DateTime_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ParseServerSleepFromBSON_Public_Static_Int32_BSONObject_0;

	public unsafe static Il2CppSystem.TimeSpan timeOffset
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.TimeSpan result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_timeOffset, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_timeOffset, (void*)(&timeSpan));
		}
	}

	public unsafe static Il2CppStructArray<int> timeOffsetComparison
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_timeOffsetComparison, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_timeOffsetComparison, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int allowedInaccuracyInMilliseconds
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_allowedInaccuracyInMilliseconds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_allowedInaccuracyInMilliseconds, (void*)(&num));
		}
	}

	public unsafe static Il2CppSystem.DateTime lastInaccurateTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastInaccurateTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastInaccurateTime, (void*)(&dateTime));
		}
	}

	public unsafe static int currentAccuracyCorrectionTries
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentAccuracyCorrectionTries, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentAccuracyCorrectionTries, (void*)(&num));
		}
	}

	public unsafe static int lag
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lag, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lag, (void*)(&num));
		}
	}

	public unsafe static string syncTimeKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_syncTimeKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_syncTimeKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string syncTimeServerSleepKey
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_syncTimeServerSleepKey, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_syncTimeServerSleepKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static KukouriTime()
	{
		Il2CppClassPointerStore<KukouriTime>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "KukouriTime");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr);
		NativeFieldInfoPtr_timeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, "timeOffset");
		NativeFieldInfoPtr_timeOffsetComparison = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, "timeOffsetComparison");
		NativeFieldInfoPtr_allowedInaccuracyInMilliseconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, "allowedInaccuracyInMilliseconds");
		NativeFieldInfoPtr_lastInaccurateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, "lastInaccurateTime");
		NativeFieldInfoPtr_currentAccuracyCorrectionTries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, "currentAccuracyCorrectionTries");
		NativeFieldInfoPtr_lag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, "lag");
		NativeFieldInfoPtr_syncTimeKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, "syncTimeKey");
		NativeFieldInfoPtr_syncTimeServerSleepKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, "syncTimeServerSleepKey");
		NativeMethodInfoPtr_SetTimeOffset_Public_Static_Boolean_DateTime_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, 100678129);
		NativeMethodInfoPtr_GetServerTimeOffset_Public_Static_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, 100678130);
		NativeMethodInfoPtr_Get_Public_Static_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, 100678131);
		NativeMethodInfoPtr_ParseServerTimeFromBSON_Public_Static_DateTime_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, 100678132);
		NativeMethodInfoPtr_ParseServerSleepFromBSON_Public_Static_Int32_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KukouriTime>.NativeClassPtr, 100678133);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 255962, RefRangeEnd = 255963, XrefRangeStart = 255857, XrefRangeEnd = 255962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool SetTimeOffset(Il2CppSystem.DateTime serverTime, int roundTripTimeInMilliseconds, int serverSleep)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&serverTime);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &roundTripTimeInMilliseconds;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &serverSleep;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTimeOffset_Public_Static_Boolean_DateTime_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 255963, XrefRangeEnd = 255967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.TimeSpan GetServerTimeOffset()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetServerTimeOffset_Public_Static_TimeSpan_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.TimeSpan*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(657)]
	[CachedScanResults(RefRangeStart = 255976, RefRangeEnd = 256633, XrefRangeStart = 255967, XrefRangeEnd = 255976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime Get()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Get_Public_Static_DateTime_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 256638, RefRangeEnd = 256639, XrefRangeStart = 256633, XrefRangeEnd = 256638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppSystem.DateTime ParseServerTimeFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ParseServerTimeFromBSON_Public_Static_DateTime_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 256663, RefRangeEnd = 256664, XrefRangeStart = 256639, XrefRangeEnd = 256663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int ParseServerSleepFromBSON(BSONObject bson)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ParseServerSleepFromBSON_Public_Static_Int32_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public KukouriTime(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
