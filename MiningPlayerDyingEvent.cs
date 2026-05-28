using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class MiningPlayerDyingEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0;

	static MiningPlayerDyingEvent()
	{
		Il2CppClassPointerStore<MiningPlayerDyingEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MiningPlayerDyingEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningPlayerDyingEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningPlayerDyingEvent>.NativeClassPtr, 100664884);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 15795, RefRangeEnd = 15796, XrefRangeStart = 15767, XrefRangeEnd = 15795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MiningPlayerDyingEvent(int level, string method)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningPlayerDyingEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&level);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(method);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MiningPlayerDyingEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
