// Assembly: Assembly-CSharp.dll
// Namespace: BestHTTP.SocketIO
// Deobfuscated with 16.6.1 BestHTTP.SocketIO.Socket reference and 26.17.0 xrefs
// Note: In Emit(), Pixel Gun 3D encrypts both eventName and JSON-encoded arguments via
// Manager.Extras.Encrypt(...) (Rilisoft.AesFacade) and sends them as the last two binary attachments
// of a SocketIOEventTypes.BinaryEvent packet.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using BestHTTP.JSON;
using BestHTTP.SocketIO.Events;
using BestHTTP.SocketIO.JsonEncoders;
using UnityEngine;

namespace BestHTTP.SocketIO
{
	public sealed class Socket : ISocket
	{
		private Dictionary<int, SocketIOAckCallback> AckCallbacks;

		private EventTable EventCallbacks;

		private List<object> arguments;

		public SocketManager Manager { get; private set; }

		public string Namespace { get; private set; }

		public string Id { get; private set; }

		public bool IsOpen { get; private set; }

		public bool AutoDecodePayload { get; set; }

		internal Socket(string nsp, SocketManager manager)
		{
			arguments = new List<object>();
			Namespace = nsp;
			Manager = manager;
			IsOpen = false;
			AutoDecodePayload = true;
			EventCallbacks = new EventTable(this);
		}

		void ISocket.Open()
		{
			if (Manager.State == SocketManager.States.Open)
			{
				OnTransportOpen(Manager.GetSocket("/"), null, Array.Empty<object>());
				return;
			}

			Socket rootSocket = Manager.GetSocket("/");
			rootSocket.EventCallbacks.Unregister("connect", OnTransportOpen);
			rootSocket.EventCallbacks.Register("connect", OnTransportOpen, onlyOnce: false, rootSocket.AutoDecodePayload);

			if (Manager.Options.AutoConnect && Manager.State == SocketManager.States.Initial)
			{
				Manager.Open();
			}
		}

		public void Disconnect()
		{
			((ISocket)this).Disconnect(true);
		}

		void ISocket.Disconnect(bool remove)
		{
			if (IsOpen)
			{
				Packet packet = new Packet
				{
					TransportEvent = TransportEventTypes.Message,
					SocketIOEvent = SocketIOEventTypes.Disconnect,
					Namespace = Namespace,
					Payload = string.Empty,
					AttachmentCount = 0
				};
				((IManager)Manager).SendPacket(packet);
				IsOpen = false;
				((ISocket)this).OnPacket(packet);
			}

			if (AckCallbacks != null)
			{
				AckCallbacks.Clear();
			}

			if (remove)
			{
				EventCallbacks.Table.Clear();
				((IManager)Manager).Remove(this);
			}
		}

		public Socket Emit(string eventName, params object[] args)
		{
			return Emit(eventName, null, args);
		}

		public Socket Emit(string eventName, SocketIOAckCallback callback, params object[] args)
		{
			for (int i = 0; i < EventNames.BlacklistedEvents.Length; i++)
			{
				if (string.Compare(EventNames.BlacklistedEvents[i], eventName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					throw new ArgumentException("Blacklisted event: " + eventName);
				}
			}

			arguments.Clear();
			List<byte[]> attachments = new List<byte[]>();
			int nextPlaceholderNum = 0;

			if (args != null && args.Length != 0)
			{
				for (int i = 0; i < args.Length; i++)
				{
					if (args[i] is byte[] binaryArg)
					{
						Dictionary<string, object> binaryPlaceholder = new Dictionary<string, object>(2)
						{
							{ "_placeholder", true },
							{ "num", nextPlaceholderNum++ }
						};
						arguments.Add(binaryPlaceholder);
						attachments.Add(binaryArg);
					}
					else
					{
						arguments.Add(args[i]);
					}
				}
			}

			// Obfuscated call: Manager.Extras.丘丟与丘丁丞一丆丄(...) -> AesFacade.Encrypt(...)
			byte[] encryptedEventName = Manager.Extras.Encrypt(Encoding.UTF8.GetBytes(eventName));
			byte[] encryptedArgsPayload;
			try
			{
				string encodedArgs = Manager.Encoder.EncodeNoSquareBraces(arguments);
				// Obfuscated call: Manager.Extras.丘丟与丘丁丞一丆丄(...) -> AesFacade.Encrypt(...)
				encryptedArgsPayload = Manager.Extras.Encrypt(Encoding.UTF8.GetBytes(encodedArgs));
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				((ISocket)this).EmitError(SocketIOErrors.Internal, "Error while encoding payload: " + ex.Message + " " + ex.StackTrace);
				return this;
			}

			arguments.Clear();

			Dictionary<string, object> eventNamePlaceholder = new Dictionary<string, object>(2)
			{
				{ "_placeholder", true },
				{ "num", nextPlaceholderNum++ }
			};
			Dictionary<string, object> argsPayloadPlaceholder = new Dictionary<string, object>(2)
			{
				{ "_placeholder", true },
				{ "num", nextPlaceholderNum }
			};

			arguments.Add(eventNamePlaceholder);
			arguments.Add(argsPayloadPlaceholder);
			attachments.Add(encryptedEventName);
			attachments.Add(encryptedArgsPayload);

			string encodedPlaceholderPayload = Manager.Encoder.Encode(arguments);
			arguments.Clear();

			if (encodedPlaceholderPayload == null)
			{
				throw new ArgumentException("Encoding the arguments to JSON failed!");
			}

			int ackId = 0;
			if (callback != null)
			{
				int location = Manager.NextAckId;
				ackId = Interlocked.Increment(ref location);
				if (AckCallbacks == null)
				{
					AckCallbacks = new Dictionary<int, SocketIOAckCallback>();
				}
				AckCallbacks[ackId] = callback;
			}

			Packet packet = new Packet
			{
				TransportEvent = TransportEventTypes.Message,
				SocketIOEvent = SocketIOEventTypes.BinaryEvent,
				Namespace = Namespace,
				Payload = encodedPlaceholderPayload,
				AttachmentCount = attachments.Count,
				Id = ackId,
				Attachments = attachments
			};

			if (LogController.AnyLogEnabled)
			{
				object[] logArgs = args ?? new object[0];
				packet.OriginalPayload = Manager.Encoder.Encode(logArgs.Where((object x) => x != null && !(x is byte[])).ToList());
				packet.OriginalEventName = eventName;
			}

			((IManager)Manager).SendPacket(packet);
			return this;
		}

		public Socket EmitAck(Packet originalPacket, params object[] args)
		{
			if (originalPacket == null)
			{
				throw new ArgumentNullException("originalPacket == null!");
			}

			if (originalPacket.SocketIOEvent != SocketIOEventTypes.Event && originalPacket.SocketIOEvent != SocketIOEventTypes.BinaryEvent)
			{
				throw new ArgumentException("Wrong packet - you can't send an Ack for a packet with id == 0 and SocketIOEvent != Event or SocketIOEvent != BinaryEvent!");
			}

			arguments.Clear();
			if (args != null && args.Length != 0)
			{
				arguments.AddRange(args);
			}

			string encodedPayload;
			try
			{
				encodedPayload = Manager.Encoder.Encode(arguments);
			}
			catch (Exception ex)
			{
				((ISocket)this).EmitError(SocketIOErrors.Internal, "Error while encoding payload: " + ex.Message + " " + ex.StackTrace);
				return this;
			}

			if (encodedPayload == null)
			{
				throw new ArgumentException("Encoding the arguments to JSON failed!");
			}

			SocketIOEventTypes packetType = (originalPacket.SocketIOEvent == SocketIOEventTypes.Event)
				? SocketIOEventTypes.Ack
				: SocketIOEventTypes.BinaryAck;
			Packet packet = new Packet(TransportEventTypes.Message, packetType, Namespace, encodedPayload, 0, originalPacket.Id);
			((IManager)Manager).SendPacket(packet);
			return this;
		}

		public void On(string eventName, SocketIOCallback callback)
		{
			EventCallbacks.Register(eventName, callback, onlyOnce: false, AutoDecodePayload);
		}

		public void On(SocketIOEventTypes type, SocketIOCallback callback)
		{
			EventCallbacks.Register(EventNames.GetNameFor(type), callback, onlyOnce: false, AutoDecodePayload);
		}

		public void On(string eventName, SocketIOCallback callback, bool autoDecodePayload)
		{
			EventCallbacks.Register(eventName, callback, onlyOnce: false, autoDecodePayload);
		}

		public void On(SocketIOEventTypes type, SocketIOCallback callback, bool autoDecodePayload)
		{
			EventCallbacks.Register(EventNames.GetNameFor(type), callback, onlyOnce: false, autoDecodePayload);
		}

		public void Once(string eventName, SocketIOCallback callback)
		{
			EventCallbacks.Register(eventName, callback, onlyOnce: true, AutoDecodePayload);
		}

		public void Once(SocketIOEventTypes type, SocketIOCallback callback)
		{
			EventCallbacks.Register(EventNames.GetNameFor(type), callback, onlyOnce: true, AutoDecodePayload);
		}

		public void Once(string eventName, SocketIOCallback callback, bool autoDecodePayload)
		{
			EventCallbacks.Register(eventName, callback, onlyOnce: true, autoDecodePayload);
		}

		public void Once(SocketIOEventTypes type, SocketIOCallback callback, bool autoDecodePayload)
		{
			EventCallbacks.Register(EventNames.GetNameFor(type), callback, onlyOnce: true, autoDecodePayload);
		}

		public void Off()
		{
			EventCallbacks.Table.Clear();
		}

		public void Off(string eventName)
		{
			EventCallbacks.Table.Remove(eventName);
		}

		public void Off(SocketIOEventTypes type)
		{
			EventCallbacks.Table.Remove(EventNames.GetNameFor(type));
		}

		public void Off(string eventName, SocketIOCallback callback)
		{
			EventCallbacks.Unregister(eventName, callback);
		}

		public void Off(SocketIOEventTypes type, SocketIOCallback callback)
		{
			EventCallbacks.Unregister(EventNames.GetNameFor(type), callback);
		}

		void ISocket.OnPacket(Packet packet)
		{
			switch (packet.SocketIOEvent)
			{
			case SocketIOEventTypes.Error:
			{
				Error error;
				bool success = true;
				if (packet.Payload != null)
				{
					int index = 0;
					object parsed = Json.ParseValue(packet.Payload.ToCharArray(), ref index, ref success);
					if (!success)
					{
						break;
					}

					if (parsed is Dictionary<string, object> errDict && errDict.ContainsKey("code"))
					{
						error = new Error((SocketIOErrors)Convert.ToInt32(errDict["code"]), errDict["message"] as string);
						EventCallbacks.Call(EventNames.GetNameFor(SocketIOEventTypes.Error), packet, error);
						return;
					}
				}

				error = new Error(SocketIOErrors.Custom, packet.Payload);
				EventCallbacks.Call(EventNames.GetNameFor(SocketIOEventTypes.Error), packet, error);
				return;
			}
			case SocketIOEventTypes.Disconnect:
				if (IsOpen)
				{
					IsOpen = false;
					EventCallbacks.Call(EventNames.GetNameFor(SocketIOEventTypes.Disconnect), packet, Array.Empty<object>());
					((ISocket)this).Disconnect(true);
				}
				break;
			case SocketIOEventTypes.Connect:
				Id = (Namespace != "/")
					? Namespace + "#" + Manager.Handshake.Sid
					: Manager.Handshake.Sid;
				break;
			}

			EventCallbacks.Call(packet);

			if ((packet.SocketIOEvent != SocketIOEventTypes.Ack && packet.SocketIOEvent != SocketIOEventTypes.BinaryAck) || AckCallbacks == null)
			{
				return;
			}

			if (AckCallbacks.TryGetValue(packet.Id, out SocketIOAckCallback ackCallback) && ackCallback != null)
			{
				try
				{
					object[] args = AutoDecodePayload ? packet.Decode(Manager.Encoder) : null;
					ackCallback(this, packet, args);
				}
				catch (Exception ex)
				{
					HTTPManager.Logger.Exception("Socket", "ackCallback", ex);
				}
			}

			AckCallbacks.Remove(packet.Id);
		}

		void ISocket.EmitEvent(SocketIOEventTypes type, params object[] args)
		{
			((ISocket)this).EmitEvent(EventNames.GetNameFor(type), args);
		}

		void ISocket.EmitEvent(string eventName, params object[] args)
		{
			if (!string.IsNullOrEmpty(eventName))
			{
				EventCallbacks.Call(eventName, null, args);
			}
		}

		void ISocket.EmitError(SocketIOErrors errCode, string msg)
		{
			((ISocket)this).EmitEvent(SocketIOEventTypes.Error, new object[1]
			{
				new Error(errCode, msg)
			});
		}

		private void OnTransportOpen(Socket socket, Packet packet, params object[] args)
		{
			if (Namespace != "/")
			{
				((IManager)Manager).SendPacket(new Packet(TransportEventTypes.Message, SocketIOEventTypes.Connect, Namespace, string.Empty));
			}
			IsOpen = true;
		}
	}
}
