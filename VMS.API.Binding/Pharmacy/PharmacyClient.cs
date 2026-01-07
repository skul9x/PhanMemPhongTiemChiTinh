using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace VMS.API.Binding.Pharmacy
{
	// Token: 0x0200001C RID: 28
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	public class PharmacyClient : ClientBase<IPharmacy>, IPharmacy
	{
		// Token: 0x06000193 RID: 403 RVA: 0x00005AA5 File Offset: 0x00003CA5
		public PharmacyClient()
		{
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00005AB0 File Offset: 0x00003CB0
		public PharmacyClient(string endpointConfigurationName) : base(endpointConfigurationName)
		{
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00005ABC File Offset: 0x00003CBC
		public PharmacyClient(string endpointConfigurationName, string remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00005AC9 File Offset: 0x00003CC9
		public PharmacyClient(string endpointConfigurationName, EndpointAddress remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00005AD6 File Offset: 0x00003CD6
		public PharmacyClient(Binding binding, EndpointAddress remoteAddress) : base(binding, remoteAddress)
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00005AE4 File Offset: 0x00003CE4
		public string lienthong_phieunhap(string webApiLink, RequestMethod method, phieu_nhap objPhieuNhap)
		{
			return base.Channel.lienthong_phieunhap(webApiLink, method, objPhieuNhap);
		}
	}
}
