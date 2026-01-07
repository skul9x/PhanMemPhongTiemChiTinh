using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000102 RID: 258
	[Serializable]
	public class KcbPhieuhenTiemchungChitiet : ActiveRecord<KcbPhieuhenTiemchungChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002325 RID: 8997 RVA: 0x00086FC8 File Offset: 0x000851C8
		public KcbPhieuhenTiemchungChitiet()
		{
			KcbPhieuhenTiemchungChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x00086FE7 File Offset: 0x000851E7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x00086FF4 File Offset: 0x000851F4
		public KcbPhieuhenTiemchungChitiet(bool useDatabaseDefaults)
		{
			KcbPhieuhenTiemchungChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x00087026 File Offset: 0x00085226
		public KcbPhieuhenTiemchungChitiet(object keyID)
		{
			KcbPhieuhenTiemchungChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x00087046 File Offset: 0x00085246
		public KcbPhieuhenTiemchungChitiet(string columnName, object columnValue)
		{
			KcbPhieuhenTiemchungChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x00087067 File Offset: 0x00085267
		protected static void SetSQLProps()
		{
			KcbPhieuhenTiemchungChitiet.GetTableSchema();
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x00087070 File Offset: 0x00085270
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuhenTiemchungChitiet.Schema);
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x0600232C RID: 9004 RVA: 0x0008708C File Offset: 0x0008528C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuhenTiemchungChitiet>.BaseSchema == null)
				{
					KcbPhieuhenTiemchungChitiet.SetSQLProps();
				}
				return RecordBase<KcbPhieuhenTiemchungChitiet>.BaseSchema;
			}
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x000870B8 File Offset: 0x000852B8
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuhenTiemchungChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieuhen_tiemchung_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitiet";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = true;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "mui_thu";
				tableColumn3.DataType = DbType.Byte;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ngay_hen";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "nguoi_tiem";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_tiem";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "trang_thai";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ghi_chu";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<KcbPhieuhenTiemchungChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieuhen_tiemchung_chitiet", table);
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x0600232E RID: 9006 RVA: 0x000874EC File Offset: 0x000856EC
		// (set) Token: 0x0600232F RID: 9007 RVA: 0x00087509 File Offset: 0x00085709
		[XmlAttribute("IdChitiet")]
		[Bindable(true)]
		public long IdChitiet
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuhenTiemchungChitiet.Columns.IdChitiet);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.IdChitiet, value);
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06002330 RID: 9008 RVA: 0x00087520 File Offset: 0x00085720
		// (set) Token: 0x06002331 RID: 9009 RVA: 0x0008753D File Offset: 0x0008573D
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuhenTiemchungChitiet.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.Id, value);
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06002332 RID: 9010 RVA: 0x00087554 File Offset: 0x00085754
		// (set) Token: 0x06002333 RID: 9011 RVA: 0x00087571 File Offset: 0x00085771
		[XmlAttribute("MuiThu")]
		[Bindable(true)]
		public byte MuiThu
		{
			get
			{
				return base.GetColumnValue<byte>(KcbPhieuhenTiemchungChitiet.Columns.MuiThu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.MuiThu, value);
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06002334 RID: 9012 RVA: 0x00087588 File Offset: 0x00085788
		// (set) Token: 0x06002335 RID: 9013 RVA: 0x000875A5 File Offset: 0x000857A5
		[Bindable(true)]
		[XmlAttribute("NgayHen")]
		public DateTime NgayHen
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuhenTiemchungChitiet.Columns.NgayHen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.NgayHen, value);
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06002336 RID: 9014 RVA: 0x000875BC File Offset: 0x000857BC
		// (set) Token: 0x06002337 RID: 9015 RVA: 0x000875D9 File Offset: 0x000857D9
		[XmlAttribute("NguoiTiem")]
		[Bindable(true)]
		public short? NguoiTiem
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem, value);
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06002338 RID: 9016 RVA: 0x000875F0 File Offset: 0x000857F0
		// (set) Token: 0x06002339 RID: 9017 RVA: 0x0008760D File Offset: 0x0008580D
		[Bindable(true)]
		[XmlAttribute("NgayTiem")]
		public DateTime? NgayTiem
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuhenTiemchungChitiet.Columns.NgayTiem);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.NgayTiem, value);
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x00087624 File Offset: 0x00085824
		// (set) Token: 0x0600233B RID: 9019 RVA: 0x00087641 File Offset: 0x00085841
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(KcbPhieuhenTiemchungChitiet.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x0600233C RID: 9020 RVA: 0x00087658 File Offset: 0x00085858
		// (set) Token: 0x0600233D RID: 9021 RVA: 0x00087675 File Offset: 0x00085875
		[XmlAttribute("GhiChu")]
		[Bindable(true)]
		public string GhiChu
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuhenTiemchungChitiet.Columns.GhiChu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchungChitiet.Columns.GhiChu, value);
			}
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x00087688 File Offset: 0x00085888
		public static void Insert(long varId, byte varMuiThu, DateTime varNgayHen, short? varNguoiTiem, DateTime? varNgayTiem, byte varTrangThai, string varGhiChu)
		{
			KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet = new KcbPhieuhenTiemchungChitiet();
			kcbPhieuhenTiemchungChitiet.Id = varId;
			kcbPhieuhenTiemchungChitiet.MuiThu = varMuiThu;
			kcbPhieuhenTiemchungChitiet.NgayHen = varNgayHen;
			kcbPhieuhenTiemchungChitiet.NguoiTiem = varNguoiTiem;
			kcbPhieuhenTiemchungChitiet.NgayTiem = varNgayTiem;
			kcbPhieuhenTiemchungChitiet.TrangThai = varTrangThai;
			kcbPhieuhenTiemchungChitiet.GhiChu = varGhiChu;
			if (HttpContext.Current != null)
			{
				kcbPhieuhenTiemchungChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuhenTiemchungChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x00087718 File Offset: 0x00085918
		public static void Update(long varIdChitiet, long varId, byte varMuiThu, DateTime varNgayHen, short? varNguoiTiem, DateTime? varNgayTiem, byte varTrangThai, string varGhiChu)
		{
			KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet = new KcbPhieuhenTiemchungChitiet();
			kcbPhieuhenTiemchungChitiet.IdChitiet = varIdChitiet;
			kcbPhieuhenTiemchungChitiet.Id = varId;
			kcbPhieuhenTiemchungChitiet.MuiThu = varMuiThu;
			kcbPhieuhenTiemchungChitiet.NgayHen = varNgayHen;
			kcbPhieuhenTiemchungChitiet.NguoiTiem = varNguoiTiem;
			kcbPhieuhenTiemchungChitiet.NgayTiem = varNgayTiem;
			kcbPhieuhenTiemchungChitiet.TrangThai = varTrangThai;
			kcbPhieuhenTiemchungChitiet.GhiChu = varGhiChu;
			kcbPhieuhenTiemchungChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuhenTiemchungChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuhenTiemchungChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06002340 RID: 9024 RVA: 0x000877B8 File Offset: 0x000859B8
		public static TableSchema.TableColumn IdChitietColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x000877DC File Offset: 0x000859DC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06002342 RID: 9026 RVA: 0x00087800 File Offset: 0x00085A00
		public static TableSchema.TableColumn MuiThuColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x00087824 File Offset: 0x00085A24
		public static TableSchema.TableColumn NgayHenColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06002344 RID: 9028 RVA: 0x00087848 File Offset: 0x00085A48
		public static TableSchema.TableColumn NguoiTiemColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06002345 RID: 9029 RVA: 0x0008786C File Offset: 0x00085A6C
		public static TableSchema.TableColumn NgayTiemColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06002346 RID: 9030 RVA: 0x00087890 File Offset: 0x00085A90
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x000878B4 File Offset: 0x00085AB4
		public static TableSchema.TableColumn GhiChuColumn
		{
			get
			{
				return KcbPhieuhenTiemchungChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x000878D8 File Offset: 0x00085AD8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x000878F0 File Offset: 0x00085AF0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x00087908 File Offset: 0x00085B08
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x00087910 File Offset: 0x00085B10
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x00087919 File Offset: 0x00085B19
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x00087922 File Offset: 0x00085B22
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x0008792C File Offset: 0x00085B2C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x00087944 File Offset: 0x00085B44
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x0008795C File Offset: 0x00085B5C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x00087974 File Offset: 0x00085B74
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x0008798C File Offset: 0x00085B8C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x000879A4 File Offset: 0x00085BA4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x000879BB File Offset: 0x00085BBB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000879C3 File Offset: 0x00085BC3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x000879CB File Offset: 0x00085BCB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x000879D4 File Offset: 0x00085BD4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x000879EC File Offset: 0x00085BEC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x00087A04 File Offset: 0x00085C04
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x00087A1C File Offset: 0x00085C1C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x00087A33 File Offset: 0x00085C33
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x00087A40 File Offset: 0x00085C40
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x00087A58 File Offset: 0x00085C58
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x00087A70 File Offset: 0x00085C70
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x00087A88 File Offset: 0x00085C88
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x00087AA0 File Offset: 0x00085CA0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x00087AB8 File Offset: 0x00085CB8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x00087AC4 File Offset: 0x00085CC4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00087ADB File Offset: 0x00085CDB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x00087AE4 File Offset: 0x00085CE4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x00087AF0 File Offset: 0x00085CF0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x00087B07 File Offset: 0x00085D07
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x00087B0F File Offset: 0x00085D0F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x00087B17 File Offset: 0x00085D17
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x00087B20 File Offset: 0x00085D20
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x00087B37 File Offset: 0x00085D37
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x00087B40 File Offset: 0x00085D40
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x00087B57 File Offset: 0x00085D57
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x00087B60 File Offset: 0x00085D60
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x00087B78 File Offset: 0x00085D78
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x00087B90 File Offset: 0x00085D90
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000103 RID: 259
		public struct Columns
		{
			// Token: 0x040007B3 RID: 1971
			public static string IdChitiet = "id_chitiet";

			// Token: 0x040007B4 RID: 1972
			public static string Id = "id";

			// Token: 0x040007B5 RID: 1973
			public static string MuiThu = "mui_thu";

			// Token: 0x040007B6 RID: 1974
			public static string NgayHen = "ngay_hen";

			// Token: 0x040007B7 RID: 1975
			public static string NguoiTiem = "nguoi_tiem";

			// Token: 0x040007B8 RID: 1976
			public static string NgayTiem = "ngay_tiem";

			// Token: 0x040007B9 RID: 1977
			public static string TrangThai = "trang_thai";

			// Token: 0x040007BA RID: 1978
			public static string GhiChu = "ghi_chu";
		}
	}
}
