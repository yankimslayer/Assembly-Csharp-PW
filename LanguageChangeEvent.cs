using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class LanguageChangeEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

	static LanguageChangeEvent()
	{
		Il2CppClassPointerStore<LanguageChangeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LanguageChangeEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LanguageChangeEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageChangeEvent>.NativeClassPtr, 100664856);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 14729, RefRangeEnd = 14731, XrefRangeStart = 14701, XrefRangeEnd = 14729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LanguageChangeEvent(string language, bool atWelcomeScene)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LanguageChangeEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(language);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &atWelcomeScene;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public LanguageChangeEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
