using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class DailyQuestsEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Int32_Int32_Int32_0;

	static DailyQuestsEvent()
	{
		Il2CppClassPointerStore<DailyQuestsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DailyQuestsEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DailyQuestsEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DailyQuestsEvent>.NativeClassPtr, 100664862);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 14955, RefRangeEnd = 14957, XrefRangeStart = 14904, XrefRangeEnd = 14955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DailyQuestsEvent(string actionType, string identifier, int xpGained, int gemsGained, int byteCoinsGained, int vipDaysGained)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DailyQuestsEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[6];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(identifier);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &xpGained;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &gemsGained;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &byteCoinsGained;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &vipDaysGained;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public DailyQuestsEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
