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

public class CardGameDeckCardSlot : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_myGameObject;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageRenderer;

	private static readonly IntPtr NativeFieldInfoPtr_borderImage;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_cardImage;

	private static readonly IntPtr NativeFieldInfoPtr_overlayImage;

	private static readonly IntPtr NativeFieldInfoPtr_amountBackgroundImage;

	private static readonly IntPtr NativeFieldInfoPtr_baseRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_scaleWrapperRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_renderMaskRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue1BackgroundRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue1RectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue2BackgroundRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue2RectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue3BackgroundRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue3RectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue4BackgroundRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue4RectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue5BackgroundRectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_costValue5RectTransform;

	private static readonly IntPtr NativeFieldInfoPtr_nameLabel;

	private static readonly IntPtr NativeFieldInfoPtr_amountLabel;

	private static readonly IntPtr NativeFieldInfoPtr_defaultSize;

	private static readonly IntPtr NativeFieldInfoPtr_borderImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_borderImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_amountBackgroundImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_amountBackgroundImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_costValueBackgroundSize;

	private static readonly IntPtr NativeFieldInfoPtr_costValueSize;

	private static readonly IntPtr NativeFieldInfoPtr_costValue1PivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_costValue2PivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_costValue3PivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_costValue4PivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_costValue5PivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageSize;

	private static readonly IntPtr NativeFieldInfoPtr_cardImagePivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageSpecialCharacterSize;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageSpecialCharacterPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageSizeAdditional;

	private static readonly IntPtr NativeFieldInfoPtr_cardImagePivotOffsetAdditional;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageMaskRectTransformSize;

	private static readonly IntPtr NativeFieldInfoPtr_cardImageMaskRectTransformPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_nameLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_nameLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_amountLabelSize;

	private static readonly IntPtr NativeFieldInfoPtr_amountLabelPivotOffset;

	private static readonly IntPtr NativeFieldInfoPtr_borderMaterialGold;

	private static readonly IntPtr NativeFieldInfoPtr_borderMaterialCharacter;

	private static readonly IntPtr NativeFieldInfoPtr_borderMaterialAction;

	private static readonly IntPtr NativeFieldInfoPtr_borderMaterialEffect;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundMaterialGold;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundMaterialCharacter;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundMaterialAction;

	private static readonly IntPtr NativeFieldInfoPtr_backgroundMaterialEffect;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameDeckCardAnimationAppear;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameDeckCardAnimationAmountAppear;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameDeckCardAnimationDisappear;

	private static readonly IntPtr NativeFieldInfoPtr_cardGameDeckCardAnimationAmountDisappear;

	private static readonly IntPtr NativeFieldInfoPtr_isSpecialCharacterCardImage;

	private static readonly IntPtr NativeFieldInfoPtr_tempIndex;

	private static readonly IntPtr NativeFieldInfoPtr_tempSizeMultiplier;

	private static readonly IntPtr NativeFieldInfoPtr_isStarted;

	private static readonly IntPtr NativeMethodInfoPtr_MyStart_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateValuesAndApperance_Public_Void_CollectionCardData_0;

	private static readonly IntPtr NativeMethodInfoPtr_Hide_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetCardImage_Public_Void_Card_0;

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

	public unsafe PlayerRenderingForUI cardImageRenderer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageRenderer);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<PlayerRenderingForUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageRenderer)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerRenderingForUI));
		}
	}

	public unsafe Image borderImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image backgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image cardImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image overlayImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_overlayImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_overlayImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image amountBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountBackgroundImage);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe RectTransform baseRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_baseRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_baseRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform scaleWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleWrapperRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_scaleWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform renderMaskRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_renderMaskRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_renderMaskRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue1BackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue1BackgroundRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue1BackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue1RectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue1RectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue1RectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue2BackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue2BackgroundRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue2BackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue2RectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue2RectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue2RectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue3BackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue3BackgroundRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue3BackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue3RectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue3RectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue3RectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue4BackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue4BackgroundRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue4BackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue4RectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue4RectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue4RectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue5BackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue5BackgroundRectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue5BackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform costValue5RectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue5RectTransform);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue5RectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe TextMeshProUGUI nameLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI amountLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabel);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Vector2 defaultSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defaultSize)) = vector;
		}
	}

	public unsafe Vector2 borderImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImageSize)) = vector;
		}
	}

	public unsafe Vector2 borderImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 backgroundImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImageSize)) = vector;
		}
	}

	public unsafe Vector2 backgroundImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 amountBackgroundImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountBackgroundImageSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountBackgroundImageSize)) = vector;
		}
	}

	public unsafe Vector2 amountBackgroundImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountBackgroundImagePivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountBackgroundImagePivotOffset)) = vector;
		}
	}

	public unsafe Vector2 costValueBackgroundSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBackgroundSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueBackgroundSize)) = vector;
		}
	}

	public unsafe Vector2 costValueSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValueSize)) = vector;
		}
	}

	public unsafe Vector2 costValue1PivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue1PivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue1PivotOffset)) = vector;
		}
	}

	public unsafe Vector2 costValue2PivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue2PivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue2PivotOffset)) = vector;
		}
	}

	public unsafe Vector2 costValue3PivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue3PivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue3PivotOffset)) = vector;
		}
	}

	public unsafe Vector2 costValue4PivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue4PivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue4PivotOffset)) = vector;
		}
	}

	public unsafe Vector2 costValue5PivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue5PivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_costValue5PivotOffset)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> cardImageSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSize);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSize)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> cardImagePivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImagePivotOffset);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImagePivotOffset)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 cardImageSpecialCharacterSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSpecialCharacterSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSpecialCharacterSize)) = vector;
		}
	}

	public unsafe Vector2 cardImageSpecialCharacterPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSpecialCharacterPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSpecialCharacterPivotOffset)) = vector;
		}
	}

	public unsafe Il2CppStructArray<Vector2> cardImageSizeAdditional
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSizeAdditional);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageSizeAdditional)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<Vector2> cardImagePivotOffsetAdditional
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImagePivotOffsetAdditional);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImagePivotOffsetAdditional)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Vector2 cardImageMaskRectTransformSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageMaskRectTransformSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageMaskRectTransformSize)) = vector;
		}
	}

	public unsafe Vector2 cardImageMaskRectTransformPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageMaskRectTransformPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardImageMaskRectTransformPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 nameLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelSize)) = vector;
		}
	}

	public unsafe Vector2 nameLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_nameLabelPivotOffset)) = vector;
		}
	}

	public unsafe Vector2 amountLabelSize
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelSize);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelSize)) = vector;
		}
	}

	public unsafe Vector2 amountLabelPivotOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelPivotOffset);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_amountLabelPivotOffset)) = vector;
		}
	}

	public unsafe Material borderMaterialGold
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderMaterialGold);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderMaterialGold)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material borderMaterialCharacter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderMaterialCharacter);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderMaterialCharacter)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material borderMaterialAction
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderMaterialAction);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderMaterialAction)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material borderMaterialEffect
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderMaterialEffect);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_borderMaterialEffect)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material backgroundMaterialGold
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundMaterialGold);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundMaterialGold)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material backgroundMaterialCharacter
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundMaterialCharacter);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundMaterialCharacter)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material backgroundMaterialAction
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundMaterialAction);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundMaterialAction)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material backgroundMaterialEffect
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundMaterialEffect);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundMaterialEffect)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe CardGameDeckCardAnimationAppear cardGameDeckCardAnimationAppear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardAnimationAppear);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameDeckCardAnimationAppear>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardAnimationAppear)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameDeckCardAnimationAppear));
		}
	}

	public unsafe CardGameDeckCardAnimationAmountAppear cardGameDeckCardAnimationAmountAppear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardAnimationAmountAppear);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameDeckCardAnimationAmountAppear>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardAnimationAmountAppear)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameDeckCardAnimationAmountAppear));
		}
	}

	public unsafe CardGameDeckCardAnimationDisappear cardGameDeckCardAnimationDisappear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardAnimationDisappear);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameDeckCardAnimationDisappear>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardAnimationDisappear)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameDeckCardAnimationDisappear));
		}
	}

	public unsafe CardGameDeckCardAnimationAmountDisappear cardGameDeckCardAnimationAmountDisappear
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardAnimationAmountDisappear);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<CardGameDeckCardAnimationAmountDisappear>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDeckCardAnimationAmountDisappear)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameDeckCardAnimationAmountDisappear));
		}
	}

	public unsafe bool isSpecialCharacterCardImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSpecialCharacterCardImage);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isSpecialCharacterCardImage)) = flag;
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

	public unsafe Vector2 tempSizeMultiplier
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSizeMultiplier);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tempSizeMultiplier)) = vector;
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

	static CardGameDeckCardSlot()
	{
		Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameDeckCardSlot");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr);
		NativeFieldInfoPtr_myGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "myGameObject");
		NativeFieldInfoPtr_cardImageRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImageRenderer");
		NativeFieldInfoPtr_borderImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "borderImage");
		NativeFieldInfoPtr_backgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "backgroundImage");
		NativeFieldInfoPtr_cardImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImage");
		NativeFieldInfoPtr_overlayImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "overlayImage");
		NativeFieldInfoPtr_amountBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "amountBackgroundImage");
		NativeFieldInfoPtr_baseRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "baseRectTransform");
		NativeFieldInfoPtr_scaleWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "scaleWrapperRectTransform");
		NativeFieldInfoPtr_renderMaskRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "renderMaskRectTransform");
		NativeFieldInfoPtr_costValue1BackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue1BackgroundRectTransform");
		NativeFieldInfoPtr_costValue1RectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue1RectTransform");
		NativeFieldInfoPtr_costValue2BackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue2BackgroundRectTransform");
		NativeFieldInfoPtr_costValue2RectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue2RectTransform");
		NativeFieldInfoPtr_costValue3BackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue3BackgroundRectTransform");
		NativeFieldInfoPtr_costValue3RectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue3RectTransform");
		NativeFieldInfoPtr_costValue4BackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue4BackgroundRectTransform");
		NativeFieldInfoPtr_costValue4RectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue4RectTransform");
		NativeFieldInfoPtr_costValue5BackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue5BackgroundRectTransform");
		NativeFieldInfoPtr_costValue5RectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue5RectTransform");
		NativeFieldInfoPtr_nameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "nameLabel");
		NativeFieldInfoPtr_amountLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "amountLabel");
		NativeFieldInfoPtr_defaultSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "defaultSize");
		NativeFieldInfoPtr_borderImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "borderImageSize");
		NativeFieldInfoPtr_borderImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "borderImagePivotOffset");
		NativeFieldInfoPtr_backgroundImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "backgroundImageSize");
		NativeFieldInfoPtr_backgroundImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "backgroundImagePivotOffset");
		NativeFieldInfoPtr_amountBackgroundImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "amountBackgroundImageSize");
		NativeFieldInfoPtr_amountBackgroundImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "amountBackgroundImagePivotOffset");
		NativeFieldInfoPtr_costValueBackgroundSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValueBackgroundSize");
		NativeFieldInfoPtr_costValueSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValueSize");
		NativeFieldInfoPtr_costValue1PivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue1PivotOffset");
		NativeFieldInfoPtr_costValue2PivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue2PivotOffset");
		NativeFieldInfoPtr_costValue3PivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue3PivotOffset");
		NativeFieldInfoPtr_costValue4PivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue4PivotOffset");
		NativeFieldInfoPtr_costValue5PivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "costValue5PivotOffset");
		NativeFieldInfoPtr_cardImageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImageSize");
		NativeFieldInfoPtr_cardImagePivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImagePivotOffset");
		NativeFieldInfoPtr_cardImageSpecialCharacterSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImageSpecialCharacterSize");
		NativeFieldInfoPtr_cardImageSpecialCharacterPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImageSpecialCharacterPivotOffset");
		NativeFieldInfoPtr_cardImageSizeAdditional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImageSizeAdditional");
		NativeFieldInfoPtr_cardImagePivotOffsetAdditional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImagePivotOffsetAdditional");
		NativeFieldInfoPtr_cardImageMaskRectTransformSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImageMaskRectTransformSize");
		NativeFieldInfoPtr_cardImageMaskRectTransformPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardImageMaskRectTransformPivotOffset");
		NativeFieldInfoPtr_nameLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "nameLabelSize");
		NativeFieldInfoPtr_nameLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "nameLabelPivotOffset");
		NativeFieldInfoPtr_amountLabelSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "amountLabelSize");
		NativeFieldInfoPtr_amountLabelPivotOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "amountLabelPivotOffset");
		NativeFieldInfoPtr_borderMaterialGold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "borderMaterialGold");
		NativeFieldInfoPtr_borderMaterialCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "borderMaterialCharacter");
		NativeFieldInfoPtr_borderMaterialAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "borderMaterialAction");
		NativeFieldInfoPtr_borderMaterialEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "borderMaterialEffect");
		NativeFieldInfoPtr_backgroundMaterialGold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "backgroundMaterialGold");
		NativeFieldInfoPtr_backgroundMaterialCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "backgroundMaterialCharacter");
		NativeFieldInfoPtr_backgroundMaterialAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "backgroundMaterialAction");
		NativeFieldInfoPtr_backgroundMaterialEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "backgroundMaterialEffect");
		NativeFieldInfoPtr_cardGameDeckCardAnimationAppear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardGameDeckCardAnimationAppear");
		NativeFieldInfoPtr_cardGameDeckCardAnimationAmountAppear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardGameDeckCardAnimationAmountAppear");
		NativeFieldInfoPtr_cardGameDeckCardAnimationDisappear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardGameDeckCardAnimationDisappear");
		NativeFieldInfoPtr_cardGameDeckCardAnimationAmountDisappear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "cardGameDeckCardAnimationAmountDisappear");
		NativeFieldInfoPtr_isSpecialCharacterCardImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "isSpecialCharacterCardImage");
		NativeFieldInfoPtr_tempIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "tempIndex");
		NativeFieldInfoPtr_tempSizeMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "tempSizeMultiplier");
		NativeFieldInfoPtr_isStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, "isStarted");
		NativeMethodInfoPtr_MyStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, 100680843);
		NativeMethodInfoPtr_UpdateValuesAndApperance_Public_Void_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, 100680844);
		NativeMethodInfoPtr_Hide_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, 100680845);
		NativeMethodInfoPtr_SetCardImage_Public_Void_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, 100680846);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr, 100680847);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 316479, RefRangeEnd = 316480, XrefRangeStart = 316457, XrefRangeEnd = 316479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MyStart()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MyStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 316686, RefRangeEnd = 316687, XrefRangeStart = 316480, XrefRangeEnd = 316686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateValuesAndApperance(CardConfigData.CollectionCardData collectionCardData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&collectionCardData);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateValuesAndApperance_Public_Void_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316687, XrefRangeEnd = 316690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Hide()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Hide_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 316715, RefRangeEnd = 316716, XrefRangeStart = 316690, XrefRangeEnd = 316715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetCardImage(Card card)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCardImage_Public_Void_Card_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316716, XrefRangeEnd = 316721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameDeckCardSlot()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameDeckCardSlot>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameDeckCardSlot(IntPtr pointer)
		: base(pointer)
	{
	}
}
