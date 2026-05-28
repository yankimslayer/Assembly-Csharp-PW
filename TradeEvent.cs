using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class TradeEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Int32_String_String_String_String_Int32_0;

	static TradeEvent()
	{
		Il2CppClassPointerStore<TradeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TradeEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TradeEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Int32_String_String_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeEvent>.NativeClassPtr, 100664939);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 17504, RefRangeEnd = 17507, XrefRangeStart = 17437, XrefRangeEnd = 17504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TradeEvent(string actionType, string newItem0, string newItem1, string newItem2, string newItem3, int byteCoinsGained, string tradedItem0, string tradedItem1, string tradedItem2, string tradedItem3, int byteCoinsGiven)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TradeEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[11];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(newItem0);
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(newItem1);
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(newItem2);
		*(IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(newItem3);
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &byteCoinsGained;
		*(IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(tradedItem0);
		*(IntPtr*)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(tradedItem1);
		*(IntPtr*)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(tradedItem2);
		*(IntPtr*)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(tradedItem3);
		*(int**)((byte*)ptr + checked((nuint)10u * unchecked((nuint)sizeof(IntPtr)))) = &byteCoinsGiven;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Int32_String_String_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TradeEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
