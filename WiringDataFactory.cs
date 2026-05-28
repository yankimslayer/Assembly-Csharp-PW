using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class WiringDataFactory : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_SpawnWiringDummyItem_Public_Static_WiringItemBase_BlockType_0;

	static WiringDataFactory()
	{
		Il2CppClassPointerStore<WiringDataFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WiringDataFactory");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WiringDataFactory>.NativeClassPtr);
		NativeMethodInfoPtr_SpawnWiringDummyItem_Public_Static_WiringItemBase_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringDataFactory>.NativeClassPtr, 100674610);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 155992, RefRangeEnd = 155995, XrefRangeStart = 155973, XrefRangeEnd = 155992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static WiringItemBase SpawnWiringDummyItem(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SpawnWiringDummyItem_Public_Static_WiringItemBase_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<WiringItemBase>(intPtr) : null;
	}

	public WiringDataFactory(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
