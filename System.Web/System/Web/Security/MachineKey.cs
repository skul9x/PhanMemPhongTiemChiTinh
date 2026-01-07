using System;
using System.Linq;
using System.Web.Configuration;
using System.Web.Security.Cryptography;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Provides a way to encrypt or hash data by using the same algorithms and key information that are used for ASP.NET forms authentication cookies.</summary>
	// Token: 0x020005E6 RID: 1510
	public static class MachineKey
	{
		/// <summary>Encrypts or hashes data by using the specified cryptographic operations.</summary>
		/// <returns>The hexadecimal representation of the encrypted or hashed data.</returns>
		/// <param name="data">The data to encrypt. To create a byte array from a string, use the <see cref="M:System.Text.UnicodeEncoding.GetBytes(System.String)" /> method.For example, a binary serialized object creates a byte array. If the data is a string, use the <see cref="M:System.Text.UnicodeEncoding.GetBytes(System.String)" /> method. </param>
		/// <param name="protectionOption">The protection option to use. Indicates whether the data parameter should be encrypted or should be hashed, or if both cryptographic operations should be applied.</param>
		// Token: 0x06004C1E RID: 19486 RVA: 0x00103DFC File Offset: 0x00101FFC
		[Obsolete("This method is obsolete and is only provided for compatibility with existing code. It is recommended that new code use the Protect and Unprotect methods instead.")]
		public static string Encode(byte[] data, MachineKeyProtection protectionOption)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (protectionOption == MachineKeyProtection.All || protectionOption == MachineKeyProtection.Validation)
			{
				byte[] array = MachineKeySection.HashData(data, null, 0, data.Length);
				byte[] array2 = new byte[array.Length + data.Length];
				Buffer.BlockCopy(data, 0, array2, 0, data.Length);
				Buffer.BlockCopy(array, 0, array2, data.Length, array.Length);
				data = array2;
			}
			if (protectionOption == MachineKeyProtection.All || protectionOption == MachineKeyProtection.Encryption)
			{
				data = MachineKeySection.EncryptOrDecryptData(true, data, null, 0, data.Length, false, false, IVType.Random, !AppSettings.UseLegacyMachineKeyEncryption);
			}
			return CryptoUtil.BinaryToHex(data);
		}

		/// <summary>Decodes encrypted or hashed data by removing the <see cref="T:System.Web.Security.MachineKeyProtection" /> object that was used to encode the data.</summary>
		/// <returns>The hexadecimal representation of the encrypted or hashed data.</returns>
		/// <param name="encodedData">The encrypted data to decode. The encrypted data is represented as a hexadecimal string which typically is the value that is returned from a call to the <see cref="M:System.Web.Security.MachineKey.Encode(System.Byte[],System.Web.Security.MachineKeyProtection)" /> method.For example, a binary serialized object creates a byte array. If the data is a string, use the <see cref="M:System.Text.UnicodeEncoding.GetBytes(System.String)" /> method.</param>
		/// <param name="protectionOption">The protection option to use. Indicates whether the data parameter should be encrypted or should be hashed, or whether both cryptographic operations should be applied. </param>
		// Token: 0x06004C1F RID: 19487 RVA: 0x00103E7C File Offset: 0x0010207C
		[Obsolete("This method is obsolete and is only provided for compatibility with existing code. It is recommended that new code use the Protect and Unprotect methods instead.")]
		public static byte[] Decode(string encodedData, MachineKeyProtection protectionOption)
		{
			if (encodedData == null)
			{
				throw new ArgumentNullException("encodedData");
			}
			if (encodedData.Length % 2 != 0)
			{
				throw new ArgumentException(null, "encodedData");
			}
			byte[] array = null;
			try
			{
				array = CryptoUtil.HexToBinary(encodedData);
			}
			catch
			{
				throw new ArgumentException(null, "encodedData");
			}
			if (array == null || array.Length < 1)
			{
				throw new ArgumentException(null, "encodedData");
			}
			if (protectionOption == MachineKeyProtection.All || protectionOption == MachineKeyProtection.Encryption)
			{
				array = MachineKeySection.EncryptOrDecryptData(false, array, null, 0, array.Length, false, false, IVType.Random, !AppSettings.UseLegacyMachineKeyEncryption);
				if (array == null)
				{
					return null;
				}
			}
			if (protectionOption == MachineKeyProtection.All || protectionOption == MachineKeyProtection.Validation)
			{
				if (array.Length < MachineKeySection.HashSize)
				{
					return null;
				}
				byte[] array2 = array;
				array = new byte[array2.Length - MachineKeySection.HashSize];
				Buffer.BlockCopy(array2, 0, array, 0, array.Length);
				byte[] array3 = MachineKeySection.HashData(array, null, 0, array.Length);
				if (array3 == null || array3.Length != MachineKeySection.HashSize)
				{
					return null;
				}
				for (int i = 0; i < array3.Length; i++)
				{
					if (array3[i] != array2[array.Length + i])
					{
						return null;
					}
				}
			}
			return array;
		}

		// Token: 0x06004C20 RID: 19488 RVA: 0x00103F78 File Offset: 0x00102178
		public static byte[] Protect(byte[] userData, params string[] purposes)
		{
			if (userData == null)
			{
				throw new ArgumentNullException("userData");
			}
			if (purposes != null && purposes.Any(new Func<string, bool>(string.IsNullOrWhiteSpace)))
			{
				throw new ArgumentException(SR.GetString("MachineKey_InvalidPurpose"), "purposes");
			}
			return MachineKey.Protect(AspNetCryptoServiceProvider.Instance, userData, purposes);
		}

		// Token: 0x06004C21 RID: 19489 RVA: 0x00103FCC File Offset: 0x001021CC
		internal static byte[] Protect(ICryptoServiceProvider cryptoServiceProvider, byte[] userData, string[] purposes)
		{
			Purpose purpose = Purpose.User_MachineKey_Protect.AppendSpecificPurposes(purposes);
			ICryptoService cryptoService = cryptoServiceProvider.GetCryptoService(purpose, CryptoServiceOptions.None);
			return cryptoService.Protect(userData);
		}

		// Token: 0x06004C22 RID: 19490 RVA: 0x00103FF8 File Offset: 0x001021F8
		public static byte[] Unprotect(byte[] protectedData, params string[] purposes)
		{
			if (protectedData == null)
			{
				throw new ArgumentNullException("protectedData");
			}
			if (purposes != null && purposes.Any(new Func<string, bool>(string.IsNullOrWhiteSpace)))
			{
				throw new ArgumentException(SR.GetString("MachineKey_InvalidPurpose"), "purposes");
			}
			return MachineKey.Unprotect(AspNetCryptoServiceProvider.Instance, protectedData, purposes);
		}

		// Token: 0x06004C23 RID: 19491 RVA: 0x0010404C File Offset: 0x0010224C
		internal static byte[] Unprotect(ICryptoServiceProvider cryptoServiceProvider, byte[] protectedData, string[] purposes)
		{
			Purpose purpose = Purpose.User_MachineKey_Protect.AppendSpecificPurposes(purposes);
			ICryptoService cryptoService = cryptoServiceProvider.GetCryptoService(purpose, CryptoServiceOptions.None);
			return cryptoService.Unprotect(protectedData);
		}
	}
}
