using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using TMPro;
using UnityEngine;

public class Channel : Il2CppSystem.Object
{
	[System.Serializable]
	public class ChannelFormatting : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_visibleName;

		private static readonly System.IntPtr NativeFieldInfoPtr_nameColor;

		private static readonly System.IntPtr NativeFieldInfoPtr_textColor;

		private static readonly System.IntPtr NativeFieldInfoPtr_logColor;

		private static readonly System.IntPtr NativeFieldInfoPtr_activeButtonSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_activeIconSprite;

		private static readonly System.IntPtr NativeFieldInfoPtr_inactiveIconSprite;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string visibleName
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_visibleName);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_visibleName)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe Color nameColor
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameColor);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameColor)) = color;
			}
		}

		public unsafe Color textColor
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_textColor);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_textColor)) = color;
			}
		}

		public unsafe Color logColor
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_logColor);
				return *(Color*)num;
			}
			set
			{
				*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_logColor)) = color;
			}
		}

		public unsafe Sprite activeButtonSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activeButtonSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activeButtonSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite activeIconSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activeIconSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activeIconSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		public unsafe Sprite inactiveIconSprite
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inactiveIconSprite);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inactiveIconSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
			}
		}

		static ChannelFormatting()
		{
			Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Channel>.NativeClassPtr, "ChannelFormatting");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr);
			NativeFieldInfoPtr_visibleName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr, "visibleName");
			NativeFieldInfoPtr_nameColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr, "nameColor");
			NativeFieldInfoPtr_textColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr, "textColor");
			NativeFieldInfoPtr_logColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr, "logColor");
			NativeFieldInfoPtr_activeButtonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr, "activeButtonSprite");
			NativeFieldInfoPtr_activeIconSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr, "activeIconSprite");
			NativeFieldInfoPtr_inactiveIconSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr, "inactiveIconSprite");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr, 100681164);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChannelFormatting()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChannelFormatting>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public ChannelFormatting(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_channelName;

	private static readonly System.IntPtr NativeFieldInfoPtr_formatting;

	private static readonly System.IntPtr NativeFieldInfoPtr_channelType;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_ChannelFormatting_ChannelTypes_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetChannelName_Public_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVisibleName_Public_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UsesSpeechBubbles_Public_Virtual_New_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetChannelVisibleName_Public_Virtual_New_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChannelButtonAction_Public_Virtual_New_Void_ChatUI_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FormatText_Public_Virtual_New_Void_byref_ChatMessage_byref_TextMeshProUGUI_byref_ChatLine_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetChannelType_Internal_ChannelTypes_0;

	public unsafe string channelName
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_channelName);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_channelName)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe ChannelFormatting formatting
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_formatting);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ChannelFormatting>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_formatting)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)channelFormatting));
		}
	}

	public unsafe ChatMessage.ChannelTypes channelType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_channelType);
			return *(ChatMessage.ChannelTypes*)num;
		}
		set
		{
			*(ChatMessage.ChannelTypes*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_channelType)) = channelTypes;
		}
	}

	static Channel()
	{
		Il2CppClassPointerStore<Channel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Channel");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Channel>.NativeClassPtr);
		NativeFieldInfoPtr_channelName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Channel>.NativeClassPtr, "channelName");
		NativeFieldInfoPtr_formatting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Channel>.NativeClassPtr, "formatting");
		NativeFieldInfoPtr_channelType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Channel>.NativeClassPtr, "channelType");
		NativeMethodInfoPtr__ctor_Protected_Void_String_ChannelFormatting_ChannelTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Channel>.NativeClassPtr, 100681156);
		NativeMethodInfoPtr_GetChannelName_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Channel>.NativeClassPtr, 100681157);
		NativeMethodInfoPtr_GetVisibleName_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Channel>.NativeClassPtr, 100681158);
		NativeMethodInfoPtr_UsesSpeechBubbles_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Channel>.NativeClassPtr, 100681159);
		NativeMethodInfoPtr_SetChannelVisibleName_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Channel>.NativeClassPtr, 100681160);
		NativeMethodInfoPtr_ChannelButtonAction_Public_Virtual_New_Void_ChatUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Channel>.NativeClassPtr, 100681161);
		NativeMethodInfoPtr_FormatText_Public_Virtual_New_Void_byref_ChatMessage_byref_TextMeshProUGUI_byref_ChatLine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Channel>.NativeClassPtr, 100681162);
		NativeMethodInfoPtr_GetChannelType_Internal_ChannelTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Channel>.NativeClassPtr, 100681163);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 322196, RefRangeEnd = 322208, XrefRangeStart = 322195, XrefRangeEnd = 322196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Channel(string channelName, ChannelFormatting formatting, ChatMessage.ChannelTypes channelType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Channel>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(channelName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)formatting);
		*(ChatMessage.ChannelTypes**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &channelType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Protected_Void_String_ChannelFormatting_ChannelTypes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe string GetChannelName()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetChannelName_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe string GetVisibleName()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVisibleName_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe virtual bool UsesSpeechBubbles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_UsesSpeechBubbles_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void SetChannelVisibleName(string newName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newName);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetChannelVisibleName_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322208, XrefRangeEnd = 322210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void ChannelButtonAction(ChatUI chatUI)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)chatUI);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_ChannelButtonAction_Public_Virtual_New_Void_ChatUI_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322210, XrefRangeEnd = 322213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void FormatText(ref ChatMessage msg, ref TextMeshProUGUI txt, ref ChatLine line)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		System.IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)msg);
		*ptr = (nint)(&intPtr);
		byte* num = (byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)txt);
		*(System.IntPtr**)num = &intPtr2;
		byte* num2 = (byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)));
		System.IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)line);
		*(System.IntPtr**)num2 = &intPtr3;
		Unsafe.SkipInit(out System.IntPtr intPtr5);
		System.IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_FormatText_Public_Virtual_New_Void_byref_ChatMessage_byref_TextMeshProUGUI_byref_ChatLine_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr5);
		Il2CppException.RaiseExceptionIfNecessary(intPtr5);
		System.IntPtr intPtr6 = intPtr;
		msg = ((intPtr6 == (System.IntPtr)0) ? null : new ChatMessage(intPtr6));
		System.IntPtr intPtr7 = intPtr2;
		txt = ((intPtr7 == (System.IntPtr)0) ? null : new TextMeshProUGUI(intPtr7));
		System.IntPtr intPtr8 = intPtr3;
		line = ((intPtr8 == (System.IntPtr)0) ? null : new ChatLine(intPtr8));
	}

	[CallerCount(0)]
	public unsafe ChatMessage.ChannelTypes GetChannelType()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetChannelType_Internal_ChannelTypes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(ChatMessage.ChannelTypes*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public Channel(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
