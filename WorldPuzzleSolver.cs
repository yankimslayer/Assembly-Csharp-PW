using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public class WorldPuzzleSolver : Il2CppSystem.Object
{
	public sealed class CompletePuzzle : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_pieces;

		private static readonly System.IntPtr NativeFieldInfoPtr_xOffsets;

		private static readonly System.IntPtr NativeFieldInfoPtr_yOffsets;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		public unsafe Il2CppStructArray<World.BlockType> pieces
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pieces);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pieces)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> xOffsets
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xOffsets);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_xOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> yOffsets
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_yOffsets);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_yOffsets)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		static CompletePuzzle()
		{
			Il2CppClassPointerStore<CompletePuzzle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr, "CompletePuzzle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompletePuzzle>.NativeClassPtr);
			NativeFieldInfoPtr_pieces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompletePuzzle>.NativeClassPtr, "pieces");
			NativeFieldInfoPtr_xOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompletePuzzle>.NativeClassPtr, "xOffsets");
			NativeFieldInfoPtr_yOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompletePuzzle>.NativeClassPtr, "yOffsets");
			NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompletePuzzle>.NativeClassPtr, 100675706);
		}

		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 67853, RefRangeEnd = 67896, XrefRangeStart = 67853, XrefRangeEnd = 67896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompletePuzzle(Il2CppStructArray<World.BlockType> pieces, Il2CppStructArray<int> xOffsets, Il2CppStructArray<int> yOffsets)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompletePuzzle>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)pieces);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)xOffsets);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)yOffsets);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_BlockType_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public CompletePuzzle(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public CompletePuzzle()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompletePuzzle>.NativeClassPtr))
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_allFossils;

	private static readonly System.IntPtr NativeFieldInfoPtr_allGraffiti;

	private static readonly System.IntPtr NativeFieldInfoPtr_allMonoliths;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCompleteArrayByBlockType_Private_Il2CppReferenceArray_1_CompletePuzzle_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_World_Int32_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Il2CppReferenceArray<CompletePuzzle> allFossils
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allFossils);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CompletePuzzle>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allFossils)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<CompletePuzzle> allGraffiti
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allGraffiti);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CompletePuzzle>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allGraffiti)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<CompletePuzzle> allMonoliths
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allMonoliths);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CompletePuzzle>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_allMonoliths)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static WorldPuzzleSolver()
	{
		Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldPuzzleSolver");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr);
		NativeFieldInfoPtr_allFossils = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr, "allFossils");
		NativeFieldInfoPtr_allGraffiti = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr, "allGraffiti");
		NativeFieldInfoPtr_allMonoliths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr, "allMonoliths");
		NativeMethodInfoPtr_GetCompleteArrayByBlockType_Private_Il2CppReferenceArray_1_CompletePuzzle_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr, 100675703);
		NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_World_Int32_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr, 100675704);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr, 100675705);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186666, XrefRangeEnd = 186674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppReferenceArray<CompletePuzzle> GetCompleteArrayByBlockType(World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCompleteArrayByBlockType_Private_Il2CppReferenceArray_1_CompletePuzzle_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CompletePuzzle>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 186689, RefRangeEnd = 186690, XrefRangeStart = 186674, XrefRangeEnd = 186689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool DoesBreakingDestroyPuzzle(World world, int positionX, int positionY, World.BlockType blockType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionX;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &positionY;
		*(World.BlockType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &blockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesBreakingDestroyPuzzle_Public_Boolean_World_Int32_Int32_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 186996, RefRangeEnd = 186997, XrefRangeStart = 186690, XrefRangeEnd = 186996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldPuzzleSolver()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldPuzzleSolver>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WorldPuzzleSolver(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
