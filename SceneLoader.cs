using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class SceneLoader : Il2CppSystem.Object
{
	[System.Serializable]
	[ObfuscatedName("SceneLoader+<>c")]
	public sealed class __c : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___9;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__26_0;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__29_0;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__33_0;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__33_1;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__33_2;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__33_3;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__34_0;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__37_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__HandleGetWorldError_b__26_0_Internal_Void_WorldJoinResult_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ReloadWorld_b__29_0_Internal_Void_WorldJoinResult_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_0_Internal_Void_WorldJoinResult_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_1_Internal_Void_WorldJoinResult_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_2_Internal_Void_WorldJoinResult_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_3_Internal_Void_WorldJoinResult_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__DynamicWorldJoinFailed_b__34_0_Internal_Void_WorldJoinResult_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__WorldToWorldTransitionWouldFail_b__37_0_Internal_Void_WorldJoinResult_0;

		public unsafe static __c __9
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<__c>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)_c));
			}
		}

		public unsafe static Il2CppSystem.Action<WorldJoinResult> __9__26_0
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__26_0, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__26_0, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<WorldJoinResult> __9__29_0
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__29_0, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<WorldJoinResult> __9__33_0
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__33_0, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<WorldJoinResult> __9__33_1
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__33_1, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__33_1, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<WorldJoinResult> __9__33_2
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__33_2, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__33_2, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<WorldJoinResult> __9__33_3
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__33_3, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__33_3, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<WorldJoinResult> __9__34_0
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__34_0, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__34_0, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<WorldJoinResult> __9__37_0
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__37_0, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__37_0, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		static __c()
		{
			Il2CppClassPointerStore<__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c>.NativeClassPtr);
			NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9");
			NativeFieldInfoPtr___9__26_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__26_0");
			NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__29_0");
			NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__33_0");
			NativeFieldInfoPtr___9__33_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__33_1");
			NativeFieldInfoPtr___9__33_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__33_2");
			NativeFieldInfoPtr___9__33_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__33_3");
			NativeFieldInfoPtr___9__34_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__34_0");
			NativeFieldInfoPtr___9__37_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__37_0");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676036);
			NativeMethodInfoPtr__HandleGetWorldError_b__26_0_Internal_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676037);
			NativeMethodInfoPtr__ReloadWorld_b__29_0_Internal_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676038);
			NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_0_Internal_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676039);
			NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_1_Internal_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676040);
			NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_2_Internal_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676041);
			NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_3_Internal_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676042);
			NativeMethodInfoPtr__DynamicWorldJoinFailed_b__34_0_Internal_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676043);
			NativeMethodInfoPtr__WorldToWorldTransitionWouldFail_b__37_0_Internal_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100676044);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __c()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192307, XrefRangeEnd = 192312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _HandleGetWorldError_b__26_0(WorldJoinResult r)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&r);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__HandleGetWorldError_b__26_0_Internal_Void_WorldJoinResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192312, XrefRangeEnd = 192323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _ReloadWorld_b__29_0(WorldJoinResult wjr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&wjr);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ReloadWorld_b__29_0_Internal_Void_WorldJoinResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192323, XrefRangeEnd = 192331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DynamicWorldJoinRetry_b__33_0(WorldJoinResult wrj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&wrj);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_0_Internal_Void_WorldJoinResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192331, XrefRangeEnd = 192337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DynamicWorldJoinRetry_b__33_1(WorldJoinResult wrjSuccess)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&wrjSuccess);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_1_Internal_Void_WorldJoinResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192337, XrefRangeEnd = 192347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DynamicWorldJoinRetry_b__33_2(WorldJoinResult wrj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&wrj);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_2_Internal_Void_WorldJoinResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192347, XrefRangeEnd = 192352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DynamicWorldJoinRetry_b__33_3(WorldJoinResult wrj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&wrj);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__DynamicWorldJoinRetry_b__33_3_Internal_Void_WorldJoinResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192352, XrefRangeEnd = 192367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DynamicWorldJoinFailed_b__34_0(WorldJoinResult wrj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&wrj);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__DynamicWorldJoinFailed_b__34_0_Internal_Void_WorldJoinResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192367, XrefRangeEnd = 192371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _WorldToWorldTransitionWouldFail_b__37_0(WorldJoinResult wrj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&wrj);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__WorldToWorldTransitionWouldFail_b__37_0_Internal_Void_WorldJoinResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public __c(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_worldSceneName;

	private static readonly System.IntPtr NativeFieldInfoPtr_characterCreationSceneName;

	private static readonly System.IntPtr NativeFieldInfoPtr_titleScreenSceneName;

	private static readonly System.IntPtr NativeFieldInfoPtr_mainMenuSceneName;

	private static readonly System.IntPtr NativeFieldInfoPtr_welcomeSceneName;

	private static readonly System.IntPtr NativeFieldInfoPtr_usedGroupPortalWorldName;

	private static readonly System.IntPtr NativeFieldInfoPtr_potentialNewTargetWorldId;

	private static readonly System.IntPtr NativeFieldInfoPtr_potentialNewTargetEntryPointId;

	private static readonly System.IntPtr NativeFieldInfoPtr_potentialNewTargetSuccessAction;

	private static readonly System.IntPtr NativeFieldInfoPtr_potentialNewTargetFailAction;

	private static readonly System.IntPtr NativeFieldInfoPtr_statusBeforeTransition;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldJoinTries;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldJoinSuccess;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldJoinRetry;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldJoinOn;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldBeingJoined;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldForGetWorldRetry;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldForGetWorldRetryTries;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldBeingJoinedEntryPoint;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldBeingJoinedFromMainMenu;

	private static readonly System.IntPtr NativeFieldInfoPtr_dynamicWorldBeingJoinedType;

	private static readonly System.IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetPotentialNewTargetWorldId_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GoToWelcomeScene_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HandleGetWorldError_Public_Static_Void_WorldJoinResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GoFromWorldToMainMenu_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GoFromMainMenuToWorld_Public_Static_Void_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReloadWorld_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckIfWeCanGoFromWorldToWorld_Public_Static_Void_String_String_Action_1_WorldJoinResult_Boolean_Action_1_WorldJoinResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckCustomEndPointItemWorldTransition_Public_Static_Void_WorldItemBase_String_Action_1_WorldJoinResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_JoinDynamicWorld_Public_Static_Void_String_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DynamicWorldJoinRetry_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DynamicWorldJoinFailed_Private_Static_Void_WorldJoinResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetDynamicWorldJoinValues_Public_Static_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WorldToWorldTransitionWouldBeOk_Private_Static_Void_WorldJoinResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WorldToWorldTransitionWouldFail_Private_Static_Void_WorldJoinResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearPotentialNewTargetValues_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GoFromWorldToWorld_Public_Static_Void_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReloadGame_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadTitleScene_Public_Static_Void_HardReconnectReason_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetWorldSuccess_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WorldJoinSuccess_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerJoinsAnotherWorld_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerLeftWorldForMainMenu_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AllowZestKitAnimationsClear_Public_Static_Void_0;

	public unsafe static string worldSceneName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_worldSceneName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_worldSceneName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string characterCreationSceneName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_characterCreationSceneName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_characterCreationSceneName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string titleScreenSceneName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_titleScreenSceneName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_titleScreenSceneName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string mainMenuSceneName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_mainMenuSceneName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_mainMenuSceneName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string welcomeSceneName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_welcomeSceneName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_welcomeSceneName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string usedGroupPortalWorldName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_usedGroupPortalWorldName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_usedGroupPortalWorldName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string potentialNewTargetWorldId
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potentialNewTargetWorldId, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potentialNewTargetWorldId, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string potentialNewTargetEntryPointId
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potentialNewTargetEntryPointId, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potentialNewTargetEntryPointId, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Il2CppSystem.Action<WorldJoinResult> potentialNewTargetSuccessAction
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potentialNewTargetSuccessAction, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potentialNewTargetSuccessAction, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
		}
	}

	public unsafe static Il2CppSystem.Action<WorldJoinResult> potentialNewTargetFailAction
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_potentialNewTargetFailAction, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<WorldJoinResult>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_potentialNewTargetFailAction, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
		}
	}

	public unsafe static PlayerConnectionStatus statusBeforeTransition
	{
		get
		{
			Unsafe.SkipInit(out PlayerConnectionStatus result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_statusBeforeTransition, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_statusBeforeTransition, (void*)(&playerConnectionStatus));
		}
	}

	public unsafe static int dynamicWorldJoinTries
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldJoinTries, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldJoinTries, (void*)(&num));
		}
	}

	public unsafe static bool dynamicWorldJoinSuccess
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldJoinSuccess, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldJoinSuccess, (void*)(&flag));
		}
	}

	public unsafe static bool dynamicWorldJoinRetry
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldJoinRetry, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldJoinRetry, (void*)(&flag));
		}
	}

	public unsafe static bool dynamicWorldJoinOn
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldJoinOn, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldJoinOn, (void*)(&flag));
		}
	}

	public unsafe static string dynamicWorldBeingJoined
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldBeingJoined, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldBeingJoined, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string dynamicWorldForGetWorldRetry
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldForGetWorldRetry, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldForGetWorldRetry, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static int dynamicWorldForGetWorldRetryTries
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldForGetWorldRetryTries, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldForGetWorldRetryTries, (void*)(&num));
		}
	}

	public unsafe static string dynamicWorldBeingJoinedEntryPoint
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldBeingJoinedEntryPoint, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldBeingJoinedEntryPoint, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static bool dynamicWorldBeingJoinedFromMainMenu
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldBeingJoinedFromMainMenu, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldBeingJoinedFromMainMenu, (void*)(&flag));
		}
	}

	public unsafe static WorldType dynamicWorldBeingJoinedType
	{
		get
		{
			Unsafe.SkipInit(out WorldType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_dynamicWorldBeingJoinedType, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_dynamicWorldBeingJoinedType, (void*)(&worldType));
		}
	}

	static SceneLoader()
	{
		Il2CppClassPointerStore<SceneLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SceneLoader");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr);
		NativeFieldInfoPtr_worldSceneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "worldSceneName");
		NativeFieldInfoPtr_characterCreationSceneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "characterCreationSceneName");
		NativeFieldInfoPtr_titleScreenSceneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "titleScreenSceneName");
		NativeFieldInfoPtr_mainMenuSceneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "mainMenuSceneName");
		NativeFieldInfoPtr_welcomeSceneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "welcomeSceneName");
		NativeFieldInfoPtr_usedGroupPortalWorldName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "usedGroupPortalWorldName");
		NativeFieldInfoPtr_potentialNewTargetWorldId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "potentialNewTargetWorldId");
		NativeFieldInfoPtr_potentialNewTargetEntryPointId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "potentialNewTargetEntryPointId");
		NativeFieldInfoPtr_potentialNewTargetSuccessAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "potentialNewTargetSuccessAction");
		NativeFieldInfoPtr_potentialNewTargetFailAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "potentialNewTargetFailAction");
		NativeFieldInfoPtr_statusBeforeTransition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "statusBeforeTransition");
		NativeFieldInfoPtr_dynamicWorldJoinTries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldJoinTries");
		NativeFieldInfoPtr_dynamicWorldJoinSuccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldJoinSuccess");
		NativeFieldInfoPtr_dynamicWorldJoinRetry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldJoinRetry");
		NativeFieldInfoPtr_dynamicWorldJoinOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldJoinOn");
		NativeFieldInfoPtr_dynamicWorldBeingJoined = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldBeingJoined");
		NativeFieldInfoPtr_dynamicWorldForGetWorldRetry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldForGetWorldRetry");
		NativeFieldInfoPtr_dynamicWorldForGetWorldRetryTries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldForGetWorldRetryTries");
		NativeFieldInfoPtr_dynamicWorldBeingJoinedEntryPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldBeingJoinedEntryPoint");
		NativeFieldInfoPtr_dynamicWorldBeingJoinedFromMainMenu = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldBeingJoinedFromMainMenu");
		NativeFieldInfoPtr_dynamicWorldBeingJoinedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, "dynamicWorldBeingJoinedType");
		NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676010);
		NativeMethodInfoPtr_GetPotentialNewTargetWorldId_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676011);
		NativeMethodInfoPtr_GoToWelcomeScene_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676012);
		NativeMethodInfoPtr_HandleGetWorldError_Public_Static_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676013);
		NativeMethodInfoPtr_GoFromWorldToMainMenu_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676014);
		NativeMethodInfoPtr_GoFromMainMenuToWorld_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676015);
		NativeMethodInfoPtr_ReloadWorld_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676016);
		NativeMethodInfoPtr_CheckIfWeCanGoFromWorldToWorld_Public_Static_Void_String_String_Action_1_WorldJoinResult_Boolean_Action_1_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676017);
		NativeMethodInfoPtr_CheckCustomEndPointItemWorldTransition_Public_Static_Void_WorldItemBase_String_Action_1_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676018);
		NativeMethodInfoPtr_JoinDynamicWorld_Public_Static_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676019);
		NativeMethodInfoPtr_DynamicWorldJoinRetry_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676020);
		NativeMethodInfoPtr_DynamicWorldJoinFailed_Private_Static_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676021);
		NativeMethodInfoPtr_ResetDynamicWorldJoinValues_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676022);
		NativeMethodInfoPtr_WorldToWorldTransitionWouldBeOk_Private_Static_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676023);
		NativeMethodInfoPtr_WorldToWorldTransitionWouldFail_Private_Static_Void_WorldJoinResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676024);
		NativeMethodInfoPtr_ClearPotentialNewTargetValues_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676025);
		NativeMethodInfoPtr_GoFromWorldToWorld_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676026);
		NativeMethodInfoPtr_ReloadGame_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676027);
		NativeMethodInfoPtr_LoadTitleScene_Public_Static_Void_HardReconnectReason_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676028);
		NativeMethodInfoPtr_GetWorldSuccess_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676029);
		NativeMethodInfoPtr_WorldJoinSuccess_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676030);
		NativeMethodInfoPtr_PlayerJoinsAnotherWorld_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676031);
		NativeMethodInfoPtr_PlayerLeftWorldForMainMenu_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676032);
		NativeMethodInfoPtr_AllowZestKitAnimationsClear_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneLoader>.NativeClassPtr, 100676033);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192371, XrefRangeEnd = 192403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Init()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 192403, XrefRangeEnd = 192407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetPotentialNewTargetWorldId()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPotentialNewTargetWorldId_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 192455, RefRangeEnd = 192457, XrefRangeStart = 192407, XrefRangeEnd = 192455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GoToWelcomeScene()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GoToWelcomeScene_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 192529, RefRangeEnd = 192534, XrefRangeStart = 192457, XrefRangeEnd = 192529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void HandleGetWorldError(WorldJoinResult wrj)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wrj);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HandleGetWorldError_Public_Static_Void_WorldJoinResult_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 192591, RefRangeEnd = 192602, XrefRangeStart = 192534, XrefRangeEnd = 192591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GoFromWorldToMainMenu()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GoFromWorldToMainMenu_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 192723, RefRangeEnd = 192726, XrefRangeStart = 192602, XrefRangeEnd = 192723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GoFromMainMenuToWorld(string newWorld, string entryPointID = "")
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newWorld);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(entryPointID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GoFromMainMenuToWorld_Public_Static_Void_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 192755, RefRangeEnd = 192757, XrefRangeStart = 192726, XrefRangeEnd = 192755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReloadWorld()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReloadWorld_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(29)]
	[CachedScanResults(RefRangeStart = 192813, RefRangeEnd = 192842, XrefRangeStart = 192757, XrefRangeEnd = 192813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CheckIfWeCanGoFromWorldToWorld(string newWorld, string entryPointID, Il2CppSystem.Action<WorldJoinResult> doOnFail, bool isSpecialWorld = false, Il2CppSystem.Action<WorldJoinResult> doOnSuccess = null)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newWorld);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(entryPointID);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)doOnFail);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &isSpecialWorld;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)doOnSuccess);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckIfWeCanGoFromWorldToWorld_Public_Static_Void_String_String_Action_1_WorldJoinResult_Boolean_Action_1_WorldJoinResult_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 192898, RefRangeEnd = 192901, XrefRangeStart = 192842, XrefRangeEnd = 192898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CheckCustomEndPointItemWorldTransition(WorldItemBase customEndPointItem, string entryPointID, Il2CppSystem.Action<WorldJoinResult> doOnFail)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)customEndPointItem);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(entryPointID);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)doOnFail);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckCustomEndPointItemWorldTransition_Public_Static_Void_WorldItemBase_String_Action_1_WorldJoinResult_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 192963, RefRangeEnd = 192966, XrefRangeStart = 192901, XrefRangeEnd = 192963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void JoinDynamicWorld(string worldName, string entryPoint, bool fromMainMenu)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(worldName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(entryPoint);
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &fromMainMenu;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_JoinDynamicWorld_Public_Static_Void_String_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 193028, RefRangeEnd = 193030, XrefRangeStart = 192966, XrefRangeEnd = 193028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void DynamicWorldJoinRetry()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DynamicWorldJoinRetry_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 193089, RefRangeEnd = 193091, XrefRangeStart = 193030, XrefRangeEnd = 193089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void DynamicWorldJoinFailed(WorldJoinResult joinResult = WorldJoinResult.WorldUnavailable)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&joinResult);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DynamicWorldJoinFailed_Private_Static_Void_WorldJoinResult_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 193110, RefRangeEnd = 193119, XrefRangeStart = 193091, XrefRangeEnd = 193110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ResetDynamicWorldJoinValues(bool resetAll = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&resetAll);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetDynamicWorldJoinValues_Public_Static_Void_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 193119, XrefRangeEnd = 193139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void WorldToWorldTransitionWouldBeOk(WorldJoinResult worldJoinResult)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldJoinResult);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WorldToWorldTransitionWouldBeOk_Private_Static_Void_WorldJoinResult_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 193139, XrefRangeEnd = 193256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void WorldToWorldTransitionWouldFail(WorldJoinResult worldJoinResult)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&worldJoinResult);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WorldToWorldTransitionWouldFail_Private_Static_Void_WorldJoinResult_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(31)]
	[CachedScanResults(RefRangeStart = 193275, RefRangeEnd = 193306, XrefRangeStart = 193256, XrefRangeEnd = 193275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearPotentialNewTargetValues()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearPotentialNewTargetValues_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 193361, RefRangeEnd = 193363, XrefRangeStart = 193306, XrefRangeEnd = 193361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GoFromWorldToWorld(string newWorld, string entryPointID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newWorld);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(entryPointID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GoFromWorldToWorld_Public_Static_Void_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 193393, RefRangeEnd = 193406, XrefRangeStart = 193363, XrefRangeEnd = 193393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReloadGame()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReloadGame_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 193480, RefRangeEnd = 193499, XrefRangeStart = 193406, XrefRangeEnd = 193480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void LoadTitleScene(HardReconnectReason reason, int reasonParam = -1)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&reason);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &reasonParam;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadTitleScene_Public_Static_Void_HardReconnectReason_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GetWorldSuccess()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWorldSuccess_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 193499, XrefRangeEnd = 193506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void WorldJoinSuccess()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WorldJoinSuccess_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 193571, RefRangeEnd = 193572, XrefRangeStart = 193506, XrefRangeEnd = 193571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayerJoinsAnotherWorld()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerJoinsAnotherWorld_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 193622, RefRangeEnd = 193624, XrefRangeStart = 193572, XrefRangeEnd = 193622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayerLeftWorldForMainMenu()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerLeftWorldForMainMenu_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 193624, XrefRangeEnd = 193628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AllowZestKitAnimationsClear()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AllowZestKitAnimationsClear_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SceneLoader(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
