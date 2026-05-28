using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Prime31;

public class CharacterController2D : MonoBehaviour
{
	[StructLayout(LayoutKind.Explicit)]
	public struct CharacterRaycastOrigins
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_topLeft;

		private static readonly System.IntPtr NativeFieldInfoPtr_bottomRight;

		private static readonly System.IntPtr NativeFieldInfoPtr_bottomLeft;

		[FieldOffset(0)]
		public Vector3 topLeft;

		[FieldOffset(12)]
		public Vector3 bottomRight;

		[FieldOffset(24)]
		public Vector3 bottomLeft;

		static CharacterRaycastOrigins()
		{
			Il2CppClassPointerStore<CharacterRaycastOrigins>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "CharacterRaycastOrigins");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CharacterRaycastOrigins>.NativeClassPtr);
			NativeFieldInfoPtr_topLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterRaycastOrigins>.NativeClassPtr, "topLeft");
			NativeFieldInfoPtr_bottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterRaycastOrigins>.NativeClassPtr, "bottomRight");
			NativeFieldInfoPtr_bottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterRaycastOrigins>.NativeClassPtr, "bottomLeft");
		}

		public unsafe Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CharacterRaycastOrigins>.NativeClassPtr, (System.IntPtr)(nint)Unsafe.AsPointer(ref this)));
		}
	}

	public class CharacterCollisionState2D : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_right;

		private static readonly System.IntPtr NativeFieldInfoPtr_left;

		private static readonly System.IntPtr NativeFieldInfoPtr_above;

		private static readonly System.IntPtr NativeFieldInfoPtr_below;

		private static readonly System.IntPtr NativeFieldInfoPtr_becameGroundedThisFrame;

		private static readonly System.IntPtr NativeFieldInfoPtr_wasGroundedLastFrame;

		private static readonly System.IntPtr NativeFieldInfoPtr_movingDownSlope;

		private static readonly System.IntPtr NativeFieldInfoPtr_slopeAngle;

		private static readonly System.IntPtr NativeMethodInfoPtr_reset_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe bool right
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_right);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_right)) = flag;
			}
		}

		public unsafe bool left
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_left);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_left)) = flag;
			}
		}

		public unsafe bool above
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_above);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_above)) = flag;
			}
		}

		public unsafe bool below
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_below);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_below)) = flag;
			}
		}

		public unsafe bool becameGroundedThisFrame
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_becameGroundedThisFrame);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_becameGroundedThisFrame)) = flag;
			}
		}

		public unsafe bool wasGroundedLastFrame
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wasGroundedLastFrame);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wasGroundedLastFrame)) = flag;
			}
		}

		public unsafe bool movingDownSlope
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_movingDownSlope);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_movingDownSlope)) = flag;
			}
		}

		public unsafe float slopeAngle
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slopeAngle);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slopeAngle)) = num;
			}
		}

		static CharacterCollisionState2D()
		{
			Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "CharacterCollisionState2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr);
			NativeFieldInfoPtr_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, "right");
			NativeFieldInfoPtr_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, "left");
			NativeFieldInfoPtr_above = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, "above");
			NativeFieldInfoPtr_below = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, "below");
			NativeFieldInfoPtr_becameGroundedThisFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, "becameGroundedThisFrame");
			NativeFieldInfoPtr_wasGroundedLastFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, "wasGroundedLastFrame");
			NativeFieldInfoPtr_movingDownSlope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, "movingDownSlope");
			NativeFieldInfoPtr_slopeAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, "slopeAngle");
			NativeMethodInfoPtr_reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, 100693877);
			NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, 100693878);
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr, 100693879);
		}

		[CallerCount(0)]
		public unsafe void reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559895, XrefRangeEnd = 559934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CharacterCollisionState2D()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CharacterCollisionState2D>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public CharacterCollisionState2D(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_onControllerCollidedEvent;

	private static readonly System.IntPtr NativeFieldInfoPtr_onTriggerEnterEvent;

	private static readonly System.IntPtr NativeFieldInfoPtr_onTriggerStayEvent;

	private static readonly System.IntPtr NativeFieldInfoPtr_onTriggerExitEvent;

	private static readonly System.IntPtr NativeFieldInfoPtr_ignoreOneWayPlatformsThisFrame;

	private static readonly System.IntPtr NativeFieldInfoPtr__skinWidth;

	private static readonly System.IntPtr NativeFieldInfoPtr_platformMask;

	private static readonly System.IntPtr NativeFieldInfoPtr_triggerMask;

	private static readonly System.IntPtr NativeFieldInfoPtr_oneWayPlatformMask;

	private static readonly System.IntPtr NativeFieldInfoPtr_slopeLimit;

	private static readonly System.IntPtr NativeFieldInfoPtr_jumpingThreshold;

	private static readonly System.IntPtr NativeFieldInfoPtr_slopeSpeedMultiplier;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalHorizontalRays;

	private static readonly System.IntPtr NativeFieldInfoPtr_totalVerticalRays;

	private static readonly System.IntPtr NativeFieldInfoPtr__slopeLimitTangent;

	private static readonly System.IntPtr NativeFieldInfoPtr_myTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_boxCollider;

	private static readonly System.IntPtr NativeFieldInfoPtr_rigidBody2D;

	private static readonly System.IntPtr NativeFieldInfoPtr_collisionState;

	private static readonly System.IntPtr NativeFieldInfoPtr_velocity;

	private static readonly System.IntPtr NativeFieldInfoPtr_kSkinWidthFloatFudgeFactor;

	private static readonly System.IntPtr NativeFieldInfoPtr__raycastOrigins;

	private static readonly System.IntPtr NativeFieldInfoPtr__raycastHit;

	private static readonly System.IntPtr NativeFieldInfoPtr__raycastHitsThisFrame;

	private static readonly System.IntPtr NativeFieldInfoPtr__verticalDistanceBetweenRays;

	private static readonly System.IntPtr NativeFieldInfoPtr__horizontalDistanceBetweenRays;

	private static readonly System.IntPtr NativeFieldInfoPtr__isGoingUpSlope;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempDeltaMovement;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempModifiedBounds;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempIsGoingRight;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempRayDistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempRayDirection;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempInitialRayOrigin;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempRay;

	private static readonly System.IntPtr NativeFieldInfoPtr_dodgeCornerMovement;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempIsGoingUp;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempMask;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempDidFirstRayHit;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempDidLastRayHit;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempDoCornerRayCheck;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempInsideCorrection;

	private static readonly System.IntPtr NativeMethodInfoPtr_add_onControllerCollidedEvent_Public_add_Void_Action_1_RaycastHit2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_remove_onControllerCollidedEvent_Public_rem_Void_Action_1_RaycastHit2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_add_onTriggerEnterEvent_Public_add_Void_Action_1_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_remove_onTriggerEnterEvent_Public_rem_Void_Action_1_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_add_onTriggerStayEvent_Public_add_Void_Action_1_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_remove_onTriggerStayEvent_Public_rem_Void_Action_1_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_add_onTriggerExitEvent_Public_add_Void_Action_1_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_remove_onTriggerExitEvent_Public_rem_Void_Action_1_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_skinWidth_Public_get_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_set_skinWidth_Public_set_Void_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_isGrounded_Public_get_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_isHeaded_Public_get_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_isRighted_Public_get_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_get_isLefted_Public_get_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnTriggerEnter2D_Public_Void_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnTriggerStay2D_Public_Void_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnTriggerExit2D_Public_Void_Collider2D_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_move_Public_Void_Vector3_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_warpToGrounded_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_recalculateDistanceBetweenRays_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_primeRaycastOrigins_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_moveHorizontally_Private_Void_byref_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_handleHorizontalSlope_Private_Boolean_byref_Vector3_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_moveVertically_Private_Void_byref_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_handleVerticalSlope_Private_Void_byref_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe Il2CppSystem.Action<RaycastHit2D> onControllerCollidedEvent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onControllerCollidedEvent);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<RaycastHit2D>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onControllerCollidedEvent)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
		}
	}

	public unsafe Il2CppSystem.Action<Collider2D> onTriggerEnterEvent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onTriggerEnterEvent);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<Collider2D>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onTriggerEnterEvent)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
		}
	}

	public unsafe Il2CppSystem.Action<Collider2D> onTriggerStayEvent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onTriggerStayEvent);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<Collider2D>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onTriggerStayEvent)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
		}
	}

	public unsafe Il2CppSystem.Action<Collider2D> onTriggerExitEvent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onTriggerExitEvent);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<Collider2D>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_onTriggerExitEvent)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
		}
	}

	public unsafe bool ignoreOneWayPlatformsThisFrame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ignoreOneWayPlatformsThisFrame);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ignoreOneWayPlatformsThisFrame)) = flag;
		}
	}

	public unsafe float _skinWidth
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__skinWidth);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__skinWidth)) = num;
		}
	}

	public unsafe LayerMask platformMask
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_platformMask);
			return *(LayerMask*)num;
		}
		set
		{
			*(LayerMask*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_platformMask)) = layerMask;
		}
	}

	public unsafe LayerMask triggerMask
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_triggerMask);
			return *(LayerMask*)num;
		}
		set
		{
			*(LayerMask*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_triggerMask)) = layerMask;
		}
	}

	public unsafe LayerMask oneWayPlatformMask
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_oneWayPlatformMask);
			return *(LayerMask*)num;
		}
		set
		{
			*(LayerMask*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_oneWayPlatformMask)) = layerMask;
		}
	}

	public unsafe float slopeLimit
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slopeLimit);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slopeLimit)) = num;
		}
	}

	public unsafe float jumpingThreshold
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jumpingThreshold);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_jumpingThreshold)) = num;
		}
	}

	public unsafe AnimationCurve slopeSpeedMultiplier
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slopeSpeedMultiplier);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slopeSpeedMultiplier)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)animationCurve));
		}
	}

	public unsafe int totalHorizontalRays
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalHorizontalRays);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalHorizontalRays)) = num;
		}
	}

	public unsafe int totalVerticalRays
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalVerticalRays);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_totalVerticalRays)) = num;
		}
	}

	public unsafe float _slopeLimitTangent
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__slopeLimitTangent);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__slopeLimitTangent)) = num;
		}
	}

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

	public unsafe BoxCollider2D boxCollider
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boxCollider);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BoxCollider2D>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boxCollider)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)boxCollider2D));
		}
	}

	public unsafe Rigidbody2D rigidBody2D
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rigidBody2D);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Rigidbody2D>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rigidBody2D)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rigidbody2D));
		}
	}

	public unsafe CharacterCollisionState2D collisionState
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collisionState);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CharacterCollisionState2D>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collisionState)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)characterCollisionState2D));
		}
	}

	public unsafe Vector3 velocity
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocity);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocity)) = vector;
		}
	}

	public unsafe static float kSkinWidthFloatFudgeFactor
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_kSkinWidthFloatFudgeFactor, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_kSkinWidthFloatFudgeFactor, (void*)(&num));
		}
	}

	public unsafe CharacterRaycastOrigins _raycastOrigins
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__raycastOrigins);
			return *(CharacterRaycastOrigins*)num;
		}
		set
		{
			*(CharacterRaycastOrigins*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__raycastOrigins)) = characterRaycastOrigins;
		}
	}

	public unsafe RaycastHit2D _raycastHit
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__raycastHit);
			return *(RaycastHit2D*)num;
		}
		set
		{
			*(RaycastHit2D*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__raycastHit)) = raycastHit2D;
		}
	}

	public unsafe List<RaycastHit2D> _raycastHitsThisFrame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__raycastHitsThisFrame);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<RaycastHit2D>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__raycastHitsThisFrame)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe float _verticalDistanceBetweenRays
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__verticalDistanceBetweenRays);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__verticalDistanceBetweenRays)) = num;
		}
	}

	public unsafe float _horizontalDistanceBetweenRays
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__horizontalDistanceBetweenRays);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__horizontalDistanceBetweenRays)) = num;
		}
	}

	public unsafe bool _isGoingUpSlope
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__isGoingUpSlope);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr__isGoingUpSlope)) = flag;
		}
	}

	public unsafe Vector3 tempDeltaMovement
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempDeltaMovement);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempDeltaMovement)) = vector;
		}
	}

	public unsafe Bounds tempModifiedBounds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempModifiedBounds);
			return *(Bounds*)num;
		}
		set
		{
			*(Bounds*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempModifiedBounds)) = bounds;
		}
	}

	public unsafe bool tempIsGoingRight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempIsGoingRight);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempIsGoingRight)) = flag;
		}
	}

	public unsafe float tempRayDistance
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempRayDistance);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempRayDistance)) = num;
		}
	}

	public unsafe Vector2 tempRayDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempRayDirection);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempRayDirection)) = vector;
		}
	}

	public unsafe Vector3 tempInitialRayOrigin
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempInitialRayOrigin);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempInitialRayOrigin)) = vector;
		}
	}

	public unsafe Vector2 tempRay
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempRay);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempRay)) = vector;
		}
	}

	public unsafe Vector3 dodgeCornerMovement
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dodgeCornerMovement);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dodgeCornerMovement)) = vector;
		}
	}

	public unsafe bool tempIsGoingUp
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempIsGoingUp);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempIsGoingUp)) = flag;
		}
	}

	public unsafe LayerMask tempMask
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempMask);
			return *(LayerMask*)num;
		}
		set
		{
			*(LayerMask*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempMask)) = layerMask;
		}
	}

	public unsafe bool tempDidFirstRayHit
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempDidFirstRayHit);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempDidFirstRayHit)) = flag;
		}
	}

	public unsafe bool tempDidLastRayHit
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempDidLastRayHit);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempDidLastRayHit)) = flag;
		}
	}

	public unsafe int tempIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempIndex)) = num;
		}
	}

	public unsafe bool tempDoCornerRayCheck
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempDoCornerRayCheck);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempDoCornerRayCheck)) = flag;
		}
	}

	public unsafe float tempInsideCorrection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempInsideCorrection);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempInsideCorrection)) = num;
		}
	}

	public unsafe float skinWidth
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_skinWidth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559974, XrefRangeEnd = 559975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&value);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_set_skinWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	public unsafe bool isGrounded
	{
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 559975, RefRangeEnd = 560004, XrefRangeStart = 559975, XrefRangeEnd = 559975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_isGrounded_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	public unsafe bool isHeaded
	{
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 560004, RefRangeEnd = 560007, XrefRangeStart = 560004, XrefRangeEnd = 560004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_isHeaded_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	public unsafe bool isRighted
	{
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 560007, RefRangeEnd = 560011, XrefRangeStart = 560007, XrefRangeEnd = 560007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_isRighted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	public unsafe bool isLefted
	{
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 560011, RefRangeEnd = 560015, XrefRangeStart = 560011, XrefRangeEnd = 560011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_get_isLefted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	static CharacterController2D()
	{
		Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "Prime31", "CharacterController2D");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr);
		NativeFieldInfoPtr_onControllerCollidedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "onControllerCollidedEvent");
		NativeFieldInfoPtr_onTriggerEnterEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "onTriggerEnterEvent");
		NativeFieldInfoPtr_onTriggerStayEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "onTriggerStayEvent");
		NativeFieldInfoPtr_onTriggerExitEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "onTriggerExitEvent");
		NativeFieldInfoPtr_ignoreOneWayPlatformsThisFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "ignoreOneWayPlatformsThisFrame");
		NativeFieldInfoPtr__skinWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "_skinWidth");
		NativeFieldInfoPtr_platformMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "platformMask");
		NativeFieldInfoPtr_triggerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "triggerMask");
		NativeFieldInfoPtr_oneWayPlatformMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "oneWayPlatformMask");
		NativeFieldInfoPtr_slopeLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "slopeLimit");
		NativeFieldInfoPtr_jumpingThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "jumpingThreshold");
		NativeFieldInfoPtr_slopeSpeedMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "slopeSpeedMultiplier");
		NativeFieldInfoPtr_totalHorizontalRays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "totalHorizontalRays");
		NativeFieldInfoPtr_totalVerticalRays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "totalVerticalRays");
		NativeFieldInfoPtr__slopeLimitTangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "_slopeLimitTangent");
		NativeFieldInfoPtr_myTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "myTransform");
		NativeFieldInfoPtr_boxCollider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "boxCollider");
		NativeFieldInfoPtr_rigidBody2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "rigidBody2D");
		NativeFieldInfoPtr_collisionState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "collisionState");
		NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "velocity");
		NativeFieldInfoPtr_kSkinWidthFloatFudgeFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "kSkinWidthFloatFudgeFactor");
		NativeFieldInfoPtr__raycastOrigins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "_raycastOrigins");
		NativeFieldInfoPtr__raycastHit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "_raycastHit");
		NativeFieldInfoPtr__raycastHitsThisFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "_raycastHitsThisFrame");
		NativeFieldInfoPtr__verticalDistanceBetweenRays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "_verticalDistanceBetweenRays");
		NativeFieldInfoPtr__horizontalDistanceBetweenRays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "_horizontalDistanceBetweenRays");
		NativeFieldInfoPtr__isGoingUpSlope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "_isGoingUpSlope");
		NativeFieldInfoPtr_tempDeltaMovement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempDeltaMovement");
		NativeFieldInfoPtr_tempModifiedBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempModifiedBounds");
		NativeFieldInfoPtr_tempIsGoingRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempIsGoingRight");
		NativeFieldInfoPtr_tempRayDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempRayDistance");
		NativeFieldInfoPtr_tempRayDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempRayDirection");
		NativeFieldInfoPtr_tempInitialRayOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempInitialRayOrigin");
		NativeFieldInfoPtr_tempRay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempRay");
		NativeFieldInfoPtr_dodgeCornerMovement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "dodgeCornerMovement");
		NativeFieldInfoPtr_tempIsGoingUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempIsGoingUp");
		NativeFieldInfoPtr_tempMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempMask");
		NativeFieldInfoPtr_tempDidFirstRayHit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempDidFirstRayHit");
		NativeFieldInfoPtr_tempDidLastRayHit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempDidLastRayHit");
		NativeFieldInfoPtr_tempIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempIndex");
		NativeFieldInfoPtr_tempDoCornerRayCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempDoCornerRayCheck");
		NativeFieldInfoPtr_tempInsideCorrection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, "tempInsideCorrection");
		NativeMethodInfoPtr_add_onControllerCollidedEvent_Public_add_Void_Action_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693850);
		NativeMethodInfoPtr_remove_onControllerCollidedEvent_Public_rem_Void_Action_1_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693851);
		NativeMethodInfoPtr_add_onTriggerEnterEvent_Public_add_Void_Action_1_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693852);
		NativeMethodInfoPtr_remove_onTriggerEnterEvent_Public_rem_Void_Action_1_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693853);
		NativeMethodInfoPtr_add_onTriggerStayEvent_Public_add_Void_Action_1_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693854);
		NativeMethodInfoPtr_remove_onTriggerStayEvent_Public_rem_Void_Action_1_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693855);
		NativeMethodInfoPtr_add_onTriggerExitEvent_Public_add_Void_Action_1_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693856);
		NativeMethodInfoPtr_remove_onTriggerExitEvent_Public_rem_Void_Action_1_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693857);
		NativeMethodInfoPtr_get_skinWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693858);
		NativeMethodInfoPtr_set_skinWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693859);
		NativeMethodInfoPtr_get_isGrounded_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693860);
		NativeMethodInfoPtr_get_isHeaded_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693861);
		NativeMethodInfoPtr_get_isRighted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693862);
		NativeMethodInfoPtr_get_isLefted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693863);
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693864);
		NativeMethodInfoPtr_OnTriggerEnter2D_Public_Void_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693865);
		NativeMethodInfoPtr_OnTriggerStay2D_Public_Void_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693866);
		NativeMethodInfoPtr_OnTriggerExit2D_Public_Void_Collider2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693867);
		NativeMethodInfoPtr_move_Public_Void_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693868);
		NativeMethodInfoPtr_warpToGrounded_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693869);
		NativeMethodInfoPtr_recalculateDistanceBetweenRays_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693870);
		NativeMethodInfoPtr_primeRaycastOrigins_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693871);
		NativeMethodInfoPtr_moveHorizontally_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693872);
		NativeMethodInfoPtr_handleHorizontalSlope_Private_Boolean_byref_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693873);
		NativeMethodInfoPtr_moveVertically_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693874);
		NativeMethodInfoPtr_handleVerticalSlope_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693875);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr, 100693876);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559934, XrefRangeEnd = 559939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_onControllerCollidedEvent(Il2CppSystem.Action<RaycastHit2D> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_add_onControllerCollidedEvent_Public_add_Void_Action_1_RaycastHit2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559939, XrefRangeEnd = 559944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_onControllerCollidedEvent(Il2CppSystem.Action<RaycastHit2D> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_remove_onControllerCollidedEvent_Public_rem_Void_Action_1_RaycastHit2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559944, XrefRangeEnd = 559949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_onTriggerEnterEvent(Il2CppSystem.Action<Collider2D> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_add_onTriggerEnterEvent_Public_add_Void_Action_1_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559949, XrefRangeEnd = 559954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_onTriggerEnterEvent(Il2CppSystem.Action<Collider2D> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_remove_onTriggerEnterEvent_Public_rem_Void_Action_1_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559954, XrefRangeEnd = 559959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_onTriggerStayEvent(Il2CppSystem.Action<Collider2D> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_add_onTriggerStayEvent_Public_add_Void_Action_1_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559959, XrefRangeEnd = 559964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_onTriggerStayEvent(Il2CppSystem.Action<Collider2D> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_remove_onTriggerStayEvent_Public_rem_Void_Action_1_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559964, XrefRangeEnd = 559969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_onTriggerExitEvent(Il2CppSystem.Action<Collider2D> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_add_onTriggerExitEvent_Public_add_Void_Action_1_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559969, XrefRangeEnd = 559974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_onTriggerExitEvent(Il2CppSystem.Action<Collider2D> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_remove_onTriggerExitEvent_Public_rem_Void_Action_1_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560015, XrefRangeEnd = 560031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void OnTriggerEnter2D(Collider2D col)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)col);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnTriggerEnter2D_Public_Void_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void OnTriggerStay2D(Collider2D col)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)col);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnTriggerStay2D_Public_Void_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void OnTriggerExit2D(Collider2D col)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)col);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnTriggerExit2D_Public_Void_Collider2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 560070, RefRangeEnd = 560074, XrefRangeStart = 560031, XrefRangeEnd = 560070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void move(Vector3 deltaMovement, bool ignoreOneway = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&deltaMovement);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &ignoreOneway;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_move_Public_Void_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560074, XrefRangeEnd = 560075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void warpToGrounded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_warpToGrounded_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 560083, RefRangeEnd = 560085, XrefRangeStart = 560075, XrefRangeEnd = 560083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void recalculateDistanceBetweenRays()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_recalculateDistanceBetweenRays_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560085, XrefRangeEnd = 560088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void primeRaycastOrigins()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_primeRaycastOrigins_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 560109, RefRangeEnd = 560110, XrefRangeStart = 560088, XrefRangeEnd = 560109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void moveHorizontally(ref Vector3 deltaMovement)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)Unsafe.AsPointer(ref deltaMovement);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_moveHorizontally_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 560112, RefRangeEnd = 560113, XrefRangeStart = 560110, XrefRangeEnd = 560112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool handleHorizontalSlope(ref Vector3 deltaMovement, float angle)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)Unsafe.AsPointer(ref deltaMovement);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &angle;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_handleHorizontalSlope_Private_Boolean_byref_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 560149, RefRangeEnd = 560150, XrefRangeStart = 560113, XrefRangeEnd = 560149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void moveVertically(ref Vector3 deltaMovement)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)Unsafe.AsPointer(ref deltaMovement);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_moveVertically_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560150, XrefRangeEnd = 560162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void handleVerticalSlope(ref Vector3 deltaMovement)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)Unsafe.AsPointer(ref deltaMovement);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_handleVerticalSlope_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560162, XrefRangeEnd = 560191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CharacterController2D()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CharacterController2D>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CharacterController2D(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
