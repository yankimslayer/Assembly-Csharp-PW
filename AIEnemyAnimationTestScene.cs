using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

public class AIEnemyAnimationTestScene : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_aiEnemyGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_aiEnemyAnimator;

	private static readonly IntPtr NativeFieldInfoPtr_aiEnemyType;

	private static readonly IntPtr NativeFieldInfoPtr_aiEnemyAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_currentAnimation;

	private static readonly IntPtr NativeFieldInfoPtr_frameNumber;

	private static readonly IntPtr NativeFieldInfoPtr_currentAnimationFrameCount;

	private static readonly IntPtr NativeFieldInfoPtr_currentFrameNumber;

	private static readonly IntPtr NativeFieldInfoPtr_isConfigDataInited;

	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_PlayAnimation_Public_Void_AIEnemyAnimationAnimationNames_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetCurrentAnimationFrameCount_Public_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_InstantiateNewAiEnemy_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DestroyCurrentAIEnemy_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DestroyALlAIEnemies_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe GameObject aiEnemyGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe AIEnemyAnimator aiEnemyAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimator);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<AIEnemyAnimator>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aIEnemyAnimator));
		}
	}

	public unsafe AIEnemyType aiEnemyType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyType);
			return *(AIEnemyType*)num;
		}
		set
		{
			*(AIEnemyType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyType)) = aIEnemyType;
		}
	}

	public unsafe AIEnemyAnimationAnimationNames aiEnemyAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimation);
			return *(AIEnemyAnimationAnimationNames*)num;
		}
		set
		{
			*(AIEnemyAnimationAnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyAnimation)) = aIEnemyAnimationAnimationNames;
		}
	}

	public unsafe AIEnemyAnimationAnimationNames currentAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAnimation);
			return *(AIEnemyAnimationAnimationNames*)num;
		}
		set
		{
			*(AIEnemyAnimationAnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAnimation)) = aIEnemyAnimationAnimationNames;
		}
	}

	public unsafe int frameNumber
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameNumber);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameNumber)) = num;
		}
	}

	public unsafe int currentAnimationFrameCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAnimationFrameCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentAnimationFrameCount)) = num;
		}
	}

	public unsafe int currentFrameNumber
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFrameNumber);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentFrameNumber)) = num;
		}
	}

	public unsafe static bool isConfigDataInited
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isConfigDataInited, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isConfigDataInited, (void*)(&flag));
		}
	}

	static AIEnemyAnimationTestScene()
	{
		Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIEnemyAnimationTestScene");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr);
		NativeFieldInfoPtr_aiEnemyGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "aiEnemyGameObject");
		NativeFieldInfoPtr_aiEnemyAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "aiEnemyAnimator");
		NativeFieldInfoPtr_aiEnemyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "aiEnemyType");
		NativeFieldInfoPtr_aiEnemyAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "aiEnemyAnimation");
		NativeFieldInfoPtr_currentAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "currentAnimation");
		NativeFieldInfoPtr_frameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "frameNumber");
		NativeFieldInfoPtr_currentAnimationFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "currentAnimationFrameCount");
		NativeFieldInfoPtr_currentFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "currentFrameNumber");
		NativeFieldInfoPtr_isConfigDataInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, "isConfigDataInited");
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, 100675845);
		NativeMethodInfoPtr_PlayAnimation_Public_Void_AIEnemyAnimationAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, 100675846);
		NativeMethodInfoPtr_GetCurrentAnimationFrameCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, 100675847);
		NativeMethodInfoPtr_InstantiateNewAiEnemy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, 100675848);
		NativeMethodInfoPtr_DestroyCurrentAIEnemy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, 100675849);
		NativeMethodInfoPtr_DestroyALlAIEnemies_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, 100675850);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr, 100675851);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188016, XrefRangeEnd = 188034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayAnimation(AIEnemyAnimationAnimationNames animation, int frameNumber)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&animation);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &frameNumber;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayAnimation_Public_Void_AIEnemyAnimationAnimationNames_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetCurrentAnimationFrameCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentAnimationFrameCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188034, XrefRangeEnd = 188081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InstantiateNewAiEnemy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InstantiateNewAiEnemy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 188096, RefRangeEnd = 188098, XrefRangeStart = 188081, XrefRangeEnd = 188096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DestroyCurrentAIEnemy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DestroyCurrentAIEnemy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188098, XrefRangeEnd = 188115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DestroyALlAIEnemies()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DestroyALlAIEnemies_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188115, XrefRangeEnd = 188118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIEnemyAnimationTestScene()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIEnemyAnimationTestScene>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AIEnemyAnimationTestScene(IntPtr pointer)
		: base(pointer)
	{
	}
}
