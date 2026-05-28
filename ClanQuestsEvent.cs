using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ClanQuestsEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Int32_Int32_0;

	static ClanQuestsEvent()
	{
		Il2CppClassPointerStore<ClanQuestsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ClanQuestsEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClanQuestsEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClanQuestsEvent>.NativeClassPtr, 100664863);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 15002, RefRangeEnd = 15004, XrefRangeStart = 14957, XrefRangeEnd = 15002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ClanQuestsEvent(string actionType, string identifier, int xpGained, int gemsGained, int byteCoinsGained)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClanQuestsEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[5];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(identifier);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &xpGained;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &gemsGained;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &byteCoinsGained;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ClanQuestsEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
