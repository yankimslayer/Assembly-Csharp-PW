using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class TutorialFingerAnimation : MonoBehaviour
{
	public enum TutorialFingerAnimationType
	{
		None,
		Click,
		Drag,
		MoveToTarget,
		TapAndHold
	}

	private static readonly IntPtr NativeFieldInfoPtr_myGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_myRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_fingerSprites;

	private static readonly IntPtr NativeFieldInfoPtr_fingerImage;

	private static readonly IntPtr NativeFieldInfoPtr_rippleImages;

	private static readonly IntPtr NativeFieldInfoPtr_targetTransform;

	private static readonly IntPtr NativeFieldInfoPtr_targetMapPoint;

	private static readonly IntPtr NativeFieldInfoPtr_dragEndPoint;

	private static readonly IntPtr NativeFieldInfoPtr_moveToTargetDirection;

	private static readonly IntPtr NativeFieldInfoPtr_moveToStartPosition;

	private static readonly IntPtr NativeFieldInfoPtr_moveToTargetLocalPosition;

	private static readonly IntPtr NativeFieldInfoPtr_moveLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_moveSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_clickTime;

	private static readonly IntPtr NativeFieldInfoPtr_clickTime2;

	private static readonly IntPtr NativeFieldInfoPtr_clickTime3;

	private static readonly IntPtr NativeFieldInfoPtr_clickTime4;

	private static readonly IntPtr NativeFieldInfoPtr_clickCurrentFrame;

	private static readonly IntPtr NativeFieldInfoPtr_clickFrameDuration;

	private static readonly IntPtr NativeFieldInfoPtr_upFrameDurationMultiplier;

	private static readonly IntPtr NativeFieldInfoPtr_rippleTime;

	private static readonly IntPtr NativeFieldInfoPtr_rippleSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_rippleStartColor;

	private static readonly IntPtr NativeFieldInfoPtr_rippleEndColor;

	private static readonly IntPtr NativeFieldInfoPtr_rippleDefaultSize;

	private static readonly IntPtr NativeFieldInfoPtr_inventoryPointerGesture;

	private static readonly IntPtr NativeFieldInfoPtr_fingerAnimationType;

	private static readonly IntPtr NativeFieldInfoPtr_nextFingerAnimationType;

	private static readonly IntPtr NativeFieldInfoPtr_isRippleActive;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_Image_Il2CppReferenceArray_1_Sprite_Il2CppReferenceArray_1_RectTransform_0;

	private static readonly IntPtr NativeMethodInfoPtr_InitRipple_Private_Void_Il2CppReferenceArray_1_RectTransform_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateUIDragAnimation_Public_Void_Transform_Vector3_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateUIClickAnimation_Public_Void_Transform_0;

	private static readonly IntPtr NativeMethodInfoPtr_MoveToUIAndActivateClickAnimation_Public_Void_Transform_TutorialFingerAnimationType_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateWorldClickAnimation_Public_Void_Vector2i_0;

	private static readonly IntPtr NativeMethodInfoPtr_MoveToWorldAndActivateClickAnimation_Public_Void_Vector2i_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateUITapAndHoldAnimation_Public_Void_Transform_0;

	private static readonly IntPtr NativeMethodInfoPtr_ResetPositionToCenter_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Deactivate_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_ActivateRippleAnimation_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_DeactivateRippleAnimation_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_AnimateRipple_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_AnimateClick_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_AnimateTapAndHold_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_AnimateDrag_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_MoveToTarget_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe GameObject myGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myGameObject);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform myRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> fingerSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fingerSprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fingerSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Image fingerImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fingerImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fingerImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Il2CppReferenceArray<Image> rippleImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleImages);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Transform targetTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Transform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)transform));
		}
	}

	public unsafe Vector2i targetMapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetMapPoint);
			return *(Vector2i*)num;
		}
		set
		{
			*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetMapPoint)) = vector2i;
		}
	}

	public unsafe Vector3 dragEndPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dragEndPoint);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_dragEndPoint)) = vector;
		}
	}

	public unsafe Vector3 moveToTargetDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveToTargetDirection);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveToTargetDirection)) = vector;
		}
	}

	public unsafe Vector3 moveToStartPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveToStartPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveToStartPosition)) = vector;
		}
	}

	public unsafe Vector3 moveToTargetLocalPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveToTargetLocalPosition);
			return *(Vector3*)num;
		}
		set
		{
			*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveToTargetLocalPosition)) = vector;
		}
	}

	public unsafe float moveLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveLerpValue)) = num;
		}
	}

	public unsafe float moveSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveSpeed)) = num;
		}
	}

	public unsafe float clickTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickTime)) = num;
		}
	}

	public unsafe float clickTime2
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickTime2);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickTime2)) = num;
		}
	}

	public unsafe float clickTime3
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickTime3);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickTime3)) = num;
		}
	}

	public unsafe float clickTime4
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickTime4);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickTime4)) = num;
		}
	}

	public unsafe int clickCurrentFrame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickCurrentFrame);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickCurrentFrame)) = num;
		}
	}

	public unsafe float clickFrameDuration
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickFrameDuration);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_clickFrameDuration)) = num;
		}
	}

	public unsafe float upFrameDurationMultiplier
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_upFrameDurationMultiplier);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_upFrameDurationMultiplier)) = num;
		}
	}

	public unsafe Il2CppStructArray<float> rippleTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleTime);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleTime)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float rippleSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleSpeed)) = num;
		}
	}

	public unsafe Il2CppStructArray<Color> rippleStartColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleStartColor);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleStartColor)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Color rippleEndColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleEndColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleEndColor)) = color;
		}
	}

	public unsafe Vector2 rippleDefaultSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleDefaultSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rippleDefaultSize)) = vector;
		}
	}

	public unsafe TapAndHoldGestureTutorial inventoryPointerGesture
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryPointerGesture);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TapAndHoldGestureTutorial>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryPointerGesture)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tapAndHoldGestureTutorial));
		}
	}

	public unsafe TutorialFingerAnimationType fingerAnimationType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fingerAnimationType);
			return *(TutorialFingerAnimationType*)num;
		}
		set
		{
			*(TutorialFingerAnimationType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fingerAnimationType)) = tutorialFingerAnimationType;
		}
	}

	public unsafe TutorialFingerAnimationType nextFingerAnimationType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextFingerAnimationType);
			return *(TutorialFingerAnimationType*)num;
		}
		set
		{
			*(TutorialFingerAnimationType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nextFingerAnimationType)) = tutorialFingerAnimationType;
		}
	}

	public unsafe bool isRippleActive
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isRippleActive);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isRippleActive)) = flag;
		}
	}

	static TutorialFingerAnimation()
	{
		Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TutorialFingerAnimation");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr);
		NativeFieldInfoPtr_myGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "myGameObject");
		NativeFieldInfoPtr_myRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "myRectTransform");
		NativeFieldInfoPtr_fingerSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "fingerSprites");
		NativeFieldInfoPtr_fingerImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "fingerImage");
		NativeFieldInfoPtr_rippleImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "rippleImages");
		NativeFieldInfoPtr_targetTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "targetTransform");
		NativeFieldInfoPtr_targetMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "targetMapPoint");
		NativeFieldInfoPtr_dragEndPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "dragEndPoint");
		NativeFieldInfoPtr_moveToTargetDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "moveToTargetDirection");
		NativeFieldInfoPtr_moveToStartPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "moveToStartPosition");
		NativeFieldInfoPtr_moveToTargetLocalPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "moveToTargetLocalPosition");
		NativeFieldInfoPtr_moveLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "moveLerpValue");
		NativeFieldInfoPtr_moveSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "moveSpeed");
		NativeFieldInfoPtr_clickTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "clickTime");
		NativeFieldInfoPtr_clickTime2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "clickTime2");
		NativeFieldInfoPtr_clickTime3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "clickTime3");
		NativeFieldInfoPtr_clickTime4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "clickTime4");
		NativeFieldInfoPtr_clickCurrentFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "clickCurrentFrame");
		NativeFieldInfoPtr_clickFrameDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "clickFrameDuration");
		NativeFieldInfoPtr_upFrameDurationMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "upFrameDurationMultiplier");
		NativeFieldInfoPtr_rippleTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "rippleTime");
		NativeFieldInfoPtr_rippleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "rippleSpeed");
		NativeFieldInfoPtr_rippleStartColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "rippleStartColor");
		NativeFieldInfoPtr_rippleEndColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "rippleEndColor");
		NativeFieldInfoPtr_rippleDefaultSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "rippleDefaultSize");
		NativeFieldInfoPtr_inventoryPointerGesture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "inventoryPointerGesture");
		NativeFieldInfoPtr_fingerAnimationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "fingerAnimationType");
		NativeFieldInfoPtr_nextFingerAnimationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "nextFingerAnimationType");
		NativeFieldInfoPtr_isRippleActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, "isRippleActive");
		NativeMethodInfoPtr_Init_Public_Void_Image_Il2CppReferenceArray_1_Sprite_Il2CppReferenceArray_1_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665717);
		NativeMethodInfoPtr_InitRipple_Private_Void_Il2CppReferenceArray_1_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665718);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665719);
		NativeMethodInfoPtr_ActivateUIDragAnimation_Public_Void_Transform_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665720);
		NativeMethodInfoPtr_ActivateUIClickAnimation_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665721);
		NativeMethodInfoPtr_MoveToUIAndActivateClickAnimation_Public_Void_Transform_TutorialFingerAnimationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665722);
		NativeMethodInfoPtr_ActivateWorldClickAnimation_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665723);
		NativeMethodInfoPtr_MoveToWorldAndActivateClickAnimation_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665724);
		NativeMethodInfoPtr_ActivateUITapAndHoldAnimation_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665725);
		NativeMethodInfoPtr_ResetPositionToCenter_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665726);
		NativeMethodInfoPtr_Deactivate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665727);
		NativeMethodInfoPtr_ActivateRippleAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665728);
		NativeMethodInfoPtr_DeactivateRippleAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665729);
		NativeMethodInfoPtr_AnimateRipple_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665730);
		NativeMethodInfoPtr_AnimateClick_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665731);
		NativeMethodInfoPtr_AnimateTapAndHold_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665732);
		NativeMethodInfoPtr_AnimateDrag_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665733);
		NativeMethodInfoPtr_MoveToTarget_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665734);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr, 100665735);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 28189, RefRangeEnd = 28190, XrefRangeStart = 28176, XrefRangeEnd = 28189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init(Image fingerImage, Il2CppReferenceArray<Sprite> fingerSprites, Il2CppReferenceArray<RectTransform> rippleRectTransforms)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)fingerImage);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)fingerSprites);
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rippleRectTransforms);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Void_Image_Il2CppReferenceArray_1_Sprite_Il2CppReferenceArray_1_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 28253, RefRangeEnd = 28254, XrefRangeStart = 28190, XrefRangeEnd = 28253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitRipple(Il2CppReferenceArray<RectTransform> rippleRectTransforms)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rippleRectTransforms);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_InitRipple_Private_Void_Il2CppReferenceArray_1_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28254, XrefRangeEnd = 28263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28263, XrefRangeEnd = 28272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateUIDragAnimation(Transform targetTransform, Vector3 animationEndPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetTransform);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &animationEndPoint;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateUIDragAnimation_Public_Void_Transform_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 28281, RefRangeEnd = 28282, XrefRangeStart = 28272, XrefRangeEnd = 28281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateUIClickAnimation(Transform targetTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetTransform);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateUIClickAnimation_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28282, XrefRangeEnd = 28288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MoveToUIAndActivateClickAnimation(Transform targetTransform, TutorialFingerAnimationType nextFingerAnimationType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetTransform);
		*(TutorialFingerAnimationType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &nextFingerAnimationType;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveToUIAndActivateClickAnimation_Public_Void_Transform_TutorialFingerAnimationType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 28308, RefRangeEnd = 28310, XrefRangeStart = 28288, XrefRangeEnd = 28308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateWorldClickAnimation(Vector2i targetMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&targetMapPoint);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateWorldClickAnimation_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28310, XrefRangeEnd = 28316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MoveToWorldAndActivateClickAnimation(Vector2i targetMapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&targetMapPoint);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveToWorldAndActivateClickAnimation_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 28325, RefRangeEnd = 28326, XrefRangeStart = 28316, XrefRangeEnd = 28325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateUITapAndHoldAnimation(Transform targetTransform)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetTransform);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateUITapAndHoldAnimation_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 28331, RefRangeEnd = 28335, XrefRangeStart = 28326, XrefRangeEnd = 28331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetPositionToCenter()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetPositionToCenter_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 28338, RefRangeEnd = 28339, XrefRangeStart = 28335, XrefRangeEnd = 28338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Deactivate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Deactivate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 28359, RefRangeEnd = 28361, XrefRangeStart = 28339, XrefRangeEnd = 28359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateRippleAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateRippleAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 28375, RefRangeEnd = 28378, XrefRangeStart = 28361, XrefRangeEnd = 28375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateRippleAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateRippleAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 28392, RefRangeEnd = 28393, XrefRangeStart = 28378, XrefRangeEnd = 28392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AnimateRipple()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AnimateRipple_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28393, XrefRangeEnd = 28397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AnimateClick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AnimateClick_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 28408, RefRangeEnd = 28409, XrefRangeStart = 28397, XrefRangeEnd = 28408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AnimateTapAndHold()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AnimateTapAndHold_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 28419, RefRangeEnd = 28420, XrefRangeStart = 28409, XrefRangeEnd = 28419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AnimateDrag()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AnimateDrag_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28420, XrefRangeEnd = 28463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MoveToTarget()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveToTarget_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 28463, XrefRangeEnd = 28466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TutorialFingerAnimation()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialFingerAnimation>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TutorialFingerAnimation(IntPtr pointer)
		: base(pointer)
	{
	}
}
