using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AutoKickWorldKickReasonEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static AutoKickWorldKickReasonEvent()
	{
		Il2CppClassPointerStore<AutoKickWorldKickReasonEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AutoKickWorldKickReasonEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AutoKickWorldKickReasonEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoKickWorldKickReasonEvent>.NativeClassPtr, 100664943);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17617, RefRangeEnd = 17618, XrefRangeStart = 17593, XrefRangeEnd = 17617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AutoKickWorldKickReasonEvent(int kickErrorNumber)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AutoKickWorldKickReasonEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&kickErrorNumber);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AutoKickWorldKickReasonEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
