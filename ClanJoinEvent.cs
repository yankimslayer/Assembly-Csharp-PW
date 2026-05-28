using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ClanJoinEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static ClanJoinEvent()
	{
		Il2CppClassPointerStore<ClanJoinEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ClanJoinEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClanJoinEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanJoinEvent>.NativeClassPtr, 100664918);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16846, RefRangeEnd = 16847, XrefRangeStart = 16822, XrefRangeEnd = 16846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ClanJoinEvent(int clanLevel)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClanJoinEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&clanLevel);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ClanJoinEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
