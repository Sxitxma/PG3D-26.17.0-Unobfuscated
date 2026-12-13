// Deobfuscated & cleaned from: 丁三七七业丐丈上丏.cs (Pixel Gun 3D 26.17.0)
// Confirmed Class Name: Authorization (Global namespace, Assembly-CSharp.dll)
// Fact-Check: Verified against 16.6.1 Authorization.cs, internal log strings
// ("Authorization", "Authorization.AuthorizeCoroutine", "Authorization.GetNewAttestTokenAndRestartAuth"),
// and 26.17.0 callers (AuthSceneController, QuietAuthorization, WebSocketManager, etc.).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BestHTTP;
using BestHTTP.Extensions;
using BestHTTP.SocketIO;
using BestHTTP.SocketIO.Transports;
using BestHTTP.WebSocket;
using Cysharp.Threading.Tasks;
using DataSystem;
using JetBrains.Annotations;
using Newtonsoft.Json;
using PGCompany;
using PGCompany.Analytics;
using PGCompany.AuthorizationScene;
using PGCompany.CubicId;
using PGCompany.DeviceAttestation;
using PGCompany.HealthMetrics;
using PGCompany.SocketEncryption;
using Progress;
using Rilisoft;
using Rilisoft.MiniJson;
using Rilisoft.WebSocket;
using Steamworks;
using UnityEngine;
using UnityEngine.Networking;

internal sealed class Authorization
{
	// =========================================================================
	// Nested Types
	// =========================================================================

	private static class HttpErrorCodes
	{
		internal const int USER_IS_BANNED = 1402;

		internal const int USER_IS_BANNED_ALT = 1403;

		internal const int QUEUE_WAIT = 1409;

		internal const int STEAM_TICKET_INVALID = 1410;

		internal const int EPIC_ID_TOKEN_INVALID = 1411;

		internal const int ATTEST_TOKEN_INVALID = 1412;

		internal const int USER_PERMANENTLY_BANNED = 1420;

		internal const int USER_BANNED_1421 = 1421;

		internal const int SERVER_UNDER_WORK = 3000;

		internal const int FORCE_UPDATE_REQUIRED = 3001;

		internal const int SERVER_OVERLOADED = 4000;
	}

	private static class SocketErrorCodes
	{
		internal const int QUEUE_WAIT = 1409;

		internal const int SESSION_KEY_EXPIRED = 1419;

		internal const int APP_VERSION_OUTDATED = 1504;
	}

	internal enum PingResult
	{
		None,
		Success,
		ErrorTimeout,
		ErrorBeforeTimeout
	}

	// =========================================================================
	// Constants & Fields
	// =========================================================================

	internal const string RECEIVE_HTTP_AUTH_LOG_PREFIX = "Receive Http Auth";

	private const int MAX_SERVER_OVERLOADED_RETRIES = 2;

	private const float SERVER_OVERLOADED_RETRY_DELAY = 20f;

	private const float AUTHORIZATION_DELAY = 1f;

	private const float ATTEST_TOKEN_WAIT_TIMEOUT = 20f;

	private const int MAX_ATTEST_TOKEN_RETRIES = 4;

	private const float ATTEST_RETRY_BASE_DELAY = 10f;

	private static float AUTHORIZATION_ATTEMPT_INTERVAL = 1f;

	private static Authorization s_instance;

	private int _lastApplicationPauseFrame;

	private int _serverOverloadedRetriesLeft = MAX_SERVER_OVERLOADED_RETRIES;

	private readonly LoadingConnectRetryController _loadingConnectRetryController;

	private bool _hasAuthorizedOnce;

	private float _authorizationDelay;

	private Coroutine _authorizeLoopCoroutine;

	private AuthorizationSessionKeyLifetime _sessionKeyKeeper;

	private (string playerId, int timeDiff) _lastOnlineDiff;

	internal AuthQueueInfo QueueInfo;

	internal bool IsEpicIdTokenInvalid;

	internal bool IsSteamTicketInvalid;

	internal bool IsAttestTokenInvalid;

	internal bool HasBadGateway502Error;

	private string _idForAuthorization;

	private string _hashForAuthorization;

	private AuthorizationStates _authState;

	private Coroutine _authHttpCoroutine;

	private bool _isCubicIdAuthInProgress;

	private Coroutine _pingCoroutine;

	private CancellationTokenSource _pingCancellationTokenSource;

	private Task<PingResult> _pingTask;

	private bool _requestNewGameStoreAccount;

	// =========================================================================
	// Properties
	// =========================================================================

	internal string CharactersAnalyticsKey { get; private set; }

	internal static string AuthSecret => "terceShtuA";

	internal string Currency { get; private set; }

	internal static string AuthorizationServiceUrl =>
		AuthorizationUrlSettings.HasCustomAuthorizationUrl
			? AuthorizationUrlSettings.CustomAuthorizationUrl
			: ReserveUrlsManager.CurrentAuthUrl;

	internal static string CheckQueueServiceUrl => ReserveUrlsManager.CurrentCheckQueueUrl;

	internal string IdForAuthorization
	{
		get
		{
			if (_idForAuthorization == null)
			{
				_idForAuthorization = AccountIdHolder.PlayerId;
			}
			return _idForAuthorization;
		}
		set
		{
			_idForAuthorization = value ?? string.Empty;
		}
	}

	internal string HashForAuthorization
	{
		get
		{
			if (_hashForAuthorization == null)
			{
				if (Storager.HasKey(AuthSecret))
				{
					_hashForAuthorization = Storager.GetString(AuthSecret);
				}
				else
				{
					Storager.SetString(AuthSecret, string.Empty);
					_hashForAuthorization = string.Empty;
				}
			}
			return _hashForAuthorization;
		}
		set
		{
			_hashForAuthorization = value ?? string.Empty;
			Storager.SetString(AuthSecret, _hashForAuthorization);
		}
	}

	internal string CubicIdAccessToken { get; set; }

	internal bool RequestNewGameStoreAccount
	{
		get
		{
			if (!_requestNewGameStoreAccount)
			{
				return false;
			}
			_requestNewGameStoreAccount = false;
			return true;
		}
		set
		{
			_requestNewGameStoreAccount = value;
		}
	}

	private int SteamTicketRetryAttempt { get; set; }

	private int AttestRetryAttempt { get; set; }

	private string SteamAuthTicket { get; set; }

	private HAuthTicket SteamAuthTicketHandle { get; set; } = HAuthTicket.Invalid;

	internal int LastOnlineTimeDiff => _lastOnlineDiff.timeDiff;

	internal static Authorization Instance
	{
		get
		{
			if (s_instance == null)
			{
				s_instance = new Authorization();
			}
			return s_instance;
		}
	}

	internal bool IsAuthorized => _authState == AuthorizationStates.Authorized;

	internal AuthorizationStates AuthState
	{
		get => _authState;
		private set
		{
			AuthorizationStates previousState = _authState;
			_authState = value;
			if (previousState == AuthorizationStates.Authorized && value != previousState)
			{
				OnAuthorizationLost?.Invoke();
			}
		}
	}

	internal string SessionKey { get; private set; }

	internal string ServerUrl { get; set; }

	internal float SecondsBeforeNextAuthIteration { get; private set; }

	internal string CheckVersionJson { get; private set; }

	internal bool IsEasy { get; private set; }

	internal bool IsPermanentBan { get; private set; }

	internal string BanReasonKey { get; private set; }

	internal SaltedInt BanEndTime { get; private set; }

	internal SaltedInt CreateNewAccountTimeout { get; private set; }

	internal bool IsAppVersionOutdated { get; private set; }

	internal static bool ForceUpdateRequired { get; private set; }

	private float NextRetryDelay => _hasAuthorizedOnce ? AUTHORIZATION_DELAY : _loadingConnectRetryController.CurrentPauseSeconds;

	// =========================================================================
	// Events
	// =========================================================================

	internal static event Action OnAuthorized;

	internal static event Action OnAuthorizationLost;

	internal static event Action OnQuietAuthorized;

	internal static event Action OnQuietAuthFailed;

	internal static event Action OnPlayerBanFlagReceived;

	internal static event Action<string> OnGetServerTime;

	internal static event Action OnQueuePlaceUpdated;

	internal static event Action OnEpicIdTokenInvalid;

	internal static event Action OnSteamTicketInvalid;

	internal static event Action OnAttestTokenInvalid;

	// =========================================================================
	// Constructors & Lifecycle
	// =========================================================================

	static Authorization()
	{
		HealthMetricsTracker.RegisterType(typeof(Authorization));
	}

	internal Authorization()
	{
		_loadingConnectRetryController = new LoadingConnectRetryController();
		QueueInfo = AuthQueueInfo.Empty;
		SteamAuthTicketHandle = HAuthTicket.Invalid;
		_serverOverloadedRetriesLeft = MAX_SERVER_OVERLOADED_RETRIES;
		_sessionKeyKeeper = new AuthorizationSessionKeyLifetime();
		AuthState = AuthorizationStates.None;

		WebSocketCallbacks.Subscribe(ServerEventNames.AuthV2, OnAuthResponse);
		WebSocketCallbacks.Subscribe(ServerEventNames.ExpiredSession, OnExpiredSessionEvent);
		WebSocketTimeoutTracker.OnEventTimeout += OnEventTimeout;
		LifetimeEventsRaiser.Instance.OnApplicationQuitEvent += CancelSteamAuthTicket;
		LifetimeEventsRaiser.Instance.OnApplicationPauseEvent += OnApplicationPause;

		InitSteamTicketAsync().Forget();
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			_lastApplicationPauseFrame = Time.frameCount;
		}
	}

	// =========================================================================
	// Steam Ticket & Device Attestation
	// =========================================================================

	private void CancelSteamAuthTicket()
	{
		SteamAuthTicket = null;
		if (SteamAuthTicketHandle != HAuthTicket.Invalid)
		{
			SteamUser.CancelAuthTicket(SteamAuthTicketHandle);
			SteamAuthTicketHandle = HAuthTicket.Invalid;
		}
	}

	private void ClearSteamAuthTicket()
	{
		SteamAuthTicket = null;
		if (SteamAuthTicketHandle != HAuthTicket.Invalid)
		{
			SteamUser.CancelAuthTicket(SteamAuthTicketHandle);
			SteamAuthTicketHandle = HAuthTicket.Invalid;
		}
	}

	private async UniTaskVoid GetNewSteamTicketAndRestartAuth()
	{
		float startedAt = Time.realtimeSinceStartup;
		await GetSteamAuthTicketAsync();
		float elapsed = Time.realtimeSinceStartup - startedAt;
		RestartAuthorizationAfter(Math.Max(AUTHORIZATION_DELAY, ATTEST_RETRY_BASE_DELAY - elapsed));
	}

	private async UniTaskVoid InitSteamTicketAsync()
	{
		await GetSteamAuthTicketAsync();
	}

	private async UniTaskVoid GetNewAttestTokenAndRestartAuth()
	{
		AttestationLogger.Log("Authorization.GetNewAttestTokenAndRestartAuth", $"Server rejected attest token, requesting a new one, attempt: {AttestRetryAttempt}");
		float retryDelay = (1 << Math.Max(0, AttestRetryAttempt - 1)) * ATTEST_RETRY_BASE_DELAY;
		float startedAt = Time.realtimeSinceStartup;

		var (hasResultLeft, _) = await UniTask.WhenAny(
			AttestationTokenHolder.EnsureAsync(forceRefresh: true),
			UniTask.Delay(TimeSpan.FromSeconds(ATTEST_TOKEN_WAIT_TIMEOUT), DelayType.Realtime));

		if (!hasResultLeft)
		{
			AttestationLogger.LogWarning("Authorization.GetNewAttestTokenAndRestartAuth", $"New attest token did not arrive in {ATTEST_TOKEN_WAIT_TIMEOUT} s, restarting authorization without waiting");
		}

		float elapsed = Time.realtimeSinceStartup - startedAt;
		float remainingDelay = Math.Max(AUTHORIZATION_DELAY, retryDelay - elapsed);
		AttestationLogger.Log("Authorization.GetNewAttestTokenAndRestartAuth", $"Restarting authorization in {remainingDelay:F1} s, attempt: {AttestRetryAttempt}/{MAX_ATTEST_TOKEN_RETRIES}");
		RestartAuthorizationAfter(remainingDelay);
	}

	private async UniTask GetSteamAuthTicketAsync()
	{
		await UniTask.DelayFrame(1);
		await UniTask.WaitWhile(() => !SteamManager.Initialized);

		while (SteamAuthTicket == null)
		{
			bool? steamTicketReceived = null;
			Callback<GetTicketForWebApiResponse_t> steamTicketCallback = Callback<GetTicketForWebApiResponse_t>.Create(callbackResponse =>
			{
				bool succeeded = callbackResponse.m_eResult == EResult.k_EResultOK;
				steamTicketReceived = succeeded;
				UnityEngine.Debug.Log($"Authorization SteamTicketCallbackFunc steamTicketReceived {steamTicketReceived}");
				if (steamTicketReceived.Value)
				{
					SteamAuthTicket = BitConverter.ToString(callbackResponse.m_rgubTicket).Replace("-", string.Empty);
				}
			});

			CancelSteamAuthTicket();
			SteamAuthTicketHandle = SteamUser.GetAuthTicketForWebApi("pg3d_backend");
			if (SteamAuthTicketHandle == HAuthTicket.Invalid)
			{
				UnityEngine.Debug.LogErrorFormat("Authorization steam auth ticket is invalid");
				steamTicketCallback.Dispose();
				continue;
			}

			await UniTask.WaitWhile(() => !steamTicketReceived.HasValue);
			steamTicketCallback.Dispose();
		}

		UnityEngine.Debug.Log("Authorization SteamTicketCallbackFunc ready to connect");
	}

	// =========================================================================
	// Authorization Loop & State Control
	// =========================================================================

	internal void Authorize()
	{
		if (_authState == AuthorizationStates.Paused)
		{
			AuthState = AuthorizationStates.Unauthorized;
		}
		if (_authorizeLoopCoroutine != null)
		{
			Singleton<CoroutineRunner>.Instance.StopCoroutine(_authorizeLoopCoroutine);
		}
		SecondsBeforeNextAuthIteration = -1f;
		_loadingConnectRetryController.Reset();
		_authorizeLoopCoroutine = Singleton<CoroutineRunner>.Instance.StartCoroutine(AuthorizeCoroutine());
		new FirstStartNewProgress();
	}

	internal void QuietAuthorize()
	{
		if (_authState != AuthorizationStates.Paused)
		{
			return;
		}
		AuthState = AuthorizationStates.QuietAuth;
		Authorize();
	}

	private IEnumerator AuthorizeCoroutine()
	{
		WaitForSeconds waitForSeconds = new WaitForSeconds(AUTHORIZATION_ATTEMPT_INTERVAL);
		while (true)
		{
			if (SteamAuthTicket.IsNullOrEmpty())
			{
				yield return null;
				continue;
			}

			if (PixelTime.Instance == null)
			{
				UnityEngine.Debug.Log("For authorization need to exist PixelTime instance. Waiting to create...");
				while (PixelTime.Instance == null)
				{
					yield return null;
				}
				UnityEngine.Debug.Log("Instance of PixelTime created. Authorization can go further");
			}

			while (_authState != AuthorizationStates.Authorized && (SecondsBeforeNextAuthIteration >= 0f || Singleton<WebSocketManager>.Instance.IsDisconnected))
			{
				if (SecondsBeforeNextAuthIteration >= 0f)
				{
					SecondsBeforeNextAuthIteration -= Time.unscaledDeltaTime;
				}
				yield return null;
			}

			while (_authorizationDelay > 0f)
			{
				_authorizationDelay -= Time.unscaledDeltaTime;
				yield return null;
			}

			if (CanStartAuthorization(_authState) && !AttestationTokenHolder.IsReady)
			{
				float attestWaitStartedAt = Time.realtimeSinceStartup;
				while (!AttestationTokenHolder.IsReady && Time.realtimeSinceStartup - attestWaitStartedAt < ATTEST_TOKEN_WAIT_TIMEOUT)
				{
					yield return null;
				}

				if (!AttestationTokenHolder.IsReady)
				{
					AttestationLogger.LogWarning("Authorization.AuthorizeCoroutine", $"Attestation result not ready in {ATTEST_TOKEN_WAIT_TIMEOUT} s, authorizing without waiting, has previous result: {AttestationTokenHolder.HasPreviousResult}");
				}
				else
				{
					float elapsed = Time.realtimeSinceStartup - attestWaitStartedAt;
					AttestationLogger.Log("Authorization.AuthorizeCoroutine", $"Attestation result ready in {elapsed:F2} s, failure: {AttestationTokenHolder.FailureReason}");
				}
			}

			if (CanStartAuthorization(_authState))
			{
				StartAuthorization();
			}

			yield return waitForSeconds;
		}
	}

	private static bool CanStartAuthorization(AuthorizationStates state)
	{
		return state == AuthorizationStates.None
			|| state == AuthorizationStates.Unauthorized
			|| state == AuthorizationStates.AuthorizationRevoked
			|| state == AuthorizationStates.QuietAuth;
	}

	private void RestartAuthorizationAfter(float seconds)
	{
		if (_authState == AuthorizationStates.AuthorizationRevoked)
		{
			Singleton<WebSocketManager>.Instance.Close();
			return;
		}

		SecondsBeforeNextAuthIteration = seconds;
		if (_authState != AuthorizationStates.QuietAuth)
		{
			AuthState = AuthorizationStates.Unauthorized;
		}
	}

	internal bool TryConsumeLoadingConnectRetry()
	{
		if (_hasAuthorizedOnce)
		{
			return true;
		}

		if (!_loadingConnectRetryController.TryConsumeRetry())
		{
			UnityEngine.Debug.Log("Loading connect retries exhausted. Detect server issues.");
			PauseAuthorization();
			NotifyNoConnectionToServer();
			return false;
		}

		UnityEngine.Debug.Log($"Loading connect retry, left: {_loadingConnectRetryController.RetriesLeft}, pause: {_loadingConnectRetryController.CurrentPauseSeconds}s");
		return true;
	}

	private void ForbidAuthorization()
	{
		Singleton<WebSocketManager>.Instance.Url = string.Empty;
		AuthState = AuthorizationStates.AuthorizationForbidden;
	}

	internal void PauseAuthorization()
	{
		Singleton<WebSocketManager>.Instance.Url = string.Empty;
		AuthState = AuthorizationStates.Paused;
	}

	internal void InvalidateSessionKey()
	{
		SessionKey = string.Empty;
	}

	private void StartAuthorization()
	{
		if (_authState == AuthorizationStates.QuietAuth)
		{
			if (SessionKey.IsNotNullOrEmpty() && ServerUrl.IsNotNullOrEmpty())
			{
				if (Singleton<WebSocketManager>.Instance.Url.IsNullOrEmpty())
				{
					Singleton<WebSocketManager>.Instance.Url = ServerUrl;
					Singleton<WebSocketManager>.Instance.Connect();
					return;
				}
				AuthorizeWithSessionKeyOrCheckQueue();
				return;
			}

			PauseAuthorization();
			OnQuietAuthFailed?.Invoke();
			return;
		}

		if (SessionKey.IsNotNullOrEmpty() && ServerUrl.IsNotNullOrEmpty())
		{
			AuthState = AuthorizationStates.AuthorizingWithSessionKey;
			AuthorizeWithSessionKeyOrCheckQueue();
			return;
		}

		AuthState = AuthorizationStates.AuthorizingWithHttp;
		StartHttpAuthorizationOrCheckQueue();
	}

	// =========================================================================
	// HTTP Authorization & Queue Polling
	// =========================================================================

	private void StartHttpAuthorizationOrCheckQueue()
	{
		if (QueueInfo.Equals(AuthQueueInfo.Empty))
		{
			AuthorizeWithHttp();
		}
		else if (DateTime.Now.ToUnixTimeSeconds() <= QueueInfo.NextPollTimestamp)
		{
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
		}
		else
		{
			SendCheckQueueRequest(socket: false);
		}
	}

	private void AuthorizeWithHttp()
	{
		EnsurePingStarted();

		if (_authHttpCoroutine != null)
		{
			CoroutineRunner.Stop(_authHttpCoroutine);
		}

		_isCubicIdAuthInProgress = !string.IsNullOrEmpty(CubicIdAccessToken);
		if (!_isCubicIdAuthInProgress)
		{
			Dictionary<string, string> parameters = BuildHttpAuthParameters();
			_authHttpCoroutine = CoroutineRunner.Start(SendHttpAuthCoroutine(parameters));
			DictionaryPool<string, string>.Shared.Return(parameters);
		}
		else
		{
			string accessToken = CubicIdAccessToken;
			_authHttpCoroutine = CoroutineRunner.Start(SendCubicIdHttpAuthCoroutine(accessToken));
			CubicIdAccessToken = null;
		}
	}

	private void EnsurePingStarted()
	{
		if (_pingTask != null)
		{
			return;
		}

		_pingCancellationTokenSource = new CancellationTokenSource();
		_pingTask = StartPingHostAsync(_pingCancellationTokenSource.Token);
	}

	private Task<PingResult> StartPingHostAsync(CancellationToken cancellationToken)
	{
		TaskCompletionSource<PingResult> taskCompletionSource = new TaskCompletionSource<PingResult>();
		if (_pingCoroutine != null)
		{
			CoroutineRunner.Stop(_pingCoroutine);
		}
		_pingCoroutine = CoroutineRunner.Start(PingHostCoroutine(taskCompletionSource, cancellationToken));
		return taskCompletionSource.Task;
	}

	private void SendCheckQueueRequest(bool socket)
	{
		if (_authHttpCoroutine != null)
		{
			CoroutineRunner.Stop(_authHttpCoroutine);
		}
		_authHttpCoroutine = CoroutineRunner.Start(CheckQueueCoroutine(socket));
	}

	private Dictionary<string, string> BuildHttpAuthParameters()
	{
		string playerId = IdForAuthorization;
		string hash = HashForAuthorization;
		string deviceId = DeviceIdProvider.DeviceId;

		bool isNewGameStoreAccount = RequestNewGameStoreAccount;
		bool shouldRequestNewId = NewAccountRequestState.ConsumeNewIdRequest() || isNewGameStoreAccount;

		if (AfterBanSceneController.ConsumePendingReauthFlag())
		{
			shouldRequestNewId = true;
			NewAccountRequestState.PendingPlayerId = AfterBanSceneController.GetPendingPlayerId() ?? NewAccountRequestState.PendingPlayerId;
			NewAccountRequestState.PendingHash = AfterBanSceneController.GetPendingHash() ?? NewAccountRequestState.PendingHash;
		}

		if (shouldRequestNewId)
		{
			MyPlayerInfo.ClearPlayerRegistrationInfo(AccountIdHolder.PlayerId);
			playerId = NewAccountRequestState.PendingPlayerId ?? playerId;
			hash = NewAccountRequestState.PendingHash ?? hash;
		}

		Dictionary<string, string> parameters = DictionaryPool<string, string>.Shared.Rent(15);
		parameters["uniq_id"] = playerId;
		parameters["hash"] = hash;
		parameters["device_id"] = deviceId;
		parameters["device_model"] = SystemInfo.deviceModel;
		parameters["cpu_model"] = SystemInfo.processorType;
		parameters["cpu_frequency"] = SystemInfo.processorFrequency.ToString();
		parameters["cpu_cores"] = SystemInfo.processorCount.ToString();
		parameters["ram"] = SystemInfo.systemMemorySize.ToString();
		parameters["platform"] = ProtocolListGetter.CurrentPlatform.ToString();
		parameters["version"] = GlobalGameController.AppVersion;

		if (shouldRequestNewId)
		{
			parameters[isNewGameStoreAccount ? "new_game_store_account" : "new_id_v3"] = "1";
		}

		parameters["id_seed"] = GenerateIdSeed().ToString();
		parameters["steam_ticket"] = SteamAuthTicket;
		parameters["apk_sig"] = BitConverter.ToString(ApkSignatureHelper.GetApkSignatureBytes()).Replace("-", string.Empty);
		return parameters;
	}

	private IEnumerator SendCubicIdHttpAuthCoroutine(string accessToken)
	{
		Dictionary<string, object> payload = new Dictionary<string, object>
		{
			["req_id"] = UnityEngine.Random.Range(1, 1000000000),
			["device_id"] = DeviceIdProvider.DeviceId,
			["version"] = GlobalGameController.AppVersion,
			["platform"] = ProtocolListGetter.CurrentPlatform,
			["session_token"] = SessionKey,
			["steam_ticket"] = SteamAuthTicket,
			["apk_sig"] = BitConverter.ToString(ApkSignatureHelper.GetApkSignatureBytes()).Replace("-", string.Empty)
		};

		string jsonBody = JsonConvert.SerializeObject(payload);
		string url = new UriBuilder(AuthorizationServiceUrl)
		{
			Path = "auth/cubicid"
		}.Uri.ToString();

		using (UnityWebRequest webRequest = new UnityWebRequest(url))
		{
			webRequest.SetRequestHeader("Content-Type", "application/json");
			webRequest.SetRequestHeader("Authorization", "Bearer " + accessToken);
			webRequest.method = "POST";
			webRequest.timeout = 40;
			webRequest.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(jsonBody));
			webRequest.downloadHandler = new DownloadHandlerBuffer();
			webRequest.disposeUploadHandlerOnDispose = true;
			webRequest.disposeDownloadHandlerOnDispose = true;

			if (LogController.AnyLogEnabled)
			{
				string urlLog = GlobalGameController.IsColoredLogsEnabled
					? $"<color=yellow>Send HTTP authorization on URL {url}</color>"
					: $"Send HTTP authorization on URL {url}";
				string bodyText = JsonSerializerProvider.GetSerializer().Serialize(payload) + "\nAuthorization: Bearer " + accessToken;
				string bodyLog = GlobalGameController.IsColoredLogsEnabled
					? $"<color=yellow>Send Http Auth: {bodyText}</color>"
					: $"Send Http Auth: {bodyText}";

				LogController.Instance.AddMessage(null, urlLog);
				LogController.Instance.AddMessage(null, bodyLog);
			}

			UnityEngine.Debug.Log("[ReserveUrls] cubic http auth request sent: url='" + url + "'");
			yield return webRequest.SendWebRequest();
			HandleHttpAuthorizationResponse(webRequest);
		}
	}

	private IEnumerator SendHttpAuthCoroutine(Dictionary<string, string> parameters)
	{
		using (UnityWebRequest webRequest = new UnityWebRequest(AuthorizationServiceUrl))
		{
			webRequest.SetRequestHeader("Content-Type", "application/json");
			webRequest.method = "POST";
			webRequest.timeout = 40;
			webRequest.uploadHandler = new UploadHandlerRaw(EncodeHttpAuthParameters(parameters).ToArray());
			webRequest.downloadHandler = new DownloadHandlerBuffer();
			webRequest.disposeUploadHandlerOnDispose = true;
			webRequest.disposeDownloadHandlerOnDispose = true;

			if (LogController.AnyLogEnabled)
			{
				LogController.Instance.AddMessage(null, "Send HTTP authorization on URL " + AuthorizationServiceUrl);
				LogController.Instance.AddMessage(null, "Send Http Auth: " + JsonSerializerProvider.GetSerializer().Serialize(parameters));
			}

			UnityEngine.Debug.Log("[ReserveUrls] http auth request sent: url='" + AuthorizationServiceUrl + "'");
			yield return webRequest.SendWebRequest();
			HandleHttpAuthorizationResponse(webRequest);
		}
	}

	private IEnumerator CheckQueueCoroutine(bool socket)
	{
		string url = CheckQueueServiceUrl + "?device_id=" + DeviceIdProvider.DeviceId;
		if (socket)
		{
			url += "&socket=1";
		}

		using (UnityWebRequest webRequest = new UnityWebRequest(url))
		{
			webRequest.method = "GET";
			webRequest.timeout = 40;
			webRequest.downloadHandler = new DownloadHandlerBuffer();
			webRequest.disposeDownloadHandlerOnDispose = true;

			if (LogController.AnyLogEnabled)
			{
				LogController.Instance.AddMessage(null, "Send HTTP Check Queue on " + url);
			}

			yield return webRequest.SendWebRequest();
			HandleCheckQueueResponse(webRequest);
		}
	}

	private void HandleCheckQueueResponse([NotNull] UnityWebRequest webRequest)
	{
		const string logPrefix = "Receive HTTP Check Queue: ";

		if (webRequest.result != UnityWebRequest.Result.Success)
		{
			if (LogController.AnyLogEnabled)
			{
				LogController.Instance.AddMessage(null, logPrefix, webRequest.error);
			}
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		}

		IDictionary responseDict;
		try
		{
			string responseText = webRequest.downloadHandler.text;
			if (LogController.AnyLogEnabled)
			{
				LogController.Instance.AddMessage(null, logPrefix, responseText);
			}

			responseDict = Json.Deserialize(responseText) as IDictionary;
			if (responseDict == null)
			{
				RestartAuthorizationAfter(AUTHORIZATION_DELAY);
				return;
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		}

		int queuePlace = responseDict.Contains("queue_place") ? Convert.ToInt32(responseDict["queue_place"]) : 0;
		int pollingTimeout = responseDict.Contains("polling_timeout") ? Convert.ToInt32(responseDict["polling_timeout"]) : 0;

		if (queuePlace != 0)
		{
			QueueInfo = new AuthQueueInfo(queuePlace, (int)DateTime.Now.ToUnixTimeSeconds() + pollingTimeout);
		}
		else
		{
			QueueInfo = AuthQueueInfo.Empty;
		}

		OnQueuePlaceUpdated?.Invoke();
		RestartAuthorizationAfter(AUTHORIZATION_DELAY);
	}

	private void HandleHttpAuthorizationResponse([NotNull] UnityWebRequest webRequest)
	{
		if (_authState == AuthorizationStates.AuthorizingWithSessionKey
			|| _authState == AuthorizationStates.WaitSocketAuthReponse
			|| _authState == AuthorizationStates.Authorized
			|| _authState == AuthorizationStates.Paused)
		{
			return;
		}

		string logPrefix = ReserveUrlsManager.IsColoredAuthLogEnabled
			? "<color=cyan>Receive Http Auth</color>: "
			: "Receive Http Auth: ";

		PingResult? pingResult = null;
		if (_pingTask != null)
		{
			if (_pingTask.IsCompleted)
			{
				pingResult = _pingTask.Result;
				_pingCancellationTokenSource?.Cancel();
				_pingTask = null;
			}
			else
			{
				pingResult = PingResult.None;
			}
		}

		if (webRequest.result == UnityWebRequest.Result.Success)
		{
			Dictionary<string, object> responseData = null;
			if (!webRequest.url.Contains("auth/cubicid"))
			{
				try
				{
					responseData = DecodeHttpAuthResponse(webRequest.downloadHandler.data);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}
			else
			{
				try
				{
					string rawText = webRequest.downloadHandler.text;
					if (LogController.AnyLogEnabled)
					{
						LogController.Instance.AddMessage(null, logPrefix + " [RAW RESPONSE]", rawText);
					}
					responseData = JsonConvert.DeserializeObject<HttpAuthResult>(rawText).ToDictionary();
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
					InhouseAnalytics.Instance.LogError(4, "cubic id auth fail");
				}
			}

			if (LogController.AnyLogEnabled)
			{
				LogController.Instance.AddMessage(null, logPrefix, JsonSerializerProvider.GetSerializer().Serialize(responseData));
			}

			ProcessHttpAuthResponseData(responseData);
			return;
		}

		if (webRequest.url.Contains("auth/cubicid"))
		{
			InhouseAnalytics.Instance.LogError(4, "cubic id auth fail");
		}

		if (LogController.AnyLogEnabled)
		{
			LogController.Instance.AddMessage(null, logPrefix, webRequest.error);
		}

		string pingText = pingResult.HasValue ? pingResult.Value.ToString() : "null";
		UnityEngine.Debug.Log(
			$"[ReserveUrls] http auth failed: url='{webRequest.url}', result={webRequest.result}, code={webRequest.responseCode}, error='{webRequest.error}', ping={pingText}, isGrayzone={ReserveUrlsManager.IsGrayzone}");

		if (webRequest.result != UnityWebRequest.Result.ConnectionError)
		{
			if (!ReserveUrlsManager.TrySwitchToNextMetaDomain())
			{
				HandleServerUnderWork(null);
				return;
			}

			UnityEngine.Debug.Log("[ReserveUrls] protocol error: retry http auth in 1s on '" + ReserveUrlsManager.CurrentAuthUrl + "'");
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		}

		if (ReserveUrlsManager.TrySwitchToNextMetaDomain())
		{
			UnityEngine.Debug.Log("[ReserveUrls] connection error: retry http auth in 1s on '" + ReserveUrlsManager.CurrentAuthUrl + "'");
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		}

		if (pingResult.HasValue)
		{
			switch (pingResult.Value)
			{
			case PingResult.ErrorTimeout:
			case PingResult.ErrorBeforeTimeout:
				UnityEngine.Debug.Log("Ping has exceeded timeout and http auth is not completed yet. Detect network issues.");
				PauseAuthorization();
				NotifyNoNetworkConnection();
				return;
			case PingResult.None:
				if (TryConsumeLoadingConnectRetry())
				{
					RestartAuthorizationAfter(NextRetryDelay);
				}
				return;
			case PingResult.Success:
				break;
			default:
				UnityEngine.Debug.Log("Detect network issues.");
				PauseAuthorization();
				NotifyNoNetworkConnection();
				return;
			}
		}

		UnityEngine.Debug.Log("Ping completed and http auth has returned an error. Detect server issues.");
		if (_hasAuthorizedOnce)
		{
			PauseAuthorization();
			NotifyNoConnectionToServer();
			return;
		}

		if (TryConsumeLoadingConnectRetry())
		{
			RestartAuthorizationAfter(NextRetryDelay);
		}
	}

	private static List<string> ParseStringList(Dictionary<string, object> responseData, string key)
	{
		if (responseData == null || !responseData.TryGetValue(key, out object value) || value == null)
		{
			return null;
		}

		if (value is string jsonString)
		{
			if (string.IsNullOrEmpty(jsonString))
			{
				return null;
			}

			try
			{
				value = Json.Deserialize(jsonString);
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
				return null;
			}
		}

		if (!(value is IEnumerable<object> enumerable))
		{
			return null;
		}

		List<string> result = new List<string>();
		foreach (object item in enumerable)
		{
			string itemStr = item?.ToString();
			if (!string.IsNullOrEmpty(itemStr))
			{
				result.Add(itemStr);
			}
		}

		return result.Count > 0 ? result : null;
	}

	private void ProcessHttpAuthResponseData(Dictionary<string, object> responseData)
	{
		if (responseData == null)
		{
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		}

		if (responseData.TryGetValue("server_time", out object serverTimeObj))
		{
			OnGetServerTime?.Invoke(serverTimeObj.ToString());
		}

		responseData.TryGetValueTyped<string>("player_id", out string playerId);
		responseData.TryGetValueTyped<string>("hash", out string hash);
		responseData.TryGetValueTyped<int>("create_to", out int createTo);
		responseData.TryGetValueTyped<string>("check_version", out string checkVersion);
		responseData.TryGetValueTyped<int>("queue_place", out int queuePlace);
		responseData.TryGetValueTyped<int>("polling_timeout", out int pollingTimeout);

		if (UpdatesChecker.Instance != null)
		{
			Dictionary<string, object> checkVersionData = Json.Deserialize(checkVersion) as Dictionary<string, object>;
			UpdatesChecker.Instance.HandleCheckVersionData(checkVersionData);
		}

		NewAccountRequestState.PendingPlayerId = playerId;
		NewAccountRequestState.PendingHash = hash;

		if (responseData.ContainsKey("err_code"))
		{
			int.TryParse(responseData["err_code"]?.ToString(), out int parsedErrCode);
			if (parsedErrCode == HttpErrorCodes.USER_IS_BANNED
				|| parsedErrCode == HttpErrorCodes.USER_PERMANENTLY_BANNED
				|| parsedErrCode == HttpErrorCodes.USER_BANNED_1421)
			{
				if (!string.IsNullOrEmpty(playerId) && !string.Equals(AccountIdHolder.PlayerId, playerId, StringComparison.Ordinal))
				{
					AccountIdHolder.PlayerId = playerId;
				}
			}
		}

		responseData.TryGetValueTyped<string>("currency", out string currency);
		Currency = currency;
		CheckVersionJson = checkVersion;
		IsEasy = false;
		CreateNewAccountTimeout = SaltedInt.Create(0);
		QueueInfo = AuthQueueInfo.Empty;
		IsEpicIdTokenInvalid = false;
		IsAttestTokenInvalid = false;
		BanReasonKey = responseData.ContainsKey("reason_key") ? responseData["reason_key"].ToString() : string.Empty;

		if (!responseData.ContainsKey("err_code"))
		{
			Storager.SetInt("easy", 0);
			responseData.TryGetValueTyped<string>("url", out string serverUrl);
			ReserveUrlsManager.UpdateReserveUrls(
				ParseStringList(responseData, "meta_urls"),
				ParseStringList(responseData, "bundle_urls"));

			responseData.TryGetValueTyped<string>("token", out string token);
			if (!string.IsNullOrEmpty(token))
			{
				SessionKey = token;
				SocketEncryptionData.ReturnToken = SocketTokenTransformer.Transform(token);
				_isCubicIdAuthInProgress = false;
				ServerUrl = ReserveUrlsManager.IsGrayzone ? ReserveUrlsManager.CurrentSocketUrl : serverUrl;
				_sessionKeyKeeper.Start();
				Singleton<WebSocketManager>.Instance.Url = ServerUrl;
				Singleton<WebSocketManager>.Instance.Connect();
				RestartAuthorizationAfter(0f);
				_serverOverloadedRetriesLeft = MAX_SERVER_OVERLOADED_RETRIES;
				SteamTicketRetryAttempt = 0;
				return;
			}

			if (_isCubicIdAuthInProgress)
			{
				InhouseAnalytics.Instance.LogError(4, "character load fail");
			}

			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		}

		Storager.SetInt("easy", 0);
		int errCode = Convert.ToInt32(responseData["err_code"]);
		switch (errCode)
		{
		case HttpErrorCodes.USER_IS_BANNED:
		case HttpErrorCodes.USER_PERMANENTLY_BANNED:
		case HttpErrorCodes.USER_BANNED_1421:
		{
			PauseAuthorization();
			Storager.SetInt("easy", 3);
			IsEasy = true;
			IsPermanentBan = errCode == HttpErrorCodes.USER_PERMANENTLY_BANNED;
			CreateNewAccountTimeout = SaltedInt.Create(createTo);

			if (!responseData.ContainsKey("end_time"))
			{
				BanEndTime = SaltedInt.FromRawInt(0);
			}
			else
			{
				int.TryParse(responseData["end_time"]?.ToString(), out int endTime);
				BanEndTime = SaltedInt.Create(endTime);
			}

			OnPlayerBanFlagReceived?.Invoke();
			return;
		}
		case HttpErrorCodes.QUEUE_WAIT:
			QueueInfo = new AuthQueueInfo(queuePlace, (int)DateTime.Now.ToUnixTimeSeconds() + pollingTimeout);
			OnQueuePlaceUpdated?.Invoke();
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		case HttpErrorCodes.STEAM_TICKET_INVALID:
			SteamAuthTicket = null;
			if (SteamTicketRetryAttempt < 3)
			{
				SteamTicketRetryAttempt++;
				GetNewSteamTicketAndRestartAuth().Forget();
				return;
			}
			IsSteamTicketInvalid = true;
			OnSteamTicketInvalid?.Invoke();
			PauseAuthorization();
			return;
		case HttpErrorCodes.EPIC_ID_TOKEN_INVALID:
			IsEpicIdTokenInvalid = true;
			OnEpicIdTokenInvalid?.Invoke();
			PauseAuthorization();
			return;
		case HttpErrorCodes.ATTEST_TOKEN_INVALID:
			if (AttestRetryAttempt < MAX_ATTEST_TOKEN_RETRIES)
			{
				AttestRetryAttempt++;
				GetNewAttestTokenAndRestartAuth().Forget();
				return;
			}
			IsAttestTokenInvalid = true;
			OnAttestTokenInvalid?.Invoke();
			PauseAuthorization();
			return;
		case HttpErrorCodes.SERVER_UNDER_WORK:
			HandleServerUnderWork(responseData);
			return;
		case HttpErrorCodes.FORCE_UPDATE_REQUIRED:
			ForceUpdateRequired = true;
			PauseAuthorization();
			return;
		case HttpErrorCodes.SERVER_OVERLOADED:
			HandleServerOverloaded();
			return;
		default:
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		}
	}

	// =========================================================================
	// Socket Authorization & Callbacks
	// =========================================================================

	private void AuthorizeWithSessionKeyOrCheckQueue()
	{
		if (QueueInfo.Equals(AuthQueueInfo.Empty))
		{
			AuthorizeWithSessionKey();
		}
		else if (DateTime.Now.ToUnixTimeSeconds() <= QueueInfo.NextPollTimestamp)
		{
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
		}
		else
		{
			SendCheckQueueRequest(socket: true);
		}
	}

	private void AuthorizeWithSessionKey()
	{
		if (!Singleton<WebSocketManager>.Instance.CanSendInternal)
		{
			RestartAuthorizationAfter(0.5f);
			return;
		}

		Dictionary<object, object> payload = new Dictionary<object, object>
		{
			["uniq_id"] = IdForAuthorization,
			["hash"] = HashForAuthorization,
			["device"] = DeviceIdProvider.DeviceId,
			["token"] = SessionKey,
			["return"] = SocketEncryptionData.ReturnToken,
			["platform"] = ProtocolListGetter.CurrentPlatform.ToString(),
			["device_model"] = SystemInfo.deviceModel,
			["type_device"] = Device.isPixelGunLow ? 1 : 2,
			["abuse_method"] = Storager.GetInt("gfts"),
			["root"] = 0,
			["block_param"] = 1,
			["time_zone"] = GetUtcOffsetString(),
			["get_reg_ver"] = 1
		};

		if (!Defs.HasCountrySaved())
		{
			payload["get_country"] = 1;
		}

		RuntimePlatform platform = BuildSettings.BuildTargetPlatform;
		if (platform == RuntimePlatform.OSXPlayer)
		{
			payload["platform_options"] = (int)platform;
		}

		SendAuthViaSocket(payload);
		AuthState = _authState == AuthorizationStates.QuietAuth
			? AuthorizationStates.WaitQuietAuthResponse
			: AuthorizationStates.WaitSocketAuthReponse;
	}

	internal static int GenerateIdSeed()
	{
		byte[] bytes = new byte[4];
		using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
		{
			rng.GetBytes(bytes);
		}
		return BitConverter.ToInt32(bytes, 0) & int.MaxValue;
	}

	private static string GetUtcOffsetString()
	{
		TimeSpan offset = DateTimeOffset.Now.Offset;
		TimeSpan absOffset = offset.Duration();
		string sign = (offset.Hours >= 0 && offset.Minutes >= 0) ? "+" : "-";
		return $"{sign}{absOffset.Hours:D2}{absOffset.Minutes:D2}";
	}

	private void HandleServerOverloaded()
	{
		if (_serverOverloadedRetriesLeft != 0)
		{
			RestartAuthorizationAfter(SERVER_OVERLOADED_RETRY_DELAY);
			_serverOverloadedRetriesLeft--;
		}
		else
		{
			HandleServerUnderWork(null);
		}
	}

	internal void OnDisconnect(Socket socket, Packet packet, params object[] args)
	{
		if (_authState != AuthorizationStates.AuthorizationForbidden)
		{
			PauseAuthorization();
		}
		Singleton<WebSocketManager>.Instance.Close();
	}

	private void OnEventTimeout(WebSocketTimeoutTracker.TimeoutEventArgs data)
	{
		if (ReserveUrlsManager.IsGrayzone && _authState == AuthorizationStates.Authorized)
		{
			UnityEngine.Debug.Log("[ReserveUrls] grayzone: closing socket '" + ReserveUrlsManager.CurrentSocketUrl + "' after event timeout");
			Singleton<WebSocketManager>.Instance.Close();
		}
	}

	public void OnConnect(Socket socket, Packet packet, object[] args)
	{
		HasBadGateway502Error = false;
	}

	internal void OnReconnecting(Socket socket, Packet packet, params object[] args)
	{
		if (_authState == AuthorizationStates.AuthorizationForbidden || _authState == AuthorizationStates.Paused)
		{
			return;
		}

		RestartAuthorizationAfter(AUTHORIZATION_DELAY);
	}

	internal void OnError(Socket socket, Packet packet, params object[] args)
	{
		WebSocketTransport webSocketTransport = socket?.Manager?.Transport as WebSocketTransport;
		HTTPResponse response = webSocketTransport?.Implementation?.InternalRequest?.Response;
		bool isBadGateway = response != null && response.StatusCode == 502;
		HasBadGateway502Error = isBadGateway;

		if (_authState == AuthorizationStates.QuietAuth || _authState == AuthorizationStates.WaitQuietAuthResponse)
		{
			_authorizationDelay = AUTHORIZATION_DELAY;
			if (!isBadGateway)
			{
				PauseAuthorization();
				OnQuietAuthFailed?.Invoke();
			}
		}

		if (ReserveUrlsManager.IsGrayzone && !HasBadGateway502Error)
		{
			SocketManager socketManager = socket?.Manager;
			if (socketManager == Singleton<WebSocketManager>.Instance.Manager)
			{
				Uri uri = socket?.Manager?.Uri;
				UnityEngine.Debug.Log($"[ReserveUrls] socket connection failed on '{uri}', authState={_authState}, invalidating session key and switching meta domain");
				SessionKey = string.Empty;
				ReserveUrlsManager.TrySwitchToNextMetaDomain();
				Singleton<WebSocketManager>.Instance.Url = string.Empty;
				if (_authState != AuthorizationStates.Paused)
				{
					RestartAuthorizationAfter(AUTHORIZATION_DELAY);
				}
			}
		}

		if (webSocketTransport?.Implementation?.InternalRequest is ServerClosedTcpSteamException)
		{
			if (Time.frameCount - _lastApplicationPauseFrame >= 10)
			{
				_authorizationDelay = UnityEngine.Random.Range(20, 60);
			}
			else
			{
				_lastApplicationPauseFrame = 0;
				_authorizationDelay = AUTHORIZATION_DELAY;
			}
		}

		Singleton<WebSocketManager>.Instance.Close();
	}

	private void OnExpiredSessionEvent(Dictionary<string, object> response, Dictionary<object, object> request, List<byte[]> attachments)
	{
		if (!response.ContainsKey("reason") || Convert.ToInt32(response["reason"]) != 1)
		{
			ForbidAuthorization();
		}
		else
		{
			PauseAuthorization();
		}
	}

	private void OnAuthResponse(Dictionary<string, object> response, Dictionary<object, object> request, List<byte[]> attachments)
	{
		uint errCode = ParseAuthResponse(response);
		if (errCode != 0)
		{
			UnityEngine.Debug.Log($"[Auth] auth_v2 fail: err_code={errCode}, state={_authState}, id={IdForAuthorization}");
		}

		IsAppVersionOutdated = errCode == SocketErrorCodes.APP_VERSION_OUTDATED;
		QueueInfo = AuthQueueInfo.Empty;

		switch (errCode)
		{
		case 0u:
			if (_authState == AuthorizationStates.WaitQuietAuthResponse)
			{
				OnQuietAuthorized?.Invoke();
			}
			ReserveUrlsManager.ConfirmCurrentMetaDomain();
			_hasAuthorizedOnce = true;
			_authState = AuthorizationStates.Authorized;
			OnAuthorized?.Invoke();
			return;

		case SocketErrorCodes.QUEUE_WAIT:
			response.TryGetValueTyped<int>("queue_place", out int queuePlace);
			response.TryGetValueTyped<int>("polling_timeout", out int pollingTimeout);
			QueueInfo = new AuthQueueInfo(queuePlace, (int)DateTime.Now.ToUnixTimeSeconds() + pollingTimeout);
			OnQueuePlaceUpdated?.Invoke();
			if (_authState == AuthorizationStates.WaitQuietAuthResponse)
			{
				AuthState = AuthorizationStates.QuietAuth;
			}
			else
			{
				RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			}
			return;

		case SocketErrorCodes.SESSION_KEY_EXPIRED:
		case SocketErrorCodes.APP_VERSION_OUTDATED:
			SessionKey = string.Empty;
			if (_authState == AuthorizationStates.WaitQuietAuthResponse)
			{
				PauseAuthorization();
				OnQuietAuthFailed?.Invoke();
				return;
			}
			AuthState = AuthorizationStates.AuthorizationRevoked;
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;

		default:
			AuthState = AuthorizationStates.Unauthorized;
			RestartAuthorizationAfter(AUTHORIZATION_DELAY);
			return;
		}
	}

	private uint ParseAuthResponse(Dictionary<string, object> response)
	{
		if (response == null)
		{
			return 1u;
		}

		if (response.ContainsKey("err_code"))
		{
			return Convert.ToUInt32(response["err_code"]);
		}

		response.TryGetValueTyped<string>("secret", out string secret);
		response.TryGetValueTyped<string>("id", out string playerId);
		response.TryGetValueTyped<string>("char_key", out string charKey);
		response.TryGetValue("reg_ver", out object regVer);
		response.TryGetValue("reg_time", out object regTime);
		response.TryGetValue("country", out object country);
		response.TryGetValue("continent", out object continent);
		response.TryGetValueTyped<int>("l_online_diff", out int onlineDiff);

		if (response.TryGetValueTyped<Dictionary<string, object>>("last_command", out Dictionary<string, object> lastCommand))
		{
			ProgressUpdater.Instance.HandleIndex(lastCommand);
		}

		if (response.TryGetValueTyped<int>("progress_status", out int progressStatus))
		{
			ProgressErrCodeManager.ApplyProgressStatus(progressStatus);
		}

		int blockValue = response.ContainsKey("block_value") ? Convert.ToInt32(response["block_value"]) : 0;

		bool isNewPlayer = false;
		if (response.ContainsKey("new_player"))
		{
			bool.TryParse(response["new_player"].ToString(), out isNewPlayer);
		}

		int developerFlag = 0;
		if (response.ContainsKey("developer"))
		{
			response.TryGetValueTyped<int>("developer", out developerFlag);
		}

		UpdateLastOnlineTimeDiff(playerId, onlineDiff);

		AccountIdHolder.PlayerId = playerId;
		InhouseAnalytics.Instance.DeveloperFlag = developerFlag;
		MyPlayerInfo.SaveRegistrationVersionAndTime(regVer, regTime);
		if (regTime != null)
		{
			MyPlayerInfo.SetRegistrationTime(Convert.ToInt64(regTime));
		}

		Defs.SaveCountryAndContinent(country, continent);
		IdForAuthorization = playerId;
		HashForAuthorization = secret;

		if (blockValue > 0)
		{
			Storager.SetInt("TableViewKey", blockValue);
		}

		AccountIdHolder.IsNewPlayer = isNewPlayer;
		if (isNewPlayer)
		{
			CharactersController.MarkCharacterAsNewPlayer(playerId);
		}

		CharactersAnalyticsKey = charKey;

		if (isNewPlayer)
		{
			ProgressVersionSlotManager.ClearForNewPlayer();
			Storager.SetString("OldPurchased", string.Empty);
		}

		if (response.ContainsKey("time"))
		{
			OnGetServerTime?.Invoke(response["time"].ToString());
		}

		if (isNewPlayer && string.IsNullOrEmpty(UserExperienceAnalytics.TrackedPlayerId))
		{
			UserExperienceAnalytics.TrackedPlayerId = playerId;
		}

		return 0u;
	}

	private void UpdateLastOnlineTimeDiff(string playerId, int timeDiff)
	{
		if (!playerId.IsNullOrEmpty() && timeDiff >= 0 && (_lastOnlineDiff.playerId != playerId || _lastOnlineDiff.timeDiff == 0))
		{
			_lastOnlineDiff = (playerId, timeDiff);
		}
	}

	private void SendAuthViaSocket(Dictionary<object, object> data)
	{
		if (data != null)
		{
			Singleton<WebSocketManager>.Instance.Send(ServerEventNames.AuthV2, data);
		}
	}

	private void HandleServerUnderWork(Dictionary<string, object> httpResponse)
	{
		ForbidAuthorization();
		ServerNotificationController.Instance.HandleServerUnderWorkNotification(httpResponse);
		Storager.SetInt("easy", 0);
	}

	// =========================================================================
	// Encoding & Network Helpers
	// =========================================================================

	private static void NotifyNoNetworkConnection()
	{
		if (AuthSceneController.Instance != null)
		{
			AuthSceneController.Instance.NoNetworkConnection();
		}
		else
		{
			AuthSceneController.NoNetworkConnectionPending = true;
		}
	}

	private static void NotifyNoConnectionToServer()
	{
		if (AuthSceneController.Instance != null)
		{
			AuthSceneController.Instance.NoConnectionToServer();
		}
		else
		{
			AuthSceneController.NoServerConnectionPending = true;
		}
	}

	private List<byte> EncodeHttpAuthParameters(Dictionary<string, string> parameters)
	{
		List<byte> result = new List<byte>();
		IEnumerable<KeyValuePair<string, string>> shuffled = parameters.Shuffle(new System.Random((int)DateTime.Now.ToUnixTimeSeconds()));
		byte shift = (byte)new System.Random((int)DateTime.UtcNow.ToUnixTimeSeconds()).Next(255);
		int remaining = shuffled.Count();

		foreach (KeyValuePair<string, string> kvp in shuffled)
		{
			byte[] keyBytes = Encoding.Unicode.GetBytes(kvp.Key.ShiftChars(shift));
			byte[] valueBytes = Encoding.Unicode.GetBytes(kvp.Value.ShiftChars(shift));

			remaining--;
			int trailingExtra = remaining == 0 ? 2 : 0;

			byte[] keyLenBytes = BitConverter.GetBytes(keyBytes.Length);
			result.Add(keyLenBytes[0]);
			result.Add(keyLenBytes[1]);

			byte[] valLenBytes = BitConverter.GetBytes(valueBytes.Length + trailingExtra);
			result.Add(valLenBytes[0]);
			result.Add(valLenBytes[1]);

			result.AddRange(keyBytes);
			result.AddRange(valueBytes);
		}

		result.Add(shift);
		result.Add(0);
		return result;
	}

	private Dictionary<string, object> DecodeHttpAuthResponse(byte[] data)
	{
		Dictionary<string, object> result = new Dictionary<string, object>();
		if (data == null || data.Length == 0)
		{
			return result;
		}

		int offset = 0;
		byte shift = data[data.Length - 2];

		do
		{
			short keyByteLength = BitConverter.ToInt16(data, offset);
			short rawValByteLength = BitConverter.ToInt16(data, offset + 2);
			int payloadStart = offset + 4;
			int valByteLength = (payloadStart + keyByteLength + rawValByteLength < data.Length)
				? rawValByteLength
				: rawValByteLength - 2;

			string encodedKey = Encoding.Unicode.GetString(data, payloadStart, keyByteLength);
			string encodedValue = Encoding.Unicode.GetString(data, payloadStart + keyByteLength, valByteLength);
			offset = payloadStart + keyByteLength + valByteLength;

			string key = new string(encodedKey.ShiftChars(-shift));
			result[key] = new string(encodedValue.ShiftChars(-shift));
		}
		while (offset + 2 < data.Length);

		return result;
	}

	private IEnumerator PingHostCoroutine(TaskCompletionSource<PingResult> taskCompletionSource, CancellationToken cancellationToken)
	{
		Ping ping = new Ping("8.8.8.8");
		float timeOut = 20f;

		while (!ping.isDone && timeOut > 0f)
		{
			yield return null;
			if (cancellationToken.IsCancellationRequested)
			{
				taskCompletionSource?.TrySetCanceled();
				yield break;
			}
			timeOut -= Time.unscaledDeltaTime;
		}

		PingResult pingResult;
		if (ping.isDone && ping.time > 0)
		{
			UnityEngine.Debug.Log($"Resolve host {ping.ip} in {ping.time}s");
			pingResult = PingResult.Success;
		}
		else
		{
			UnityEngine.Debug.Log($"Cannot resolve host {ping.ip}. Ping time {ping.time}, time out left {timeOut}.");
			pingResult = timeOut < 0f ? PingResult.ErrorTimeout : PingResult.ErrorBeforeTimeout;
		}

		taskCompletionSource?.TrySetResult(pingResult);
		ping.DestroyPing();
	}
}
