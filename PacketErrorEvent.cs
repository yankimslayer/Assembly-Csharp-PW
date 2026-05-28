using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class PacketErrorEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static PacketErrorEvent()
	{
		Il2CppClassPointerStore<PacketErrorEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PacketErrorEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PacketErrorEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PacketErrorEvent>.NativeClassPtr, 100664944);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 17640, RefRangeEnd = 17641, XrefRangeStart = 17618, XrefRangeEnd = 17640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PacketErrorEvent(string reason)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PacketErrorEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(reason);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PacketErrorEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
