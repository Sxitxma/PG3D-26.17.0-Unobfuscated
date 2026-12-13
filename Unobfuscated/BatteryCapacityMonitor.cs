// Assembly: Assembly-CSharp.dll
// Namespace: PGCompany
// Disguised MonoBehaviour attached to GameObject tagged "BatteryCapacity".
// Receives the Socket.IO Handshake.Sid via SendMessage("ToString", sid) from SocketEncryptionWatcher,
// derives the 32-byte AES master key, and stores it in SocketEncryptionData.MasterKey for AesFacade.

using System;
using System.Runtime.CompilerServices;
using System.Text;
using PGCompany.SocketEncryption;
using Rilisoft;
using UnityEngine;

namespace PGCompany
{
	internal sealed class BatteryCapacityMonitor : MonoBehaviour
	{
		public string ToString(string deviceModel)
		{
			// Note: deviceModel is actually the WebSocket Handshake.Sid sent via SendMessage("ToString", sid)
			SocketEncryptionData.MasterKey = DeriveMasterKey(deviceModel);
			return deviceModel;
		}

		private byte[] DeriveMasterKey(string sid) // Obfuscated: 丛丞丂丂丅七丘专丛(下丏丐丅丂七丏丞且)
		{
			char[] repeatedChars = new char[32];
			for (int i = 0; i < repeatedChars.Length; i++)
			{
				repeatedChars[i] = sid[i % sid.Length];
			}

			byte[] utf8Bytes = Encoding.UTF8.GetBytes(repeatedChars);
			int[] scaledValues = new int[32];
			for (int i = 0; i < utf8Bytes.Length; i++)
			{
				scaledValues[i] = (i + 1) * utf8Bytes[i];
			}

			int[] mixedValues = new int[32];
			for (int i = 0; i < scaledValues.Length; i++)
			{
				mixedValues[i] = ((i + 1) % 3 == 0)
					? scaledValues[i] + (scaledValues[i - 1] % 7)
					: scaledValues[i];
			}

			int[] reversedValues = new int[32];
			for (int i = 0; i < mixedValues.Length; i++)
			{
				reversedValues[i] = mixedValues[31 - i];
			}

			int[] foldedValues = new int[32];
			for (int i = 0; i < reversedValues.Length; i++)
			{
				foldedValues[i] = (i < reversedValues.Length / 2)
					? reversedValues[i]
					: reversedValues[reversedValues.Length - i - 1] + reversedValues[i];
			}

			byte[] baseKey = new byte[32];
			for (int i = 0; i < foldedValues.Length; i++)
			{
				baseKey[i] = (byte)(foldedValues[i] % 256);
			}

			byte[] masterKey = new byte[32];
			for (int i = 0; i < masterKey.Length; i++)
			{
				byte b = baseKey[i];
				if (BuildSettings.BuildTargetPlatform == RuntimePlatform.WindowsPlayer)
				{
					masterKey[i] = (byte)(-b & 0xFF);
				}
				else if (BuildSettings.BuildTargetPlatform == RuntimePlatform.OSXPlayer)
				{
					masterKey[i] = (byte)(b * b);
				}
				else
				{
					masterKey[i] = b;
				}
			}

			return masterKey;
		}

		public BatteryCapacityMonitor()
		{
		}

		[CompilerGenerated]
		internal static string DecodeBase64(string base64) // Obfuscated: 丑丄三专丛世下丝丘(与丈丟丁且丄上丅丛)
		{
			return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
		}
	}
}
