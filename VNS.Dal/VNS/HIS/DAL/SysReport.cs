using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000178 RID: 376
	[Serializable]
	public class SysReport : ActiveRecord<SysReport>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002DE8 RID: 11752 RVA: 0x000B9144 File Offset: 0x000B7344
		public SysReport()
		{
			SysReport.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000B9163 File Offset: 0x000B7363
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x000B9170 File Offset: 0x000B7370
		public SysReport(bool useDatabaseDefaults)
		{
			SysReport.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x000B91A2 File Offset: 0x000B73A2
		public SysReport(object keyID)
		{
			SysReport.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x000B91C2 File Offset: 0x000B73C2
		public SysReport(string columnName, object columnValue)
		{
			SysReport.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x000B91E3 File Offset: 0x000B73E3
		protected static void SetSQLProps()
		{
			SysReport.GetTableSchema();
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x000B91EC File Offset: 0x000B73EC
		public static Query CreateQuery()
		{
			return new Query(SysReport.Schema);
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x000B9208 File Offset: 0x000B7408
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysReport>.BaseSchema == null)
				{
					SysReport.SetSQLProps();
				}
				return RecordBase<SysReport>.BaseSchema;
			}
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000B9234 File Offset: 0x000B7434
		private static void GetTableSchema()
		{
			if (!RecordBase<SysReport>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Reports", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_baocao";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 100;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_nhom";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "tieu_de";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 255;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "file_rieng";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 200;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "file_chuan";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 200;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "mo_ta";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 255;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "printNumber";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((1))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "nguoi_tao";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 30;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ngay_tao";
				tableColumn9.DataType = DbType.DateTime;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nguoi_sua";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<SysReport>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Reports", table);
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x000B97F0 File Offset: 0x000B79F0
		// (set) Token: 0x06002DF2 RID: 11762 RVA: 0x000B980D File Offset: 0x000B7A0D
		[XmlAttribute("MaBaocao")]
		[Bindable(true)]
		public string MaBaocao
		{
			get
			{
				return base.GetColumnValue<string>(SysReport.Columns.MaBaocao);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.MaBaocao, value);
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x000B9820 File Offset: 0x000B7A20
		// (set) Token: 0x06002DF4 RID: 11764 RVA: 0x000B983D File Offset: 0x000B7A3D
		[XmlAttribute("MaNhom")]
		[Bindable(true)]
		public string MaNhom
		{
			get
			{
				return base.GetColumnValue<string>(SysReport.Columns.MaNhom);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.MaNhom, value);
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06002DF5 RID: 11765 RVA: 0x000B9850 File Offset: 0x000B7A50
		// (set) Token: 0x06002DF6 RID: 11766 RVA: 0x000B986D File Offset: 0x000B7A6D
		[Bindable(true)]
		[XmlAttribute("TieuDe")]
		public string TieuDe
		{
			get
			{
				return base.GetColumnValue<string>(SysReport.Columns.TieuDe);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.TieuDe, value);
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x000B9880 File Offset: 0x000B7A80
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x000B989D File Offset: 0x000B7A9D
		[XmlAttribute("FileRieng")]
		[Bindable(true)]
		public string FileRieng
		{
			get
			{
				return base.GetColumnValue<string>(SysReport.Columns.FileRieng);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.FileRieng, value);
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x000B98B0 File Offset: 0x000B7AB0
		// (set) Token: 0x06002DFA RID: 11770 RVA: 0x000B98CD File Offset: 0x000B7ACD
		[XmlAttribute("FileChuan")]
		[Bindable(true)]
		public string FileChuan
		{
			get
			{
				return base.GetColumnValue<string>(SysReport.Columns.FileChuan);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.FileChuan, value);
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06002DFB RID: 11771 RVA: 0x000B98E0 File Offset: 0x000B7AE0
		// (set) Token: 0x06002DFC RID: 11772 RVA: 0x000B98FD File Offset: 0x000B7AFD
		[Bindable(true)]
		[XmlAttribute("MoTa")]
		public string MoTa
		{
			get
			{
				return base.GetColumnValue<string>(SysReport.Columns.MoTa);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.MoTa, value);
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x000B9910 File Offset: 0x000B7B10
		// (set) Token: 0x06002DFE RID: 11774 RVA: 0x000B992D File Offset: 0x000B7B2D
		[XmlAttribute("PrintNumber")]
		[Bindable(true)]
		public short? PrintNumber
		{
			get
			{
				return base.GetColumnValue<short?>(SysReport.Columns.PrintNumber);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.PrintNumber, value);
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06002DFF RID: 11775 RVA: 0x000B9944 File Offset: 0x000B7B44
		// (set) Token: 0x06002E00 RID: 11776 RVA: 0x000B9961 File Offset: 0x000B7B61
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(SysReport.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06002E01 RID: 11777 RVA: 0x000B9974 File Offset: 0x000B7B74
		// (set) Token: 0x06002E02 RID: 11778 RVA: 0x000B9991 File Offset: 0x000B7B91
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysReport.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06002E03 RID: 11779 RVA: 0x000B99A8 File Offset: 0x000B7BA8
		// (set) Token: 0x06002E04 RID: 11780 RVA: 0x000B99C5 File Offset: 0x000B7BC5
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(SysReport.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06002E05 RID: 11781 RVA: 0x000B99D8 File Offset: 0x000B7BD8
		// (set) Token: 0x06002E06 RID: 11782 RVA: 0x000B99F5 File Offset: 0x000B7BF5
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysReport.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(SysReport.Columns.NgaySua, value);
			}
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000B9A0C File Offset: 0x000B7C0C
		public static void Insert(string varMaBaocao, string varMaNhom, string varTieuDe, string varFileRieng, string varFileChuan, string varMoTa, short? varPrintNumber, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			SysReport sysReport = new SysReport();
			sysReport.MaBaocao = varMaBaocao;
			sysReport.MaNhom = varMaNhom;
			sysReport.TieuDe = varTieuDe;
			sysReport.FileRieng = varFileRieng;
			sysReport.FileChuan = varFileChuan;
			sysReport.MoTa = varMoTa;
			sysReport.PrintNumber = varPrintNumber;
			sysReport.NguoiTao = varNguoiTao;
			sysReport.NgayTao = varNgayTao;
			sysReport.NguoiSua = varNguoiSua;
			sysReport.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				sysReport.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysReport.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x000B9AC0 File Offset: 0x000B7CC0
		public static void Update(string varMaBaocao, string varMaNhom, string varTieuDe, string varFileRieng, string varFileChuan, string varMoTa, short? varPrintNumber, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			SysReport sysReport = new SysReport();
			sysReport.MaBaocao = varMaBaocao;
			sysReport.MaNhom = varMaNhom;
			sysReport.TieuDe = varTieuDe;
			sysReport.FileRieng = varFileRieng;
			sysReport.FileChuan = varFileChuan;
			sysReport.MoTa = varMoTa;
			sysReport.PrintNumber = varPrintNumber;
			sysReport.NguoiTao = varNguoiTao;
			sysReport.NgayTao = varNgayTao;
			sysReport.NguoiSua = varNguoiSua;
			sysReport.NgaySua = varNgaySua;
			sysReport.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysReport.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysReport.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06002E09 RID: 11785 RVA: 0x000B9B7C File Offset: 0x000B7D7C
		public static TableSchema.TableColumn MaBaocaoColumn
		{
			get
			{
				return SysReport.Schema.Columns[0];
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06002E0A RID: 11786 RVA: 0x000B9BA0 File Offset: 0x000B7DA0
		public static TableSchema.TableColumn MaNhomColumn
		{
			get
			{
				return SysReport.Schema.Columns[1];
			}
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06002E0B RID: 11787 RVA: 0x000B9BC4 File Offset: 0x000B7DC4
		public static TableSchema.TableColumn TieuDeColumn
		{
			get
			{
				return SysReport.Schema.Columns[2];
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06002E0C RID: 11788 RVA: 0x000B9BE8 File Offset: 0x000B7DE8
		public static TableSchema.TableColumn FileRiengColumn
		{
			get
			{
				return SysReport.Schema.Columns[3];
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06002E0D RID: 11789 RVA: 0x000B9C0C File Offset: 0x000B7E0C
		public static TableSchema.TableColumn FileChuanColumn
		{
			get
			{
				return SysReport.Schema.Columns[4];
			}
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06002E0E RID: 11790 RVA: 0x000B9C30 File Offset: 0x000B7E30
		public static TableSchema.TableColumn MoTaColumn
		{
			get
			{
				return SysReport.Schema.Columns[5];
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x000B9C54 File Offset: 0x000B7E54
		public static TableSchema.TableColumn PrintNumberColumn
		{
			get
			{
				return SysReport.Schema.Columns[6];
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06002E10 RID: 11792 RVA: 0x000B9C78 File Offset: 0x000B7E78
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return SysReport.Schema.Columns[7];
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06002E11 RID: 11793 RVA: 0x000B9C9C File Offset: 0x000B7E9C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return SysReport.Schema.Columns[8];
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06002E12 RID: 11794 RVA: 0x000B9CC0 File Offset: 0x000B7EC0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return SysReport.Schema.Columns[9];
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x000B9CE4 File Offset: 0x000B7EE4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return SysReport.Schema.Columns[10];
			}
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000B9D08 File Offset: 0x000B7F08
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x000B9D20 File Offset: 0x000B7F20
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x000B9D38 File Offset: 0x000B7F38
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x000B9D40 File Offset: 0x000B7F40
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x000B9D49 File Offset: 0x000B7F49
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000B9D52 File Offset: 0x000B7F52
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x000B9D5C File Offset: 0x000B7F5C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x000B9D74 File Offset: 0x000B7F74
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x000B9D8C File Offset: 0x000B7F8C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x000B9DA4 File Offset: 0x000B7FA4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x000B9DBC File Offset: 0x000B7FBC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x000B9DD4 File Offset: 0x000B7FD4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x000B9DEB File Offset: 0x000B7FEB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x000B9DF3 File Offset: 0x000B7FF3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x000B9DFB File Offset: 0x000B7FFB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x000B9E04 File Offset: 0x000B8004
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x000B9E1C File Offset: 0x000B801C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x000B9E34 File Offset: 0x000B8034
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x000B9E4C File Offset: 0x000B804C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x000B9E63 File Offset: 0x000B8063
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x000B9E70 File Offset: 0x000B8070
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x000B9E88 File Offset: 0x000B8088
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x000B9EA0 File Offset: 0x000B80A0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x000B9EB8 File Offset: 0x000B80B8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000B9ED0 File Offset: 0x000B80D0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x000B9EE8 File Offset: 0x000B80E8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x000B9EF4 File Offset: 0x000B80F4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x000B9F0B File Offset: 0x000B810B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x000B9F14 File Offset: 0x000B8114
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x000B9F20 File Offset: 0x000B8120
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x000B9F37 File Offset: 0x000B8137
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x000B9F3F File Offset: 0x000B813F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x000B9F47 File Offset: 0x000B8147
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x000B9F50 File Offset: 0x000B8150
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x000B9F67 File Offset: 0x000B8167
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x000B9F70 File Offset: 0x000B8170
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x000B9F87 File Offset: 0x000B8187
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x000B9F90 File Offset: 0x000B8190
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x000B9FA8 File Offset: 0x000B81A8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x000B9FC0 File Offset: 0x000B81C0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000179 RID: 377
		public struct Columns
		{
			// Token: 0x04000868 RID: 2152
			public static string MaBaocao = "ma_baocao";

			// Token: 0x04000869 RID: 2153
			public static string MaNhom = "ma_nhom";

			// Token: 0x0400086A RID: 2154
			public static string TieuDe = "tieu_de";

			// Token: 0x0400086B RID: 2155
			public static string FileRieng = "file_rieng";

			// Token: 0x0400086C RID: 2156
			public static string FileChuan = "file_chuan";

			// Token: 0x0400086D RID: 2157
			public static string MoTa = "mo_ta";

			// Token: 0x0400086E RID: 2158
			public static string PrintNumber = "printNumber";

			// Token: 0x0400086F RID: 2159
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000870 RID: 2160
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000871 RID: 2161
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000872 RID: 2162
			public static string NgaySua = "ngay_sua";
		}
	}
}
