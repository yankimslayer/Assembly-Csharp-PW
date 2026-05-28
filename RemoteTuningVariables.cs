using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

public class RemoteTuningVariables : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_defaultUseFullTutorial;

	private static readonly IntPtr NativeFieldInfoPtr_useFullTutorial;

	private static readonly IntPtr NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuEnglish;

	private static readonly IntPtr NativeFieldInfoPtr_showLoungeWorldInMainMenuEnglish;

	private static readonly IntPtr NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuFinnish;

	private static readonly IntPtr NativeFieldInfoPtr_showLoungeWorldInMainMenuFinnish;

	private static readonly IntPtr NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuPolish;

	private static readonly IntPtr NativeFieldInfoPtr_showLoungeWorldInMainMenuPolish;

	private static readonly IntPtr NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuSwedish;

	private static readonly IntPtr NativeFieldInfoPtr_showLoungeWorldInMainMenuSwedish;

	private static readonly IntPtr NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuSpanish;

	private static readonly IntPtr NativeFieldInfoPtr_showLoungeWorldInMainMenuSpanish;

	private static readonly IntPtr NativeFieldInfoPtr_defaultUseUnityAds;

	private static readonly IntPtr NativeFieldInfoPtr_useUnityAds;

	private static readonly IntPtr NativeFieldInfoPtr_defaultUseAdMobAds;

	private static readonly IntPtr NativeFieldInfoPtr_useAdMobAds;

	private static readonly IntPtr NativeFieldInfoPtr_defaultStartErrorMessage;

	private static readonly IntPtr NativeFieldInfoPtr_startErrorMessage;

	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_HandleRemoteSettings_Private_Void_Boolean_Boolean_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldUseFullTutorial_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuEnglish_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuFinnish_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuPolish_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuSwedish_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuSpanish_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldUseUnityAds_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_ShouldUseAdMobAds_Public_Static_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetStartErrorMessageType_Public_Static_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe bool defaultUseFullTutorial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultUseFullTutorial);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultUseFullTutorial)) = flag;
		}
	}

	public unsafe static bool useFullTutorial
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_useFullTutorial, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_useFullTutorial, (void*)(&flag));
		}
	}

	public unsafe bool defaultShowLoungeWorldInMainMenuEnglish
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuEnglish);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuEnglish)) = flag;
		}
	}

	public unsafe static bool showLoungeWorldInMainMenuEnglish
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuEnglish, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuEnglish, (void*)(&flag));
		}
	}

	public unsafe bool defaultShowLoungeWorldInMainMenuFinnish
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuFinnish);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuFinnish)) = flag;
		}
	}

	public unsafe static bool showLoungeWorldInMainMenuFinnish
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuFinnish, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuFinnish, (void*)(&flag));
		}
	}

	public unsafe bool defaultShowLoungeWorldInMainMenuPolish
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuPolish);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuPolish)) = flag;
		}
	}

	public unsafe static bool showLoungeWorldInMainMenuPolish
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuPolish, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuPolish, (void*)(&flag));
		}
	}

	public unsafe bool defaultShowLoungeWorldInMainMenuSwedish
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuSwedish);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuSwedish)) = flag;
		}
	}

	public unsafe static bool showLoungeWorldInMainMenuSwedish
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuSwedish, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuSwedish, (void*)(&flag));
		}
	}

	public unsafe bool defaultShowLoungeWorldInMainMenuSpanish
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuSpanish);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuSpanish)) = flag;
		}
	}

	public unsafe static bool showLoungeWorldInMainMenuSpanish
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuSpanish, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_showLoungeWorldInMainMenuSpanish, (void*)(&flag));
		}
	}

	public unsafe bool defaultUseUnityAds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultUseUnityAds);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultUseUnityAds)) = flag;
		}
	}

	public unsafe static bool useUnityAds
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_useUnityAds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_useUnityAds, (void*)(&flag));
		}
	}

	public unsafe bool defaultUseAdMobAds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultUseAdMobAds);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultUseAdMobAds)) = flag;
		}
	}

	public unsafe static bool useAdMobAds
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_useAdMobAds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_useAdMobAds, (void*)(&flag));
		}
	}

	public unsafe int defaultStartErrorMessage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultStartErrorMessage);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultStartErrorMessage)) = num;
		}
	}

	public unsafe static int startErrorMessage
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_startErrorMessage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_startErrorMessage, (void*)(&num));
		}
	}

	static RemoteTuningVariables()
	{
		Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RemoteTuningVariables");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr);
		NativeFieldInfoPtr_defaultUseFullTutorial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultUseFullTutorial");
		NativeFieldInfoPtr_useFullTutorial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "useFullTutorial");
		NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuEnglish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultShowLoungeWorldInMainMenuEnglish");
		NativeFieldInfoPtr_showLoungeWorldInMainMenuEnglish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "showLoungeWorldInMainMenuEnglish");
		NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuFinnish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultShowLoungeWorldInMainMenuFinnish");
		NativeFieldInfoPtr_showLoungeWorldInMainMenuFinnish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "showLoungeWorldInMainMenuFinnish");
		NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuPolish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultShowLoungeWorldInMainMenuPolish");
		NativeFieldInfoPtr_showLoungeWorldInMainMenuPolish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "showLoungeWorldInMainMenuPolish");
		NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuSwedish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultShowLoungeWorldInMainMenuSwedish");
		NativeFieldInfoPtr_showLoungeWorldInMainMenuSwedish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "showLoungeWorldInMainMenuSwedish");
		NativeFieldInfoPtr_defaultShowLoungeWorldInMainMenuSpanish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultShowLoungeWorldInMainMenuSpanish");
		NativeFieldInfoPtr_showLoungeWorldInMainMenuSpanish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "showLoungeWorldInMainMenuSpanish");
		NativeFieldInfoPtr_defaultUseUnityAds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultUseUnityAds");
		NativeFieldInfoPtr_useUnityAds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "useUnityAds");
		NativeFieldInfoPtr_defaultUseAdMobAds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultUseAdMobAds");
		NativeFieldInfoPtr_useAdMobAds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "useAdMobAds");
		NativeFieldInfoPtr_defaultStartErrorMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "defaultStartErrorMessage");
		NativeFieldInfoPtr_startErrorMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, "startErrorMessage");
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100675998);
		NativeMethodInfoPtr_HandleRemoteSettings_Private_Void_Boolean_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100675999);
		NativeMethodInfoPtr_ShouldUseFullTutorial_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676000);
		NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuEnglish_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676001);
		NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuFinnish_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676002);
		NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuPolish_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676003);
		NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuSwedish_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676004);
		NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuSpanish_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676005);
		NativeMethodInfoPtr_ShouldUseUnityAds_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676006);
		NativeMethodInfoPtr_ShouldUseAdMobAds_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676007);
		NativeMethodInfoPtr_GetStartErrorMessageType_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676008);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr, 100676009);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192222, XrefRangeEnd = 192251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192251, XrefRangeEnd = 192288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HandleRemoteSettings(bool wasUpdatedFromServer, bool settingsChanged, int serverResponse)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&wasUpdatedFromServer);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &settingsChanged;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &serverResponse;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HandleRemoteSettings_Private_Void_Boolean_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192288, XrefRangeEnd = 192290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ShouldUseFullTutorial()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldUseFullTutorial_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192290, XrefRangeEnd = 192292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ShouldShowLoungeWorldInMainMenuEnglish()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuEnglish_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192292, XrefRangeEnd = 192294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ShouldShowLoungeWorldInMainMenuFinnish()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuFinnish_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192294, XrefRangeEnd = 192296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ShouldShowLoungeWorldInMainMenuPolish()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuPolish_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192296, XrefRangeEnd = 192298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ShouldShowLoungeWorldInMainMenuSwedish()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuSwedish_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192298, XrefRangeEnd = 192300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ShouldShowLoungeWorldInMainMenuSpanish()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldShowLoungeWorldInMainMenuSpanish_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool ShouldUseUnityAds()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldUseUnityAds_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192300, XrefRangeEnd = 192302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ShouldUseAdMobAds()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldUseAdMobAds_Public_Static_Boolean_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192302, XrefRangeEnd = 192304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetStartErrorMessageType()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStartErrorMessageType_Public_Static_Int32_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192304, XrefRangeEnd = 192307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe RemoteTuningVariables()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RemoteTuningVariables>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public RemoteTuningVariables(IntPtr pointer)
		: base(pointer)
	{
	}
}
