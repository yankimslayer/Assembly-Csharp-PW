using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class TutorialQuestCompletedEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0;

	static TutorialQuestCompletedEvent()
	{
		Il2CppClassPointerStore<TutorialQuestCompletedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TutorialQuestCompletedEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TutorialQuestCompletedEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialQuestCompletedEvent>.NativeClassPtr, 100664861);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 14903, RefRangeEnd = 14904, XrefRangeStart = 14862, XrefRangeEnd = 14903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TutorialQuestCompletedEvent(string identifier, int gemsGained, int xpGained, int byteCoinsGained)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialQuestCompletedEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gemsGained;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &xpGained;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &byteCoinsGained;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TutorialQuestCompletedEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
