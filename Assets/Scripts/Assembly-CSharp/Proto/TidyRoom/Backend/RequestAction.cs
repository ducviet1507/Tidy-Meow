using Google.Protobuf.Reflection;

namespace Proto.TidyRoom.Backend
{
	public enum RequestAction
	{
		[OriginalName("REQUEST_ACTION_UNSPECIFIED")]
		Unspecified = 0,
		[OriginalName("LOGIN")]
		Login = 1,
		[OriginalName("GET_INVENTORY")]
		GetInventory = 2,
		[OriginalName("UPDATE_INVENTORY")]
		UpdateInventory = 3,
		[OriginalName("LEVEL_END")]
		LevelEnd = 4,
		[OriginalName("GET_LEADERBOARD")]
		GetLeaderboard = 5,
		[OriginalName("UPDATE_USERNAME")]
		UpdateUsername = 6,
		[OriginalName("UPDATE_LEVEL")]
		UpdateLevel = 7,
		[OriginalName("UPDATE_KEY_VALUE_PAIR")]
		UpdateKeyValuePair = 8,
		[OriginalName("GET_ALL_KEY_VALUE_PAIR")]
		GetAllKeyValuePair = 9,
		[OriginalName("DELETE_KEY_VALUE_PAIR")]
		DeleteKeyValuePair = 10,
		[OriginalName("SYNC_DATA")]
		SyncData = 11,
		[OriginalName("DELETE_USER")]
		DeleteUser = 12,
		[OriginalName("GET_ACTIVE_LIVEOPS")]
		GetActiveLiveops = 13,
		[OriginalName("GET_USER_LIVEOPS_DATA")]
		GetUserLiveopsData = 14,
		[OriginalName("PURCHASE_VERIFICATION")]
		PurchaseVerification = 15,
		[OriginalName("DAILY_GIFT_CLAIM")]
		DailyGiftClaim = 16,
		[OriginalName("PING")]
		Ping = 17,
		[OriginalName("GET_ALL_DIRECTIVES")]
		GetAllDirectives = 18,
		[OriginalName("PROCESS_DIRECTIVES")]
		ProcessDirectives = 19,
		[OriginalName("LOGIN_HANDSHAKE")]
		LoginHandshake = 20,
		[OriginalName("GET_ACTIVE_SPECIAL_OFFERS")]
		GetActiveSpecialOffers = 21,
		[OriginalName("GET_USER_SPECIAL_OFFER_DATA")]
		GetUserSpecialOfferData = 22,
		[OriginalName("UPDATE_STARTER_PACK_SPECIAL_OFFER_DATA")]
		UpdateStarterPackSpecialOfferData = 23,
		[OriginalName("SEND_CLIENT_DATA")]
		SendClientData = 24,
		[OriginalName("SOCIAL_SIGN_IN")]
		SocialSignIn = 25,
		[OriginalName("SOCIAL_SIGN_OUT")]
		SocialSignOut = 26,
		[OriginalName("FETCH_ALL_REMOTE_CONFIGS")]
		FetchAllRemoteConfigs = 27,
		[OriginalName("GET_MARKETING")]
		GetMarketing = 28,
		[OriginalName("UPDATE_MARKETING")]
		UpdateMarketing = 29,
		[OriginalName("MASTERS_LEAGUE_ENTER")]
		MastersLeagueEnter = 30,
		[OriginalName("MASTERS_LEAGUE_INFO")]
		MastersLeagueInfo = 31,
		[OriginalName("MASTERS_LEAGUE_CLAIM")]
		MastersLeagueClaim = 32,
		[OriginalName("UPDATE_JELLY_PASS_SPECIAL_OFFER_DATA")]
		UpdateJellyPassSpecialOfferData = 33,
		[OriginalName("GET_DATA_MARKETING")]
		GetDataMarketing = 34,
		[OriginalName("SEND_LEVEL_ACTION_ENTRIES")]
		SendLevelActionEntries = 35,
		[OriginalName("UPDATE_AVATAR")]
		UpdateAvatar = 36,
		[OriginalName("UPDATE_WATCH_TO_WIN_SPECIAL_OFFER_DATA")]
		UpdateWatchToWinSpecialOfferData = 37,
		[OriginalName("SUGAR_RUSH_INFO")]
		SugarRushInfo = 38,
		[OriginalName("SUGAR_RUSH_CLAIM")]
		SugarRushClaim = 39,
		[OriginalName("SUGAR_RUSH_UPDATE_LIVEOPS_DATA")]
		SugarRushUpdateLiveopsData = 40,
		[OriginalName("SUGAR_RUSH_SYNC_PROGRESS")]
		SugarRushSyncProgress = 41,
		[OriginalName("UPDATE_AD_STATS")]
		UpdateAdStats = 42,
		[OriginalName("CREATE_ACCOUNT_TRANSFER_CODE")]
		CreateAccountTransferCode = 43,
		[OriginalName("REDEEM_ACCOUNT_TRANSFER_CODE")]
		RedeemAccountTransferCode = 44
	}
}
