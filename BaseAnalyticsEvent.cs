using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public class BaseAnalyticsEvent : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_eventKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_firstTimeOnly;

	private static readonly System.IntPtr NativeFieldInfoPtr_sendToUnityAnalytics;

	private static readonly System.IntPtr NativeFieldInfoPtr_sendToDevToDev;

	private static readonly System.IntPtr NativeFieldInfoPtr_sendToSingular;

	private static readonly System.IntPtr NativeFieldInfoPtr_sendToFirebase;

	private static readonly System.IntPtr NativeFieldInfoPtr_parameters;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe string eventKey
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eventKey);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eventKey)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe bool firstTimeOnly
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_firstTimeOnly);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_firstTimeOnly)) = flag;
		}
	}

	public unsafe bool sendToUnityAnalytics
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendToUnityAnalytics);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendToUnityAnalytics)) = flag;
		}
	}

	public unsafe bool sendToDevToDev
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendToDevToDev);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendToDevToDev)) = flag;
		}
	}

	public unsafe bool sendToSingular
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendToSingular);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendToSingular)) = flag;
		}
	}

	public unsafe bool sendToFirebase
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendToFirebase);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendToFirebase)) = flag;
		}
	}

	public unsafe Dictionary<string, Il2CppSystem.Object> parameters
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parameters);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, Il2CppSystem.Object>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parameters)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static BaseAnalyticsEvent()
	{
		Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BaseAnalyticsEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr);
		NativeFieldInfoPtr_eventKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr, "eventKey");
		NativeFieldInfoPtr_firstTimeOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr, "firstTimeOnly");
		NativeFieldInfoPtr_sendToUnityAnalytics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr, "sendToUnityAnalytics");
		NativeFieldInfoPtr_sendToDevToDev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr, "sendToDevToDev");
		NativeFieldInfoPtr_sendToSingular = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr, "sendToSingular");
		NativeFieldInfoPtr_sendToFirebase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr, "sendToFirebase");
		NativeFieldInfoPtr_parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr, "parameters");
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr, 100664961);
	}

	[CallerCount(116)]
	[CachedScanResults(RefRangeStart = 18015, RefRangeEnd = 18131, XrefRangeStart = 18009, XrefRangeEnd = 18015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BaseAnalyticsEvent()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseAnalyticsEvent>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public BaseAnalyticsEvent(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
