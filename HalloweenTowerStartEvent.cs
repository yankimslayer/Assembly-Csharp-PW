using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class HalloweenTowerStartEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static HalloweenTowerStartEvent()
	{
		Il2CppClassPointerStore<HalloweenTowerStartEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "HalloweenTowerStartEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HalloweenTowerStartEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HalloweenTowerStartEvent>.NativeClassPtr, 100664893);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16067, RefRangeEnd = 16068, XrefRangeStart = 16045, XrefRangeEnd = 16067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe HalloweenTowerStartEvent(string accessMethod)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HalloweenTowerStartEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(accessMethod);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public HalloweenTowerStartEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
