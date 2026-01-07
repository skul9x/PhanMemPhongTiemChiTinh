using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x02000009 RID: 9
	[DataContract(Name = "KQNhanLichSuKCB", Namespace = "http://schemas.datacontract.org/2004/07/BHXH_CheckThe.Model")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[Serializable]
	public class KQNhanLichSuKCB : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003174 File Offset: 0x00001374
		// (set) Token: 0x0600006F RID: 111 RVA: 0x0000318C File Offset: 0x0000138C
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003198 File Offset: 0x00001398
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000031B0 File Offset: 0x000013B0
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000031E4 File Offset: 0x000013E4
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000031FC File Offset: 0x000013FC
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003230 File Offset: 0x00001430
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00003248 File Offset: 0x00001448
		[DataMember]
		public LichSuKCB[] dsLichSuKCB
		{
			get
			{
				return this.dsLichSuKCBField;
			}
			set
			{
				if (!object.ReferenceEquals(this.dsLichSuKCBField, value))
				{
					this.dsLichSuKCBField = value;
					this.RaisePropertyChanged("dsLichSuKCB");
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000327C File Offset: 0x0000147C
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00003294 File Offset: 0x00001494
		[DataMember]
		public LichSuKiemTra[] dsLichSuKiemTra
		{
			get
			{
				return this.dsLichSuKiemTraField;
			}
			set
			{
				if (!object.ReferenceEquals(this.dsLichSuKiemTraField, value))
				{
					this.dsLichSuKiemTraField = value;
					this.RaisePropertyChanged("dsLichSuKiemTra");
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000032C8 File Offset: 0x000014C8
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000032E0 File Offset: 0x000014E0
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003314 File Offset: 0x00001514
		// (set) Token: 0x0600007B RID: 123 RVA: 0x0000332C File Offset: 0x0000152C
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003360 File Offset: 0x00001560
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00003378 File Offset: 0x00001578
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000033AC File Offset: 0x000015AC
		// (set) Token: 0x0600007F RID: 127 RVA: 0x000033C4 File Offset: 0x000015C4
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000033F8 File Offset: 0x000015F8
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00003410 File Offset: 0x00001610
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00003444 File Offset: 0x00001644
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000345C File Offset: 0x0000165C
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003490 File Offset: 0x00001690
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000034A8 File Offset: 0x000016A8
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000034DC File Offset: 0x000016DC
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000034F4 File Offset: 0x000016F4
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00003528 File Offset: 0x00001728
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00003540 File Offset: 0x00001740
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00003574 File Offset: 0x00001774
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000358C File Offset: 0x0000178C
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000035C0 File Offset: 0x000017C0
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000035D8 File Offset: 0x000017D8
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600008E RID: 142 RVA: 0x0000360C File Offset: 0x0000180C
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00003624 File Offset: 0x00001824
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003658 File Offset: 0x00001858
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00003670 File Offset: 0x00001870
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000036A4 File Offset: 0x000018A4
		// (set) Token: 0x06000093 RID: 147 RVA: 0x000036BC File Offset: 0x000018BC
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000036F0 File Offset: 0x000018F0
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00003708 File Offset: 0x00001908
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0000373C File Offset: 0x0000193C
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00003754 File Offset: 0x00001954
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003788 File Offset: 0x00001988
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000037A0 File Offset: 0x000019A0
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

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600009A RID: 154 RVA: 0x000037D4 File Offset: 0x000019D4
		// (remove) Token: 0x0600009B RID: 155 RVA: 0x00003810 File Offset: 0x00001A10
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600009C RID: 156 RVA: 0x0000384C File Offset: 0x00001A4C
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000036 RID: 54
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000037 RID: 55
		[OptionalField]
		private string cqBHXHField;

		// Token: 0x04000038 RID: 56
		[OptionalField]
		private string diaChiField;

		// Token: 0x04000039 RID: 57
		[OptionalField]
		private LichSuKCB[] dsLichSuKCBField;

		// Token: 0x0400003A RID: 58
		[OptionalField]
		private LichSuKiemTra[] dsLichSuKiemTraField;

		// Token: 0x0400003B RID: 59
		[OptionalField]
		private string ghiChuField;

		// Token: 0x0400003C RID: 60
		[OptionalField]
		private string gioiTinhField;

		// Token: 0x0400003D RID: 61
		[OptionalField]
		private string gtTheDenField;

		// Token: 0x0400003E RID: 62
		[OptionalField]
		private string gtTheDenMoiField;

		// Token: 0x0400003F RID: 63
		[OptionalField]
		private string gtTheTuField;

		// Token: 0x04000040 RID: 64
		[OptionalField]
		private string gtTheTuMoiField;

		// Token: 0x04000041 RID: 65
		[OptionalField]
		private string hoTenField;

		// Token: 0x04000042 RID: 66
		[OptionalField]
		private string maDKBDField;

		// Token: 0x04000043 RID: 67
		[OptionalField]
		private string maKVField;

		// Token: 0x04000044 RID: 68
		[OptionalField]
		private string maKetQuaField;

		// Token: 0x04000045 RID: 69
		[OptionalField]
		private string maSoBHXHField;

		// Token: 0x04000046 RID: 70
		[OptionalField]
		private string maTheField;

		// Token: 0x04000047 RID: 71
		[OptionalField]
		private string maTheCuField;

		// Token: 0x04000048 RID: 72
		[OptionalField]
		private string maTheMoiField;

		// Token: 0x04000049 RID: 73
		[OptionalField]
		private string maloiField;

		// Token: 0x0400004A RID: 74
		[OptionalField]
		private string ngayDu5NamField;

		// Token: 0x0400004B RID: 75
		[OptionalField]
		private string ngaySinhField;
	}
}
