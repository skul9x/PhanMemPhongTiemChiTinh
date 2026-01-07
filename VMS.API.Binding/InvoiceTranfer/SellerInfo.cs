using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.InvoiceTranfer
{
	// Token: 0x02000011 RID: 17
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SellerInfo", Namespace = "http://schemas.datacontract.org/2004/07/VMS.Viettel.Invoice")]
	[Serializable]
	public class SellerInfo : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000048C8 File Offset: 0x00002AC8
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000048E0 File Offset: 0x00002AE0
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000048EC File Offset: 0x00002AEC
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00004904 File Offset: 0x00002B04
		[DataMember]
		public string sellerAddressLine
		{
			get
			{
				return this.sellerAddressLineField;
			}
			set
			{
				if (!object.ReferenceEquals(this.sellerAddressLineField, value))
				{
					this.sellerAddressLineField = value;
					this.RaisePropertyChanged("sellerAddressLine");
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00004938 File Offset: 0x00002B38
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00004950 File Offset: 0x00002B50
		[DataMember]
		public string sellerBankAccount
		{
			get
			{
				return this.sellerBankAccountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.sellerBankAccountField, value))
				{
					this.sellerBankAccountField = value;
					this.RaisePropertyChanged("sellerBankAccount");
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00004984 File Offset: 0x00002B84
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000499C File Offset: 0x00002B9C
		[DataMember]
		public string sellerBankName
		{
			get
			{
				return this.sellerBankNameField;
			}
			set
			{
				if (!object.ReferenceEquals(this.sellerBankNameField, value))
				{
					this.sellerBankNameField = value;
					this.RaisePropertyChanged("sellerBankName");
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000049D0 File Offset: 0x00002BD0
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000049E8 File Offset: 0x00002BE8
		[DataMember]
		public string sellerEmail
		{
			get
			{
				return this.sellerEmailField;
			}
			set
			{
				if (!object.ReferenceEquals(this.sellerEmailField, value))
				{
					this.sellerEmailField = value;
					this.RaisePropertyChanged("sellerEmail");
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00004A1C File Offset: 0x00002C1C
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00004A34 File Offset: 0x00002C34
		[DataMember]
		public string sellerLegalName
		{
			get
			{
				return this.sellerLegalNameField;
			}
			set
			{
				if (!object.ReferenceEquals(this.sellerLegalNameField, value))
				{
					this.sellerLegalNameField = value;
					this.RaisePropertyChanged("sellerLegalName");
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00004A68 File Offset: 0x00002C68
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00004A80 File Offset: 0x00002C80
		[DataMember]
		public string sellerPhoneNumber
		{
			get
			{
				return this.sellerPhoneNumberField;
			}
			set
			{
				if (!object.ReferenceEquals(this.sellerPhoneNumberField, value))
				{
					this.sellerPhoneNumberField = value;
					this.RaisePropertyChanged("sellerPhoneNumber");
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00004AB4 File Offset: 0x00002CB4
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00004ACC File Offset: 0x00002CCC
		[DataMember]
		public string sellerTaxCode
		{
			get
			{
				return this.sellerTaxCodeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.sellerTaxCodeField, value))
				{
					this.sellerTaxCodeField = value;
					this.RaisePropertyChanged("sellerTaxCode");
				}
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000123 RID: 291 RVA: 0x00004B00 File Offset: 0x00002D00
		// (remove) Token: 0x06000124 RID: 292 RVA: 0x00004B3C File Offset: 0x00002D3C
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06000125 RID: 293 RVA: 0x00004B78 File Offset: 0x00002D78
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x0400007F RID: 127
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000080 RID: 128
		[OptionalField]
		private string sellerAddressLineField;

		// Token: 0x04000081 RID: 129
		[OptionalField]
		private string sellerBankAccountField;

		// Token: 0x04000082 RID: 130
		[OptionalField]
		private string sellerBankNameField;

		// Token: 0x04000083 RID: 131
		[OptionalField]
		private string sellerEmailField;

		// Token: 0x04000084 RID: 132
		[OptionalField]
		private string sellerLegalNameField;

		// Token: 0x04000085 RID: 133
		[OptionalField]
		private string sellerPhoneNumberField;

		// Token: 0x04000086 RID: 134
		[OptionalField]
		private string sellerTaxCodeField;
	}
}
