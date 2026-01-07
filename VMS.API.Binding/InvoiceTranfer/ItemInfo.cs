using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.InvoiceTranfer
{
	// Token: 0x02000012 RID: 18
	[DataContract(Name = "ItemInfo", Namespace = "http://schemas.datacontract.org/2004/07/VMS.Viettel.Invoice")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class ItemInfo : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00004BB0 File Offset: 0x00002DB0
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00004BC8 File Offset: 0x00002DC8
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00004BD4 File Offset: 0x00002DD4
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00004BEC File Offset: 0x00002DEC
		[DataMember]
		public string adjustmentTaxAmount
		{
			get
			{
				return this.adjustmentTaxAmountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.adjustmentTaxAmountField, value))
				{
					this.adjustmentTaxAmountField = value;
					this.RaisePropertyChanged("adjustmentTaxAmount");
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00004C20 File Offset: 0x00002E20
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00004C38 File Offset: 0x00002E38
		[DataMember]
		public string discount
		{
			get
			{
				return this.discountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.discountField, value))
				{
					this.discountField = value;
					this.RaisePropertyChanged("discount");
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00004C6C File Offset: 0x00002E6C
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00004C84 File Offset: 0x00002E84
		[DataMember]
		public string isIncreaseItem
		{
			get
			{
				return this.isIncreaseItemField;
			}
			set
			{
				if (!object.ReferenceEquals(this.isIncreaseItemField, value))
				{
					this.isIncreaseItemField = value;
					this.RaisePropertyChanged("isIncreaseItem");
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00004CB8 File Offset: 0x00002EB8
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00004CD0 File Offset: 0x00002ED0
		[DataMember]
		public string itemCode
		{
			get
			{
				return this.itemCodeField;
			}
			set
			{
				if (!object.ReferenceEquals(this.itemCodeField, value))
				{
					this.itemCodeField = value;
					this.RaisePropertyChanged("itemCode");
				}
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00004D04 File Offset: 0x00002F04
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00004D1C File Offset: 0x00002F1C
		[DataMember]
		public string itemDiscount
		{
			get
			{
				return this.itemDiscountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.itemDiscountField, value))
				{
					this.itemDiscountField = value;
					this.RaisePropertyChanged("itemDiscount");
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00004D50 File Offset: 0x00002F50
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00004D68 File Offset: 0x00002F68
		[DataMember]
		public string itemName
		{
			get
			{
				return this.itemNameField;
			}
			set
			{
				if (!object.ReferenceEquals(this.itemNameField, value))
				{
					this.itemNameField = value;
					this.RaisePropertyChanged("itemName");
				}
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00004D9C File Offset: 0x00002F9C
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00004DB4 File Offset: 0x00002FB4
		[DataMember]
		public string itemTotalAmountWithoutTax
		{
			get
			{
				return this.itemTotalAmountWithoutTaxField;
			}
			set
			{
				if (!object.ReferenceEquals(this.itemTotalAmountWithoutTaxField, value))
				{
					this.itemTotalAmountWithoutTaxField = value;
					this.RaisePropertyChanged("itemTotalAmountWithoutTax");
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00004DE8 File Offset: 0x00002FE8
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00004E00 File Offset: 0x00003000
		[DataMember]
		public string lineNumber
		{
			get
			{
				return this.lineNumberField;
			}
			set
			{
				if (!object.ReferenceEquals(this.lineNumberField, value))
				{
					this.lineNumberField = value;
					this.RaisePropertyChanged("lineNumber");
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00004E34 File Offset: 0x00003034
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00004E4C File Offset: 0x0000304C
		[DataMember]
		public string quantity
		{
			get
			{
				return this.quantityField;
			}
			set
			{
				if (!object.ReferenceEquals(this.quantityField, value))
				{
					this.quantityField = value;
					this.RaisePropertyChanged("quantity");
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00004E80 File Offset: 0x00003080
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00004E98 File Offset: 0x00003098
		[DataMember]
		public string taxAmount
		{
			get
			{
				return this.taxAmountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.taxAmountField, value))
				{
					this.taxAmountField = value;
					this.RaisePropertyChanged("taxAmount");
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00004ECC File Offset: 0x000030CC
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00004EE4 File Offset: 0x000030E4
		[DataMember]
		public string taxPercentage
		{
			get
			{
				return this.taxPercentageField;
			}
			set
			{
				if (!object.ReferenceEquals(this.taxPercentageField, value))
				{
					this.taxPercentageField = value;
					this.RaisePropertyChanged("taxPercentage");
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00004F18 File Offset: 0x00003118
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00004F30 File Offset: 0x00003130
		[DataMember]
		public string unitName
		{
			get
			{
				return this.unitNameField;
			}
			set
			{
				if (!object.ReferenceEquals(this.unitNameField, value))
				{
					this.unitNameField = value;
					this.RaisePropertyChanged("unitName");
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00004F64 File Offset: 0x00003164
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00004F7C File Offset: 0x0000317C
		[DataMember]
		public string unitPrice
		{
			get
			{
				return this.unitPriceField;
			}
			set
			{
				if (!object.ReferenceEquals(this.unitPriceField, value))
				{
					this.unitPriceField = value;
					this.RaisePropertyChanged("unitPrice");
				}
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000143 RID: 323 RVA: 0x00004FB0 File Offset: 0x000031B0
		// (remove) Token: 0x06000144 RID: 324 RVA: 0x00004FEC File Offset: 0x000031EC
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06000145 RID: 325 RVA: 0x00005028 File Offset: 0x00003228
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000088 RID: 136
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000089 RID: 137
		[OptionalField]
		private string adjustmentTaxAmountField;

		// Token: 0x0400008A RID: 138
		[OptionalField]
		private string discountField;

		// Token: 0x0400008B RID: 139
		[OptionalField]
		private string isIncreaseItemField;

		// Token: 0x0400008C RID: 140
		[OptionalField]
		private string itemCodeField;

		// Token: 0x0400008D RID: 141
		[OptionalField]
		private string itemDiscountField;

		// Token: 0x0400008E RID: 142
		[OptionalField]
		private string itemNameField;

		// Token: 0x0400008F RID: 143
		[OptionalField]
		private string itemTotalAmountWithoutTaxField;

		// Token: 0x04000090 RID: 144
		[OptionalField]
		private string lineNumberField;

		// Token: 0x04000091 RID: 145
		[OptionalField]
		private string quantityField;

		// Token: 0x04000092 RID: 146
		[OptionalField]
		private string taxAmountField;

		// Token: 0x04000093 RID: 147
		[OptionalField]
		private string taxPercentageField;

		// Token: 0x04000094 RID: 148
		[OptionalField]
		private string unitNameField;

		// Token: 0x04000095 RID: 149
		[OptionalField]
		private string unitPriceField;
	}
}
