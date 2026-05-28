using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class NetherStartEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

	static NetherStartEvent()
	{
		Il2CppClassPointerStore<NetherStartEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NetherStartEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NetherStartEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetherStartEvent>.NativeClassPtr, 100664865);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 15095, RefRangeEnd = 15096, XrefRangeStart = 15067, XrefRangeEnd = 15095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NetherStartEvent(string method, int level)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NetherStartEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &level;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public NetherStartEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
