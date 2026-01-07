using System;
using System.CodeDom.Compiler;
using System.ServiceModel;

namespace VMS.API.Binding.InvoiceTranfer
{
	// Token: 0x02000014 RID: 20
	[ServiceContract(ConfigurationName = "InvoiceTranfer.IInvoiceTranfer")]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	public interface IInvoiceTranfer
	{
		// Token: 0x0600015D RID: 349
		[OperationContract(Action = "http://tempuri.org/IInvoiceTranfer/CreateInvoice", ReplyAction = "http://tempuri.org/IInvoiceTranfer/CreateInvoiceResponse")]
		bool CreateInvoice(InvoiceInfo objInvoiceInfo, BuyerInfo objBuyer, SellerInfo objSeller, ItemInfo[] lstItem, SummarizeInfo objSummary);
	}
}
