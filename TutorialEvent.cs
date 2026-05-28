using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class TutorialEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static TutorialEvent()
	{
		Il2CppClassPointerStore<TutorialEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TutorialEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TutorialEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialEvent>.NativeClassPtr, 100664850);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 14565, RefRangeEnd = 14576, XrefRangeStart = 14541, XrefRangeEnd = 14565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TutorialEvent(int tutorialStep)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&tutorialStep);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TutorialEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
