using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class HubWorldEnterFirstTimeEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	static HubWorldEnterFirstTimeEvent()
	{
		Il2CppClassPointerStore<HubWorldEnterFirstTimeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "HubWorldEnterFirstTimeEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HubWorldEnterFirstTimeEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HubWorldEnterFirstTimeEvent>.NativeClassPtr, 100664852);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 14612, RefRangeEnd = 14613, XrefRangeStart = 14594, XrefRangeEnd = 14612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe HubWorldEnterFirstTimeEvent()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HubWorldEnterFirstTimeEvent>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public HubWorldEnterFirstTimeEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
