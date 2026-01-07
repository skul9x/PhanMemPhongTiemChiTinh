using System;
using System.Collections.Generic;
using System.ServiceModel;
using NLog;
using VMS.API.Binding.InvoiceTranfer;
using VNS.Libs;

namespace VMS.API.Binding.Class
{
	// Token: 0x02000003 RID: 3
	public class InvoiceTranfer
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002108 File Offset: 0x00000308
		public InvoiceTranfer()
		{
			BasicHttpBinding basicHttpBinding = new BasicHttpBinding(BasicHttpSecurityMode.None);
			basicHttpBinding.Name = "basicHttpsBinding";
			basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
			basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
			EndpointAddress remoteAddress = new EndpointAddress(globalVariables.Invoice_WebPath);
			this.ObjInvoiceInfoClient = new InvoiceTranferClient(basicHttpBinding, remoteAddress);
			this.log = LogManager.GetLogger("InvoiceTranfer");
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002180 File Offset: 0x00000380
		public bool CreateInvoiceTranfer(InvoiceInfo objInvoiceInfo, BuyerInfo objBuyer, SellerInfo objSeller, List<ItemInfo> lstItem, SummarizeInfo objSummary)
		{
			bool flag = this.ObjInvoiceInfoClient.CreateInvoice(objInvoiceInfo, objBuyer, objSeller, lstItem.ToArray(), objSummary);
			if (flag)
			{
				this.log.Trace("Chuyen thanh cong len cong hoa don dien tu so hoa don: " + objInvoiceInfo.invoiceSeries);
			}
			else
			{
				this.log.Trace("Chuyen khong thanh cong len cong hoa don dien tu so hoa don: " + objInvoiceInfo.invoiceSeries);
			}
			return flag;
		}

		// Token: 0x04000003 RID: 3
		public InvoiceTranferClient ObjInvoiceInfoClient;

		// Token: 0x04000004 RID: 4
		private readonly Logger log;
	}
}
