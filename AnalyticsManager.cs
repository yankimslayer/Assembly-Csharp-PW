using System;
using System.Runtime.CompilerServices;
using DevToDev.Analytics;
using Firebase.Analytics;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Services.Analytics;

public static class AnalyticsManager : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_applicationVersionCodeForAnalytics;

	private static readonly System.IntPtr NativeFieldInfoPtr_hasPlayerGivenConsent;

	private static readonly System.IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Uninitialize_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendAnalyticsEvent_Public_Static_Void_BaseAnalyticsEvent_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RouteAnalyticsEvent_Private_Static_Void_BaseAnalyticsEvent_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendUnityAnalyticsEvent_Private_Static_Void_String_Dictionary_2_String_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendDevtodevEvent_Private_Static_Void_String_Dictionary_2_String_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendSingularEvent_Private_Static_Void_String_Dictionary_2_String_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendFirebaseEvent_Private_Static_Void_String_Dictionary_2_String_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResolveFirstTimeTag_Private_Static_Void_BaseAnalyticsEvent_byref_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CreateDTDCustomEventParameters_Private_Static_DTDCustomEventParameters_Dictionary_2_String_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDTDParameters_Private_Static_Dictionary_2_String_Object_Dictionary_2_String_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CreateFirebaseCustomEventParameters_Private_Static_Il2CppReferenceArray_1_Parameter_Dictionary_2_String_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCustomEvent_Private_Static_CustomEvent_String_Dictionary_2_String_Object_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTrackingConsent_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTrackingConsentSeen_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetHasPlayerGivenConsent_Public_Static_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HasPlayerGivenConsent_Public_Static_Boolean_0;

	public unsafe static string applicationVersionCodeForAnalytics
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_applicationVersionCodeForAnalytics, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_applicationVersionCodeForAnalytics, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static bool hasPlayerGivenConsent
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hasPlayerGivenConsent, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hasPlayerGivenConsent, (void*)(&flag));
		}
	}

	static AnalyticsManager()
	{
		Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AnalyticsManager");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr);
		NativeFieldInfoPtr_applicationVersionCodeForAnalytics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, "applicationVersionCodeForAnalytics");
		NativeFieldInfoPtr_hasPlayerGivenConsent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, "hasPlayerGivenConsent");
		NativeMethodInfoPtr_Initialize_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664822);
		NativeMethodInfoPtr_Uninitialize_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664823);
		NativeMethodInfoPtr_SendAnalyticsEvent_Public_Static_Void_BaseAnalyticsEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664824);
		NativeMethodInfoPtr_RouteAnalyticsEvent_Private_Static_Void_BaseAnalyticsEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664825);
		NativeMethodInfoPtr_SendUnityAnalyticsEvent_Private_Static_Void_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664826);
		NativeMethodInfoPtr_SendDevtodevEvent_Private_Static_Void_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664827);
		NativeMethodInfoPtr_SendSingularEvent_Private_Static_Void_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664828);
		NativeMethodInfoPtr_SendFirebaseEvent_Private_Static_Void_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664829);
		NativeMethodInfoPtr_ResolveFirstTimeTag_Private_Static_Void_BaseAnalyticsEvent_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664830);
		NativeMethodInfoPtr_CreateDTDCustomEventParameters_Private_Static_DTDCustomEventParameters_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664831);
		NativeMethodInfoPtr_GetDTDParameters_Private_Static_Dictionary_2_String_Object_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664832);
		NativeMethodInfoPtr_CreateFirebaseCustomEventParameters_Private_Static_Il2CppReferenceArray_1_Parameter_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664833);
		NativeMethodInfoPtr_GetCustomEvent_Private_Static_CustomEvent_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664834);
		NativeMethodInfoPtr_GetTrackingConsent_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664835);
		NativeMethodInfoPtr_GetTrackingConsentSeen_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664836);
		NativeMethodInfoPtr_SetHasPlayerGivenConsent_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664837);
		NativeMethodInfoPtr_HasPlayerGivenConsent_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsManager>.NativeClassPtr, 100664838);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 13799, RefRangeEnd = 13800, XrefRangeStart = 13726, XrefRangeEnd = 13799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Initialize()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Initialize_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13800, XrefRangeEnd = 13802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Uninitialize()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Uninitialize_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(169)]
	[CachedScanResults(RefRangeStart = 13820, RefRangeEnd = 13989, XrefRangeStart = 13802, XrefRangeEnd = 13820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendAnalyticsEvent(BaseAnalyticsEvent analyticsEvent)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)analyticsEvent);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendAnalyticsEvent_Public_Static_Void_BaseAnalyticsEvent_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 14037, RefRangeEnd = 14038, XrefRangeStart = 13989, XrefRangeEnd = 14037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RouteAnalyticsEvent(BaseAnalyticsEvent analyticsEvent)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)analyticsEvent);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RouteAnalyticsEvent_Private_Static_Void_BaseAnalyticsEvent_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 14038, XrefRangeEnd = 14048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendUnityAnalyticsEvent(string eventName, Dictionary<string, Il2CppSystem.Object> paramPairs)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(eventName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)paramPairs);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendUnityAnalyticsEvent_Private_Static_Void_String_Dictionary_2_String_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 14048, XrefRangeEnd = 14057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendDevtodevEvent(string eventName, Dictionary<string, Il2CppSystem.Object> parametersDictionary)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(eventName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parametersDictionary);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendDevtodevEvent_Private_Static_Void_String_Dictionary_2_String_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 14057, XrefRangeEnd = 14068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendSingularEvent(string eventName, Dictionary<string, Il2CppSystem.Object> parametersDictionary)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(eventName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parametersDictionary);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendSingularEvent_Private_Static_Void_String_Dictionary_2_String_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 14068, XrefRangeEnd = 14075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendFirebaseEvent(string eventName, Dictionary<string, Il2CppSystem.Object> parametersDictionary)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(eventName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parametersDictionary);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendFirebaseEvent_Private_Static_Void_String_Dictionary_2_String_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 14075, XrefRangeEnd = 14082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ResolveFirstTimeTag(BaseAnalyticsEvent analyticsEvent, out bool hasBeenSentAlready)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)analyticsEvent);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref hasBeenSentAlready);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResolveFirstTimeTag_Private_Static_Void_BaseAnalyticsEvent_byref_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 14117, RefRangeEnd = 14119, XrefRangeStart = 14082, XrefRangeEnd = 14117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static DTDCustomEventParameters CreateDTDCustomEventParameters(Dictionary<string, Il2CppSystem.Object> parameters)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateDTDCustomEventParameters_Private_Static_DTDCustomEventParameters_Dictionary_2_String_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<DTDCustomEventParameters>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 14144, RefRangeEnd = 14146, XrefRangeStart = 14119, XrefRangeEnd = 14144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Dictionary<string, Il2CppSystem.Object> GetDTDParameters(Dictionary<string, Il2CppSystem.Object> parameters)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDTDParameters_Private_Static_Dictionary_2_String_Object_Dictionary_2_String_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 14212, RefRangeEnd = 14214, XrefRangeStart = 14146, XrefRangeEnd = 14212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppReferenceArray<Parameter> CreateFirebaseCustomEventParameters(Dictionary<string, Il2CppSystem.Object> parameters)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateFirebaseCustomEventParameters_Private_Static_Il2CppReferenceArray_1_Parameter_Dictionary_2_String_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Parameter>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 14229, RefRangeEnd = 14231, XrefRangeStart = 14214, XrefRangeEnd = 14229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CustomEvent GetCustomEvent(string eventName, Dictionary<string, Il2CppSystem.Object> parameters)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(eventName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parameters);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCustomEvent_Private_Static_CustomEvent_String_Dictionary_2_String_Object_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CustomEvent>(intPtr) : null;
	}

	[CallerCount(0)]
	public unsafe static bool GetTrackingConsent()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTrackingConsent_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool GetTrackingConsentSeen()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTrackingConsentSeen_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 14231, XrefRangeEnd = 14235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetHasPlayerGivenConsent(bool flag)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&flag);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetHasPlayerGivenConsent_Public_Static_Void_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 14235, XrefRangeEnd = 14239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool HasPlayerGivenConsent()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HasPlayerGivenConsent_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public AnalyticsManager(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
