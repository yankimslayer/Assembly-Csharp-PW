using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class BestSetVoteEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	static BestSetVoteEvent()
	{
		Il2CppClassPointerStore<BestSetVoteEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BestSetVoteEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BestSetVoteEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestSetVoteEvent>.NativeClassPtr, 100664922);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 16933, XrefRangeEnd = 16951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BestSetVoteEvent()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BestSetVoteEvent>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public BestSetVoteEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
