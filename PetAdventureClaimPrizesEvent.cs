using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class PetAdventureClaimPrizesEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	static PetAdventureClaimPrizesEvent()
	{
		Il2CppClassPointerStore<PetAdventureClaimPrizesEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PetAdventureClaimPrizesEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PetAdventureClaimPrizesEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetAdventureClaimPrizesEvent>.NativeClassPtr, 100664912);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16689, RefRangeEnd = 16690, XrefRangeStart = 16665, XrefRangeEnd = 16689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PetAdventureClaimPrizesEvent(int amount)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PetAdventureClaimPrizesEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&amount);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PetAdventureClaimPrizesEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
