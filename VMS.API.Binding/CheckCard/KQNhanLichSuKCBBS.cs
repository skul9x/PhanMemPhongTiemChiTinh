using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x02000006 RID: 6
	[DataContract(Name = "KQNhanLichSuKCBBS", Namespace = "http://schemas.datacontract.org/2004/07/BHXH_CheckThe.Model")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[Serializable]
	public class KQNhanLichSuKCBBS : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002578 File Offset: 0x00000778
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002590 File Offset: 0x00000790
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000259C File Offset: 0x0000079C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x000025B4 File Offset: 0x000007B4
		[DataMember]
		public string cqBHXH
		{
			get
			{
				return this.cqBHXHField;
			}
			set
			{
				if (!object.ReferenceEquals(this.cqBHXHField, value))
				{
					this.cqBHXHField = value;
					this.RaisePropertyChanged("cqBHXH");
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000025E8 File Offset: 0x000007E8
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002600 File Offset: 0x00000800
		[DataMember]
		public string diaChi
		{
			get
			{
				return this.diaChiField;
			}
			set
			{
				if (!object.ReferenceEquals(this.diaChiField, value))
				{
					this.diaChiField = value;
					this.RaisePropertyChanged("diaChi");
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002634 File Offset: 0x00000834
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000264C File Offset: 0x0000084C
		[DataMember]
		public LichSuKCB2018[] dsLichSuKCB2018
		{
			get
			{
				return this.dsLichSuKCB2018Field;
			}
			set
			{
				if (!object.ReferenceEquals(this.dsLichSuKCB2018Field, value))
				{
					this.dsLichSuKCB2018Field = value;
					this.RaisePropertyChanged("dsLichSuKCB2018");
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002680 File Offset: 0x00000880
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002698 File Offset: 0x00000898
		[DataMember]
		public LichSuKT2018[] dsLichSuKT2018
		{
			get
			{
				return this.dsLichSuKT2018Field;
			}
			set
			{
				if (!object.ReferenceEquals(this.dsLichSuKT2018Field, value))
				{
					this.dsLichSuKT2018Field = value;
					this.RaisePropertyChanged("dsLichSuKT2018");
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000026CC File Offset: 0x000008CC
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000026E4 File Offset: 0x000008E4
		[DataMember]
		public string ghiChu
		{
			get
			{
				return this.ghiChuField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ghiChuField, value))
				{
					this.ghiChuField = value;
					this.RaisePropertyChanged("ghiChu");
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002730 File Offset: 0x00000930
		[DataMember]
		public string gioiTinh
		{
			get
			{
				return this.gioiTinhField;
			}
			set
			{
				if (!object.ReferenceEquals(this.gioiTinhField, value))
				{
					this.gioiTinhField = value;
					this.RaisePropertyChanged("gioiTinh");
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002764 File Offset: 0x00000964
		// (set) Token: 0x0600002B RID: 43 RVA: 0x0000277C File Offset: 0x0000097C
		[DataMember]
		public string gtTheDen
		{
			get
			{
				return this.gtTheDenField;
			}
			set
			{
				if (!object.ReferenceEquals(this.gtTheDenField, value))
				{
					this.gtTheDenField = value;
					this.RaisePropertyChanged("gtTheDen");
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000027B0 File Offset: 0x000009B0
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000027C8 File Offset: 0x000009C8
		[DataMember]
		public string gtTheDenMoi
		{
			get
			{
				return this.gtTheDenMoiField;
			}
			set
			{
				if (!object.ReferenceEquals(this.gtTheDenMoiField, value))
				{
					this.gtTheDenMoiField = value;
					this.RaisePropertyChanged("gtTheDenMoi");
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000027FC File Offset: 0x000009FC
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002814 File Offset: 0x00000A14
		[DataMember]
		public string gtTheTu
		{
			get
			{
				return this.gtTheTuField;
			}
			set
			{
				if (!object.ReferenceEquals(this.gtTheTuField, value))
				{
					this.gtTheTuField = value;
					this.RaisePropertyChanged("gtTheTu");
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002848 File Offset: 0x00000A48
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002860 File Offset: 0x00000A60
		[DataMember]
		public string gtTheTuMoi
		{
			get
			{
				return this.gtTheTuMoiField;
			}
			set
			{
				if (!object.ReferenceEquals(this.gtTheTuMoiField, value))
				{
					this.gtTheTuMoiField = value;
					this.RaisePropertyChanged("gtTheTuMoi");
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002894 File Offset: 0x00000A94
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000028AC File Offset: 0x00000AAC
		[DataMember]
		public string hoTen
		{
			get
			{
				return this.hoTenField;
			}
			set
			{
				if (!object.ReferenceEquals(this.hoTenField, value))
				{
					this.hoTenField = value;
					this.RaisePropertyChanged("hoTen");
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000028E0 File Offset: 0x00000AE0
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000028F8 File Offset: 0x00000AF8
		[DataMember]
		public string maDKBD
		{
			get
			{
				return this.maDKBDField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maDKBDField, value))
				{
					this.maDKBDField = value;
					this.RaisePropertyChanged("maDKBD");
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000292C File Offset: 0x00000B2C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002944 File Offset: 0x00000B44
		[DataMember]
		public string maKV
		{
			get
			{
				return this.maKVField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maKVField, value))
				{
					this.maKVField = value;
					this.RaisePropertyChanged("maKV");
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002978 File Offset: 0x00000B78
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002990 File Offset: 0x00000B90
		[DataMember]
		public string maKetQua
		{
			get
			{
				return this.maKetQuaField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maKetQuaField, value))
				{
					this.maKetQuaField = value;
					this.RaisePropertyChanged("maKetQua");
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000029C4 File Offset: 0x00000BC4
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000029DC File Offset: 0x00000BDC
		[DataMember]
		public string maSoBHXH
		{
			get
			{
				return this.maSoBHXHField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maSoBHXHField, value))
				{
					this.maSoBHXHField = value;
					this.RaisePropertyChanged("maSoBHXH");
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002A10 File Offset: 0x00000C10
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002A28 File Offset: 0x00000C28
		[DataMember]
		public string maThe
		{
			get
			{
				return this.maTheField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maTheField, value))
				{
					this.maTheField = value;
					this.RaisePropertyChanged("maThe");
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002A5C File Offset: 0x00000C5C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002A74 File Offset: 0x00000C74
		[DataMember]
		public string maTheCu
		{
			get
			{
				return this.maTheCuField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maTheCuField, value))
				{
					this.maTheCuField = value;
					this.RaisePropertyChanged("maTheCu");
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002AA8 File Offset: 0x00000CA8
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[DataMember]
		public string maTheMoi
		{
			get
			{
				return this.maTheMoiField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maTheMoiField, value))
				{
					this.maTheMoiField = value;
					this.RaisePropertyChanged("maTheMoi");
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002AF4 File Offset: 0x00000CF4
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002B0C File Offset: 0x00000D0C
		[DataMember]
		public string maloi
		{
			get
			{
				return this.maloiField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maloiField, value))
				{
					this.maloiField = value;
					this.RaisePropertyChanged("maloi");
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002B40 File Offset: 0x00000D40
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002B58 File Offset: 0x00000D58
		[DataMember]
		public string ngayDu5Nam
		{
			get
			{
				return this.ngayDu5NamField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ngayDu5NamField, value))
				{
					this.ngayDu5NamField = value;
					this.RaisePropertyChanged("ngayDu5Nam");
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002B8C File Offset: 0x00000D8C
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002BA4 File Offset: 0x00000DA4
		[DataMember]
		public string ngaySinh
		{
			get
			{
				return this.ngaySinhField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ngaySinhField, value))
				{
					this.ngaySinhField = value;
					this.RaisePropertyChanged("ngaySinh");
				}
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000048 RID: 72 RVA: 0x00002BD8 File Offset: 0x00000DD8
		// (remove) Token: 0x06000049 RID: 73 RVA: 0x00002C14 File Offset: 0x00000E14
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600004A RID: 74 RVA: 0x00002C50 File Offset: 0x00000E50
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000010 RID: 16
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000011 RID: 17
		[OptionalField]
		private string cqBHXHField;

		// Token: 0x04000012 RID: 18
		[OptionalField]
		private string diaChiField;

		// Token: 0x04000013 RID: 19
		[OptionalField]
		private LichSuKCB2018[] dsLichSuKCB2018Field;

		// Token: 0x04000014 RID: 20
		[OptionalField]
		private LichSuKT2018[] dsLichSuKT2018Field;

		// Token: 0x04000015 RID: 21
		[OptionalField]
		private string ghiChuField;

		// Token: 0x04000016 RID: 22
		[OptionalField]
		private string gioiTinhField;

		// Token: 0x04000017 RID: 23
		[OptionalField]
		private string gtTheDenField;

		// Token: 0x04000018 RID: 24
		[OptionalField]
		private string gtTheDenMoiField;

		// Token: 0x04000019 RID: 25
		[OptionalField]
		private string gtTheTuField;

		// Token: 0x0400001A RID: 26
		[OptionalField]
		private string gtTheTuMoiField;

		// Token: 0x0400001B RID: 27
		[OptionalField]
		private string hoTenField;

		// Token: 0x0400001C RID: 28
		[OptionalField]
		private string maDKBDField;

		// Token: 0x0400001D RID: 29
		[OptionalField]
		private string maKVField;

		// Token: 0x0400001E RID: 30
		[OptionalField]
		private string maKetQuaField;

		// Token: 0x0400001F RID: 31
		[OptionalField]
		private string maSoBHXHField;

		// Token: 0x04000020 RID: 32
		[OptionalField]
		private string maTheField;

		// Token: 0x04000021 RID: 33
		[OptionalField]
		private string maTheCuField;

		// Token: 0x04000022 RID: 34
		[OptionalField]
		private string maTheMoiField;

		// Token: 0x04000023 RID: 35
		[OptionalField]
		private string maloiField;

		// Token: 0x04000024 RID: 36
		[OptionalField]
		private string ngayDu5NamField;

		// Token: 0x04000025 RID: 37
		[OptionalField]
		private string ngaySinhField;
	}
}
