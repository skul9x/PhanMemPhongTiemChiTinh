using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000284 RID: 644
	[Serializable]
	public class TThethuoc : ActiveRecord<TThethuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004F75 RID: 20341 RVA: 0x0013C9C4 File Offset: 0x0013ABC4
		public TThethuoc()
		{
			TThethuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004F76 RID: 20342 RVA: 0x0013C9E3 File Offset: 0x0013ABE3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004F77 RID: 20343 RVA: 0x0013C9F0 File Offset: 0x0013ABF0
		public TThethuoc(bool useDatabaseDefaults)
		{
			TThethuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004F78 RID: 20344 RVA: 0x0013CA22 File Offset: 0x0013AC22
		public TThethuoc(object keyID)
		{
			TThethuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004F79 RID: 20345 RVA: 0x0013CA42 File Offset: 0x0013AC42
		public TThethuoc(string columnName, object columnValue)
		{
			TThethuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004F7A RID: 20346 RVA: 0x0013CA63 File Offset: 0x0013AC63
		protected static void SetSQLProps()
		{
			TThethuoc.GetTableSchema();
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x0013CA6C File Offset: 0x0013AC6C
		public static Query CreateQuery()
		{
			return new Query(TThethuoc.Schema);
		}

		// Token: 0x17001AEE RID: 6894
		// (get) Token: 0x06004F7C RID: 20348 RVA: 0x0013CA88 File Offset: 0x0013AC88
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThethuoc>.BaseSchema == null)
				{
					TThethuoc.SetSQLProps();
				}
				return RecordBase<TThethuoc>.BaseSchema;
			}
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x0013CAB4 File Offset: 0x0013ACB4
		private static void GetTableSchema()
		{
			if (!RecordBase<TThethuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_thethuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thuoc";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_kho";
				tableColumn2.DataType = DbType.Int16;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ngay_hethan";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "don_gia";
				tableColumn4.DataType = DbType.Currency;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = true;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ngay";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = true;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ton_daungay";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "nhap";
				tableColumn7.DataType = DbType.Int32;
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
				tableColumn8.ColumnName = "xuat";
				tableColumn8.DataType = DbType.Int32;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "nhapchot";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((0))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "xuatchot";
				tableColumn10.DataType = DbType.Int32;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "((0))";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				RecordBase<TThethuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_thethuoc", table);
			}
		}

		// Token: 0x17001AEF RID: 6895
		// (get) Token: 0x06004F7E RID: 20350 RVA: 0x0013CFE0 File Offset: 0x0013B1E0
		// (set) Token: 0x06004F7F RID: 20351 RVA: 0x0013CFFD File Offset: 0x0013B1FD
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public long IdThuoc
		{
			get
			{
				return base.GetColumnValue<long>(TThethuoc.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001AF0 RID: 6896
		// (get) Token: 0x06004F80 RID: 20352 RVA: 0x0013D014 File Offset: 0x0013B214
		// (set) Token: 0x06004F81 RID: 20353 RVA: 0x0013D031 File Offset: 0x0013B231
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public short IdKho
		{
			get
			{
				return base.GetColumnValue<short>(TThethuoc.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.IdKho, value);
			}
		}

		// Token: 0x17001AF1 RID: 6897
		// (get) Token: 0x06004F82 RID: 20354 RVA: 0x0013D048 File Offset: 0x0013B248
		// (set) Token: 0x06004F83 RID: 20355 RVA: 0x0013D065 File Offset: 0x0013B265
		[XmlAttribute("NgayHethan")]
		[Bindable(true)]
		public DateTime NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime>(TThethuoc.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.NgayHethan, value);
			}
		}

		// Token: 0x17001AF2 RID: 6898
		// (get) Token: 0x06004F84 RID: 20356 RVA: 0x0013D07C File Offset: 0x0013B27C
		// (set) Token: 0x06004F85 RID: 20357 RVA: 0x0013D099 File Offset: 0x0013B299
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(TThethuoc.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.DonGia, value);
			}
		}

		// Token: 0x17001AF3 RID: 6899
		// (get) Token: 0x06004F86 RID: 20358 RVA: 0x0013D0B0 File Offset: 0x0013B2B0
		// (set) Token: 0x06004F87 RID: 20359 RVA: 0x0013D0CD File Offset: 0x0013B2CD
		[Bindable(true)]
		[XmlAttribute("Ngay")]
		public DateTime Ngay
		{
			get
			{
				return base.GetColumnValue<DateTime>(TThethuoc.Columns.Ngay);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Ngay, value);
			}
		}

		// Token: 0x17001AF4 RID: 6900
		// (get) Token: 0x06004F88 RID: 20360 RVA: 0x0013D0E4 File Offset: 0x0013B2E4
		// (set) Token: 0x06004F89 RID: 20361 RVA: 0x0013D101 File Offset: 0x0013B301
		[Bindable(true)]
		[XmlAttribute("TonDaungay")]
		public int TonDaungay
		{
			get
			{
				return base.GetColumnValue<int>(TThethuoc.Columns.TonDaungay);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.TonDaungay, value);
			}
		}

		// Token: 0x17001AF5 RID: 6901
		// (get) Token: 0x06004F8A RID: 20362 RVA: 0x0013D118 File Offset: 0x0013B318
		// (set) Token: 0x06004F8B RID: 20363 RVA: 0x0013D135 File Offset: 0x0013B335
		[XmlAttribute("Nhap")]
		[Bindable(true)]
		public int Nhap
		{
			get
			{
				return base.GetColumnValue<int>(TThethuoc.Columns.Nhap);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Nhap, value);
			}
		}

		// Token: 0x17001AF6 RID: 6902
		// (get) Token: 0x06004F8C RID: 20364 RVA: 0x0013D14C File Offset: 0x0013B34C
		// (set) Token: 0x06004F8D RID: 20365 RVA: 0x0013D169 File Offset: 0x0013B369
		[Bindable(true)]
		[XmlAttribute("Xuat")]
		public int Xuat
		{
			get
			{
				return base.GetColumnValue<int>(TThethuoc.Columns.Xuat);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Xuat, value);
			}
		}

		// Token: 0x17001AF7 RID: 6903
		// (get) Token: 0x06004F8E RID: 20366 RVA: 0x0013D180 File Offset: 0x0013B380
		// (set) Token: 0x06004F8F RID: 20367 RVA: 0x0013D19D File Offset: 0x0013B39D
		[Bindable(true)]
		[XmlAttribute("Nhapchot")]
		public int? Nhapchot
		{
			get
			{
				return base.GetColumnValue<int?>(TThethuoc.Columns.Nhapchot);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Nhapchot, value);
			}
		}

		// Token: 0x17001AF8 RID: 6904
		// (get) Token: 0x06004F90 RID: 20368 RVA: 0x0013D1B4 File Offset: 0x0013B3B4
		// (set) Token: 0x06004F91 RID: 20369 RVA: 0x0013D1D1 File Offset: 0x0013B3D1
		[Bindable(true)]
		[XmlAttribute("Xuatchot")]
		public int? Xuatchot
		{
			get
			{
				return base.GetColumnValue<int?>(TThethuoc.Columns.Xuatchot);
			}
			set
			{
				base.SetColumnValue(TThethuoc.Columns.Xuatchot, value);
			}
		}

		// Token: 0x06004F92 RID: 20370 RVA: 0x0013D1E8 File Offset: 0x0013B3E8
		public static void Insert(long varIdThuoc, short varIdKho, DateTime varNgayHethan, decimal varDonGia, DateTime varNgay, int varTonDaungay, int varNhap, int varXuat, int? varNhapchot, int? varXuatchot)
		{
			TThethuoc tthethuoc = new TThethuoc();
			tthethuoc.IdThuoc = varIdThuoc;
			tthethuoc.IdKho = varIdKho;
			tthethuoc.NgayHethan = varNgayHethan;
			tthethuoc.DonGia = varDonGia;
			tthethuoc.Ngay = varNgay;
			tthethuoc.TonDaungay = varTonDaungay;
			tthethuoc.Nhap = varNhap;
			tthethuoc.Xuat = varXuat;
			tthethuoc.Nhapchot = varNhapchot;
			tthethuoc.Xuatchot = varXuatchot;
			if (HttpContext.Current != null)
			{
				tthethuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthethuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004F93 RID: 20371 RVA: 0x0013D294 File Offset: 0x0013B494
		public static void Update(long varIdThuoc, short varIdKho, DateTime varNgayHethan, decimal varDonGia, DateTime varNgay, int varTonDaungay, int varNhap, int varXuat, int? varNhapchot, int? varXuatchot)
		{
			TThethuoc tthethuoc = new TThethuoc();
			tthethuoc.IdThuoc = varIdThuoc;
			tthethuoc.IdKho = varIdKho;
			tthethuoc.NgayHethan = varNgayHethan;
			tthethuoc.DonGia = varDonGia;
			tthethuoc.Ngay = varNgay;
			tthethuoc.TonDaungay = varTonDaungay;
			tthethuoc.Nhap = varNhap;
			tthethuoc.Xuat = varXuat;
			tthethuoc.Nhapchot = varNhapchot;
			tthethuoc.Xuatchot = varXuatchot;
			tthethuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthethuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthethuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001AF9 RID: 6905
		// (get) Token: 0x06004F94 RID: 20372 RVA: 0x0013D348 File Offset: 0x0013B548
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[0];
			}
		}

		// Token: 0x17001AFA RID: 6906
		// (get) Token: 0x06004F95 RID: 20373 RVA: 0x0013D36C File Offset: 0x0013B56C
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[1];
			}
		}

		// Token: 0x17001AFB RID: 6907
		// (get) Token: 0x06004F96 RID: 20374 RVA: 0x0013D390 File Offset: 0x0013B590
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[2];
			}
		}

		// Token: 0x17001AFC RID: 6908
		// (get) Token: 0x06004F97 RID: 20375 RVA: 0x0013D3B4 File Offset: 0x0013B5B4
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[3];
			}
		}

		// Token: 0x17001AFD RID: 6909
		// (get) Token: 0x06004F98 RID: 20376 RVA: 0x0013D3D8 File Offset: 0x0013B5D8
		public static TableSchema.TableColumn NgayColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[4];
			}
		}

		// Token: 0x17001AFE RID: 6910
		// (get) Token: 0x06004F99 RID: 20377 RVA: 0x0013D3FC File Offset: 0x0013B5FC
		public static TableSchema.TableColumn TonDaungayColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17001AFF RID: 6911
		// (get) Token: 0x06004F9A RID: 20378 RVA: 0x0013D420 File Offset: 0x0013B620
		public static TableSchema.TableColumn NhapColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[6];
			}
		}

		// Token: 0x17001B00 RID: 6912
		// (get) Token: 0x06004F9B RID: 20379 RVA: 0x0013D444 File Offset: 0x0013B644
		public static TableSchema.TableColumn XuatColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[7];
			}
		}

		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x06004F9C RID: 20380 RVA: 0x0013D468 File Offset: 0x0013B668
		public static TableSchema.TableColumn NhapchotColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[8];
			}
		}

		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x06004F9D RID: 20381 RVA: 0x0013D48C File Offset: 0x0013B68C
		public static TableSchema.TableColumn XuatchotColumn
		{
			get
			{
				return TThethuoc.Schema.Columns[9];
			}
		}

		// Token: 0x06004F9E RID: 20382 RVA: 0x0013D4B0 File Offset: 0x0013B6B0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004F9F RID: 20383 RVA: 0x0013D4C8 File Offset: 0x0013B6C8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004FA0 RID: 20384 RVA: 0x0013D4E0 File Offset: 0x0013B6E0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004FA1 RID: 20385 RVA: 0x0013D4E8 File Offset: 0x0013B6E8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004FA2 RID: 20386 RVA: 0x0013D4F1 File Offset: 0x0013B6F1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004FA3 RID: 20387 RVA: 0x0013D4FA File Offset: 0x0013B6FA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004FA4 RID: 20388 RVA: 0x0013D504 File Offset: 0x0013B704
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004FA5 RID: 20389 RVA: 0x0013D51C File Offset: 0x0013B71C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004FA6 RID: 20390 RVA: 0x0013D534 File Offset: 0x0013B734
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004FA7 RID: 20391 RVA: 0x0013D54C File Offset: 0x0013B74C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004FA8 RID: 20392 RVA: 0x0013D564 File Offset: 0x0013B764
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004FA9 RID: 20393 RVA: 0x0013D57C File Offset: 0x0013B77C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004FAA RID: 20394 RVA: 0x0013D593 File Offset: 0x0013B793
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004FAB RID: 20395 RVA: 0x0013D59B File Offset: 0x0013B79B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004FAC RID: 20396 RVA: 0x0013D5A3 File Offset: 0x0013B7A3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004FAD RID: 20397 RVA: 0x0013D5AC File Offset: 0x0013B7AC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004FAE RID: 20398 RVA: 0x0013D5C4 File Offset: 0x0013B7C4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004FAF RID: 20399 RVA: 0x0013D5DC File Offset: 0x0013B7DC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004FB0 RID: 20400 RVA: 0x0013D5F4 File Offset: 0x0013B7F4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004FB1 RID: 20401 RVA: 0x0013D60B File Offset: 0x0013B80B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004FB2 RID: 20402 RVA: 0x0013D618 File Offset: 0x0013B818
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004FB3 RID: 20403 RVA: 0x0013D630 File Offset: 0x0013B830
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004FB4 RID: 20404 RVA: 0x0013D648 File Offset: 0x0013B848
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004FB5 RID: 20405 RVA: 0x0013D660 File Offset: 0x0013B860
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004FB6 RID: 20406 RVA: 0x0013D678 File Offset: 0x0013B878
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004FB7 RID: 20407 RVA: 0x0013D690 File Offset: 0x0013B890
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004FB8 RID: 20408 RVA: 0x0013D69C File Offset: 0x0013B89C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004FB9 RID: 20409 RVA: 0x0013D6B3 File Offset: 0x0013B8B3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004FBA RID: 20410 RVA: 0x0013D6BC File Offset: 0x0013B8BC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004FBB RID: 20411 RVA: 0x0013D6C8 File Offset: 0x0013B8C8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004FBC RID: 20412 RVA: 0x0013D6DF File Offset: 0x0013B8DF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004FBD RID: 20413 RVA: 0x0013D6E7 File Offset: 0x0013B8E7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004FBE RID: 20414 RVA: 0x0013D6EF File Offset: 0x0013B8EF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004FBF RID: 20415 RVA: 0x0013D6F8 File Offset: 0x0013B8F8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004FC0 RID: 20416 RVA: 0x0013D70F File Offset: 0x0013B90F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004FC1 RID: 20417 RVA: 0x0013D718 File Offset: 0x0013B918
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004FC2 RID: 20418 RVA: 0x0013D72F File Offset: 0x0013B92F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004FC3 RID: 20419 RVA: 0x0013D738 File Offset: 0x0013B938
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004FC4 RID: 20420 RVA: 0x0013D750 File Offset: 0x0013B950
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004FC5 RID: 20421 RVA: 0x0013D768 File Offset: 0x0013B968
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000285 RID: 645
		public struct Columns
		{
			// Token: 0x04000E92 RID: 3730
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000E93 RID: 3731
			public static string IdKho = "id_kho";

			// Token: 0x04000E94 RID: 3732
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000E95 RID: 3733
			public static string DonGia = "don_gia";

			// Token: 0x04000E96 RID: 3734
			public static string Ngay = "ngay";

			// Token: 0x04000E97 RID: 3735
			public static string TonDaungay = "ton_daungay";

			// Token: 0x04000E98 RID: 3736
			public static string Nhap = "nhap";

			// Token: 0x04000E99 RID: 3737
			public static string Xuat = "xuat";

			// Token: 0x04000E9A RID: 3738
			public static string Nhapchot = "nhapchot";

			// Token: 0x04000E9B RID: 3739
			public static string Xuatchot = "xuatchot";
		}
	}
}
