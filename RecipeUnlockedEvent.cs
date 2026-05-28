using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class RecipeUnlockedEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_Int32_Int32_0;

	static RecipeUnlockedEvent()
	{
		Il2CppClassPointerStore<RecipeUnlockedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RecipeUnlockedEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RecipeUnlockedEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecipeUnlockedEvent>.NativeClassPtr, 100664872);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 15360, RefRangeEnd = 15361, XrefRangeStart = 15313, XrefRangeEnd = 15360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe RecipeUnlockedEvent(string recipeName, string tier, string rarity, string itemCategory, int complexity, int xpGained)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecipeUnlockedEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[6];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(recipeName);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(tier);
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(rarity);
		*(IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(itemCategory);
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &complexity;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &xpGained;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public RecipeUnlockedEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
