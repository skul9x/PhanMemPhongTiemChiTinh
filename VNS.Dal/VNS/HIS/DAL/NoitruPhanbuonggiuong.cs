using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000FF RID: 255
	[Serializable]
	public class NoitruPhanbuonggiuong : ActiveRecord<NoitruPhanbuonggiuong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002122 RID: 8482 RVA: 0x0007DB18 File Offset: 0x0007BD18
		public NoitruPhanbuonggiuong()
		{
			NoitruPhanbuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x0007DB37 File Offset: 0x0007BD37
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0007DB44 File Offset: 0x0007BD44
		public NoitruPhanbuonggiuong(bool useDatabaseDefaults)
		{
			NoitruPhanbuonggiuong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x0007DB76 File Offset: 0x0007BD76
		public NoitruPhanbuonggiuong(object keyID)
		{
			NoitruPhanbuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x0007DB96 File Offset: 0x0007BD96
		public NoitruPhanbuonggiuong(string columnName, object columnValue)
		{
			NoitruPhanbuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x0007DBB7 File Offset: 0x0007BDB7
		protected static void SetSQLProps()
		{
			NoitruPhanbuonggiuong.GetTableSchema();
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x0007DBC0 File Offset: 0x0007BDC0
		public static Query CreateQuery()
		{
			return new Query(NoitruPhanbuonggiuong.Schema);
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x0007DBDC File Offset: 0x0007BDDC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruPhanbuonggiuong>.BaseSchema == null)
				{
					NoitruPhanbuonggiuong.SetSQLProps();
				}
				return RecordBase<NoitruPhanbuonggiuong>.BaseSchema;
			}
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x0007DC08 File Offset: 0x0007BE08
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruPhanbuonggiuong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_phanbuonggiuong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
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
				tableColumn2.ColumnName = "id_benhnhan";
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
				tableColumn3.ColumnName = "id_khoachuyen";
				tableColumn3.DataType = DbType.Int32;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "trangthai_chuyen";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_khoanoitru";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "ma_luotkham";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 10;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_buong";
				tableColumn7.DataType = DbType.Int16;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_giuong";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "kieu_giuong";
				tableColumn9.DataType = DbType.Byte;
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
				tableColumn10.ColumnName = "trang_thai";
				tableColumn10.DataType = DbType.Byte;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "((0))";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_vaokhoa";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "(getdate())";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_ketthuc";
				tableColumn12.DataType = DbType.DateTime;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "id_bacsi_chidinh";
				tableColumn13.DataType = DbType.Int16;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguon_thanhtoan";
				tableColumn14.DataType = DbType.Byte;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "nguoi_tao";
				tableColumn15.DataType = DbType.AnsiString;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_tao";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "(getdate())";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nguoi_sua";
				tableColumn17.DataType = DbType.AnsiString;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ngay_sua";
				tableColumn18.DataType = DbType.DateTime;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "trangthai_huy";
				tableColumn19.DataType = DbType.Int32;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ngay_thanhtoan";
				tableColumn20.DataType = DbType.DateTime;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "trangthai_thanhtoan";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "((0))";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "duyet_bhyt";
				tableColumn22.DataType = DbType.Int32;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "noi_tru";
				tableColumn23.DataType = DbType.Int32;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "so_luong";
				tableColumn24.DataType = DbType.Int32;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "id_gia";
				tableColumn25.DataType = DbType.Int32;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "don_gia";
				tableColumn26.DataType = DbType.Decimal;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "tu_tuc";
				tableColumn27.DataType = DbType.Int32;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "id_thanhtoan";
				tableColumn28.DataType = DbType.Int32;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "id_khoa_ravien";
				tableColumn29.DataType = DbType.Int32;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "trangthai_ravien";
				tableColumn30.DataType = DbType.Int32;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "bhyt_chitra";
				tableColumn31.DataType = DbType.Decimal;
				tableColumn31.MaxLength = 0;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "bnhan_chitra";
				tableColumn32.DataType = DbType.Decimal;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "id_goi";
				tableColumn33.DataType = DbType.Int32;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "trong_goi";
				tableColumn34.DataType = DbType.Int32;
				tableColumn34.MaxLength = 0;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "id_nhanvien_phangiuong";
				tableColumn35.DataType = DbType.Int32;
				tableColumn35.MaxLength = 0;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ngay_phangiuong";
				tableColumn36.DataType = DbType.DateTime;
				tableColumn36.MaxLength = 0;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "nguoi_phangiuong";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 50;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "phu_thu";
				tableColumn38.DataType = DbType.Decimal;
				tableColumn38.MaxLength = 0;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "trangthai_xacnhan";
				tableColumn39.DataType = DbType.Int32;
				tableColumn39.MaxLength = 0;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ten_hienthi";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 200;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "gia_goc";
				tableColumn41.DataType = DbType.Decimal;
				tableColumn41.MaxLength = 0;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "id_kham";
				tableColumn42.DataType = DbType.Int32;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ID_BENH_LY";
				tableColumn43.DataType = DbType.Int32;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ID_LOAI_BG";
				tableColumn44.DataType = DbType.Int32;
				tableColumn44.MaxLength = 0;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "KIEU_THUE";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 50;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "PHU_THU_NGOAIGOI";
				tableColumn46.DataType = DbType.Decimal;
				tableColumn46.MaxLength = 0;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "id_chuyen";
				tableColumn47.DataType = DbType.Int32;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "STT";
				tableColumn48.DataType = DbType.Int32;
				tableColumn48.MaxLength = 0;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "cachtinh_soluong";
				tableColumn49.DataType = DbType.Byte;
				tableColumn49.MaxLength = 0;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				tableColumn49.DefaultSetting = "((0))";
				tableColumn49.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "cachtinh_gia";
				tableColumn50.DataType = DbType.Byte;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "((0))";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "soluong_gio";
				tableColumn51.DataType = DbType.Int32;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "trangthai_chotkhoa";
				tableColumn52.DataType = DbType.Byte;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				tableColumn52.DefaultSetting = "";
				tableColumn52.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "khoatonghop_chot";
				tableColumn53.DataType = DbType.Byte;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn54.DataType = DbType.Int64;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "mathe_bhyt";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 30;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				RecordBase<NoitruPhanbuonggiuong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_phanbuonggiuong", table);
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x0007F724 File Offset: 0x0007D924
		// (set) Token: 0x0600212C RID: 8492 RVA: 0x0007F741 File Offset: 0x0007D941
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(NoitruPhanbuonggiuong.Columns.Id);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.Id, value);
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x0007F758 File Offset: 0x0007D958
		// (set) Token: 0x0600212E RID: 8494 RVA: 0x0007F775 File Offset: 0x0007D975
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(NoitruPhanbuonggiuong.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x0007F78C File Offset: 0x0007D98C
		// (set) Token: 0x06002130 RID: 8496 RVA: 0x0007F7A9 File Offset: 0x0007D9A9
		[XmlAttribute("IdKhoachuyen")]
		[Bindable(true)]
		public int? IdKhoachuyen
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdKhoachuyen);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdKhoachuyen, value);
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06002131 RID: 8497 RVA: 0x0007F7C0 File Offset: 0x0007D9C0
		// (set) Token: 0x06002132 RID: 8498 RVA: 0x0007F7DD File Offset: 0x0007D9DD
		[Bindable(true)]
		[XmlAttribute("TrangthaiChuyen")]
		public short? TrangthaiChuyen
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruPhanbuonggiuong.Columns.TrangthaiChuyen);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TrangthaiChuyen, value);
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06002133 RID: 8499 RVA: 0x0007F7F4 File Offset: 0x0007D9F4
		// (set) Token: 0x06002134 RID: 8500 RVA: 0x0007F811 File Offset: 0x0007DA11
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public short IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short>(NoitruPhanbuonggiuong.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06002135 RID: 8501 RVA: 0x0007F828 File Offset: 0x0007DA28
		// (set) Token: 0x06002136 RID: 8502 RVA: 0x0007F845 File Offset: 0x0007DA45
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhanbuonggiuong.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06002137 RID: 8503 RVA: 0x0007F858 File Offset: 0x0007DA58
		// (set) Token: 0x06002138 RID: 8504 RVA: 0x0007F875 File Offset: 0x0007DA75
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public short? IdBuong
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruPhanbuonggiuong.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06002139 RID: 8505 RVA: 0x0007F88C File Offset: 0x0007DA8C
		// (set) Token: 0x0600213A RID: 8506 RVA: 0x0007F8A9 File Offset: 0x0007DAA9
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
		public short? IdGiuong
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruPhanbuonggiuong.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdGiuong, value);
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x0600213B RID: 8507 RVA: 0x0007F8C0 File Offset: 0x0007DAC0
		// (set) Token: 0x0600213C RID: 8508 RVA: 0x0007F8DD File Offset: 0x0007DADD
		[XmlAttribute("KieuGiuong")]
		[Bindable(true)]
		public byte? KieuGiuong
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhanbuonggiuong.Columns.KieuGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.KieuGiuong, value);
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x0007F8F4 File Offset: 0x0007DAF4
		// (set) Token: 0x0600213E RID: 8510 RVA: 0x0007F911 File Offset: 0x0007DB11
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(NoitruPhanbuonggiuong.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x0600213F RID: 8511 RVA: 0x0007F928 File Offset: 0x0007DB28
		// (set) Token: 0x06002140 RID: 8512 RVA: 0x0007F945 File Offset: 0x0007DB45
		[XmlAttribute("NgayVaokhoa")]
		[Bindable(true)]
		public DateTime NgayVaokhoa
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruPhanbuonggiuong.Columns.NgayVaokhoa);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NgayVaokhoa, value);
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x0007F95C File Offset: 0x0007DB5C
		// (set) Token: 0x06002142 RID: 8514 RVA: 0x0007F979 File Offset: 0x0007DB79
		[Bindable(true)]
		[XmlAttribute("NgayKetthuc")]
		public DateTime? NgayKetthuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhanbuonggiuong.Columns.NgayKetthuc);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NgayKetthuc, value);
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x0007F990 File Offset: 0x0007DB90
		// (set) Token: 0x06002144 RID: 8516 RVA: 0x0007F9AD File Offset: 0x0007DBAD
		[XmlAttribute("IdBacsiChidinh")]
		[Bindable(true)]
		public short? IdBacsiChidinh
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruPhanbuonggiuong.Columns.IdBacsiChidinh);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdBacsiChidinh, value);
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x0007F9C4 File Offset: 0x0007DBC4
		// (set) Token: 0x06002146 RID: 8518 RVA: 0x0007F9E1 File Offset: 0x0007DBE1
		[XmlAttribute("NguonThanhtoan")]
		[Bindable(true)]
		public byte? NguonThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhanbuonggiuong.Columns.NguonThanhtoan);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NguonThanhtoan, value);
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x0007F9F8 File Offset: 0x0007DBF8
		// (set) Token: 0x06002148 RID: 8520 RVA: 0x0007FA15 File Offset: 0x0007DC15
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhanbuonggiuong.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x0007FA28 File Offset: 0x0007DC28
		// (set) Token: 0x0600214A RID: 8522 RVA: 0x0007FA45 File Offset: 0x0007DC45
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(NoitruPhanbuonggiuong.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x0007FA5C File Offset: 0x0007DC5C
		// (set) Token: 0x0600214C RID: 8524 RVA: 0x0007FA79 File Offset: 0x0007DC79
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhanbuonggiuong.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x0007FA8C File Offset: 0x0007DC8C
		// (set) Token: 0x0600214E RID: 8526 RVA: 0x0007FAA9 File Offset: 0x0007DCA9
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhanbuonggiuong.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x0007FAC0 File Offset: 0x0007DCC0
		// (set) Token: 0x06002150 RID: 8528 RVA: 0x0007FADD File Offset: 0x0007DCDD
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
		public int? TrangthaiHuy
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.TrangthaiHuy);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TrangthaiHuy, value);
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x0007FAF4 File Offset: 0x0007DCF4
		// (set) Token: 0x06002152 RID: 8530 RVA: 0x0007FB11 File Offset: 0x0007DD11
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhanbuonggiuong.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x0007FB28 File Offset: 0x0007DD28
		// (set) Token: 0x06002154 RID: 8532 RVA: 0x0007FB45 File Offset: 0x0007DD45
		[XmlAttribute("TrangthaiThanhtoan")]
		[Bindable(true)]
		public int? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x0007FB5C File Offset: 0x0007DD5C
		// (set) Token: 0x06002156 RID: 8534 RVA: 0x0007FB79 File Offset: 0x0007DD79
		[Bindable(true)]
		[XmlAttribute("DuyetBhyt")]
		public int? DuyetBhyt
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.DuyetBhyt);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.DuyetBhyt, value);
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x0007FB90 File Offset: 0x0007DD90
		// (set) Token: 0x06002158 RID: 8536 RVA: 0x0007FBAD File Offset: 0x0007DDAD
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
		public int? NoiTru
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x0007FBC4 File Offset: 0x0007DDC4
		// (set) Token: 0x0600215A RID: 8538 RVA: 0x0007FBE1 File Offset: 0x0007DDE1
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int? SoLuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.SoLuong, value);
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x0007FBF8 File Offset: 0x0007DDF8
		// (set) Token: 0x0600215C RID: 8540 RVA: 0x0007FC15 File Offset: 0x0007DE15
		[Bindable(true)]
		[XmlAttribute("IdGia")]
		public int? IdGia
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdGia);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdGia, value);
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x0007FC2C File Offset: 0x0007DE2C
		// (set) Token: 0x0600215E RID: 8542 RVA: 0x0007FC49 File Offset: 0x0007DE49
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruPhanbuonggiuong.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.DonGia, value);
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x0007FC60 File Offset: 0x0007DE60
		// (set) Token: 0x06002160 RID: 8544 RVA: 0x0007FC7D File Offset: 0x0007DE7D
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public int? TuTuc
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TuTuc, value);
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x0007FC94 File Offset: 0x0007DE94
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x0007FCB1 File Offset: 0x0007DEB1
		[XmlAttribute("IdThanhtoan")]
		[Bindable(true)]
		public int? IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x0007FCC8 File Offset: 0x0007DEC8
		// (set) Token: 0x06002164 RID: 8548 RVA: 0x0007FCE5 File Offset: 0x0007DEE5
		[Bindable(true)]
		[XmlAttribute("IdKhoaRavien")]
		public int? IdKhoaRavien
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdKhoaRavien);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdKhoaRavien, value);
			}
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x0007FCFC File Offset: 0x0007DEFC
		// (set) Token: 0x06002166 RID: 8550 RVA: 0x0007FD19 File Offset: 0x0007DF19
		[Bindable(true)]
		[XmlAttribute("TrangthaiRavien")]
		public int? TrangthaiRavien
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.TrangthaiRavien);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TrangthaiRavien, value);
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x0007FD30 File Offset: 0x0007DF30
		// (set) Token: 0x06002168 RID: 8552 RVA: 0x0007FD4D File Offset: 0x0007DF4D
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
		public decimal? BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruPhanbuonggiuong.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x0007FD64 File Offset: 0x0007DF64
		// (set) Token: 0x0600216A RID: 8554 RVA: 0x0007FD81 File Offset: 0x0007DF81
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal? BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruPhanbuonggiuong.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x0007FD98 File Offset: 0x0007DF98
		// (set) Token: 0x0600216C RID: 8556 RVA: 0x0007FDB5 File Offset: 0x0007DFB5
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdGoi, value);
			}
		}

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x0007FDCC File Offset: 0x0007DFCC
		// (set) Token: 0x0600216E RID: 8558 RVA: 0x0007FDE9 File Offset: 0x0007DFE9
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public int? TrongGoi
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TrongGoi, value);
			}
		}

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x0007FE00 File Offset: 0x0007E000
		// (set) Token: 0x06002170 RID: 8560 RVA: 0x0007FE1D File Offset: 0x0007E01D
		[Bindable(true)]
		[XmlAttribute("IdNhanvienPhangiuong")]
		public int? IdNhanvienPhangiuong
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdNhanvienPhangiuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdNhanvienPhangiuong, value);
			}
		}

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x0007FE34 File Offset: 0x0007E034
		// (set) Token: 0x06002172 RID: 8562 RVA: 0x0007FE51 File Offset: 0x0007E051
		[Bindable(true)]
		[XmlAttribute("NgayPhangiuong")]
		public DateTime? NgayPhangiuong
		{
			get
			{
				return base.GetColumnValue<DateTime?>(NoitruPhanbuonggiuong.Columns.NgayPhangiuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NgayPhangiuong, value);
			}
		}

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06002173 RID: 8563 RVA: 0x0007FE68 File Offset: 0x0007E068
		// (set) Token: 0x06002174 RID: 8564 RVA: 0x0007FE85 File Offset: 0x0007E085
		[XmlAttribute("NguoiPhangiuong")]
		[Bindable(true)]
		public string NguoiPhangiuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhanbuonggiuong.Columns.NguoiPhangiuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.NguoiPhangiuong, value);
			}
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06002175 RID: 8565 RVA: 0x0007FE98 File Offset: 0x0007E098
		// (set) Token: 0x06002176 RID: 8566 RVA: 0x0007FEB5 File Offset: 0x0007E0B5
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruPhanbuonggiuong.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x0007FECC File Offset: 0x0007E0CC
		// (set) Token: 0x06002178 RID: 8568 RVA: 0x0007FEE9 File Offset: 0x0007E0E9
		[Bindable(true)]
		[XmlAttribute("TrangthaiXacnhan")]
		public int? TrangthaiXacnhan
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.TrangthaiXacnhan);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TrangthaiXacnhan, value);
			}
		}

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06002179 RID: 8569 RVA: 0x0007FF00 File Offset: 0x0007E100
		// (set) Token: 0x0600217A RID: 8570 RVA: 0x0007FF1D File Offset: 0x0007E11D
		[Bindable(true)]
		[XmlAttribute("TenHienthi")]
		public string TenHienthi
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhanbuonggiuong.Columns.TenHienthi);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TenHienthi, value);
			}
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x0007FF30 File Offset: 0x0007E130
		// (set) Token: 0x0600217C RID: 8572 RVA: 0x0007FF4D File Offset: 0x0007E14D
		[XmlAttribute("GiaGoc")]
		[Bindable(true)]
		public decimal? GiaGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruPhanbuonggiuong.Columns.GiaGoc);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.GiaGoc, value);
			}
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x0007FF64 File Offset: 0x0007E164
		// (set) Token: 0x0600217E RID: 8574 RVA: 0x0007FF81 File Offset: 0x0007E181
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public int? IdKham
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdKham, value);
			}
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x0007FF98 File Offset: 0x0007E198
		// (set) Token: 0x06002180 RID: 8576 RVA: 0x0007FFB5 File Offset: 0x0007E1B5
		[Bindable(true)]
		[XmlAttribute("IdBenhLy")]
		public int? IdBenhLy
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdBenhLy);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdBenhLy, value);
			}
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x0007FFCC File Offset: 0x0007E1CC
		// (set) Token: 0x06002182 RID: 8578 RVA: 0x0007FFE9 File Offset: 0x0007E1E9
		[Bindable(true)]
		[XmlAttribute("IdLoaiBg")]
		public int? IdLoaiBg
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdLoaiBg);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdLoaiBg, value);
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x00080000 File Offset: 0x0007E200
		// (set) Token: 0x06002184 RID: 8580 RVA: 0x0008001D File Offset: 0x0007E21D
		[XmlAttribute("KieuThue")]
		[Bindable(true)]
		public string KieuThue
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhanbuonggiuong.Columns.KieuThue);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.KieuThue, value);
			}
		}

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x00080030 File Offset: 0x0007E230
		// (set) Token: 0x06002186 RID: 8582 RVA: 0x0008004D File Offset: 0x0007E24D
		[XmlAttribute("PhuThuNgoaigoi")]
		[Bindable(true)]
		public decimal? PhuThuNgoaigoi
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruPhanbuonggiuong.Columns.PhuThuNgoaigoi);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.PhuThuNgoaigoi, value);
			}
		}

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x00080064 File Offset: 0x0007E264
		// (set) Token: 0x06002188 RID: 8584 RVA: 0x00080081 File Offset: 0x0007E281
		[XmlAttribute("IdChuyen")]
		[Bindable(true)]
		public int? IdChuyen
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.IdChuyen);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdChuyen, value);
			}
		}

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06002189 RID: 8585 RVA: 0x00080098 File Offset: 0x0007E298
		// (set) Token: 0x0600218A RID: 8586 RVA: 0x000800B5 File Offset: 0x0007E2B5
		[Bindable(true)]
		[XmlAttribute("Stt")]
		public int? Stt
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.Stt, value);
			}
		}

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x000800CC File Offset: 0x0007E2CC
		// (set) Token: 0x0600218C RID: 8588 RVA: 0x000800E9 File Offset: 0x0007E2E9
		[XmlAttribute("CachtinhSoluong")]
		[Bindable(true)]
		public byte? CachtinhSoluong
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhanbuonggiuong.Columns.CachtinhSoluong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.CachtinhSoluong, value);
			}
		}

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x00080100 File Offset: 0x0007E300
		// (set) Token: 0x0600218E RID: 8590 RVA: 0x0008011D File Offset: 0x0007E31D
		[Bindable(true)]
		[XmlAttribute("CachtinhGia")]
		public byte? CachtinhGia
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhanbuonggiuong.Columns.CachtinhGia);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.CachtinhGia, value);
			}
		}

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x00080134 File Offset: 0x0007E334
		// (set) Token: 0x06002190 RID: 8592 RVA: 0x00080151 File Offset: 0x0007E351
		[XmlAttribute("SoluongGio")]
		[Bindable(true)]
		public int? SoluongGio
		{
			get
			{
				return base.GetColumnValue<int?>(NoitruPhanbuonggiuong.Columns.SoluongGio);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.SoluongGio, value);
			}
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x00080168 File Offset: 0x0007E368
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x00080185 File Offset: 0x0007E385
		[Bindable(true)]
		[XmlAttribute("TrangthaiChotkhoa")]
		public byte? TrangthaiChotkhoa
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhanbuonggiuong.Columns.TrangthaiChotkhoa);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.TrangthaiChotkhoa, value);
			}
		}

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x0008019C File Offset: 0x0007E39C
		// (set) Token: 0x06002194 RID: 8596 RVA: 0x000801B9 File Offset: 0x0007E3B9
		[Bindable(true)]
		[XmlAttribute("KhoatonghopChot")]
		public byte? KhoatonghopChot
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhanbuonggiuong.Columns.KhoatonghopChot);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.KhoatonghopChot, value);
			}
		}

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x000801D0 File Offset: 0x0007E3D0
		// (set) Token: 0x06002196 RID: 8598 RVA: 0x000801ED File Offset: 0x0007E3ED
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(NoitruPhanbuonggiuong.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x00080204 File Offset: 0x0007E404
		// (set) Token: 0x06002198 RID: 8600 RVA: 0x00080221 File Offset: 0x0007E421
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(NoitruPhanbuonggiuong.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x00080234 File Offset: 0x0007E434
		public static void Insert(long varIdBenhnhan, int? varIdKhoachuyen, short? varTrangthaiChuyen, short varIdKhoanoitru, string varMaLuotkham, short? varIdBuong, short? varIdGiuong, byte? varKieuGiuong, byte varTrangThai, DateTime varNgayVaokhoa, DateTime? varNgayKetthuc, short? varIdBacsiChidinh, byte? varNguonThanhtoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varTrangthaiHuy, DateTime? varNgayThanhtoan, int? varTrangthaiThanhtoan, int? varDuyetBhyt, int? varNoiTru, int? varSoLuong, int? varIdGia, decimal? varDonGia, int? varTuTuc, int? varIdThanhtoan, int? varIdKhoaRavien, int? varTrangthaiRavien, decimal? varBhytChitra, decimal? varBnhanChitra, int? varIdGoi, int? varTrongGoi, int? varIdNhanvienPhangiuong, DateTime? varNgayPhangiuong, string varNguoiPhangiuong, decimal? varPhuThu, int? varTrangthaiXacnhan, string varTenHienthi, decimal? varGiaGoc, int? varIdKham, int? varIdBenhLy, int? varIdLoaiBg, string varKieuThue, decimal? varPhuThuNgoaigoi, int? varIdChuyen, int? varStt, byte? varCachtinhSoluong, byte? varCachtinhGia, int? varSoluongGio, byte? varTrangthaiChotkhoa, byte? varKhoatonghopChot, long? varIdLichsuDoituongKcb, string varMatheBhyt)
		{
			NoitruPhanbuonggiuong noitruPhanbuonggiuong = new NoitruPhanbuonggiuong();
			noitruPhanbuonggiuong.IdBenhnhan = varIdBenhnhan;
			noitruPhanbuonggiuong.IdKhoachuyen = varIdKhoachuyen;
			noitruPhanbuonggiuong.TrangthaiChuyen = varTrangthaiChuyen;
			noitruPhanbuonggiuong.IdKhoanoitru = varIdKhoanoitru;
			noitruPhanbuonggiuong.MaLuotkham = varMaLuotkham;
			noitruPhanbuonggiuong.IdBuong = varIdBuong;
			noitruPhanbuonggiuong.IdGiuong = varIdGiuong;
			noitruPhanbuonggiuong.KieuGiuong = varKieuGiuong;
			noitruPhanbuonggiuong.TrangThai = varTrangThai;
			noitruPhanbuonggiuong.NgayVaokhoa = varNgayVaokhoa;
			noitruPhanbuonggiuong.NgayKetthuc = varNgayKetthuc;
			noitruPhanbuonggiuong.IdBacsiChidinh = varIdBacsiChidinh;
			noitruPhanbuonggiuong.NguonThanhtoan = varNguonThanhtoan;
			noitruPhanbuonggiuong.NguoiTao = varNguoiTao;
			noitruPhanbuonggiuong.NgayTao = varNgayTao;
			noitruPhanbuonggiuong.NguoiSua = varNguoiSua;
			noitruPhanbuonggiuong.NgaySua = varNgaySua;
			noitruPhanbuonggiuong.TrangthaiHuy = varTrangthaiHuy;
			noitruPhanbuonggiuong.NgayThanhtoan = varNgayThanhtoan;
			noitruPhanbuonggiuong.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			noitruPhanbuonggiuong.DuyetBhyt = varDuyetBhyt;
			noitruPhanbuonggiuong.NoiTru = varNoiTru;
			noitruPhanbuonggiuong.SoLuong = varSoLuong;
			noitruPhanbuonggiuong.IdGia = varIdGia;
			noitruPhanbuonggiuong.DonGia = varDonGia;
			noitruPhanbuonggiuong.TuTuc = varTuTuc;
			noitruPhanbuonggiuong.IdThanhtoan = varIdThanhtoan;
			noitruPhanbuonggiuong.IdKhoaRavien = varIdKhoaRavien;
			noitruPhanbuonggiuong.TrangthaiRavien = varTrangthaiRavien;
			noitruPhanbuonggiuong.BhytChitra = varBhytChitra;
			noitruPhanbuonggiuong.BnhanChitra = varBnhanChitra;
			noitruPhanbuonggiuong.IdGoi = varIdGoi;
			noitruPhanbuonggiuong.TrongGoi = varTrongGoi;
			noitruPhanbuonggiuong.IdNhanvienPhangiuong = varIdNhanvienPhangiuong;
			noitruPhanbuonggiuong.NgayPhangiuong = varNgayPhangiuong;
			noitruPhanbuonggiuong.NguoiPhangiuong = varNguoiPhangiuong;
			noitruPhanbuonggiuong.PhuThu = varPhuThu;
			noitruPhanbuonggiuong.TrangthaiXacnhan = varTrangthaiXacnhan;
			noitruPhanbuonggiuong.TenHienthi = varTenHienthi;
			noitruPhanbuonggiuong.GiaGoc = varGiaGoc;
			noitruPhanbuonggiuong.IdKham = varIdKham;
			noitruPhanbuonggiuong.IdBenhLy = varIdBenhLy;
			noitruPhanbuonggiuong.IdLoaiBg = varIdLoaiBg;
			noitruPhanbuonggiuong.KieuThue = varKieuThue;
			noitruPhanbuonggiuong.PhuThuNgoaigoi = varPhuThuNgoaigoi;
			noitruPhanbuonggiuong.IdChuyen = varIdChuyen;
			noitruPhanbuonggiuong.Stt = varStt;
			noitruPhanbuonggiuong.CachtinhSoluong = varCachtinhSoluong;
			noitruPhanbuonggiuong.CachtinhGia = varCachtinhGia;
			noitruPhanbuonggiuong.SoluongGio = varSoluongGio;
			noitruPhanbuonggiuong.TrangthaiChotkhoa = varTrangthaiChotkhoa;
			noitruPhanbuonggiuong.KhoatonghopChot = varKhoatonghopChot;
			noitruPhanbuonggiuong.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			noitruPhanbuonggiuong.MatheBhyt = varMatheBhyt;
			if (HttpContext.Current != null)
			{
				noitruPhanbuonggiuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhanbuonggiuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x0008046C File Offset: 0x0007E66C
		public static void Update(long varId, long varIdBenhnhan, int? varIdKhoachuyen, short? varTrangthaiChuyen, short varIdKhoanoitru, string varMaLuotkham, short? varIdBuong, short? varIdGiuong, byte? varKieuGiuong, byte varTrangThai, DateTime varNgayVaokhoa, DateTime? varNgayKetthuc, short? varIdBacsiChidinh, byte? varNguonThanhtoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varTrangthaiHuy, DateTime? varNgayThanhtoan, int? varTrangthaiThanhtoan, int? varDuyetBhyt, int? varNoiTru, int? varSoLuong, int? varIdGia, decimal? varDonGia, int? varTuTuc, int? varIdThanhtoan, int? varIdKhoaRavien, int? varTrangthaiRavien, decimal? varBhytChitra, decimal? varBnhanChitra, int? varIdGoi, int? varTrongGoi, int? varIdNhanvienPhangiuong, DateTime? varNgayPhangiuong, string varNguoiPhangiuong, decimal? varPhuThu, int? varTrangthaiXacnhan, string varTenHienthi, decimal? varGiaGoc, int? varIdKham, int? varIdBenhLy, int? varIdLoaiBg, string varKieuThue, decimal? varPhuThuNgoaigoi, int? varIdChuyen, int? varStt, byte? varCachtinhSoluong, byte? varCachtinhGia, int? varSoluongGio, byte? varTrangthaiChotkhoa, byte? varKhoatonghopChot, long? varIdLichsuDoituongKcb, string varMatheBhyt)
		{
			NoitruPhanbuonggiuong noitruPhanbuonggiuong = new NoitruPhanbuonggiuong();
			noitruPhanbuonggiuong.Id = varId;
			noitruPhanbuonggiuong.IdBenhnhan = varIdBenhnhan;
			noitruPhanbuonggiuong.IdKhoachuyen = varIdKhoachuyen;
			noitruPhanbuonggiuong.TrangthaiChuyen = varTrangthaiChuyen;
			noitruPhanbuonggiuong.IdKhoanoitru = varIdKhoanoitru;
			noitruPhanbuonggiuong.MaLuotkham = varMaLuotkham;
			noitruPhanbuonggiuong.IdBuong = varIdBuong;
			noitruPhanbuonggiuong.IdGiuong = varIdGiuong;
			noitruPhanbuonggiuong.KieuGiuong = varKieuGiuong;
			noitruPhanbuonggiuong.TrangThai = varTrangThai;
			noitruPhanbuonggiuong.NgayVaokhoa = varNgayVaokhoa;
			noitruPhanbuonggiuong.NgayKetthuc = varNgayKetthuc;
			noitruPhanbuonggiuong.IdBacsiChidinh = varIdBacsiChidinh;
			noitruPhanbuonggiuong.NguonThanhtoan = varNguonThanhtoan;
			noitruPhanbuonggiuong.NguoiTao = varNguoiTao;
			noitruPhanbuonggiuong.NgayTao = varNgayTao;
			noitruPhanbuonggiuong.NguoiSua = varNguoiSua;
			noitruPhanbuonggiuong.NgaySua = varNgaySua;
			noitruPhanbuonggiuong.TrangthaiHuy = varTrangthaiHuy;
			noitruPhanbuonggiuong.NgayThanhtoan = varNgayThanhtoan;
			noitruPhanbuonggiuong.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			noitruPhanbuonggiuong.DuyetBhyt = varDuyetBhyt;
			noitruPhanbuonggiuong.NoiTru = varNoiTru;
			noitruPhanbuonggiuong.SoLuong = varSoLuong;
			noitruPhanbuonggiuong.IdGia = varIdGia;
			noitruPhanbuonggiuong.DonGia = varDonGia;
			noitruPhanbuonggiuong.TuTuc = varTuTuc;
			noitruPhanbuonggiuong.IdThanhtoan = varIdThanhtoan;
			noitruPhanbuonggiuong.IdKhoaRavien = varIdKhoaRavien;
			noitruPhanbuonggiuong.TrangthaiRavien = varTrangthaiRavien;
			noitruPhanbuonggiuong.BhytChitra = varBhytChitra;
			noitruPhanbuonggiuong.BnhanChitra = varBnhanChitra;
			noitruPhanbuonggiuong.IdGoi = varIdGoi;
			noitruPhanbuonggiuong.TrongGoi = varTrongGoi;
			noitruPhanbuonggiuong.IdNhanvienPhangiuong = varIdNhanvienPhangiuong;
			noitruPhanbuonggiuong.NgayPhangiuong = varNgayPhangiuong;
			noitruPhanbuonggiuong.NguoiPhangiuong = varNguoiPhangiuong;
			noitruPhanbuonggiuong.PhuThu = varPhuThu;
			noitruPhanbuonggiuong.TrangthaiXacnhan = varTrangthaiXacnhan;
			noitruPhanbuonggiuong.TenHienthi = varTenHienthi;
			noitruPhanbuonggiuong.GiaGoc = varGiaGoc;
			noitruPhanbuonggiuong.IdKham = varIdKham;
			noitruPhanbuonggiuong.IdBenhLy = varIdBenhLy;
			noitruPhanbuonggiuong.IdLoaiBg = varIdLoaiBg;
			noitruPhanbuonggiuong.KieuThue = varKieuThue;
			noitruPhanbuonggiuong.PhuThuNgoaigoi = varPhuThuNgoaigoi;
			noitruPhanbuonggiuong.IdChuyen = varIdChuyen;
			noitruPhanbuonggiuong.Stt = varStt;
			noitruPhanbuonggiuong.CachtinhSoluong = varCachtinhSoluong;
			noitruPhanbuonggiuong.CachtinhGia = varCachtinhGia;
			noitruPhanbuonggiuong.SoluongGio = varSoluongGio;
			noitruPhanbuonggiuong.TrangthaiChotkhoa = varTrangthaiChotkhoa;
			noitruPhanbuonggiuong.KhoatonghopChot = varKhoatonghopChot;
			noitruPhanbuonggiuong.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			noitruPhanbuonggiuong.MatheBhyt = varMatheBhyt;
			noitruPhanbuonggiuong.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruPhanbuonggiuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhanbuonggiuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x000806B4 File Offset: 0x0007E8B4
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[0];
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x000806D8 File Offset: 0x0007E8D8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[1];
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x000806FC File Offset: 0x0007E8FC
		public static TableSchema.TableColumn IdKhoachuyenColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[2];
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x0600219E RID: 8606 RVA: 0x00080720 File Offset: 0x0007E920
		public static TableSchema.TableColumn TrangthaiChuyenColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[3];
			}
		}

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x00080744 File Offset: 0x0007E944
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[4];
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x060021A0 RID: 8608 RVA: 0x00080768 File Offset: 0x0007E968
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[5];
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x060021A1 RID: 8609 RVA: 0x0008078C File Offset: 0x0007E98C
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[6];
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x060021A2 RID: 8610 RVA: 0x000807B0 File Offset: 0x0007E9B0
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[7];
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x000807D4 File Offset: 0x0007E9D4
		public static TableSchema.TableColumn KieuGiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[8];
			}
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x000807F8 File Offset: 0x0007E9F8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[9];
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x0008081C File Offset: 0x0007EA1C
		public static TableSchema.TableColumn NgayVaokhoaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[10];
			}
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x060021A6 RID: 8614 RVA: 0x00080840 File Offset: 0x0007EA40
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[11];
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x00080864 File Offset: 0x0007EA64
		public static TableSchema.TableColumn IdBacsiChidinhColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[12];
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x00080888 File Offset: 0x0007EA88
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[13];
			}
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x000808AC File Offset: 0x0007EAAC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[14];
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x000808D0 File Offset: 0x0007EAD0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[15];
			}
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x060021AB RID: 8619 RVA: 0x000808F4 File Offset: 0x0007EAF4
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[16];
			}
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x00080918 File Offset: 0x0007EB18
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[17];
			}
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x060021AD RID: 8621 RVA: 0x0008093C File Offset: 0x0007EB3C
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[18];
			}
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x00080960 File Offset: 0x0007EB60
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[19];
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x060021AF RID: 8623 RVA: 0x00080984 File Offset: 0x0007EB84
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[20];
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x000809A8 File Offset: 0x0007EBA8
		public static TableSchema.TableColumn DuyetBhytColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[21];
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x060021B1 RID: 8625 RVA: 0x000809CC File Offset: 0x0007EBCC
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[22];
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x060021B2 RID: 8626 RVA: 0x000809F0 File Offset: 0x0007EBF0
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[23];
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x060021B3 RID: 8627 RVA: 0x00080A14 File Offset: 0x0007EC14
		public static TableSchema.TableColumn IdGiaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[24];
			}
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x060021B4 RID: 8628 RVA: 0x00080A38 File Offset: 0x0007EC38
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[25];
			}
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x00080A5C File Offset: 0x0007EC5C
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[26];
			}
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x060021B6 RID: 8630 RVA: 0x00080A80 File Offset: 0x0007EC80
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[27];
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x060021B7 RID: 8631 RVA: 0x00080AA4 File Offset: 0x0007ECA4
		public static TableSchema.TableColumn IdKhoaRavienColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[28];
			}
		}

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x060021B8 RID: 8632 RVA: 0x00080AC8 File Offset: 0x0007ECC8
		public static TableSchema.TableColumn TrangthaiRavienColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[29];
			}
		}

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x060021B9 RID: 8633 RVA: 0x00080AEC File Offset: 0x0007ECEC
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[30];
			}
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x00080B10 File Offset: 0x0007ED10
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[31];
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x060021BB RID: 8635 RVA: 0x00080B34 File Offset: 0x0007ED34
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[32];
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x00080B58 File Offset: 0x0007ED58
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[33];
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x060021BD RID: 8637 RVA: 0x00080B7C File Offset: 0x0007ED7C
		public static TableSchema.TableColumn IdNhanvienPhangiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[34];
			}
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x00080BA0 File Offset: 0x0007EDA0
		public static TableSchema.TableColumn NgayPhangiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[35];
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x060021BF RID: 8639 RVA: 0x00080BC4 File Offset: 0x0007EDC4
		public static TableSchema.TableColumn NguoiPhangiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[36];
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x00080BE8 File Offset: 0x0007EDE8
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[37];
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x00080C0C File Offset: 0x0007EE0C
		public static TableSchema.TableColumn TrangthaiXacnhanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[38];
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x00080C30 File Offset: 0x0007EE30
		public static TableSchema.TableColumn TenHienthiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[39];
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x060021C3 RID: 8643 RVA: 0x00080C54 File Offset: 0x0007EE54
		public static TableSchema.TableColumn GiaGocColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[40];
			}
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x00080C78 File Offset: 0x0007EE78
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[41];
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x060021C5 RID: 8645 RVA: 0x00080C9C File Offset: 0x0007EE9C
		public static TableSchema.TableColumn IdBenhLyColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[42];
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x060021C6 RID: 8646 RVA: 0x00080CC0 File Offset: 0x0007EEC0
		public static TableSchema.TableColumn IdLoaiBgColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[43];
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x060021C7 RID: 8647 RVA: 0x00080CE4 File Offset: 0x0007EEE4
		public static TableSchema.TableColumn KieuThueColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[44];
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x060021C8 RID: 8648 RVA: 0x00080D08 File Offset: 0x0007EF08
		public static TableSchema.TableColumn PhuThuNgoaigoiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[45];
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x060021C9 RID: 8649 RVA: 0x00080D2C File Offset: 0x0007EF2C
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[46];
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x00080D50 File Offset: 0x0007EF50
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[47];
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x060021CB RID: 8651 RVA: 0x00080D74 File Offset: 0x0007EF74
		public static TableSchema.TableColumn CachtinhSoluongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[48];
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x060021CC RID: 8652 RVA: 0x00080D98 File Offset: 0x0007EF98
		public static TableSchema.TableColumn CachtinhGiaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[49];
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x060021CD RID: 8653 RVA: 0x00080DBC File Offset: 0x0007EFBC
		public static TableSchema.TableColumn SoluongGioColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[50];
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x00080DE0 File Offset: 0x0007EFE0
		public static TableSchema.TableColumn TrangthaiChotkhoaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[51];
			}
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x00080E04 File Offset: 0x0007F004
		public static TableSchema.TableColumn KhoatonghopChotColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[52];
			}
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x00080E28 File Offset: 0x0007F028
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[53];
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x060021D1 RID: 8657 RVA: 0x00080E4C File Offset: 0x0007F04C
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[54];
			}
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x00080E70 File Offset: 0x0007F070
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x00080E88 File Offset: 0x0007F088
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x00080EA0 File Offset: 0x0007F0A0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x00080EA8 File Offset: 0x0007F0A8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x00080EB1 File Offset: 0x0007F0B1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x00080EBA File Offset: 0x0007F0BA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x00080EC4 File Offset: 0x0007F0C4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x00080EDC File Offset: 0x0007F0DC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x00080EF4 File Offset: 0x0007F0F4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x00080F0C File Offset: 0x0007F10C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x00080F24 File Offset: 0x0007F124
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x00080F3C File Offset: 0x0007F13C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x00080F53 File Offset: 0x0007F153
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x00080F5B File Offset: 0x0007F15B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x00080F63 File Offset: 0x0007F163
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x00080F6C File Offset: 0x0007F16C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x00080F84 File Offset: 0x0007F184
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x00080F9C File Offset: 0x0007F19C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x00080FB4 File Offset: 0x0007F1B4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x00080FCB File Offset: 0x0007F1CB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x00080FD8 File Offset: 0x0007F1D8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x00080FF0 File Offset: 0x0007F1F0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x00081008 File Offset: 0x0007F208
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x00081020 File Offset: 0x0007F220
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x00081038 File Offset: 0x0007F238
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x00081050 File Offset: 0x0007F250
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x0008105C File Offset: 0x0007F25C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x00081073 File Offset: 0x0007F273
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x0008107C File Offset: 0x0007F27C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x00081088 File Offset: 0x0007F288
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x0008109F File Offset: 0x0007F29F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x000810A7 File Offset: 0x0007F2A7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x000810AF File Offset: 0x0007F2AF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x000810B8 File Offset: 0x0007F2B8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x000810CF File Offset: 0x0007F2CF
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x000810D8 File Offset: 0x0007F2D8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x000810EF File Offset: 0x0007F2EF
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000810F8 File Offset: 0x0007F2F8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x00081110 File Offset: 0x0007F310
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x00081128 File Offset: 0x0007F328
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000100 RID: 256
		public struct Columns
		{
			// Token: 0x040006F5 RID: 1781
			public static string Id = "id";

			// Token: 0x040006F6 RID: 1782
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040006F7 RID: 1783
			public static string IdKhoachuyen = "id_khoachuyen";

			// Token: 0x040006F8 RID: 1784
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x040006F9 RID: 1785
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x040006FA RID: 1786
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040006FB RID: 1787
			public static string IdBuong = "id_buong";

			// Token: 0x040006FC RID: 1788
			public static string IdGiuong = "id_giuong";

			// Token: 0x040006FD RID: 1789
			public static string KieuGiuong = "kieu_giuong";

			// Token: 0x040006FE RID: 1790
			public static string TrangThai = "trang_thai";

			// Token: 0x040006FF RID: 1791
			public static string NgayVaokhoa = "ngay_vaokhoa";

			// Token: 0x04000700 RID: 1792
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000701 RID: 1793
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x04000702 RID: 1794
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x04000703 RID: 1795
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000704 RID: 1796
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000705 RID: 1797
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000706 RID: 1798
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000707 RID: 1799
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000708 RID: 1800
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000709 RID: 1801
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x0400070A RID: 1802
			public static string DuyetBhyt = "duyet_bhyt";

			// Token: 0x0400070B RID: 1803
			public static string NoiTru = "noi_tru";

			// Token: 0x0400070C RID: 1804
			public static string SoLuong = "so_luong";

			// Token: 0x0400070D RID: 1805
			public static string IdGia = "id_gia";

			// Token: 0x0400070E RID: 1806
			public static string DonGia = "don_gia";

			// Token: 0x0400070F RID: 1807
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000710 RID: 1808
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000711 RID: 1809
			public static string IdKhoaRavien = "id_khoa_ravien";

			// Token: 0x04000712 RID: 1810
			public static string TrangthaiRavien = "trangthai_ravien";

			// Token: 0x04000713 RID: 1811
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000714 RID: 1812
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000715 RID: 1813
			public static string IdGoi = "id_goi";

			// Token: 0x04000716 RID: 1814
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000717 RID: 1815
			public static string IdNhanvienPhangiuong = "id_nhanvien_phangiuong";

			// Token: 0x04000718 RID: 1816
			public static string NgayPhangiuong = "ngay_phangiuong";

			// Token: 0x04000719 RID: 1817
			public static string NguoiPhangiuong = "nguoi_phangiuong";

			// Token: 0x0400071A RID: 1818
			public static string PhuThu = "phu_thu";

			// Token: 0x0400071B RID: 1819
			public static string TrangthaiXacnhan = "trangthai_xacnhan";

			// Token: 0x0400071C RID: 1820
			public static string TenHienthi = "ten_hienthi";

			// Token: 0x0400071D RID: 1821
			public static string GiaGoc = "gia_goc";

			// Token: 0x0400071E RID: 1822
			public static string IdKham = "id_kham";

			// Token: 0x0400071F RID: 1823
			public static string IdBenhLy = "ID_BENH_LY";

			// Token: 0x04000720 RID: 1824
			public static string IdLoaiBg = "ID_LOAI_BG";

			// Token: 0x04000721 RID: 1825
			public static string KieuThue = "KIEU_THUE";

			// Token: 0x04000722 RID: 1826
			public static string PhuThuNgoaigoi = "PHU_THU_NGOAIGOI";

			// Token: 0x04000723 RID: 1827
			public static string IdChuyen = "id_chuyen";

			// Token: 0x04000724 RID: 1828
			public static string Stt = "STT";

			// Token: 0x04000725 RID: 1829
			public static string CachtinhSoluong = "cachtinh_soluong";

			// Token: 0x04000726 RID: 1830
			public static string CachtinhGia = "cachtinh_gia";

			// Token: 0x04000727 RID: 1831
			public static string SoluongGio = "soluong_gio";

			// Token: 0x04000728 RID: 1832
			public static string TrangthaiChotkhoa = "trangthai_chotkhoa";

			// Token: 0x04000729 RID: 1833
			public static string KhoatonghopChot = "khoatonghop_chot";

			// Token: 0x0400072A RID: 1834
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x0400072B RID: 1835
			public static string MatheBhyt = "mathe_bhyt";
		}
	}
}
