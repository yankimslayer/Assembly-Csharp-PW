using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class FishingEndEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_String_String_0;

	static FishingEndEvent()
	{
		Il2CppClassPointerStore<FishingEndEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FishingEndEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FishingEndEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FishingEndEvent>.NativeClassPtr, 100664908);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 16559, RefRangeEnd = 16561, XrefRangeStart = 16520, XrefRangeEnd = 16559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FishingEndEvent(bool success, int waitTimeSeconds, string species, string size)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FishingEndEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = (nint)(&success);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &waitTimeSeconds;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(species);
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(size);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FishingEndEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
