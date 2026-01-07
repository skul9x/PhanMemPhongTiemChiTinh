using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x02000008 RID: 8
	[DebuggerStepThrough]
	[DataContract(Name = "LichSuKT2018", Namespace = "http://schemas.datacontract.org/2004/07/BHXH_CheckThe.Model")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[Serializable]
	public class LichSuKT2018 : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002F70 File Offset: 0x00001170
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00002F88 File Offset: 0x00001188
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002F94 File Offset: 0x00001194
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002FAC File Offset: 0x000011AC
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002FE0 File Offset: 0x000011E0
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002FF8 File Offset: 0x000011F8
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000302C File Offset: 0x0000122C
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003044 File Offset: 0x00001244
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003078 File Offset: 0x00001278
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00003090 File Offset: 0x00001290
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

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600006A RID: 106 RVA: 0x000030C4 File Offset: 0x000012C4
		// (remove) Token: 0x0600006B RID: 107 RVA: 0x00003100 File Offset: 0x00001300
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600006C RID: 108 RVA: 0x0000313C File Offset: 0x0000133C
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000030 RID: 48
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000031 RID: 49
		[OptionalField]
		private string maLoiField;

		// Token: 0x04000032 RID: 50
		[OptionalField]
		private string thoiGianKTField;

		// Token: 0x04000033 RID: 51
		[OptionalField]
		private string thongBaoField;

		// Token: 0x04000034 RID: 52
		[OptionalField]
		private string userKTField;
	}
}
