using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.Pharmacy
{
	// Token: 0x02000018 RID: 24
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "phieu_nhap", Namespace = "http://schemas.datacontract.org/2004/07/VMS.Viettel.Pharmacy.Model")]
	[Serializable]
	public class phieu_nhap : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000053F4 File Offset: 0x000035F4
		// (set) Token: 0x06000165 RID: 357 RVA: 0x0000540C File Offset: 0x0000360C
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

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00005418 File Offset: 0x00003618
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00005430 File Offset: 0x00003630
		[DataMember]
		public chi_tiet[] ObjChiTiet
		{
			get
			{
				return this.ObjChiTietField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ObjChiTietField, value))
				{
					this.ObjChiTietField = value;
					this.RaisePropertyChanged("ObjChiTiet");
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00005464 File Offset: 0x00003664
		// (set) Token: 0x06000169 RID: 361 RVA: 0x0000547C File Offset: 0x0000367C
		[DataMember]
		public string ghi_chu
		{
			get
			{
				return this.ghi_chuField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ghi_chuField, value))
				{
					this.ghi_chuField = value;
					this.RaisePropertyChanged("ghi_chu");
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000054B0 File Offset: 0x000036B0
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000054C8 File Offset: 0x000036C8
		[DataMember]
		public int loai_phieu_nhap
		{
			get
			{
				return this.loai_phieu_nhapField;
			}
			set
			{
				if (!this.loai_phieu_nhapField.Equals(value))
				{
					this.loai_phieu_nhapField = value;
					this.RaisePropertyChanged("loai_phieu_nhap");
				}
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000054FC File Offset: 0x000036FC
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00005514 File Offset: 0x00003714
		[DataMember]
		public string ma_co_so
		{
			get
			{
				return this.ma_co_soField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ma_co_soField, value))
				{
					this.ma_co_soField = value;
					this.RaisePropertyChanged("ma_co_so");
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00005548 File Offset: 0x00003748
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00005560 File Offset: 0x00003760
		[DataMember]
		public string ma_phieu
		{
			get
			{
				return this.ma_phieuField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ma_phieuField, value))
				{
					this.ma_phieuField = value;
					this.RaisePropertyChanged("ma_phieu");
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00005594 File Offset: 0x00003794
		// (set) Token: 0x06000171 RID: 369 RVA: 0x000055AC File Offset: 0x000037AC
		[DataMember]
		public string mess
		{
			get
			{
				return this.messField;
			}
			set
			{
				if (!object.ReferenceEquals(this.messField, value))
				{
					this.messField = value;
					this.RaisePropertyChanged("mess");
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000172 RID: 370 RVA: 0x000055E0 File Offset: 0x000037E0
		// (set) Token: 0x06000173 RID: 371 RVA: 0x000055F8 File Offset: 0x000037F8
		[DataMember]
		public string ngay_nhap
		{
			get
			{
				return this.ngay_nhapField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ngay_nhapField, value))
				{
					this.ngay_nhapField = value;
					this.RaisePropertyChanged("ngay_nhap");
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000562C File Offset: 0x0000382C
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00005644 File Offset: 0x00003844
		[DataMember]
		public string ten_co_so_cung_cap
		{
			get
			{
				return this.ten_co_so_cung_capField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ten_co_so_cung_capField, value))
				{
					this.ten_co_so_cung_capField = value;
					this.RaisePropertyChanged("ten_co_so_cung_cap");
				}
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000176 RID: 374 RVA: 0x00005678 File Offset: 0x00003878
		// (remove) Token: 0x06000177 RID: 375 RVA: 0x000056B4 File Offset: 0x000038B4
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06000178 RID: 376 RVA: 0x000056F0 File Offset: 0x000038F0
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x040000A6 RID: 166
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x040000A7 RID: 167
		[OptionalField]
		private chi_tiet[] ObjChiTietField;

		// Token: 0x040000A8 RID: 168
		[OptionalField]
		private string ghi_chuField;

		// Token: 0x040000A9 RID: 169
		[OptionalField]
		private int loai_phieu_nhapField;

		// Token: 0x040000AA RID: 170
		[OptionalField]
		private string ma_co_soField;

		// Token: 0x040000AB RID: 171
		[OptionalField]
		private string ma_phieuField;

		// Token: 0x040000AC RID: 172
		[OptionalField]
		private string messField;

		// Token: 0x040000AD RID: 173
		[OptionalField]
		private string ngay_nhapField;

		// Token: 0x040000AE RID: 174
		[OptionalField]
		private string ten_co_so_cung_capField;
	}
}
