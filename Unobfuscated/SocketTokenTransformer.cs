// Assembly: Assembly-CSharp.dll
// Namespace: PGCompany.SocketEncryption
// Obfuscated: PGCompany.SocketEncryption.三丞不一丌丁丅丄丛
// Called by Authorization after HTTP auth returns "token" to compute the irreversible "return" parameter
// sent alongside "token" in the WebSocket "auth_v2" event.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PGCompany.SocketEncryption
{
	internal static class SocketTokenTransformer // Obfuscated: 三丞不一丌丁丅丄丛
	{
		internal static string Transform(string token) // Obfuscated: 丁下丒业丌万丒三丏(丙三丏与丞三三东丌)
		{
			string reversedUpper = new string(token.ToUpper().Reverse().ToArray());
			byte[] digits = Encoding.ASCII.GetBytes(reversedUpper).SelectMany((byte x) =>
			{
				List<byte> byteDigits = new List<byte>();
				uint remaining = x;
				do
				{
					byteDigits.Add((byte)(remaining % 10));
					remaining /= 10u;
				}
				while (remaining != 0);
				byteDigits.Reverse();
				return byteDigits;
			}).ToArray();

			int halfLength = digits.Length / 2;
			if (digits.Length % 2 == 1)
			{
				byte temp = digits[halfLength];
				digits[halfLength] = digits[digits.Length - 1];
				digits[digits.Length - 1] = temp;
			}

			byte[] firstHalf = new byte[halfLength];
			byte[] secondHalf = new byte[halfLength];
			Array.Copy(digits, 0, firstHalf, 0, halfLength);
			Array.Copy(digits, halfLength, secondHalf, 0, halfLength);

			byte[] transformedBytes = firstHalf
				.Select((byte x) => (byte)(x * 2))
				.Zip(secondHalf.Select((byte x) => (byte)(x >> 1)), (byte first, byte second) => (byte)((second + first + 56) & 0xFF))
				.ToArray();

			return Encoding.UTF8.GetString(transformedBytes);
		}
	}
}
