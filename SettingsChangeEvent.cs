using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class SettingsChangeEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

	static SettingsChangeEvent()
	{
		Il2CppClassPointerStore<SettingsChangeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SettingsChangeEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SettingsChangeEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingsChangeEvent>.NativeClassPtr, 100664855);
	}

	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 14686, RefRangeEnd = 14701, XrefRangeStart = 14660, XrefRangeEnd = 14686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SettingsChangeEvent(string name, string value)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SettingsChangeEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(value);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SettingsChangeEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
