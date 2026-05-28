using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CurrencyGemsEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0;

	static CurrencyGemsEvent()
	{
		Il2CppClassPointerStore<CurrencyGemsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CurrencyGemsEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CurrencyGemsEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CurrencyGemsEvent>.NativeClassPtr, 100664923);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 16981, RefRangeEnd = 16983, XrefRangeStart = 16951, XrefRangeEnd = 16981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CurrencyGemsEvent(bool add, int gems)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CurrencyGemsEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&add);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gems;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CurrencyGemsEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
