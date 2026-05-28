using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class WishingWellRollEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static WishingWellRollEvent()
	{
		Il2CppClassPointerStore<WishingWellRollEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WishingWellRollEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WishingWellRollEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WishingWellRollEvent>.NativeClassPtr, 100664868);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 15201, XrefRangeEnd = 15225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WishingWellRollEvent(int prize)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WishingWellRollEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&prize);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WishingWellRollEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
