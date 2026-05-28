using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class JetRaceMysteryChestEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_String_0;

	static JetRaceMysteryChestEvent()
	{
		Il2CppClassPointerStore<JetRaceMysteryChestEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "JetRaceMysteryChestEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JetRaceMysteryChestEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JetRaceMysteryChestEvent>.NativeClassPtr, 100664899);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 16284, RefRangeEnd = 16285, XrefRangeStart = 16247, XrefRangeEnd = 16284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe JetRaceMysteryChestEvent(string rewardLevel, string rewardType, int amount, string blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JetRaceMysteryChestEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardLevel);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(rewardType);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public JetRaceMysteryChestEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
