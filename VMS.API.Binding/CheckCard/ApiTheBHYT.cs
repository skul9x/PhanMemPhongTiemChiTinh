using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x02000005 RID: 5
	[DataContract(Name = "ApiTheBHYT", Namespace = "http://schemas.datacontract.org/2004/07/BHXH_CheckThe.Model")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[Serializable]
	public class ApiTheBHYT : IExtensibleDataObject, INotifyPropertyChanged
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000022A8 File Offset: 0x000004A8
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000022B4 File Offset: 0x000004B4
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000022CC File Offset: 0x000004CC
		[DataMember]
		public short gioiTinh
		{
			get
			{
				return this.gioiTinhField;
			}
			set
			{
				if (!this.gioiTinhField.Equals(value))
				{
					this.gioiTinhField = value;
					this.RaisePropertyChanged("gioiTinh");
				}
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002300 File Offset: 0x00000500
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002318 File Offset: 0x00000518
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000234C File Offset: 0x0000054C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002364 File Offset: 0x00000564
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002398 File Offset: 0x00000598
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000023B0 File Offset: 0x000005B0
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000023E4 File Offset: 0x000005E4
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000023FC File Offset: 0x000005FC
		[DataMember]
		public string ngayBD
		{
			get
			{
				return this.ngayBDField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ngayBDField, value))
				{
					this.ngayBDField = value;
					this.RaisePropertyChanged("ngayBD");
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002430 File Offset: 0x00000630
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002448 File Offset: 0x00000648
		[DataMember]
		public string ngayKT
		{
			get
			{
				return this.ngayKTField;
			}
			set
			{
				if (!object.ReferenceEquals(this.ngayKTField, value))
				{
					this.ngayKTField = value;
					this.RaisePropertyChanged("ngayKT");
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000247C File Offset: 0x0000067C
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002494 File Offset: 0x00000694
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

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000018 RID: 24 RVA: 0x000024C8 File Offset: 0x000006C8
		// (remove) Token: 0x06000019 RID: 25 RVA: 0x00002504 File Offset: 0x00000704
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600001A RID: 26 RVA: 0x00002540 File Offset: 0x00000740
		protected void RaisePropertyChanged(string propertyName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x04000007 RID: 7
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		// Token: 0x04000008 RID: 8
		[OptionalField]
		private short gioiTinhField;

		// Token: 0x04000009 RID: 9
		[OptionalField]
		private string hoTenField;

		// Token: 0x0400000A RID: 10
		[OptionalField]
		private string maCSKCBField;

		// Token: 0x0400000B RID: 11
		[OptionalField]
		private string maTheField;

		// Token: 0x0400000C RID: 12
		[OptionalField]
		private string ngayBDField;

		// Token: 0x0400000D RID: 13
		[OptionalField]
		private string ngayKTField;

		// Token: 0x0400000E RID: 14
		[OptionalField]
		private string ngaySinhField;
	}
}
