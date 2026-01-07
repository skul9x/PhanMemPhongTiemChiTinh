using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.InvoiceTranfer
{
	// Token: 0x0200000F RID: 15
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "InvoiceInfo", Namespace = "http://schemas.datacontract.org/2004/07/VMS.Viettel.Invoice")]
	[DebuggerStepThrough]
	[Serializable]
	public class InvoiceInfo : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00003DEC File Offset: 0x00001FEC
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00003E04 File Offset: 0x00002004
		[Browsable(false)]
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00003E10 File Offset: 0x00002010
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00003E28 File Offset: 0x00002028
		[DataMember]
		public string additionalReferenceDate
		{
			get
			{
				return this.additionalReferenceDateField;
			}
			set
			{
				if (!object.ReferenceEquals(this.additionalReferenceDateField, value))
				{
					this.additionalReferenceDateField = value;
					this.RaisePropertyChanged("additionalReferenceDate");
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00003E5C File Offset: 0x0000205C
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00003E74 File Offset: 0x00002074
		[DataMember]
		public string additionalReferenceDesc
		{
			get
			{
				return this.additionalReferenceDescField;
			}
			set
			{
				if (!object.ReferenceEquals(this.additionalReferenceDescField, value))
				{
					this.additionalReferenceDescField = value;
					this.RaisePropertyChanged("additionalReferenceDesc");
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00003EA8 File Offset: 0x000020A8
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00003EC0 File Offset: 0x000020C0
		[DataMember]
		public string adjustmentInvoiceType
		{
			get
			{
				return this.adjustmentInvoiceTypeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.adjustmentInvoiceTypeField, value))
				{
					this.adjustmentInvoiceTypeField = value;
					this.RaisePropertyChanged("adjustmentInvoiceType");
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00003EF4 File Offset: 0x000020F4
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00003F0C File Offset: 0x0000210C
		[DataMember]
		public string adjustmentType
		{
			get
			{
				return this.adjustmentTypeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.adjustmentTypeField, value))
				{
					this.adjustmentTypeField = value;
					this.RaisePropertyChanged("adjustmentType");
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00003F40 File Offset: 0x00002140
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00003F58 File Offset: 0x00002158
		[DataMember]
		public string buyerIdNo
		{
			get
			{
				return this.buyerIdNoField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerIdNoField, value))
				{
					this.buyerIdNoField = value;
					this.RaisePropertyChanged("buyerIdNo");
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00003F8C File Offset: 0x0000218C
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00003FA4 File Offset: 0x000021A4
		[DataMember]
		public string buyerIdType
		{
			get
			{
				return this.buyerIdTypeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerIdTypeField, value))
				{
					this.buyerIdTypeField = value;
					this.RaisePropertyChanged("buyerIdType");
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00003FD8 File Offset: 0x000021D8
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00003FF0 File Offset: 0x000021F0
		[DataMember]
		public string currencyCode
		{
			get
			{
				return this.currencyCodeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.currencyCodeField, value))
				{
					this.currencyCodeField = value;
					this.RaisePropertyChanged("currencyCode");
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00004024 File Offset: 0x00002224
		// (set) Token: 0x060000DA RID: 218 RVA: 0x0000403C File Offset: 0x0000223C
		[DataMember]
		public string cusGetInvoiceRight
		{
			get
			{
				return this.cusGetInvoiceRightField;
			}
			set
			{
				if (!object.ReferenceEquals(this.cusGetInvoiceRightField, value))
				{
					this.cusGetInvoiceRightField = value;
					this.RaisePropertyChanged("cusGetInvoiceRight");
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004070 File Offset: 0x00002270
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00004088 File Offset: 0x00002288
		[DataMember]
		public string invoiceIssuedDate
		{
			get
			{
				return this.invoiceIssuedDateField;
			}
			set
			{
				if (!object.ReferenceEquals(this.invoiceIssuedDateField, value))
				{
					this.invoiceIssuedDateField = value;
					this.RaisePropertyChanged("invoiceIssuedDate");
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000040BC File Offset: 0x000022BC
		// (set) Token: 0x060000DE RID: 222 RVA: 0x000040D4 File Offset: 0x000022D4
		[DataMember]
		public string invoiceNote
		{
			get
			{
				return this.invoiceNoteField;
			}
			set
			{
				if (!object.ReferenceEquals(this.invoiceNoteField, value))
				{
					this.invoiceNoteField = value;
					this.RaisePropertyChanged("invoiceNote");
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00004108 File Offset: 0x00002308
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00004120 File Offset: 0x00002320
		[DataMember]
		public string invoiceSeries
		{
			get
			{
				return this.invoiceSeriesField;
			}
			set
			{
				if (!object.ReferenceEquals(this.invoiceSeriesField, value))
				{
					this.invoiceSeriesField = value;
					this.RaisePropertyChanged("invoiceSeries");
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00004154 File Offset: 0x00002354
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000416C File Offset: 0x0000236C
		[DataMember]
		public string invoiceType
		{
			get
			{
				return this.invoiceTypeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.invoiceTypeField, value))
				{
					this.invoiceTypeField = value;
					this.RaisePropertyChanged("invoiceType");
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000041A0 File Offset: 0x000023A0
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000041B8 File Offset: 0x000023B8
		[DataMember]
		public string originalInvoiceId
		{
			get
			{
				return this.originalInvoiceIdField;
			}
			set
			{
				if (!object.ReferenceEquals(this.originalInvoiceIdField, value))
				{
					this.originalInvoiceIdField = value;
					this.RaisePropertyChanged("originalInvoiceId");
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000041EC File Offset: 0x000023EC
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00004204 File Offset: 0x00002404
		[DataMember]
		public string originalInvoiceIssueDate
		{
			get
			{
				return this.originalInvoiceIssueDateField;
			}
			set
			{
				if (!object.ReferenceEquals(this.originalInvoiceIssueDateField, value))
				{
					this.originalInvoiceIssueDateField = value;
					this.RaisePropertyChanged("originalInvoiceIssueDate");
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00004238 File Offset: 0x00002438
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00004250 File Offset: 0x00002450
		[DataMember]
		public string paymentStatus
		{
			get
			{
				return this.paymentStatusField;
			}
			set
			{
				if (!object.ReferenceEquals(this.paymentStatusField, value))
				{
					this.paymentStatusField = value;
					this.RaisePropertyChanged("paymentStatus");
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00004284 File Offset: 0x00002484
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000429C File Offset: 0x0000249C
		[DataMember]
		public string paymentType
		{
			get
			{
				return this.paymentTypeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.paymentTypeField, value))
				{
					this.paymentTypeField = value;
					this.RaisePropertyChanged("paymentType");
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000042D0 File Offset: 0x000024D0
		// (set) Token: 0x060000EC RID: 236 RVA: 0x000042E8 File Offset: 0x000024E8
		[DataMember]
		public string paymentTypeName
		{
			get
			{
				return this.paymentTypeNameField;
			}
			set
			{
				if (!object.ReferenceEquals(this.paymentTypeNameField, value))
				{
					this.paymentTypeNameField = value;
					this.RaisePropertyChanged("paymentTypeName");
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000431C File Offset: 0x0000251C
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00004334 File Offset: 0x00002534
		[DataMember]
		public string templateCode
		{
			get
			{
				return this.templateCodeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.templateCodeField, value))
				{
					this.templateCodeField = value;
					this.RaisePropertyChanged("templateCode");
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00004368 File Offset: 0x00002568
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00004380 File Offset: 0x00002580
		[DataMember]
		public string uuId
		{
			get
			{
				return this.uuIdField;
			}
			set
			{
				if (!object.ReferenceEquals(this.uuIdField, value))
				{
					this.uuIdField = value;
					this.RaisePropertyChanged("uuId");
				}
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060000F1 RID: 241 RVA: 0x000043B4 File Offset: 0x000025B4
		// (remove) Token: 0x060000F2 RID: 242 RVA: 0x000043F0 File Offset: 0x000025F0
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x060000F3 RID: 243 RVA: 0x0000442C File Offset: 0x0000262C
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x0400005C RID: 92
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400005D RID: 93
		[OptionalField]
		private string additionalReferenceDateField;

		// Token: 0x0400005E RID: 94
		[OptionalField]
		private string additionalReferenceDescField;

		// Token: 0x0400005F RID: 95
		[OptionalField]
		private string adjustmentInvoiceTypeField;

		// Token: 0x04000060 RID: 96
		[OptionalField]
		private string adjustmentTypeField;

		// Token: 0x04000061 RID: 97
		[OptionalField]
		private string buyerIdNoField;

		// Token: 0x04000062 RID: 98
		[OptionalField]
		private string buyerIdTypeField;

		// Token: 0x04000063 RID: 99
		[OptionalField]
		private string currencyCodeField;

		// Token: 0x04000064 RID: 100
		[OptionalField]
		private string cusGetInvoiceRightField;

		// Token: 0x04000065 RID: 101
		[OptionalField]
		private string invoiceIssuedDateField;

		// Token: 0x04000066 RID: 102
		[OptionalField]
		private string invoiceNoteField;

		// Token: 0x04000067 RID: 103
		[OptionalField]
		private string invoiceSeriesField;

		// Token: 0x04000068 RID: 104
		[OptionalField]
		private string invoiceTypeField;

		// Token: 0x04000069 RID: 105
		[OptionalField]
		private string originalInvoiceIdField;

		// Token: 0x0400006A RID: 106
		[OptionalField]
		private string originalInvoiceIssueDateField;

		// Token: 0x0400006B RID: 107
		[OptionalField]
		private string paymentStatusField;

		// Token: 0x0400006C RID: 108
		[OptionalField]
		private string paymentTypeField;

		// Token: 0x0400006D RID: 109
		[OptionalField]
		private string paymentTypeNameField;

		// Token: 0x0400006E RID: 110
		[OptionalField]
		private string templateCodeField;

		// Token: 0x0400006F RID: 111
		[OptionalField]
		private string uuIdField;
	}
}
