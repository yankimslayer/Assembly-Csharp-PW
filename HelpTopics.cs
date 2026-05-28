using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public class HelpTopics : MonoBehaviour
{
	[System.Serializable]
	public class HelpTopicResource : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_topic;

		private static readonly System.IntPtr NativeFieldInfoPtr_spritePrefix;

		private static readonly System.IntPtr NativeFieldInfoPtr_arrowPosition;

		private static readonly System.IntPtr NativeFieldInfoPtr_direction;

		private static readonly System.IntPtr NativeFieldInfoPtr_type;

		private static readonly System.IntPtr NativeFieldInfoPtr_useImage;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		public unsafe string topic
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topic);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topic)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string spritePrefix
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spritePrefix);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spritePrefix)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe Vector3 arrowPosition
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_arrowPosition);
				return *(Vector3*)num;
			}
			set
			{
				*(Vector3*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_arrowPosition)) = vector;
			}
		}

		public unsafe HelpPopupUI.ArrowInfo.ArrowDirection direction
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_direction);
				return *(HelpPopupUI.ArrowInfo.ArrowDirection*)num;
			}
			set
			{
				*(HelpPopupUI.ArrowInfo.ArrowDirection*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_direction)) = arrowDirection;
			}
		}

		public unsafe HelpPopupUI.ArrowInfo.ArrowType type
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_type);
				return *(HelpPopupUI.ArrowInfo.ArrowType*)num;
			}
			set
			{
				*(HelpPopupUI.ArrowInfo.ArrowType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_type)) = arrowType;
			}
		}

		public unsafe bool useImage
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useImage);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useImage)) = flag;
			}
		}

		static HelpTopicResource()
		{
			Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, "HelpTopicResource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr);
			NativeFieldInfoPtr_topic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr, "topic");
			NativeFieldInfoPtr_spritePrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr, "spritePrefix");
			NativeFieldInfoPtr_arrowPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr, "arrowPosition");
			NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr, "direction");
			NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr, "type");
			NativeFieldInfoPtr_useImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr, "useImage");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr, 100683723);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HelpTopicResource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HelpTopicResource>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public HelpTopicResource(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_prefix;

	private static readonly System.IntPtr NativeFieldInfoPtr_titlePostFix;

	private static readonly System.IntPtr NativeFieldInfoPtr_briefPostFix;

	private static readonly System.IntPtr NativeFieldInfoPtr_descPostFix;

	private static readonly System.IntPtr NativeFieldInfoPtr_smallImagePostfix;

	private static readonly System.IntPtr NativeFieldInfoPtr_instructionImagesPathPrefix;

	private static readonly System.IntPtr NativeFieldInfoPtr_helpTopicResources;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGameRules_Public_Static_Void_byref_String_byref_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpriteResource_Public_Static_Sprite_HelpTopicResource_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTopic_Public_Static_String_HelpTopicResource_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBriefText_Public_Static_String_HelpTopicResource_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDescriptionText_Public_Static_String_HelpTopicResource_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe static string prefix
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_prefix, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_prefix, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string titlePostFix
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_titlePostFix, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_titlePostFix, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string briefPostFix
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_briefPostFix, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_briefPostFix, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string descPostFix
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_descPostFix, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_descPostFix, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string smallImagePostfix
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_smallImagePostfix, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_smallImagePostfix, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string instructionImagesPathPrefix
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_instructionImagesPathPrefix, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_instructionImagesPathPrefix, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe Il2CppReferenceArray<HelpTopicResource> helpTopicResources
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helpTopicResources);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HelpTopicResource>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_helpTopicResources)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static HelpTopics()
	{
		Il2CppClassPointerStore<HelpTopics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "HelpTopics");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr);
		NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, "prefix");
		NativeFieldInfoPtr_titlePostFix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, "titlePostFix");
		NativeFieldInfoPtr_briefPostFix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, "briefPostFix");
		NativeFieldInfoPtr_descPostFix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, "descPostFix");
		NativeFieldInfoPtr_smallImagePostfix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, "smallImagePostfix");
		NativeFieldInfoPtr_instructionImagesPathPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, "instructionImagesPathPrefix");
		NativeFieldInfoPtr_helpTopicResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, "helpTopicResources");
		NativeMethodInfoPtr_GetGameRules_Public_Static_Void_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, 100683717);
		NativeMethodInfoPtr_GetSpriteResource_Public_Static_Sprite_HelpTopicResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, 100683718);
		NativeMethodInfoPtr_GetTopic_Public_Static_String_HelpTopicResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, 100683719);
		NativeMethodInfoPtr_GetBriefText_Public_Static_String_HelpTopicResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, 100683720);
		NativeMethodInfoPtr_GetDescriptionText_Public_Static_String_HelpTopicResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, 100683721);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr, 100683722);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 375272, RefRangeEnd = 375274, XrefRangeStart = 375203, XrefRangeEnd = 375272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GetGameRules(out string title, out string rulesText)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		nint num = 0;
		*ptr = (nint)(&num);
		byte* num2 = (byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)));
		nint num3 = 0;
		*(nint**)num2 = &num3;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGameRules_Public_Static_Void_byref_String_byref_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		title = IL2CPP.Il2CppStringToManaged((System.IntPtr)num);
		rulesText = IL2CPP.Il2CppStringToManaged((System.IntPtr)num3);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 375274, XrefRangeEnd = 375283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Sprite GetSpriteResource(HelpTopicResource info)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)info);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpriteResource_Public_Static_Sprite_HelpTopicResource_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 375297, RefRangeEnd = 375304, XrefRangeStart = 375283, XrefRangeEnd = 375297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTopic(HelpTopicResource info)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)info);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTopic_Public_Static_String_HelpTopicResource_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 375318, RefRangeEnd = 375320, XrefRangeStart = 375304, XrefRangeEnd = 375318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetBriefText(HelpTopicResource info)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)info);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBriefText_Public_Static_String_HelpTopicResource_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 375334, RefRangeEnd = 375340, XrefRangeStart = 375320, XrefRangeEnd = 375334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDescriptionText(HelpTopicResource info)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)info);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDescriptionText_Public_Static_String_HelpTopicResource_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe HelpTopics()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HelpTopics>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public HelpTopics(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
