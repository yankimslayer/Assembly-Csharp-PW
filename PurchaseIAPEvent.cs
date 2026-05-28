using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class PurchaseIAPEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Single_String_String_0;

	static PurchaseIAPEvent()
	{
		Il2CppClassPointerStore<PurchaseIAPEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PurchaseIAPEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PurchaseIAPEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Single_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseIAPEvent>.NativeClassPtr, 100664945);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 17678, RefRangeEnd = 17680, XrefRangeStart = 17641, XrefRangeEnd = 17678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PurchaseIAPEvent(string identifier, float price, string currencyCode, string iapType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PurchaseIAPEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &price;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(currencyCode);
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(iapType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Single_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PurchaseIAPEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
