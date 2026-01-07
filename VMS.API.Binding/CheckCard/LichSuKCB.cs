using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x0200000A RID: 10
	[DataContract(Name = "LichSuKCB", Namespace = "http://schemas.datacontract.org/2004/07/BHXH_CheckThe.Model")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class LichSuKCB : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00003884 File Offset: 0x00001A84
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000389C File Offset: 0x00001A9C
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000038A8 File Offset: 0x00001AA8
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000038C0 File Offset: 0x00001AC0
		[DataMember]
		public string kqDieuTri
		{
			get
			{
				return this.kqDieuTriField;
			}
			set
			{
				if (!object.ReferenceEquals(this.kqDieuTriField, value))
				{
					this.kqDieuTriField = value;
					this.RaisePropertyChanged("kqDieuTri");
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000038F4 File Offset: 0x00001AF4
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x0000390C File Offset: 0x00001B0C
		[DataMember]
		public string maCSKCB
		{
			get
			{
				return this.maCSKCBField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maCSKCBField, value))
				{
					this.maCSKCBField = value;
					this.RaisePropertyChanged("maCSKCB");
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00003940 File Offset: 0x00001B40
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00003958 File Offset: 0x00001B58
		[DataMember]
		public long maHoSo
		{
			get
			{
				return this.maHoSoField;
			}
			set
			{
				if (!this.maHoSoField.Equals(value))
				{
					this.maHoSoField = value;
					this.RaisePropertyChanged("maHoSo");
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000398C File Offset: 0x00001B8C
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000039A4 File Offset: 0x00001BA4
		[DataMember]
		public string ngayRa
		{
			get
			{
				return this.ngayRaField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ngayRaField, value))
				{
					this.ngayRaField = value;
					this.RaisePropertyChanged("ngayRa");
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000039D8 File Offset: 0x00001BD8
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x000039F0 File Offset: 0x00001BF0
		[DataMember]
		public string ngayVao
		{
			get
			{
				return this.ngayVaoField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ngayVaoField, value))
				{
					this.ngayVaoField = value;
					this.RaisePropertyChanged("ngayVao");
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00003A24 File Offset: 0x00001C24
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00003A3C File Offset: 0x00001C3C
		[DataMember]
		public string tenBenh
		{
			get
			{
				return this.tenBenhField;
			}
			set
			{
				if (!object.ReferenceEquals(this.tenBenhField, value))
				{
					this.tenBenhField = value;
					this.RaisePropertyChanged("tenBenh");
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00003A70 File Offset: 0x00001C70
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00003A88 File Offset: 0x00001C88
		[DataMember]
		public string tinhTrang
		{
			get
			{
				return this.tinhTrangField;
			}
			set
			{
				if (!object.ReferenceEquals(this.tinhTrangField, value))
				{
					this.tinhTrangField = value;
					this.RaisePropertyChanged("tinhTrang");
				}
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000AE RID: 174 RVA: 0x00003ABC File Offset: 0x00001CBC
		// (remove) Token: 0x060000AF RID: 175 RVA: 0x00003AF8 File Offset: 0x00001CF8
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x060000B0 RID: 176 RVA: 0x00003B34 File Offset: 0x00001D34
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x0400004D RID: 77
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400004E RID: 78
		[OptionalField]
		private string kqDieuTriField;

		// Token: 0x0400004F RID: 79
		[OptionalField]
		private string maCSKCBField;

		// Token: 0x04000050 RID: 80
		[OptionalField]
		private long maHoSoField;

		// Token: 0x04000051 RID: 81
		[OptionalField]
		private string ngayRaField;

		// Token: 0x04000052 RID: 82
		[OptionalField]
		private string ngayVaoField;

		// Token: 0x04000053 RID: 83
		[OptionalField]
		private string tenBenhField;

		// Token: 0x04000054 RID: 84
		[OptionalField]
		private string tinhTrangField;
	}
}
