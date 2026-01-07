using System;
using System.ServiceModel;
using VMS.Viettel.Pharmacy.Model;

namespace VMS.Viettel.Pharmacy
{
	// Token: 0x02000011 RID: 17
	[ServiceContract]
	public interface IPharmacy
	{
		// Token: 0x060000AE RID: 174
		[OperationContract]
		string lienthong_themmoiphieunhap(RequestMethod method, phieu_nhap objPhieuNhap);

		// Token: 0x060000AF RID: 175
		[OperationContract]
		string lienthong_capnhatphieunhap(RequestMethod method, phieu_nhap objPhieuNhap);

		// Token: 0x060000B0 RID: 176
		[OperationContract]
		string lienthong_capnhatdonthuoc(RequestMethod method, don_thuoc objdonThuoc);

		// Token: 0x060000B1 RID: 177
		[OperationContract]
		string lienthong_themmoidonthuoc(RequestMethod method, don_thuoc objdonThuoc);

		// Token: 0x060000B2 RID: 178
		[OperationContract]
		string lienthong_themmoihoadon(RequestMethod method, don_thuoc objDonThuoc);
	}
}
