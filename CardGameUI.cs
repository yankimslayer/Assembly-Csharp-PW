using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;
using Prime31.ZestKit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardGameUI : BaseMenuUI
{
	public sealed class CardMessage : Il2CppSystem.ValueType
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_cardMessageType;

		private static readonly System.IntPtr NativeFieldInfoPtr_delayTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_collectionCardData1;

		private static readonly System.IntPtr NativeFieldInfoPtr_collectionCardData2;

		private static readonly System.IntPtr NativeFieldInfoPtr_string1;

		private static readonly System.IntPtr NativeFieldInfoPtr_int1;

		private static readonly System.IntPtr NativeFieldInfoPtr_move;

		private static readonly System.IntPtr NativeFieldInfoPtr_gameType;

		private static readonly System.IntPtr NativeFieldInfoPtr_deckType;

		private static readonly System.IntPtr NativeFieldInfoPtr_startState;

		private static readonly System.IntPtr NativeFieldInfoPtr_players;

		private static readonly System.IntPtr NativeFieldInfoPtr_startingPlayer;

		private static readonly System.IntPtr NativeFieldInfoPtr_gameID;

		private static readonly System.IntPtr NativeFieldInfoPtr_flag;

		public unsafe CardMessageType cardMessageType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardMessageType);
				return *(CardMessageType*)num;
			}
			set
			{
				*(CardMessageType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardMessageType)) = cardMessageType;
			}
		}

		public unsafe float delayTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayTime);
				return *(float*)num;
			}
			set
			{
				*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_delayTime)) = num;
			}
		}

		public unsafe CardConfigData.CollectionCardData collectionCardData1
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectionCardData1);
				return *(CardConfigData.CollectionCardData*)num;
			}
			set
			{
				*(CardConfigData.CollectionCardData*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectionCardData1)) = collectionCardData;
			}
		}

		public unsafe CardConfigData.CollectionCardData collectionCardData2
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectionCardData2);
				return *(CardConfigData.CollectionCardData*)num;
			}
			set
			{
				*(CardConfigData.CollectionCardData*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_collectionCardData2)) = collectionCardData;
			}
		}

		public unsafe string string1
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_string1);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_string1)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe int int1
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_int1);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_int1)) = num;
			}
		}

		public unsafe MultiplayerMinigameUtility.MultiplayerCardGameStatus.Move move
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_move);
				return new MultiplayerMinigameUtility.MultiplayerCardGameStatus.Move(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MultiplayerMinigameUtility.MultiplayerCardGameStatus.Move>.NativeClassPtr, (System.IntPtr)num));
			}
			set
			{
				// IL cpblk instruction
				Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_move), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)move)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MultiplayerMinigameUtility.MultiplayerCardGameStatus.Move>.NativeClassPtr, ref *(uint*)null));
			}
		}

		public unsafe MultiplayerMinigameType gameType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gameType);
				return *(MultiplayerMinigameType*)num;
			}
			set
			{
				*(MultiplayerMinigameType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gameType)) = multiplayerMinigameType;
			}
		}

		public unsafe CardDeckType deckType
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckType);
				return *(CardDeckType*)num;
			}
			set
			{
				*(CardDeckType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_deckType)) = cardDeckType;
			}
		}

		public unsafe MultiplayerMinigameUtility.MultiplayerMinigameState startState
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startState);
				return *(MultiplayerMinigameUtility.MultiplayerMinigameState*)num;
			}
			set
			{
				*(MultiplayerMinigameUtility.MultiplayerMinigameState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startState)) = multiplayerMinigameState;
			}
		}

		public unsafe List<string> players
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_players);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_players)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe string startingPlayer
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startingPlayer);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startingPlayer)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe string gameID
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gameID);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gameID)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe bool flag
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_flag);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_flag)) = flag;
			}
		}

		static CardMessage()
		{
			Il2CppClassPointerStore<CardMessage>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "CardMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardMessage>.NativeClassPtr);
			NativeFieldInfoPtr_cardMessageType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "cardMessageType");
			NativeFieldInfoPtr_delayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "delayTime");
			NativeFieldInfoPtr_collectionCardData1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "collectionCardData1");
			NativeFieldInfoPtr_collectionCardData2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "collectionCardData2");
			NativeFieldInfoPtr_string1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "string1");
			NativeFieldInfoPtr_int1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "int1");
			NativeFieldInfoPtr_move = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "move");
			NativeFieldInfoPtr_gameType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "gameType");
			NativeFieldInfoPtr_deckType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "deckType");
			NativeFieldInfoPtr_startState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "startState");
			NativeFieldInfoPtr_players = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "players");
			NativeFieldInfoPtr_startingPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "startingPlayer");
			NativeFieldInfoPtr_gameID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "gameID");
			NativeFieldInfoPtr_flag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, "flag");
		}

		public CardMessage(System.IntPtr pointer)
			: base(pointer)
		{
		}

		public CardMessage()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardMessage>.NativeClassPtr))
		{
		}
	}

	public enum CardMessageType
	{
		None,
		MultiplayerMiniGameCardDrawPlayer,
		MultiplayerMiniGameCardDrawOpponent,
		MultiplayerMiniGameCardDrawFail,
		EndTurnConfirmed,
		EndTurnWaitAnimationEnd,
		MoveConfirmedPlayer,
		MoveConfirmedOpponent,
		MoveConfirmedAIOpponent,
		MoveFailed,
		GameEnded,
		GenericWait,
		OpponentHandToBoard,
		AIOpponentWaitAfterMoveConfirmed,
		RunStartGame,
		OnMoveConfirmed,
		RunStartGameTurnWaitAnimationEnd,
		BoardAnimationsWait,
		WaitPlayerHandToBoardAnimationEnd,
		MultiplayerMiniGameCardDiscardHandPlayer,
		MultiplayerMiniGameCardDiscardHandOpponent,
		MultiplayerMiniGameCardDiscardHandFail,
		WaitPlayerHandToDiscardAnimationEnd,
		WaitOpponentHandToDiscardAnimationEnd,
		MultiplayerMiniGameCardDiscardEffectPlayer,
		MultiplayerMiniGameCardDiscardEffectOpponent,
		MultiplayerMiniGameCardDiscardEffectFail,
		WaitPlayerEffectToDiscardAnimationEnd,
		WaitOpponentEffectToDiscardAnimationEnd
	}

	[System.Serializable]
	[ObfuscatedName("CardGameUI+<>c")]
	public sealed class __c : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___9;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__328_0;

		private static readonly System.IntPtr NativeFieldInfoPtr___9__329_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__DoHideAnimation_b__328_0_Internal_Void_ITween_1_Vector3_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__DoShowAnimation_b__329_0_Internal_Void_ITween_1_Vector3_0;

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

		public unsafe static Il2CppSystem.Action<ITween<Vector3>> __9__328_0
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__328_0, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<ITween<Vector3>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__328_0, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		public unsafe static Il2CppSystem.Action<ITween<Vector3>> __9__329_0
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr___9__329_0, (void*)(&intPtr));
				System.IntPtr intPtr2 = intPtr;
				return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Action<ITween<Vector3>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr___9__329_0, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)action));
			}
		}

		static __c()
		{
			Il2CppClassPointerStore<__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c>.NativeClassPtr);
			NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9");
			NativeFieldInfoPtr___9__328_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__328_0");
			NativeFieldInfoPtr___9__329_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c>.NativeClassPtr, "<>9__329_0");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100688728);
			NativeMethodInfoPtr__DoHideAnimation_b__328_0_Internal_Void_ITween_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100688729);
			NativeMethodInfoPtr__DoShowAnimation_b__329_0_Internal_Void_ITween_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c>.NativeClassPtr, 100688730);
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
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461526, XrefRangeEnd = 461534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DoHideAnimation_b__328_0(ITween<Vector3> tween)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tween);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__DoHideAnimation_b__328_0_Internal_Void_ITween_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461534, XrefRangeEnd = 461543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DoShowAnimation_b__329_0(ITween<Vector3> tween)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tween);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__DoShowAnimation_b__329_0_Internal_Void_ITween_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public __c(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[ObfuscatedName("CardGameUI+<>c__DisplayClass338_0")]
	public sealed class __c__DisplayClass338_0 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_cardGameObject;

		private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr__RunStartGame_b__0_Internal_Void_0;

		public unsafe GameObject cardGameObject
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameObject);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
			}
		}

		public unsafe CardGameUI __4__this
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameUI>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameUI));
			}
		}

		static __c__DisplayClass338_0()
		{
			Il2CppClassPointerStore<__c__DisplayClass338_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "<>c__DisplayClass338_0");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__c__DisplayClass338_0>.NativeClassPtr);
			NativeFieldInfoPtr_cardGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass338_0>.NativeClassPtr, "cardGameObject");
			NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__c__DisplayClass338_0>.NativeClassPtr, "<>4__this");
			NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass338_0>.NativeClassPtr, 100688731);
			NativeMethodInfoPtr__RunStartGame_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__c__DisplayClass338_0>.NativeClassPtr, 100688732);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __c__DisplayClass338_0()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__c__DisplayClass338_0>.NativeClassPtr))
		{
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461543, XrefRangeEnd = 461548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _RunStartGame_b__0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__RunStartGame_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public __c__DisplayClass338_0(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[ObfuscatedName("CardGameUI+<DoHideAnimation>d__328")]
	public sealed class _DoHideAnimation_d__328 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

		private static readonly System.IntPtr NativeFieldInfoPtr___2__current;

		private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

		private static readonly System.IntPtr NativeFieldInfoPtr_doInstant;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		public unsafe int __1__state
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state)) = num;
			}
		}

		public unsafe Il2CppSystem.Object __2__current
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
			}
		}

		public unsafe CardGameUI __4__this
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameUI>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameUI));
			}
		}

		public unsafe bool doInstant
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doInstant);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doInstant)) = flag;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		static _DoHideAnimation_d__328()
		{
			Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "<DoHideAnimation>d__328");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr);
			NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, "<>1__state");
			NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, "<>2__current");
			NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, "<>4__this");
			NativeFieldInfoPtr_doInstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, "doInstant");
			NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, 100688733);
			NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, 100688734);
			NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, 100688735);
			NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, 100688736);
			NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, 100688737);
			NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr, 100688738);
		}

		[CallerCount(0)]
		public unsafe _DoHideAnimation_d__328(int _003C_003E1__state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_DoHideAnimation_d__328>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&_003C_003E1__state);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461548, XrefRangeEnd = 461574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461574, XrefRangeEnd = 461579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public _DoHideAnimation_d__328(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[ObfuscatedName("CardGameUI+<DoShowAnimation>d__329")]
	public sealed class _DoShowAnimation_d__329 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

		private static readonly System.IntPtr NativeFieldInfoPtr___2__current;

		private static readonly System.IntPtr NativeFieldInfoPtr___4__this;

		private static readonly System.IntPtr NativeFieldInfoPtr_doInstant;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		public unsafe int __1__state
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state)) = num;
			}
		}

		public unsafe Il2CppSystem.Object __2__current
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
			}
		}

		public unsafe CardGameUI __4__this
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameUI>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___4__this)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameUI));
			}
		}

		public unsafe bool doInstant
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doInstant);
				return *(bool*)num;
			}
			set
			{
				*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_doInstant)) = flag;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		static _DoShowAnimation_d__329()
		{
			Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "<DoShowAnimation>d__329");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr);
			NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, "<>1__state");
			NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, "<>2__current");
			NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, "<>4__this");
			NativeFieldInfoPtr_doInstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, "doInstant");
			NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, 100688739);
			NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, 100688740);
			NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, 100688741);
			NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, 100688742);
			NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, 100688743);
			NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr, 100688744);
		}

		[CallerCount(0)]
		public unsafe _DoShowAnimation_d__329(int _003C_003E1__state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_DoShowAnimation_d__329>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&_003C_003E1__state);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461579, XrefRangeEnd = 461589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461589, XrefRangeEnd = 461594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public _DoShowAnimation_d__329(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	[ObfuscatedName("CardGameUI+<WaitTODORematchAI>d__450")]
	public sealed class _WaitTODORematchAI_d__450 : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr___1__state;

		private static readonly System.IntPtr NativeFieldInfoPtr___2__current;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		public unsafe int __1__state
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___1__state)) = num;
			}
		}

		public unsafe Il2CppSystem.Object __2__current
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr___2__current)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		public unsafe virtual Il2CppSystem.Object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 3802, RefRangeEnd = 3806, XrefRangeStart = 3802, XrefRangeEnd = 3806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
			}
		}

		static _WaitTODORematchAI_d__450()
		{
			Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "<WaitTODORematchAI>d__450");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr);
			NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr, "<>1__state");
			NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr, "<>2__current");
			NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr, 100688745);
			NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr, 100688746);
			NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr, 100688747);
			NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr, 100688748);
			NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr, 100688749);
			NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr, 100688750);
		}

		[CallerCount(0)]
		public unsafe _WaitTODORematchAI_d__450(int _003C_003E1__state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<_WaitTODORematchAI_d__450>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&_003C_003E1__state);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461594, XrefRangeEnd = 461604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461604, XrefRangeEnd = 461609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		public _WaitTODORematchAI_d__450(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_cardPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_duelPrefab;

	private static readonly System.IntPtr NativeFieldInfoPtr_myRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerExitButtonWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRematchButtonWrapperWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerStakesWonWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsLeaguesWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsLastLeagueWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsLeagueReachWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsLastLeagueReachWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerScaleWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBlackVeilRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBackgroundTopRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBackgroundBottomRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerExitButtonWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerNameLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerCapturedCardsLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerCapturedCardsOpponentCountLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerCapturedCardsPlayerCountLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerStakesWonLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerByteCoinLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsHeaderLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentDustBonusHeaderLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentDustBonusLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsHeaderLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentTotalPointsLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLastLeagueTotalPointsLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLeagueReachHeaderLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLeagueReachBonusLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLastLeagueReachHeaderLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLastLeagueReachBonusLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWinningStreakHeaderLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWinningStreakPointsLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpHeaderLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpRankLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpTierNumberLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerInfoLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerExitButtonLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRematchExitButtonLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRematchButtonLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRematchButton;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_defeatParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_defeatUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLeagueReachParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLeagueReachUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLastLeagueReachParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLastLeagueReachUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakWin1ParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakWin1UIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakWin2ParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakWin2UIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakWin3ParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakWin3UIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakLose1ParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakLose1UIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakLose2ParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakLose2UIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakLose3ParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakLose3UIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakBonusParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentWinningStreakBonusUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerLegendTierUpParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerLegendTierUpUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsProgressbar;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBordersLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBordersRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRibbonLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRibbonMiddleImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRibbonRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBackgroundTopImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBackgroundBottomImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTextBackgroundLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTextBackgroundRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTextDecoLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTextDecoRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBackgroundImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerFlareTopImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerFlareBottomImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerCapturedCardsBackgroundLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerCapturedCardsBackgroundRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerCapturedCardsOpponentCardsImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerCapturedCardsPlayerCardsImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerCapturedCardsDividerImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsBackgroundLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsBackgroundRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsPointsTrophyImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsStreakTrophyImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentRewardsDustImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsBarBackgroundImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsBarFillImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsLastBarBackgroundImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsLastBarFillImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsLeftLeagueIconImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsRightLeagueIconImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentPointsLastLeagueIconImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLeagueReachDustIconImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTournamentLastLeagueReachDustIconImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpLeftBGImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerRankUpRightBGImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWinningStreakTrophyImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWinningStreakCheckbox1Image;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWinningStreakCheckbox2Image;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWinningStreakCheckbox3Image;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWinningStreakSelectedSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerWinningStreakUnselectedSprite;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerFlareColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_defeatFlareColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerNamePlayerTextMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerNameOpponentTextMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerPlayerTextMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerOpponentTextMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTextBackgroundPlayerMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerTextBackgroundOpponentMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBackgroundPlayerMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBackgroundOpponentMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameWinnerAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerScaleWrapperAnchoredPositionPVP;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerScaleWrapperAnchoredPositionTournament;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerExitButtonWrapperAnchoredPositionPVP;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerExitButtonWrapperAnchoredPositionTournament;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerInfoLabelAnchoredPositionPVP;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerInfoLabelAnchoredPositionTournament;

	private static readonly System.IntPtr NativeFieldInfoPtr_spectatorWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_spectatorAmountLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBodyExpressionsWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBodyExpressionsButtonImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBodyExpressionsHideOrShowButtonImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBodyExpressionsHideOrShowLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_endTurnButtonWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_endTurnScaleWrapper;

	private static readonly System.IntPtr NativeFieldInfoPtr_endTurnLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_exitWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_grayMaterial;

	private static readonly System.IntPtr NativeFieldInfoPtr_blackVeilForCardsImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHandCards;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHandAndDeckWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHandRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHandCardsWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckCardImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckShadowImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckAmountBackgroundImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckAmountWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckAmountLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHighlightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerOverlayImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerBackgroundImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerRankWrapper;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerRankLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerRankRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerRankTierLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerNameLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerNumericTimerWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerNumericTimerImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerNumericTimerLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerNumericTimerParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerNumericTimerUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerTimerImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerTimerProgressbar;

	private static readonly System.IntPtr NativeFieldInfoPtr_drawFromPlayerDeckTargetPointRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerEffectAndDiscardWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerEffectCardBackgroundRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDiscardCardBackgroundRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerEffectImpactParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerEffectImpactUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActionImpactParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerActionImpactUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerEffectCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDiscardCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDiscardBelowCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHandCards;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHandAndDeckWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHandRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHandCardsWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDeckRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_capturedCardsWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_capturedCardsOpponentLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_capturedCardsPlayerLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDeckCardImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDeckShadowImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDeckAmountBackgroundImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDeckAmountWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDeckAmountLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHighlightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentOverlayImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentBackgroundImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentRankWrapper;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentRankLeftImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentRankRightImage;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentRankTierLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentNameLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentNumericTimerWrapperRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentNumericTimerImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentNumericTimerLabel;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentNumericTimerParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentNumericTimerUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentTimerImages;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentTimerProgressbar;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentEffectAndDiscardWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentEffectCardBackgroundRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDiscardCardBackgroundRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentEffectImpactParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentEffectImpactUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentActionImpactParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentActionImpactUIParticleSystems;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentEffectCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDiscardCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDiscardBelowCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_timerProgressBarNormalColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_timerProgressBarWarningColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_timerProgressBarEndingColor;

	private static readonly System.IntPtr NativeFieldInfoPtr_drawFromPlayerDeckCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_handToBoardPlayerCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_effectToDiscardPlayerCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckToDiscardCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_drawFromOpponentDeckCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_handToBoardOpponentCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_effectToDiscardOpponentCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDeckToDiscardCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_zoomCardGameCard;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameEndTurnHighlightAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameBoardGameStartAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerCardGameHandAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentCardGameHandAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameTurnAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerCardGameNumericTimerAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentCardGameNumericTimerAnimation;

	private static readonly System.IntPtr NativeFieldInfoPtr_numericTimerSecondsHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardDecoBasicWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardDecoAdvancedWrapperGameObject;

	private static readonly System.IntPtr NativeFieldInfoPtr_middleRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_backgroundRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardBackgroundRectTransform;

	private static readonly System.IntPtr NativeFieldInfoPtr_topGroup;

	private static readonly System.IntPtr NativeFieldInfoPtr_bottomGroup;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardCards;

	private static readonly System.IntPtr NativeFieldInfoPtr_winnerBorder;

	private static readonly System.IntPtr NativeFieldInfoPtr_loserBorder;

	private static readonly System.IntPtr NativeFieldInfoPtr_isUIActive;

	private static readonly System.IntPtr NativeFieldInfoPtr_hiddenScale;

	private static readonly System.IntPtr NativeFieldInfoPtr_visibleScale;

	private static readonly System.IntPtr NativeFieldInfoPtr_alphaTweens;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardScaleUITween;

	private static readonly System.IntPtr NativeFieldInfoPtr_topGroupTween;

	private static readonly System.IntPtr NativeFieldInfoPtr_bottomGroupTween;

	private static readonly System.IntPtr NativeFieldInfoPtr_gameStatus;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardWidthStart;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardWidthBasic;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardWidthAdvanced;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardBackgroundWidthBasic;

	private static readonly System.IntPtr NativeFieldInfoPtr_boardBackgroundWidthAdvanced;

	private static readonly System.IntPtr NativeFieldInfoPtr_handWidthBasic;

	private static readonly System.IntPtr NativeFieldInfoPtr_handWidthAdvanced;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionStart;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionBasic;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionAdvanced;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionStart;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionBasic;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionAdvanced;

	private static readonly System.IntPtr NativeFieldInfoPtr_capturedCardsWrapperAnchoredPositionBasic;

	private static readonly System.IntPtr NativeFieldInfoPtr_capturedCardsWrapperAnchoredPositionAdvanced;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerExitWrapperAnchoredPositionBasic;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerExitWrapperAnchoredPositionAdvanced;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerCardBack;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentCardBack;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentDeckCardsCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckCardsCount;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentHandCardsAmount;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerHandCardsData;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingMoveConfirmedCardData;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingMoveConfirmedAnotherCardData;

	private static readonly System.IntPtr NativeFieldInfoPtr_selectedCardIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingMoveConfirmedselectedCardIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastCardBoardSlotIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForMoveConfirmation;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForPlayerNextRealTurn;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForDrawFromPlayerDeckAnimationEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForDrawFromOpponentDeckAnimationEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForPlayerHandToBoardAnimationEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForOpponentHandToBoardAnimationEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForBoardGameStartAnimationEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForPlayerEffectToDiscardAnimationEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_waitingForOpponentEffectToDiscardAnimationEnd;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameDuelAnimations;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentCardGameDuelAnimationIndex;

	private static readonly System.IntPtr NativeFieldInfoPtr_colorHelper;

	private static readonly System.IntPtr NativeFieldInfoPtr_turnTimerOffset;

	private static readonly System.IntPtr NativeFieldInfoPtr_isEndTurnCalled;

	private static readonly System.IntPtr NativeFieldInfoPtr_hasGameEndedOnServer;

	private static readonly System.IntPtr NativeFieldInfoPtr_duelScale;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardSizeMultiplier;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardWidth;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardHeight;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardsSpacingBoard;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardsSpacingHand;

	private static readonly System.IntPtr NativeFieldInfoPtr_stakesResult;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentTotalPointsBeforeCurrentGame;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentGamePoints;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentWinningStreakPoints;

	private static readonly System.IntPtr NativeFieldInfoPtr_tournamentWinningStreakBeforeCurrentGame;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameSkillLevelBeforeCurrentGame;

	private static readonly System.IntPtr NativeFieldInfoPtr_rematchPending;

	private static readonly System.IntPtr NativeFieldInfoPtr_leaveWorldAfterGame;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastWinningStreak;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentWinningStreak;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastCardLeague;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentCardLeague;

	private static readonly System.IntPtr NativeFieldInfoPtr_playerRenderingForUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentRenderingForUI;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardMessagesQueue;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentCardMessage;

	private static readonly System.IntPtr NativeFieldInfoPtr_cardGameCardBetweenZoomAnimation;

	private static readonly System.IntPtr NativeMethodInfoPtr_FindOwnComponents_Protected_Virtual_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetupMenu_Protected_Virtual_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardWidth_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardHeight_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardSpacingHand_Public_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetVisibleScale_Public_Static_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLocalizedTexts_Protected_Virtual_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoVisualRefresh_Public_Virtual_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesMenuNeedBlackVeil_Public_Virtual_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoHideAnimation_Protected_Virtual_IEnumerator_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoShowAnimation_Protected_Virtual_IEnumerator_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DefaultUIAnimation_Private_Void_Vector3_MenuTweenState_Boolean_Action_1_ITween_1_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UseAlphaTweens_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HideCompleted_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowCompleted_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetGameStatus_Public_Static_MultiplayerCardGameStatus_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsUIActive_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetIsUIActive_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StartGame_Public_Static_Void_MultiplayerMinigameType_MultiplayerMinigameState_List_1_String_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RunStartGame_Private_Void_MultiplayerMinigameType_CardDeckType_MultiplayerMinigameState_List_1_String_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerCancelledGame_Public_Static_Void_MultiplayerMinigameExitReason_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StopGame_Public_Static_Void_MultiplayerMinigameExitReason_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RunStopGame_Private_Void_MultiplayerMinigameExitReason_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StopAllTweens_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClosePopup_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ForceExit_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ExitGame_Private_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearValues_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearAnimationValues_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RematchRequestReceived_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HidePlayerSelection_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetImageAlphaToZero_Private_Void_Image_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearBoard_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetOpponentCards_Public_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DrawFromOpponentDeck_Private_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GrayOutOpponentDeckIfNeeded_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerCards_Public_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DrawFromOwnDeck_Private_Void_CollectionCardData_Boolean_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GrayOutPlayerDeckIfNeeded_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DiscardFromOwnDeck_Private_Void_CollectionCardData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DiscardFromOpponentDeck_Private_Void_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DiscardFromPlayerHand_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DiscardFromOpponentHand_Public_Void_Int32_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DiscardPlayerEffectCard_Public_Void_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DiscardOpponentEffectCard_Public_Void_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetDeckImages_Private_Void_Il2CppReferenceArray_1_Image_CardBacks_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnCardPressed_Public_Void_CardGameCard_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnBoardSlotPressed_Public_Void_CardGameCard_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnEffectSlotPressed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnDiscardSlotPressed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CardSelected_Private_Void_CardGameCard_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSelectedCardIndex_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnCardsDrawn_Public_Void_String_Int32_CollectionCardData_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnCardsDrawn_Public_Void_String_List_1_Int32_CollectionCardData_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnCardsDiscardFromDeck_Public_Void_String_List_1_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnCardDrawFailed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnDiscard_Public_Void_String_List_1_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnDiscardFailed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnDiscardEffect_Public_Void_String_CollectionCardData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnDiscardEffectFailed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnMoveFailed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnMoveConfirmed_Public_Void_String_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnMoveConfirmedHelper_Public_Void_String_Move_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OpponentHandToBoard_Public_Void_Move_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnEndTurnConfirmed_Public_Void_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnGameEnded_Public_Void_String_MultiplayerMinigameExitReason_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnGameEndedOnServer_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBoardAppearance_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdatePlayerHandAppearance_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdatePlayerHandCardsColor_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastPlayerHandCardIndexInArray_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastOpponentHandCardIndexInArray_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardFire_Public_Int32_Card_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardAir_Public_Int32_Card_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardWater_Public_Int32_Card_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardEarth_Public_Int32_Card_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateWinnerScreenTournamentWinningStreak_Public_Void_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateWinnerScreenTotalTournamentPointsLabel_Public_Boolean_Int32_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateRankImage_Public_Void_Int32_GameObject_Image_Image_TextMeshProUGUI_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HidePlayerRankImage_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HideOpponentRankImage_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetRenderImages_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerRenderImage_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetOpponentRenderImage_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetCardMessages_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HelperTwoForEnqueueCardMessage_Private_Void_CardMessage_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Int32_String_Boolean_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Int32_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Boolean_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_String_Boolean_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_String_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_CollectionCardData_Int32_Boolean_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_String_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Move_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_String_Move_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_MultiplayerMinigameType_CardDeckType_MultiplayerMinigameState_List_1_String_String_String_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DequeueCardMessages_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsNextCardMessage_Private_Boolean_CardMessageType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsCardMessage_Private_Boolean_CardMessageType_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldDoCardMessage_Private_Boolean_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoCardMessage_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetStakesResult_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetTournamentResult_Public_Void_Int32_Int32_Int32_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTournamentTotalPointsBeforeCurrentGame_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTournamentGamePoints_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTournamentWinningStreakPoints_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetTournamentWinningStreakBeforeCurrentGame_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardGameSkillLevelBeforeCurrentGame_Public_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowStakesResult_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivatePlayerBodyExpression_Public_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateOpponentBodyExpression_Public_Void_String_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OpenOrClosePlayerBodyExpressions_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerBodyExpressionsHideOrShowButtonPressed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerBodyExpressionButtons_Public_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WinnerAnimationHidden_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WaitTODORematchAI_Private_IEnumerator_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateWinnerParticles_Public_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateEndTurnHighlightAnimationIfNeeded_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DeactivateEndTurnHighlightAnimation_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateDuelAnimation_Private_Void_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivatePlayerCardGameHandAnimation_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateOpponentCardGameHandAnimation_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateFreeEmptySlotAnimations_Private_Void_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateEmptySlotLocks_Private_Void_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DeactivateEmptySlotLocks_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateCardTargetSlotAnimations_Private_Void_Card_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DeactivateBoardCardsAnimation_Private_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDrawFromPlayerDeckAnimationEndPosition_Public_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetDrawFromOpponentDeckAnimationEndPosition_Public_Vector3_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowCardAfterDrawFromPlayerDeck_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowCardAfterDrawFromOpponentDeck_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowCardAfterDiscardFromDeck_Public_Void_CollectionCardData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowCardAfterHandToBoard_Public_Void_Int32_CollectionCardData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowCardAfterHandToDiscard_Public_Void_CollectionCardData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShowDiscardCardAfterEffectToDiscard_Public_Void_CollectionCardData_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Rotate180Ended_Public_Void_CardGameCard_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerHandToBoardAnimationEnded_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OpponentHandToBoardAnimationEnded_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerEffectToDiscardAnimationEnded_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OpponentEffectToDiscardAnimationEnded_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_BoardGameStartAnimationEnded_Public_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayCardGameTurnAnimation_Public_Void_Boolean_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ActivateZoomAnimation_Public_Void_Card_Boolean_Vector3_CardGameCard_Boolean_CardType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StartDeactivateZoomAnimation_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ZoomAnimationDeactivated_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsZoomAnimationActive_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoEffectOrActionImpactParticle_Private_Void_CollectionCardData_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnLeaveWorldCalled_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ExitPressed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_WinnerExitPressed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_EndTurnPressed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RematchPressed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HardwareBackButtonPressed_Public_Virtual_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_NegativeButtonPressed_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_OnMisclick_Public_Virtual_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ExitPressed_b__484_0_Private_Void_0;

	public unsafe GameObject cardPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject duelPrefab
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_duelPrefab);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_duelPrefab)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform myRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_myRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe GameObject winnerWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerExitButtonWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerRematchButtonWrapperWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRematchButtonWrapperWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRematchButtonWrapperWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerStakesWonWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerStakesWonWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerStakesWonWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerTournamentRewardsWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerTournamentRewardsLeaguesWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsLeaguesWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsLeaguesWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerTournamentRewardsLastLeagueWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsLastLeagueWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsLastLeagueWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerTournamentRewardsLeagueReachWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsLeagueReachWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsLeagueReachWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerTournamentRewardsLastLeagueReachWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsLastLeagueReachWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsLastLeagueReachWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject winnerRankUpWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform winnerScaleWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerScaleWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerScaleWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform winnerBlackVeilRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBlackVeilRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBlackVeilRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform winnerBackgroundTopRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundTopRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundTopRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform winnerBackgroundBottomRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundBottomRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundBottomRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform winnerExitButtonWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe TextMeshProUGUI winnerNameLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerNameLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerNameLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerCapturedCardsLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerCapturedCardsOpponentCountLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsOpponentCountLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsOpponentCountLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerCapturedCardsPlayerCountLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsPlayerCountLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsPlayerCountLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerStakesWonLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerStakesWonLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerStakesWonLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerByteCoinLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerByteCoinLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerByteCoinLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentRewardsHeaderLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsHeaderLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsHeaderLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentDustBonusHeaderLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentDustBonusHeaderLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentDustBonusHeaderLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentDustBonusLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentDustBonusLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentDustBonusLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentPointsHeaderLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsHeaderLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsHeaderLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentPointsLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentTotalPointsLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentTotalPointsLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentTotalPointsLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentLastLeagueTotalPointsLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueTotalPointsLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueTotalPointsLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentLeagueReachHeaderLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachHeaderLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachHeaderLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentLeagueReachBonusLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachBonusLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachBonusLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentLastLeagueReachHeaderLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachHeaderLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachHeaderLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerTournamentLastLeagueReachBonusLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachBonusLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachBonusLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerWinningStreakHeaderLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakHeaderLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakHeaderLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerWinningStreakPointsLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakPointsLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakPointsLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerRankUpHeaderLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpHeaderLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpHeaderLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerRankUpRankLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpRankLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpRankLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerRankUpTierNumberLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpTierNumberLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpTierNumberLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerInfoLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerInfoLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerInfoLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerExitButtonLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerRematchExitButtonLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRematchExitButtonLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRematchExitButtonLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI winnerRematchButtonLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRematchButtonLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRematchButtonLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Button winnerRematchButton
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRematchButton);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Button>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRematchButton)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)button));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> defeatParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defeatParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defeatParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> defeatUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defeatUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defeatUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentLeagueReachParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentLeagueReachUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentLastLeagueReachParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentLastLeagueReachUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentWinningStreakWin1ParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin1ParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin1ParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentWinningStreakWin1UIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin1UIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin1UIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentWinningStreakWin2ParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin2ParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin2ParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentWinningStreakWin2UIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin2UIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin2UIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentWinningStreakWin3ParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin3ParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin3ParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentWinningStreakWin3UIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin3UIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakWin3UIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentWinningStreakLose1ParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose1ParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose1ParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentWinningStreakLose1UIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose1UIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose1UIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentWinningStreakLose2ParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose2ParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose2ParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentWinningStreakLose2UIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose2UIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose2UIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentWinningStreakLose3ParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose3ParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose3ParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentWinningStreakLose3UIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose3UIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakLose3UIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerTournamentWinningStreakBonusParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakBonusParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakBonusParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerTournamentWinningStreakBonusUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakBonusUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentWinningStreakBonusUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerRankUpParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerRankUpUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> winnerLegendTierUpParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerLegendTierUpParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerLegendTierUpParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> winnerLegendTierUpUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerLegendTierUpUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerLegendTierUpUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe ProgressbarCut winnerTournamentPointsProgressbar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsProgressbar);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ProgressbarCut>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsProgressbar)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)progressbarCut));
		}
	}

	public unsafe Image winnerBordersLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBordersLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBordersLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerBordersRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBordersRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBordersRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerRibbonLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRibbonLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRibbonLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerRibbonMiddleImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRibbonMiddleImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRibbonMiddleImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerRibbonRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRibbonRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRibbonRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerBackgroundTopImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundTopImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundTopImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerBackgroundBottomImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundBottomImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundBottomImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTextBackgroundLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextBackgroundLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextBackgroundLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTextBackgroundRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextBackgroundRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextBackgroundRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTextDecoLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextDecoLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextDecoLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTextDecoRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextDecoRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextDecoRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerFlareTopImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerFlareTopImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerFlareTopImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerFlareBottomImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerFlareBottomImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerFlareBottomImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerCapturedCardsBackgroundLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsBackgroundLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsBackgroundLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerCapturedCardsBackgroundRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsBackgroundRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsBackgroundRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerCapturedCardsOpponentCardsImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsOpponentCardsImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsOpponentCardsImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerCapturedCardsPlayerCardsImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsPlayerCardsImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsPlayerCardsImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerCapturedCardsDividerImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsDividerImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerCapturedCardsDividerImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentRewardsBackgroundLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsBackgroundLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsBackgroundLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentRewardsBackgroundRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsBackgroundRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsBackgroundRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentRewardsPointsTrophyImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsPointsTrophyImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsPointsTrophyImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentRewardsStreakTrophyImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsStreakTrophyImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsStreakTrophyImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentRewardsDustImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsDustImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentRewardsDustImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentPointsBarBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsBarBackgroundImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsBarBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentPointsBarFillImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsBarFillImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsBarFillImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentPointsLastBarBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLastBarBackgroundImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLastBarBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentPointsLastBarFillImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLastBarFillImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLastBarFillImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentPointsLeftLeagueIconImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLeftLeagueIconImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLeftLeagueIconImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentPointsRightLeagueIconImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsRightLeagueIconImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsRightLeagueIconImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentPointsLastLeagueIconImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLastLeagueIconImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentPointsLastLeagueIconImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentLeagueReachDustIconImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachDustIconImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLeagueReachDustIconImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerTournamentLastLeagueReachDustIconImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachDustIconImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTournamentLastLeagueReachDustIconImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerRankUpLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerRankUpRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerRankUpLeftBGImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpLeftBGImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpLeftBGImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerRankUpRightBGImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpRightBGImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerRankUpRightBGImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerWinningStreakTrophyImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakTrophyImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakTrophyImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerWinningStreakCheckbox1Image
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakCheckbox1Image);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakCheckbox1Image)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerWinningStreakCheckbox2Image
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakCheckbox2Image);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakCheckbox2Image)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image winnerWinningStreakCheckbox3Image
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakCheckbox3Image);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakCheckbox3Image)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Sprite winnerWinningStreakSelectedSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakSelectedSprite);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakSelectedSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite winnerWinningStreakUnselectedSprite
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakUnselectedSprite);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerWinningStreakUnselectedSprite)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Color winnerFlareColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerFlareColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerFlareColor)) = color;
		}
	}

	public unsafe Color defeatFlareColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defeatFlareColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_defeatFlareColor)) = color;
		}
	}

	public unsafe Material winnerNamePlayerTextMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerNamePlayerTextMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerNamePlayerTextMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material winnerNameOpponentTextMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerNameOpponentTextMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerNameOpponentTextMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material winnerPlayerTextMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerPlayerTextMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerPlayerTextMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material winnerOpponentTextMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerOpponentTextMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerOpponentTextMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material winnerTextBackgroundPlayerMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextBackgroundPlayerMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextBackgroundPlayerMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material winnerTextBackgroundOpponentMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextBackgroundOpponentMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerTextBackgroundOpponentMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material winnerBackgroundPlayerMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundPlayerMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundPlayerMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Material winnerBackgroundOpponentMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundOpponentMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBackgroundOpponentMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe CardGameWinnerAnimation cardGameWinnerAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameWinnerAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameWinnerAnimation>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameWinnerAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameWinnerAnimation));
		}
	}

	public unsafe Vector2 winnerScaleWrapperAnchoredPositionPVP
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerScaleWrapperAnchoredPositionPVP);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerScaleWrapperAnchoredPositionPVP)) = vector;
		}
	}

	public unsafe Vector2 winnerScaleWrapperAnchoredPositionTournament
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerScaleWrapperAnchoredPositionTournament);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerScaleWrapperAnchoredPositionTournament)) = vector;
		}
	}

	public unsafe Vector2 winnerExitButtonWrapperAnchoredPositionPVP
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonWrapperAnchoredPositionPVP);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonWrapperAnchoredPositionPVP)) = vector;
		}
	}

	public unsafe Vector2 winnerExitButtonWrapperAnchoredPositionTournament
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonWrapperAnchoredPositionTournament);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerExitButtonWrapperAnchoredPositionTournament)) = vector;
		}
	}

	public unsafe Vector2 winnerInfoLabelAnchoredPositionPVP
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerInfoLabelAnchoredPositionPVP);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerInfoLabelAnchoredPositionPVP)) = vector;
		}
	}

	public unsafe Vector2 winnerInfoLabelAnchoredPositionTournament
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerInfoLabelAnchoredPositionTournament);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerInfoLabelAnchoredPositionTournament)) = vector;
		}
	}

	public unsafe GameObject spectatorWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spectatorWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spectatorWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe TextMeshProUGUI spectatorAmountLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spectatorAmountLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_spectatorAmountLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe GameObject playerBodyExpressionsWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBodyExpressionsWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBodyExpressionsWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Il2CppReferenceArray<Image> playerBodyExpressionsButtonImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBodyExpressionsButtonImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBodyExpressionsButtonImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Image playerBodyExpressionsHideOrShowButtonImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBodyExpressionsHideOrShowButtonImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBodyExpressionsHideOrShowButtonImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe TextMeshProUGUI playerBodyExpressionsHideOrShowLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBodyExpressionsHideOrShowLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBodyExpressionsHideOrShowLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe GameObject endTurnButtonWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnButtonWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform endTurnScaleWrapper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnScaleWrapper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnScaleWrapper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe TextMeshProUGUI endTurnLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_endTurnLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe RectTransform exitWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_exitWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_exitWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Material grayMaterial
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayMaterial);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Material>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_grayMaterial)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)material));
		}
	}

	public unsafe Image blackVeilForCardsImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilForCardsImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blackVeilForCardsImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Il2CppReferenceArray<CardGameCard> playerHandCards
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandCards);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CardGameCard>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandCards)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe RectTransform playerHandAndDeckWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform playerHandRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform playerHandCardsWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandCardsWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandCardsWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform playerDeckRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppReferenceArray<Image> playerDeckCardImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckCardImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckCardImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Image> playerDeckShadowImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckShadowImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckShadowImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Image> playerDeckAmountBackgroundImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckAmountBackgroundImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckAmountBackgroundImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe RectTransform playerDeckAmountWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckAmountWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckAmountWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe TextMeshProUGUI playerDeckAmountLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckAmountLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckAmountLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Image playerHighlightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHighlightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHighlightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image playerOverlayImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerOverlayImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerOverlayImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image playerImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image playerBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBackgroundImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe GameObject playerRankWrapper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankWrapper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankWrapper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Image playerRankLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image playerRankRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe TextMeshProUGUI playerRankTierLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankTierLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRankTierLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI playerNameLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNameLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNameLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe RectTransform playerNumericTimerWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppReferenceArray<Image> playerNumericTimerImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe TextMeshProUGUI playerNumericTimerLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerNumericTimerParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> playerNumericTimerUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerNumericTimerUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Image> playerTimerImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerTimerImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerTimerImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Progressbar playerTimerProgressbar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerTimerProgressbar);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Progressbar>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerTimerProgressbar)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)progressbar));
		}
	}

	public unsafe RectTransform drawFromPlayerDeckTargetPointRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_drawFromPlayerDeckTargetPointRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_drawFromPlayerDeckTargetPointRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe GameObject playerEffectAndDiscardWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectAndDiscardWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectAndDiscardWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform playerEffectCardBackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectCardBackgroundRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectCardBackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform playerDiscardCardBackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDiscardCardBackgroundRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDiscardCardBackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerEffectImpactParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectImpactParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectImpactParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> playerEffectImpactUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectImpactUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectImpactUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> playerActionImpactParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActionImpactParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActionImpactParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> playerActionImpactUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActionImpactUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerActionImpactUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe CardGameCard playerEffectCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffectCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard playerDiscardCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDiscardCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDiscardCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard playerDiscardBelowCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDiscardBelowCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDiscardBelowCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe Il2CppReferenceArray<CardGameCard> opponentHandCards
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandCards);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CardGameCard>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandCards)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe RectTransform opponentHandAndDeckWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform opponentHandRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform opponentHandCardsWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandCardsWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandCardsWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform opponentDeckRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform capturedCardsWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe TextMeshProUGUI capturedCardsOpponentLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsOpponentLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsOpponentLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI capturedCardsPlayerLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsPlayerLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsPlayerLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Il2CppReferenceArray<Image> opponentDeckCardImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckCardImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckCardImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Image> opponentDeckShadowImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckShadowImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckShadowImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Image> opponentDeckAmountBackgroundImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckAmountBackgroundImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckAmountBackgroundImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe RectTransform opponentDeckAmountWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckAmountWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckAmountWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe TextMeshProUGUI opponentDeckAmountLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckAmountLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckAmountLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Image opponentHighlightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHighlightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHighlightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image opponentOverlayImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentOverlayImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentOverlayImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image opponentImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image opponentBackgroundImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentBackgroundImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentBackgroundImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe GameObject opponentRankWrapper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRankWrapper);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRankWrapper)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe Image opponentRankLeftImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRankLeftImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRankLeftImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe Image opponentRankRightImage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRankRightImage);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Image>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRankRightImage)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image));
		}
	}

	public unsafe TextMeshProUGUI opponentRankTierLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRankTierLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRankTierLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe TextMeshProUGUI opponentNameLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNameLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNameLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe RectTransform opponentNumericTimerWrapperRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerWrapperRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerWrapperRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppReferenceArray<Image> opponentNumericTimerImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe TextMeshProUGUI opponentNumericTimerLabel
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerLabel);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TextMeshProUGUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerLabel)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)textMeshProUGUI));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> opponentNumericTimerParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> opponentNumericTimerUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentNumericTimerUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<Image> opponentTimerImages
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentTimerImages);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Image>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentTimerImages)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Progressbar opponentTimerProgressbar
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentTimerProgressbar);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Progressbar>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentTimerProgressbar)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)progressbar));
		}
	}

	public unsafe GameObject opponentEffectAndDiscardWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectAndDiscardWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectAndDiscardWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform opponentEffectCardBackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardBackgroundRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardBackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform opponentDiscardCardBackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDiscardCardBackgroundRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDiscardCardBackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> opponentEffectImpactParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectImpactParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectImpactParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> opponentEffectImpactUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectImpactUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectImpactUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<ParticleSystem> opponentActionImpactParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentActionImpactParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentActionImpactParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppReferenceArray<UIParticleSystem> opponentActionImpactUIParticleSystems
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentActionImpactUIParticleSystems);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIParticleSystem>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentActionImpactUIParticleSystems)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe CardGameCard opponentEffectCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentEffectCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard opponentDiscardCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDiscardCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDiscardCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard opponentDiscardBelowCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDiscardBelowCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDiscardBelowCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe Color timerProgressBarNormalColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timerProgressBarNormalColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timerProgressBarNormalColor)) = color;
		}
	}

	public unsafe Color timerProgressBarWarningColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timerProgressBarWarningColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timerProgressBarWarningColor)) = color;
		}
	}

	public unsafe Color timerProgressBarEndingColor
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timerProgressBarEndingColor);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_timerProgressBarEndingColor)) = color;
		}
	}

	public unsafe CardGameCard drawFromPlayerDeckCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_drawFromPlayerDeckCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_drawFromPlayerDeckCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard handToBoardPlayerCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_handToBoardPlayerCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_handToBoardPlayerCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard effectToDiscardPlayerCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectToDiscardPlayerCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectToDiscardPlayerCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard playerDeckToDiscardCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckToDiscardCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckToDiscardCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard drawFromOpponentDeckCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_drawFromOpponentDeckCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_drawFromOpponentDeckCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard handToBoardOpponentCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_handToBoardOpponentCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_handToBoardOpponentCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard effectToDiscardOpponentCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectToDiscardOpponentCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_effectToDiscardOpponentCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard opponentDeckToDiscardCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckToDiscardCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckToDiscardCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameCard zoomCardGameCard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_zoomCardGameCard);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_zoomCardGameCard)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	public unsafe CardGameEndTurnHighlightAnimation cardGameEndTurnHighlightAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameEndTurnHighlightAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameEndTurnHighlightAnimation>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameEndTurnHighlightAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameEndTurnHighlightAnimation));
		}
	}

	public unsafe CardGameBoardGameStartAnimation cardGameBoardGameStartAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameBoardGameStartAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameBoardGameStartAnimation>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameBoardGameStartAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameBoardGameStartAnimation));
		}
	}

	public unsafe CardGameHandAnimation playerCardGameHandAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerCardGameHandAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameHandAnimation>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerCardGameHandAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameHandAnimation));
		}
	}

	public unsafe CardGameHandAnimation opponentCardGameHandAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCardGameHandAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameHandAnimation>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCardGameHandAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameHandAnimation));
		}
	}

	public unsafe CardGameTurnAnimation cardGameTurnAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTurnAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameTurnAnimation>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameTurnAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameTurnAnimation));
		}
	}

	public unsafe CardGameNumericTimerAnimation playerCardGameNumericTimerAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerCardGameNumericTimerAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameNumericTimerAnimation>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerCardGameNumericTimerAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameNumericTimerAnimation));
		}
	}

	public unsafe CardGameNumericTimerAnimation opponentCardGameNumericTimerAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCardGameNumericTimerAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameNumericTimerAnimation>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCardGameNumericTimerAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameNumericTimerAnimation));
		}
	}

	public unsafe int numericTimerSecondsHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_numericTimerSecondsHelper);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_numericTimerSecondsHelper)) = num;
		}
	}

	public unsafe GameObject boardDecoBasicWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardDecoBasicWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardDecoBasicWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe GameObject boardDecoAdvancedWrapperGameObject
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardDecoAdvancedWrapperGameObject);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardDecoAdvancedWrapperGameObject)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe RectTransform middleRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_middleRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_middleRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform backgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_backgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform boardRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform boardBackgroundRectTransform
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardBackgroundRectTransform);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardBackgroundRectTransform)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform topGroup
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topGroup);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topGroup)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe RectTransform bottomGroup
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomGroup);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<RectTransform>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomGroup)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rectTransform));
		}
	}

	public unsafe Il2CppReferenceArray<CardGameCard> boardCards
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardCards);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CardGameCard>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardCards)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Sprite winnerBorder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBorder);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winnerBorder)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe Sprite loserBorder
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loserBorder);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Sprite>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_loserBorder)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)sprite));
		}
	}

	public unsafe static bool isUIActive
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_isUIActive, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_isUIActive, (void*)(&flag));
		}
	}

	public unsafe static Vector3 hiddenScale
	{
		get
		{
			Unsafe.SkipInit(out Vector3 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hiddenScale, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hiddenScale, (void*)(&vector));
		}
	}

	public unsafe static Vector3 visibleScale
	{
		get
		{
			Unsafe.SkipInit(out Vector3 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_visibleScale, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_visibleScale, (void*)(&vector));
		}
	}

	public unsafe static AlphaTweenableMenu alphaTweens
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_alphaTweens, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<AlphaTweenableMenu>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_alphaTweens, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)alphaTweenableMenu));
		}
	}

	public unsafe ITween<Vector3> boardScaleUITween
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardScaleUITween);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ITween<Vector3>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardScaleUITween)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tween));
		}
	}

	public unsafe ITween<Vector2> topGroupTween
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topGroupTween);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ITween<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_topGroupTween)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tween));
		}
	}

	public unsafe ITween<Vector2> bottomGroupTween
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomGroupTween);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<ITween<Vector2>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bottomGroupTween)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tween));
		}
	}

	public unsafe MultiplayerMinigameUtility.MultiplayerCardGameStatus gameStatus
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gameStatus);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MultiplayerMinigameUtility.MultiplayerCardGameStatus>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gameStatus)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)multiplayerCardGameStatus));
		}
	}

	public unsafe float boardWidthStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthStart);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthStart)) = num;
		}
	}

	public unsafe float boardWidthBasic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthBasic);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthBasic)) = num;
		}
	}

	public unsafe float boardWidthAdvanced
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthAdvanced);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardWidthAdvanced)) = num;
		}
	}

	public unsafe float boardBackgroundWidthBasic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardBackgroundWidthBasic);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardBackgroundWidthBasic)) = num;
		}
	}

	public unsafe float boardBackgroundWidthAdvanced
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardBackgroundWidthAdvanced);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_boardBackgroundWidthAdvanced)) = num;
		}
	}

	public unsafe float handWidthBasic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_handWidthBasic);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_handWidthBasic)) = num;
		}
	}

	public unsafe float handWidthAdvanced
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_handWidthAdvanced);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_handWidthAdvanced)) = num;
		}
	}

	public unsafe Vector2 playerHandAndDeckWrapperAnchoredPositionStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionStart);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionStart)) = vector;
		}
	}

	public unsafe Vector2 playerHandAndDeckWrapperAnchoredPositionBasic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionBasic);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionBasic)) = vector;
		}
	}

	public unsafe Vector2 playerHandAndDeckWrapperAnchoredPositionAdvanced
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionAdvanced);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionAdvanced)) = vector;
		}
	}

	public unsafe Vector2 opponentHandAndDeckWrapperAnchoredPositionStart
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionStart);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionStart)) = vector;
		}
	}

	public unsafe Vector2 opponentHandAndDeckWrapperAnchoredPositionBasic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionBasic);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionBasic)) = vector;
		}
	}

	public unsafe Vector2 opponentHandAndDeckWrapperAnchoredPositionAdvanced
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionAdvanced);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionAdvanced)) = vector;
		}
	}

	public unsafe Vector2 capturedCardsWrapperAnchoredPositionBasic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsWrapperAnchoredPositionBasic);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsWrapperAnchoredPositionBasic)) = vector;
		}
	}

	public unsafe Vector2 capturedCardsWrapperAnchoredPositionAdvanced
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsWrapperAnchoredPositionAdvanced);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_capturedCardsWrapperAnchoredPositionAdvanced)) = vector;
		}
	}

	public unsafe Vector2 playerExitWrapperAnchoredPositionBasic
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerExitWrapperAnchoredPositionBasic);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerExitWrapperAnchoredPositionBasic)) = vector;
		}
	}

	public unsafe Vector2 playerExitWrapperAnchoredPositionAdvanced
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerExitWrapperAnchoredPositionAdvanced);
			return *(Vector2*)num;
		}
		set
		{
			*(Vector2*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerExitWrapperAnchoredPositionAdvanced)) = vector;
		}
	}

	public unsafe CardBacks playerCardBack
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerCardBack);
			return *(CardBacks*)num;
		}
		set
		{
			*(CardBacks*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerCardBack)) = cardBacks;
		}
	}

	public unsafe CardBacks opponentCardBack
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCardBack);
			return *(CardBacks*)num;
		}
		set
		{
			*(CardBacks*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentCardBack)) = cardBacks;
		}
	}

	public unsafe int opponentDeckCardsCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckCardsCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentDeckCardsCount)) = num;
		}
	}

	public unsafe int playerDeckCardsCount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckCardsCount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckCardsCount)) = num;
		}
	}

	public unsafe int opponentHandCardsAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandCardsAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentHandCardsAmount)) = num;
		}
	}

	public unsafe List<CardConfigData.CollectionCardData> playerHandCardsData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandCardsData);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<CardConfigData.CollectionCardData>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandCardsData)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe CardConfigData.CollectionCardData waitingMoveConfirmedCardData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingMoveConfirmedCardData);
			return *(CardConfigData.CollectionCardData*)num;
		}
		set
		{
			*(CardConfigData.CollectionCardData*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingMoveConfirmedCardData)) = collectionCardData;
		}
	}

	public unsafe CardConfigData.CollectionCardData waitingMoveConfirmedAnotherCardData
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingMoveConfirmedAnotherCardData);
			return *(CardConfigData.CollectionCardData*)num;
		}
		set
		{
			*(CardConfigData.CollectionCardData*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingMoveConfirmedAnotherCardData)) = collectionCardData;
		}
	}

	public unsafe int selectedCardIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedCardIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_selectedCardIndex)) = num;
		}
	}

	public unsafe int waitingMoveConfirmedselectedCardIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingMoveConfirmedselectedCardIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingMoveConfirmedselectedCardIndex)) = num;
		}
	}

	public unsafe int lastCardBoardSlotIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastCardBoardSlotIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastCardBoardSlotIndex)) = num;
		}
	}

	public unsafe bool waitingForMoveConfirmation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForMoveConfirmation);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForMoveConfirmation)) = flag;
		}
	}

	public unsafe bool waitingForPlayerNextRealTurn
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPlayerNextRealTurn);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPlayerNextRealTurn)) = flag;
		}
	}

	public unsafe bool waitingForDrawFromPlayerDeckAnimationEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForDrawFromPlayerDeckAnimationEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForDrawFromPlayerDeckAnimationEnd)) = flag;
		}
	}

	public unsafe bool waitingForDrawFromOpponentDeckAnimationEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForDrawFromOpponentDeckAnimationEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForDrawFromOpponentDeckAnimationEnd)) = flag;
		}
	}

	public unsafe bool waitingForPlayerHandToBoardAnimationEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPlayerHandToBoardAnimationEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPlayerHandToBoardAnimationEnd)) = flag;
		}
	}

	public unsafe bool waitingForOpponentHandToBoardAnimationEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForOpponentHandToBoardAnimationEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForOpponentHandToBoardAnimationEnd)) = flag;
		}
	}

	public unsafe bool waitingForBoardGameStartAnimationEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForBoardGameStartAnimationEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForBoardGameStartAnimationEnd)) = flag;
		}
	}

	public unsafe bool waitingForPlayerEffectToDiscardAnimationEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPlayerEffectToDiscardAnimationEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForPlayerEffectToDiscardAnimationEnd)) = flag;
		}
	}

	public unsafe bool waitingForOpponentEffectToDiscardAnimationEnd
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForOpponentEffectToDiscardAnimationEnd);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingForOpponentEffectToDiscardAnimationEnd)) = flag;
		}
	}

	public unsafe Il2CppReferenceArray<CardGameDuelAnimation> cardGameDuelAnimations
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDuelAnimations);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CardGameDuelAnimation>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameDuelAnimations)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe int currentCardGameDuelAnimationIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentCardGameDuelAnimationIndex);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentCardGameDuelAnimationIndex)) = num;
		}
	}

	public unsafe Color colorHelper
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorHelper);
			return *(Color*)num;
		}
		set
		{
			*(Color*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_colorHelper)) = color;
		}
	}

	public unsafe float turnTimerOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turnTimerOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turnTimerOffset)) = num;
		}
	}

	public unsafe bool isEndTurnCalled
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isEndTurnCalled);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_isEndTurnCalled)) = flag;
		}
	}

	public unsafe bool hasGameEndedOnServer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hasGameEndedOnServer);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_hasGameEndedOnServer)) = flag;
		}
	}

	public unsafe float duelScale
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_duelScale);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_duelScale)) = num;
		}
	}

	public unsafe float cardSizeMultiplier
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSizeMultiplier);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardSizeMultiplier)) = num;
		}
	}

	public unsafe float cardWidth
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardWidth);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardWidth)) = num;
		}
	}

	public unsafe float cardHeight
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardHeight);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardHeight)) = num;
		}
	}

	public unsafe float cardsSpacingBoard
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsSpacingBoard);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsSpacingBoard)) = num;
		}
	}

	public unsafe float cardsSpacingHand
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsSpacingHand);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardsSpacingHand)) = num;
		}
	}

	public unsafe int stakesResult
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stakesResult);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_stakesResult)) = num;
		}
	}

	public unsafe int tournamentTotalPointsBeforeCurrentGame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentTotalPointsBeforeCurrentGame);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentTotalPointsBeforeCurrentGame)) = num;
		}
	}

	public unsafe int tournamentGamePoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentGamePoints);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentGamePoints)) = num;
		}
	}

	public unsafe int tournamentWinningStreakPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakPoints);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakPoints)) = num;
		}
	}

	public unsafe int tournamentWinningStreakBeforeCurrentGame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakBeforeCurrentGame);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tournamentWinningStreakBeforeCurrentGame)) = num;
		}
	}

	public unsafe int cardGameSkillLevelBeforeCurrentGame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameSkillLevelBeforeCurrentGame);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameSkillLevelBeforeCurrentGame)) = num;
		}
	}

	public unsafe bool rematchPending
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rematchPending);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_rematchPending)) = flag;
		}
	}

	public unsafe bool leaveWorldAfterGame
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_leaveWorldAfterGame);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_leaveWorldAfterGame)) = flag;
		}
	}

	public unsafe int lastWinningStreak
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastWinningStreak);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastWinningStreak)) = num;
		}
	}

	public unsafe int currentWinningStreak
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentWinningStreak);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentWinningStreak)) = num;
		}
	}

	public unsafe CardLeagues lastCardLeague
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastCardLeague);
			return *(CardLeagues*)num;
		}
		set
		{
			*(CardLeagues*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastCardLeague)) = cardLeagues;
		}
	}

	public unsafe CardLeagues currentCardLeague
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentCardLeague);
			return *(CardLeagues*)num;
		}
		set
		{
			*(CardLeagues*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentCardLeague)) = cardLeagues;
		}
	}

	public unsafe PlayerRenderingForUI playerRenderingForUI
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRenderingForUI);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerRenderingForUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerRenderingForUI)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerRenderingForUI));
		}
	}

	public unsafe PlayerRenderingForUI opponentRenderingForUI
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRenderingForUI);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerRenderingForUI>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_opponentRenderingForUI)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerRenderingForUI));
		}
	}

	public unsafe Queue<CardMessage> cardMessagesQueue
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardMessagesQueue);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Queue<CardMessage>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardMessagesQueue)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)queue));
		}
	}

	public unsafe CardMessage currentCardMessage
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentCardMessage);
			return new CardMessage(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, (System.IntPtr)num));
		}
		set
		{
			// IL cpblk instruction
			Unsafe.CopyBlock((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentCardMessage), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardMessage)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CardMessage>.NativeClassPtr, ref *(uint*)null));
		}
	}

	public unsafe CardGameCard cardGameCardBetweenZoomAnimation
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardBetweenZoomAnimation);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<CardGameCard>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_cardGameCardBetweenZoomAnimation)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard));
		}
	}

	static CardGameUI()
	{
		Il2CppClassPointerStore<CardGameUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CardGameUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr);
		NativeFieldInfoPtr_cardPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardPrefab");
		NativeFieldInfoPtr_duelPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "duelPrefab");
		NativeFieldInfoPtr_myRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "myRectTransform");
		NativeFieldInfoPtr_winnerWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWrapperGameObject");
		NativeFieldInfoPtr_winnerExitButtonWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerExitButtonWrapperGameObject");
		NativeFieldInfoPtr_winnerRematchButtonWrapperWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRematchButtonWrapperWrapperGameObject");
		NativeFieldInfoPtr_winnerStakesWonWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerStakesWonWrapperGameObject");
		NativeFieldInfoPtr_winnerTournamentRewardsWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsWrapperGameObject");
		NativeFieldInfoPtr_winnerTournamentRewardsLeaguesWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsLeaguesWrapperGameObject");
		NativeFieldInfoPtr_winnerTournamentRewardsLastLeagueWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsLastLeagueWrapperGameObject");
		NativeFieldInfoPtr_winnerTournamentRewardsLeagueReachWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsLeagueReachWrapperGameObject");
		NativeFieldInfoPtr_winnerTournamentRewardsLastLeagueReachWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsLastLeagueReachWrapperGameObject");
		NativeFieldInfoPtr_winnerRankUpWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpWrapperGameObject");
		NativeFieldInfoPtr_winnerScaleWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerScaleWrapperRectTransform");
		NativeFieldInfoPtr_winnerBlackVeilRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBlackVeilRectTransform");
		NativeFieldInfoPtr_winnerBackgroundTopRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBackgroundTopRectTransform");
		NativeFieldInfoPtr_winnerBackgroundBottomRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBackgroundBottomRectTransform");
		NativeFieldInfoPtr_winnerExitButtonWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerExitButtonWrapperRectTransform");
		NativeFieldInfoPtr_winnerNameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerNameLabel");
		NativeFieldInfoPtr_winnerLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerLabel");
		NativeFieldInfoPtr_winnerCapturedCardsLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerCapturedCardsLabel");
		NativeFieldInfoPtr_winnerCapturedCardsOpponentCountLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerCapturedCardsOpponentCountLabel");
		NativeFieldInfoPtr_winnerCapturedCardsPlayerCountLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerCapturedCardsPlayerCountLabel");
		NativeFieldInfoPtr_winnerStakesWonLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerStakesWonLabel");
		NativeFieldInfoPtr_winnerByteCoinLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerByteCoinLabel");
		NativeFieldInfoPtr_winnerTournamentRewardsHeaderLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsHeaderLabel");
		NativeFieldInfoPtr_winnerTournamentDustBonusHeaderLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentDustBonusHeaderLabel");
		NativeFieldInfoPtr_winnerTournamentDustBonusLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentDustBonusLabel");
		NativeFieldInfoPtr_winnerTournamentPointsHeaderLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsHeaderLabel");
		NativeFieldInfoPtr_winnerTournamentPointsLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsLabel");
		NativeFieldInfoPtr_winnerTournamentTotalPointsLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentTotalPointsLabel");
		NativeFieldInfoPtr_winnerTournamentLastLeagueTotalPointsLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLastLeagueTotalPointsLabel");
		NativeFieldInfoPtr_winnerTournamentLeagueReachHeaderLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLeagueReachHeaderLabel");
		NativeFieldInfoPtr_winnerTournamentLeagueReachBonusLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLeagueReachBonusLabel");
		NativeFieldInfoPtr_winnerTournamentLastLeagueReachHeaderLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLastLeagueReachHeaderLabel");
		NativeFieldInfoPtr_winnerTournamentLastLeagueReachBonusLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLastLeagueReachBonusLabel");
		NativeFieldInfoPtr_winnerWinningStreakHeaderLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWinningStreakHeaderLabel");
		NativeFieldInfoPtr_winnerWinningStreakPointsLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWinningStreakPointsLabel");
		NativeFieldInfoPtr_winnerRankUpHeaderLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpHeaderLabel");
		NativeFieldInfoPtr_winnerRankUpRankLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpRankLabel");
		NativeFieldInfoPtr_winnerRankUpTierNumberLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpTierNumberLabel");
		NativeFieldInfoPtr_winnerInfoLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerInfoLabel");
		NativeFieldInfoPtr_winnerExitButtonLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerExitButtonLabel");
		NativeFieldInfoPtr_winnerRematchExitButtonLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRematchExitButtonLabel");
		NativeFieldInfoPtr_winnerRematchButtonLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRematchButtonLabel");
		NativeFieldInfoPtr_winnerRematchButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRematchButton");
		NativeFieldInfoPtr_winnerParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerParticleSystems");
		NativeFieldInfoPtr_winnerUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerUIParticleSystems");
		NativeFieldInfoPtr_defeatParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "defeatParticleSystems");
		NativeFieldInfoPtr_defeatUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "defeatUIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentLeagueReachParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLeagueReachParticleSystems");
		NativeFieldInfoPtr_winnerTournamentLeagueReachUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLeagueReachUIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentLastLeagueReachParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLastLeagueReachParticleSystems");
		NativeFieldInfoPtr_winnerTournamentLastLeagueReachUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLastLeagueReachUIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakWin1ParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakWin1ParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakWin1UIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakWin1UIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakWin2ParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakWin2ParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakWin2UIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakWin2UIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakWin3ParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakWin3ParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakWin3UIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakWin3UIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakLose1ParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakLose1ParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakLose1UIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakLose1UIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakLose2ParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakLose2ParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakLose2UIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakLose2UIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakLose3ParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakLose3ParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakLose3UIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakLose3UIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakBonusParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakBonusParticleSystems");
		NativeFieldInfoPtr_winnerTournamentWinningStreakBonusUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentWinningStreakBonusUIParticleSystems");
		NativeFieldInfoPtr_winnerRankUpParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpParticleSystems");
		NativeFieldInfoPtr_winnerRankUpUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpUIParticleSystems");
		NativeFieldInfoPtr_winnerLegendTierUpParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerLegendTierUpParticleSystems");
		NativeFieldInfoPtr_winnerLegendTierUpUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerLegendTierUpUIParticleSystems");
		NativeFieldInfoPtr_winnerTournamentPointsProgressbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsProgressbar");
		NativeFieldInfoPtr_winnerBordersLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBordersLeftImage");
		NativeFieldInfoPtr_winnerBordersRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBordersRightImage");
		NativeFieldInfoPtr_winnerRibbonLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRibbonLeftImage");
		NativeFieldInfoPtr_winnerRibbonMiddleImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRibbonMiddleImage");
		NativeFieldInfoPtr_winnerRibbonRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRibbonRightImage");
		NativeFieldInfoPtr_winnerBackgroundTopImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBackgroundTopImage");
		NativeFieldInfoPtr_winnerBackgroundBottomImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBackgroundBottomImage");
		NativeFieldInfoPtr_winnerTextBackgroundLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTextBackgroundLeftImage");
		NativeFieldInfoPtr_winnerTextBackgroundRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTextBackgroundRightImage");
		NativeFieldInfoPtr_winnerTextDecoLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTextDecoLeftImage");
		NativeFieldInfoPtr_winnerTextDecoRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTextDecoRightImage");
		NativeFieldInfoPtr_winnerImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerImage");
		NativeFieldInfoPtr_winnerBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBackgroundImage");
		NativeFieldInfoPtr_winnerFlareTopImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerFlareTopImage");
		NativeFieldInfoPtr_winnerFlareBottomImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerFlareBottomImage");
		NativeFieldInfoPtr_winnerCapturedCardsBackgroundLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerCapturedCardsBackgroundLeftImage");
		NativeFieldInfoPtr_winnerCapturedCardsBackgroundRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerCapturedCardsBackgroundRightImage");
		NativeFieldInfoPtr_winnerCapturedCardsOpponentCardsImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerCapturedCardsOpponentCardsImage");
		NativeFieldInfoPtr_winnerCapturedCardsPlayerCardsImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerCapturedCardsPlayerCardsImage");
		NativeFieldInfoPtr_winnerCapturedCardsDividerImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerCapturedCardsDividerImage");
		NativeFieldInfoPtr_winnerTournamentRewardsBackgroundLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsBackgroundLeftImage");
		NativeFieldInfoPtr_winnerTournamentRewardsBackgroundRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsBackgroundRightImage");
		NativeFieldInfoPtr_winnerTournamentRewardsPointsTrophyImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsPointsTrophyImage");
		NativeFieldInfoPtr_winnerTournamentRewardsStreakTrophyImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsStreakTrophyImage");
		NativeFieldInfoPtr_winnerTournamentRewardsDustImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentRewardsDustImage");
		NativeFieldInfoPtr_winnerTournamentPointsBarBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsBarBackgroundImage");
		NativeFieldInfoPtr_winnerTournamentPointsBarFillImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsBarFillImage");
		NativeFieldInfoPtr_winnerTournamentPointsLastBarBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsLastBarBackgroundImage");
		NativeFieldInfoPtr_winnerTournamentPointsLastBarFillImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsLastBarFillImage");
		NativeFieldInfoPtr_winnerTournamentPointsLeftLeagueIconImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsLeftLeagueIconImage");
		NativeFieldInfoPtr_winnerTournamentPointsRightLeagueIconImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsRightLeagueIconImage");
		NativeFieldInfoPtr_winnerTournamentPointsLastLeagueIconImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentPointsLastLeagueIconImage");
		NativeFieldInfoPtr_winnerTournamentLeagueReachDustIconImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLeagueReachDustIconImage");
		NativeFieldInfoPtr_winnerTournamentLastLeagueReachDustIconImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTournamentLastLeagueReachDustIconImage");
		NativeFieldInfoPtr_winnerRankUpLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpLeftImage");
		NativeFieldInfoPtr_winnerRankUpRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpRightImage");
		NativeFieldInfoPtr_winnerRankUpLeftBGImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpLeftBGImage");
		NativeFieldInfoPtr_winnerRankUpRightBGImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerRankUpRightBGImage");
		NativeFieldInfoPtr_winnerWinningStreakTrophyImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWinningStreakTrophyImage");
		NativeFieldInfoPtr_winnerWinningStreakCheckbox1Image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWinningStreakCheckbox1Image");
		NativeFieldInfoPtr_winnerWinningStreakCheckbox2Image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWinningStreakCheckbox2Image");
		NativeFieldInfoPtr_winnerWinningStreakCheckbox3Image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWinningStreakCheckbox3Image");
		NativeFieldInfoPtr_winnerWinningStreakSelectedSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWinningStreakSelectedSprite");
		NativeFieldInfoPtr_winnerWinningStreakUnselectedSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerWinningStreakUnselectedSprite");
		NativeFieldInfoPtr_winnerFlareColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerFlareColor");
		NativeFieldInfoPtr_defeatFlareColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "defeatFlareColor");
		NativeFieldInfoPtr_winnerNamePlayerTextMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerNamePlayerTextMaterial");
		NativeFieldInfoPtr_winnerNameOpponentTextMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerNameOpponentTextMaterial");
		NativeFieldInfoPtr_winnerPlayerTextMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerPlayerTextMaterial");
		NativeFieldInfoPtr_winnerOpponentTextMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerOpponentTextMaterial");
		NativeFieldInfoPtr_winnerTextBackgroundPlayerMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTextBackgroundPlayerMaterial");
		NativeFieldInfoPtr_winnerTextBackgroundOpponentMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerTextBackgroundOpponentMaterial");
		NativeFieldInfoPtr_winnerBackgroundPlayerMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBackgroundPlayerMaterial");
		NativeFieldInfoPtr_winnerBackgroundOpponentMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBackgroundOpponentMaterial");
		NativeFieldInfoPtr_cardGameWinnerAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardGameWinnerAnimation");
		NativeFieldInfoPtr_winnerScaleWrapperAnchoredPositionPVP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerScaleWrapperAnchoredPositionPVP");
		NativeFieldInfoPtr_winnerScaleWrapperAnchoredPositionTournament = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerScaleWrapperAnchoredPositionTournament");
		NativeFieldInfoPtr_winnerExitButtonWrapperAnchoredPositionPVP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerExitButtonWrapperAnchoredPositionPVP");
		NativeFieldInfoPtr_winnerExitButtonWrapperAnchoredPositionTournament = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerExitButtonWrapperAnchoredPositionTournament");
		NativeFieldInfoPtr_winnerInfoLabelAnchoredPositionPVP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerInfoLabelAnchoredPositionPVP");
		NativeFieldInfoPtr_winnerInfoLabelAnchoredPositionTournament = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerInfoLabelAnchoredPositionTournament");
		NativeFieldInfoPtr_spectatorWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "spectatorWrapperGameObject");
		NativeFieldInfoPtr_spectatorAmountLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "spectatorAmountLabel");
		NativeFieldInfoPtr_playerBodyExpressionsWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerBodyExpressionsWrapperGameObject");
		NativeFieldInfoPtr_playerBodyExpressionsButtonImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerBodyExpressionsButtonImages");
		NativeFieldInfoPtr_playerBodyExpressionsHideOrShowButtonImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerBodyExpressionsHideOrShowButtonImage");
		NativeFieldInfoPtr_playerBodyExpressionsHideOrShowLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerBodyExpressionsHideOrShowLabel");
		NativeFieldInfoPtr_endTurnButtonWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "endTurnButtonWrapperGameObject");
		NativeFieldInfoPtr_endTurnScaleWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "endTurnScaleWrapper");
		NativeFieldInfoPtr_endTurnLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "endTurnLabel");
		NativeFieldInfoPtr_exitWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "exitWrapperRectTransform");
		NativeFieldInfoPtr_grayMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "grayMaterial");
		NativeFieldInfoPtr_blackVeilForCardsImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "blackVeilForCardsImage");
		NativeFieldInfoPtr_playerHandCards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHandCards");
		NativeFieldInfoPtr_playerHandAndDeckWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHandAndDeckWrapperRectTransform");
		NativeFieldInfoPtr_playerHandRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHandRectTransform");
		NativeFieldInfoPtr_playerHandCardsWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHandCardsWrapperRectTransform");
		NativeFieldInfoPtr_playerDeckRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDeckRectTransform");
		NativeFieldInfoPtr_playerDeckCardImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDeckCardImages");
		NativeFieldInfoPtr_playerDeckShadowImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDeckShadowImages");
		NativeFieldInfoPtr_playerDeckAmountBackgroundImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDeckAmountBackgroundImages");
		NativeFieldInfoPtr_playerDeckAmountWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDeckAmountWrapperRectTransform");
		NativeFieldInfoPtr_playerDeckAmountLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDeckAmountLabel");
		NativeFieldInfoPtr_playerHighlightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHighlightImage");
		NativeFieldInfoPtr_playerOverlayImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerOverlayImage");
		NativeFieldInfoPtr_playerImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerImage");
		NativeFieldInfoPtr_playerBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerBackgroundImage");
		NativeFieldInfoPtr_playerRankWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerRankWrapper");
		NativeFieldInfoPtr_playerRankLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerRankLeftImage");
		NativeFieldInfoPtr_playerRankRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerRankRightImage");
		NativeFieldInfoPtr_playerRankTierLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerRankTierLabel");
		NativeFieldInfoPtr_playerNameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerNameLabel");
		NativeFieldInfoPtr_playerNumericTimerWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerNumericTimerWrapperRectTransform");
		NativeFieldInfoPtr_playerNumericTimerImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerNumericTimerImages");
		NativeFieldInfoPtr_playerNumericTimerLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerNumericTimerLabel");
		NativeFieldInfoPtr_playerNumericTimerParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerNumericTimerParticleSystems");
		NativeFieldInfoPtr_playerNumericTimerUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerNumericTimerUIParticleSystems");
		NativeFieldInfoPtr_playerTimerImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerTimerImages");
		NativeFieldInfoPtr_playerTimerProgressbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerTimerProgressbar");
		NativeFieldInfoPtr_drawFromPlayerDeckTargetPointRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "drawFromPlayerDeckTargetPointRectTransform");
		NativeFieldInfoPtr_playerEffectAndDiscardWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerEffectAndDiscardWrapperGameObject");
		NativeFieldInfoPtr_playerEffectCardBackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerEffectCardBackgroundRectTransform");
		NativeFieldInfoPtr_playerDiscardCardBackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDiscardCardBackgroundRectTransform");
		NativeFieldInfoPtr_playerEffectImpactParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerEffectImpactParticleSystems");
		NativeFieldInfoPtr_playerEffectImpactUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerEffectImpactUIParticleSystems");
		NativeFieldInfoPtr_playerActionImpactParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerActionImpactParticleSystems");
		NativeFieldInfoPtr_playerActionImpactUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerActionImpactUIParticleSystems");
		NativeFieldInfoPtr_playerEffectCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerEffectCardGameCard");
		NativeFieldInfoPtr_playerDiscardCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDiscardCardGameCard");
		NativeFieldInfoPtr_playerDiscardBelowCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDiscardBelowCardGameCard");
		NativeFieldInfoPtr_opponentHandCards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHandCards");
		NativeFieldInfoPtr_opponentHandAndDeckWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHandAndDeckWrapperRectTransform");
		NativeFieldInfoPtr_opponentHandRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHandRectTransform");
		NativeFieldInfoPtr_opponentHandCardsWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHandCardsWrapperRectTransform");
		NativeFieldInfoPtr_opponentDeckRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDeckRectTransform");
		NativeFieldInfoPtr_capturedCardsWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "capturedCardsWrapperRectTransform");
		NativeFieldInfoPtr_capturedCardsOpponentLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "capturedCardsOpponentLabel");
		NativeFieldInfoPtr_capturedCardsPlayerLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "capturedCardsPlayerLabel");
		NativeFieldInfoPtr_opponentDeckCardImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDeckCardImages");
		NativeFieldInfoPtr_opponentDeckShadowImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDeckShadowImages");
		NativeFieldInfoPtr_opponentDeckAmountBackgroundImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDeckAmountBackgroundImages");
		NativeFieldInfoPtr_opponentDeckAmountWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDeckAmountWrapperRectTransform");
		NativeFieldInfoPtr_opponentDeckAmountLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDeckAmountLabel");
		NativeFieldInfoPtr_opponentHighlightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHighlightImage");
		NativeFieldInfoPtr_opponentOverlayImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentOverlayImage");
		NativeFieldInfoPtr_opponentImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentImage");
		NativeFieldInfoPtr_opponentBackgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentBackgroundImage");
		NativeFieldInfoPtr_opponentRankWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentRankWrapper");
		NativeFieldInfoPtr_opponentRankLeftImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentRankLeftImage");
		NativeFieldInfoPtr_opponentRankRightImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentRankRightImage");
		NativeFieldInfoPtr_opponentRankTierLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentRankTierLabel");
		NativeFieldInfoPtr_opponentNameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentNameLabel");
		NativeFieldInfoPtr_opponentNumericTimerWrapperRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentNumericTimerWrapperRectTransform");
		NativeFieldInfoPtr_opponentNumericTimerImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentNumericTimerImages");
		NativeFieldInfoPtr_opponentNumericTimerLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentNumericTimerLabel");
		NativeFieldInfoPtr_opponentNumericTimerParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentNumericTimerParticleSystems");
		NativeFieldInfoPtr_opponentNumericTimerUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentNumericTimerUIParticleSystems");
		NativeFieldInfoPtr_opponentTimerImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentTimerImages");
		NativeFieldInfoPtr_opponentTimerProgressbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentTimerProgressbar");
		NativeFieldInfoPtr_opponentEffectAndDiscardWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentEffectAndDiscardWrapperGameObject");
		NativeFieldInfoPtr_opponentEffectCardBackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentEffectCardBackgroundRectTransform");
		NativeFieldInfoPtr_opponentDiscardCardBackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDiscardCardBackgroundRectTransform");
		NativeFieldInfoPtr_opponentEffectImpactParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentEffectImpactParticleSystems");
		NativeFieldInfoPtr_opponentEffectImpactUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentEffectImpactUIParticleSystems");
		NativeFieldInfoPtr_opponentActionImpactParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentActionImpactParticleSystems");
		NativeFieldInfoPtr_opponentActionImpactUIParticleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentActionImpactUIParticleSystems");
		NativeFieldInfoPtr_opponentEffectCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentEffectCardGameCard");
		NativeFieldInfoPtr_opponentDiscardCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDiscardCardGameCard");
		NativeFieldInfoPtr_opponentDiscardBelowCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDiscardBelowCardGameCard");
		NativeFieldInfoPtr_timerProgressBarNormalColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "timerProgressBarNormalColor");
		NativeFieldInfoPtr_timerProgressBarWarningColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "timerProgressBarWarningColor");
		NativeFieldInfoPtr_timerProgressBarEndingColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "timerProgressBarEndingColor");
		NativeFieldInfoPtr_drawFromPlayerDeckCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "drawFromPlayerDeckCardGameCard");
		NativeFieldInfoPtr_handToBoardPlayerCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "handToBoardPlayerCardGameCard");
		NativeFieldInfoPtr_effectToDiscardPlayerCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "effectToDiscardPlayerCardGameCard");
		NativeFieldInfoPtr_playerDeckToDiscardCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDeckToDiscardCardGameCard");
		NativeFieldInfoPtr_drawFromOpponentDeckCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "drawFromOpponentDeckCardGameCard");
		NativeFieldInfoPtr_handToBoardOpponentCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "handToBoardOpponentCardGameCard");
		NativeFieldInfoPtr_effectToDiscardOpponentCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "effectToDiscardOpponentCardGameCard");
		NativeFieldInfoPtr_opponentDeckToDiscardCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDeckToDiscardCardGameCard");
		NativeFieldInfoPtr_zoomCardGameCard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "zoomCardGameCard");
		NativeFieldInfoPtr_cardGameEndTurnHighlightAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardGameEndTurnHighlightAnimation");
		NativeFieldInfoPtr_cardGameBoardGameStartAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardGameBoardGameStartAnimation");
		NativeFieldInfoPtr_playerCardGameHandAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerCardGameHandAnimation");
		NativeFieldInfoPtr_opponentCardGameHandAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentCardGameHandAnimation");
		NativeFieldInfoPtr_cardGameTurnAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardGameTurnAnimation");
		NativeFieldInfoPtr_playerCardGameNumericTimerAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerCardGameNumericTimerAnimation");
		NativeFieldInfoPtr_opponentCardGameNumericTimerAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentCardGameNumericTimerAnimation");
		NativeFieldInfoPtr_numericTimerSecondsHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "numericTimerSecondsHelper");
		NativeFieldInfoPtr_boardDecoBasicWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardDecoBasicWrapperGameObject");
		NativeFieldInfoPtr_boardDecoAdvancedWrapperGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardDecoAdvancedWrapperGameObject");
		NativeFieldInfoPtr_middleRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "middleRectTransform");
		NativeFieldInfoPtr_backgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "backgroundRectTransform");
		NativeFieldInfoPtr_boardRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardRectTransform");
		NativeFieldInfoPtr_boardBackgroundRectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardBackgroundRectTransform");
		NativeFieldInfoPtr_topGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "topGroup");
		NativeFieldInfoPtr_bottomGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "bottomGroup");
		NativeFieldInfoPtr_boardCards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardCards");
		NativeFieldInfoPtr_winnerBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "winnerBorder");
		NativeFieldInfoPtr_loserBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "loserBorder");
		NativeFieldInfoPtr_isUIActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "isUIActive");
		NativeFieldInfoPtr_hiddenScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "hiddenScale");
		NativeFieldInfoPtr_visibleScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "visibleScale");
		NativeFieldInfoPtr_alphaTweens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "alphaTweens");
		NativeFieldInfoPtr_boardScaleUITween = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardScaleUITween");
		NativeFieldInfoPtr_topGroupTween = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "topGroupTween");
		NativeFieldInfoPtr_bottomGroupTween = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "bottomGroupTween");
		NativeFieldInfoPtr_gameStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "gameStatus");
		NativeFieldInfoPtr_boardWidthStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardWidthStart");
		NativeFieldInfoPtr_boardWidthBasic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardWidthBasic");
		NativeFieldInfoPtr_boardWidthAdvanced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardWidthAdvanced");
		NativeFieldInfoPtr_boardBackgroundWidthBasic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardBackgroundWidthBasic");
		NativeFieldInfoPtr_boardBackgroundWidthAdvanced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "boardBackgroundWidthAdvanced");
		NativeFieldInfoPtr_handWidthBasic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "handWidthBasic");
		NativeFieldInfoPtr_handWidthAdvanced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "handWidthAdvanced");
		NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHandAndDeckWrapperAnchoredPositionStart");
		NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionBasic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHandAndDeckWrapperAnchoredPositionBasic");
		NativeFieldInfoPtr_playerHandAndDeckWrapperAnchoredPositionAdvanced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHandAndDeckWrapperAnchoredPositionAdvanced");
		NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHandAndDeckWrapperAnchoredPositionStart");
		NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionBasic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHandAndDeckWrapperAnchoredPositionBasic");
		NativeFieldInfoPtr_opponentHandAndDeckWrapperAnchoredPositionAdvanced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHandAndDeckWrapperAnchoredPositionAdvanced");
		NativeFieldInfoPtr_capturedCardsWrapperAnchoredPositionBasic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "capturedCardsWrapperAnchoredPositionBasic");
		NativeFieldInfoPtr_capturedCardsWrapperAnchoredPositionAdvanced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "capturedCardsWrapperAnchoredPositionAdvanced");
		NativeFieldInfoPtr_playerExitWrapperAnchoredPositionBasic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerExitWrapperAnchoredPositionBasic");
		NativeFieldInfoPtr_playerExitWrapperAnchoredPositionAdvanced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerExitWrapperAnchoredPositionAdvanced");
		NativeFieldInfoPtr_playerCardBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerCardBack");
		NativeFieldInfoPtr_opponentCardBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentCardBack");
		NativeFieldInfoPtr_opponentDeckCardsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentDeckCardsCount");
		NativeFieldInfoPtr_playerDeckCardsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerDeckCardsCount");
		NativeFieldInfoPtr_opponentHandCardsAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentHandCardsAmount");
		NativeFieldInfoPtr_playerHandCardsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerHandCardsData");
		NativeFieldInfoPtr_waitingMoveConfirmedCardData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingMoveConfirmedCardData");
		NativeFieldInfoPtr_waitingMoveConfirmedAnotherCardData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingMoveConfirmedAnotherCardData");
		NativeFieldInfoPtr_selectedCardIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "selectedCardIndex");
		NativeFieldInfoPtr_waitingMoveConfirmedselectedCardIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingMoveConfirmedselectedCardIndex");
		NativeFieldInfoPtr_lastCardBoardSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "lastCardBoardSlotIndex");
		NativeFieldInfoPtr_waitingForMoveConfirmation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForMoveConfirmation");
		NativeFieldInfoPtr_waitingForPlayerNextRealTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForPlayerNextRealTurn");
		NativeFieldInfoPtr_waitingForDrawFromPlayerDeckAnimationEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForDrawFromPlayerDeckAnimationEnd");
		NativeFieldInfoPtr_waitingForDrawFromOpponentDeckAnimationEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForDrawFromOpponentDeckAnimationEnd");
		NativeFieldInfoPtr_waitingForPlayerHandToBoardAnimationEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForPlayerHandToBoardAnimationEnd");
		NativeFieldInfoPtr_waitingForOpponentHandToBoardAnimationEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForOpponentHandToBoardAnimationEnd");
		NativeFieldInfoPtr_waitingForBoardGameStartAnimationEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForBoardGameStartAnimationEnd");
		NativeFieldInfoPtr_waitingForPlayerEffectToDiscardAnimationEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForPlayerEffectToDiscardAnimationEnd");
		NativeFieldInfoPtr_waitingForOpponentEffectToDiscardAnimationEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "waitingForOpponentEffectToDiscardAnimationEnd");
		NativeFieldInfoPtr_cardGameDuelAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardGameDuelAnimations");
		NativeFieldInfoPtr_currentCardGameDuelAnimationIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "currentCardGameDuelAnimationIndex");
		NativeFieldInfoPtr_colorHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "colorHelper");
		NativeFieldInfoPtr_turnTimerOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "turnTimerOffset");
		NativeFieldInfoPtr_isEndTurnCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "isEndTurnCalled");
		NativeFieldInfoPtr_hasGameEndedOnServer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "hasGameEndedOnServer");
		NativeFieldInfoPtr_duelScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "duelScale");
		NativeFieldInfoPtr_cardSizeMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardSizeMultiplier");
		NativeFieldInfoPtr_cardWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardWidth");
		NativeFieldInfoPtr_cardHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardHeight");
		NativeFieldInfoPtr_cardsSpacingBoard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardsSpacingBoard");
		NativeFieldInfoPtr_cardsSpacingHand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardsSpacingHand");
		NativeFieldInfoPtr_stakesResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "stakesResult");
		NativeFieldInfoPtr_tournamentTotalPointsBeforeCurrentGame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "tournamentTotalPointsBeforeCurrentGame");
		NativeFieldInfoPtr_tournamentGamePoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "tournamentGamePoints");
		NativeFieldInfoPtr_tournamentWinningStreakPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "tournamentWinningStreakPoints");
		NativeFieldInfoPtr_tournamentWinningStreakBeforeCurrentGame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "tournamentWinningStreakBeforeCurrentGame");
		NativeFieldInfoPtr_cardGameSkillLevelBeforeCurrentGame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardGameSkillLevelBeforeCurrentGame");
		NativeFieldInfoPtr_rematchPending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "rematchPending");
		NativeFieldInfoPtr_leaveWorldAfterGame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "leaveWorldAfterGame");
		NativeFieldInfoPtr_lastWinningStreak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "lastWinningStreak");
		NativeFieldInfoPtr_currentWinningStreak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "currentWinningStreak");
		NativeFieldInfoPtr_lastCardLeague = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "lastCardLeague");
		NativeFieldInfoPtr_currentCardLeague = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "currentCardLeague");
		NativeFieldInfoPtr_playerRenderingForUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "playerRenderingForUI");
		NativeFieldInfoPtr_opponentRenderingForUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "opponentRenderingForUI");
		NativeFieldInfoPtr_cardMessagesQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardMessagesQueue");
		NativeFieldInfoPtr_currentCardMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "currentCardMessage");
		NativeFieldInfoPtr_cardGameCardBetweenZoomAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, "cardGameCardBetweenZoomAnimation");
		NativeMethodInfoPtr_FindOwnComponents_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688562);
		NativeMethodInfoPtr_SetupMenu_Protected_Virtual_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688563);
		NativeMethodInfoPtr_GetCardWidth_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688564);
		NativeMethodInfoPtr_GetCardHeight_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688565);
		NativeMethodInfoPtr_GetCardSpacingHand_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688566);
		NativeMethodInfoPtr_GetVisibleScale_Public_Static_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688567);
		NativeMethodInfoPtr_SetLocalizedTexts_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688568);
		NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688569);
		NativeMethodInfoPtr_DoVisualRefresh_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688570);
		NativeMethodInfoPtr_DoesMenuNeedBlackVeil_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688571);
		NativeMethodInfoPtr_DoHideAnimation_Protected_Virtual_IEnumerator_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688572);
		NativeMethodInfoPtr_DoShowAnimation_Protected_Virtual_IEnumerator_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688573);
		NativeMethodInfoPtr_DefaultUIAnimation_Private_Void_Vector3_MenuTweenState_Boolean_Action_1_ITween_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688574);
		NativeMethodInfoPtr_UseAlphaTweens_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688575);
		NativeMethodInfoPtr_HideCompleted_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688576);
		NativeMethodInfoPtr_ShowCompleted_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688577);
		NativeMethodInfoPtr_GetGameStatus_Public_Static_MultiplayerCardGameStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688578);
		NativeMethodInfoPtr_IsUIActive_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688579);
		NativeMethodInfoPtr_ResetIsUIActive_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688580);
		NativeMethodInfoPtr_StartGame_Public_Static_Void_MultiplayerMinigameType_MultiplayerMinigameState_List_1_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688581);
		NativeMethodInfoPtr_RunStartGame_Private_Void_MultiplayerMinigameType_CardDeckType_MultiplayerMinigameState_List_1_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688582);
		NativeMethodInfoPtr_PlayerCancelledGame_Public_Static_Void_MultiplayerMinigameExitReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688583);
		NativeMethodInfoPtr_StopGame_Public_Static_Void_MultiplayerMinigameExitReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688584);
		NativeMethodInfoPtr_RunStopGame_Private_Void_MultiplayerMinigameExitReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688585);
		NativeMethodInfoPtr_StopAllTweens_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688586);
		NativeMethodInfoPtr_ClosePopup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688587);
		NativeMethodInfoPtr_ForceExit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688588);
		NativeMethodInfoPtr_ExitGame_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688589);
		NativeMethodInfoPtr_ClearValues_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688590);
		NativeMethodInfoPtr_ClearAnimationValues_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688591);
		NativeMethodInfoPtr_RematchRequestReceived_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688592);
		NativeMethodInfoPtr_HidePlayerSelection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688593);
		NativeMethodInfoPtr_SetImageAlphaToZero_Private_Void_Image_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688594);
		NativeMethodInfoPtr_ClearBoard_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688595);
		NativeMethodInfoPtr_SetOpponentCards_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688596);
		NativeMethodInfoPtr_DrawFromOpponentDeck_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688597);
		NativeMethodInfoPtr_GrayOutOpponentDeckIfNeeded_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688598);
		NativeMethodInfoPtr_SetPlayerCards_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688599);
		NativeMethodInfoPtr_DrawFromOwnDeck_Private_Void_CollectionCardData_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688600);
		NativeMethodInfoPtr_GrayOutPlayerDeckIfNeeded_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688601);
		NativeMethodInfoPtr_DiscardFromOwnDeck_Private_Void_CollectionCardData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688602);
		NativeMethodInfoPtr_DiscardFromOpponentDeck_Private_Void_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688603);
		NativeMethodInfoPtr_DiscardFromPlayerHand_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688604);
		NativeMethodInfoPtr_DiscardFromOpponentHand_Public_Void_Int32_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688605);
		NativeMethodInfoPtr_DiscardPlayerEffectCard_Public_Void_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688606);
		NativeMethodInfoPtr_DiscardOpponentEffectCard_Public_Void_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688607);
		NativeMethodInfoPtr_SetDeckImages_Private_Void_Il2CppReferenceArray_1_Image_CardBacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688608);
		NativeMethodInfoPtr_OnCardPressed_Public_Void_CardGameCard_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688609);
		NativeMethodInfoPtr_OnBoardSlotPressed_Public_Void_CardGameCard_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688610);
		NativeMethodInfoPtr_OnEffectSlotPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688611);
		NativeMethodInfoPtr_OnDiscardSlotPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688612);
		NativeMethodInfoPtr_CardSelected_Private_Void_CardGameCard_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688613);
		NativeMethodInfoPtr_GetSelectedCardIndex_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688614);
		NativeMethodInfoPtr_OnCardsDrawn_Public_Void_String_Int32_CollectionCardData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688615);
		NativeMethodInfoPtr_OnCardsDrawn_Public_Void_String_List_1_Int32_CollectionCardData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688616);
		NativeMethodInfoPtr_OnCardsDiscardFromDeck_Public_Void_String_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688617);
		NativeMethodInfoPtr_OnCardDrawFailed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688618);
		NativeMethodInfoPtr_OnDiscard_Public_Void_String_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688619);
		NativeMethodInfoPtr_OnDiscardFailed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688620);
		NativeMethodInfoPtr_OnDiscardEffect_Public_Void_String_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688621);
		NativeMethodInfoPtr_OnDiscardEffectFailed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688622);
		NativeMethodInfoPtr_OnMoveFailed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688623);
		NativeMethodInfoPtr_OnMoveConfirmed_Public_Void_String_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688624);
		NativeMethodInfoPtr_OnMoveConfirmedHelper_Public_Void_String_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688625);
		NativeMethodInfoPtr_OpponentHandToBoard_Public_Void_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688626);
		NativeMethodInfoPtr_OnEndTurnConfirmed_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688627);
		NativeMethodInfoPtr_OnGameEnded_Public_Void_String_MultiplayerMinigameExitReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688628);
		NativeMethodInfoPtr_OnGameEndedOnServer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688629);
		NativeMethodInfoPtr_UpdateBoardAppearance_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688630);
		NativeMethodInfoPtr_UpdatePlayerHandAppearance_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688631);
		NativeMethodInfoPtr_UpdatePlayerHandCardsColor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688632);
		NativeMethodInfoPtr_GetLastPlayerHandCardIndexInArray_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688633);
		NativeMethodInfoPtr_GetLastOpponentHandCardIndexInArray_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688634);
		NativeMethodInfoPtr_GetCardFire_Public_Int32_Card_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688635);
		NativeMethodInfoPtr_GetCardAir_Public_Int32_Card_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688636);
		NativeMethodInfoPtr_GetCardWater_Public_Int32_Card_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688637);
		NativeMethodInfoPtr_GetCardEarth_Public_Int32_Card_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688638);
		NativeMethodInfoPtr_UpdateWinnerScreenTournamentWinningStreak_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688639);
		NativeMethodInfoPtr_UpdateWinnerScreenTotalTournamentPointsLabel_Public_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688640);
		NativeMethodInfoPtr_UpdateRankImage_Public_Void_Int32_GameObject_Image_Image_TextMeshProUGUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688641);
		NativeMethodInfoPtr_HidePlayerRankImage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688642);
		NativeMethodInfoPtr_HideOpponentRankImage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688643);
		NativeMethodInfoPtr_SetRenderImages_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688644);
		NativeMethodInfoPtr_SetPlayerRenderImage_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688645);
		NativeMethodInfoPtr_SetOpponentRenderImage_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688646);
		NativeMethodInfoPtr_ResetCardMessages_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688647);
		NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688648);
		NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688649);
		NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688650);
		NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688651);
		NativeMethodInfoPtr_HelperTwoForEnqueueCardMessage_Private_Void_CardMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688652);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Int32_String_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688653);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688654);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688655);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688656);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688657);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_String_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688658);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688659);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_CollectionCardData_Int32_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688660);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688661);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Move_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688662);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_String_Move_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688663);
		NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_MultiplayerMinigameType_CardDeckType_MultiplayerMinigameState_List_1_String_String_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688664);
		NativeMethodInfoPtr_DequeueCardMessages_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688665);
		NativeMethodInfoPtr_IsNextCardMessage_Private_Boolean_CardMessageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688666);
		NativeMethodInfoPtr_IsCardMessage_Private_Boolean_CardMessageType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688667);
		NativeMethodInfoPtr_ShouldDoCardMessage_Private_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688668);
		NativeMethodInfoPtr_DoCardMessage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688669);
		NativeMethodInfoPtr_SetStakesResult_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688670);
		NativeMethodInfoPtr_SetTournamentResult_Public_Void_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688671);
		NativeMethodInfoPtr_GetTournamentTotalPointsBeforeCurrentGame_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688672);
		NativeMethodInfoPtr_GetTournamentGamePoints_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688673);
		NativeMethodInfoPtr_GetTournamentWinningStreakPoints_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688674);
		NativeMethodInfoPtr_GetTournamentWinningStreakBeforeCurrentGame_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688675);
		NativeMethodInfoPtr_GetCardGameSkillLevelBeforeCurrentGame_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688676);
		NativeMethodInfoPtr_ShowStakesResult_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688677);
		NativeMethodInfoPtr_ActivatePlayerBodyExpression_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688678);
		NativeMethodInfoPtr_ActivateOpponentBodyExpression_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688679);
		NativeMethodInfoPtr_OpenOrClosePlayerBodyExpressions_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688680);
		NativeMethodInfoPtr_PlayerBodyExpressionsHideOrShowButtonPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688681);
		NativeMethodInfoPtr_SetPlayerBodyExpressionButtons_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688682);
		NativeMethodInfoPtr_WinnerAnimationHidden_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688683);
		NativeMethodInfoPtr_WaitTODORematchAI_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688684);
		NativeMethodInfoPtr_ActivateWinnerParticles_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688685);
		NativeMethodInfoPtr_ActivateEndTurnHighlightAnimationIfNeeded_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688686);
		NativeMethodInfoPtr_DeactivateEndTurnHighlightAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688687);
		NativeMethodInfoPtr_ActivateDuelAnimation_Private_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688688);
		NativeMethodInfoPtr_ActivatePlayerCardGameHandAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688689);
		NativeMethodInfoPtr_ActivateOpponentCardGameHandAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688690);
		NativeMethodInfoPtr_ActivateFreeEmptySlotAnimations_Private_Void_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688691);
		NativeMethodInfoPtr_ActivateEmptySlotLocks_Private_Void_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688692);
		NativeMethodInfoPtr_DeactivateEmptySlotLocks_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688693);
		NativeMethodInfoPtr_ActivateCardTargetSlotAnimations_Private_Void_Card_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688694);
		NativeMethodInfoPtr_DeactivateBoardCardsAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688695);
		NativeMethodInfoPtr_GetDrawFromPlayerDeckAnimationEndPosition_Public_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688696);
		NativeMethodInfoPtr_GetDrawFromOpponentDeckAnimationEndPosition_Public_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688697);
		NativeMethodInfoPtr_ShowCardAfterDrawFromPlayerDeck_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688698);
		NativeMethodInfoPtr_ShowCardAfterDrawFromOpponentDeck_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688699);
		NativeMethodInfoPtr_ShowCardAfterDiscardFromDeck_Public_Void_CollectionCardData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688700);
		NativeMethodInfoPtr_ShowCardAfterHandToBoard_Public_Void_Int32_CollectionCardData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688701);
		NativeMethodInfoPtr_ShowCardAfterHandToDiscard_Public_Void_CollectionCardData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688702);
		NativeMethodInfoPtr_ShowDiscardCardAfterEffectToDiscard_Public_Void_CollectionCardData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688703);
		NativeMethodInfoPtr_Rotate180Ended_Public_Void_CardGameCard_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688704);
		NativeMethodInfoPtr_PlayerHandToBoardAnimationEnded_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688705);
		NativeMethodInfoPtr_OpponentHandToBoardAnimationEnded_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688706);
		NativeMethodInfoPtr_PlayerEffectToDiscardAnimationEnded_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688707);
		NativeMethodInfoPtr_OpponentEffectToDiscardAnimationEnded_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688708);
		NativeMethodInfoPtr_BoardGameStartAnimationEnded_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688709);
		NativeMethodInfoPtr_PlayCardGameTurnAnimation_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688710);
		NativeMethodInfoPtr_ActivateZoomAnimation_Public_Void_Card_Boolean_Vector3_CardGameCard_Boolean_CardType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688711);
		NativeMethodInfoPtr_StartDeactivateZoomAnimation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688712);
		NativeMethodInfoPtr_ZoomAnimationDeactivated_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688713);
		NativeMethodInfoPtr_IsZoomAnimationActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688714);
		NativeMethodInfoPtr_DoEffectOrActionImpactParticle_Private_Void_CollectionCardData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688715);
		NativeMethodInfoPtr_OnLeaveWorldCalled_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688716);
		NativeMethodInfoPtr_ExitPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688717);
		NativeMethodInfoPtr_WinnerExitPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688718);
		NativeMethodInfoPtr_EndTurnPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688719);
		NativeMethodInfoPtr_RematchPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688720);
		NativeMethodInfoPtr_HardwareBackButtonPressed_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688721);
		NativeMethodInfoPtr_NegativeButtonPressed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688722);
		NativeMethodInfoPtr_OnMisclick_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688723);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688724);
		NativeMethodInfoPtr__ExitPressed_b__484_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr, 100688726);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461609, XrefRangeEnd = 461613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void FindOwnComponents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_FindOwnComponents_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461613, XrefRangeEnd = 461727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetupMenu(int width, int height)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&width);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &height;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetupMenu_Protected_Virtual_Void_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe float GetCardWidth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardWidth_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetCardHeight()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardHeight_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe float GetCardSpacingHand()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardSpacingHand_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461727, XrefRangeEnd = 461731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 GetVisibleScale()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetVisibleScale_Public_Static_Vector3_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461731, XrefRangeEnd = 461746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetLocalizedTexts()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetLocalizedTexts_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461746, XrefRangeEnd = 461807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461807, XrefRangeEnd = 461855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void DoVisualRefresh()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DoVisualRefresh_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe override bool DoesMenuNeedBlackVeil()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DoesMenuNeedBlackVeil_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461855, XrefRangeEnd = 461858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override IEnumerator DoHideAnimation(bool doInstant = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&doInstant);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DoHideAnimation_Protected_Virtual_IEnumerator_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461858, XrefRangeEnd = 461861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override IEnumerator DoShowAnimation(bool doInstant = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&doInstant);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DoShowAnimation_Protected_Virtual_IEnumerator_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 461909, RefRangeEnd = 461910, XrefRangeStart = 461861, XrefRangeEnd = 461909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DefaultUIAnimation(Vector3 newLocalScale, MenuTweenState newState, bool forced, Il2CppSystem.Action<ITween<Vector3>> doAfterTween)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&newLocalScale);
		*(MenuTweenState**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &newState;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &forced;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)doAfterTween);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DefaultUIAnimation_Private_Void_Vector3_MenuTweenState_Boolean_Action_1_ITween_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 461916, RefRangeEnd = 461920, XrefRangeStart = 461910, XrefRangeEnd = 461916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void UseAlphaTweens()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UseAlphaTweens_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 461926, RefRangeEnd = 461927, XrefRangeStart = 461920, XrefRangeEnd = 461926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideCompleted()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideCompleted_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461927, XrefRangeEnd = 461931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCompleted()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCompleted_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 461960, RefRangeEnd = 461962, XrefRangeStart = 461931, XrefRangeEnd = 461960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MultiplayerMinigameUtility.MultiplayerCardGameStatus GetGameStatus()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGameStatus_Public_Static_MultiplayerCardGameStatus_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MultiplayerMinigameUtility.MultiplayerCardGameStatus>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461962, XrefRangeEnd = 461966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsUIActive()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsUIActive_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 461966, XrefRangeEnd = 461970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ResetIsUIActive()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetIsUIActive_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 462062, RefRangeEnd = 462065, XrefRangeStart = 461970, XrefRangeEnd = 462062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StartGame(MultiplayerMinigameType gameType, MultiplayerMinigameUtility.MultiplayerMinigameState startState, List<string> players, string startingPlayer, string gameID = null)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&gameType);
		*(MultiplayerMinigameUtility.MultiplayerMinigameState**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &startState;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)players);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(startingPlayer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(gameID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartGame_Public_Static_Void_MultiplayerMinigameType_MultiplayerMinigameState_List_1_String_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 462774, RefRangeEnd = 462775, XrefRangeStart = 462065, XrefRangeEnd = 462774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RunStartGame(MultiplayerMinigameType gameType, CardDeckType deckType, MultiplayerMinigameUtility.MultiplayerMinigameState startState, List<string> players, string startingPlayer, string gameID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&gameType);
		*(CardDeckType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &deckType;
		*(MultiplayerMinigameUtility.MultiplayerMinigameState**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &startState;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)players);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(startingPlayer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(gameID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RunStartGame_Private_Void_MultiplayerMinigameType_CardDeckType_MultiplayerMinigameState_List_1_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 462824, RefRangeEnd = 462825, XrefRangeStart = 462775, XrefRangeEnd = 462824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayerCancelledGame(MultiplayerMinigameUtility.MultiplayerMinigameExitReason exitReason, string cancellerID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&exitReason);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(cancellerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerCancelledGame_Public_Static_Void_MultiplayerMinigameExitReason_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 462900, RefRangeEnd = 462903, XrefRangeStart = 462825, XrefRangeEnd = 462900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StopGame(MultiplayerMinigameUtility.MultiplayerMinigameExitReason exitReason, string cancellerID = "")
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&exitReason);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(cancellerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopGame_Public_Static_Void_MultiplayerMinigameExitReason_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 462944, RefRangeEnd = 462946, XrefRangeStart = 462903, XrefRangeEnd = 462944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RunStopGame(MultiplayerMinigameUtility.MultiplayerMinigameExitReason exitReason, string cancellerID)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&exitReason);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(cancellerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RunStopGame_Private_Void_MultiplayerMinigameExitReason_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 462946, XrefRangeEnd = 462962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StopAllTweens()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StopAllTweens_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 462973, RefRangeEnd = 462978, XrefRangeStart = 462962, XrefRangeEnd = 462973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClosePopup()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClosePopup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 462978, XrefRangeEnd = 462986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ForceExit()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceExit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 462986, XrefRangeEnd = 462991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExitGame(bool softExit = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&softExit);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ExitGame_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 462999, RefRangeEnd = 463002, XrefRangeStart = 462991, XrefRangeEnd = 462999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearValues()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearValues_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 463285, RefRangeEnd = 463287, XrefRangeStart = 463002, XrefRangeEnd = 463285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearAnimationValues()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearAnimationValues_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 463287, XrefRangeEnd = 463297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RematchRequestReceived()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RematchRequestReceived_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463331, RefRangeEnd = 463332, XrefRangeStart = 463297, XrefRangeEnd = 463331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HidePlayerSelection()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HidePlayerSelection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetImageAlphaToZero(Image image)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)image);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetImageAlphaToZero_Private_Void_Image_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 463332, XrefRangeEnd = 463334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearBoard()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearBoard_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 463334, XrefRangeEnd = 463430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetOpponentCards(int handSize, int deckSize)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&handSize);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &deckSize;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetOpponentCards_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463451, RefRangeEnd = 463452, XrefRangeStart = 463430, XrefRangeEnd = 463451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DrawFromOpponentDeck(bool playDrawFromOpponentDeckAnimation = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&playDrawFromOpponentDeckAnimation);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DrawFromOpponentDeck_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 463456, RefRangeEnd = 463458, XrefRangeStart = 463452, XrefRangeEnd = 463456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GrayOutOpponentDeckIfNeeded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GrayOutOpponentDeckIfNeeded_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 463458, XrefRangeEnd = 463549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerCards(int handSize, int deckSize)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&handSize);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &deckSize;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerCards_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463592, RefRangeEnd = 463593, XrefRangeStart = 463549, XrefRangeEnd = 463592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DrawFromOwnDeck(CardConfigData.CollectionCardData drawnCard, bool playDrawFromOwnDeckAnimation = true, bool useSlowVersion = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&drawnCard);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &playDrawFromOwnDeckAnimation;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &useSlowVersion;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DrawFromOwnDeck_Private_Void_CollectionCardData_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 463597, RefRangeEnd = 463599, XrefRangeStart = 463593, XrefRangeEnd = 463597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void GrayOutPlayerDeckIfNeeded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GrayOutPlayerDeckIfNeeded_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463610, RefRangeEnd = 463611, XrefRangeStart = 463599, XrefRangeEnd = 463610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DiscardFromOwnDeck(CardConfigData.CollectionCardData discardCard, bool isSlowVersion)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&discardCard);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isSlowVersion;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DiscardFromOwnDeck_Private_Void_CollectionCardData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463622, RefRangeEnd = 463623, XrefRangeStart = 463611, XrefRangeEnd = 463622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DiscardFromOpponentDeck(CardConfigData.CollectionCardData discardCard)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&discardCard);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DiscardFromOpponentDeck_Private_Void_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463681, RefRangeEnd = 463682, XrefRangeStart = 463623, XrefRangeEnd = 463681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DiscardFromPlayerHand(int cardIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardIndex);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DiscardFromPlayerHand_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463728, RefRangeEnd = 463729, XrefRangeStart = 463682, XrefRangeEnd = 463728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DiscardFromOpponentHand(int cardIndex, CardConfigData.CollectionCardData cardData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cardIndex);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardData;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DiscardFromOpponentHand_Public_Void_Int32_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463740, RefRangeEnd = 463741, XrefRangeStart = 463729, XrefRangeEnd = 463740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DiscardPlayerEffectCard(CardConfigData.CollectionCardData cardData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DiscardPlayerEffectCard_Public_Void_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463752, RefRangeEnd = 463753, XrefRangeStart = 463741, XrefRangeEnd = 463752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DiscardOpponentEffectCard(CardConfigData.CollectionCardData cardData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DiscardOpponentEffectCard_Public_Void_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 463758, RefRangeEnd = 463760, XrefRangeStart = 463753, XrefRangeEnd = 463758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetDeckImages(Il2CppReferenceArray<Image> images, CardBacks cardBack)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)images);
		*(CardBacks**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardBack;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetDeckImages_Private_Void_Il2CppReferenceArray_1_Image_CardBacks_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 463760, XrefRangeEnd = 463767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnCardPressed(CardGameCard cardGameCard)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnCardPressed_Public_Void_CardGameCard_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463795, RefRangeEnd = 463796, XrefRangeStart = 463767, XrefRangeEnd = 463795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnBoardSlotPressed(CardGameCard cardGameCard)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnBoardSlotPressed_Public_Void_CardGameCard_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 463796, XrefRangeEnd = 463879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEffectSlotPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnEffectSlotPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 463949, RefRangeEnd = 463950, XrefRangeStart = 463879, XrefRangeEnd = 463949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDiscardSlotPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnDiscardSlotPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 463971, RefRangeEnd = 463973, XrefRangeStart = 463950, XrefRangeEnd = 463971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CardSelected(CardGameCard cardGameCard)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CardSelected_Private_Void_CardGameCard_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetSelectedCardIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSelectedCardIndex_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 463973, XrefRangeEnd = 463986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnCardsDrawn(string deckOwner, int cardAmount, CardConfigData.CollectionCardData cardThatCausedDraw, int cardThatCausedDrawPlayerIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(deckOwner);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardAmount;
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardThatCausedDraw;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardThatCausedDrawPlayerIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnCardsDrawn_Public_Void_String_Int32_CollectionCardData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464004, RefRangeEnd = 464005, XrefRangeStart = 463986, XrefRangeEnd = 464004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnCardsDrawn(string deckOwner, List<int> cards, CardConfigData.CollectionCardData cardThatCausedDraw, int cardThatCausedDrawPlayerIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(deckOwner);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cards);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardThatCausedDraw;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardThatCausedDrawPlayerIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnCardsDrawn_Public_Void_String_List_1_Int32_CollectionCardData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464039, RefRangeEnd = 464040, XrefRangeStart = 464005, XrefRangeEnd = 464039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnCardsDiscardFromDeck(string deckOwner, List<int> cards)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(deckOwner);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cards);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnCardsDiscardFromDeck_Public_Void_String_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464047, RefRangeEnd = 464048, XrefRangeStart = 464040, XrefRangeEnd = 464047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnCardDrawFailed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnCardDrawFailed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464085, RefRangeEnd = 464086, XrefRangeStart = 464048, XrefRangeEnd = 464085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDiscard(string discardingPlayer, List<int> cards)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(discardingPlayer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cards);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnDiscard_Public_Void_String_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464086, XrefRangeEnd = 464093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDiscardFailed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnDiscardFailed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464111, RefRangeEnd = 464112, XrefRangeStart = 464093, XrefRangeEnd = 464111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDiscardEffect(string discardingPlayer, CardConfigData.CollectionCardData card)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(discardingPlayer);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &card;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnDiscardEffect_Public_Void_String_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464112, XrefRangeEnd = 464119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDiscardEffectFailed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnDiscardEffectFailed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464126, RefRangeEnd = 464127, XrefRangeStart = 464119, XrefRangeEnd = 464126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnMoveFailed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnMoveFailed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464149, RefRangeEnd = 464150, XrefRangeStart = 464127, XrefRangeEnd = 464149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnMoveConfirmed(string owner, BSONObject moveBSON)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(owner);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)moveBSON);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnMoveConfirmed_Public_Void_String_BSONObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464176, RefRangeEnd = 464177, XrefRangeStart = 464150, XrefRangeEnd = 464176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnMoveConfirmedHelper(string owner, MultiplayerMinigameUtility.MultiplayerCardGameStatus.Move move)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(owner);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)move));
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnMoveConfirmedHelper_Public_Void_String_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464220, RefRangeEnd = 464221, XrefRangeStart = 464177, XrefRangeEnd = 464220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OpponentHandToBoard(MultiplayerMinigameUtility.MultiplayerCardGameStatus.Move move)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)move));
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OpponentHandToBoard_Public_Void_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464236, RefRangeEnd = 464237, XrefRangeStart = 464221, XrefRangeEnd = 464236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEndTurnConfirmed(string owner, bool success)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(owner);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &success;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnEndTurnConfirmed_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 464241, RefRangeEnd = 464243, XrefRangeStart = 464237, XrefRangeEnd = 464241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnGameEnded(string winner, MultiplayerMinigameUtility.MultiplayerMinigameExitReason exitReason)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(winner);
		*(MultiplayerMinigameUtility.MultiplayerMinigameExitReason**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &exitReason;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnGameEnded_Public_Void_String_MultiplayerMinigameExitReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464243, XrefRangeEnd = 464244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnGameEndedOnServer()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnGameEndedOnServer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 464295, RefRangeEnd = 464298, XrefRangeStart = 464244, XrefRangeEnd = 464295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBoardAppearance()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBoardAppearance_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 464319, RefRangeEnd = 464322, XrefRangeStart = 464298, XrefRangeEnd = 464319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePlayerHandAppearance()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePlayerHandAppearance_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 464358, RefRangeEnd = 464362, XrefRangeStart = 464322, XrefRangeEnd = 464358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdatePlayerHandCardsColor()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdatePlayerHandCardsColor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464362, XrefRangeEnd = 464364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetLastPlayerHandCardIndexInArray()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastPlayerHandCardIndexInArray_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464364, XrefRangeEnd = 464366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetLastOpponentHandCardIndexInArray()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastOpponentHandCardIndexInArray_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 464369, RefRangeEnd = 464382, XrefRangeStart = 464366, XrefRangeEnd = 464369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetCardFire(Card card, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardFire_Public_Int32_Card_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 464385, RefRangeEnd = 464398, XrefRangeStart = 464382, XrefRangeEnd = 464385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetCardAir(Card card, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardAir_Public_Int32_Card_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 464401, RefRangeEnd = 464414, XrefRangeStart = 464398, XrefRangeEnd = 464401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetCardWater(Card card, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardWater_Public_Int32_Card_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 464417, RefRangeEnd = 464429, XrefRangeStart = 464414, XrefRangeEnd = 464417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetCardEarth(Card card, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardEarth_Public_Int32_Card_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 464530, RefRangeEnd = 464533, XrefRangeStart = 464429, XrefRangeEnd = 464530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateWinnerScreenTournamentWinningStreak(int winningStreakCount, bool activateParticle = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&winningStreakCount);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &activateParticle;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateWinnerScreenTournamentWinningStreak_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 464540, RefRangeEnd = 464542, XrefRangeStart = 464533, XrefRangeEnd = 464540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool UpdateWinnerScreenTotalTournamentPointsLabel(int currentTournamentPoints, bool isFadeOutDone = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&currentTournamentPoints);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isFadeOutDone;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateWinnerScreenTotalTournamentPointsLabel_Public_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 464583, RefRangeEnd = 464586, XrefRangeStart = 464542, XrefRangeEnd = 464583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateRankImage(int skillLevel, GameObject wrapperGameObject, Image leftImage, Image rightImage, TextMeshProUGUI tierLabel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&skillLevel);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)wrapperGameObject);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)leftImage);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)rightImage);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tierLabel);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateRankImage_Public_Void_Int32_GameObject_Image_Image_TextMeshProUGUI_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464586, XrefRangeEnd = 464588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HidePlayerRankImage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HidePlayerRankImage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464588, XrefRangeEnd = 464590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HideOpponentRankImage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HideOpponentRankImage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464590, XrefRangeEnd = 464592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetRenderImages()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetRenderImages_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 464629, RefRangeEnd = 464631, XrefRangeStart = 464592, XrefRangeEnd = 464629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerRenderImage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerRenderImage_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 464679, RefRangeEnd = 464681, XrefRangeStart = 464631, XrefRangeEnd = 464679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetOpponentRenderImage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetOpponentRenderImage_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 464685, RefRangeEnd = 464687, XrefRangeStart = 464681, XrefRangeEnd = 464685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetCardMessages()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetCardMessages_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 464692, RefRangeEnd = 464701, XrefRangeStart = 464687, XrefRangeEnd = 464692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardMessage HelperOneForEnqueueCardMessage(CardMessageType cardMessageType, float delayTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cardMessageType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new CardMessage(pointer);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 464716, RefRangeEnd = 464718, XrefRangeStart = 464701, XrefRangeEnd = 464716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardMessage HelperOneForEnqueueCardMessage(CardMessageType cardMessageType, float delayTime, bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&cardMessageType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &flag;
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new CardMessage(pointer);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464733, RefRangeEnd = 464734, XrefRangeStart = 464718, XrefRangeEnd = 464733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardMessage HelperOneForEnqueueCardMessage(CardMessageType cardMessageType, float delayTime, string string1, bool flag)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&cardMessageType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(string1);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &flag;
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new CardMessage(pointer);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464749, RefRangeEnd = 464750, XrefRangeStart = 464734, XrefRangeEnd = 464749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardMessage HelperOneForEnqueueCardMessage(CardMessageType cardMessageType, float delayTime, string string1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&cardMessageType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(string1);
		Unsafe.SkipInit(out System.IntPtr intPtr);
		System.IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperOneForEnqueueCardMessage_Private_CardMessage_CardMessageType_Single_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr);
		Il2CppException.RaiseExceptionIfNecessary(intPtr);
		return new CardMessage(pointer);
	}

	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 464754, RefRangeEnd = 464767, XrefRangeStart = 464750, XrefRangeEnd = 464754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void HelperTwoForEnqueueCardMessage(CardMessage cardMessage)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)cardMessage));
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HelperTwoForEnqueueCardMessage_Private_Void_CardMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464769, RefRangeEnd = 464770, XrefRangeStart = 464767, XrefRangeEnd = 464769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, int int1, string string1, bool flag, float delayTime = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&cardMessageType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &int1;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(string1);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &flag;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Int32_String_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 464772, RefRangeEnd = 464780, XrefRangeStart = 464770, XrefRangeEnd = 464772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, float delayTime = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cardMessageType);
		*(float**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 464782, RefRangeEnd = 464786, XrefRangeStart = 464780, XrefRangeEnd = 464782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, CardConfigData.CollectionCardData collectionCardData, float delayTime = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&cardMessageType);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &collectionCardData;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 464788, RefRangeEnd = 464791, XrefRangeStart = 464786, XrefRangeEnd = 464788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, CardConfigData.CollectionCardData collectionCardData, int int1, float delayTime = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&cardMessageType);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &collectionCardData;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &int1;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464791, XrefRangeEnd = 464793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, CardConfigData.CollectionCardData collectionCardData, bool flag, float delayTime = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&cardMessageType);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &collectionCardData;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &flag;
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464795, RefRangeEnd = 464796, XrefRangeStart = 464793, XrefRangeEnd = 464795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, CardConfigData.CollectionCardData collectionCardData, string string1, bool flag, float delayTime = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&cardMessageType);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &collectionCardData;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(string1);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &flag;
		*(float**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_String_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464796, XrefRangeEnd = 464798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, CardConfigData.CollectionCardData collectionCardData, string string1, float delayTime = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&cardMessageType);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &collectionCardData;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(string1);
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464800, RefRangeEnd = 464801, XrefRangeStart = 464798, XrefRangeEnd = 464800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, CardConfigData.CollectionCardData collectionCardData1, CardConfigData.CollectionCardData collectionCardData2, int int1, bool flag, float delayTime = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&cardMessageType);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &collectionCardData1;
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &collectionCardData2;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &int1;
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &flag;
		*(float**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &delayTime;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_CollectionCardData_CollectionCardData_Int32_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464801, XrefRangeEnd = 464803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, string string1, float delay = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&cardMessageType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(string1);
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &delay;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 464805, RefRangeEnd = 464807, XrefRangeStart = 464803, XrefRangeEnd = 464805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, MultiplayerMinigameUtility.MultiplayerCardGameStatus.Move move, float delay = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&cardMessageType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)move));
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &delay;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_Move_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464807, XrefRangeEnd = 464809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, string string1, MultiplayerMinigameUtility.MultiplayerCardGameStatus.Move move, float delay = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&cardMessageType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(string1);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)move));
		*(float**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &delay;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_String_Move_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464809, XrefRangeEnd = 464811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EnqueueCardMessage(CardMessageType cardMessageType, MultiplayerMinigameType gameType, CardDeckType deckType, MultiplayerMinigameUtility.MultiplayerMinigameState startState, List<string> players, string startingPlayer, string gameID, float delay = 0f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[8];
		*ptr = (nint)(&cardMessageType);
		*(MultiplayerMinigameType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gameType;
		*(CardDeckType**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &deckType;
		*(MultiplayerMinigameUtility.MultiplayerMinigameState**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &startState;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)players);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(startingPlayer);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(gameID);
		*(float**)((byte*)ptr + checked((nuint)7u * unchecked((nuint)sizeof(System.IntPtr)))) = &delay;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EnqueueCardMessage_Private_Void_CardMessageType_MultiplayerMinigameType_CardDeckType_MultiplayerMinigameState_List_1_String_String_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 464815, RefRangeEnd = 464817, XrefRangeStart = 464811, XrefRangeEnd = 464815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DequeueCardMessages()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DequeueCardMessages_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464817, XrefRangeEnd = 464819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsNextCardMessage(CardMessageType cardMessageType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&cardMessageType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsNextCardMessage_Private_Boolean_CardMessageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 464819, XrefRangeEnd = 464831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsCardMessage(CardMessageType cardMessageType, int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cardMessageType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCardMessage_Private_Boolean_CardMessageType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 464838, RefRangeEnd = 464839, XrefRangeStart = 464831, XrefRangeEnd = 464838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool ShouldDoCardMessage(float deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&deltaTime);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldDoCardMessage_Private_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 465401, RefRangeEnd = 465402, XrefRangeStart = 464839, XrefRangeEnd = 465401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoCardMessage()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoCardMessage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465402, XrefRangeEnd = 465407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetStakesResult(int resultForThisPlayer)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&resultForThisPlayer);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetStakesResult_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetTournamentResult(int ratingBeforeCurrentGame, int baseRatingDifference, int winStreakBonus, int winStreakBeforeCurrentGame, int skillLevelBeforeCurrentGame)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[5];
		*ptr = (nint)(&ratingBeforeCurrentGame);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &baseRatingDifference;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &winStreakBonus;
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &winStreakBeforeCurrentGame;
		*(int**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &skillLevelBeforeCurrentGame;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTournamentResult_Public_Void_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetTournamentTotalPointsBeforeCurrentGame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTournamentTotalPointsBeforeCurrentGame_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetTournamentGamePoints()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTournamentGamePoints_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetTournamentWinningStreakPoints()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTournamentWinningStreakPoints_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetTournamentWinningStreakBeforeCurrentGame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTournamentWinningStreakBeforeCurrentGame_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe int GetCardGameSkillLevelBeforeCurrentGame()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardGameSkillLevelBeforeCurrentGame_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 465432, RefRangeEnd = 465435, XrefRangeStart = 465407, XrefRangeEnd = 465432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowStakesResult(int amount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&amount);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowStakesResult_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465435, XrefRangeEnd = 465472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivatePlayerBodyExpression(int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&index);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivatePlayerBodyExpression_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 465489, RefRangeEnd = 465490, XrefRangeStart = 465472, XrefRangeEnd = 465489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateOpponentBodyExpression(string playerID, int index)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &index;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateOpponentBodyExpression_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465490, XrefRangeEnd = 465496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OpenOrClosePlayerBodyExpressions()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OpenOrClosePlayerBodyExpressions_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465496, XrefRangeEnd = 465528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayerBodyExpressionsHideOrShowButtonPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerBodyExpressionsHideOrShowButtonPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465550, RefRangeEnd = 465552, XrefRangeStart = 465528, XrefRangeEnd = 465550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetPlayerBodyExpressionButtons(bool enabled)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&enabled);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerBodyExpressionButtons_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465552, XrefRangeEnd = 465557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void WinnerAnimationHidden()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WinnerAnimationHidden_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465557, XrefRangeEnd = 465560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator WaitTODORematchAI()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WaitTODORematchAI_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 465592, RefRangeEnd = 465593, XrefRangeStart = 465560, XrefRangeEnd = 465592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateWinnerParticles(bool playerWon)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&playerWon);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateWinnerParticles_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 465614, RefRangeEnd = 465618, XrefRangeStart = 465593, XrefRangeEnd = 465614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateEndTurnHighlightAnimationIfNeeded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateEndTurnHighlightAnimationIfNeeded_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465618, XrefRangeEnd = 465619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateEndTurnHighlightAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateEndTurnHighlightAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465631, RefRangeEnd = 465633, XrefRangeStart = 465619, XrefRangeEnd = 465631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateDuelAnimation(Vector3 wantedPosition)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&wantedPosition);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateDuelAnimation_Private_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465633, XrefRangeEnd = 465634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivatePlayerCardGameHandAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivatePlayerCardGameHandAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465634, XrefRangeEnd = 465635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateOpponentCardGameHandAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateOpponentCardGameHandAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465635, XrefRangeEnd = 465640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateFreeEmptySlotAnimations(Card card)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateFreeEmptySlotAnimations_Private_Void_Card_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465640, XrefRangeEnd = 465645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateEmptySlotLocks(Card card)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateEmptySlotLocks_Private_Void_Card_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 465650, RefRangeEnd = 465654, XrefRangeStart = 465645, XrefRangeEnd = 465650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateEmptySlotLocks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateEmptySlotLocks_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 465669, RefRangeEnd = 465672, XrefRangeStart = 465654, XrefRangeEnd = 465669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateCardTargetSlotAnimations(Card card)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&card);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateCardTargetSlotAnimations_Private_Void_Card_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 465675, RefRangeEnd = 465679, XrefRangeStart = 465672, XrefRangeEnd = 465675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateBoardCardsAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DeactivateBoardCardsAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465689, RefRangeEnd = 465691, XrefRangeStart = 465679, XrefRangeEnd = 465689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector3 GetDrawFromPlayerDeckAnimationEndPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDrawFromPlayerDeckAnimationEndPosition_Public_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465701, RefRangeEnd = 465703, XrefRangeStart = 465691, XrefRangeEnd = 465701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Vector3 GetDrawFromOpponentDeckAnimationEndPosition()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDrawFromOpponentDeckAnimationEndPosition_Public_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465717, RefRangeEnd = 465719, XrefRangeStart = 465703, XrefRangeEnd = 465717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardAfterDrawFromPlayerDeck()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardAfterDrawFromPlayerDeck_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465722, RefRangeEnd = 465724, XrefRangeStart = 465719, XrefRangeEnd = 465722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardAfterDrawFromOpponentDeck()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardAfterDrawFromOpponentDeck_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 465726, RefRangeEnd = 465727, XrefRangeStart = 465724, XrefRangeEnd = 465726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardAfterDiscardFromDeck(CardConfigData.CollectionCardData cardData, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cardData);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardAfterDiscardFromDeck_Public_Void_CollectionCardData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 465754, RefRangeEnd = 465755, XrefRangeStart = 465727, XrefRangeEnd = 465754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardAfterHandToBoard(int slotIndex, CardConfigData.CollectionCardData cardData, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&slotIndex);
		*(CardConfigData.CollectionCardData**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardData;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardAfterHandToBoard_Public_Void_Int32_CollectionCardData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465755, XrefRangeEnd = 465757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowCardAfterHandToDiscard(CardConfigData.CollectionCardData cardData, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cardData);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowCardAfterHandToDiscard_Public_Void_CollectionCardData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465757, XrefRangeEnd = 465759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShowDiscardCardAfterEffectToDiscard(CardConfigData.CollectionCardData cardData, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cardData);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShowDiscardCardAfterEffectToDiscard_Public_Void_CollectionCardData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465759, XrefRangeEnd = 465764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Rotate180Ended(CardGameCard cardGameCard, bool isOpponent)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Rotate180Ended_Public_Void_CardGameCard_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void PlayerHandToBoardAnimationEnded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerHandToBoardAnimationEnded_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void OpponentHandToBoardAnimationEnded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OpponentHandToBoardAnimationEnded_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void PlayerEffectToDiscardAnimationEnded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerEffectToDiscardAnimationEnded_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void OpponentEffectToDiscardAnimationEnded()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OpponentEffectToDiscardAnimationEnded_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void BoardGameStartAnimationEnded(bool isOpponentTurn)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&isOpponentTurn);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_BoardGameStartAnimationEnded_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 465774, RefRangeEnd = 465777, XrefRangeStart = 465764, XrefRangeEnd = 465774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayCardGameTurnAnimation(bool isOpponentTurn, bool isStartGame)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&isOpponentTurn);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isStartGame;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayCardGameTurnAnimation_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 465814, RefRangeEnd = 465815, XrefRangeStart = 465777, XrefRangeEnd = 465814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateZoomAnimation(Card card, bool isGold, Vector3 position, CardGameCard cardGameCard, bool isOpponent, CardType cardType)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = (nint)(&card);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isGold;
		*(Vector3**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &position;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)cardGameCard);
		*(bool**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &isOpponent;
		*(CardType**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &cardType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ActivateZoomAnimation_Public_Void_Card_Boolean_Vector3_CardGameCard_Boolean_CardType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465815, XrefRangeEnd = 465824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void StartDeactivateZoomAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartDeactivateZoomAnimation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465824, XrefRangeEnd = 465834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ZoomAnimationDeactivated()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ZoomAnimationDeactivated_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465843, RefRangeEnd = 465845, XrefRangeStart = 465834, XrefRangeEnd = 465843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsZoomAnimationActive()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsZoomAnimationActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465883, RefRangeEnd = 465885, XrefRangeStart = 465845, XrefRangeEnd = 465883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DoEffectOrActionImpactParticle(CardConfigData.CollectionCardData collectionCardData, int playerIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&collectionCardData);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &playerIndex;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoEffectOrActionImpactParticle_Private_Void_CollectionCardData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 465885, RefRangeEnd = 465886, XrefRangeStart = 465885, XrefRangeEnd = 465885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnLeaveWorldCalled()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_OnLeaveWorldCalled_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 465936, RefRangeEnd = 465938, XrefRangeStart = 465886, XrefRangeEnd = 465936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ExitPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ExitPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 465964, RefRangeEnd = 465965, XrefRangeStart = 465938, XrefRangeEnd = 465964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void WinnerExitPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_WinnerExitPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465965, XrefRangeEnd = 465979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EndTurnPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EndTurnPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 465979, XrefRangeEnd = 466081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RematchPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RematchPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466081, XrefRangeEnd = 466082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void HardwareBackButtonPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_HardwareBackButtonPressed_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NegativeButtonPressed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_NegativeButtonPressed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnMisclick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_OnMisclick_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466082, XrefRangeEnd = 466088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CardGameUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CardGameUI>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 466088, XrefRangeEnd = 466178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void _ExitPressed_b__484_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ExitPressed_b__484_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CardGameUI(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
