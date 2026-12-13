// Assembly: Assembly-CSharp.dll
// Namespace: Rilisoft.WebSocket
// Deobfuscated with 16.6.1 Rilisoft.WebSocket.WebSocketManager reference and 26.17.0 xrefs

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using BestHTTP;
using BestHTTP.Logger;
using BestHTTP.SocketIO;
using BestHTTP.SocketIO.Events;
using BestHTTP.SocketIO.Transports;
using PGCompany.Banners;
using PlatformSupport.Collections.ObjectModel;
using UnityEngine;

namespace Rilisoft.WebSocket
{
	internal class WebSocketManager : Singleton<WebSocketManager>
	{
		private Dictionary<string, object> _cachedSentEventsToserver; // Obfuscated: 丌丁丗万一万一丟丈

		private Dictionary<int, WebSocketCallback> _pendingCallbacks; // Obfuscated: 丒丘丆丁业丏三丞丁

		private EventsTimeoutController _eventsTimeouts; // Obfuscated: 丗万丛丌万丞不下丌

		private Dictionary<int, TaskCompletionSource<WebSocketResponse>> _pendingTasks; // Obfuscated: 丆丈丑丝业专丈丐丆

		private int _requestId = 1; // Obfuscated: 丁丟且丝三七丏丆丒

		private Coroutine _reconnectCoroutine; // Obfuscated: 丗丁业且上丁丟丈东

		private string _url; // Obfuscated: 丌丅不业丑丛一丂万

		private SocketHeartbeat _heartbeat; // Obfuscated: 专丆丌东丙一丁业不

		private bool _isApplicationPaused; // Obfuscated: 丗丒丄下丐丏丘一丗

		private bool _isApplicationUnfocused; // Obfuscated: 三专丗三丛下一丞丈

		private static float RECONNECT_ATTEMPT_INTERVAL = 1f; // Obfuscated: 丙丝下专丐丒丑丂丟

		internal SocketManager Manager { get; private set; } // Obfuscated: 丌丐丆业丝丆业与且

		internal float LastMessageTime { get; private set; } // Obfuscated: 三丐丂丗丈七丑与专

		internal float LastActivityTime // Obfuscated: 丐三丝丂丞丞丙丙丏
		{
			get
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				float lastMessageTime = LastMessageTime;
				long lastFrameTimestamp = Interlocked.Read(ref SocketActivityTracker.LastFrameTimestamp);
				long timestamp = Stopwatch.GetTimestamp();
				float elapsedSinceFrame = (lastFrameTimestamp != 0L)
					? (float)((double)(timestamp - lastFrameTimestamp) / (double)Stopwatch.Frequency)
					: float.PositiveInfinity;
				if (float.IsInfinity(elapsedSinceFrame))
				{
					return lastMessageTime;
				}
				return Math.Max(lastMessageTime, realtimeSinceStartup - elapsedSinceFrame);
			}
		}

		internal bool IsDisconnected // Obfuscated: 七且东不专七业丁且
		{
			get
			{
				if (Manager == null)
				{
					return false;
				}
				return Manager.State == SocketManager.States.Closed || Manager.State == SocketManager.States.Initial;
			}
		}

		internal bool IsClosed // Obfuscated: 丌丆万七丂丌丌丟丌
		{
			get
			{
				return Manager == null || Manager.State == SocketManager.States.Closed;
			}
		}

		internal string Url // Obfuscated: 丁丌下世专世丕丏业
		{
			get
			{
				return _url;
			}
			set
			{
				if (value == null || !value.Equals(_url))
				{
					_url = value;
				}
			}
		}

		private Socket SioSocket // Obfuscated: 丞丐三丝丗丁丕丞丞
		{
			get
			{
				return Manager?["/sio"];
			}
		}

		internal bool CanSend // Obfuscated: 专丐下专丟万一七一
		{
			get
			{
				return CanSendInternal && Authorization.Instance.IsAuthorized;
			}
		}

		internal bool ReadyForConnect // Obfuscated: 东丙丅丌丄业丌丕上
		{
			get
			{
				return !_url.IsNullOrEmpty();
			}
		}

		internal bool CanSendInternal // Obfuscated: 丅丒一业丞丞与且七
		{
			get
			{
				if (Manager != null && Manager.State == SocketManager.States.Open && Manager["/sio"].IsOpen)
				{
					if (Manager.Transport != null && Manager.Transport.Type == TransportTypes.WebSocket)
					{
						return Manager.Transport.State == TransportStates.Open;
					}
				}
				return false;
			}
		}

		private bool IsAppActive // Obfuscated: 七丁丈丝丌丏丐丐万
		{
			get
			{
				return !_isApplicationPaused && !_isApplicationUnfocused;
			}
		}

		internal void Close() // Obfuscated: 丏丅丈万一七且丙东
		{
			if (Manager == null)
			{
				return;
			}

			StopHeartbeat("close");
			_pendingTasks.ForEach((KeyValuePair<int, TaskCompletionSource<WebSocketResponse>> x) =>
			{
				x.Value.TrySetCanceled();
			});
			_pendingTasks.Clear();
			_eventsTimeouts?.Dispose();
			Manager.Close();
			Manager = null;
			HTTPManager.AbortAll();
		}

		private IEnumerable ReconnectCoroutine() // Obfuscated: 丐丐上一七业丌丁丈
		{
			WaitForSeconds waitForSeconds = new WaitForSeconds(RECONNECT_ATTEMPT_INTERVAL);
			while (true)
			{
				if ((Manager == null || Manager.State == SocketManager.States.Closed) && !_url.IsNullOrEmpty() && Authorization.Instance.TryConsumeLoadingConnectRetry())
				{
					Close();
					yield return null;
					Create();
					yield return null;
				}
				yield return waitForSeconds;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_cachedSentEventsToserver = new Dictionary<string, object>();
			_pendingCallbacks = new Dictionary<int, WebSocketCallback>();
			_pendingTasks = new Dictionary<int, TaskCompletionSource<WebSocketResponse>>();
			_eventsTimeouts?.Dispose();
			_eventsTimeouts = new EventsTimeoutController();
		}

		private void Start()
		{
			Authorization.Instance.Authorize();
		}

		private void Update()
		{
			_heartbeat?.OnUpdate();
		}

		private void OnApplicationPause(bool pauseStatus) // Obfuscated param: 业丕丝丙丗万专丕一
		{
			_isApplicationPaused = pauseStatus;
			if (_heartbeat != null)
			{
				_heartbeat.SetActive(isActive: !pauseStatus && !_isApplicationUnfocused);
			}
		}

		private void OnApplicationFocus(bool hasFocus) // Obfuscated param: 丐丆丅丕丛世丏丆上
		{
			_isApplicationUnfocused = !hasFocus;
			_heartbeat?.SetActive(BannerHelper.IsAppActive(_isApplicationPaused, _isApplicationUnfocused));
		}

		private void StartHeartbeat(WebSocketTransport transport) // Obfuscated: 东不与专东丞丘不专(丗丏专丏丅丐丌丝与)
		{
			StopHeartbeat("restart");
			_heartbeat = new SocketHeartbeat(transport, IsAppActive);
			if (LogController.AnyLogEnabled)
			{
				LogController.Instance.AddMessage(Manager, "SocketHeartbeat start");
			}
		}

		private void StopHeartbeat(string reason) // Obfuscated: 一不丘业上丌专下万(且与丆丐业丗丒丟丝)
		{
			if (_heartbeat != null)
			{
				_heartbeat.Dispose();
				_heartbeat = null;
				if (LogController.AnyLogEnabled)
				{
					LogController.Instance.AddMessage(Manager, "SocketHeartbeat stop (" + reason + ")");
				}
			}
		}

		private void OnDisconnect(Socket socket, Packet packet, params object[] args) // Obfuscated: 丑丐七专丐丏丛丒丛(下丌三三东丛丙丂世, 专丕丐东丏且且东丕, 丌丗与丈丂下丂丛七)
		{
			if (socket?.Manager == Manager)
			{
				StopHeartbeat("disconnect");
			}
		}

		private void Create() // Obfuscated: 世丄丅丄七三不丅且
		{
			if (Manager != null)
			{
				return;
			}

			HTTPManager.Logger.Level = Loglevels.Exception;
			SocketOptions socketOptions = new SocketOptions
			{
				ConnectWith = TransportTypes.WebSocket,
				Reconnection = false,
				ReconnectionAttempts = 3,
				AutoConnect = true,
				ReconnectionDelayMax = TimeSpan.FromSeconds(2.0)
			};

			ObservableDictionary<string, string> queryParams = new ObservableDictionary<string, string>();
			queryParams.Add("client_version", GlobalGameController.AppVersion);
			queryParams.Add("c", "1");
			queryParams.Add("client_ver", "v2");
			queryParams.Add("platform", ProtocolListGetter.CurrentPlatform.ToString());
			socketOptions.AdditionalQueryParams = queryParams;

			if (BuildSettings.BuildTargetPlatform == RuntimePlatform.OSXPlayer)
			{
				socketOptions.AdditionalQueryParams["platform_options"] = "1";
			}

			socketOptions.DebugName = "Main";
			Manager = new SocketManager(new Uri(_url), socketOptions);

			if (Manager.Socket.Manager.Transport.Type == TransportTypes.WebSocket && Manager.Transport is WebSocketTransport webSocketTransport)
			{
				webSocketTransport.Implementation.InternalRequest.CustomCertificateVerifyer = new PixelCertificateVerifyer();
				StartHeartbeat(webSocketTransport);
			}

			_cachedSentEventsToserver.Clear();
			_pendingCallbacks.Clear();

			foreach (string eventName in ServerEventNames.Names)
			{
				SioSocket.On(eventName, OnCustomEvent, autoDecodePayload: false);
			}

			if (Manager != null)
			{
				SioSocket.On(SocketIOEventTypes.Disconnect, OnDisconnect);
				SioSocket.On(SocketIOEventTypes.Disconnect, Authorization.Instance.OnDisconnect);
				SioSocket.On(SocketIOEventTypes.Connect, Authorization.Instance.OnConnect);
				SioSocket.On("reconnecting", Authorization.Instance.OnReconnecting);
				Manager["/"].On(SocketIOEventTypes.Error, Authorization.Instance.OnError);

				if (_reconnectCoroutine == null)
				{
					_reconnectCoroutine = StartCoroutine(ReconnectCoroutine().GetEnumerator());
				}
			}
		}

		internal void Open() // Obfuscated: 东丈世丐丐万下丑丞
		{
			Create();
		}

		internal Task<WebSocketResponse> ListenSocketEvent(string serverEvent, Dictionary<object, object> data) // Obfuscated: 万丆与丙万不不不丆(丂丝丝丒丁丐丙丑业, 丗不专下丒丗丞丝丄)
		{
			data["type"] = serverEvent;
			return SendRequest(ServerEventNames.Subscribe, data, EventsTimeoutController.DefaultTimeout, null, null).task;
		}

		internal void ListenSocketEvent(string serverEvent) // Obfuscated: 万丆与丙万不不不丆(丂丝丝丒丁丐丙丑业)
		{
			Dictionary<object, object> data = new Dictionary<object, object>
			{
				["type"] = serverEvent
			};
			SendRequest(ServerEventNames.Subscribe, data, EventsTimeoutController.DefaultTimeout, null, null);
		}

		internal Task<WebSocketResponse> MuteSocketEvent(string serverEvent, Dictionary<object, object> data) // Obfuscated: 一丝丌且万丂东丌一(丂丝丝丒丁丐丙丑业, 丗不专下丒丗丞丝丄)
		{
			data["type"] = serverEvent;
			return SendRequest(ServerEventNames.Unsubscribe, data, EventsTimeoutController.DefaultTimeout, null, null).task;
		}

		internal void MuteSocketEvent(string serverEvent) // Obfuscated: 一丝丌且万丂东丌一(丂丝丝丒丁丐丙丑业)
		{
			Dictionary<object, object> data = new Dictionary<object, object>
			{
				["type"] = serverEvent
			};
			SendRequest(ServerEventNames.Unsubscribe, data, EventsTimeoutController.DefaultTimeout, null, null);
		}

		private bool SendInternal(string clientEvent, object data, byte[] attachment) // Obfuscated: 丟丟丐丕丂丆丗丒专(业上与下上七上丝不, 丗不专下丒丗丞丝丄, 丙上丆世丄且丅且丘)
		{
			if (!CanSendInternal || (!Authorization.Instance.IsAuthorized && !ServerEventNames.IsAllowedForNonAuth(clientEvent)))
			{
				return false;
			}

			object[] args = (attachment != null)
				? new object[2] { data, attachment }
				: new object[1] { data };
			SioSocket.Emit(clientEvent, args);
			CacheEventData(data);
			return true;
		}

		internal int Send(string clientEvent) // Obfuscated: 与丌丙下丞丙丁一与(业上与下上七上丝不)
		{
			return SendRequest(clientEvent, new Dictionary<object, object>(), EventsTimeoutController.DefaultTimeout, null, null).reqId;
		}

		internal int Send(string clientEvent, Dictionary<object, object> data) // Obfuscated: 与丌丙下丞丙丁一与(业上与下上七上丝不, 丗不专下丒丗丞丝丄)
		{
			return SendRequest(clientEvent, data, EventsTimeoutController.DefaultTimeout, null, null).reqId;
		}

		internal int Send(string clientEvent, WebSocketCallback callback) // Obfuscated: 与丌丙下丞丙丁一与(业上与下上七上丝不, 丑一丁丒丈丂丕丛丘)
		{
			return SendRequest(clientEvent, new Dictionary<object, object>(), EventsTimeoutController.DefaultTimeout, callback, null).reqId;
		}

		internal int Send(string clientEvent, Dictionary<object, object> data, WebSocketCallback callback) // Obfuscated: 与丌丙下丞丙丁一与(业上与下上七上丝不, 丗不专下丒丗丞丝丄, 丑一丁丒丈丂丕丛丘)
		{
			return SendRequest(clientEvent, data, EventsTimeoutController.DefaultTimeout, callback, null).reqId;
		}

		internal int Send(string clientEvent, Dictionary<object, object> data, float timeout) // Obfuscated: 与丌丙下丞丙丁一与(业上与下上七上丝不, 丗不专下丒丗丞丝丄, 丆与丐七一丑东东丘)
		{
			return SendRequest(clientEvent, data, timeout, null, null).reqId;
		}

		internal Task<WebSocketResponse> SendAsync(string clientEvent) // Obfuscated: 与丟丟下上丙丕丒且(业上与下上七上丝不)
		{
			return SendRequest(clientEvent, new Dictionary<object, object>(), EventsTimeoutController.DefaultTimeout, null, null).task;
		}

		internal Task<WebSocketResponse> SendAsync(string clientEvent, Dictionary<object, object> data) // Obfuscated: 与丟丟下上丙丕丒且(业上与下上七上丝不, 丗不专下丒丗丞丝丄)
		{
			return SendRequest(clientEvent, data, EventsTimeoutController.DefaultTimeout, null, null).task;
		}

		internal (int reqId, Task<WebSocketResponse> task) SendRequest(string clientEvent, Dictionary<object, object> data, float timeout, WebSocketCallback callback, byte[] attachment) // Obfuscated: 一三丟且丌不万丑业(业上与下上七上丝不, 丗不专下丒丗丞丝丄, 丆与丐七一丑东东丘, 丑一丁丒丈丂丕丛丘, 丙上丆世丄且丅且丘)
		{
			data["req_id"] = _requestId;
			data["sid"] = Manager?.Handshake?.Sid;

			bool sent = SendInternal(clientEvent, data, attachment);
			int reqId = _requestId++;
			TaskCompletionSource<WebSocketResponse> taskCompletionSource = new TaskCompletionSource<WebSocketResponse>();

			if (sent)
			{
				_eventsTimeouts.AddEvent(reqId, clientEvent, timeout);
				if (callback != null)
				{
					_pendingCallbacks[reqId] = callback;
				}
				_pendingTasks[reqId] = taskCompletionSource;
			}
			else
			{
				taskCompletionSource.TrySetCanceled();
				reqId = -1;
			}

			return (reqId: reqId, task: taskCompletionSource.Task);
		}

		private void OnCustomEvent(Socket socket, Packet packet, params object[] args) // Obfuscated: 丐下丟丂丟丙丂三专(下丌三三东丛丙丂世, 专丕丐东丏且且东丕, 丌丗与丈丂下丂丛七)
		{
			LastMessageTime = Time.realtimeSinceStartup;
			if (packet.AttachmentCount > 0)
			{
				packet.ReconstructAttachmentAsIndex();
			}

			object[] decodedArgs = packet.Decode(Manager["/sio"].Manager.Encoder);
			RemoveEventFromTimeoutController(decodedArgs);

			if (!Authorization.Instance.IsAuthorized && !ServerEventNames.IsAllowedForNonAuth(packet.EventName))
			{
				if (LogController.AnyLogEnabled)
				{
					LogController.Instance.AddMessage(Manager, "<color=red>Incoming event is skipped because client is not authorized</color>", packet.EventName);
				}
				return;
			}

			Dictionary<string, object> responseData = decodedArgs[0] as Dictionary<string, object>;
			Dictionary<object, object> requestData = PopCachedEventData(responseData) as Dictionary<object, object>;

			string eventName = ServerEventNames.Names.Contains(packet.EventName)
				? packet.EventName
				: ServerEventNames.Unknown;
			WebSocketCallbacks.Table.TryGetValue(eventName, out _);

			List<byte[]> attachments = packet.Attachments;
			InvokePendingCallback(responseData, requestData, attachments);
			CompletePendingTask(responseData, requestData, attachments);
		}

		private void CompletePendingTask(Dictionary<string, object> responseData, Dictionary<object, object> requestData, List<byte[]> attachments) // Obfuscated: 万一三丏丁东丕与不(丛丗一七下业上丄丞, 业七丟丛丏丞专丒丂, 世万丄丟东丐丘丂丙)
		{
			if (requestData != null && requestData.TryGetValue("req_id", out object reqIdObj))
			{
				int reqId = Convert.ToInt32(reqIdObj);
				_pendingTasks.TryGetValue(reqId, out TaskCompletionSource<WebSocketResponse> taskCompletionSource);
				_pendingTasks.Remove(reqId);
				if (taskCompletionSource != null)
				{
					WebSocketResponse response = new WebSocketResponse
					{
						Data = responseData,
						RequestData = requestData,
						Attachments = attachments
					};
					taskCompletionSource.TrySetResult(response);
				}
			}
		}

		private void InvokePendingCallback(Dictionary<string, object> responseData, Dictionary<object, object> requestData, List<byte[]> attachments) // Obfuscated: 与丈与下丛丘专东下(丛丗一七下业上丄丞, 业七丟丛丏丞专丒丂, 世万丄丟东丐丘丂丙)
		{
			if (requestData != null && requestData.TryGetValue("req_id", out object reqIdObj))
			{
				int reqId = Convert.ToInt32(reqIdObj);
				_pendingCallbacks.TryGetValue(reqId, out WebSocketCallback callback);
				_pendingCallbacks.Remove(reqId);
				callback?.Invoke(responseData, requestData, attachments);
			}
		}

		private void CacheEventData(object data) // Obfuscated: 下丕专世丝丐丅东不(丗不专下丒丗丞丝丄)
		{
			if (data is Dictionary<object, object> dict)
			{
				string key = string.Format("{0}:{1}", dict["req_id"], dict["sid"]);
				_cachedSentEventsToserver[key] = data;
			}
		}

		private object PopCachedEventData(object responseObj) // Obfuscated: 下专丐丅丆丒专万丑(丁丂七丘丞丌丘业不)
		{
			if (responseObj is Dictionary<string, object> responseDict && ((IDictionary<string, object>)responseDict).TryGet<int>("req_id", out int reqId))
			{
				string sid = Manager.Handshake.Sid;
				string key = $"{reqId}:{sid}";
				if (_cachedSentEventsToserver.TryGetValue(key, out object cachedData))
				{
					_cachedSentEventsToserver.Remove(key);
					return cachedData;
				}
			}
			return null;
		}

		private void RemoveEventFromTimeoutController(params object[] args) // Obfuscated: 不不业东丕丝下丑与(丌丗与丈丂下丂丛七)
		{
			if (args != null && args.Length != 0 && args[0] is Dictionary<string, object> dict && dict.ContainsKey("req_id"))
			{
				int eventId = Convert.ToInt32(dict["req_id"]);
				_eventsTimeouts.RemoveEvent(eventId);
			}
		}

		public WebSocketManager()
		{
		}
	}
}
