using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialBotInfoUI : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_wrapper;

	private static readonly IntPtr NativeFieldInfoPtr_botImage;

	private static readonly IntPtr NativeFieldInfoPtr_infoText;

	private static readonly IntPtr NativeFieldInfoPtr_progressGameObjects;

	private static readonly IntPtr NativeFieldInfoPtr_botIdleSprite;

	private static readonly IntPtr NativeFieldInfoPtr_botTalkSprites;

	private static readonly IntPtr NativeFieldInfoPtr_wrapperOriginalSize;

	private static readonly IntPtr NativeFieldInfoPtr_wrapperHiddenSize;

	private static readonly IntPtr NativeFieldInfoPtr_wrapperWantedSize;

	private static readonly IntPtr NativeFieldInfoPtr_showAndHideAnimationLerpValue;

	private static readonly IntPtr NativeFieldInfoPtr_showAndHideAnimationSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_isShowAnimationActive;

	private static readonly IntPtr NativeFieldInfoPtr_isShowAnimationDone;

	private static readonly IntPtr NativeFieldInfoPtr_isHideAnimationActive;

	private static readonly IntPtr NativeFieldInfoPtr_isHideAnimationDone;

	private static readonly IntPtr NativeFieldInfoPtr_isTypeWriterOn;

	private static readonly IntPtr NativeFieldInfoPtr_typeWriterSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_typeWriterTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_typeWriterLetterIndex;

	private static readonly IntPtr NativeFieldInfoPtr_wantedText;

	private static readonly IntPtr NativeFieldInfoPtr_botAnimationSpeed;

	private static readonly IntPtr NativeFieldInfoPtr_botAnimationTimeCounter;

	private static readonly IntPtr NativeFieldInfoPtr_useNormalHighlightTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_highlightTextColor;

	private static readonly IntPtr NativeFieldInfoPtr_highlightTextColorRed;

	private static readonly IntPtr NativeFieldInfoPtr_textHiddenColorTag;

	private static readonly IntPtr NativeFieldInfoPtr_textColorEndTag;

	private static readonly IntPtr NativeFieldInfoPtr_breakString;

	private static readonly IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly IntPtr NativeFieldInfoPtr_lastRevealIndex;

	private static readonly IntPtr NativeFieldInfoPtr_revealTextWantedString;

	private static readonly IntPtr NativeFieldInfoPtr_revealTextString;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_TutorialBotInfoUI_0;

	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_IncreaseTypeWriterLetterIndex_Private_Void_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_RevealText_Private_Void_TextMeshProUGUI_Int32_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_FullRevealText_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetLineHidden_Private_Void_TextMeshProUGUI_0;

	private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Void_String_Int32_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_Deactivate_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsTypeWriterOn_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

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

	public unsafe RectTransform wrapper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapper);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Image botImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe TextMeshProUGUI infoText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_infoText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Il2CppReferenceArray<GameObject> progressGameObjects
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_progressGameObjects);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_progressGameObjects)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Sprite botIdleSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botIdleSprite);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botIdleSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Il2CppReferenceArray<Sprite> botTalkSprites
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botTalkSprites);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botTalkSprites)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 wrapperOriginalSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperOriginalSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperOriginalSize)) = vector;
		}
	}

	public unsafe Vector2 wrapperHiddenSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperHiddenSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperHiddenSize)) = vector;
		}
	}

	public unsafe Vector2 wrapperWantedSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperWantedSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wrapperWantedSize)) = vector;
		}
	}

	public unsafe float showAndHideAnimationLerpValue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showAndHideAnimationLerpValue);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showAndHideAnimationLerpValue)) = num;
		}
	}

	public unsafe float showAndHideAnimationSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showAndHideAnimationSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_showAndHideAnimationSpeed)) = num;
		}
	}

	public unsafe bool isShowAnimationActive
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isShowAnimationActive);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isShowAnimationActive)) = flag;
		}
	}

	public unsafe bool isShowAnimationDone
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isShowAnimationDone);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isShowAnimationDone)) = flag;
		}
	}

	public unsafe bool isHideAnimationActive
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isHideAnimationActive);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isHideAnimationActive)) = flag;
		}
	}

	public unsafe bool isHideAnimationDone
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isHideAnimationDone);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isHideAnimationDone)) = flag;
		}
	}

	public unsafe bool isTypeWriterOn
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isTypeWriterOn);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isTypeWriterOn)) = flag;
		}
	}

	public unsafe float typeWriterSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_typeWriterSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_typeWriterSpeed)) = num;
		}
	}

	public unsafe float typeWriterTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_typeWriterTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_typeWriterTimeCounter)) = num;
		}
	}

	public unsafe int typeWriterLetterIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_typeWriterLetterIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_typeWriterLetterIndex)) = num;
		}
	}

	public unsafe string wantedText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedText);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_wantedText)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe float botAnimationSpeed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botAnimationSpeed);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botAnimationSpeed)) = num;
		}
	}

	public unsafe float botAnimationTimeCounter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botAnimationTimeCounter);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_botAnimationTimeCounter)) = num;
		}
	}

	public unsafe bool useNormalHighlightTextColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useNormalHighlightTextColor);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_useNormalHighlightTextColor)) = flag;
		}
	}

	public unsafe string highlightTextColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_highlightTextColor);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_highlightTextColor)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string highlightTextColorRed
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_highlightTextColorRed);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_highlightTextColorRed)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string textHiddenColorTag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_textHiddenColorTag);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_textHiddenColorTag)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string textColorEndTag
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_textColorEndTag);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_textColorEndTag)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string breakString
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakString);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_breakString)), IL2CPP.ManagedStringToIl2Cpp(text));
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

	public unsafe int lastRevealIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastRevealIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastRevealIndex)) = num;
		}
	}

	public unsafe string revealTextWantedString
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_revealTextWantedString);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_revealTextWantedString)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string revealTextString
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_revealTextString);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_revealTextString)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static TutorialBotInfoUI()
	{
		Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TutorialBotInfoUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr);
		NativeFieldInfoPtr_myRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "myRectTransform");
		NativeFieldInfoPtr_wrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "wrapper");
		NativeFieldInfoPtr_botImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "botImage");
		NativeFieldInfoPtr_infoText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "infoText");
		NativeFieldInfoPtr_progressGameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "progressGameObjects");
		NativeFieldInfoPtr_botIdleSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "botIdleSprite");
		NativeFieldInfoPtr_botTalkSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "botTalkSprites");
		NativeFieldInfoPtr_wrapperOriginalSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "wrapperOriginalSize");
		NativeFieldInfoPtr_wrapperHiddenSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "wrapperHiddenSize");
		NativeFieldInfoPtr_wrapperWantedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "wrapperWantedSize");
		NativeFieldInfoPtr_showAndHideAnimationLerpValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "showAndHideAnimationLerpValue");
		NativeFieldInfoPtr_showAndHideAnimationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "showAndHideAnimationSpeed");
		NativeFieldInfoPtr_isShowAnimationActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "isShowAnimationActive");
		NativeFieldInfoPtr_isShowAnimationDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "isShowAnimationDone");
		NativeFieldInfoPtr_isHideAnimationActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "isHideAnimationActive");
		NativeFieldInfoPtr_isHideAnimationDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "isHideAnimationDone");
		NativeFieldInfoPtr_isTypeWriterOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "isTypeWriterOn");
		NativeFieldInfoPtr_typeWriterSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "typeWriterSpeed");
		NativeFieldInfoPtr_typeWriterTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "typeWriterTimeCounter");
		NativeFieldInfoPtr_typeWriterLetterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "typeWriterLetterIndex");
		NativeFieldInfoPtr_wantedText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "wantedText");
		NativeFieldInfoPtr_botAnimationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "botAnimationSpeed");
		NativeFieldInfoPtr_botAnimationTimeCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "botAnimationTimeCounter");
		NativeFieldInfoPtr_useNormalHighlightTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "useNormalHighlightTextColor");
		NativeFieldInfoPtr_highlightTextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "highlightTextColor");
		NativeFieldInfoPtr_highlightTextColorRed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "highlightTextColorRed");
		NativeFieldInfoPtr_textHiddenColorTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "textHiddenColorTag");
		NativeFieldInfoPtr_textColorEndTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "textColorEndTag");
		NativeFieldInfoPtr_breakString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "breakString");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "isStarted");
		NativeFieldInfoPtr_lastRevealIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "lastRevealIndex");
		NativeFieldInfoPtr_revealTextWantedString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "revealTextWantedString");
		NativeFieldInfoPtr_revealTextString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, "revealTextString");
		NativeMethodInfoPtr_Init_Public_Static_TutorialBotInfoUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692455);
		NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692456);
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692457);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692458);
		NativeMethodInfoPtr_IncreaseTypeWriterLetterIndex_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692459);
		NativeMethodInfoPtr_RevealText_Private_Void_TextMeshProUGUI_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692460);
		NativeMethodInfoPtr_FullRevealText_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692461);
		NativeMethodInfoPtr_SetLineHidden_Private_Void_TextMeshProUGUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692462);
		NativeMethodInfoPtr_Activate_Public_Void_String_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692463);
		NativeMethodInfoPtr_Deactivate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692464);
		NativeMethodInfoPtr_IsTypeWriterOn_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692465);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr, 100692466);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 533912, RefRangeEnd = 533916, XrefRangeStart = 533858, XrefRangeEnd = 533912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static TutorialBotInfoUI Init()
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Public_Static_TutorialBotInfoUI_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TutorialBotInfoUI>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 533916, XrefRangeEnd = 533917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 533966, RefRangeEnd = 533968, XrefRangeStart = 533917, XrefRangeEnd = 533966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 533968, XrefRangeEnd = 533989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 533996, RefRangeEnd = 533997, XrefRangeStart = 533989, XrefRangeEnd = 533996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void IncreaseTypeWriterLetterIndex(bool playAudio)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&playAudio);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IncreaseTypeWriterLetterIndex_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 534042, RefRangeEnd = 534044, XrefRangeStart = 533997, XrefRangeEnd = 534042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RevealText(TextMeshProUGUI text, int index, bool playAudio)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)text);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &index;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &playAudio;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RevealText_Private_Void_TextMeshProUGUI_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 534053, RefRangeEnd = 534054, XrefRangeStart = 534044, XrefRangeEnd = 534053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FullRevealText()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FullRevealText_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 534054, XrefRangeEnd = 534056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetLineHidden(TextMeshProUGUI text)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)text);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLineHidden_Private_Void_TextMeshProUGUI_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 534069, RefRangeEnd = 534073, XrefRangeStart = 534056, XrefRangeEnd = 534069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Activate(string text, int progress, bool useNormalHighlightTextColor = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &progress;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &useNormalHighlightTextColor;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Activate_Public_Void_String_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 534073, XrefRangeEnd = 534074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Deactivate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Deactivate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe bool IsTypeWriterOn()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsTypeWriterOn_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 534074, XrefRangeEnd = 534087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TutorialBotInfoUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialBotInfoUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TutorialBotInfoUI(IntPtr pointer)
		: base(pointer)
	{
	}
}
