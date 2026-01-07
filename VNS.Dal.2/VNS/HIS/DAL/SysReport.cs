using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000208 RID: 520
	[Serializable]
	public class SysReport : ActiveRecord<SysReport>, IActiveRecord, IRecordBase
	{
		// Token: 0x060042AE RID: 17070 RVA: 0x00112BAC File Offset: 0x00110DAC
		public SysReport()
		{
			SysReport.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x00112BCB File Offset: 0x00110DCB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x00112BD8 File Offset: 0x00110DD8
		public SysReport(bool useDatabaseDefaults)
		{
			SysReport.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x00112C0A File Offset: 0x00110E0A
		public SysReport(object keyID)
		{
			SysReport.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x00112C2A File Offset: 0x00110E2A
		public SysReport(string columnName, object columnValue)
		{
			SysReport.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060042B3 RID: 17075 RVA: 0x00112C4B File Offset: 0x00110E4B
		protected static void SetSQLProps()
		{
			SysReport.GetTableSchema();
		}

		// Token: 0x060042B4 RID: 17076 RVA: 0x00112C54 File Offset: 0x00110E54
		public static Query CreateQuery()
		{
			return new Query(SysReport.Schema);
		}

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x060042B5 RID: 17077 RVA: 0x00112C70 File Offset: 0x00110E70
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

		// Token: 0x060042B6 RID: 17078 RVA: 0x00112C9C File Offset: 0x00110E9C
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

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x060042B7 RID: 17079 RVA: 0x00113258 File Offset: 0x00111458
		// (set) Token: 0x060042B8 RID: 17080 RVA: 0x00113275 File Offset: 0x00111475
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

		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x060042B9 RID: 17081 RVA: 0x00113288 File Offset: 0x00111488
		// (set) Token: 0x060042BA RID: 17082 RVA: 0x001132A5 File Offset: 0x001114A5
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

		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x060042BB RID: 17083 RVA: 0x001132B8 File Offset: 0x001114B8
		// (set) Token: 0x060042BC RID: 17084 RVA: 0x001132D5 File Offset: 0x001114D5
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

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x060042BD RID: 17085 RVA: 0x001132E8 File Offset: 0x001114E8
		// (set) Token: 0x060042BE RID: 17086 RVA: 0x00113305 File Offset: 0x00111505
		[Bindable(true)]
		[XmlAttribute("FileRieng")]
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

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x060042BF RID: 17087 RVA: 0x00113318 File Offset: 0x00111518
		// (set) Token: 0x060042C0 RID: 17088 RVA: 0x00113335 File Offset: 0x00111535
		[Bindable(true)]
		[XmlAttribute("FileChuan")]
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

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x060042C1 RID: 17089 RVA: 0x00113348 File Offset: 0x00111548
		// (set) Token: 0x060042C2 RID: 17090 RVA: 0x00113365 File Offset: 0x00111565
		[XmlAttribute("MoTa")]
		[Bindable(true)]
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

		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x060042C3 RID: 17091 RVA: 0x00113378 File Offset: 0x00111578
		// (set) Token: 0x060042C4 RID: 17092 RVA: 0x00113395 File Offset: 0x00111595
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

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x060042C5 RID: 17093 RVA: 0x001133AC File Offset: 0x001115AC
		// (set) Token: 0x060042C6 RID: 17094 RVA: 0x001133C9 File Offset: 0x001115C9
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x060042C7 RID: 17095 RVA: 0x001133DC File Offset: 0x001115DC
		// (set) Token: 0x060042C8 RID: 17096 RVA: 0x001133F9 File Offset: 0x001115F9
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

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x060042C9 RID: 17097 RVA: 0x00113410 File Offset: 0x00111610
		// (set) Token: 0x060042CA RID: 17098 RVA: 0x0011342D File Offset: 0x0011162D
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

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x060042CB RID: 17099 RVA: 0x00113440 File Offset: 0x00111640
		// (set) Token: 0x060042CC RID: 17100 RVA: 0x0011345D File Offset: 0x0011165D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x060042CD RID: 17101 RVA: 0x00113474 File Offset: 0x00111674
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

		// Token: 0x060042CE RID: 17102 RVA: 0x00113528 File Offset: 0x00111728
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

		// Token: 0x17001752 RID: 5970
		// (get) Token: 0x060042CF RID: 17103 RVA: 0x001135E4 File Offset: 0x001117E4
		public static TableSchema.TableColumn MaBaocaoColumn
		{
			get
			{
				return SysReport.Schema.Columns[0];
			}
		}

		// Token: 0x17001753 RID: 5971
		// (get) Token: 0x060042D0 RID: 17104 RVA: 0x00113608 File Offset: 0x00111808
		public static TableSchema.TableColumn MaNhomColumn
		{
			get
			{
				return SysReport.Schema.Columns[1];
			}
		}

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x060042D1 RID: 17105 RVA: 0x0011362C File Offset: 0x0011182C
		public static TableSchema.TableColumn TieuDeColumn
		{
			get
			{
				return SysReport.Schema.Columns[2];
			}
		}

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x060042D2 RID: 17106 RVA: 0x00113650 File Offset: 0x00111850
		public static TableSchema.TableColumn FileRiengColumn
		{
			get
			{
				return SysReport.Schema.Columns[3];
			}
		}

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x060042D3 RID: 17107 RVA: 0x00113674 File Offset: 0x00111874
		public static TableSchema.TableColumn FileChuanColumn
		{
			get
			{
				return SysReport.Schema.Columns[4];
			}
		}

		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x060042D4 RID: 17108 RVA: 0x00113698 File Offset: 0x00111898
		public static TableSchema.TableColumn MoTaColumn
		{
			get
			{
				return SysReport.Schema.Columns[5];
			}
		}

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x060042D5 RID: 17109 RVA: 0x001136BC File Offset: 0x001118BC
		public static TableSchema.TableColumn PrintNumberColumn
		{
			get
			{
				return SysReport.Schema.Columns[6];
			}
		}

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x060042D6 RID: 17110 RVA: 0x001136E0 File Offset: 0x001118E0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return SysReport.Schema.Columns[7];
			}
		}

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x060042D7 RID: 17111 RVA: 0x00113704 File Offset: 0x00111904
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return SysReport.Schema.Columns[8];
			}
		}

		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x060042D8 RID: 17112 RVA: 0x00113728 File Offset: 0x00111928
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return SysReport.Schema.Columns[9];
			}
		}

		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x060042D9 RID: 17113 RVA: 0x0011374C File Offset: 0x0011194C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return SysReport.Schema.Columns[10];
			}
		}

		// Token: 0x060042DA RID: 17114 RVA: 0x00113770 File Offset: 0x00111970
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060042DB RID: 17115 RVA: 0x00113788 File Offset: 0x00111988
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060042DC RID: 17116 RVA: 0x001137A0 File Offset: 0x001119A0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x001137A8 File Offset: 0x001119A8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x001137B1 File Offset: 0x001119B1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060042DF RID: 17119 RVA: 0x001137BA File Offset: 0x001119BA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060042E0 RID: 17120 RVA: 0x001137C4 File Offset: 0x001119C4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060042E1 RID: 17121 RVA: 0x001137DC File Offset: 0x001119DC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060042E2 RID: 17122 RVA: 0x001137F4 File Offset: 0x001119F4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060042E3 RID: 17123 RVA: 0x0011380C File Offset: 0x00111A0C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060042E4 RID: 17124 RVA: 0x00113824 File Offset: 0x00111A24
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060042E5 RID: 17125 RVA: 0x0011383C File Offset: 0x00111A3C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060042E6 RID: 17126 RVA: 0x00113853 File Offset: 0x00111A53
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060042E7 RID: 17127 RVA: 0x0011385B File Offset: 0x00111A5B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060042E8 RID: 17128 RVA: 0x00113863 File Offset: 0x00111A63
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060042E9 RID: 17129 RVA: 0x0011386C File Offset: 0x00111A6C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060042EA RID: 17130 RVA: 0x00113884 File Offset: 0x00111A84
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060042EB RID: 17131 RVA: 0x0011389C File Offset: 0x00111A9C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060042EC RID: 17132 RVA: 0x001138B4 File Offset: 0x00111AB4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060042ED RID: 17133 RVA: 0x001138CB File Offset: 0x00111ACB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060042EE RID: 17134 RVA: 0x001138D8 File Offset: 0x00111AD8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060042EF RID: 17135 RVA: 0x001138F0 File Offset: 0x00111AF0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060042F0 RID: 17136 RVA: 0x00113908 File Offset: 0x00111B08
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060042F1 RID: 17137 RVA: 0x00113920 File Offset: 0x00111B20
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060042F2 RID: 17138 RVA: 0x00113938 File Offset: 0x00111B38
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060042F3 RID: 17139 RVA: 0x00113950 File Offset: 0x00111B50
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060042F4 RID: 17140 RVA: 0x0011395C File Offset: 0x00111B5C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060042F5 RID: 17141 RVA: 0x00113973 File Offset: 0x00111B73
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060042F6 RID: 17142 RVA: 0x0011397C File Offset: 0x00111B7C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060042F7 RID: 17143 RVA: 0x00113988 File Offset: 0x00111B88
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060042F8 RID: 17144 RVA: 0x0011399F File Offset: 0x00111B9F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060042F9 RID: 17145 RVA: 0x001139A7 File Offset: 0x00111BA7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060042FA RID: 17146 RVA: 0x001139AF File Offset: 0x00111BAF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060042FB RID: 17147 RVA: 0x001139B8 File Offset: 0x00111BB8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060042FC RID: 17148 RVA: 0x001139CF File Offset: 0x00111BCF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060042FD RID: 17149 RVA: 0x001139D8 File Offset: 0x00111BD8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060042FE RID: 17150 RVA: 0x001139EF File Offset: 0x00111BEF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060042FF RID: 17151 RVA: 0x001139F8 File Offset: 0x00111BF8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004300 RID: 17152 RVA: 0x00113A10 File Offset: 0x00111C10
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004301 RID: 17153 RVA: 0x00113A28 File Offset: 0x00111C28
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000209 RID: 521
		public struct Columns
		{
			// Token: 0x04000C9F RID: 3231
			public static string MaBaocao = "ma_baocao";

			// Token: 0x04000CA0 RID: 3232
			public static string MaNhom = "ma_nhom";

			// Token: 0x04000CA1 RID: 3233
			public static string TieuDe = "tieu_de";

			// Token: 0x04000CA2 RID: 3234
			public static string FileRieng = "file_rieng";

			// Token: 0x04000CA3 RID: 3235
			public static string FileChuan = "file_chuan";

			// Token: 0x04000CA4 RID: 3236
			public static string MoTa = "mo_ta";

			// Token: 0x04000CA5 RID: 3237
			public static string PrintNumber = "printNumber";

			// Token: 0x04000CA6 RID: 3238
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000CA7 RID: 3239
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000CA8 RID: 3240
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000CA9 RID: 3241
			public static string NgaySua = "ngay_sua";
		}
	}
}
