using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace VMS.API.Binding.InvoiceTranfer
{
	// Token: 0x02000016 RID: 22
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	public class InvoiceTranferClient : ClientBase<IInvoiceTranfer>, IInvoiceTranfer
	{
		// Token: 0x0600015E RID: 350 RVA: 0x00005391 File Offset: 0x00003591
		public InvoiceTranferClient()
		{
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000539C File Offset: 0x0000359C
		public InvoiceTranferClient(string endpointConfigurationName) : base(endpointConfigurationName)
		{
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000053A8 File Offset: 0x000035A8
		public InvoiceTranferClient(string endpointConfigurationName, string remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000053B5 File Offset: 0x000035B5
		public InvoiceTranferClient(string endpointConfigurationName, EndpointAddress remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000053C2 File Offset: 0x000035C2
		public InvoiceTranferClient(Binding binding, EndpointAddress remoteAddress) : base(binding, remoteAddress)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000053D0 File Offset: 0x000035D0
		public bool CreateInvoice(InvoiceInfo objInvoiceInfo, BuyerInfo objBuyer, SellerInfo objSeller, ItemInfo[] lstItem, SummarizeInfo objSummary)
		{
			return base.Channel.CreateInvoice(objInvoiceInfo, objBuyer, objSeller, lstItem, objSummary);
		}
	}
}
