using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class RollDrops : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_DoesTreeDropSeed_Public_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesTreeDropExtraBlock_Public_Static_Boolean_BlockType_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TreeDropsBlocks_Public_Static_Int16_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_TreeDropsGems_Public_Static_Int16_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BlockDropsGems_Public_Static_Int16_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RollD100_Private_Static_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenericRoll_Private_Static_Int16_Int16_Int16_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GenericRoll_Public_Static_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RollPosition_Public_Static_Int32_Int32_Int32_0;

	static RollDrops()
	{
		Il2CppClassPointerStore<RollDrops>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RollDrops");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RollDrops>.NativeClassPtr);
		NativeMethodInfoPtr_DoesTreeDropSeed_Public_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674346);
		NativeMethodInfoPtr_DoesTreeDropExtraBlock_Public_Static_Boolean_BlockType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674347);
		NativeMethodInfoPtr_TreeDropsBlocks_Public_Static_Int16_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674348);
		NativeMethodInfoPtr_TreeDropsGems_Public_Static_Int16_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674349);
		NativeMethodInfoPtr_BlockDropsGems_Public_Static_Int16_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674350);
		NativeMethodInfoPtr_RollD100_Private_Static_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674351);
		NativeMethodInfoPtr_GenericRoll_Private_Static_Int16_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674352);
		NativeMethodInfoPtr_GenericRoll_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674353);
		NativeMethodInfoPtr_RollPosition_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RollDrops>.NativeClassPtr, 100674354);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151211, XrefRangeEnd = 151216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesTreeDropSeed(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesTreeDropSeed_Public_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151216, XrefRangeEnd = 151232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesTreeDropExtraBlock(World.BlockType blockType, float blockExtraDropMultiplier)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&blockType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockExtraDropMultiplier;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesTreeDropExtraBlock_Public_Static_Boolean_BlockType_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151232, XrefRangeEnd = 151240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static short TreeDropsBlocks(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TreeDropsBlocks_Public_Static_Int16_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151269, RefRangeEnd = 151270, XrefRangeStart = 151240, XrefRangeEnd = 151269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static short TreeDropsGems(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_TreeDropsGems_Public_Static_Int16_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 151310, RefRangeEnd = 151311, XrefRangeStart = 151270, XrefRangeEnd = 151310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static short BlockDropsGems(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BlockDropsGems_Public_Static_Int16_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151311, XrefRangeEnd = 151312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static byte RollD100()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RollD100_Private_Static_Byte_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(byte*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 151312, XrefRangeEnd = 151313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static short GenericRoll(short minInclusive, short maxExclusive)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&minInclusive);
		*(short**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &maxExclusive;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenericRoll_Private_Static_Int16_Int16_Int16_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(10)]
	[CachedScanResults(RefRangeStart = 151322, RefRangeEnd = 151332, XrefRangeStart = 151313, XrefRangeEnd = 151322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GenericRoll(int minInclusive, int maxExclusive)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&minInclusive);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &maxExclusive;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GenericRoll_Public_Static_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 151341, RefRangeEnd = 151345, XrefRangeStart = 151332, XrefRangeEnd = 151341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int RollPosition(int min, int max)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&min);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &max;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RollPosition_Public_Static_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public RollDrops(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
