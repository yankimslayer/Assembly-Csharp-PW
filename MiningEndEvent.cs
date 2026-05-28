using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class MiningEndEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_Int32_0;

	static MiningEndEvent()
	{
		Il2CppClassPointerStore<MiningEndEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MiningEndEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiningEndEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiningEndEvent>.NativeClassPtr, 100664883);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 15766, RefRangeEnd = 15767, XrefRangeStart = 15667, XrefRangeEnd = 15766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MiningEndEvent(int level, string method, int nuggetsCollected, int xpGained, int gemstoneBlocksBroken, int kills, int collectedIngredients, int collectedGemstonesTiny, int collectedGemstonesSmall, int collectedGemstonesMedium, int collectedGemstonesLarge, int collectedGemsstonesHuge, string pickaxeName, int playTimeSeconds)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiningEndEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[14];
		*ptr = (nint)(&level);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(method);
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &nuggetsCollected;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &xpGained;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(IntPtr)))) = &gemstoneBlocksBroken;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(IntPtr)))) = &kills;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(IntPtr)))) = &collectedIngredients;
		*(int**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(IntPtr)))) = &collectedGemstonesTiny;
		*(int**)((byte*)ptr + checked((nuint)8u * unchecked((nuint)sizeof(IntPtr)))) = &collectedGemstonesSmall;
		*(int**)((byte*)ptr + checked((nuint)9u * unchecked((nuint)sizeof(IntPtr)))) = &collectedGemstonesMedium;
		*(int**)((byte*)ptr + checked((nuint)10u * unchecked((nuint)sizeof(IntPtr)))) = &collectedGemstonesLarge;
		*(int**)((byte*)ptr + checked((nuint)11u * unchecked((nuint)sizeof(IntPtr)))) = &collectedGemsstonesHuge;
		*(IntPtr*)((byte*)ptr + checked((nuint)12u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(pickaxeName);
		*(int**)((byte*)ptr + checked((nuint)13u * unchecked((nuint)sizeof(IntPtr)))) = &playTimeSeconds;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_String_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public MiningEndEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
