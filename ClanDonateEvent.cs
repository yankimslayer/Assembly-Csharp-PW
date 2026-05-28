using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ClanDonateEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

	static ClanDonateEvent()
	{
		Il2CppClassPointerStore<ClanDonateEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ClanDonateEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClanDonateEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanDonateEvent>.NativeClassPtr, 100664916);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16790, RefRangeEnd = 16791, XrefRangeStart = 16760, XrefRangeEnd = 16790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ClanDonateEvent(int gemsUsed, int clanLevel)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClanDonateEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&gemsUsed);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &clanLevel;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ClanDonateEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
