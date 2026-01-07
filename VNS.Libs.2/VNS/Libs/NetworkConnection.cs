using System;
using System.ComponentModel;
using System.Net;
using System.Runtime.InteropServices;

namespace VNS.Libs
{
	// Token: 0x0200005E RID: 94
	public class NetworkConnection : IDisposable
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x000198B0 File Offset: 0x00017AB0
		public NetworkConnection(string networkName, NetworkCredential credentials)
		{
			this._networkName = networkName;
			NetResource netResource = new NetResource
			{
				Scope = ResourceScope.GlobalNetwork,
				ResourceType = ResourceType.Disk,
				DisplayType = ResourceDisplaytype.Share,
				RemoteName = networkName
			};
			string username = string.IsNullOrEmpty(credentials.Domain) ? credentials.UserName : string.Format("{0}\\{1}", credentials.Domain, credentials.UserName);
			int num = NetworkConnection.WNetAddConnection2(netResource, credentials.Password, username, 0);
			if (num != 0)
			{
				throw new Win32Exception(num, "Error connecting to remote share");
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00019944 File Offset: 0x00017B44
		~NetworkConnection()
		{
			this.Dispose(false);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00019978 File Offset: 0x00017B78
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001998A File Offset: 0x00017B8A
		protected virtual void Dispose(bool disposing)
		{
			NetworkConnection.WNetCancelConnection2(this._networkName, 0, true);
		}

		// Token: 0x0600057D RID: 1405
		[DllImport("mpr.dll")]
		private static extern int WNetAddConnection2(NetResource netResource, string password, string username, int flags);

		// Token: 0x0600057E RID: 1406
		[DllImport("mpr.dll")]
		private static extern int WNetCancelConnection2(string name, int flags, bool force);

		// Token: 0x040002BD RID: 701
		private string _networkName;
	}
}
