using System;
using System.ServiceModel;
using NLog;
using VMS.API.Binding.CheckCard;
using VNS.Libs;

namespace VMS.API.Binding
{
	// Token: 0x02000002 RID: 2
	public class CheckCard_BHYT
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public CheckCard_BHYT()
		{
			BasicHttpBinding basicHttpBinding = new BasicHttpBinding(BasicHttpSecurityMode.None);
			basicHttpBinding.Name = "BasicHttpBinding_ILichSuKCB";
			basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
			basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
			EndpointAddress remoteAddress = new EndpointAddress(globalVariables.BHXH_WebPath);
			this._lichSuKcbClient = new LichSuKCBClient(basicHttpBinding, remoteAddress);
			this.log = LogManager.GetLogger("CheckCard_BHYT");
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020C8 File Offset: 0x000002C8
		public KQNhanLichSuKCBBS CheckCard366(ApiTheBHYT objApiTheBhyt)
		{
			return this._lichSuKcbClient.KiemTraTheBh_366(objApiTheBhyt);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020E8 File Offset: 0x000002E8
		public KQNhanLichSuKCBBS CheckCard595(ApiTheBHYT objApiTheBhyt)
		{
			return this._lichSuKcbClient.KiemTraTheBh_366(objApiTheBhyt);
		}

		// Token: 0x04000001 RID: 1
		private LichSuKCBClient _lichSuKcbClient;

		// Token: 0x04000002 RID: 2
		private readonly Logger log;
	}
}
