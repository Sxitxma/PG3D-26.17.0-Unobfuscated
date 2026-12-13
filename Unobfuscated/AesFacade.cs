// Assembly: Assembly-CSharp.dll
// Namespace: Rilisoft
// Obfuscated: Rilisoft.丙一丁丆七下丑丘丐 (verified against 16.6.1 Rilisoft.AesFacade)

using System;
using System.IO;
using System.Security.Cryptography;

namespace Rilisoft
{
	public sealed class AesFacade // Obfuscated: 丙一丁丆七下丑丘丐
	{
		private readonly SymmetricAlgorithm _aes; // Obfuscated: 丘丗丙丆东丂万不一

		public AesFacade(byte[] masterKey) // Obfuscated param: 业丟丗丛丆丒丆专丌
		{
			if (masterKey == null)
			{
				throw new ArgumentNullException("masterKey");
			}

			byte[] derivedBytes = new Rfc2898DeriveBytes(masterKey, new byte[8] { 76, 130, 161, 24, 36, 100, 21, 150 }, 1).GetBytes(48);
			byte[] key = new byte[32];
			Array.Copy(derivedBytes, 0, key, 0, key.Length);

			byte[] iv = new byte[16];
			Array.Copy(derivedBytes, key.Length, iv, 0, iv.Length);

			_aes = Rijndael.Create();
			_aes.KeySize = 256;
			_aes.BlockSize = 128;
			_aes.Key = key;
			_aes.IV = iv;
			_aes.Mode = CipherMode.CFB;
			_aes.Padding = PaddingMode.PKCS7;
		}

		public byte[] Decrypt(byte[] ciphertext) // Obfuscated: 丐丂丞丐东不丑东丗(一丘丙丏专专业丏丐)
		{
			if (ciphertext == null)
			{
				throw new ArgumentNullException("ciphertext");
			}

			using (ICryptoTransform decryptor = _aes.CreateDecryptor())
			using (MemoryStream memoryStream = new MemoryStream())
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Write))
			{
				cryptoStream.Write(ciphertext, 0, ciphertext.Length);
				cryptoStream.Close();
				return memoryStream.ToArray();
			}
		}

		public byte[] Encrypt(byte[] plaintext, bool preallocateBuffer = false) // Obfuscated: 丘丟与丘丁丞一丆丄(丞上丌丏丗丅一丕丛, 东丌丂不丂三丅丆丌)
		{
			if (plaintext == null)
			{
				throw new ArgumentNullException("plaintext");
			}

			int blockSizeBytes = _aes.BlockSize / 8;
			int paddedLength = plaintext.Length - 1 + blockSizeBytes;
			int capacity = paddedLength - (paddedLength % blockSizeBytes);

			using (ICryptoTransform encryptor = _aes.CreateEncryptor())
			using (MemoryStream memoryStream = preallocateBuffer ? new MemoryStream(capacity) : new MemoryStream())
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
			{
				cryptoStream.Write(plaintext, 0, plaintext.Length);
				cryptoStream.Close();
				return memoryStream.ToArray();
			}
		}
	}
}
