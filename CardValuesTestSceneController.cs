using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using TMPro;
using UnityEngine;

public class CardValuesTestSceneController : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_isConfigDataInited;

	private static readonly IntPtr NativeFieldInfoPtr_myCharacterCardValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myCharacterCardSideText;

	private static readonly IntPtr NativeFieldInfoPtr_myCharacterCardFireValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myCharacterCardAirValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myCharacterCardWaterValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myCharacterCardEarthValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardRuleText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardFireValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardAirValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardWaterValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardEarthValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardX1ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardX2ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myEffectCardX3ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myLastActionCardValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myLastActionCardRuleText;

	private static readonly IntPtr NativeFieldInfoPtr_myLastActionCardX1ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myLastActionCardX2ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myLastActionCardX3ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myCurrentActionCardValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myCurrentActionCardRuleText;

	private static readonly IntPtr NativeFieldInfoPtr_myCurrentActionCardX1ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myCurrentActionCardX2ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_myCurrentActionCardX3ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCharacterCardValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCharacterCardSideText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCharacterCardFireValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCharacterCardAirValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCharacterCardWaterValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCharacterCardEarthValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardRuleText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardFireValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardAirValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardWaterValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardEarthValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardX1ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardX2ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentEffectCardX3ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentLastActionCardValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentLastActionCardRuleText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentLastActionCardX1ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentLastActionCardX2ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentLastActionCardX3ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCurrentActionCardValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCurrentActionCardRuleText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCurrentActionCardX1ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCurrentActionCardX2ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_opponentCurrentActionCardX3ValueText;

	private static readonly IntPtr NativeFieldInfoPtr_lastIsOpponentTurn;

	private static readonly IntPtr NativeFieldInfoPtr_isOpponentTurn;

	private static readonly IntPtr NativeFieldInfoPtr_lastMyCharacterCard;

	private static readonly IntPtr NativeFieldInfoPtr_currentMyCharacterCard;

	private static readonly IntPtr NativeFieldInfoPtr_lastMyEffectCard;

	private static readonly IntPtr NativeFieldInfoPtr_currentMyEffectCard;

	private static readonly IntPtr NativeFieldInfoPtr_lastMyLastActionCard;

	private static readonly IntPtr NativeFieldInfoPtr_currentMyLastActionCard;

	private static readonly IntPtr NativeFieldInfoPtr_lastMyCurrentActionCard;

	private static readonly IntPtr NativeFieldInfoPtr_currentMyCurrentActionCard;

	private static readonly IntPtr NativeFieldInfoPtr_lastOpponentCharacterCard;

	private static readonly IntPtr NativeFieldInfoPtr_currentOpponentCharacterCard;

	private static readonly IntPtr NativeFieldInfoPtr_lastOpponentEffectCard;

	private static readonly IntPtr NativeFieldInfoPtr_currentOpponentEffectCard;

	private static readonly IntPtr NativeFieldInfoPtr_lastOpponentLastActionCard;

	private static readonly IntPtr NativeFieldInfoPtr_currentOpponentLastActionCard;

	private static readonly IntPtr NativeFieldInfoPtr_lastOpponentCurrentActionCard;

	private static readonly IntPtr NativeFieldInfoPtr_currentOpponentCurrentActionCard;

	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe static bool isConfigDataInited
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isConfigDataInited, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isConfigDataInited, (void*)(&flag));
		}
	}

	public unsafe TextMeshProUGUI myCharacterCardValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCharacterCardSideText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardSideText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardSideText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCharacterCardFireValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardFireValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardFireValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCharacterCardAirValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardAirValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardAirValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCharacterCardWaterValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardWaterValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardWaterValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCharacterCardEarthValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardEarthValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCharacterCardEarthValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardRuleText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardRuleText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardRuleText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardFireValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardFireValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardFireValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardAirValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardAirValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardAirValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardWaterValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardWaterValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardWaterValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardEarthValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardEarthValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardEarthValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardX1ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardX1ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardX1ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardX2ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardX2ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardX2ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myEffectCardX3ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardX3ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myEffectCardX3ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myLastActionCardValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myLastActionCardRuleText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardRuleText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardRuleText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myLastActionCardX1ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardX1ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardX1ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myLastActionCardX2ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardX2ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardX2ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myLastActionCardX3ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardX3ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myLastActionCardX3ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCurrentActionCardValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCurrentActionCardRuleText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardRuleText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardRuleText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCurrentActionCardX1ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardX1ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardX1ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCurrentActionCardX2ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardX2ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardX2ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI myCurrentActionCardX3ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardX3ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myCurrentActionCardX3ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCharacterCardValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCharacterCardSideText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardSideText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardSideText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCharacterCardFireValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardFireValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardFireValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCharacterCardAirValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardAirValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardAirValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCharacterCardWaterValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardWaterValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardWaterValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCharacterCardEarthValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardEarthValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCharacterCardEarthValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardRuleText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardRuleText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardRuleText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardFireValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardFireValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardFireValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardAirValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardAirValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardAirValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardWaterValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardWaterValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardWaterValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardEarthValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardEarthValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardEarthValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardX1ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardX1ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardX1ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardX2ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardX2ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardX2ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentEffectCardX3ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardX3ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardX3ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentLastActionCardValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentLastActionCardRuleText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardRuleText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardRuleText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentLastActionCardX1ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardX1ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardX1ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentLastActionCardX2ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardX2ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardX2ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentLastActionCardX3ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardX3ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentLastActionCardX3ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCurrentActionCardValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCurrentActionCardRuleText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardRuleText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardRuleText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCurrentActionCardX1ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardX1ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardX1ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCurrentActionCardX2ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardX2ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardX2ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentCurrentActionCardX3ValueText
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardX3ValueText);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCurrentActionCardX3ValueText)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe bool lastIsOpponentTurn
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastIsOpponentTurn);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastIsOpponentTurn)) = flag;
		}
	}

	public unsafe bool isOpponentTurn
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isOpponentTurn);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isOpponentTurn)) = flag;
		}
	}

	public unsafe Card lastMyCharacterCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastMyCharacterCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastMyCharacterCard)) = card;
		}
	}

	public unsafe Card currentMyCharacterCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMyCharacterCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMyCharacterCard)) = card;
		}
	}

	public unsafe Card lastMyEffectCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastMyEffectCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastMyEffectCard)) = card;
		}
	}

	public unsafe Card currentMyEffectCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMyEffectCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMyEffectCard)) = card;
		}
	}

	public unsafe Card lastMyLastActionCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastMyLastActionCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastMyLastActionCard)) = card;
		}
	}

	public unsafe Card currentMyLastActionCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMyLastActionCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMyLastActionCard)) = card;
		}
	}

	public unsafe Card lastMyCurrentActionCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastMyCurrentActionCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastMyCurrentActionCard)) = card;
		}
	}

	public unsafe Card currentMyCurrentActionCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMyCurrentActionCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentMyCurrentActionCard)) = card;
		}
	}

	public unsafe Card lastOpponentCharacterCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastOpponentCharacterCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastOpponentCharacterCard)) = card;
		}
	}

	public unsafe Card currentOpponentCharacterCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOpponentCharacterCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOpponentCharacterCard)) = card;
		}
	}

	public unsafe Card lastOpponentEffectCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastOpponentEffectCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastOpponentEffectCard)) = card;
		}
	}

	public unsafe Card currentOpponentEffectCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOpponentEffectCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOpponentEffectCard)) = card;
		}
	}

	public unsafe Card lastOpponentLastActionCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastOpponentLastActionCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastOpponentLastActionCard)) = card;
		}
	}

	public unsafe Card currentOpponentLastActionCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOpponentLastActionCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOpponentLastActionCard)) = card;
		}
	}

	public unsafe Card lastOpponentCurrentActionCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastOpponentCurrentActionCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastOpponentCurrentActionCard)) = card;
		}
	}

	public unsafe Card currentOpponentCurrentActionCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOpponentCurrentActionCard);
			return *(Card*)num;
		}
		set
		{
			*(Card*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentOpponentCurrentActionCard)) = card;
		}
	}

	static CardValuesTestSceneController()
	{
		Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardValuesTestSceneController");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr);
		NativeFieldInfoPtr_isConfigDataInited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "isConfigDataInited");
		NativeFieldInfoPtr_myCharacterCardValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCharacterCardValueText");
		NativeFieldInfoPtr_myCharacterCardSideText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCharacterCardSideText");
		NativeFieldInfoPtr_myCharacterCardFireValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCharacterCardFireValueText");
		NativeFieldInfoPtr_myCharacterCardAirValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCharacterCardAirValueText");
		NativeFieldInfoPtr_myCharacterCardWaterValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCharacterCardWaterValueText");
		NativeFieldInfoPtr_myCharacterCardEarthValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCharacterCardEarthValueText");
		NativeFieldInfoPtr_myEffectCardValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardValueText");
		NativeFieldInfoPtr_myEffectCardRuleText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardRuleText");
		NativeFieldInfoPtr_myEffectCardFireValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardFireValueText");
		NativeFieldInfoPtr_myEffectCardAirValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardAirValueText");
		NativeFieldInfoPtr_myEffectCardWaterValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardWaterValueText");
		NativeFieldInfoPtr_myEffectCardEarthValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardEarthValueText");
		NativeFieldInfoPtr_myEffectCardX1ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardX1ValueText");
		NativeFieldInfoPtr_myEffectCardX2ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardX2ValueText");
		NativeFieldInfoPtr_myEffectCardX3ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myEffectCardX3ValueText");
		NativeFieldInfoPtr_myLastActionCardValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myLastActionCardValueText");
		NativeFieldInfoPtr_myLastActionCardRuleText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myLastActionCardRuleText");
		NativeFieldInfoPtr_myLastActionCardX1ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myLastActionCardX1ValueText");
		NativeFieldInfoPtr_myLastActionCardX2ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myLastActionCardX2ValueText");
		NativeFieldInfoPtr_myLastActionCardX3ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myLastActionCardX3ValueText");
		NativeFieldInfoPtr_myCurrentActionCardValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCurrentActionCardValueText");
		NativeFieldInfoPtr_myCurrentActionCardRuleText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCurrentActionCardRuleText");
		NativeFieldInfoPtr_myCurrentActionCardX1ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCurrentActionCardX1ValueText");
		NativeFieldInfoPtr_myCurrentActionCardX2ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCurrentActionCardX2ValueText");
		NativeFieldInfoPtr_myCurrentActionCardX3ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "myCurrentActionCardX3ValueText");
		NativeFieldInfoPtr_opponentCharacterCardValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCharacterCardValueText");
		NativeFieldInfoPtr_opponentCharacterCardSideText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCharacterCardSideText");
		NativeFieldInfoPtr_opponentCharacterCardFireValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCharacterCardFireValueText");
		NativeFieldInfoPtr_opponentCharacterCardAirValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCharacterCardAirValueText");
		NativeFieldInfoPtr_opponentCharacterCardWaterValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCharacterCardWaterValueText");
		NativeFieldInfoPtr_opponentCharacterCardEarthValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCharacterCardEarthValueText");
		NativeFieldInfoPtr_opponentEffectCardValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardValueText");
		NativeFieldInfoPtr_opponentEffectCardRuleText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardRuleText");
		NativeFieldInfoPtr_opponentEffectCardFireValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardFireValueText");
		NativeFieldInfoPtr_opponentEffectCardAirValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardAirValueText");
		NativeFieldInfoPtr_opponentEffectCardWaterValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardWaterValueText");
		NativeFieldInfoPtr_opponentEffectCardEarthValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardEarthValueText");
		NativeFieldInfoPtr_opponentEffectCardX1ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardX1ValueText");
		NativeFieldInfoPtr_opponentEffectCardX2ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardX2ValueText");
		NativeFieldInfoPtr_opponentEffectCardX3ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentEffectCardX3ValueText");
		NativeFieldInfoPtr_opponentLastActionCardValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentLastActionCardValueText");
		NativeFieldInfoPtr_opponentLastActionCardRuleText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentLastActionCardRuleText");
		NativeFieldInfoPtr_opponentLastActionCardX1ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentLastActionCardX1ValueText");
		NativeFieldInfoPtr_opponentLastActionCardX2ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentLastActionCardX2ValueText");
		NativeFieldInfoPtr_opponentLastActionCardX3ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentLastActionCardX3ValueText");
		NativeFieldInfoPtr_opponentCurrentActionCardValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCurrentActionCardValueText");
		NativeFieldInfoPtr_opponentCurrentActionCardRuleText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCurrentActionCardRuleText");
		NativeFieldInfoPtr_opponentCurrentActionCardX1ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCurrentActionCardX1ValueText");
		NativeFieldInfoPtr_opponentCurrentActionCardX2ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCurrentActionCardX2ValueText");
		NativeFieldInfoPtr_opponentCurrentActionCardX3ValueText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "opponentCurrentActionCardX3ValueText");
		NativeFieldInfoPtr_lastIsOpponentTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastIsOpponentTurn");
		NativeFieldInfoPtr_isOpponentTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "isOpponentTurn");
		NativeFieldInfoPtr_lastMyCharacterCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastMyCharacterCard");
		NativeFieldInfoPtr_currentMyCharacterCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "currentMyCharacterCard");
		NativeFieldInfoPtr_lastMyEffectCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastMyEffectCard");
		NativeFieldInfoPtr_currentMyEffectCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "currentMyEffectCard");
		NativeFieldInfoPtr_lastMyLastActionCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastMyLastActionCard");
		NativeFieldInfoPtr_currentMyLastActionCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "currentMyLastActionCard");
		NativeFieldInfoPtr_lastMyCurrentActionCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastMyCurrentActionCard");
		NativeFieldInfoPtr_currentMyCurrentActionCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "currentMyCurrentActionCard");
		NativeFieldInfoPtr_lastOpponentCharacterCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastOpponentCharacterCard");
		NativeFieldInfoPtr_currentOpponentCharacterCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "currentOpponentCharacterCard");
		NativeFieldInfoPtr_lastOpponentEffectCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastOpponentEffectCard");
		NativeFieldInfoPtr_currentOpponentEffectCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "currentOpponentEffectCard");
		NativeFieldInfoPtr_lastOpponentLastActionCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastOpponentLastActionCard");
		NativeFieldInfoPtr_currentOpponentLastActionCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "currentOpponentLastActionCard");
		NativeFieldInfoPtr_lastOpponentCurrentActionCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "lastOpponentCurrentActionCard");
		NativeFieldInfoPtr_currentOpponentCurrentActionCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, "currentOpponentCurrentActionCard");
		NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, 100675879);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, 100675880);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr, 100675881);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188818, XrefRangeEnd = 188825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 188825, XrefRangeEnd = 189308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 189308, XrefRangeEnd = 189311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardValuesTestSceneController()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardValuesTestSceneController>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardValuesTestSceneController(IntPtr pointer)
		: base(pointer)
	{
	}
}
