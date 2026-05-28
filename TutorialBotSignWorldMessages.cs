using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public class TutorialBotSignWorldMessages : Il2CppSystem.Object
{
	public class TutorialBotSignMessage : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_visibleSigns;

		private static readonly System.IntPtr NativeFieldInfoPtr_obj;

		private static readonly System.IntPtr NativeFieldInfoPtr_tutorialBotScript;

		private static readonly System.IntPtr NativeFieldInfoPtr_signBubble;

		private static readonly System.IntPtr NativeFieldInfoPtr_mapPoint;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_RectTransform_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_Hide_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_FullHide_Private_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CheckVisibilityAtPoint_Public_Boolean_Vector2i_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_ShowAtMapPoint_Public_Void_Vector2i_String_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UpdateLocalPosition_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetMapPoint_Public_Vector2i_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetVisibleSignsTotal_Public_Static_Int32_0;

		public unsafe static int visibleSigns
		{
			get
			{
				Unsafe.SkipInit(out int result);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_visibleSigns, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_visibleSigns, (void*)(&num));
			}
		}

		public unsafe GameObject obj
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_obj);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_obj)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
			}
		}

		public unsafe TutorialBot tutorialBotScript
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tutorialBotScript);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TutorialBot>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tutorialBotScript)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tutorialBot));
			}
		}

		public unsafe TextBubble signBubble
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubble);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextBubble>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_signBubble)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textBubble));
			}
		}

		public unsafe Vector2i mapPoint
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPoint);
				return *(Vector2i*)num;
			}
			set
			{
				*(Vector2i*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_mapPoint)) = vector2i;
			}
		}

		static TutorialBotSignMessage()
		{
			Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, "TutorialBotSignMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr);
			NativeFieldInfoPtr_visibleSigns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, "visibleSigns");
			NativeFieldInfoPtr_obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, "obj");
			NativeFieldInfoPtr_tutorialBotScript = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, "tutorialBotScript");
			NativeFieldInfoPtr_signBubble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, "signBubble");
			NativeFieldInfoPtr_mapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, "mapPoint");
			NativeMethodInfoPtr__ctor_Public_Void_RectTransform_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, 100674545);
			NativeMethodInfoPtr_Hide_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, 100674546);
			NativeMethodInfoPtr_FullHide_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, 100674547);
			NativeMethodInfoPtr_CheckVisibilityAtPoint_Public_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, 100674548);
			NativeMethodInfoPtr_ShowAtMapPoint_Public_Void_Vector2i_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, 100674549);
			NativeMethodInfoPtr_UpdateLocalPosition_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, 100674550);
			NativeMethodInfoPtr_GetMapPoint_Public_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, 100674551);
			NativeMethodInfoPtr_GetVisibleSignsTotal_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr, 100674552);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 155081, RefRangeEnd = 155082, XrefRangeStart = 155054, XrefRangeEnd = 155081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TutorialBotSignMessage(RectTransform parent, int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialBotSignMessage>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_RectTransform_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 155090, RefRangeEnd = 155091, XrefRangeStart = 155082, XrefRangeEnd = 155090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Hide()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Hide_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155091, XrefRangeEnd = 155100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FullHide()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FullHide_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 155106, RefRangeEnd = 155107, XrefRangeStart = 155100, XrefRangeEnd = 155106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckVisibilityAtPoint(Vector2i currentMapPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&currentMapPoint);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckVisibilityAtPoint_Public_Boolean_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 155136, RefRangeEnd = 155137, XrefRangeStart = 155107, XrefRangeEnd = 155136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShowAtMapPoint(Vector2i newMapPoint, string signText, bool timed = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = (nint)(&newMapPoint);
			*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(signText);
			*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &timed;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowAtMapPoint_Public_Void_Vector2i_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 155169, RefRangeEnd = 155171, XrefRangeStart = 155137, XrefRangeEnd = 155169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateLocalPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateLocalPosition_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 3104, RefRangeEnd = 3109, XrefRangeStart = 3104, XrefRangeEnd = 3109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2i GetMapPoint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMapPoint_Public_Vector2i_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(Vector2i*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155171, XrefRangeEnd = 155173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetVisibleSignsTotal()
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVisibleSignsTotal_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public TutorialBotSignMessage(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_tutorialBotTriggerEvents;

	private static readonly System.IntPtr NativeFieldInfoPtr_ringBufferIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_signMessageParent;

	private static readonly System.IntPtr NativeFieldInfoPtr_signTypes;

	private static readonly System.IntPtr NativeFieldInfoPtr_messages;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempMapPoint;

	private static readonly System.IntPtr NativeMethodInfoPtr_add_tutorialBotTriggerEvents_Private_Static_add_Void_TutorialBotTriggeredEvent_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_remove_tutorialBotTriggerEvents_Private_Static_rem_Void_TutorialBotTriggeredEvent_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RemoveBotTriggeredListener_Public_Static_Void_TutorialBotTriggeredEvent_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSignMessageParent_Public_Static_GameObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Populate_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BlockTypeIsSign_Private_Static_Boolean_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_QueryForSignsAtPlayerMapPoint_Internal_Static_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_QueryForSignsAtMapPointInternal_Private_Static_Void_Vector2i_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateMessagePositions_Internal_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Clear_Public_Static_Void_0;

	public unsafe static TutorialBotTriggeredEvent tutorialBotTriggerEvents
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tutorialBotTriggerEvents, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<TutorialBotTriggeredEvent>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tutorialBotTriggerEvents, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tutorialBotTriggeredEvent));
		}
	}

	public unsafe static int ringBufferIndex
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_ringBufferIndex, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_ringBufferIndex, (void*)(&num));
		}
	}

	public unsafe static GameObject signMessageParent
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_signMessageParent, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_signMessageParent, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static Il2CppStructArray<World.BlockType> signTypes
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_signTypes, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<World.BlockType>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_signTypes, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<TutorialBotSignMessage> messages
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_messages, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TutorialBotSignMessage>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_messages, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Vector2i tempMapPoint
	{
		get
		{
			Unsafe.SkipInit(out Vector2i result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempMapPoint, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempMapPoint, (void*)(&vector2i));
		}
	}

	static TutorialBotSignWorldMessages()
	{
		Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TutorialBotSignWorldMessages");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr);
		NativeFieldInfoPtr_tutorialBotTriggerEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, "tutorialBotTriggerEvents");
		NativeFieldInfoPtr_ringBufferIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, "ringBufferIndex");
		NativeFieldInfoPtr_signMessageParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, "signMessageParent");
		NativeFieldInfoPtr_signTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, "signTypes");
		NativeFieldInfoPtr_messages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, "messages");
		NativeFieldInfoPtr_tempMapPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, "tempMapPoint");
		NativeMethodInfoPtr_add_tutorialBotTriggerEvents_Private_Static_add_Void_TutorialBotTriggeredEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674534);
		NativeMethodInfoPtr_remove_tutorialBotTriggerEvents_Private_Static_rem_Void_TutorialBotTriggeredEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674535);
		NativeMethodInfoPtr_RemoveBotTriggeredListener_Public_Static_Void_TutorialBotTriggeredEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674536);
		NativeMethodInfoPtr_GetSignMessageParent_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674537);
		NativeMethodInfoPtr_Populate_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674538);
		NativeMethodInfoPtr_BlockTypeIsSign_Private_Static_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674539);
		NativeMethodInfoPtr_QueryForSignsAtPlayerMapPoint_Internal_Static_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674540);
		NativeMethodInfoPtr_QueryForSignsAtMapPointInternal_Private_Static_Void_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674541);
		NativeMethodInfoPtr_UpdateMessagePositions_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674542);
		NativeMethodInfoPtr_Clear_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotSignWorldMessages>.NativeClassPtr, 100674543);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155173, XrefRangeEnd = 155183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void add_tutorialBotTriggerEvents(TutorialBotTriggeredEvent value)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_add_tutorialBotTriggerEvents_Private_Static_add_Void_TutorialBotTriggeredEvent_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[SpecialName]
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155183, XrefRangeEnd = 155193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void remove_tutorialBotTriggerEvents(TutorialBotTriggeredEvent value)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)value);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_remove_tutorialBotTriggerEvents_Private_Static_rem_Void_TutorialBotTriggeredEvent_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155193, XrefRangeEnd = 155206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RemoveBotTriggeredListener(TutorialBotTriggeredEvent evt)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)evt);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RemoveBotTriggeredListener_Public_Static_Void_TutorialBotTriggeredEvent_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 155251, RefRangeEnd = 155254, XrefRangeStart = 155206, XrefRangeEnd = 155251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetSignMessageParent()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSignMessageParent_Public_Static_GameObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155282, RefRangeEnd = 155283, XrefRangeStart = 155254, XrefRangeEnd = 155282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Populate()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Populate_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155290, RefRangeEnd = 155291, XrefRangeStart = 155283, XrefRangeEnd = 155290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool BlockTypeIsSign(World.BlockType blockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BlockTypeIsSign_Private_Static_Boolean_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155295, RefRangeEnd = 155296, XrefRangeStart = 155291, XrefRangeEnd = 155295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void QueryForSignsAtPlayerMapPoint(Vector2i mapPoint)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_QueryForSignsAtPlayerMapPoint_Internal_Static_Void_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155419, RefRangeEnd = 155420, XrefRangeStart = 155296, XrefRangeEnd = 155419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void QueryForSignsAtMapPointInternal(Vector2i mapPoint)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&mapPoint);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_QueryForSignsAtMapPointInternal_Private_Static_Void_Vector2i_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 155441, RefRangeEnd = 155442, XrefRangeStart = 155420, XrefRangeEnd = 155441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void UpdateMessagePositions()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateMessagePositions_Internal_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 155442, XrefRangeEnd = 155450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Clear()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Clear_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TutorialBotSignWorldMessages(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
