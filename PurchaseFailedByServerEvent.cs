using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class PurchaseFailedByServerEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static PurchaseFailedByServerEvent()
	{
		Il2CppClassPointerStore<PurchaseFailedByServerEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PurchaseFailedByServerEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PurchaseFailedByServerEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseFailedByServerEvent>.NativeClassPtr, 100664946);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17702, RefRangeEnd = 17703, XrefRangeStart = 17680, XrefRangeEnd = 17702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PurchaseFailedByServerEvent(string reason)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PurchaseFailedByServerEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(reason);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PurchaseFailedByServerEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
