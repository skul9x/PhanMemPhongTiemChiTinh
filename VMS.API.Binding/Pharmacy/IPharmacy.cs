using System;
using System.CodeDom.Compiler;
using System.ServiceModel;

namespace VMS.API.Binding.Pharmacy
{
	// Token: 0x0200001A RID: 26
	[ServiceContract(ConfigurationName = "Pharmacy.IPharmacy")]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	public interface IPharmacy
	{
		// Token: 0x06000192 RID: 402
		[OperationContract(Action = "http://tempuri.org/IPharmacy/lienthong_phieunhap", ReplyAction = "http://tempuri.org/IPharmacy/lienthong_phieunhapResponse")]
		string lienthong_phieunhap(string webApiLink, RequestMethod method, phieu_nhap objPhieuNhap);
	}
}
