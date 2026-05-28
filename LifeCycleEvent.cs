using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class LifeCycleEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static LifeCycleEvent()
	{
		Il2CppClassPointerStore<LifeCycleEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LifeCycleEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LifeCycleEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LifeCycleEvent>.NativeClassPtr, 100664956);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17940, RefRangeEnd = 17941, XrefRangeStart = 17916, XrefRangeEnd = 17940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LifeCycleEvent(int age)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LifeCycleEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&age);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public LifeCycleEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
