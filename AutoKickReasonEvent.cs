using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AutoKickReasonEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

	static AutoKickReasonEvent()
	{
		Il2CppClassPointerStore<AutoKickReasonEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AutoKickReasonEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AutoKickReasonEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AutoKickReasonEvent>.NativeClassPtr, 100664942);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17592, RefRangeEnd = 17593, XrefRangeStart = 17564, XrefRangeEnd = 17592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AutoKickReasonEvent(string reason, int kickErrorNumber)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AutoKickReasonEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(reason);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &kickErrorNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AutoKickReasonEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
