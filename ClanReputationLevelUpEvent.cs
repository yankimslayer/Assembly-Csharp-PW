using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ClanReputationLevelUpEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

	static ClanReputationLevelUpEvent()
	{
		Il2CppClassPointerStore<ClanReputationLevelUpEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ClanReputationLevelUpEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClanReputationLevelUpEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanReputationLevelUpEvent>.NativeClassPtr, 100664917);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16821, RefRangeEnd = 16822, XrefRangeStart = 16791, XrefRangeEnd = 16821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ClanReputationLevelUpEvent(int gemsUsed, int reputationLevel)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClanReputationLevelUpEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&gemsUsed);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &reputationLevel;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ClanReputationLevelUpEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
