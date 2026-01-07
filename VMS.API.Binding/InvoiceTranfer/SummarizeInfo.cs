using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.InvoiceTranfer
{
	// Token: 0x02000013 RID: 19
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SummarizeInfo", Namespace = "http://schemas.datacontract.org/2004/07/VMS.Viettel.Invoice")]
	[Serializable]
	public class SummarizeInfo : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00005060 File Offset: 0x00003260
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00005078 File Offset: 0x00003278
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00005084 File Offset: 0x00003284
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000509C File Offset: 0x0000329C
		[DataMember]
		public string discountAmount
		{
			get
			{
				return this.discountAmountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.discountAmountField, value))
				{
					this.discountAmountField = value;
					this.RaisePropertyChanged("discountAmount");
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000050D0 File Offset: 0x000032D0
		// (set) Token: 0x0600014C RID: 332 RVA: 0x000050E8 File Offset: 0x000032E8
		[DataMember]
		public string settlementDiscountAmount
		{
			get
			{
				return this.settlementDiscountAmountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.settlementDiscountAmountField, value))
				{
					this.settlementDiscountAmountField = value;
					this.RaisePropertyChanged("settlementDiscountAmount");
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000511C File Offset: 0x0000331C
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00005134 File Offset: 0x00003334
		[DataMember]
		public string sumOfTotalLineAmountWithoutTax
		{
			get
			{
				return this.sumOfTotalLineAmountWithoutTaxField;
			}
			set
			{
				if (!object.ReferenceEquals(this.sumOfTotalLineAmountWithoutTaxField, value))
				{
					this.sumOfTotalLineAmountWithoutTaxField = value;
					this.RaisePropertyChanged("sumOfTotalLineAmountWithoutTax");
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00005168 File Offset: 0x00003368
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00005180 File Offset: 0x00003380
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000051B4 File Offset: 0x000033B4
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000051CC File Offset: 0x000033CC
		[DataMember]
		public string totalAmountWithTax
		{
			get
			{
				return this.totalAmountWithTaxField;
			}
			set
			{
				if (!object.ReferenceEquals(this.totalAmountWithTaxField, value))
				{
					this.totalAmountWithTaxField = value;
					this.RaisePropertyChanged("totalAmountWithTax");
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00005200 File Offset: 0x00003400
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00005218 File Offset: 0x00003418
		[DataMember]
		public string totalAmountWithTaxInWords
		{
			get
			{
				return this.totalAmountWithTaxInWordsField;
			}
			set
			{
				if (!object.ReferenceEquals(this.totalAmountWithTaxInWordsField, value))
				{
					this.totalAmountWithTaxInWordsField = value;
					this.RaisePropertyChanged("totalAmountWithTaxInWords");
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000524C File Offset: 0x0000344C
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00005264 File Offset: 0x00003464
		[DataMember]
		public string totalAmountWithoutTax
		{
			get
			{
				return this.totalAmountWithoutTaxField;
			}
			set
			{
				if (!object.ReferenceEquals(this.totalAmountWithoutTaxField, value))
				{
					this.totalAmountWithoutTaxField = value;
					this.RaisePropertyChanged("totalAmountWithoutTax");
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00005298 File Offset: 0x00003498
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000052B0 File Offset: 0x000034B0
		[DataMember]
		public string totalTaxAmount
		{
			get
			{
				return this.totalTaxAmountField;
			}
			set
			{
				if (!object.ReferenceEquals(this.totalTaxAmountField, value))
				{
					this.totalTaxAmountField = value;
					this.RaisePropertyChanged("totalTaxAmount");
				}
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000159 RID: 345 RVA: 0x000052E4 File Offset: 0x000034E4
		// (remove) Token: 0x0600015A RID: 346 RVA: 0x00005320 File Offset: 0x00003520
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600015B RID: 347 RVA: 0x0000535C File Offset: 0x0000355C
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000097 RID: 151
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000098 RID: 152
		[OptionalField]
		private string discountAmountField;

		// Token: 0x04000099 RID: 153
		[OptionalField]
		private string settlementDiscountAmountField;

		// Token: 0x0400009A RID: 154
		[OptionalField]
		private string sumOfTotalLineAmountWithoutTaxField;

		// Token: 0x0400009B RID: 155
		[OptionalField]
		private string taxPercentageField;

		// Token: 0x0400009C RID: 156
		[OptionalField]
		private string totalAmountWithTaxField;

		// Token: 0x0400009D RID: 157
		[OptionalField]
		private string totalAmountWithTaxInWordsField;

		// Token: 0x0400009E RID: 158
		[OptionalField]
		private string totalAmountWithoutTaxField;

		// Token: 0x0400009F RID: 159
		[OptionalField]
		private string totalTaxAmountField;
	}
}
