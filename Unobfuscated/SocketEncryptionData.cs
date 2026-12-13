// Assembly: Assembly-CSharp.dll
// Namespace: PGCompany.SocketEncryption
// Obfuscated: PGCompany.SocketEncryption.世且专上丒与七丕丛
// Holds the transformed "return" token (used by Authorization in "auth_v2")
// and the single-read 32-byte AES MasterKey (set by BatteryCapacityMonitor, consumed by SocketManager.Extras -> AesFacade).

using System;
using System.Diagnostics;
using UnityEngine;

namespace PGCompany.SocketEncryption
{
	internal static class SocketEncryptionData // Obfuscated: 世且专上丒与七丕丛
	{
		private static byte[] _masterKey; // Obfuscated: 丒丐丆专丕与下东丒

		internal static string ReturnToken { get; set; } // Obfuscated: 下丘一不丂不丗丗丗

		internal static byte[] MasterKey // Obfuscated: 万与与丟丗下丒丁一
		{
			get
			{
				byte[] result = _masterKey;
				_masterKey = null;
				return result;
			}
			set
			{
				BitConverter.ToString(value);
				_masterKey = value;
			}
		}

		[Conditional("RILISOFT_DEBUG")]
		internal static void Log(string message) // Obfuscated: 丑丁丗丆丞丁丆东七(七丗不下丒七七业丐)
		{
			UnityEngine.Debug.Log("[Security] " + message);
		}
	}
}
