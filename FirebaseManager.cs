using System;
using System.Runtime.CompilerServices;
using Firebase.Analytics;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class FirebaseManager : Il2CppSystem.Object
{
	public enum FirebaseCustomEvent
	{
		FirstRecipeFound,
		FirstPerkSet,
		BuySeedsQuestDone,
		Finished5DailyQuests,
		CreateFirstWorld,
		PlayerAccountCreationConfirmed
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_eventsQueue;

	private static readonly System.IntPtr NativeFieldInfoPtr_firebaseInitialized;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitializeFirebaseAndStart_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsInitialized_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendEvent_Public_Static_Void_String_Il2CppReferenceArray_1_Parameter_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackFirstRecipeFound_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackFirstPerkSet_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackFinished5DailyQuests_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackCreateFirstWorld_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TrackPlayerAccountCreationConfirmed_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AddEventToQueue_Private_Static_Void_FirebaseCustomEvent_0;

	public unsafe static List<FirebaseCustomEvent> eventsQueue
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_eventsQueue, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<FirebaseCustomEvent>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_eventsQueue, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static bool firebaseInitialized
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_firebaseInitialized, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_firebaseInitialized, (void*)(&flag));
		}
	}

	static FirebaseManager()
	{
		Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FirebaseManager");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr);
		NativeFieldInfoPtr_eventsQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, "eventsQueue");
		NativeFieldInfoPtr_firebaseInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, "firebaseInitialized");
		NativeMethodInfoPtr_InitializeFirebaseAndStart_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664969);
		NativeMethodInfoPtr_IsInitialized_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664970);
		NativeMethodInfoPtr_SendEvent_Public_Static_Void_String_Il2CppReferenceArray_1_Parameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664971);
		NativeMethodInfoPtr_TrackFirstRecipeFound_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664972);
		NativeMethodInfoPtr_TrackFirstPerkSet_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664973);
		NativeMethodInfoPtr_TrackFinished5DailyQuests_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664974);
		NativeMethodInfoPtr_TrackCreateFirstWorld_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664975);
		NativeMethodInfoPtr_TrackPlayerAccountCreationConfirmed_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664976);
		NativeMethodInfoPtr_AddEventToQueue_Private_Static_Void_FirebaseCustomEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FirebaseManager>.NativeClassPtr, 100664977);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitializeFirebaseAndStart()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitializeFirebaseAndStart_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 18203, XrefRangeEnd = 18205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsInitialized()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsInitialized_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 18228, RefRangeEnd = 18239, XrefRangeStart = 18205, XrefRangeEnd = 18228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendEvent(string eventName, Il2CppReferenceArray<Parameter> parameters)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(eventName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendEvent_Public_Static_Void_String_Il2CppReferenceArray_1_Parameter_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 18239, XrefRangeEnd = 18245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackFirstRecipeFound()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackFirstRecipeFound_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 18245, XrefRangeEnd = 18251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackFirstPerkSet()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackFirstPerkSet_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 18251, XrefRangeEnd = 18257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackFinished5DailyQuests()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackFinished5DailyQuests_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 18257, XrefRangeEnd = 18263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackCreateFirstWorld()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackCreateFirstWorld_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 18263, XrefRangeEnd = 18269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TrackPlayerAccountCreationConfirmed()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TrackPlayerAccountCreationConfirmed_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 18283, RefRangeEnd = 18292, XrefRangeStart = 18269, XrefRangeEnd = 18283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AddEventToQueue(FirebaseCustomEvent firebaseCustomEvent)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&firebaseCustomEvent);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddEventToQueue_Private_Static_Void_FirebaseCustomEvent_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FirebaseManager(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
