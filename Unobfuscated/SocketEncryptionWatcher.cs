// Assembly: Assembly-CSharp.dll
// Namespace: PGCompany.SocketEncryption
// Obfuscated: PGCompany.SocketEncryption.丞世丈丅丏丐下业丅
// Started by Switcher during initialization. Polls Storager for key "handshake" (written by SocketManager.OnTransportConnected
// with Handshake.Sid), forwards it via GameObject.FindWithTag("BatteryCapacity").SendMessage("ToString", sid)
// to BatteryCapacityMonitor, and clears the "handshake" key in Storager.

using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;

namespace PGCompany.SocketEncryption
{
	internal static class SocketEncryptionWatcher // Obfuscated: 丞世丈丅丏丐下业丅
	{
		private static bool _isStarted; // Obfuscated: 七丙专丈丅且丐丝丌

		internal static void Start() // Obfuscated: 丌业丑上专三三业且
		{
			if (!_isStarted)
			{
				_isStarted = true;
				CoroutineRunner.Start(WatchHandshakeCoroutine());
			}
		}

		private static IEnumerator WatchHandshakeCoroutine() // Obfuscated: 丂丙且丙丕丏丑业东
		{
			while (true)
			{
				// Decodes to ASCII "handshake"
				byte[] getKeyBytes = new byte[9] { 238, 72, 27, 140, 215, 187, 228, 94, 221 }
					.Zip(new byte[9] { 129, 36, 112, 227, 159, 206, 128, 48, 179 }, (byte b1, byte b2) => (byte)(((b2 + 5) ^ b1) & 0xFF))
					.ToArray();
				string sid = Storager.getString(Encoding.ASCII.GetString(getKeyBytes), string.Empty);
				if (!string.IsNullOrEmpty(sid))
				{
					GameObject gameObject = GameObject.FindWithTag("BatteryCapacity");
					if (gameObject != null)
					{
						gameObject.SendMessage("ToString", sid);
					}

					// Decodes to ASCII "handshake"
					byte[] clearKeyBytes = new byte[9] { 155, 198, 203, 242, 3, 26, 102, 61, 12 }
						.Zip(new byte[9] { 240, 162, 166, 139, 115, 127, 2, 81, 108 }, (byte b1, byte b2) => (byte)(((b1 - 3) ^ b2) & 0xFF))
						.ToArray();
					Storager.setString(Encoding.ASCII.GetString(clearKeyBytes), string.Empty);
				}
				else
				{
					yield return null;
				}
			}
		}
	}
}
