using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000240 RID: 576
	[Serializable]
	public class TblKedonthuocTempt : ActiveRecord<TblKedonthuocTempt>, IActiveRecord, IRecordBase
	{
		// Token: 0x060047E1 RID: 18401 RVA: 0x00122948 File Offset: 0x00120B48
		public TblKedonthuocTempt()
		{
			TblKedonthuocTempt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060047E2 RID: 18402 RVA: 0x00122967 File Offset: 0x00120B67
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060047E3 RID: 18403 RVA: 0x00122974 File Offset: 0x00120B74
		public TblKedonthuocTempt(bool useDatabaseDefaults)
		{
			TblKedonthuocTempt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060047E4 RID: 18404 RVA: 0x001229A6 File Offset: 0x00120BA6
		public TblKedonthuocTempt(object keyID)
		{
			TblKedonthuocTempt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060047E5 RID: 18405 RVA: 0x001229C6 File Offset: 0x00120BC6
		public TblKedonthuocTempt(string columnName, object columnValue)
		{
			TblKedonthuocTempt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060047E6 RID: 18406 RVA: 0x001229E7 File Offset: 0x00120BE7
		protected static void SetSQLProps()
		{
			TblKedonthuocTempt.GetTableSchema();
		}

		// Token: 0x060047E7 RID: 18407 RVA: 0x001229F0 File Offset: 0x00120BF0
		public static Query CreateQuery()
		{
			return new Query(TblKedonthuocTempt.Schema);
		}

		// Token: 0x1700188A RID: 6282
		// (get) Token: 0x060047E8 RID: 18408 RVA: 0x00122A0C File Offset: 0x00120C0C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TblKedonthuocTempt>.BaseSchema == null)
				{
					TblKedonthuocTempt.SetSQLProps();
				}
				return RecordBase<TblKedonthuocTempt>.BaseSchema;
			}
		}

		// Token: 0x060047E9 RID: 18409 RVA: 0x00122A38 File Offset: 0x00120C38
		private static void GetTableSchema()
		{
			if (!RecordBase<TblKedonthuocTempt>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("tbl_kedonthuoc_tempt", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitietdonthuoc";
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
				tableColumn2.ColumnName = "id_donthuoc";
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
				tableColumn3.ColumnName = "id_kho";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "id_thuoc";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "id_thuockho";
				tableColumn5.DataType = DbType.Int64;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "trang_thai";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "ngay_kedon";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "so_luong";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "loai_phieu";
				tableColumn9.DataType = DbType.Int16;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((0))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				RecordBase<TblKedonthuocTempt>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("tbl_kedonthuoc_tempt", table);
			}
		}

		// Token: 0x1700188B RID: 6283
		// (get) Token: 0x060047EA RID: 18410 RVA: 0x00122EE4 File Offset: 0x001210E4
		// (set) Token: 0x060047EB RID: 18411 RVA: 0x00122F01 File Offset: 0x00121101
		[XmlAttribute("IdChitietdonthuoc")]
		[Bindable(true)]
		public long IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TblKedonthuocTempt.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x1700188C RID: 6284
		// (get) Token: 0x060047EC RID: 18412 RVA: 0x00122F18 File Offset: 0x00121118
		// (set) Token: 0x060047ED RID: 18413 RVA: 0x00122F35 File Offset: 0x00121135
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public long IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TblKedonthuocTempt.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x1700188D RID: 6285
		// (get) Token: 0x060047EE RID: 18414 RVA: 0x00122F4C File Offset: 0x0012114C
		// (set) Token: 0x060047EF RID: 18415 RVA: 0x00122F69 File Offset: 0x00121169
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TblKedonthuocTempt.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdKho, value);
			}
		}

		// Token: 0x1700188E RID: 6286
		// (get) Token: 0x060047F0 RID: 18416 RVA: 0x00122F80 File Offset: 0x00121180
		// (set) Token: 0x060047F1 RID: 18417 RVA: 0x00122F9D File Offset: 0x0012119D
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TblKedonthuocTempt.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdThuoc, value);
			}
		}

		// Token: 0x1700188F RID: 6287
		// (get) Token: 0x060047F2 RID: 18418 RVA: 0x00122FB4 File Offset: 0x001211B4
		// (set) Token: 0x060047F3 RID: 18419 RVA: 0x00122FD1 File Offset: 0x001211D1
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
		public long IdThuockho
		{
			get
			{
				return base.GetColumnValue<long>(TblKedonthuocTempt.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdThuockho, value);
			}
		}

		// Token: 0x17001890 RID: 6288
		// (get) Token: 0x060047F4 RID: 18420 RVA: 0x00122FE8 File Offset: 0x001211E8
		// (set) Token: 0x060047F5 RID: 18421 RVA: 0x00123005 File Offset: 0x00121205
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(TblKedonthuocTempt.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.TrangThai, value);
			}
		}

		// Token: 0x17001891 RID: 6289
		// (get) Token: 0x060047F6 RID: 18422 RVA: 0x0012301C File Offset: 0x0012121C
		// (set) Token: 0x060047F7 RID: 18423 RVA: 0x00123039 File Offset: 0x00121239
		[Bindable(true)]
		[XmlAttribute("NgayKedon")]
		public DateTime NgayKedon
		{
			get
			{
				return base.GetColumnValue<DateTime>(TblKedonthuocTempt.Columns.NgayKedon);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.NgayKedon, value);
			}
		}

		// Token: 0x17001892 RID: 6290
		// (get) Token: 0x060047F8 RID: 18424 RVA: 0x00123050 File Offset: 0x00121250
		// (set) Token: 0x060047F9 RID: 18425 RVA: 0x0012306D File Offset: 0x0012126D
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public decimal SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal>(TblKedonthuocTempt.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.SoLuong, value);
			}
		}

		// Token: 0x17001893 RID: 6291
		// (get) Token: 0x060047FA RID: 18426 RVA: 0x00123084 File Offset: 0x00121284
		// (set) Token: 0x060047FB RID: 18427 RVA: 0x001230A1 File Offset: 0x001212A1
		[Bindable(true)]
		[XmlAttribute("LoaiPhieu")]
		public short? LoaiPhieu
		{
			get
			{
				return base.GetColumnValue<short?>(TblKedonthuocTempt.Columns.LoaiPhieu);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.LoaiPhieu, value);
			}
		}

		// Token: 0x060047FC RID: 18428 RVA: 0x001230B8 File Offset: 0x001212B8
		public static void Insert(long varIdChitietdonthuoc, long varIdDonthuoc, int varIdKho, int varIdThuoc, long varIdThuockho, byte varTrangThai, DateTime varNgayKedon, decimal varSoLuong, short? varLoaiPhieu)
		{
			TblKedonthuocTempt tblKedonthuocTempt = new TblKedonthuocTempt();
			tblKedonthuocTempt.IdChitietdonthuoc = varIdChitietdonthuoc;
			tblKedonthuocTempt.IdDonthuoc = varIdDonthuoc;
			tblKedonthuocTempt.IdKho = varIdKho;
			tblKedonthuocTempt.IdThuoc = varIdThuoc;
			tblKedonthuocTempt.IdThuockho = varIdThuockho;
			tblKedonthuocTempt.TrangThai = varTrangThai;
			tblKedonthuocTempt.NgayKedon = varNgayKedon;
			tblKedonthuocTempt.SoLuong = varSoLuong;
			tblKedonthuocTempt.LoaiPhieu = varLoaiPhieu;
			if (HttpContext.Current != null)
			{
				tblKedonthuocTempt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tblKedonthuocTempt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060047FD RID: 18429 RVA: 0x00123158 File Offset: 0x00121358
		public static void Update(long varIdChitietdonthuoc, long varIdDonthuoc, int varIdKho, int varIdThuoc, long varIdThuockho, byte varTrangThai, DateTime varNgayKedon, decimal varSoLuong, short? varLoaiPhieu)
		{
			TblKedonthuocTempt tblKedonthuocTempt = new TblKedonthuocTempt();
			tblKedonthuocTempt.IdChitietdonthuoc = varIdChitietdonthuoc;
			tblKedonthuocTempt.IdDonthuoc = varIdDonthuoc;
			tblKedonthuocTempt.IdKho = varIdKho;
			tblKedonthuocTempt.IdThuoc = varIdThuoc;
			tblKedonthuocTempt.IdThuockho = varIdThuockho;
			tblKedonthuocTempt.TrangThai = varTrangThai;
			tblKedonthuocTempt.NgayKedon = varNgayKedon;
			tblKedonthuocTempt.SoLuong = varSoLuong;
			tblKedonthuocTempt.LoaiPhieu = varLoaiPhieu;
			tblKedonthuocTempt.IsNew = false;
			if (HttpContext.Current != null)
			{
				tblKedonthuocTempt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tblKedonthuocTempt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001894 RID: 6292
		// (get) Token: 0x060047FE RID: 18430 RVA: 0x00123200 File Offset: 0x00121400
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[0];
			}
		}

		// Token: 0x17001895 RID: 6293
		// (get) Token: 0x060047FF RID: 18431 RVA: 0x00123224 File Offset: 0x00121424
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[1];
			}
		}

		// Token: 0x17001896 RID: 6294
		// (get) Token: 0x06004800 RID: 18432 RVA: 0x00123248 File Offset: 0x00121448
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[2];
			}
		}

		// Token: 0x17001897 RID: 6295
		// (get) Token: 0x06004801 RID: 18433 RVA: 0x0012326C File Offset: 0x0012146C
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[3];
			}
		}

		// Token: 0x17001898 RID: 6296
		// (get) Token: 0x06004802 RID: 18434 RVA: 0x00123290 File Offset: 0x00121490
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[4];
			}
		}

		// Token: 0x17001899 RID: 6297
		// (get) Token: 0x06004803 RID: 18435 RVA: 0x001232B4 File Offset: 0x001214B4
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[5];
			}
		}

		// Token: 0x1700189A RID: 6298
		// (get) Token: 0x06004804 RID: 18436 RVA: 0x001232D8 File Offset: 0x001214D8
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[6];
			}
		}

		// Token: 0x1700189B RID: 6299
		// (get) Token: 0x06004805 RID: 18437 RVA: 0x001232FC File Offset: 0x001214FC
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[7];
			}
		}

		// Token: 0x1700189C RID: 6300
		// (get) Token: 0x06004806 RID: 18438 RVA: 0x00123320 File Offset: 0x00121520
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[8];
			}
		}

		// Token: 0x06004807 RID: 18439 RVA: 0x00123344 File Offset: 0x00121544
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004808 RID: 18440 RVA: 0x0012335C File Offset: 0x0012155C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004809 RID: 18441 RVA: 0x00123374 File Offset: 0x00121574
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600480A RID: 18442 RVA: 0x0012337C File Offset: 0x0012157C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600480B RID: 18443 RVA: 0x00123385 File Offset: 0x00121585
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600480C RID: 18444 RVA: 0x0012338E File Offset: 0x0012158E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600480D RID: 18445 RVA: 0x00123398 File Offset: 0x00121598
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600480E RID: 18446 RVA: 0x001233B0 File Offset: 0x001215B0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600480F RID: 18447 RVA: 0x001233C8 File Offset: 0x001215C8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004810 RID: 18448 RVA: 0x001233E0 File Offset: 0x001215E0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004811 RID: 18449 RVA: 0x001233F8 File Offset: 0x001215F8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x00123410 File Offset: 0x00121610
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x00123427 File Offset: 0x00121627
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x0012342F File Offset: 0x0012162F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004815 RID: 18453 RVA: 0x00123437 File Offset: 0x00121637
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004816 RID: 18454 RVA: 0x00123440 File Offset: 0x00121640
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x00123458 File Offset: 0x00121658
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004818 RID: 18456 RVA: 0x00123470 File Offset: 0x00121670
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004819 RID: 18457 RVA: 0x00123488 File Offset: 0x00121688
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600481A RID: 18458 RVA: 0x0012349F File Offset: 0x0012169F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600481B RID: 18459 RVA: 0x001234AC File Offset: 0x001216AC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x001234C4 File Offset: 0x001216C4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x001234DC File Offset: 0x001216DC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600481E RID: 18462 RVA: 0x001234F4 File Offset: 0x001216F4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600481F RID: 18463 RVA: 0x0012350C File Offset: 0x0012170C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004820 RID: 18464 RVA: 0x00123524 File Offset: 0x00121724
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x00123530 File Offset: 0x00121730
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004822 RID: 18466 RVA: 0x00123547 File Offset: 0x00121747
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004823 RID: 18467 RVA: 0x00123550 File Offset: 0x00121750
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x0012355C File Offset: 0x0012175C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004825 RID: 18469 RVA: 0x00123573 File Offset: 0x00121773
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x0012357B File Offset: 0x0012177B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004827 RID: 18471 RVA: 0x00123583 File Offset: 0x00121783
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x0012358C File Offset: 0x0012178C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x001235A3 File Offset: 0x001217A3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600482A RID: 18474 RVA: 0x001235AC File Offset: 0x001217AC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x001235C3 File Offset: 0x001217C3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600482C RID: 18476 RVA: 0x001235CC File Offset: 0x001217CC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600482D RID: 18477 RVA: 0x001235E4 File Offset: 0x001217E4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600482E RID: 18478 RVA: 0x001235FC File Offset: 0x001217FC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000241 RID: 577
		public struct Columns
		{
			// Token: 0x04000D4F RID: 3407
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000D50 RID: 3408
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000D51 RID: 3409
			public static string IdKho = "id_kho";

			// Token: 0x04000D52 RID: 3410
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000D53 RID: 3411
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000D54 RID: 3412
			public static string TrangThai = "trang_thai";

			// Token: 0x04000D55 RID: 3413
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x04000D56 RID: 3414
			public static string SoLuong = "so_luong";

			// Token: 0x04000D57 RID: 3415
			public static string LoaiPhieu = "loai_phieu";
		}
	}
}
