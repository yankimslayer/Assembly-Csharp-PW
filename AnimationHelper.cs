using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class AnimationHelper : Il2CppSystem.Object
{
	public enum AnimalAnimationType
	{
		Idle,
		Animation1,
		Animation2,
		Full
	}

	public enum AnimationBreakAfterLastFrameType
	{
		None,
		Talk
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_random;

	private static readonly System.IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationLoopCountInBreak_Public_Static_Int32_AnimationBreakAfterLastFrameType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationLoopCountBeforeBreakAfterLastFrame_Public_Static_Int32_AnimationBreakAfterLastFrameType_0;

	public unsafe static Il2CppSystem.Random random
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_random, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Random>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_random, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)random));
		}
	}

	static AnimationHelper()
	{
		Il2CppClassPointerStore<AnimationHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AnimationHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationHelper>.NativeClassPtr);
		NativeFieldInfoPtr_random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationHelper>.NativeClassPtr, "random");
		NativeMethodInfoPtr_Initialize_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationHelper>.NativeClassPtr, 100666076);
		NativeMethodInfoPtr_GetAnimationLoopCountInBreak_Public_Static_Int32_AnimationBreakAfterLastFrameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationHelper>.NativeClassPtr, 100666077);
		NativeMethodInfoPtr_GetAnimationLoopCountBeforeBreakAfterLastFrame_Public_Static_Int32_AnimationBreakAfterLastFrameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationHelper>.NativeClassPtr, 100666078);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 34522, RefRangeEnd = 34528, XrefRangeStart = 34511, XrefRangeEnd = 34522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Initialize()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Initialize_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34528, XrefRangeEnd = 34529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetAnimationLoopCountInBreak(AnimationBreakAfterLastFrameType animationBreakAfterLastFrameType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&animationBreakAfterLastFrameType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationLoopCountInBreak_Public_Static_Int32_AnimationBreakAfterLastFrameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 34529, XrefRangeEnd = 34530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetAnimationLoopCountBeforeBreakAfterLastFrame(AnimationBreakAfterLastFrameType animationBreakAfterLastFrameType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&animationBreakAfterLastFrameType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationLoopCountBeforeBreakAfterLastFrame_Public_Static_Int32_AnimationBreakAfterLastFrameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public AnimationHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
