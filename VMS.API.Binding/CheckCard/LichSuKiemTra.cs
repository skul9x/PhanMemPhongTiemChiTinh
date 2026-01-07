using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x0200000B RID: 11
	[DataContract(Name = "LichSuKiemTra", Namespace = "http://schemas.datacontract.org/2004/07/BHXH_CheckThe.Model")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[Serializable]
	public class LichSuKiemTra : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00003B6C File Offset: 0x00001D6C
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00003B84 File Offset: 0x00001D84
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00003B90 File Offset: 0x00001D90
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00003BA8 File Offset: 0x00001DA8
		[DataMember]
		public string maLoi
		{
			get
			{
				return this.maLoiField;
			}
			set
			{
				if (!object.ReferenceEquals(this.maLoiField, value))
				{
					this.maLoiField = value;
					this.RaisePropertyChanged("maLoi");
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003BDC File Offset: 0x00001DDC
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00003BF4 File Offset: 0x00001DF4
		[DataMember]
		public string thoiGianKT
		{
			get
			{
				return this.thoiGianKTField;
			}
			set
			{
				if (!object.ReferenceEquals(this.thoiGianKTField, value))
				{
					this.thoiGianKTField = value;
					this.RaisePropertyChanged("thoiGianKT");
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003C28 File Offset: 0x00001E28
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00003C40 File Offset: 0x00001E40
		[DataMember]
		public string thongBao
		{
			get
			{
				return this.thongBaoField;
			}
			set
			{
				if (!object.ReferenceEquals(this.thongBaoField, value))
				{
					this.thongBaoField = value;
					this.RaisePropertyChanged("thongBao");
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00003C74 File Offset: 0x00001E74
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00003C8C File Offset: 0x00001E8C
		[DataMember]
		public string userKT
		{
			get
			{
				return this.userKTField;
			}
			set
			{
				if (!object.ReferenceEquals(this.userKTField, value))
				{
					this.userKTField = value;
					this.RaisePropertyChanged("userKT");
				}
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000BC RID: 188 RVA: 0x00003CC0 File Offset: 0x00001EC0
		// (remove) Token: 0x060000BD RID: 189 RVA: 0x00003CFC File Offset: 0x00001EFC
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x060000BE RID: 190 RVA: 0x00003D38 File Offset: 0x00001F38
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000056 RID: 86
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000057 RID: 87
		[OptionalField]
		private string maLoiField;

		// Token: 0x04000058 RID: 88
		[OptionalField]
		private string thoiGianKTField;

		// Token: 0x04000059 RID: 89
		[OptionalField]
		private string thongBaoField;

		// Token: 0x0400005A RID: 90
		[OptionalField]
		private string userKTField;
	}
}
