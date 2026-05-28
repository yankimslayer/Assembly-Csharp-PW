using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class AIEnemyConfigData : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyHitPoints;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyHitPoints;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyArmor;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyArmor;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyFireResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyFireResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyWaterResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyWaterResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyEarthResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyEarthResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyAirResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAirResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyLightResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyLightResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyDarkResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyDarkResistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyFireDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyFireDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyWaterDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyWaterDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyEarthDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyEarthDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyAirDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyAirDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyLightDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyLightDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyDarkDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyDarkDamage;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyCritChance;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyCritChance;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyGemDrop;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyGemDrop;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyXPGain;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyXPGain;

	private static readonly System.IntPtr NativeFieldInfoPtr_defaultAIEnemyName;

	private static readonly System.IntPtr NativeFieldInfoPtr_aiEnemyName;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetMaxHitPoints_Public_Static_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPhysicalDamage_Public_Static_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetFireDamage_Public_Static_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWaterDamage_Public_Static_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetEarthDamage_Public_Static_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAirDamage_Public_Static_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLightDamage_Public_Static_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDarkDamage_Public_Static_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetName_Public_Static_String_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GrantsXP_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultMaxHitPoints_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultArmor_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultFireResistance_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultWaterResistance_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultEarthResistance_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultAirResistance_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultLightResistance_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultDarkResistance_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultPhysicalDamage_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultFireDamage_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultWaterDamage_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultEarthDamage_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultAirDamage_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultLightDamage_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultDarkDamage_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultCritChance_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultGemDrop_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultXPGain_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDefaultName_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyDefaultDirection_Public_Static_AIEnemyDirection_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSupportedAIEnemyDirections_Public_Static_Il2CppStructArray_1_AIEnemyDirection_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSupportedAIEnemyDirectionsIntArray_Public_Static_Il2CppStructArray_1_Int32_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldShowAIEnemyInAISpawnerMenu_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemySpawnerSlotCount_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDamageModelKnockBackX_Public_Static_Single_AIDamageModelType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDamageModelKnockBackY_Public_Static_Single_AIDamageModelType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFlameBallGround_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFlameBallAir_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsFlameBallCharging_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsArmoredWalkerCharge_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsRobeCaster_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsTentacleShooter_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsStaffCaster_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsWraith_Public_Static_Boolean_AIEnemyType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultMaxHitPoints_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultResistances_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultDamages_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultCritChance_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultGemDrop_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultXPGain_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDefaultName_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetMaxHitPoints_Public_Static_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetResistances_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDamages_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetCritChance_Public_Static_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetGemDrop_Public_Static_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetXPGain_Public_Static_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetName_Public_Static_Void_String_Int32_0;

	public unsafe static int defaultAIEnemyHitPoints
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyHitPoints, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyHitPoints, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyHitPoints
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyHitPoints, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyHitPoints, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyArmor
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyArmor, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyArmor, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyArmor
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyArmor, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyArmor, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyFireResistance
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyFireResistance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyFireResistance, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyFireResistance
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyFireResistance, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyFireResistance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyWaterResistance
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyWaterResistance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyWaterResistance, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyWaterResistance
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyWaterResistance, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyWaterResistance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyEarthResistance
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyEarthResistance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyEarthResistance, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyEarthResistance
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyEarthResistance, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyEarthResistance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyAirResistance
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyAirResistance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyAirResistance, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyAirResistance
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyAirResistance, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyAirResistance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyLightResistance
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyLightResistance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyLightResistance, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyLightResistance
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyLightResistance, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyLightResistance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyDarkResistance
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyDarkResistance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyDarkResistance, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyDarkResistance
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyDarkResistance, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyDarkResistance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyDamage
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyDamage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyDamage, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyDamage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyDamage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyDamage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyFireDamage
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyFireDamage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyFireDamage, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyFireDamage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyFireDamage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyFireDamage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyWaterDamage
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyWaterDamage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyWaterDamage, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyWaterDamage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyWaterDamage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyWaterDamage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyEarthDamage
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyEarthDamage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyEarthDamage, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyEarthDamage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyEarthDamage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyEarthDamage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyAirDamage
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyAirDamage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyAirDamage, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyAirDamage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyAirDamage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyAirDamage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyLightDamage
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyLightDamage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyLightDamage, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyLightDamage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyLightDamage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyLightDamage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyDarkDamage
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyDarkDamage, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyDarkDamage, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyDarkDamage
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyDarkDamage, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyDarkDamage, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyCritChance
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyCritChance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyCritChance, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyCritChance
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyCritChance, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyCritChance, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyGemDrop
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyGemDrop, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyGemDrop, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyGemDrop
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyGemDrop, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyGemDrop, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int defaultAIEnemyXPGain
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyXPGain, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyXPGain, (void*)(&num));
		}
	}

	public unsafe static Il2CppStructArray<int> aiEnemyXPGain
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyXPGain, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyXPGain, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static string defaultAIEnemyName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultAIEnemyName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultAIEnemyName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Il2CppStringArray aiEnemyName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_aiEnemyName, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_aiEnemyName, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static AIEnemyConfigData()
	{
		Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIEnemyConfigData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr);
		NativeFieldInfoPtr_defaultAIEnemyHitPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyHitPoints");
		NativeFieldInfoPtr_aiEnemyHitPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyHitPoints");
		NativeFieldInfoPtr_defaultAIEnemyArmor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyArmor");
		NativeFieldInfoPtr_aiEnemyArmor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyArmor");
		NativeFieldInfoPtr_defaultAIEnemyFireResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyFireResistance");
		NativeFieldInfoPtr_aiEnemyFireResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyFireResistance");
		NativeFieldInfoPtr_defaultAIEnemyWaterResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyWaterResistance");
		NativeFieldInfoPtr_aiEnemyWaterResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyWaterResistance");
		NativeFieldInfoPtr_defaultAIEnemyEarthResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyEarthResistance");
		NativeFieldInfoPtr_aiEnemyEarthResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyEarthResistance");
		NativeFieldInfoPtr_defaultAIEnemyAirResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyAirResistance");
		NativeFieldInfoPtr_aiEnemyAirResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyAirResistance");
		NativeFieldInfoPtr_defaultAIEnemyLightResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyLightResistance");
		NativeFieldInfoPtr_aiEnemyLightResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyLightResistance");
		NativeFieldInfoPtr_defaultAIEnemyDarkResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyDarkResistance");
		NativeFieldInfoPtr_aiEnemyDarkResistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyDarkResistance");
		NativeFieldInfoPtr_defaultAIEnemyDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyDamage");
		NativeFieldInfoPtr_aiEnemyDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyDamage");
		NativeFieldInfoPtr_defaultAIEnemyFireDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyFireDamage");
		NativeFieldInfoPtr_aiEnemyFireDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyFireDamage");
		NativeFieldInfoPtr_defaultAIEnemyWaterDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyWaterDamage");
		NativeFieldInfoPtr_aiEnemyWaterDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyWaterDamage");
		NativeFieldInfoPtr_defaultAIEnemyEarthDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyEarthDamage");
		NativeFieldInfoPtr_aiEnemyEarthDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyEarthDamage");
		NativeFieldInfoPtr_defaultAIEnemyAirDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyAirDamage");
		NativeFieldInfoPtr_aiEnemyAirDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyAirDamage");
		NativeFieldInfoPtr_defaultAIEnemyLightDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyLightDamage");
		NativeFieldInfoPtr_aiEnemyLightDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyLightDamage");
		NativeFieldInfoPtr_defaultAIEnemyDarkDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyDarkDamage");
		NativeFieldInfoPtr_aiEnemyDarkDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyDarkDamage");
		NativeFieldInfoPtr_defaultAIEnemyCritChance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyCritChance");
		NativeFieldInfoPtr_aiEnemyCritChance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyCritChance");
		NativeFieldInfoPtr_defaultAIEnemyGemDrop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyGemDrop");
		NativeFieldInfoPtr_aiEnemyGemDrop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyGemDrop");
		NativeFieldInfoPtr_defaultAIEnemyXPGain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyXPGain");
		NativeFieldInfoPtr_aiEnemyXPGain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyXPGain");
		NativeFieldInfoPtr_defaultAIEnemyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "defaultAIEnemyName");
		NativeFieldInfoPtr_aiEnemyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, "aiEnemyName");
		NativeMethodInfoPtr_GetMaxHitPoints_Public_Static_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664150);
		NativeMethodInfoPtr_GetPhysicalDamage_Public_Static_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664151);
		NativeMethodInfoPtr_GetFireDamage_Public_Static_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664152);
		NativeMethodInfoPtr_GetWaterDamage_Public_Static_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664153);
		NativeMethodInfoPtr_GetEarthDamage_Public_Static_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664154);
		NativeMethodInfoPtr_GetAirDamage_Public_Static_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664155);
		NativeMethodInfoPtr_GetLightDamage_Public_Static_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664156);
		NativeMethodInfoPtr_GetDarkDamage_Public_Static_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664157);
		NativeMethodInfoPtr_GetName_Public_Static_String_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664158);
		NativeMethodInfoPtr_GrantsXP_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664159);
		NativeMethodInfoPtr_GetDefaultMaxHitPoints_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664160);
		NativeMethodInfoPtr_GetDefaultArmor_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664161);
		NativeMethodInfoPtr_GetDefaultFireResistance_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664162);
		NativeMethodInfoPtr_GetDefaultWaterResistance_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664163);
		NativeMethodInfoPtr_GetDefaultEarthResistance_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664164);
		NativeMethodInfoPtr_GetDefaultAirResistance_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664165);
		NativeMethodInfoPtr_GetDefaultLightResistance_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664166);
		NativeMethodInfoPtr_GetDefaultDarkResistance_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664167);
		NativeMethodInfoPtr_GetDefaultPhysicalDamage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664168);
		NativeMethodInfoPtr_GetDefaultFireDamage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664169);
		NativeMethodInfoPtr_GetDefaultWaterDamage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664170);
		NativeMethodInfoPtr_GetDefaultEarthDamage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664171);
		NativeMethodInfoPtr_GetDefaultAirDamage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664172);
		NativeMethodInfoPtr_GetDefaultLightDamage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664173);
		NativeMethodInfoPtr_GetDefaultDarkDamage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664174);
		NativeMethodInfoPtr_GetDefaultCritChance_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664175);
		NativeMethodInfoPtr_GetDefaultGemDrop_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664176);
		NativeMethodInfoPtr_GetDefaultXPGain_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664177);
		NativeMethodInfoPtr_GetDefaultName_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664178);
		NativeMethodInfoPtr_GetAIEnemyDefaultDirection_Public_Static_AIEnemyDirection_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664179);
		NativeMethodInfoPtr_GetSupportedAIEnemyDirections_Public_Static_Il2CppStructArray_1_AIEnemyDirection_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664180);
		NativeMethodInfoPtr_GetSupportedAIEnemyDirectionsIntArray_Public_Static_Il2CppStructArray_1_Int32_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664181);
		NativeMethodInfoPtr_ShouldShowAIEnemyInAISpawnerMenu_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664182);
		NativeMethodInfoPtr_GetAIEnemySpawnerSlotCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664183);
		NativeMethodInfoPtr_GetDamageModelKnockBackX_Public_Static_Single_AIDamageModelType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664184);
		NativeMethodInfoPtr_GetDamageModelKnockBackY_Public_Static_Single_AIDamageModelType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664185);
		NativeMethodInfoPtr_IsFlameBallGround_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664186);
		NativeMethodInfoPtr_IsFlameBallAir_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664187);
		NativeMethodInfoPtr_IsFlameBallCharging_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664188);
		NativeMethodInfoPtr_IsArmoredWalkerCharge_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664189);
		NativeMethodInfoPtr_IsRobeCaster_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664190);
		NativeMethodInfoPtr_IsTentacleShooter_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664191);
		NativeMethodInfoPtr_IsStaffCaster_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664192);
		NativeMethodInfoPtr_IsWraith_Public_Static_Boolean_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664193);
		NativeMethodInfoPtr_SetDefaultMaxHitPoints_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664194);
		NativeMethodInfoPtr_SetDefaultResistances_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664195);
		NativeMethodInfoPtr_SetDefaultDamages_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664196);
		NativeMethodInfoPtr_SetDefaultCritChance_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664197);
		NativeMethodInfoPtr_SetDefaultGemDrop_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664198);
		NativeMethodInfoPtr_SetDefaultXPGain_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664199);
		NativeMethodInfoPtr_SetDefaultName_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664200);
		NativeMethodInfoPtr_SetMaxHitPoints_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664201);
		NativeMethodInfoPtr_SetResistances_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664202);
		NativeMethodInfoPtr_SetDamages_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664203);
		NativeMethodInfoPtr_SetCritChance_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664204);
		NativeMethodInfoPtr_SetGemDrop_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664205);
		NativeMethodInfoPtr_SetXPGain_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664206);
		NativeMethodInfoPtr_SetName_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemyConfigData>.NativeClassPtr, 100664207);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 7273, RefRangeEnd = 7275, XrefRangeStart = 7269, XrefRangeEnd = 7273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetMaxHitPoints(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetMaxHitPoints_Public_Static_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7275, XrefRangeEnd = 7279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPhysicalDamage(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPhysicalDamage_Public_Static_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7279, XrefRangeEnd = 7283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetFireDamage(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetFireDamage_Public_Static_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7283, XrefRangeEnd = 7287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetWaterDamage(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWaterDamage_Public_Static_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7287, XrefRangeEnd = 7291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetEarthDamage(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetEarthDamage_Public_Static_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7291, XrefRangeEnd = 7295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetAirDamage(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAirDamage_Public_Static_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7295, XrefRangeEnd = 7299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetLightDamage(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLightDamage_Public_Static_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7299, XrefRangeEnd = 7303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDarkDamage(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDarkDamage_Public_Static_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7303, XrefRangeEnd = 7307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetName(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetName_Public_Static_String_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 7311, RefRangeEnd = 7314, XrefRangeStart = 7307, XrefRangeEnd = 7311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool GrantsXP(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GrantsXP_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7314, XrefRangeEnd = 7318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultMaxHitPoints()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultMaxHitPoints_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7318, XrefRangeEnd = 7322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultArmor()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultArmor_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7322, XrefRangeEnd = 7326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultFireResistance()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultFireResistance_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7326, XrefRangeEnd = 7330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultWaterResistance()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultWaterResistance_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7330, XrefRangeEnd = 7334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultEarthResistance()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultEarthResistance_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7334, XrefRangeEnd = 7338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultAirResistance()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultAirResistance_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7338, XrefRangeEnd = 7342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultLightResistance()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultLightResistance_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7342, XrefRangeEnd = 7346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultDarkResistance()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultDarkResistance_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7346, XrefRangeEnd = 7350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultPhysicalDamage()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultPhysicalDamage_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7350, XrefRangeEnd = 7354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultFireDamage()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultFireDamage_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7354, XrefRangeEnd = 7358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultWaterDamage()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultWaterDamage_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7358, XrefRangeEnd = 7362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultEarthDamage()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultEarthDamage_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7362, XrefRangeEnd = 7366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultAirDamage()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultAirDamage_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7366, XrefRangeEnd = 7370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultLightDamage()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultLightDamage_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7370, XrefRangeEnd = 7374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultDarkDamage()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultDarkDamage_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7374, XrefRangeEnd = 7378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultCritChance()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultCritChance_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7378, XrefRangeEnd = 7382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultGemDrop()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultGemDrop_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7382, XrefRangeEnd = 7386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetDefaultXPGain()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultXPGain_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7386, XrefRangeEnd = 7390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetDefaultName()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultName_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	public unsafe static AIEnemyDirection GetAIEnemyDefaultDirection(AIEnemyType aiEnemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyDefaultDirection_Public_Static_AIEnemyDirection_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyDirection*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7390, XrefRangeEnd = 7395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<AIEnemyDirection> GetSupportedAIEnemyDirections(AIEnemyType aiEnemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSupportedAIEnemyDirections_Public_Static_Il2CppStructArray_1_AIEnemyDirection_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<AIEnemyDirection>>(intPtr) : null;
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 7408, RefRangeEnd = 7410, XrefRangeStart = 7395, XrefRangeEnd = 7408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<int> GetSupportedAIEnemyDirectionsIntArray(AIEnemyType aiEnemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSupportedAIEnemyDirectionsIntArray_Public_Static_Il2CppStructArray_1_Int32_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7410, RefRangeEnd = 7411, XrefRangeStart = 7410, XrefRangeEnd = 7410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ShouldShowAIEnemyInAISpawnerMenu(AIEnemyType aiEnemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldShowAIEnemyInAISpawnerMenu_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7415, RefRangeEnd = 7416, XrefRangeStart = 7411, XrefRangeEnd = 7415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetAIEnemySpawnerSlotCount()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemySpawnerSlotCount_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float GetDamageModelKnockBackX(AIDamageModelType aiDamageModelType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiDamageModelType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDamageModelKnockBackX_Public_Static_Single_AIDamageModelType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float GetDamageModelKnockBackY(AIDamageModelType aiDamageModelType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiDamageModelType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDamageModelKnockBackY_Public_Static_Single_AIDamageModelType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsFlameBallGround(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFlameBallGround_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsFlameBallAir(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFlameBallAir_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsFlameBallCharging(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsFlameBallCharging_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsArmoredWalkerCharge(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsArmoredWalkerCharge_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsRobeCaster(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsRobeCaster_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsTentacleShooter(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsTentacleShooter_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsStaffCaster(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsStaffCaster_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsWraith(AIEnemyType enemyType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enemyType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWraith_Public_Static_Boolean_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7416, XrefRangeEnd = 7420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetDefaultMaxHitPoints(int hp)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&hp);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultMaxHitPoints_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7420, XrefRangeEnd = 7430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetDefaultResistances(int physical, int fire, int water, int earth, int air, int light, int dark)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = (nint)(&physical);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fire;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &water;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &earth;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &air;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &light;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &dark;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultResistances_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7430, XrefRangeEnd = 7440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetDefaultDamages(int physical, int fire, int water, int earth, int air, int light, int dark)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = (nint)(&physical);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fire;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &water;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &earth;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &air;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &light;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &dark;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultDamages_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7440, XrefRangeEnd = 7444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetDefaultCritChance(int critPercentage)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&critPercentage);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultCritChance_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7444, XrefRangeEnd = 7448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetDefaultGemDrop(int gems)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gems);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultGemDrop_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7448, XrefRangeEnd = 7452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetDefaultXPGain(int xp)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&xp);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultXPGain_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 7452, XrefRangeEnd = 7457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetDefaultName(string name)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDefaultName_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7461, RefRangeEnd = 7462, XrefRangeStart = 7457, XrefRangeEnd = 7461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetMaxHitPoints(int hp, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&hp);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetMaxHitPoints_Public_Static_Void_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7472, RefRangeEnd = 7473, XrefRangeStart = 7462, XrefRangeEnd = 7472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetResistances(int physical, int fire, int water, int earth, int air, int light, int dark, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&physical);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fire;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &water;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &earth;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &air;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &light;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &dark;
		*(int**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetResistances_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7483, RefRangeEnd = 7484, XrefRangeStart = 7473, XrefRangeEnd = 7483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetDamages(int physical, int fire, int water, int earth, int air, int light, int dark, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&physical);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &fire;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &water;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &earth;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &air;
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &light;
		*(int**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &dark;
		*(int**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDamages_Public_Static_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7488, RefRangeEnd = 7489, XrefRangeStart = 7484, XrefRangeEnd = 7488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetCritChance(int critPercentage, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&critPercentage);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetCritChance_Public_Static_Void_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7493, RefRangeEnd = 7494, XrefRangeStart = 7489, XrefRangeEnd = 7493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetGemDrop(int gems, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&gems);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetGemDrop_Public_Static_Void_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7498, RefRangeEnd = 7499, XrefRangeStart = 7494, XrefRangeEnd = 7498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetXPGain(int xp, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&xp);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetXPGain_Public_Static_Void_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7606, RefRangeEnd = 7607, XrefRangeStart = 7499, XrefRangeEnd = 7606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetName(string name, int index)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetName_Public_Static_Void_String_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AIEnemyConfigData(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
