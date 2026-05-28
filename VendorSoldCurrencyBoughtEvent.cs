using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class VendorSoldCurrencyBoughtEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static VendorSoldCurrencyBoughtEvent()
	{
		Il2CppClassPointerStore<VendorSoldCurrencyBoughtEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "VendorSoldCurrencyBoughtEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorSoldCurrencyBoughtEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorSoldCurrencyBoughtEvent>.NativeClassPtr, 100664954);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17890, RefRangeEnd = 17891, XrefRangeStart = 17868, XrefRangeEnd = 17890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe VendorSoldCurrencyBoughtEvent(string catalog)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorSoldCurrencyBoughtEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(catalog);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public VendorSoldCurrencyBoughtEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
