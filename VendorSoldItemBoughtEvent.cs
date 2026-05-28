using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class VendorSoldItemBoughtEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

	static VendorSoldItemBoughtEvent()
	{
		Il2CppClassPointerStore<VendorSoldItemBoughtEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "VendorSoldItemBoughtEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VendorSoldItemBoughtEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VendorSoldItemBoughtEvent>.NativeClassPtr, 100664953);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17867, RefRangeEnd = 17868, XrefRangeStart = 17841, XrefRangeEnd = 17867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe VendorSoldItemBoughtEvent(string catalog, string blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VendorSoldItemBoughtEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(catalog);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public VendorSoldItemBoughtEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
