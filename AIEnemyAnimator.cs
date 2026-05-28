using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public class AIEnemyAnimator : MonoBehaviour
{
	[System.Serializable]
	public sealed class AnimationsArray : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_helper;

		private static readonly System.IntPtr NativeFieldInfoPtr_animation;

		private static readonly System.IntPtr NativeFieldInfoPtr_nextAnimation;

		private static readonly System.IntPtr NativeFieldInfoPtr_loop;

		private static readonly System.IntPtr NativeFieldInfoPtr_maxLoopCount;

		private static readonly System.IntPtr NativeFieldInfoPtr_playToEnd;

		private static readonly System.IntPtr NativeFieldInfoPtr_frameRate;

		private static readonly System.IntPtr NativeFieldInfoPtr_timeToStayInOneFrame;

		private static readonly System.IntPtr NativeFieldInfoPtr_framesArray;

		private static readonly System.IntPtr NativeFieldInfoPtr_realFramesArray;

		private static readonly System.IntPtr NativeMethodInfoPtr_Init_Public_Void_AIEnemyType_AIEnemyAnimationAnimationNames_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetTimeToStayInOneFrame_Public_Single_0;

		public unsafe string helper
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helper)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe AIEnemyAnimationAnimationNames animation
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animation);
				return *(AIEnemyAnimationAnimationNames*)num;
			}
			set
			{
				*(AIEnemyAnimationAnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animation)) = aIEnemyAnimationAnimationNames;
			}
		}

		public unsafe AIEnemyAnimationAnimationNames nextAnimation
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextAnimation);
				return *(AIEnemyAnimationAnimationNames*)num;
			}
			set
			{
				*(AIEnemyAnimationAnimationNames*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextAnimation)) = aIEnemyAnimationAnimationNames;
			}
		}

		public unsafe bool loop
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loop);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loop)) = flag;
			}
		}

		public unsafe int maxLoopCount
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxLoopCount);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxLoopCount)) = num;
			}
		}

		public unsafe bool playToEnd
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playToEnd);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playToEnd)) = flag;
			}
		}

		public unsafe int frameRate
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameRate);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_frameRate)) = num;
			}
		}

		public unsafe float timeToStayInOneFrame
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timeToStayInOneFrame);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timeToStayInOneFrame)) = num;
			}
		}

		public unsafe Il2CppStructArray<FramesArray> framesArray
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_framesArray);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<FramesArray>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_framesArray)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> realFramesArray
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_realFramesArray);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_realFramesArray)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		static AnimationsArray()
		{
			Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "AnimationsArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr);
			NativeFieldInfoPtr_helper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "helper");
			NativeFieldInfoPtr_animation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "animation");
			NativeFieldInfoPtr_nextAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "nextAnimation");
			NativeFieldInfoPtr_loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "loop");
			NativeFieldInfoPtr_maxLoopCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "maxLoopCount");
			NativeFieldInfoPtr_playToEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "playToEnd");
			NativeFieldInfoPtr_frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "frameRate");
			NativeFieldInfoPtr_timeToStayInOneFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "timeToStayInOneFrame");
			NativeFieldInfoPtr_framesArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "framesArray");
			NativeFieldInfoPtr_realFramesArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, "realFramesArray");
			NativeMethodInfoPtr_Init_Public_Void_AIEnemyType_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, 100664052);
			NativeMethodInfoPtr_GetTimeToStayInOneFrame_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr, 100664053);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 5142, RefRangeEnd = 5144, XrefRangeStart = 5108, XrefRangeEnd = 5142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(AIEnemyType aiEnemyType, AIEnemyAnimationAnimationNames animationName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&aiEnemyType);
			*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationName;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Void_AIEnemyType_AIEnemyAnimationAnimationNames_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe float GetTimeToStayInOneFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTimeToStayInOneFrame_Public_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public AnimationsArray(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public AnimationsArray()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimationsArray>.NativeClassPtr))
		{
		}
	}

	[System.Serializable]
	[StructLayout(LayoutKind.Explicit)]
	public struct FramesArray
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_frameCount;

		private static readonly System.IntPtr NativeFieldInfoPtr_realFrameNumber;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetFrameNumber_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetFrameNumber_Public_Int32_0;

		[FieldOffset(0)]
		public int frameCount;

		[FieldOffset(4)]
		public int realFrameNumber;

		static FramesArray()
		{
			Il2CppClassPointerStore<FramesArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "FramesArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FramesArray>.NativeClassPtr);
			NativeFieldInfoPtr_frameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FramesArray>.NativeClassPtr, "frameCount");
			NativeFieldInfoPtr_realFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FramesArray>.NativeClassPtr, "realFrameNumber");
			NativeMethodInfoPtr_SetFrameNumber_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FramesArray>.NativeClassPtr, 100664054);
			NativeMethodInfoPtr_GetFrameNumber_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FramesArray>.NativeClassPtr, 100664055);
		}

		[CallerCount(0)]
		public unsafe void SetFrameNumber(int frameNumber)
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&frameNumber);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetFrameNumber_Public_Void_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe int GetFrameNumber()
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFrameNumber_Public_Int32_0, (System.IntPtr)(nint)Unsafe.AsPointer(ref this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FramesArray>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyMonoBehaviourBase;

	private static readonly System.IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly System.IntPtr NativeFieldInfoPtr_isPlaying;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldPlayToEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldStopPlayingIfNewAnimationIsNotIdle;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_timeToStayInOneFrame;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentFrameNumber;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentEyeLidsFrameNumber;

	private static readonly System.IntPtr NativeFieldInfoPtr_loopCounter;

	private static readonly System.IntPtr NativeFieldInfoPtr_keepThisAnimationOnCooldownCounter;

	private static readonly System.IntPtr NativeFieldInfoPtr_showGizmos;

	private static readonly System.IntPtr NativeFieldInfoPtr_subAIEnemyAnimators;

	private static readonly System.IntPtr NativeFieldInfoPtr_isSubAnimator;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodyTransformOriginalOrderInLayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_bodySpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_eyeLidsTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_eyeLids;

	private static readonly System.IntPtr NativeFieldInfoPtr_eyeLidsTransformOriginalOrderInLayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_eyeLidsSpriteRenderer;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyType;

	private static readonly System.IntPtr NativeFieldInfoPtr_sortingOrderLevel;

	private static readonly System.IntPtr NativeFieldInfoPtr_pivotHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_localPositionHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_directionTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter;

	private static readonly System.IntPtr NativeFieldInfoPtr_isBlinking;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastRealFrameNumberForPlayAudio;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempSoundType;

	private static readonly System.IntPtr NativeFieldInfoPtr_animationsArray;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempColorForSetAlpha;

	private static readonly System.IntPtr NativeMethodInfoPtr_DeepCopyAnimationsArray_Public_Void_AnimationsArray_byref_AnimationsArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_InitAnimationsArray_Public_Void_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SubUpdate_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyUpdate_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckShouldDestroyByAnimation_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateHelper_Private_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Play_Public_Void_AIEnemyAnimationAnimationNames_Single_Single_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetKeepThisAnimationOnCooldownCounter_Public_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldPlay_Public_Boolean_AIEnemyAnimationAnimationNames_Boolean_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsSameAnimation_Public_Boolean_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanOverrideAnimation_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetKeepThisAnimationOnCooldownCounter_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentAnimation_Public_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCurrentAnimation_Public_Void_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentFrameNumber_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetIsPlaying_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetShouldPlayToEnd_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetShouldPlayToEnd_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentAnimationFrameCount_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsInLastFrame_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetAlpha_Public_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSortingLayerName_Public_Void_BlockSortingLayerType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSortingLayerOrder_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAnimationLength_Public_Single_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Hide_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Show_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GoToFrameAndStayThere_Public_Int32_AIEnemyAnimationAnimationNames_Int32_Vector3_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Transform myTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe AIEnemyMonoBehaviourBase aiEnemyMonoBehaviourBase
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyMonoBehaviourBase);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIEnemyMonoBehaviourBase>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_aiEnemyMonoBehaviourBase)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aIEnemyMonoBehaviourBase));
		}
	}

	public unsafe bool isStarted
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStarted);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isStarted)) = flag;
		}
	}

	public unsafe bool isPlaying
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isPlaying);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isPlaying)) = flag;
		}
	}

	public unsafe bool shouldPlayToEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldPlayToEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldPlayToEnd)) = flag;
		}
	}

	public unsafe bool shouldStopPlayingIfNewAnimationIsNotIdle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldStopPlayingIfNewAnimationIsNotIdle);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldStopPlayingIfNewAnimationIsNotIdle)) = flag;
		}
	}

	public unsafe float animationTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationTime)) = num;
		}
	}

	public unsafe float timeToStayInOneFrame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timeToStayInOneFrame);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timeToStayInOneFrame)) = num;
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

	public unsafe int currentEyeLidsFrameNumber
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentEyeLidsFrameNumber);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentEyeLidsFrameNumber)) = num;
		}
	}

	public unsafe int loopCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loopCounter);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loopCounter)) = num;
		}
	}

	public unsafe float keepThisAnimationOnCooldownCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_keepThisAnimationOnCooldownCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_keepThisAnimationOnCooldownCounter)) = num;
		}
	}

	public unsafe bool showGizmos
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showGizmos);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showGizmos)) = flag;
		}
	}

	public unsafe Il2CppReferenceArray<AIEnemyAnimator> subAIEnemyAnimators
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_subAIEnemyAnimators);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AIEnemyAnimator>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_subAIEnemyAnimators)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe bool isSubAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSubAnimator);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSubAnimator)) = flag;
		}
	}

	public unsafe Transform bodyTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe int bodyTransformOriginalOrderInLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTransformOriginalOrderInLayer);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodyTransformOriginalOrderInLayer)) = num;
		}
	}

	public unsafe SpriteRenderer bodySpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodySpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bodySpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
		}
	}

	public unsafe Transform eyeLidsTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe GameObject eyeLids
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLids);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLids)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe int eyeLidsTransformOriginalOrderInLayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsTransformOriginalOrderInLayer);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsTransformOriginalOrderInLayer)) = num;
		}
	}

	public unsafe SpriteRenderer eyeLidsSpriteRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSpriteRenderer);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_eyeLidsSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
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

	public unsafe int sortingOrderLevel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sortingOrderLevel);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sortingOrderLevel)) = num;
		}
	}

	public unsafe Vector2 pivotHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pivotHelper);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_pivotHelper)) = vector;
		}
	}

	public unsafe Vector3 localPositionHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_localPositionHelper);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_localPositionHelper)) = vector;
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

	public unsafe Transform directionTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_directionTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe float doEyeLidsBlinkCooldownCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter)) = num;
		}
	}

	public unsafe bool isBlinking
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlinking);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isBlinking)) = flag;
		}
	}

	public unsafe int lastRealFrameNumberForPlayAudio
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastRealFrameNumberForPlayAudio);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastRealFrameNumberForPlayAudio)) = num;
		}
	}

	public unsafe AudioManager.SoundType tempSoundType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSoundType);
			return *(AudioManager.SoundType*)num;
		}
		set
		{
			*(AudioManager.SoundType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSoundType)) = soundType;
		}
	}

	public unsafe Il2CppReferenceArray<AnimationsArray> animationsArray
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationsArray);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AnimationsArray>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_animationsArray)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Color tempColorForSetAlpha
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempColorForSetAlpha);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempColorForSetAlpha)) = color;
		}
	}

	static AIEnemyAnimator()
	{
		Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIEnemyAnimator");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr);
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_aiEnemyMonoBehaviourBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "aiEnemyMonoBehaviourBase");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_isPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "isPlaying");
		NativeFieldInfoPtr_shouldPlayToEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "shouldPlayToEnd");
		NativeFieldInfoPtr_shouldStopPlayingIfNewAnimationIsNotIdle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "shouldStopPlayingIfNewAnimationIsNotIdle");
		NativeFieldInfoPtr_animationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "animationTime");
		NativeFieldInfoPtr_timeToStayInOneFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "timeToStayInOneFrame");
		NativeFieldInfoPtr_currentFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "currentFrameNumber");
		NativeFieldInfoPtr_currentEyeLidsFrameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "currentEyeLidsFrameNumber");
		NativeFieldInfoPtr_loopCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "loopCounter");
		NativeFieldInfoPtr_keepThisAnimationOnCooldownCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "keepThisAnimationOnCooldownCounter");
		NativeFieldInfoPtr_showGizmos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "showGizmos");
		NativeFieldInfoPtr_subAIEnemyAnimators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "subAIEnemyAnimators");
		NativeFieldInfoPtr_isSubAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "isSubAnimator");
		NativeFieldInfoPtr_bodyTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "bodyTransform");
		NativeFieldInfoPtr_bodyTransformOriginalOrderInLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "bodyTransformOriginalOrderInLayer");
		NativeFieldInfoPtr_bodySpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "bodySpriteRenderer");
		NativeFieldInfoPtr_eyeLidsTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "eyeLidsTransform");
		NativeFieldInfoPtr_eyeLids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "eyeLids");
		NativeFieldInfoPtr_eyeLidsTransformOriginalOrderInLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "eyeLidsTransformOriginalOrderInLayer");
		NativeFieldInfoPtr_eyeLidsSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "eyeLidsSpriteRenderer");
		NativeFieldInfoPtr_aiEnemyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "aiEnemyType");
		NativeFieldInfoPtr_sortingOrderLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "sortingOrderLevel");
		NativeFieldInfoPtr_pivotHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "pivotHelper");
		NativeFieldInfoPtr_localPositionHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "localPositionHelper");
		NativeFieldInfoPtr_currentAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "currentAnimation");
		NativeFieldInfoPtr_directionTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "directionTransform");
		NativeFieldInfoPtr_doEyeLidsBlinkCooldownCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "doEyeLidsBlinkCooldownCounter");
		NativeFieldInfoPtr_isBlinking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "isBlinking");
		NativeFieldInfoPtr_lastRealFrameNumberForPlayAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "lastRealFrameNumberForPlayAudio");
		NativeFieldInfoPtr_tempSoundType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "tempSoundType");
		NativeFieldInfoPtr_animationsArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "animationsArray");
		NativeFieldInfoPtr_tempColorForSetAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, "tempColorForSetAlpha");
		NativeMethodInfoPtr_DeepCopyAnimationsArray_Public_Void_AnimationsArray_byref_AnimationsArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664019);
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664020);
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664021);
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664022);
		NativeMethodInfoPtr_InitAnimationsArray_Public_Void_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664023);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664024);
		NativeMethodInfoPtr_SubUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664025);
		NativeMethodInfoPtr_MyUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664026);
		NativeMethodInfoPtr_CheckShouldDestroyByAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664027);
		NativeMethodInfoPtr_UpdateHelper_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664028);
		NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664029);
		NativeMethodInfoPtr_Play_Public_Void_AIEnemyAnimationAnimationNames_Single_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664030);
		NativeMethodInfoPtr_SetKeepThisAnimationOnCooldownCounter_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664031);
		NativeMethodInfoPtr_ShouldPlay_Public_Boolean_AIEnemyAnimationAnimationNames_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664032);
		NativeMethodInfoPtr_IsSameAnimation_Public_Boolean_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664033);
		NativeMethodInfoPtr_CanOverrideAnimation_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664034);
		NativeMethodInfoPtr_GetKeepThisAnimationOnCooldownCounter_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664035);
		NativeMethodInfoPtr_GetCurrentAnimation_Public_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664036);
		NativeMethodInfoPtr_SetCurrentAnimation_Public_Void_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664037);
		NativeMethodInfoPtr_GetCurrentFrameNumber_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664038);
		NativeMethodInfoPtr_GetIsPlaying_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664039);
		NativeMethodInfoPtr_GetShouldPlayToEnd_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664040);
		NativeMethodInfoPtr_ResetShouldPlayToEnd_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664041);
		NativeMethodInfoPtr_GetCurrentAnimationFrameCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664042);
		NativeMethodInfoPtr_IsInLastFrame_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664043);
		NativeMethodInfoPtr_SetAlpha_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664044);
		NativeMethodInfoPtr_SetSortingLayerName_Public_Void_BlockSortingLayerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664045);
		NativeMethodInfoPtr_SetSortingLayerOrder_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664046);
		NativeMethodInfoPtr_GetAnimationLength_Public_Single_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664047);
		NativeMethodInfoPtr_Hide_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664048);
		NativeMethodInfoPtr_Show_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664049);
		NativeMethodInfoPtr_GoToFrameAndStayThere_Public_Int32_AIEnemyAnimationAnimationNames_Int32_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664050);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr, 100664051);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5144, XrefRangeEnd = 5148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeepCopyAnimationsArray(AnimationsArray original, ref AnimationsArray copyTo)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)original));
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)copyTo);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeepCopyAnimationsArray_Public_Void_AnimationsArray_byref_AnimationsArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5148, XrefRangeEnd = 5149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5149, XrefRangeEnd = 5150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 5208, RefRangeEnd = 5212, XrefRangeStart = 5150, XrefRangeEnd = 5208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 5237, RefRangeEnd = 5238, XrefRangeStart = 5212, XrefRangeEnd = 5237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitAnimationsArray(AIEnemyType aiEnemyType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitAnimationsArray_Public_Void_AIEnemyType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5238, XrefRangeEnd = 5255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 5265, RefRangeEnd = 5266, XrefRangeStart = 5255, XrefRangeEnd = 5265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SubUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SubUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 5269, RefRangeEnd = 5272, XrefRangeStart = 5266, XrefRangeEnd = 5269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 5284, RefRangeEnd = 5285, XrefRangeStart = 5272, XrefRangeEnd = 5284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckShouldDestroyByAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckShouldDestroyByAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 5325, RefRangeEnd = 5327, XrefRangeStart = 5285, XrefRangeEnd = 5325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateHelper(int i)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&i);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateHelper_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 5377, RefRangeEnd = 5379, XrefRangeStart = 5327, XrefRangeEnd = 5377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateEyeLids()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateEyeLids_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 5393, RefRangeEnd = 5397, XrefRangeStart = 5379, XrefRangeEnd = 5393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Play(AIEnemyAnimationAnimationNames animation, float targetPositionX = 0f, float targetPositionY = 0f, float forceKeepOnTime = 0f, int frameNumber = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&animation);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &targetPositionX;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &targetPositionY;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &forceKeepOnTime;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameNumber;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Play_Public_Void_AIEnemyAnimationAnimationNames_Single_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetKeepThisAnimationOnCooldownCounter(float forceKeepOnTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&forceKeepOnTime);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetKeepThisAnimationOnCooldownCounter_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5397, XrefRangeEnd = 5398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldPlay(AIEnemyAnimationAnimationNames animation, bool overrideKeepAnimationOn = true, bool dontCheckCurrentAnimation = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&animation);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &overrideKeepAnimationOn;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &dontCheckCurrentAnimation;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldPlay_Public_Boolean_AIEnemyAnimationAnimationNames_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsSameAnimation(AIEnemyAnimationAnimationNames animation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&animation);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsSameAnimation_Public_Boolean_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool CanOverrideAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanOverrideAnimation_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetKeepThisAnimationOnCooldownCounter()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetKeepThisAnimationOnCooldownCounter_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe AIEnemyAnimationAnimationNames GetCurrentAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentAnimation_Public_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyAnimationAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void SetCurrentAnimation(AIEnemyAnimationAnimationNames newCurrentAnimation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&newCurrentAnimation);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCurrentAnimation_Public_Void_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetCurrentFrameNumber()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentFrameNumber_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool GetIsPlaying()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetIsPlaying_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool GetShouldPlayToEnd()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetShouldPlayToEnd_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe void ResetShouldPlayToEnd()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetShouldPlayToEnd_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5398, XrefRangeEnd = 5399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetCurrentAnimationFrameCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentAnimationFrameCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5399, XrefRangeEnd = 5400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsInLastFrame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsInLastFrame_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 5425, RefRangeEnd = 5426, XrefRangeStart = 5400, XrefRangeEnd = 5425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetAlpha(float alpha)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&alpha);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAlpha_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 5463, RefRangeEnd = 5465, XrefRangeStart = 5426, XrefRangeEnd = 5463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSortingLayerName(BlockSortingLayerType blockSortingLayerType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockSortingLayerType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSortingLayerName_Public_Void_BlockSortingLayerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 5502, RefRangeEnd = 5503, XrefRangeStart = 5465, XrefRangeEnd = 5502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSortingLayerOrder(int level)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&level);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSortingLayerOrder_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5503, XrefRangeEnd = 5504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float GetAnimationLength(AIEnemyAnimationAnimationNames animation)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&animation);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAnimationLength_Public_Single_AIEnemyAnimationAnimationNames_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5504, XrefRangeEnd = 5517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Hide()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Hide_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5517, XrefRangeEnd = 5530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Show()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Show_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 5664, RefRangeEnd = 5666, XrefRangeStart = 5530, XrefRangeEnd = 5664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GoToFrameAndStayThere(AIEnemyAnimationAnimationNames animation, int frameNumber, Vector3 followToPoint, bool useEyeLids)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&animation);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &frameNumber;
		*(Vector3**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &followToPoint;
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &useEyeLids;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GoToFrameAndStayThere_Public_Int32_AIEnemyAnimationAnimationNames_Int32_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 5666, XrefRangeEnd = 5669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AIEnemyAnimator()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIEnemyAnimator>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AIEnemyAnimator(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
