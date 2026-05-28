using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class SecretBaseLaboratoryEndEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_Int32_Int32_Int32_0;

	static SecretBaseLaboratoryEndEvent()
	{
		Il2CppClassPointerStore<SecretBaseLaboratoryEndEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SecretBaseLaboratoryEndEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecretBaseLaboratoryEndEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretBaseLaboratoryEndEvent>.NativeClassPtr, 100664878);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 15502, XrefRangeEnd = 15561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SecretBaseLaboratoryEndEvent(string method, int deaths, int kills, int teamSize, int roomsReached, int xpGained, int playTimeSeconds)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecretBaseLaboratoryEndEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[7];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &deaths;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &kills;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &teamSize;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &roomsReached;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &xpGained;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = &playTimeSeconds;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SecretBaseLaboratoryEndEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
