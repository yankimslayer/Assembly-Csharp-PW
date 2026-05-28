using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class DailyRollEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Int32_0;

	static DailyRollEvent()
	{
		Il2CppClassPointerStore<DailyRollEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DailyRollEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DailyRollEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyRollEvent>.NativeClassPtr, 100664859);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 14816, RefRangeEnd = 14817, XrefRangeStart = 14779, XrefRangeEnd = 14816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DailyRollEvent(string name, string type, string reward, int amount)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DailyRollEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(type);
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(reward);
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public DailyRollEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
