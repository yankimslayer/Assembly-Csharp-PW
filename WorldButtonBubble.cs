using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorldButtonBubble : SimpleBubble
{
	private static readonly System.IntPtr NativeFieldInfoPtr_mapPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_buttonWorldPosition;

	private static readonly System.IntPtr NativeFieldInfoPtr_buttonMessage;

	private static readonly System.IntPtr NativeFieldInfoPtr_bubbleImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentWorldButtonBubbleVisualLookType;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_RectTransform_Single_Nullable_1_Vector3_TextMeshProUGUI_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBaseObject_Public_GameObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateWorldPosition_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetMessage_Public_Void_String_Boolean_WorldButtonBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBubbleVisualLook_Public_Void_WorldButtonBubbleVisualLookType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMapPoint_Public_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetMapPoint_Public_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetWorldPosition_Public_Void_Vector3_0;

	public unsafe Il2CppSystem.Nullable<Vector2i> mapPoint
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPoint);
			return new Il2CppSystem.Nullable<Vector2i>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Nullable<Vector2i>>.NativeClassPtr, (System.IntPtr)num));
		}
		set
		{
			// IL cpblk instruction
			Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPoint), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)nullable)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Nullable<Vector2i>>.NativeClassPtr, ref *(uint*)null));
		}
	}

	public unsafe Vector2 buttonWorldPosition
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonWorldPosition);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonWorldPosition)) = vector;
		}
	}

	public unsafe TextMeshProUGUI buttonMessage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonMessage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_buttonMessage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Image bubbleImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bubbleImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bubbleImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe UISpriteStorage.WorldButtonBubbleVisualLookType currentWorldButtonBubbleVisualLookType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentWorldButtonBubbleVisualLookType);
			return *(UISpriteStorage.WorldButtonBubbleVisualLookType*)num;
		}
		set
		{
			*(UISpriteStorage.WorldButtonBubbleVisualLookType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentWorldButtonBubbleVisualLookType)) = worldButtonBubbleVisualLookType;
		}
	}

	static WorldButtonBubble()
	{
		Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldButtonBubble");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr);
		NativeFieldInfoPtr_mapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, "mapPoint");
		NativeFieldInfoPtr_buttonWorldPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, "buttonWorldPosition");
		NativeFieldInfoPtr_buttonMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, "buttonMessage");
		NativeFieldInfoPtr_bubbleImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, "bubbleImage");
		NativeFieldInfoPtr_currentWorldButtonBubbleVisualLookType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, "currentWorldButtonBubbleVisualLookType");
		NativeMethodInfoPtr__ctor_Public_Void_RectTransform_Single_Nullable_1_Vector3_TextMeshProUGUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, 100693031);
		NativeMethodInfoPtr_GetBaseObject_Public_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, 100693032);
		NativeMethodInfoPtr_UpdateWorldPosition_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, 100693033);
		NativeMethodInfoPtr_SetMessage_Public_Void_String_Boolean_WorldButtonBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, 100693034);
		NativeMethodInfoPtr_UpdateBubbleVisualLook_Public_Void_WorldButtonBubbleVisualLookType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, 100693035);
		NativeMethodInfoPtr_GetMapPoint_Public_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, 100693036);
		NativeMethodInfoPtr_SetMapPoint_Public_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, 100693037);
		NativeMethodInfoPtr_SetWorldPosition_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr, 100693038);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 542168, RefRangeEnd = 542169, XrefRangeStart = 542159, XrefRangeEnd = 542168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldButtonBubble(RectTransform parent, float animationSpeed = 0.25f, Il2CppSystem.Nullable<Vector3> customScale = null, TextMeshProUGUI messageHolder = null)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldButtonBubble>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animationSpeed;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)customScale));
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)messageHolder);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_RectTransform_Single_Nullable_1_Vector3_TextMeshProUGUI_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542169, XrefRangeEnd = 542171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GameObject GetBaseObject()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBaseObject_Public_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 542184, RefRangeEnd = 542185, XrefRangeStart = 542171, XrefRangeEnd = 542184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateWorldPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateWorldPosition_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 542194, RefRangeEnd = 542196, XrefRangeStart = 542185, XrefRangeEnd = 542194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMessage(string message = "", bool active = true, UISpriteStorage.WorldButtonBubbleVisualLookType worldButtonBubbleVisualLookType = UISpriteStorage.WorldButtonBubbleVisualLookType.Default)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &active;
		*(UISpriteStorage.WorldButtonBubbleVisualLookType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &worldButtonBubbleVisualLookType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetMessage_Public_Void_String_Boolean_WorldButtonBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 542209, RefRangeEnd = 542210, XrefRangeStart = 542196, XrefRangeEnd = 542209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBubbleVisualLook(UISpriteStorage.WorldButtonBubbleVisualLookType worldButtonBubbleVisualLookType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldButtonBubbleVisualLookType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBubbleVisualLook_Public_Void_WorldButtonBubbleVisualLookType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(44)]
	[CachedScanResults(RefRangeStart = 542215, RefRangeEnd = 542259, XrefRangeStart = 542210, XrefRangeEnd = 542215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector2i GetMapPoint()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMapPoint_Public_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 542260, RefRangeEnd = 542261, XrefRangeStart = 542259, XrefRangeEnd = 542260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMapPoint(Vector2i mapPoint)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetMapPoint_Public_Void_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 542270, RefRangeEnd = 542271, XrefRangeStart = 542261, XrefRangeEnd = 542270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetWorldPosition(Vector3 position)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&position);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWorldPosition_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WorldButtonBubble(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
