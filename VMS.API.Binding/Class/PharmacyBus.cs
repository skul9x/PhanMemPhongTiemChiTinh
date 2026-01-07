using System;
using System.ServiceModel;
using NLog;
using VMS.API.Binding.Pharmacy;
using VNS.Libs;

namespace VMS.API.Binding.Class
{
	// Token: 0x02000004 RID: 4
	public class PharmacyBus
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000021F4 File Offset: 0x000003F4
		public PharmacyBus()
		{
			BasicHttpBinding basicHttpBinding = new BasicHttpBinding(BasicHttpSecurityMode.None);
			basicHttpBinding.Name = "BasicHttpBinding_IPharmacy";
			basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
			basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
			EndpointAddress remoteAddress = new EndpointAddress(globalVariables.pharmacy_WebPath);
			this._pharmacyClient = new PharmacyClient(basicHttpBinding, remoteAddress);
			this.log = LogManager.GetLogger("Pharmacy");
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000226C File Offset: 0x0000046C
		public void lienthong_phieunhap(string webApiLink, RequestMethod method, phieu_nhap objPhieuNhap)
		{
			string text = this._pharmacyClient.lienthong_phieunhap("", RequestMethod.POST, objPhieuNhap);
		}

		// Token: 0x04000005 RID: 5
		private readonly Logger log;

		// Token: 0x04000006 RID: 6
		private PharmacyClient _pharmacyClient;
	}
}
