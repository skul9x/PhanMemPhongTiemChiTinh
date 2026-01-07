using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the type of encryption process that is used for validation and encryption of data. </summary>
	// Token: 0x02000714 RID: 1812
	public enum MachineKeyValidation
	{
		/// <summary>Specifies that ASP.NET uses the Message Digest 5 (MD5) hash algorithm. This algorithm performs better than SHA1.</summary>
		// Token: 0x04002E6D RID: 11885
		MD5,
		/// <summary>Specifies that ASP.NET uses the SHA1 hash algorithm.</summary>
		// Token: 0x04002E6E RID: 11886
		SHA1,
		/// <summary>Specifies that ASP.NET uses TripleDES (3DES) encryption. TripleDES uses three successive iterations of the DES algorithm.</summary>
		// Token: 0x04002E6F RID: 11887
		TripleDES,
		/// <summary>Specifies that ASP.NET uses AES (Rijndael) encryption.</summary>
		// Token: 0x04002E70 RID: 11888
		AES,
		/// <summary>Specifies that ASP.NET uses HMACSHA256, which uses the SHA256 hash function to output a 256-bit hash value. This is the default value.</summary>
		// Token: 0x04002E71 RID: 11889
		HMACSHA256,
		/// <summary>Specifies that ASP.NET uses HMACSHA384, which uses the SHA384 hash function to output a 384-bit hash value.</summary>
		// Token: 0x04002E72 RID: 11890
		HMACSHA384,
		/// <summary>Specifies that ASP.NET uses HMACSHA512, which uses the SHA512 hash function to output a 512-bit hash value.</summary>
		// Token: 0x04002E73 RID: 11891
		HMACSHA512,
		/// <summary>Specifies that ASP.NET uses a custom algorithm in the format "alg:algorithm_name", where the hashing algorithm can be any implementation that derives from <see cref="T:System.Security.Cryptography.KeyedHashAlgorithm" />. </summary>
		// Token: 0x04002E74 RID: 11892
		Custom
	}
}
