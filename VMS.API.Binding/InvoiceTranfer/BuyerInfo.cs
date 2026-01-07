using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.InvoiceTranfer
{
	// Token: 0x02000010 RID: 16
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "BuyerInfo", Namespace = "http://schemas.datacontract.org/2004/07/VMS.Viettel.Invoice")]
	[Serializable]
	public class BuyerInfo : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00004464 File Offset: 0x00002664
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000447C File Offset: 0x0000267C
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00004488 File Offset: 0x00002688
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000044A0 File Offset: 0x000026A0
		[DataMember]
		public string buyerAddressLine
		{
			get
			{
				return this.buyerAddressLineField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerAddressLineField, value))
				{
					this.buyerAddressLineField = value;
					this.RaisePropertyChanged("buyerAddressLine");
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000044D4 File Offset: 0x000026D4
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000044EC File Offset: 0x000026EC
		[DataMember]
		public string buyerBankAccount
		{
			get
			{
				return this.buyerBankAccountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerBankAccountField, value))
				{
					this.buyerBankAccountField = value;
					this.RaisePropertyChanged("buyerBankAccount");
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00004520 File Offset: 0x00002720
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00004538 File Offset: 0x00002738
		[DataMember]
		public string buyerBankName
		{
			get
			{
				return this.buyerBankNameField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerBankNameField, value))
				{
					this.buyerBankNameField = value;
					this.RaisePropertyChanged("buyerBankName");
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000456C File Offset: 0x0000276C
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00004584 File Offset: 0x00002784
		[DataMember]
		public string buyerEmail
		{
			get
			{
				return this.buyerEmailField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerEmailField, value))
				{
					this.buyerEmailField = value;
					this.RaisePropertyChanged("buyerEmail");
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000045B8 File Offset: 0x000027B8
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000045D0 File Offset: 0x000027D0
		[DataMember]
		public string buyerFaxNumber
		{
			get
			{
				return this.buyerFaxNumberField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerFaxNumberField, value))
				{
					this.buyerFaxNumberField = value;
					this.RaisePropertyChanged("buyerFaxNumber");
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00004604 File Offset: 0x00002804
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0000461C File Offset: 0x0000281C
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00004650 File Offset: 0x00002850
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00004668 File Offset: 0x00002868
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000469C File Offset: 0x0000289C
		// (set) Token: 0x06000106 RID: 262 RVA: 0x000046B4 File Offset: 0x000028B4
		[DataMember]
		public string buyerLegalName
		{
			get
			{
				return this.buyerLegalNameField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerLegalNameField, value))
				{
					this.buyerLegalNameField = value;
					this.RaisePropertyChanged("buyerLegalName");
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000046E8 File Offset: 0x000028E8
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00004700 File Offset: 0x00002900
		[DataMember]
		public string buyerName
		{
			get
			{
				return this.buyerNameField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerNameField, value))
				{
					this.buyerNameField = value;
					this.RaisePropertyChanged("buyerName");
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00004734 File Offset: 0x00002934
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000474C File Offset: 0x0000294C
		[DataMember]
		public string buyerPhoneNumber
		{
			get
			{
				return this.buyerPhoneNumberField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerPhoneNumberField, value))
				{
					this.buyerPhoneNumberField = value;
					this.RaisePropertyChanged("buyerPhoneNumber");
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00004780 File Offset: 0x00002980
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00004798 File Offset: 0x00002998
		[DataMember]
		public string buyerTaxCode
		{
			get
			{
				return this.buyerTaxCodeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.buyerTaxCodeField, value))
				{
					this.buyerTaxCodeField = value;
					this.RaisePropertyChanged("buyerTaxCode");
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000047CC File Offset: 0x000029CC
		// (set) Token: 0x0600010E RID: 270 RVA: 0x000047E4 File Offset: 0x000029E4
		[DataMember]
		public string ten_nhanvien
		{
			get
			{
				return this.ten_nhanvienField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ten_nhanvienField, value))
				{
					this.ten_nhanvienField = value;
					this.RaisePropertyChanged("ten_nhanvien");
				}
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600010F RID: 271 RVA: 0x00004818 File Offset: 0x00002A18
		// (remove) Token: 0x06000110 RID: 272 RVA: 0x00004854 File Offset: 0x00002A54
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06000111 RID: 273 RVA: 0x00004890 File Offset: 0x00002A90
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000071 RID: 113
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000072 RID: 114
		[OptionalField]
		private string buyerAddressLineField;

		// Token: 0x04000073 RID: 115
		[OptionalField]
		private string buyerBankAccountField;

		// Token: 0x04000074 RID: 116
		[OptionalField]
		private string buyerBankNameField;

		// Token: 0x04000075 RID: 117
		[OptionalField]
		private string buyerEmailField;

		// Token: 0x04000076 RID: 118
		[OptionalField]
		private string buyerFaxNumberField;

		// Token: 0x04000077 RID: 119
		[OptionalField]
		private string buyerIdNoField;

		// Token: 0x04000078 RID: 120
		[OptionalField]
		private string buyerIdTypeField;

		// Token: 0x04000079 RID: 121
		[OptionalField]
		private string buyerLegalNameField;

		// Token: 0x0400007A RID: 122
		[OptionalField]
		private string buyerNameField;

		// Token: 0x0400007B RID: 123
		[OptionalField]
		private string buyerPhoneNumberField;

		// Token: 0x0400007C RID: 124
		[OptionalField]
		private string buyerTaxCodeField;

		// Token: 0x0400007D RID: 125
		[OptionalField]
		private string ten_nhanvienField;
	}
}
