using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AppLaunchEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	static AppLaunchEvent()
	{
		Il2CppClassPointerStore<AppLaunchEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AppLaunchEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppLaunchEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppLaunchEvent>.NativeClassPtr, 100664851);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 14576, XrefRangeEnd = 14594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AppLaunchEvent()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppLaunchEvent>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AppLaunchEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
