using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class FamFoodEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0;

	static FamFoodEvent()
	{
		Il2CppClassPointerStore<FamFoodEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FamFoodEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FamFoodEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FamFoodEvent>.NativeClassPtr, 100664887);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 15899, RefRangeEnd = 15901, XrefRangeStart = 15866, XrefRangeEnd = 15899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FamFoodEvent(string actionType, string famFoodType, int gemsUsed)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FamFoodEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(famFoodType);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &gemsUsed;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FamFoodEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
