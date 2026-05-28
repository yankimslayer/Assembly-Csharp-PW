using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class PlayerPerksEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_String_0;

	static PlayerPerksEvent()
	{
		Il2CppClassPointerStore<PlayerPerksEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerPerksEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerPerksEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerPerksEvent>.NativeClassPtr, 100664875);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 15407, XrefRangeEnd = 15446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PlayerPerksEvent(string actionType, int perkPlacement, int availablePerkSpots, string perkName)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerPerksEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &perkPlacement;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &availablePerkSpots;
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(perkName);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PlayerPerksEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
