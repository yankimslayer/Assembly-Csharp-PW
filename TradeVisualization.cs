using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public class TradeVisualization : MonoBehaviour
{
	public sealed class TradeVisualizationWrapper : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_isActive;

		private static readonly System.IntPtr NativeFieldInfoPtr_wrapperGameObject;

		private static readonly System.IntPtr NativeFieldInfoPtr_wrapperTransform;

		private static readonly System.IntPtr NativeFieldInfoPtr_blockGameObject;

		private static readonly System.IntPtr NativeFieldInfoPtr_seedGameObject;

		private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteRenderer;

		private static readonly System.IntPtr NativeFieldInfoPtr_seedSpriteRenderer;

		private static readonly System.IntPtr NativeFieldInfoPtr_myPlayerTransform;

		private static readonly System.IntPtr NativeFieldInfoPtr_targetPlayerTransform;

		private static readonly System.IntPtr NativeFieldInfoPtr_targetPosition;

		private static readonly System.IntPtr NativeFieldInfoPtr_tweenSpeed;

		private static readonly System.IntPtr NativeFieldInfoPtr_delayToStart;

		private static readonly System.IntPtr NativeFieldInfoPtr_delayTimeCounter;

		private static readonly System.IntPtr NativeFieldInfoPtr_fadeInLerp;

		private static readonly System.IntPtr NativeFieldInfoPtr_curveLerp;

		private static readonly System.IntPtr NativeFieldInfoPtr_tradeVisualizationEndAnimator;

		public unsafe bool isActive
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isActive);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isActive)) = flag;
			}
		}

		public unsafe GameObject wrapperGameObject
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperGameObject);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
			}
		}

		public unsafe Transform wrapperTransform
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperTransform);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
			}
		}

		public unsafe GameObject blockGameObject
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockGameObject);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
			}
		}

		public unsafe GameObject seedGameObject
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_seedGameObject);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_seedGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
			}
		}

		public unsafe SpriteRenderer blockSpriteRenderer
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteRenderer);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
			}
		}

		public unsafe SpriteRenderer seedSpriteRenderer
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_seedSpriteRenderer);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_seedSpriteRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)spriteRenderer));
			}
		}

		public unsafe Transform myPlayerTransform
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myPlayerTransform);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myPlayerTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
			}
		}

		public unsafe Transform targetPlayerTransform
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetPlayerTransform);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetPlayerTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
			}
		}

		public unsafe Vector3 targetPosition
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetPosition);
				return *(Vector3*)num;
			}
			set
			{
				*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetPosition)) = vector;
			}
		}

		public unsafe float tweenSpeed
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenSpeed);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenSpeed)) = num;
			}
		}

		public unsafe float delayToStart
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayToStart);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayToStart)) = num;
			}
		}

		public unsafe float delayTimeCounter
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayTimeCounter);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayTimeCounter)) = num;
			}
		}

		public unsafe float fadeInLerp
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInLerp);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInLerp)) = num;
			}
		}

		public unsafe float curveLerp
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveLerp);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveLerp)) = num;
			}
		}

		public unsafe TradeVisualizationEndAnimator tradeVisualizationEndAnimator
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizationEndAnimator);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TradeVisualizationEndAnimator>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tradeVisualizationEndAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tradeVisualizationEndAnimator));
			}
		}

		static TradeVisualizationWrapper()
		{
			Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "TradeVisualizationWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr);
			NativeFieldInfoPtr_isActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "isActive");
			NativeFieldInfoPtr_wrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "wrapperGameObject");
			NativeFieldInfoPtr_wrapperTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "wrapperTransform");
			NativeFieldInfoPtr_blockGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "blockGameObject");
			NativeFieldInfoPtr_seedGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "seedGameObject");
			NativeFieldInfoPtr_blockSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "blockSpriteRenderer");
			NativeFieldInfoPtr_seedSpriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "seedSpriteRenderer");
			NativeFieldInfoPtr_myPlayerTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "myPlayerTransform");
			NativeFieldInfoPtr_targetPlayerTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "targetPlayerTransform");
			NativeFieldInfoPtr_targetPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "targetPosition");
			NativeFieldInfoPtr_tweenSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "tweenSpeed");
			NativeFieldInfoPtr_delayToStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "delayToStart");
			NativeFieldInfoPtr_delayTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "delayTimeCounter");
			NativeFieldInfoPtr_fadeInLerp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "fadeInLerp");
			NativeFieldInfoPtr_curveLerp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "curveLerp");
			NativeFieldInfoPtr_tradeVisualizationEndAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr, "tradeVisualizationEndAnimator");
		}

		public TradeVisualizationWrapper(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public TradeVisualizationWrapper()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TradeVisualizationWrapper>.NativeClassPtr))
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_myGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly System.IntPtr NativeFieldInfoPtr_myIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_isActive;

	private static readonly System.IntPtr NativeFieldInfoPtr_player1Wrapper1GameObjects;

	private static readonly System.IntPtr NativeFieldInfoPtr_player2Wrapper1GameObjects;

	private static readonly System.IntPtr NativeFieldInfoPtr_player1TradeVisualizationEndAnimator;

	private static readonly System.IntPtr NativeFieldInfoPtr_player2TradeVisualizationEndAnimator;

	private static readonly System.IntPtr NativeFieldInfoPtr_player1Wrappers;

	private static readonly System.IntPtr NativeFieldInfoPtr_player2Wrappers;

	private static readonly System.IntPtr NativeFieldInfoPtr_player1GameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_player2GameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_blockSpriteOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_wrapperStartOffsetFromPlayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_wrapperEndOffsetFromPlayer;

	private static readonly System.IntPtr NativeFieldInfoPtr_wrapperOffsetFromOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_startPointRandomX;

	private static readonly System.IntPtr NativeFieldInfoPtr_startPointRandomY;

	private static readonly System.IntPtr NativeFieldInfoPtr_tweenStartSpeed;

	private static readonly System.IntPtr NativeFieldInfoPtr_tweenEndSpeed;

	private static readonly System.IntPtr NativeFieldInfoPtr_tweenSpeedChange;

	private static readonly System.IntPtr NativeFieldInfoPtr_distanceHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_deactivateWrapperWhenSqrMagnitudeIs;

	private static readonly System.IntPtr NativeFieldInfoPtr_minDelayToStart;

	private static readonly System.IntPtr NativeFieldInfoPtr_maxDelayToStart;

	private static readonly System.IntPtr NativeFieldInfoPtr_fadeInSpeed;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_curveLerpFactor;

	private static readonly System.IntPtr NativeFieldInfoPtr_curveMiddlePointNormal;

	private static readonly System.IntPtr NativeFieldInfoPtr_curveDistanceFactorNormal;

	private static readonly System.IntPtr NativeFieldInfoPtr_curveMiddlePointNear;

	private static readonly System.IntPtr NativeFieldInfoPtr_curveDistanceFactorNear;

	private static readonly System.IntPtr NativeFieldInfoPtr_shouldDeactivate;

	private static readonly System.IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateHelper_Private_Void_byref_TradeVisualizationWrapper_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FillWrapperData_Private_Void_Il2CppReferenceArray_1_GameObject_Il2CppReferenceArray_1_TradeVisualizationWrapper_Il2CppReferenceArray_1_TradeVisualizationEndAnimator_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateTradeVisualization_Public_Void_String_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayer1Sprite_Private_Void_Int32_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayer2Sprite_Private_Void_Int32_InventoryKey_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DeactivateWrapper_Private_Void_TradeVisualizationWrapper_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetSprite_Private_Void_byref_TradeVisualizationWrapper_InventoryKey_GameObject_GameObject_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe GameObject myGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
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

	public unsafe int myIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myIndex)) = num;
		}
	}

	public unsafe bool isActive
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isActive);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isActive)) = flag;
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> player1Wrapper1GameObjects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player1Wrapper1GameObjects);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player1Wrapper1GameObjects)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> player2Wrapper1GameObjects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player2Wrapper1GameObjects);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player2Wrapper1GameObjects)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TradeVisualizationEndAnimator> player1TradeVisualizationEndAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player1TradeVisualizationEndAnimator);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TradeVisualizationEndAnimator>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player1TradeVisualizationEndAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TradeVisualizationEndAnimator> player2TradeVisualizationEndAnimator
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player2TradeVisualizationEndAnimator);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TradeVisualizationEndAnimator>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player2TradeVisualizationEndAnimator)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TradeVisualizationWrapper> player1Wrappers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player1Wrappers);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TradeVisualizationWrapper>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player1Wrappers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<TradeVisualizationWrapper> player2Wrappers
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player2Wrappers);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TradeVisualizationWrapper>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player2Wrappers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe GameObject player1GameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player1GameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player1GameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject player2GameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player2GameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_player2GameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Vector3 blockSpriteOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockSpriteOffset)) = vector;
		}
	}

	public unsafe Vector3 wrapperStartOffsetFromPlayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperStartOffsetFromPlayer);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperStartOffsetFromPlayer)) = vector;
		}
	}

	public unsafe Vector3 wrapperEndOffsetFromPlayer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperEndOffsetFromPlayer);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperEndOffsetFromPlayer)) = vector;
		}
	}

	public unsafe Vector3 wrapperOffsetFromOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperOffsetFromOffset);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperOffsetFromOffset)) = vector;
		}
	}

	public unsafe float startPointRandomX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startPointRandomX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startPointRandomX)) = num;
		}
	}

	public unsafe float startPointRandomY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startPointRandomY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startPointRandomY)) = num;
		}
	}

	public unsafe float tweenStartSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenStartSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenStartSpeed)) = num;
		}
	}

	public unsafe float tweenEndSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenEndSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenEndSpeed)) = num;
		}
	}

	public unsafe float tweenSpeedChange
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenSpeedChange);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tweenSpeedChange)) = num;
		}
	}

	public unsafe Vector3 distanceHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_distanceHelper);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_distanceHelper)) = vector;
		}
	}

	public unsafe float deactivateWrapperWhenSqrMagnitudeIs
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateWrapperWhenSqrMagnitudeIs);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deactivateWrapperWhenSqrMagnitudeIs)) = num;
		}
	}

	public unsafe float minDelayToStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minDelayToStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_minDelayToStart)) = num;
		}
	}

	public unsafe float maxDelayToStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxDelayToStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxDelayToStart)) = num;
		}
	}

	public unsafe float fadeInSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fadeInSpeed)) = num;
		}
	}

	public unsafe Color tempColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempColor)) = color;
		}
	}

	public unsafe float curveLerpFactor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveLerpFactor);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveLerpFactor)) = num;
		}
	}

	public unsafe float curveMiddlePointNormal
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveMiddlePointNormal);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveMiddlePointNormal)) = num;
		}
	}

	public unsafe float curveDistanceFactorNormal
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveDistanceFactorNormal);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveDistanceFactorNormal)) = num;
		}
	}

	public unsafe float curveMiddlePointNear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveMiddlePointNear);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveMiddlePointNear)) = num;
		}
	}

	public unsafe float curveDistanceFactorNear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveDistanceFactorNear);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveDistanceFactorNear)) = num;
		}
	}

	public unsafe bool shouldDeactivate
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldDeactivate);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_shouldDeactivate)) = flag;
		}
	}

	static TradeVisualization()
	{
		Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TradeVisualization");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr);
		NativeFieldInfoPtr_myGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "myGameObject");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_myIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "myIndex");
		NativeFieldInfoPtr_isActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "isActive");
		NativeFieldInfoPtr_player1Wrapper1GameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "player1Wrapper1GameObjects");
		NativeFieldInfoPtr_player2Wrapper1GameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "player2Wrapper1GameObjects");
		NativeFieldInfoPtr_player1TradeVisualizationEndAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "player1TradeVisualizationEndAnimator");
		NativeFieldInfoPtr_player2TradeVisualizationEndAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "player2TradeVisualizationEndAnimator");
		NativeFieldInfoPtr_player1Wrappers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "player1Wrappers");
		NativeFieldInfoPtr_player2Wrappers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "player2Wrappers");
		NativeFieldInfoPtr_player1GameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "player1GameObject");
		NativeFieldInfoPtr_player2GameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "player2GameObject");
		NativeFieldInfoPtr_blockSpriteOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "blockSpriteOffset");
		NativeFieldInfoPtr_wrapperStartOffsetFromPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "wrapperStartOffsetFromPlayer");
		NativeFieldInfoPtr_wrapperEndOffsetFromPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "wrapperEndOffsetFromPlayer");
		NativeFieldInfoPtr_wrapperOffsetFromOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "wrapperOffsetFromOffset");
		NativeFieldInfoPtr_startPointRandomX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "startPointRandomX");
		NativeFieldInfoPtr_startPointRandomY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "startPointRandomY");
		NativeFieldInfoPtr_tweenStartSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "tweenStartSpeed");
		NativeFieldInfoPtr_tweenEndSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "tweenEndSpeed");
		NativeFieldInfoPtr_tweenSpeedChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "tweenSpeedChange");
		NativeFieldInfoPtr_distanceHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "distanceHelper");
		NativeFieldInfoPtr_deactivateWrapperWhenSqrMagnitudeIs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "deactivateWrapperWhenSqrMagnitudeIs");
		NativeFieldInfoPtr_minDelayToStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "minDelayToStart");
		NativeFieldInfoPtr_maxDelayToStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "maxDelayToStart");
		NativeFieldInfoPtr_fadeInSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "fadeInSpeed");
		NativeFieldInfoPtr_tempColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "tempColor");
		NativeFieldInfoPtr_curveLerpFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "curveLerpFactor");
		NativeFieldInfoPtr_curveMiddlePointNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "curveMiddlePointNormal");
		NativeFieldInfoPtr_curveDistanceFactorNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "curveDistanceFactorNormal");
		NativeFieldInfoPtr_curveMiddlePointNear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "curveMiddlePointNear");
		NativeFieldInfoPtr_curveDistanceFactorNear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "curveDistanceFactorNear");
		NativeFieldInfoPtr_shouldDeactivate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, "shouldDeactivate");
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674469);
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674470);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674471);
		NativeMethodInfoPtr_UpdateHelper_Private_Void_byref_TradeVisualizationWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674472);
		NativeMethodInfoPtr_FillWrapperData_Private_Void_Il2CppReferenceArray_1_GameObject_Il2CppReferenceArray_1_TradeVisualizationWrapper_Il2CppReferenceArray_1_TradeVisualizationEndAnimator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674473);
		NativeMethodInfoPtr_ActivateTradeVisualization_Public_Void_String_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674474);
		NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674475);
		NativeMethodInfoPtr_SetPlayer1Sprite_Private_Void_Int32_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674476);
		NativeMethodInfoPtr_SetPlayer2Sprite_Private_Void_Int32_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674477);
		NativeMethodInfoPtr_DeactivateWrapper_Private_Void_TradeVisualizationWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674478);
		NativeMethodInfoPtr_SetSprite_Private_Void_byref_TradeVisualizationWrapper_InventoryKey_GameObject_GameObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674479);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr, 100674480);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 153385, XrefRangeEnd = 153386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 153394, RefRangeEnd = 153396, XrefRangeStart = 153386, XrefRangeEnd = 153394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 153396, XrefRangeEnd = 153420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 153462, RefRangeEnd = 153464, XrefRangeStart = 153420, XrefRangeEnd = 153462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateHelper(ref TradeVisualizationWrapper wrapperData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)wrapperData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateHelper_Private_Void_byref_TradeVisualizationWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 153556, RefRangeEnd = 153558, XrefRangeStart = 153464, XrefRangeEnd = 153556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FillWrapperData(Il2CppReferenceArray<GameObject> wrapperArray, Il2CppReferenceArray<TradeVisualizationWrapper> wrapperData, Il2CppReferenceArray<TradeVisualizationEndAnimator> tradeVisualizationEndAnimators)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wrapperArray);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wrapperData);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tradeVisualizationEndAnimators);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FillWrapperData_Private_Void_Il2CppReferenceArray_1_GameObject_Il2CppReferenceArray_1_TradeVisualizationWrapper_Il2CppReferenceArray_1_TradeVisualizationEndAnimator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 153601, RefRangeEnd = 153602, XrefRangeStart = 153558, XrefRangeEnd = 153601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateTradeVisualization(string player1ID, string player2ID, Il2CppStructArray<PlayerData.InventoryKey> player1Items, Il2CppStructArray<PlayerData.InventoryKey> player2Items)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(player1ID);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(player2ID);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)player1Items);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)player2Items);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateTradeVisualization_Public_Void_String_String_Il2CppStructArray_1_InventoryKey_Il2CppStructArray_1_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 153614, RefRangeEnd = 153615, XrefRangeStart = 153602, XrefRangeEnd = 153614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Reset()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 153616, RefRangeEnd = 153617, XrefRangeStart = 153615, XrefRangeEnd = 153616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayer1Sprite(int index, PlayerData.InventoryKey inventoryKey)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &inventoryKey;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayer1Sprite_Private_Void_Int32_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 153618, RefRangeEnd = 153619, XrefRangeStart = 153617, XrefRangeEnd = 153618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayer2Sprite(int index, PlayerData.InventoryKey inventoryKey)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&index);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &inventoryKey;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayer2Sprite_Private_Void_Int32_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 153619, XrefRangeEnd = 153621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateWrapper(TradeVisualizationWrapper wrapperData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)wrapperData));
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateWrapper_Private_Void_TradeVisualizationWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 153753, RefRangeEnd = 153755, XrefRangeStart = 153621, XrefRangeEnd = 153753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSprite(ref TradeVisualizationWrapper wrapperData, PlayerData.InventoryKey inventoryKey, GameObject myPlayerGameObject, GameObject targetPlayerGameObject, int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)wrapperData);
		*(PlayerData.InventoryKey**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &inventoryKey;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)myPlayerGameObject);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetPlayerGameObject);
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetSprite_Private_Void_byref_TradeVisualizationWrapper_InventoryKey_GameObject_GameObject_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 153755, XrefRangeEnd = 153758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TradeVisualization()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TradeVisualization>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TradeVisualization(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
