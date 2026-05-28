using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class NewInstallEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	static NewInstallEvent()
	{
		Il2CppClassPointerStore<NewInstallEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NewInstallEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NewInstallEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewInstallEvent>.NativeClassPtr, 100664957);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 17941, XrefRangeEnd = 17959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NewInstallEvent()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewInstallEvent>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public NewInstallEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
