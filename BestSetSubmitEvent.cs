using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class BestSetSubmitEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

	static BestSetSubmitEvent()
	{
		Il2CppClassPointerStore<BestSetSubmitEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BestSetSubmitEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BestSetSubmitEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestSetSubmitEvent>.NativeClassPtr, 100664921);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 16931, RefRangeEnd = 16933, XrefRangeStart = 16905, XrefRangeEnd = 16931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BestSetSubmitEvent(string method, string theme)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BestSetSubmitEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(theme);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public BestSetSubmitEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
