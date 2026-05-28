using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class PetAdventurePrizeAddedEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

	static PetAdventurePrizeAddedEvent()
	{
		Il2CppClassPointerStore<PetAdventurePrizeAddedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PetAdventurePrizeAddedEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PetAdventurePrizeAddedEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PetAdventurePrizeAddedEvent>.NativeClassPtr, 100664913);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16718, RefRangeEnd = 16719, XrefRangeStart = 16690, XrefRangeEnd = 16718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PetAdventurePrizeAddedEvent(string blockType, int amount)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PetAdventurePrizeAddedEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(blockType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PetAdventurePrizeAddedEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
