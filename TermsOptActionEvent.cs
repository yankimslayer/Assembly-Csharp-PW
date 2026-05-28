using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class TermsOptActionEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static TermsOptActionEvent()
	{
		Il2CppClassPointerStore<TermsOptActionEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TermsOptActionEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TermsOptActionEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermsOptActionEvent>.NativeClassPtr, 100664958);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 17981, RefRangeEnd = 17983, XrefRangeStart = 17959, XrefRangeEnd = 17981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TermsOptActionEvent(string actionType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TermsOptActionEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TermsOptActionEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
