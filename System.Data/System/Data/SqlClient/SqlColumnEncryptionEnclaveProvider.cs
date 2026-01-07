using System;
using System.Security.Cryptography;

namespace System.Data.SqlClient
{
	// Token: 0x0200023B RID: 571
	public abstract class SqlColumnEncryptionEnclaveProvider
	{
		// Token: 0x06002335 RID: 9013
		public abstract void GetEnclaveSession(string serverName, string attestationUrl, out SqlEnclaveSession sqlEnclaveSession, out long counter);

		// Token: 0x06002336 RID: 9014
		public abstract SqlEnclaveAttestationParameters GetAttestationParameters();

		// Token: 0x06002337 RID: 9015
		public abstract void CreateEnclaveSession(byte[] enclaveAttestationInfo, ECDiffieHellmanCng clientDiffieHellmanKey, string attestationUrl, string servername, out SqlEnclaveSession sqlEnclaveSession, out long counter);

		// Token: 0x06002338 RID: 9016
		public abstract void InvalidateEnclaveSession(string serverName, string enclaveAttestationUrl, SqlEnclaveSession enclaveSession);
	}
}
