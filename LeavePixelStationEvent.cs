using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class LeavePixelStationEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static LeavePixelStationEvent()
	{
		Il2CppClassPointerStore<LeavePixelStationEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LeavePixelStationEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeavePixelStationEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeavePixelStationEvent>.NativeClassPtr, 100664902);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 16370, RefRangeEnd = 16378, XrefRangeStart = 16348, XrefRangeEnd = 16370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LeavePixelStationEvent(string exitReason)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeavePixelStationEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(exitReason);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public LeavePixelStationEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
