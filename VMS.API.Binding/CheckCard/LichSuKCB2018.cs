using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x02000007 RID: 7
	[DataContract(Name = "LichSuKCB2018", Namespace = "http://schemas.datacontract.org/2004/07/BHXH_CheckThe.Model")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class LichSuKCB2018 : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002C88 File Offset: 0x00000E88
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002CA0 File Offset: 0x00000EA0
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002CAC File Offset: 0x00000EAC
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002CC4 File Offset: 0x00000EC4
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002CF8 File Offset: 0x00000EF8
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002D10 File Offset: 0x00000F10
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002D44 File Offset: 0x00000F44
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002D5C File Offset: 0x00000F5C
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002D90 File Offset: 0x00000F90
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002DA8 File Offset: 0x00000FA8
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002DDC File Offset: 0x00000FDC
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002DF4 File Offset: 0x00000FF4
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002E28 File Offset: 0x00001028
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002E40 File Offset: 0x00001040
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002E74 File Offset: 0x00001074
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002E8C File Offset: 0x0000108C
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

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600005C RID: 92 RVA: 0x00002EC0 File Offset: 0x000010C0
		// (remove) Token: 0x0600005D RID: 93 RVA: 0x00002EFC File Offset: 0x000010FC
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600005E RID: 94 RVA: 0x00002F38 File Offset: 0x00001138
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000027 RID: 39
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000028 RID: 40
		[OptionalField]
		private string kqDieuTriField;

		// Token: 0x04000029 RID: 41
		[OptionalField]
		private string maCSKCBField;

		// Token: 0x0400002A RID: 42
		[OptionalField]
		private long maHoSoField;

		// Token: 0x0400002B RID: 43
		[OptionalField]
		private string ngayRaField;

		// Token: 0x0400002C RID: 44
		[OptionalField]
		private string ngayVaoField;

		// Token: 0x0400002D RID: 45
		[OptionalField]
		private string tenBenhField;

		// Token: 0x0400002E RID: 46
		[OptionalField]
		private string tinhTrangField;
	}
}
