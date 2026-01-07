using System;
using System.Security.Cryptography;

namespace System.Data.SqlClient
{
	// Token: 0x02000238 RID: 568
	public class SqlEnclaveAttestationParameters
	{
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06002319 RID: 8985 RVA: 0x000F2E08 File Offset: 0x000F2208
		public int Protocol { get; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600231A RID: 8986 RVA: 0x000F2E1C File Offset: 0x000F221C
		public ECDiffieHellmanCng ClientDiffieHellmanKey { get; }

		// Token: 0x0600231B RID: 8987 RVA: 0x000F2E30 File Offset: 0x000F2230
		public byte[] GetInput()
		{
			return this.Clone(this._input);
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x000F2E4C File Offset: 0x000F224C
		private byte[] Clone(byte[] arrayToClone)
		{
			if (arrayToClone == null)
			{
				return null;
			}
			byte[] array = new byte[arrayToClone.Length];
			for (int i = 0; i < arrayToClone.Length; i++)
			{
				array[i] = arrayToClone[i];
			}
			return array;
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x000F2E7C File Offset: 0x000F227C
		public SqlEnclaveAttestationParameters(int protocol, byte[] input, ECDiffieHellmanCng clientDiffieHellmanKey)
		{
			if (clientDiffieHellmanKey == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveAttestationParameters._clientDiffieHellmanKeyName, SqlEnclaveAttestationParameters._className);
			}
			if (input == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveAttestationParameters._inputName, SqlEnclaveAttestationParameters._className);
			}
			this._input = input;
			this.Protocol = protocol;
			this.ClientDiffieHellmanKey = clientDiffieHellmanKey;
		}

		// Token: 0x04001544 RID: 5444
		private static readonly string _clientDiffieHellmanKeyName = "ClientDiffieHellmanKey";

		// Token: 0x04001545 RID: 5445
		private static readonly string _inputName = "input";

		// Token: 0x04001546 RID: 5446
		private static readonly string _className = "EnclaveAttestationParameters";

		// Token: 0x04001547 RID: 5447
		private readonly byte[] _input;
	}
}
