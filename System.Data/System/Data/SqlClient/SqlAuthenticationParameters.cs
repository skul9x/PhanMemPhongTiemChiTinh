using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Data.SqlClient
{
	// Token: 0x020001D9 RID: 473
	public class SqlAuthenticationParameters
	{
		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000D3054 File Offset: 0x000D2454
		public SqlAuthenticationMethod AuthenticationMethod { get; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x000D3068 File Offset: 0x000D2468
		public string Resource { get; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x000D307C File Offset: 0x000D247C
		public string Authority { get; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x000D3090 File Offset: 0x000D2490
		public string UserId { get; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x000D30A4 File Offset: 0x000D24A4
		public string Password { get; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x000D30B8 File Offset: 0x000D24B8
		public Guid ConnectionId { get; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x000D30CC File Offset: 0x000D24CC
		public string ServerName { get; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001DFF RID: 7679 RVA: 0x000D30E0 File Offset: 0x000D24E0
		public string DatabaseName { get; }

		// Token: 0x06001E00 RID: 7680 RVA: 0x000D30F4 File Offset: 0x000D24F4
		protected SqlAuthenticationParameters(SqlAuthenticationMethod authenticationMethod, string serverName, string databaseName, string resource, string authority, string userId, string password, Guid connectionId)
		{
			this.AuthenticationMethod = authenticationMethod;
			this.ServerName = serverName;
			this.DatabaseName = databaseName;
			this.Resource = resource;
			this.Authority = authority;
			this.UserId = userId;
			this.Password = password;
			this.ConnectionId = connectionId;
		}

		// Token: 0x020003C9 RID: 969
		internal class Builder
		{
			// Token: 0x06003535 RID: 13621 RVA: 0x00144158 File Offset: 0x00143558
			public static implicit operator SqlAuthenticationParameters(SqlAuthenticationParameters.Builder builder)
			{
				return new SqlAuthenticationParameters(builder._authenticationMethod, builder._serverName, builder._databaseName, builder._resource, builder._authority, builder._userId, builder._password, builder._connectionId);
			}

			// Token: 0x06003536 RID: 13622 RVA: 0x0014419C File Offset: 0x0014359C
			public SqlAuthenticationParameters.Builder WithUserId(string userId)
			{
				this._userId = userId;
				return this;
			}

			// Token: 0x06003537 RID: 13623 RVA: 0x001441B4 File Offset: 0x001435B4
			public SqlAuthenticationParameters.Builder WithPassword(string password)
			{
				this._password = password;
				return this;
			}

			// Token: 0x06003538 RID: 13624 RVA: 0x001441CC File Offset: 0x001435CC
			public SqlAuthenticationParameters.Builder WithPassword(SecureString password)
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					intPtr = Marshal.SecureStringToGlobalAllocUnicode(password);
					this._password = Marshal.PtrToStringUni(intPtr);
				}
				finally
				{
					Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
				}
				return this;
			}

			// Token: 0x06003539 RID: 13625 RVA: 0x00144218 File Offset: 0x00143618
			public SqlAuthenticationParameters.Builder WithConnectionId(Guid connectionId)
			{
				this._connectionId = connectionId;
				return this;
			}

			// Token: 0x0600353A RID: 13626 RVA: 0x00144230 File Offset: 0x00143630
			internal Builder(SqlAuthenticationMethod authenticationMethod, string resource, string authority, string serverName, string databaseName)
			{
				this._authenticationMethod = authenticationMethod;
				this._serverName = serverName;
				this._databaseName = databaseName;
				this._resource = resource;
				this._authority = authority;
			}

			// Token: 0x040020D6 RID: 8406
			private readonly SqlAuthenticationMethod _authenticationMethod;

			// Token: 0x040020D7 RID: 8407
			private readonly string _serverName;

			// Token: 0x040020D8 RID: 8408
			private readonly string _databaseName;

			// Token: 0x040020D9 RID: 8409
			private readonly string _resource;

			// Token: 0x040020DA RID: 8410
			private readonly string _authority;

			// Token: 0x040020DB RID: 8411
			private string _userId;

			// Token: 0x040020DC RID: 8412
			private string _password;

			// Token: 0x040020DD RID: 8413
			private Guid _connectionId = Guid.NewGuid();
		}
	}
}
