using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Kernys.Bson;

public static class MultiplayerMinigameUtility : Il2CppSystem.Object
{
	public enum MultiplayerMinigameState
	{
		None,
		WaitingForPlayers,
		WaitingToStart,
		Playing,
		GameOver,
		Cancelled,
		END_OF_THE_ENUM
	}

	public enum MultiplayerMinigameExitReason
	{
		Unknown,
		GameOver,
		OpponentLeft,
		LocalPlayerLeft,
		LocalPlayerUnavailable,
		InvalidGameSetup,
		RequestCancelled,
		ServerError,
		Disconnected,
		Forfeit,
		END_OF_THE_ENUM
	}

	public enum MultiplayerMinigameAction
	{
		ChallengeRequest,
		ChallengeRequestReply,
		AcceptChallengeRequest,
		CancelChallenge,
		UpdateChallenge,
		MatchmakingRequest,
		MatchmakingReject,
		MatchmakingRejectNull,
		GameRequest,
		GameRequestReply,
		AcceptGameRequest,
		ReadyToPlay,
		Cancel,
		CancelAll,
		CancelAllNull,
		StartGame,
		Move,
		EndTurn,
		WinnerSet,
		WagerPaid,
		RatingAdjusted,
		RematchRequest,
		RematchRequestReply,
		AcceptRematch,
		BodyExpression,
		END_OF_THE_ENUM
	}

	public class MultiplayerMinigameStatus : Il2CppSystem.Object
	{
		private static readonly System.IntPtr NativeFieldInfoPtr_gameID;

		private static readonly System.IntPtr NativeFieldInfoPtr_gameType;

		private static readonly System.IntPtr NativeFieldInfoPtr_gameState;

		private static readonly System.IntPtr NativeFieldInfoPtr_turn;

		private static readonly System.IntPtr NativeFieldInfoPtr_players;

		private static readonly System.IntPtr NativeFieldInfoPtr_readyPlayers;

		private static readonly System.IntPtr NativeFieldInfoPtr_startTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_winner;

		private static readonly System.IntPtr NativeFieldInfoPtr_turnStartTime;

		private static readonly System.IntPtr NativeFieldInfoPtr_turnDurationInSeconds;

		private static readonly System.IntPtr NativeFieldInfoPtr_currentTurnNumber;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_MultiplayerMinigameType_List_1_String_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetState_Public_Void_MultiplayerMinigameState_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetTurn_Public_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetTurnEndTime_Public_DateTime_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentTurnNumber_Public_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsPlayerTurn_Public_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetWinner_Public_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetState_Public_MultiplayerMinigameState_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayers_Public_List_1_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerIndex_Public_Int32_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsAIGame_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_IsTournamentGame_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetGameType_Public_MultiplayerMinigameType_0;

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

		public unsafe MultiplayerMinigameState gameState
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gameState);
				return *(MultiplayerMinigameState*)num;
			}
			set
			{
				*(MultiplayerMinigameState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_gameState)) = multiplayerMinigameState;
			}
		}

		public unsafe string turn
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turn);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turn)), IL2CPP.ManagedStringToIl2Cpp(text));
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

		public unsafe HashSet<string> readyPlayers
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_readyPlayers);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_readyPlayers)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)hashSet));
			}
		}

		public unsafe Il2CppSystem.DateTime startTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTime);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_startTime)) = dateTime;
			}
		}

		public unsafe string winner
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winner);
				return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_winner)), IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		public unsafe Il2CppSystem.DateTime turnStartTime
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turnStartTime);
				return *(Il2CppSystem.DateTime*)num;
			}
			set
			{
				*(Il2CppSystem.DateTime*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turnStartTime)) = dateTime;
			}
		}

		public unsafe int turnDurationInSeconds
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turnDurationInSeconds);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turnDurationInSeconds)) = num;
			}
		}

		public unsafe int currentTurnNumber
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentTurnNumber);
				return *(int*)num;
			}
			set
			{
				*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_currentTurnNumber)) = num;
			}
		}

		static MultiplayerMinigameStatus()
		{
			Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "MultiplayerMinigameStatus");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr);
			NativeFieldInfoPtr_gameID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "gameID");
			NativeFieldInfoPtr_gameType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "gameType");
			NativeFieldInfoPtr_gameState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "gameState");
			NativeFieldInfoPtr_turn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "turn");
			NativeFieldInfoPtr_players = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "players");
			NativeFieldInfoPtr_readyPlayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "readyPlayers");
			NativeFieldInfoPtr_startTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "startTime");
			NativeFieldInfoPtr_winner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "winner");
			NativeFieldInfoPtr_turnStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "turnStartTime");
			NativeFieldInfoPtr_turnDurationInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "turnDurationInSeconds");
			NativeFieldInfoPtr_currentTurnNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, "currentTurnNumber");
			NativeMethodInfoPtr__ctor_Public_Void_String_MultiplayerMinigameType_List_1_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678200);
			NativeMethodInfoPtr_SetState_Public_Void_MultiplayerMinigameState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678201);
			NativeMethodInfoPtr_SetTurn_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678202);
			NativeMethodInfoPtr_GetTurnEndTime_Public_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678203);
			NativeMethodInfoPtr_GetCurrentTurnNumber_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678204);
			NativeMethodInfoPtr_IsPlayerTurn_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678205);
			NativeMethodInfoPtr_SetWinner_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678206);
			NativeMethodInfoPtr_GetState_Public_MultiplayerMinigameState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678207);
			NativeMethodInfoPtr_GetPlayers_Public_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678208);
			NativeMethodInfoPtr_GetPlayerIndex_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678209);
			NativeMethodInfoPtr_IsAIGame_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678210);
			NativeMethodInfoPtr_IsTournamentGame_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678211);
			NativeMethodInfoPtr_GetGameType_Public_MultiplayerMinigameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr, 100678212);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 256799, RefRangeEnd = 256800, XrefRangeStart = 256785, XrefRangeEnd = 256799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MultiplayerMinigameStatus(string gameID, MultiplayerMinigameType gameType, List<string> players, int turnDurationInSeconds)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MultiplayerMinigameStatus>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[4];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gameID);
			*(MultiplayerMinigameType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gameType;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)players);
			*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &turnDurationInSeconds;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_MultiplayerMinigameType_List_1_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe void SetState(MultiplayerMinigameState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&state);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetState_Public_Void_MultiplayerMinigameState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 256804, RefRangeEnd = 256806, XrefRangeStart = 256800, XrefRangeEnd = 256804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTurn(string playerID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetTurn_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256806, XrefRangeEnd = 256813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppSystem.DateTime GetTurnEndTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTurnEndTime_Public_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(Il2CppSystem.DateTime*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe int GetCurrentTurnNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentTurnNumber_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 256814, RefRangeEnd = 256815, XrefRangeStart = 256813, XrefRangeEnd = 256814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPlayerTurn(string playerID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsPlayerTurn_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe void SetWinner(string winner)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(winner);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetWinner_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		public unsafe MultiplayerMinigameState GetState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetState_Public_MultiplayerMinigameState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(MultiplayerMinigameState*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 3104, RefRangeEnd = 3109, XrefRangeStart = 3104, XrefRangeEnd = 3109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<string> GetPlayers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayers_Public_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr) : null;
		}

		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 256821, RefRangeEnd = 256835, XrefRangeStart = 256815, XrefRangeEnd = 256821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPlayerIndex(string playerID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerIndex_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256835, XrefRangeEnd = 256838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAIGame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAIGame_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 256841, RefRangeEnd = 256843, XrefRangeStart = 256838, XrefRangeEnd = 256841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTournamentGame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsTournamentGame_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe MultiplayerMinigameType GetGameType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetGameType_Public_MultiplayerMinigameType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(MultiplayerMinigameType*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		public MultiplayerMinigameStatus(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	public class MultiplayerCardGameStatus : MultiplayerMinigameStatus
	{
		public sealed class Move : Il2CppSystem.ValueType
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_playerID;

			private static readonly System.IntPtr NativeFieldInfoPtr_turnNumber;

			private static readonly System.IntPtr NativeFieldInfoPtr_moveType;

			private static readonly System.IntPtr NativeFieldInfoPtr_card;

			private static readonly System.IntPtr NativeFieldInfoPtr_slotIndex;

			private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0;

			private static readonly System.IntPtr NativeMethodInfoPtr_IsValidBasicPlayerMove_Public_Boolean_0;

			private static readonly System.IntPtr NativeMethodInfoPtr_IsValidAdvancedPlayerMove_Public_Boolean_0;

			public unsafe string playerID
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerID);
					return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerID)), IL2CPP.ManagedStringToIl2Cpp(text));
				}
			}

			public unsafe int turnNumber
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turnNumber);
					return *(int*)num;
				}
				set
				{
					*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_turnNumber)) = num;
				}
			}

			public unsafe CardType moveType
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveType);
					return *(CardType*)num;
				}
				set
				{
					*(CardType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moveType)) = cardType;
				}
			}

			public unsafe CardConfigData.CollectionCardData card
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_card);
					return *(CardConfigData.CollectionCardData*)num;
				}
				set
				{
					*(CardConfigData.CollectionCardData*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_card)) = collectionCardData;
				}
			}

			public unsafe int slotIndex
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slotIndex);
					return *(int*)num;
				}
				set
				{
					*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_slotIndex)) = num;
				}
			}

			static Move()
			{
				Il2CppClassPointerStore<Move>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "Move");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Move>.NativeClassPtr);
				NativeFieldInfoPtr_playerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Move>.NativeClassPtr, "playerID");
				NativeFieldInfoPtr_turnNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Move>.NativeClassPtr, "turnNumber");
				NativeFieldInfoPtr_moveType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Move>.NativeClassPtr, "moveType");
				NativeFieldInfoPtr_card = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Move>.NativeClassPtr, "card");
				NativeFieldInfoPtr_slotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Move>.NativeClassPtr, "slotIndex");
				NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Move>.NativeClassPtr, 100678239);
				NativeMethodInfoPtr_IsValidBasicPlayerMove_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Move>.NativeClassPtr, 100678240);
				NativeMethodInfoPtr_IsValidAdvancedPlayerMove_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Move>.NativeClassPtr, 100678241);
			}

			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 256858, RefRangeEnd = 256859, XrefRangeStart = 256843, XrefRangeEnd = 256858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Move(BSONObject moveBSON)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Move>.NativeClassPtr))
			{
				System.IntPtr* ptr = stackalloc System.IntPtr[1];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)moveBSON);
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BSONObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 256863, RefRangeEnd = 256864, XrefRangeStart = 256859, XrefRangeEnd = 256863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsValidBasicPlayerMove()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidBasicPlayerMove_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}

			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 256865, RefRangeEnd = 256866, XrefRangeStart = 256864, XrefRangeEnd = 256865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsValidAdvancedPlayerMove()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				System.IntPtr* ptr = null;
				Unsafe.SkipInit(out System.IntPtr intPtr2);
				System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsValidAdvancedPlayerMove_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
			}

			public Move(System.IntPtr pointer)
				: base(pointer)
			{
			}

			public Move()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Move>.NativeClassPtr))
			{
			}
		}

		public sealed class BoardSlot : Il2CppSystem.ValueType
		{
			private static readonly System.IntPtr NativeFieldInfoPtr_owner;

			private static readonly System.IntPtr NativeFieldInfoPtr_card;

			public unsafe string owner
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_owner);
					return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
				}
				set
				{
					System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_owner)), IL2CPP.ManagedStringToIl2Cpp(text));
				}
			}

			public unsafe CardConfigData.CollectionCardData card
			{
				get
				{
					nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_card);
					return *(CardConfigData.CollectionCardData*)num;
				}
				set
				{
					*(CardConfigData.CollectionCardData*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_card)) = collectionCardData;
				}
			}

			static BoardSlot()
			{
				Il2CppClassPointerStore<BoardSlot>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "BoardSlot");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BoardSlot>.NativeClassPtr);
				NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoardSlot>.NativeClassPtr, "owner");
				NativeFieldInfoPtr_card = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoardSlot>.NativeClassPtr, "card");
			}

			public BoardSlot(System.IntPtr pointer)
				: base(pointer)
			{
			}

			public BoardSlot()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BoardSlot>.NativeClassPtr))
			{
			}
		}

		private static readonly System.IntPtr NativeFieldInfoPtr_moves;

		private static readonly System.IntPtr NativeFieldInfoPtr_board;

		private static readonly System.IntPtr NativeFieldInfoPtr_basicBoardWidth;

		private static readonly System.IntPtr NativeFieldInfoPtr_basicBoardHeight;

		private static readonly System.IntPtr NativeFieldInfoPtr_advancedBoardWidth;

		private static readonly System.IntPtr NativeFieldInfoPtr_advancedBoardHeight;

		private static readonly System.IntPtr NativeFieldInfoPtr_startingPlayer;

		private static readonly System.IntPtr NativeFieldInfoPtr_players;

		private static readonly System.IntPtr NativeFieldInfoPtr_playerDeckCardCounts;

		private static readonly System.IntPtr NativeFieldInfoPtr_playerHandCardCounts;

		private static readonly System.IntPtr NativeFieldInfoPtr_playerDiscardPileCardCounts;

		private static readonly System.IntPtr NativeFieldInfoPtr_playerEffects;

		private static readonly System.IntPtr NativeFieldInfoPtr_intBSONKey;

		private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_MultiplayerMinigameType_List_1_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerHandCardsCount_Public_Void_String_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetPlayerDeckCardsCount_Public_Void_String_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddBasicMove_Public_Boolean_Move_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_AddAdvancedMove_Public_Boolean_Move_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetBoard_Public_Il2CppReferenceArray_1_BoardSlot_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetStartingPlayer_Public_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SetStartingPlayer_Public_Void_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UpdateAdvancedLogic_Private_Boolean_Move_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UpdateAdvancedCharacterLogic_Private_Boolean_Move_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UpdateAdvancedActionLogic_Private_Boolean_Move_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UpdateAdvancedEffectLogic_Private_Boolean_Move_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_UpdateBasicLogic_Private_Boolean_Move_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerInTurnPlaySpecificCharacterMove_Public_Boolean_Card_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerInTurnPlayAnyCharacterCard_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerInTurnPlayAnyEffectCard_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerInTurnPlayAnyActionCard_Public_Boolean_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerEffectCard_Public_CollectionCardData_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerEffectCard_Public_CollectionCardData_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerThisTurnActionCard_Public_CollectionCardData_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetPlayerLastTurnActionCard_Public_CollectionCardData_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_SwitchTurn_Public_Boolean_String_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CreateCharacterMoveBSON_Public_BSONObject_CollectionCardData_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CreateActionMoveBSON_Public_BSONObject_CollectionCardData_Int32_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_CreateEffectMoveBSON_Public_BSONObject_CollectionCardData_0;

		private static readonly System.IntPtr NativeMethodInfoPtr_GetOpponentID_Public_String_0;

		public unsafe List<Move> moves
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moves);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Move>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_moves)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
			}
		}

		public unsafe Il2CppReferenceArray<BoardSlot> board
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_board);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<BoardSlot>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_board)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe static int basicBoardWidth
		{
			get
			{
				Unsafe.SkipInit(out int result);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_basicBoardWidth, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_basicBoardWidth, (void*)(&num));
			}
		}

		public unsafe static int basicBoardHeight
		{
			get
			{
				Unsafe.SkipInit(out int result);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_basicBoardHeight, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_basicBoardHeight, (void*)(&num));
			}
		}

		public unsafe static int advancedBoardWidth
		{
			get
			{
				Unsafe.SkipInit(out int result);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_advancedBoardWidth, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_advancedBoardWidth, (void*)(&num));
			}
		}

		public unsafe static int advancedBoardHeight
		{
			get
			{
				Unsafe.SkipInit(out int result);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_advancedBoardHeight, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_advancedBoardHeight, (void*)(&num));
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

		public new unsafe Il2CppStringArray players
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_players);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_players)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> playerDeckCardCounts
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckCardCounts);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDeckCardCounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> playerHandCardCounts
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandCardCounts);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerHandCardCounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<int> playerDiscardPileCardCounts
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDiscardPileCardCounts);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerDiscardPileCardCounts)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe Il2CppStructArray<CardConfigData.CollectionCardData> playerEffects
		{
			get
			{
				nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffects);
				System.IntPtr intPtr = *(System.IntPtr*)num;
				return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<CardConfigData.CollectionCardData>>(intPtr) : null;
			}
			set
			{
				System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_playerEffects)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
			}
		}

		public unsafe static string intBSONKey
		{
			get
			{
				Unsafe.SkipInit(out System.IntPtr intPtr);
				IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_intBSONKey, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_intBSONKey, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
			}
		}

		static MultiplayerCardGameStatus()
		{
			Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "MultiplayerCardGameStatus");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr);
			NativeFieldInfoPtr_moves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "moves");
			NativeFieldInfoPtr_board = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "board");
			NativeFieldInfoPtr_basicBoardWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "basicBoardWidth");
			NativeFieldInfoPtr_basicBoardHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "basicBoardHeight");
			NativeFieldInfoPtr_advancedBoardWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "advancedBoardWidth");
			NativeFieldInfoPtr_advancedBoardHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "advancedBoardHeight");
			NativeFieldInfoPtr_startingPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "startingPlayer");
			NativeFieldInfoPtr_players = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "players");
			NativeFieldInfoPtr_playerDeckCardCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "playerDeckCardCounts");
			NativeFieldInfoPtr_playerHandCardCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "playerHandCardCounts");
			NativeFieldInfoPtr_playerDiscardPileCardCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "playerDiscardPileCardCounts");
			NativeFieldInfoPtr_playerEffects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "playerEffects");
			NativeFieldInfoPtr_intBSONKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, "intBSONKey");
			NativeMethodInfoPtr__ctor_Public_Void_String_MultiplayerMinigameType_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678213);
			NativeMethodInfoPtr_SetPlayerHandCardsCount_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678214);
			NativeMethodInfoPtr_SetPlayerDeckCardsCount_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678215);
			NativeMethodInfoPtr_AddBasicMove_Public_Boolean_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678216);
			NativeMethodInfoPtr_AddAdvancedMove_Public_Boolean_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678217);
			NativeMethodInfoPtr_GetBoard_Public_Il2CppReferenceArray_1_BoardSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678218);
			NativeMethodInfoPtr_GetStartingPlayer_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678219);
			NativeMethodInfoPtr_SetStartingPlayer_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678220);
			NativeMethodInfoPtr_UpdateAdvancedLogic_Private_Boolean_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678221);
			NativeMethodInfoPtr_UpdateAdvancedCharacterLogic_Private_Boolean_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678222);
			NativeMethodInfoPtr_UpdateAdvancedActionLogic_Private_Boolean_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678223);
			NativeMethodInfoPtr_UpdateAdvancedEffectLogic_Private_Boolean_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678224);
			NativeMethodInfoPtr_UpdateBasicLogic_Private_Boolean_Move_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678225);
			NativeMethodInfoPtr_CanPlayerInTurnPlaySpecificCharacterMove_Public_Boolean_Card_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678226);
			NativeMethodInfoPtr_CanPlayerInTurnPlayAnyCharacterCard_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678227);
			NativeMethodInfoPtr_CanPlayerInTurnPlayAnyEffectCard_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678228);
			NativeMethodInfoPtr_CanPlayerInTurnPlayAnyActionCard_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678229);
			NativeMethodInfoPtr_GetPlayerEffectCard_Public_CollectionCardData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678230);
			NativeMethodInfoPtr_GetPlayerEffectCard_Public_CollectionCardData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678231);
			NativeMethodInfoPtr_GetPlayerThisTurnActionCard_Public_CollectionCardData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678232);
			NativeMethodInfoPtr_GetPlayerLastTurnActionCard_Public_CollectionCardData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678233);
			NativeMethodInfoPtr_SwitchTurn_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678234);
			NativeMethodInfoPtr_CreateCharacterMoveBSON_Public_BSONObject_CollectionCardData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678235);
			NativeMethodInfoPtr_CreateActionMoveBSON_Public_BSONObject_CollectionCardData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678236);
			NativeMethodInfoPtr_CreateEffectMoveBSON_Public_BSONObject_CollectionCardData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678237);
			NativeMethodInfoPtr_GetOpponentID_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr, 100678238);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 256899, RefRangeEnd = 256900, XrefRangeStart = 256866, XrefRangeEnd = 256899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MultiplayerCardGameStatus(string gameID, MultiplayerMinigameType gameType, List<string> players)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MultiplayerCardGameStatus>.NativeClassPtr))
		{
			System.IntPtr* ptr = stackalloc System.IntPtr[3];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gameID);
			*(MultiplayerMinigameType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &gameType;
			*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)players);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_MultiplayerMinigameType_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 256901, RefRangeEnd = 256905, XrefRangeStart = 256900, XrefRangeEnd = 256901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPlayerHandCardsCount(string playerID, int newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &newCount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerHandCardsCount_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256905, XrefRangeEnd = 256906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPlayerDeckCardsCount(string playerID, int newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &newCount;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetPlayerDeckCardsCount_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256906, XrefRangeEnd = 256912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddBasicMove(Move move)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)move));
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddBasicMove_Public_Boolean_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 256938, RefRangeEnd = 256939, XrefRangeStart = 256912, XrefRangeEnd = 256938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddAdvancedMove(Move move)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)move));
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AddAdvancedMove_Public_Boolean_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		public unsafe Il2CppReferenceArray<BoardSlot> GetBoard()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBoard_Public_Il2CppReferenceArray_1_BoardSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<BoardSlot>>(intPtr) : null;
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 158676, RefRangeEnd = 158680, XrefRangeStart = 158676, XrefRangeEnd = 158680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetStartingPlayer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetStartingPlayer_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 256939, RefRangeEnd = 256943, XrefRangeStart = 256939, XrefRangeEnd = 256939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStartingPlayer(string player)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(player);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetStartingPlayer_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 256977, RefRangeEnd = 256978, XrefRangeStart = 256943, XrefRangeEnd = 256977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdateAdvancedLogic(Move lastMove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)lastMove));
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAdvancedLogic_Private_Boolean_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256978, XrefRangeEnd = 256992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdateAdvancedCharacterLogic(Move lastMove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)lastMove));
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAdvancedCharacterLogic_Private_Boolean_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 256992, XrefRangeEnd = 257006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdateAdvancedActionLogic(Move lastMove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)lastMove));
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAdvancedActionLogic_Private_Boolean_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257006, XrefRangeEnd = 257035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdateAdvancedEffectLogic(Move lastMove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)lastMove));
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateAdvancedEffectLogic_Private_Boolean_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 257125, RefRangeEnd = 257127, XrefRangeStart = 257035, XrefRangeEnd = 257125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdateBasicLogic(Move lastMove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)lastMove));
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateBasicLogic_Private_Boolean_Move_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 257132, RefRangeEnd = 257136, XrefRangeStart = 257127, XrefRangeEnd = 257132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanPlayerInTurnPlaySpecificCharacterMove(Card cardBeingPlayed, int slotIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&cardBeingPlayed);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &slotIndex;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerInTurnPlaySpecificCharacterMove_Public_Boolean_Card_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 257140, RefRangeEnd = 257146, XrefRangeStart = 257136, XrefRangeEnd = 257140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanPlayerInTurnPlayAnyCharacterCard()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerInTurnPlayAnyCharacterCard_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 257149, RefRangeEnd = 257154, XrefRangeStart = 257146, XrefRangeEnd = 257149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanPlayerInTurnPlayAnyEffectCard()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerInTurnPlayAnyEffectCard_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 257157, RefRangeEnd = 257163, XrefRangeStart = 257154, XrefRangeEnd = 257157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanPlayerInTurnPlayAnyActionCard()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerInTurnPlayAnyActionCard_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 257164, RefRangeEnd = 257165, XrefRangeStart = 257163, XrefRangeEnd = 257164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CardConfigData.CollectionCardData GetPlayerEffectCard(int playerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&playerIndex);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerEffectCard_Public_CollectionCardData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(CardConfigData.CollectionCardData*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 257173, RefRangeEnd = 257175, XrefRangeStart = 257165, XrefRangeEnd = 257173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CardConfigData.CollectionCardData GetPlayerEffectCard(string playerID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerEffectCard_Public_CollectionCardData_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(CardConfigData.CollectionCardData*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257175, XrefRangeEnd = 257180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CardConfigData.CollectionCardData GetPlayerThisTurnActionCard(string playerID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerThisTurnActionCard_Public_CollectionCardData_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(CardConfigData.CollectionCardData*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257180, XrefRangeEnd = 257193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CardConfigData.CollectionCardData GetPlayerLastTurnActionCard(string playerID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetPlayerLastTurnActionCard_Public_CollectionCardData_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(CardConfigData.CollectionCardData*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 257202, RefRangeEnd = 257203, XrefRangeStart = 257193, XrefRangeEnd = 257202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SwitchTurn(string playerID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SwitchTurn_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
		}

		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257203, XrefRangeEnd = 257230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BSONObject CreateCharacterMoveBSON(CardConfigData.CollectionCardData card, int slotIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&card);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &slotIndex;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateCharacterMoveBSON_Public_BSONObject_CollectionCardData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 257267, RefRangeEnd = 257268, XrefRangeStart = 257230, XrefRangeEnd = 257267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BSONObject CreateActionMoveBSON(CardConfigData.CollectionCardData card, int slotIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[2];
			*ptr = (nint)(&card);
			*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &slotIndex;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateActionMoveBSON_Public_BSONObject_CollectionCardData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
		}

		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 257292, RefRangeEnd = 257293, XrefRangeStart = 257268, XrefRangeEnd = 257292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BSONObject CreateEffectMoveBSON(CardConfigData.CollectionCardData card)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = stackalloc System.IntPtr[1];
			*ptr = (nint)(&card);
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateEffectMoveBSON_Public_BSONObject_CollectionCardData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
		}

		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 257308, RefRangeEnd = 257312, XrefRangeStart = 257293, XrefRangeEnd = 257308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetOpponentID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			System.IntPtr* ptr = null;
			Unsafe.SkipInit(out System.IntPtr intPtr2);
			System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOpponentID_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		public MultiplayerCardGameStatus(System.IntPtr pointer)
			: base(pointer)
		{
		}
	}

	private static readonly System.IntPtr NativeFieldInfoPtr_matchmakingCancelTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_incomingRequestIDs;

	private static readonly System.IntPtr NativeFieldInfoPtr_incomingRematchID;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentUIData;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentCardBack;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentID;

	private static readonly System.IntPtr NativeFieldInfoPtr_opponentName;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentGameType;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentWager;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastKnownOpponentID;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastKnownOpponentName;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastKnownGameType;

	private static readonly System.IntPtr NativeFieldInfoPtr_lastKnownWager;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAIGame_Public_Static_Boolean_MultiplayerMinigameType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsBasicCardGame_Public_Static_Boolean_MultiplayerMinigameType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsAdvancedCardGame_Public_Static_Boolean_MultiplayerMinigameType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsTournamentGame_Public_Static_Boolean_MultiplayerMinigameType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCardDeckTypeFromGameType_Public_Static_CardDeckType_MultiplayerMinigameType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOpponentID_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOpponentName_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOpponentUIData_Public_Static_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetOpponentCardBack_Public_Static_CardBacks_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastKnownOpponentID_Public_Static_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastKnownGameType_Public_Static_MultiplayerMinigameType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastKnownWager_Public_Static_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_LastGameWasVsAI_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ClearMultiplayerMinigameUIVariables_Public_Static_Void_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChallengeRequestReceived_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChallengeRequestWasValid_Public_Static_Void_String_MultiplayerMinigameType_Boolean_List_1_Int32_List_1_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UpdateMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AcceptChallengeRequest_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ChallengeRequestWasCancelled_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RejectChallengeRequest_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_RejectAllChallengeRequests_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendMultiplayerMinigameRematchRequest_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MultiplayerMinigameRequestReceived_Public_Static_Void_MultiplayerMinigameType_Int32_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MultiplayerMinigameRequestWasValid_Public_Static_Void_MultiplayerMinigameType_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_AcceptMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MultiplayerMinigameMatchFound_Public_Static_Void_MultiplayerMinigameType_String_String_PlayerData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MultiplayerMinigameMatchmakingFailed_Public_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MultiplayerMinigameMatchmakingEnded_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsMultiplayerMinigameMatchmakingCancelCooldownActive_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerRejectedMultiplayerMinigameChallenge_Public_Static_Void_MultiplayerMinigameExitReason_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerCancelledMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameExitReason_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_StartMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameType_List_1_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_MultiplayerMinigamePlayersReady_Public_Static_Void_MultiplayerMinigameType_List_1_String_CardBacks_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ForceCloseMultiplayerMinigameLocal_Public_Static_Void_MultiplayerMinigameExitReason_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ForceCloseMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameExitReason_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendMultiplayerMinigameReadyToPlay_Public_Static_Void_MultiplayerMinigameType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendMultiplayerMinigameMove_Public_Static_Void_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendMultiplayerMinigameEndTurn_Public_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_IsCardGameMenuOpenForIcon_Public_Static_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoesLocalPlayerRequireCardGameIcon_Public_Static_Boolean_0;

	public unsafe static Il2CppSystem.DateTime matchmakingCancelTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_matchmakingCancelTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_matchmakingCancelTime, (void*)(&dateTime));
		}
	}

	public unsafe static List<string> incomingRequestIDs
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_incomingRequestIDs, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_incomingRequestIDs, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static string incomingRematchID
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_incomingRematchID, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_incomingRematchID, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static PlayerData opponentUIData
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_opponentUIData, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerData>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_opponentUIData, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData));
		}
	}

	public unsafe static CardBacks opponentCardBack
	{
		get
		{
			Unsafe.SkipInit(out CardBacks result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_opponentCardBack, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_opponentCardBack, (void*)(&cardBacks));
		}
	}

	public unsafe static string opponentID
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_opponentID, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_opponentID, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string opponentName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_opponentName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_opponentName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static MultiplayerMinigameType currentGameType
	{
		get
		{
			Unsafe.SkipInit(out MultiplayerMinigameType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentGameType, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentGameType, (void*)(&multiplayerMinigameType));
		}
	}

	public unsafe static int currentWager
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentWager, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentWager, (void*)(&num));
		}
	}

	public unsafe static string lastKnownOpponentID
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastKnownOpponentID, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastKnownOpponentID, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string lastKnownOpponentName
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastKnownOpponentName, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastKnownOpponentName, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static MultiplayerMinigameType lastKnownGameType
	{
		get
		{
			Unsafe.SkipInit(out MultiplayerMinigameType result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastKnownGameType, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastKnownGameType, (void*)(&multiplayerMinigameType));
		}
	}

	public unsafe static int lastKnownWager
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_lastKnownWager, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_lastKnownWager, (void*)(&num));
		}
	}

	static MultiplayerMinigameUtility()
	{
		Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MultiplayerMinigameUtility");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr);
		NativeFieldInfoPtr_matchmakingCancelTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "matchmakingCancelTime");
		NativeFieldInfoPtr_incomingRequestIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "incomingRequestIDs");
		NativeFieldInfoPtr_incomingRematchID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "incomingRematchID");
		NativeFieldInfoPtr_opponentUIData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "opponentUIData");
		NativeFieldInfoPtr_opponentCardBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "opponentCardBack");
		NativeFieldInfoPtr_opponentID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "opponentID");
		NativeFieldInfoPtr_opponentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "opponentName");
		NativeFieldInfoPtr_currentGameType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "currentGameType");
		NativeFieldInfoPtr_currentWager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "currentWager");
		NativeFieldInfoPtr_lastKnownOpponentID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "lastKnownOpponentID");
		NativeFieldInfoPtr_lastKnownOpponentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "lastKnownOpponentName");
		NativeFieldInfoPtr_lastKnownGameType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "lastKnownGameType");
		NativeFieldInfoPtr_lastKnownWager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, "lastKnownWager");
		NativeMethodInfoPtr_IsAIGame_Public_Static_Boolean_MultiplayerMinigameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678158);
		NativeMethodInfoPtr_IsBasicCardGame_Public_Static_Boolean_MultiplayerMinigameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678159);
		NativeMethodInfoPtr_IsAdvancedCardGame_Public_Static_Boolean_MultiplayerMinigameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678160);
		NativeMethodInfoPtr_IsTournamentGame_Public_Static_Boolean_MultiplayerMinigameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678161);
		NativeMethodInfoPtr_GetCardDeckTypeFromGameType_Public_Static_CardDeckType_MultiplayerMinigameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678162);
		NativeMethodInfoPtr_GetOpponentID_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678163);
		NativeMethodInfoPtr_GetOpponentName_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678164);
		NativeMethodInfoPtr_GetOpponentUIData_Public_Static_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678165);
		NativeMethodInfoPtr_GetOpponentCardBack_Public_Static_CardBacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678166);
		NativeMethodInfoPtr_GetLastKnownOpponentID_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678167);
		NativeMethodInfoPtr_GetLastKnownGameType_Public_Static_MultiplayerMinigameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678168);
		NativeMethodInfoPtr_GetLastKnownWager_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678169);
		NativeMethodInfoPtr_LastGameWasVsAI_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678170);
		NativeMethodInfoPtr_ClearMultiplayerMinigameUIVariables_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678171);
		NativeMethodInfoPtr_ChallengeRequestReceived_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678172);
		NativeMethodInfoPtr_ChallengeRequestWasValid_Public_Static_Void_String_MultiplayerMinigameType_Boolean_List_1_Int32_List_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678173);
		NativeMethodInfoPtr_UpdateMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678174);
		NativeMethodInfoPtr_AcceptChallengeRequest_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678175);
		NativeMethodInfoPtr_ChallengeRequestWasCancelled_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678176);
		NativeMethodInfoPtr_RejectChallengeRequest_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678177);
		NativeMethodInfoPtr_RejectAllChallengeRequests_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678178);
		NativeMethodInfoPtr_SendMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678179);
		NativeMethodInfoPtr_SendMultiplayerMinigameRematchRequest_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678180);
		NativeMethodInfoPtr_MultiplayerMinigameRequestReceived_Public_Static_Void_MultiplayerMinigameType_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678181);
		NativeMethodInfoPtr_MultiplayerMinigameRequestWasValid_Public_Static_Void_MultiplayerMinigameType_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678182);
		NativeMethodInfoPtr_AcceptMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678183);
		NativeMethodInfoPtr_MultiplayerMinigameMatchFound_Public_Static_Void_MultiplayerMinigameType_String_String_PlayerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678184);
		NativeMethodInfoPtr_MultiplayerMinigameMatchmakingFailed_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678185);
		NativeMethodInfoPtr_MultiplayerMinigameMatchmakingEnded_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678186);
		NativeMethodInfoPtr_IsMultiplayerMinigameMatchmakingCancelCooldownActive_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678187);
		NativeMethodInfoPtr_PlayerRejectedMultiplayerMinigameChallenge_Public_Static_Void_MultiplayerMinigameExitReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678188);
		NativeMethodInfoPtr_PlayerCancelledMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameExitReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678189);
		NativeMethodInfoPtr_StartMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameType_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678190);
		NativeMethodInfoPtr_MultiplayerMinigamePlayersReady_Public_Static_Void_MultiplayerMinigameType_List_1_String_CardBacks_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678191);
		NativeMethodInfoPtr_ForceCloseMultiplayerMinigameLocal_Public_Static_Void_MultiplayerMinigameExitReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678192);
		NativeMethodInfoPtr_ForceCloseMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameExitReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678193);
		NativeMethodInfoPtr_SendMultiplayerMinigameReadyToPlay_Public_Static_Void_MultiplayerMinigameType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678194);
		NativeMethodInfoPtr_SendMultiplayerMinigameMove_Public_Static_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678195);
		NativeMethodInfoPtr_SendMultiplayerMinigameEndTurn_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678196);
		NativeMethodInfoPtr_IsCardGameMenuOpenForIcon_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678197);
		NativeMethodInfoPtr_DoesLocalPlayerRequireCardGameIcon_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiplayerMinigameUtility>.NativeClassPtr, 100678198);
	}

	[CallerCount(0)]
	public unsafe static bool IsAIGame(MultiplayerMinigameType gameType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gameType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAIGame_Public_Static_Boolean_MultiplayerMinigameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsBasicCardGame(MultiplayerMinigameType gameType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gameType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsBasicCardGame_Public_Static_Boolean_MultiplayerMinigameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsAdvancedCardGame(MultiplayerMinigameType gameType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gameType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsAdvancedCardGame_Public_Static_Boolean_MultiplayerMinigameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool IsTournamentGame(MultiplayerMinigameType gameType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gameType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsTournamentGame_Public_Static_Boolean_MultiplayerMinigameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257312, XrefRangeEnd = 257315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardDeckType GetCardDeckTypeFromGameType(MultiplayerMinigameType gameType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gameType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCardDeckTypeFromGameType_Public_Static_CardDeckType_MultiplayerMinigameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardDeckType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257315, XrefRangeEnd = 257319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetOpponentID()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOpponentID_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257319, XrefRangeEnd = 257323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetOpponentName()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOpponentName_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257323, XrefRangeEnd = 257327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PlayerData GetOpponentUIData()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOpponentUIData_Public_Static_PlayerData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<PlayerData>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257327, XrefRangeEnd = 257331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static CardBacks GetOpponentCardBack()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetOpponentCardBack_Public_Static_CardBacks_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(CardBacks*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257331, XrefRangeEnd = 257335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetLastKnownOpponentID()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastKnownOpponentID_Public_Static_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257335, XrefRangeEnd = 257339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MultiplayerMinigameType GetLastKnownGameType()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastKnownGameType_Public_Static_MultiplayerMinigameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(MultiplayerMinigameType*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257339, XrefRangeEnd = 257343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetLastKnownWager()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastKnownWager_Public_Static_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257343, XrefRangeEnd = 257350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool LastGameWasVsAI()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LastGameWasVsAI_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 257379, RefRangeEnd = 257387, XrefRangeStart = 257350, XrefRangeEnd = 257379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ClearMultiplayerMinigameUIVariables(bool clearOpponentUIData = true)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&clearOpponentUIData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ClearMultiplayerMinigameUIVariables_Public_Static_Void_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257387, XrefRangeEnd = 257480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ChallengeRequestReceived(string otherPlayerID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(otherPlayerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChallengeRequestReceived_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257480, XrefRangeEnd = 257546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ChallengeRequestWasValid(string otherPlayerID, MultiplayerMinigameType initialGameMode, bool valid, List<int> possibleWagers, List<int> possibleOpponentWagers, int houseCutPercentage)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[6];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(otherPlayerID);
		*(MultiplayerMinigameType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &initialGameMode;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &valid;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)possibleWagers);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)possibleOpponentWagers);
		*(int**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &houseCutPercentage;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChallengeRequestWasValid_Public_Static_Void_String_MultiplayerMinigameType_Boolean_List_1_Int32_List_1_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 257581, RefRangeEnd = 257584, XrefRangeStart = 257546, XrefRangeEnd = 257581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void UpdateMultiplayerMinigameRequest(MultiplayerMinigameType gameType, int wager, string otherPlayerID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&gameType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &wager;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(otherPlayerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 257690, RefRangeEnd = 257691, XrefRangeStart = 257584, XrefRangeEnd = 257690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AcceptChallengeRequest(string otherPlayerID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(otherPlayerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AcceptChallengeRequest_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 257788, RefRangeEnd = 257791, XrefRangeStart = 257691, XrefRangeEnd = 257788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ChallengeRequestWasCancelled(string cancellerID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(cancellerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChallengeRequestWasCancelled_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 257808, RefRangeEnd = 257811, XrefRangeStart = 257791, XrefRangeEnd = 257808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RejectChallengeRequest(string targetID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(targetID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RejectChallengeRequest_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 257828, RefRangeEnd = 257832, XrefRangeStart = 257811, XrefRangeEnd = 257828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RejectAllChallengeRequests()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_RejectAllChallengeRequests_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 257832, XrefRangeEnd = 257877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendMultiplayerMinigameRequest(MultiplayerMinigameType gameType, int wager, string otherPlayerID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&gameType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &wager;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(otherPlayerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 257936, RefRangeEnd = 257937, XrefRangeStart = 257877, XrefRangeEnd = 257936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendMultiplayerMinigameRematchRequest()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendMultiplayerMinigameRematchRequest_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 258058, RefRangeEnd = 258060, XrefRangeStart = 257937, XrefRangeEnd = 258058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MultiplayerMinigameRequestReceived(MultiplayerMinigameType gameType, int wager, string requesterId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&gameType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &wager;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(requesterId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiplayerMinigameRequestReceived_Public_Static_Void_MultiplayerMinigameType_Int32_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 258105, RefRangeEnd = 258107, XrefRangeStart = 258060, XrefRangeEnd = 258105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MultiplayerMinigameRequestWasValid(MultiplayerMinigameType gameType, string otherPlayerId, bool valid)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&gameType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(otherPlayerId);
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &valid;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiplayerMinigameRequestWasValid_Public_Static_Void_MultiplayerMinigameType_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 258238, RefRangeEnd = 258239, XrefRangeStart = 258107, XrefRangeEnd = 258238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AcceptMultiplayerMinigameRequest(MultiplayerMinigameType gameType, int wager, string otherPlayerID, bool rematch = false)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&gameType);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &wager;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(otherPlayerID);
		*(bool**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &rematch;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_AcceptMultiplayerMinigameRequest_Public_Static_Void_MultiplayerMinigameType_Int32_String_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 258357, RefRangeEnd = 258358, XrefRangeStart = 258239, XrefRangeEnd = 258357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MultiplayerMinigameMatchFound(MultiplayerMinigameType gameType, string otherPlayerId, string otherPlayerName, PlayerData otherPlayerUIData)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&gameType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(otherPlayerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(otherPlayerName);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)otherPlayerUIData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiplayerMinigameMatchFound_Public_Static_Void_MultiplayerMinigameType_String_String_PlayerData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 258393, RefRangeEnd = 258394, XrefRangeStart = 258358, XrefRangeEnd = 258393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MultiplayerMinigameMatchmakingFailed(string errorReasonKey)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(errorReasonKey);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiplayerMinigameMatchmakingFailed_Public_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258394, XrefRangeEnd = 258402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MultiplayerMinigameMatchmakingEnded()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiplayerMinigameMatchmakingEnded_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 258415, RefRangeEnd = 258417, XrefRangeStart = 258402, XrefRangeEnd = 258415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsMultiplayerMinigameMatchmakingCancelCooldownActive()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsMultiplayerMinigameMatchmakingCancelCooldownActive_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258417, XrefRangeEnd = 258421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayerRejectedMultiplayerMinigameChallenge(MultiplayerMinigameExitReason exitReason, string cancellerId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&exitReason);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(cancellerId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerRejectedMultiplayerMinigameChallenge_Public_Static_Void_MultiplayerMinigameExitReason_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258421, XrefRangeEnd = 258457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayerCancelledMultiplayerMinigame(MultiplayerMinigameExitReason exitReason, string cancellerId)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&exitReason);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(cancellerId);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerCancelledMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameExitReason_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258457, XrefRangeEnd = 258541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StartMultiplayerMinigame(MultiplayerMinigameType gameType, List<string> players)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&gameType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)players);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameType_List_1_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258541, XrefRangeEnd = 258593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void MultiplayerMinigamePlayersReady(MultiplayerMinigameType gameType, List<string> players, CardBacks opponentCardBack, string startingPlayer)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&gameType);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)players);
		*(CardBacks**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &opponentCardBack;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(startingPlayer);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_MultiplayerMinigamePlayersReady_Public_Static_Void_MultiplayerMinigameType_List_1_String_CardBacks_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 258608, RefRangeEnd = 258610, XrefRangeStart = 258593, XrefRangeEnd = 258608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ForceCloseMultiplayerMinigameLocal(MultiplayerMinigameExitReason exitReason = MultiplayerMinigameExitReason.Unknown)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&exitReason);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceCloseMultiplayerMinigameLocal_Public_Static_Void_MultiplayerMinigameExitReason_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 258625, RefRangeEnd = 258630, XrefRangeStart = 258610, XrefRangeEnd = 258625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ForceCloseMultiplayerMinigame(MultiplayerMinigameExitReason exitReason = MultiplayerMinigameExitReason.Unknown)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&exitReason);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ForceCloseMultiplayerMinigame_Public_Static_Void_MultiplayerMinigameExitReason_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 258634, RefRangeEnd = 258635, XrefRangeStart = 258630, XrefRangeEnd = 258634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendMultiplayerMinigameReadyToPlay(MultiplayerMinigameType gameType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&gameType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendMultiplayerMinigameReadyToPlay_Public_Static_Void_MultiplayerMinigameType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 258656, RefRangeEnd = 258658, XrefRangeStart = 258635, XrefRangeEnd = 258656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendMultiplayerMinigameMove(BSONObject moveData)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)moveData);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendMultiplayerMinigameMove_Public_Static_Void_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258658, XrefRangeEnd = 258662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendMultiplayerMinigameEndTurn()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendMultiplayerMinigameEndTurn_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 258713, RefRangeEnd = 258714, XrefRangeStart = 258662, XrefRangeEnd = 258713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsCardGameMenuOpenForIcon()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsCardGameMenuOpenForIcon_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 258759, RefRangeEnd = 258761, XrefRangeStart = 258714, XrefRangeEnd = 258759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DoesLocalPlayerRequireCardGameIcon()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoesLocalPlayerRequireCardGameIcon_Public_Static_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public MultiplayerMinigameUtility(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
