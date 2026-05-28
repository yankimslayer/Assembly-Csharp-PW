using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class MiningStartEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0;

	static MiningStartEvent()
	{
		Il2CppClassPointerStore<MiningStartEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MiningStartEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningStartEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningStartEvent>.NativeClassPtr, 100664882);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 15666, RefRangeEnd = 15667, XrefRangeStart = 15638, XrefRangeEnd = 15666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MiningStartEvent(int level, string pickaxeName)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningStartEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&level);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(pickaxeName);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MiningStartEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
