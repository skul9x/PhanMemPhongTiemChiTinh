using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.Pharmacy
{
	// Token: 0x02000019 RID: 25
	[DataContract(Name = "chi_tiet", Namespace = "http://schemas.datacontract.org/2004/07/VMS.Viettel.Pharmacy.Model")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[Serializable]
	public class chi_tiet : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00005728 File Offset: 0x00003928
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00005740 File Offset: 0x00003940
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000574C File Offset: 0x0000394C
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00005764 File Offset: 0x00003964
		[DataMember]
		public decimal don_gia
		{
			get
			{
				return this.don_giaField;
			}
			set
			{
				if (!this.don_giaField.Equals(value))
				{
					this.don_giaField = value;
					this.RaisePropertyChanged("don_gia");
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00005798 File Offset: 0x00003998
		// (set) Token: 0x0600017F RID: 383 RVA: 0x000057B0 File Offset: 0x000039B0
		[DataMember]
		public string don_vi_tinh
		{
			get
			{
				return this.don_vi_tinhField;
			}
			set
			{
				if (!object.ReferenceEquals(this.don_vi_tinhField, value))
				{
					this.don_vi_tinhField = value;
					this.RaisePropertyChanged("don_vi_tinh");
				}
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000180 RID: 384 RVA: 0x000057E4 File Offset: 0x000039E4
		// (set) Token: 0x06000181 RID: 385 RVA: 0x000057FC File Offset: 0x000039FC
		[DataMember]
		public string han_dung
		{
			get
			{
				return this.han_dungField;
			}
			set
			{
				if (!object.ReferenceEquals(this.han_dungField, value))
				{
					this.han_dungField = value;
					this.RaisePropertyChanged("han_dung");
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00005830 File Offset: 0x00003A30
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00005848 File Offset: 0x00003A48
		[DataMember]
		public string ma_thuoc
		{
			get
			{
				return this.ma_thuocField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ma_thuocField, value))
				{
					this.ma_thuocField = value;
					this.RaisePropertyChanged("ma_thuoc");
				}
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000587C File Offset: 0x00003A7C
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00005894 File Offset: 0x00003A94
		[DataMember]
		public string ngay_san_xuat
		{
			get
			{
				return this.ngay_san_xuatField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ngay_san_xuatField, value))
				{
					this.ngay_san_xuatField = value;
					this.RaisePropertyChanged("ngay_san_xuat");
				}
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000058C8 File Offset: 0x00003AC8
		// (set) Token: 0x06000187 RID: 391 RVA: 0x000058E0 File Offset: 0x00003AE0
		[DataMember]
		public string so_dklh
		{
			get
			{
				return this.so_dklhField;
			}
			set
			{
				if (!object.ReferenceEquals(this.so_dklhField, value))
				{
					this.so_dklhField = value;
					this.RaisePropertyChanged("so_dklh");
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00005914 File Offset: 0x00003B14
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0000592C File Offset: 0x00003B2C
		[DataMember]
		public string so_lo
		{
			get
			{
				return this.so_loField;
			}
			set
			{
				if (!object.ReferenceEquals(this.so_loField, value))
				{
					this.so_loField = value;
					this.RaisePropertyChanged("so_lo");
				}
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00005960 File Offset: 0x00003B60
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00005978 File Offset: 0x00003B78
		[DataMember]
		public decimal so_luong
		{
			get
			{
				return this.so_luongField;
			}
			set
			{
				if (!this.so_luongField.Equals(value))
				{
					this.so_luongField = value;
					this.RaisePropertyChanged("so_luong");
				}
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600018C RID: 396 RVA: 0x000059AC File Offset: 0x00003BAC
		// (set) Token: 0x0600018D RID: 397 RVA: 0x000059C4 File Offset: 0x00003BC4
		[DataMember]
		public string ten_thuoc
		{
			get
			{
				return this.ten_thuocField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ten_thuocField, value))
				{
					this.ten_thuocField = value;
					this.RaisePropertyChanged("ten_thuoc");
				}
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600018E RID: 398 RVA: 0x000059F8 File Offset: 0x00003BF8
		// (remove) Token: 0x0600018F RID: 399 RVA: 0x00005A34 File Offset: 0x00003C34
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06000190 RID: 400 RVA: 0x00005A70 File Offset: 0x00003C70
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x040000B0 RID: 176
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x040000B1 RID: 177
		[OptionalField]
		private decimal don_giaField;

		// Token: 0x040000B2 RID: 178
		[OptionalField]
		private string don_vi_tinhField;

		// Token: 0x040000B3 RID: 179
		[OptionalField]
		private string han_dungField;

		// Token: 0x040000B4 RID: 180
		[OptionalField]
		private string ma_thuocField;

		// Token: 0x040000B5 RID: 181
		[OptionalField]
		private string ngay_san_xuatField;

		// Token: 0x040000B6 RID: 182
		[OptionalField]
		private string so_dklhField;

		// Token: 0x040000B7 RID: 183
		[OptionalField]
		private string so_loField;

		// Token: 0x040000B8 RID: 184
		[OptionalField]
		private decimal so_luongField;

		// Token: 0x040000B9 RID: 185
		[OptionalField]
		private string ten_thuocField;
	}
}
