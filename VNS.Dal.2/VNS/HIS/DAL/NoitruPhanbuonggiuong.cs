using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000187 RID: 391
	[Serializable]
	public class NoitruPhanbuonggiuong : ActiveRecord<NoitruPhanbuonggiuong>, IActiveRecord, IRecordBase
	{
		// Token: 0x060034A7 RID: 13479 RVA: 0x000C86CC File Offset: 0x000C68CC
		public NoitruPhanbuonggiuong()
		{
			NoitruPhanbuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x000C86EB File Offset: 0x000C68EB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x000C86F8 File Offset: 0x000C68F8
		public NoitruPhanbuonggiuong(bool useDatabaseDefaults)
		{
			NoitruPhanbuonggiuong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x000C872A File Offset: 0x000C692A
		public NoitruPhanbuonggiuong(object keyID)
		{
			NoitruPhanbuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x000C874A File Offset: 0x000C694A
		public NoitruPhanbuonggiuong(string columnName, object columnValue)
		{
			NoitruPhanbuonggiuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x000C876B File Offset: 0x000C696B
		protected static void SetSQLProps()
		{
			NoitruPhanbuonggiuong.GetTableSchema();
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x000C8774 File Offset: 0x000C6974
		public static Query CreateQuery()
		{
			return new Query(NoitruPhanbuonggiuong.Schema);
		}

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x060034AE RID: 13486 RVA: 0x000C8790 File Offset: 0x000C6990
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

		// Token: 0x060034AF RID: 13487 RVA: 0x000C87BC File Offset: 0x000C69BC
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
				tableColumn24.DataType = DbType.Decimal;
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
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "IsGhepGiuong";
				tableColumn56.DataType = DbType.Byte;
				tableColumn56.MaxLength = 0;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				tableColumn56.DefaultSetting = "((0))";
				tableColumn56.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "SoLuongGhep";
				tableColumn57.DataType = DbType.Decimal;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				tableColumn57.DefaultSetting = "((0))";
				tableColumn57.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn57);
				RecordBase<NoitruPhanbuonggiuong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_phanbuonggiuong", table);
			}
		}

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x060034B0 RID: 13488 RVA: 0x000CA3D0 File Offset: 0x000C85D0
		// (set) Token: 0x060034B1 RID: 13489 RVA: 0x000CA3ED File Offset: 0x000C85ED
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

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x060034B2 RID: 13490 RVA: 0x000CA404 File Offset: 0x000C8604
		// (set) Token: 0x060034B3 RID: 13491 RVA: 0x000CA421 File Offset: 0x000C8621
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

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x060034B4 RID: 13492 RVA: 0x000CA438 File Offset: 0x000C8638
		// (set) Token: 0x060034B5 RID: 13493 RVA: 0x000CA455 File Offset: 0x000C8655
		[Bindable(true)]
		[XmlAttribute("IdKhoachuyen")]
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

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x060034B6 RID: 13494 RVA: 0x000CA46C File Offset: 0x000C866C
		// (set) Token: 0x060034B7 RID: 13495 RVA: 0x000CA489 File Offset: 0x000C8689
		[XmlAttribute("TrangthaiChuyen")]
		[Bindable(true)]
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

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x060034B8 RID: 13496 RVA: 0x000CA4A0 File Offset: 0x000C86A0
		// (set) Token: 0x060034B9 RID: 13497 RVA: 0x000CA4BD File Offset: 0x000C86BD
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

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x060034BA RID: 13498 RVA: 0x000CA4D4 File Offset: 0x000C86D4
		// (set) Token: 0x060034BB RID: 13499 RVA: 0x000CA4F1 File Offset: 0x000C86F1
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

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x060034BC RID: 13500 RVA: 0x000CA504 File Offset: 0x000C8704
		// (set) Token: 0x060034BD RID: 13501 RVA: 0x000CA521 File Offset: 0x000C8721
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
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

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x060034BE RID: 13502 RVA: 0x000CA538 File Offset: 0x000C8738
		// (set) Token: 0x060034BF RID: 13503 RVA: 0x000CA555 File Offset: 0x000C8755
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

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x060034C0 RID: 13504 RVA: 0x000CA56C File Offset: 0x000C876C
		// (set) Token: 0x060034C1 RID: 13505 RVA: 0x000CA589 File Offset: 0x000C8789
		[Bindable(true)]
		[XmlAttribute("KieuGiuong")]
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

		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x060034C2 RID: 13506 RVA: 0x000CA5A0 File Offset: 0x000C87A0
		// (set) Token: 0x060034C3 RID: 13507 RVA: 0x000CA5BD File Offset: 0x000C87BD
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

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x060034C4 RID: 13508 RVA: 0x000CA5D4 File Offset: 0x000C87D4
		// (set) Token: 0x060034C5 RID: 13509 RVA: 0x000CA5F1 File Offset: 0x000C87F1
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

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x060034C6 RID: 13510 RVA: 0x000CA608 File Offset: 0x000C8808
		// (set) Token: 0x060034C7 RID: 13511 RVA: 0x000CA625 File Offset: 0x000C8825
		[XmlAttribute("NgayKetthuc")]
		[Bindable(true)]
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

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x060034C8 RID: 13512 RVA: 0x000CA63C File Offset: 0x000C883C
		// (set) Token: 0x060034C9 RID: 13513 RVA: 0x000CA659 File Offset: 0x000C8859
		[Bindable(true)]
		[XmlAttribute("IdBacsiChidinh")]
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

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x060034CA RID: 13514 RVA: 0x000CA670 File Offset: 0x000C8870
		// (set) Token: 0x060034CB RID: 13515 RVA: 0x000CA68D File Offset: 0x000C888D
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

		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x060034CC RID: 13516 RVA: 0x000CA6A4 File Offset: 0x000C88A4
		// (set) Token: 0x060034CD RID: 13517 RVA: 0x000CA6C1 File Offset: 0x000C88C1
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

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x060034CE RID: 13518 RVA: 0x000CA6D4 File Offset: 0x000C88D4
		// (set) Token: 0x060034CF RID: 13519 RVA: 0x000CA6F1 File Offset: 0x000C88F1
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

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x060034D0 RID: 13520 RVA: 0x000CA708 File Offset: 0x000C8908
		// (set) Token: 0x060034D1 RID: 13521 RVA: 0x000CA725 File Offset: 0x000C8925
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

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x060034D2 RID: 13522 RVA: 0x000CA738 File Offset: 0x000C8938
		// (set) Token: 0x060034D3 RID: 13523 RVA: 0x000CA755 File Offset: 0x000C8955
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

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x060034D4 RID: 13524 RVA: 0x000CA76C File Offset: 0x000C896C
		// (set) Token: 0x060034D5 RID: 13525 RVA: 0x000CA789 File Offset: 0x000C8989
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

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x060034D6 RID: 13526 RVA: 0x000CA7A0 File Offset: 0x000C89A0
		// (set) Token: 0x060034D7 RID: 13527 RVA: 0x000CA7BD File Offset: 0x000C89BD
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

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x060034D8 RID: 13528 RVA: 0x000CA7D4 File Offset: 0x000C89D4
		// (set) Token: 0x060034D9 RID: 13529 RVA: 0x000CA7F1 File Offset: 0x000C89F1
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

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x060034DA RID: 13530 RVA: 0x000CA808 File Offset: 0x000C8A08
		// (set) Token: 0x060034DB RID: 13531 RVA: 0x000CA825 File Offset: 0x000C8A25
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

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x060034DC RID: 13532 RVA: 0x000CA83C File Offset: 0x000C8A3C
		// (set) Token: 0x060034DD RID: 13533 RVA: 0x000CA859 File Offset: 0x000C8A59
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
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

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x060034DE RID: 13534 RVA: 0x000CA870 File Offset: 0x000C8A70
		// (set) Token: 0x060034DF RID: 13535 RVA: 0x000CA88D File Offset: 0x000C8A8D
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruPhanbuonggiuong.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.SoLuong, value);
			}
		}

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x060034E0 RID: 13536 RVA: 0x000CA8A4 File Offset: 0x000C8AA4
		// (set) Token: 0x060034E1 RID: 13537 RVA: 0x000CA8C1 File Offset: 0x000C8AC1
		[XmlAttribute("IdGia")]
		[Bindable(true)]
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

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x060034E2 RID: 13538 RVA: 0x000CA8D8 File Offset: 0x000C8AD8
		// (set) Token: 0x060034E3 RID: 13539 RVA: 0x000CA8F5 File Offset: 0x000C8AF5
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x060034E4 RID: 13540 RVA: 0x000CA90C File Offset: 0x000C8B0C
		// (set) Token: 0x060034E5 RID: 13541 RVA: 0x000CA929 File Offset: 0x000C8B29
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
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

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x060034E6 RID: 13542 RVA: 0x000CA940 File Offset: 0x000C8B40
		// (set) Token: 0x060034E7 RID: 13543 RVA: 0x000CA95D File Offset: 0x000C8B5D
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

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x060034E8 RID: 13544 RVA: 0x000CA974 File Offset: 0x000C8B74
		// (set) Token: 0x060034E9 RID: 13545 RVA: 0x000CA991 File Offset: 0x000C8B91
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

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x060034EA RID: 13546 RVA: 0x000CA9A8 File Offset: 0x000C8BA8
		// (set) Token: 0x060034EB RID: 13547 RVA: 0x000CA9C5 File Offset: 0x000C8BC5
		[XmlAttribute("TrangthaiRavien")]
		[Bindable(true)]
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

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x060034EC RID: 13548 RVA: 0x000CA9DC File Offset: 0x000C8BDC
		// (set) Token: 0x060034ED RID: 13549 RVA: 0x000CA9F9 File Offset: 0x000C8BF9
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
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

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x060034EE RID: 13550 RVA: 0x000CAA10 File Offset: 0x000C8C10
		// (set) Token: 0x060034EF RID: 13551 RVA: 0x000CAA2D File Offset: 0x000C8C2D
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

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x060034F0 RID: 13552 RVA: 0x000CAA44 File Offset: 0x000C8C44
		// (set) Token: 0x060034F1 RID: 13553 RVA: 0x000CAA61 File Offset: 0x000C8C61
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

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x060034F2 RID: 13554 RVA: 0x000CAA78 File Offset: 0x000C8C78
		// (set) Token: 0x060034F3 RID: 13555 RVA: 0x000CAA95 File Offset: 0x000C8C95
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

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x060034F4 RID: 13556 RVA: 0x000CAAAC File Offset: 0x000C8CAC
		// (set) Token: 0x060034F5 RID: 13557 RVA: 0x000CAAC9 File Offset: 0x000C8CC9
		[XmlAttribute("IdNhanvienPhangiuong")]
		[Bindable(true)]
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

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x060034F6 RID: 13558 RVA: 0x000CAAE0 File Offset: 0x000C8CE0
		// (set) Token: 0x060034F7 RID: 13559 RVA: 0x000CAAFD File Offset: 0x000C8CFD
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

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x060034F8 RID: 13560 RVA: 0x000CAB14 File Offset: 0x000C8D14
		// (set) Token: 0x060034F9 RID: 13561 RVA: 0x000CAB31 File Offset: 0x000C8D31
		[Bindable(true)]
		[XmlAttribute("NguoiPhangiuong")]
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

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x060034FA RID: 13562 RVA: 0x000CAB44 File Offset: 0x000C8D44
		// (set) Token: 0x060034FB RID: 13563 RVA: 0x000CAB61 File Offset: 0x000C8D61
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

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x060034FC RID: 13564 RVA: 0x000CAB78 File Offset: 0x000C8D78
		// (set) Token: 0x060034FD RID: 13565 RVA: 0x000CAB95 File Offset: 0x000C8D95
		[XmlAttribute("TrangthaiXacnhan")]
		[Bindable(true)]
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

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x060034FE RID: 13566 RVA: 0x000CABAC File Offset: 0x000C8DAC
		// (set) Token: 0x060034FF RID: 13567 RVA: 0x000CABC9 File Offset: 0x000C8DC9
		[XmlAttribute("TenHienthi")]
		[Bindable(true)]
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

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x06003500 RID: 13568 RVA: 0x000CABDC File Offset: 0x000C8DDC
		// (set) Token: 0x06003501 RID: 13569 RVA: 0x000CABF9 File Offset: 0x000C8DF9
		[Bindable(true)]
		[XmlAttribute("GiaGoc")]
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

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x06003502 RID: 13570 RVA: 0x000CAC10 File Offset: 0x000C8E10
		// (set) Token: 0x06003503 RID: 13571 RVA: 0x000CAC2D File Offset: 0x000C8E2D
		[XmlAttribute("IdKham")]
		[Bindable(true)]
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

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x06003504 RID: 13572 RVA: 0x000CAC44 File Offset: 0x000C8E44
		// (set) Token: 0x06003505 RID: 13573 RVA: 0x000CAC61 File Offset: 0x000C8E61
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

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x06003506 RID: 13574 RVA: 0x000CAC78 File Offset: 0x000C8E78
		// (set) Token: 0x06003507 RID: 13575 RVA: 0x000CAC95 File Offset: 0x000C8E95
		[XmlAttribute("IdLoaiBg")]
		[Bindable(true)]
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

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x06003508 RID: 13576 RVA: 0x000CACAC File Offset: 0x000C8EAC
		// (set) Token: 0x06003509 RID: 13577 RVA: 0x000CACC9 File Offset: 0x000C8EC9
		[Bindable(true)]
		[XmlAttribute("KieuThue")]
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

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x0600350A RID: 13578 RVA: 0x000CACDC File Offset: 0x000C8EDC
		// (set) Token: 0x0600350B RID: 13579 RVA: 0x000CACF9 File Offset: 0x000C8EF9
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

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x0600350C RID: 13580 RVA: 0x000CAD10 File Offset: 0x000C8F10
		// (set) Token: 0x0600350D RID: 13581 RVA: 0x000CAD2D File Offset: 0x000C8F2D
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

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x0600350E RID: 13582 RVA: 0x000CAD44 File Offset: 0x000C8F44
		// (set) Token: 0x0600350F RID: 13583 RVA: 0x000CAD61 File Offset: 0x000C8F61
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

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x06003510 RID: 13584 RVA: 0x000CAD78 File Offset: 0x000C8F78
		// (set) Token: 0x06003511 RID: 13585 RVA: 0x000CAD95 File Offset: 0x000C8F95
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

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x06003512 RID: 13586 RVA: 0x000CADAC File Offset: 0x000C8FAC
		// (set) Token: 0x06003513 RID: 13587 RVA: 0x000CADC9 File Offset: 0x000C8FC9
		[XmlAttribute("CachtinhGia")]
		[Bindable(true)]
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

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x06003514 RID: 13588 RVA: 0x000CADE0 File Offset: 0x000C8FE0
		// (set) Token: 0x06003515 RID: 13589 RVA: 0x000CADFD File Offset: 0x000C8FFD
		[Bindable(true)]
		[XmlAttribute("SoluongGio")]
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

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x06003516 RID: 13590 RVA: 0x000CAE14 File Offset: 0x000C9014
		// (set) Token: 0x06003517 RID: 13591 RVA: 0x000CAE31 File Offset: 0x000C9031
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

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x06003518 RID: 13592 RVA: 0x000CAE48 File Offset: 0x000C9048
		// (set) Token: 0x06003519 RID: 13593 RVA: 0x000CAE65 File Offset: 0x000C9065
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

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x0600351A RID: 13594 RVA: 0x000CAE7C File Offset: 0x000C907C
		// (set) Token: 0x0600351B RID: 13595 RVA: 0x000CAE99 File Offset: 0x000C9099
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

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x0600351C RID: 13596 RVA: 0x000CAEB0 File Offset: 0x000C90B0
		// (set) Token: 0x0600351D RID: 13597 RVA: 0x000CAECD File Offset: 0x000C90CD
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

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x0600351E RID: 13598 RVA: 0x000CAEE0 File Offset: 0x000C90E0
		// (set) Token: 0x0600351F RID: 13599 RVA: 0x000CAEFD File Offset: 0x000C90FD
		[XmlAttribute("IsGhepGiuong")]
		[Bindable(true)]
		public byte? IsGhepGiuong
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruPhanbuonggiuong.Columns.IsGhepGiuong);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.IsGhepGiuong, value);
			}
		}

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x06003520 RID: 13600 RVA: 0x000CAF14 File Offset: 0x000C9114
		// (set) Token: 0x06003521 RID: 13601 RVA: 0x000CAF31 File Offset: 0x000C9131
		[XmlAttribute("SoLuongGhep")]
		[Bindable(true)]
		public decimal? SoLuongGhep
		{
			get
			{
				return base.GetColumnValue<decimal?>(NoitruPhanbuonggiuong.Columns.SoLuongGhep);
			}
			set
			{
				base.SetColumnValue(NoitruPhanbuonggiuong.Columns.SoLuongGhep, value);
			}
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x000CAF48 File Offset: 0x000C9148
		public static void Insert(long varIdBenhnhan, int? varIdKhoachuyen, short? varTrangthaiChuyen, short varIdKhoanoitru, string varMaLuotkham, short? varIdBuong, short? varIdGiuong, byte? varKieuGiuong, byte varTrangThai, DateTime varNgayVaokhoa, DateTime? varNgayKetthuc, short? varIdBacsiChidinh, byte? varNguonThanhtoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varTrangthaiHuy, DateTime? varNgayThanhtoan, int? varTrangthaiThanhtoan, int? varDuyetBhyt, int? varNoiTru, decimal? varSoLuong, int? varIdGia, decimal? varDonGia, int? varTuTuc, int? varIdThanhtoan, int? varIdKhoaRavien, int? varTrangthaiRavien, decimal? varBhytChitra, decimal? varBnhanChitra, int? varIdGoi, int? varTrongGoi, int? varIdNhanvienPhangiuong, DateTime? varNgayPhangiuong, string varNguoiPhangiuong, decimal? varPhuThu, int? varTrangthaiXacnhan, string varTenHienthi, decimal? varGiaGoc, int? varIdKham, int? varIdBenhLy, int? varIdLoaiBg, string varKieuThue, decimal? varPhuThuNgoaigoi, int? varIdChuyen, int? varStt, byte? varCachtinhSoluong, byte? varCachtinhGia, int? varSoluongGio, byte? varTrangthaiChotkhoa, byte? varKhoatonghopChot, long? varIdLichsuDoituongKcb, string varMatheBhyt, byte? varIsGhepGiuong, decimal? varSoLuongGhep)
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
			noitruPhanbuonggiuong.IsGhepGiuong = varIsGhepGiuong;
			noitruPhanbuonggiuong.SoLuongGhep = varSoLuongGhep;
			if (HttpContext.Current != null)
			{
				noitruPhanbuonggiuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruPhanbuonggiuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x000CB190 File Offset: 0x000C9390
		public static void Update(long varId, long varIdBenhnhan, int? varIdKhoachuyen, short? varTrangthaiChuyen, short varIdKhoanoitru, string varMaLuotkham, short? varIdBuong, short? varIdGiuong, byte? varKieuGiuong, byte varTrangThai, DateTime varNgayVaokhoa, DateTime? varNgayKetthuc, short? varIdBacsiChidinh, byte? varNguonThanhtoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varTrangthaiHuy, DateTime? varNgayThanhtoan, int? varTrangthaiThanhtoan, int? varDuyetBhyt, int? varNoiTru, decimal? varSoLuong, int? varIdGia, decimal? varDonGia, int? varTuTuc, int? varIdThanhtoan, int? varIdKhoaRavien, int? varTrangthaiRavien, decimal? varBhytChitra, decimal? varBnhanChitra, int? varIdGoi, int? varTrongGoi, int? varIdNhanvienPhangiuong, DateTime? varNgayPhangiuong, string varNguoiPhangiuong, decimal? varPhuThu, int? varTrangthaiXacnhan, string varTenHienthi, decimal? varGiaGoc, int? varIdKham, int? varIdBenhLy, int? varIdLoaiBg, string varKieuThue, decimal? varPhuThuNgoaigoi, int? varIdChuyen, int? varStt, byte? varCachtinhSoluong, byte? varCachtinhGia, int? varSoluongGio, byte? varTrangthaiChotkhoa, byte? varKhoatonghopChot, long? varIdLichsuDoituongKcb, string varMatheBhyt, byte? varIsGhepGiuong, decimal? varSoLuongGhep)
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
			noitruPhanbuonggiuong.IsGhepGiuong = varIsGhepGiuong;
			noitruPhanbuonggiuong.SoLuongGhep = varSoLuongGhep;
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

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x06003524 RID: 13604 RVA: 0x000CB3E8 File Offset: 0x000C95E8
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[0];
			}
		}

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x06003525 RID: 13605 RVA: 0x000CB40C File Offset: 0x000C960C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[1];
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x06003526 RID: 13606 RVA: 0x000CB430 File Offset: 0x000C9630
		public static TableSchema.TableColumn IdKhoachuyenColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[2];
			}
		}

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x06003527 RID: 13607 RVA: 0x000CB454 File Offset: 0x000C9654
		public static TableSchema.TableColumn TrangthaiChuyenColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[3];
			}
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x06003528 RID: 13608 RVA: 0x000CB478 File Offset: 0x000C9678
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[4];
			}
		}

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x06003529 RID: 13609 RVA: 0x000CB49C File Offset: 0x000C969C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[5];
			}
		}

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x0600352A RID: 13610 RVA: 0x000CB4C0 File Offset: 0x000C96C0
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[6];
			}
		}

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x0600352B RID: 13611 RVA: 0x000CB4E4 File Offset: 0x000C96E4
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[7];
			}
		}

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x0600352C RID: 13612 RVA: 0x000CB508 File Offset: 0x000C9708
		public static TableSchema.TableColumn KieuGiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[8];
			}
		}

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x0600352D RID: 13613 RVA: 0x000CB52C File Offset: 0x000C972C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[9];
			}
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x0600352E RID: 13614 RVA: 0x000CB550 File Offset: 0x000C9750
		public static TableSchema.TableColumn NgayVaokhoaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[10];
			}
		}

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x0600352F RID: 13615 RVA: 0x000CB574 File Offset: 0x000C9774
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[11];
			}
		}

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x06003530 RID: 13616 RVA: 0x000CB598 File Offset: 0x000C9798
		public static TableSchema.TableColumn IdBacsiChidinhColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[12];
			}
		}

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x06003531 RID: 13617 RVA: 0x000CB5BC File Offset: 0x000C97BC
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[13];
			}
		}

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x06003532 RID: 13618 RVA: 0x000CB5E0 File Offset: 0x000C97E0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[14];
			}
		}

		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x06003533 RID: 13619 RVA: 0x000CB604 File Offset: 0x000C9804
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[15];
			}
		}

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x06003534 RID: 13620 RVA: 0x000CB628 File Offset: 0x000C9828
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[16];
			}
		}

		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x06003535 RID: 13621 RVA: 0x000CB64C File Offset: 0x000C984C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[17];
			}
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x06003536 RID: 13622 RVA: 0x000CB670 File Offset: 0x000C9870
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[18];
			}
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x06003537 RID: 13623 RVA: 0x000CB694 File Offset: 0x000C9894
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[19];
			}
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x06003538 RID: 13624 RVA: 0x000CB6B8 File Offset: 0x000C98B8
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[20];
			}
		}

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x06003539 RID: 13625 RVA: 0x000CB6DC File Offset: 0x000C98DC
		public static TableSchema.TableColumn DuyetBhytColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[21];
			}
		}

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x0600353A RID: 13626 RVA: 0x000CB700 File Offset: 0x000C9900
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[22];
			}
		}

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x0600353B RID: 13627 RVA: 0x000CB724 File Offset: 0x000C9924
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[23];
			}
		}

		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x0600353C RID: 13628 RVA: 0x000CB748 File Offset: 0x000C9948
		public static TableSchema.TableColumn IdGiaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[24];
			}
		}

		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x0600353D RID: 13629 RVA: 0x000CB76C File Offset: 0x000C996C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[25];
			}
		}

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x0600353E RID: 13630 RVA: 0x000CB790 File Offset: 0x000C9990
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[26];
			}
		}

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x0600353F RID: 13631 RVA: 0x000CB7B4 File Offset: 0x000C99B4
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[27];
			}
		}

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x06003540 RID: 13632 RVA: 0x000CB7D8 File Offset: 0x000C99D8
		public static TableSchema.TableColumn IdKhoaRavienColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[28];
			}
		}

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x06003541 RID: 13633 RVA: 0x000CB7FC File Offset: 0x000C99FC
		public static TableSchema.TableColumn TrangthaiRavienColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[29];
			}
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x000CB820 File Offset: 0x000C9A20
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[30];
			}
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x06003543 RID: 13635 RVA: 0x000CB844 File Offset: 0x000C9A44
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[31];
			}
		}

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x06003544 RID: 13636 RVA: 0x000CB868 File Offset: 0x000C9A68
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[32];
			}
		}

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x06003545 RID: 13637 RVA: 0x000CB88C File Offset: 0x000C9A8C
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[33];
			}
		}

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x06003546 RID: 13638 RVA: 0x000CB8B0 File Offset: 0x000C9AB0
		public static TableSchema.TableColumn IdNhanvienPhangiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[34];
			}
		}

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x06003547 RID: 13639 RVA: 0x000CB8D4 File Offset: 0x000C9AD4
		public static TableSchema.TableColumn NgayPhangiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[35];
			}
		}

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x06003548 RID: 13640 RVA: 0x000CB8F8 File Offset: 0x000C9AF8
		public static TableSchema.TableColumn NguoiPhangiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[36];
			}
		}

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x06003549 RID: 13641 RVA: 0x000CB91C File Offset: 0x000C9B1C
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[37];
			}
		}

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x0600354A RID: 13642 RVA: 0x000CB940 File Offset: 0x000C9B40
		public static TableSchema.TableColumn TrangthaiXacnhanColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[38];
			}
		}

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x0600354B RID: 13643 RVA: 0x000CB964 File Offset: 0x000C9B64
		public static TableSchema.TableColumn TenHienthiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[39];
			}
		}

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x0600354C RID: 13644 RVA: 0x000CB988 File Offset: 0x000C9B88
		public static TableSchema.TableColumn GiaGocColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[40];
			}
		}

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x0600354D RID: 13645 RVA: 0x000CB9AC File Offset: 0x000C9BAC
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[41];
			}
		}

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x0600354E RID: 13646 RVA: 0x000CB9D0 File Offset: 0x000C9BD0
		public static TableSchema.TableColumn IdBenhLyColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[42];
			}
		}

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x0600354F RID: 13647 RVA: 0x000CB9F4 File Offset: 0x000C9BF4
		public static TableSchema.TableColumn IdLoaiBgColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[43];
			}
		}

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x06003550 RID: 13648 RVA: 0x000CBA18 File Offset: 0x000C9C18
		public static TableSchema.TableColumn KieuThueColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[44];
			}
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x06003551 RID: 13649 RVA: 0x000CBA3C File Offset: 0x000C9C3C
		public static TableSchema.TableColumn PhuThuNgoaigoiColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[45];
			}
		}

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x06003552 RID: 13650 RVA: 0x000CBA60 File Offset: 0x000C9C60
		public static TableSchema.TableColumn IdChuyenColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[46];
			}
		}

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06003553 RID: 13651 RVA: 0x000CBA84 File Offset: 0x000C9C84
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[47];
			}
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x06003554 RID: 13652 RVA: 0x000CBAA8 File Offset: 0x000C9CA8
		public static TableSchema.TableColumn CachtinhSoluongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[48];
			}
		}

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x06003555 RID: 13653 RVA: 0x000CBACC File Offset: 0x000C9CCC
		public static TableSchema.TableColumn CachtinhGiaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[49];
			}
		}

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x06003556 RID: 13654 RVA: 0x000CBAF0 File Offset: 0x000C9CF0
		public static TableSchema.TableColumn SoluongGioColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[50];
			}
		}

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x06003557 RID: 13655 RVA: 0x000CBB14 File Offset: 0x000C9D14
		public static TableSchema.TableColumn TrangthaiChotkhoaColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[51];
			}
		}

		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x06003558 RID: 13656 RVA: 0x000CBB38 File Offset: 0x000C9D38
		public static TableSchema.TableColumn KhoatonghopChotColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[52];
			}
		}

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x06003559 RID: 13657 RVA: 0x000CBB5C File Offset: 0x000C9D5C
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[53];
			}
		}

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x0600355A RID: 13658 RVA: 0x000CBB80 File Offset: 0x000C9D80
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[54];
			}
		}

		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x0600355B RID: 13659 RVA: 0x000CBBA4 File Offset: 0x000C9DA4
		public static TableSchema.TableColumn IsGhepGiuongColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[55];
			}
		}

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x0600355C RID: 13660 RVA: 0x000CBBC8 File Offset: 0x000C9DC8
		public static TableSchema.TableColumn SoLuongGhepColumn
		{
			get
			{
				return NoitruPhanbuonggiuong.Schema.Columns[56];
			}
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x000CBBEC File Offset: 0x000C9DEC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x000CBC04 File Offset: 0x000C9E04
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x000CBC1C File Offset: 0x000C9E1C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x000CBC24 File Offset: 0x000C9E24
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x000CBC2D File Offset: 0x000C9E2D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x000CBC36 File Offset: 0x000C9E36
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003563 RID: 13667 RVA: 0x000CBC40 File Offset: 0x000C9E40
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x000CBC58 File Offset: 0x000C9E58
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x000CBC70 File Offset: 0x000C9E70
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003566 RID: 13670 RVA: 0x000CBC88 File Offset: 0x000C9E88
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x000CBCA0 File Offset: 0x000C9EA0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003568 RID: 13672 RVA: 0x000CBCB8 File Offset: 0x000C9EB8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003569 RID: 13673 RVA: 0x000CBCCF File Offset: 0x000C9ECF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x000CBCD7 File Offset: 0x000C9ED7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x000CBCDF File Offset: 0x000C9EDF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x000CBCE8 File Offset: 0x000C9EE8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600356D RID: 13677 RVA: 0x000CBD00 File Offset: 0x000C9F00
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x000CBD18 File Offset: 0x000C9F18
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600356F RID: 13679 RVA: 0x000CBD30 File Offset: 0x000C9F30
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003570 RID: 13680 RVA: 0x000CBD47 File Offset: 0x000C9F47
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x000CBD54 File Offset: 0x000C9F54
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003572 RID: 13682 RVA: 0x000CBD6C File Offset: 0x000C9F6C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x000CBD84 File Offset: 0x000C9F84
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x000CBD9C File Offset: 0x000C9F9C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003575 RID: 13685 RVA: 0x000CBDB4 File Offset: 0x000C9FB4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x000CBDCC File Offset: 0x000C9FCC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x000CBDD8 File Offset: 0x000C9FD8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003578 RID: 13688 RVA: 0x000CBDEF File Offset: 0x000C9FEF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003579 RID: 13689 RVA: 0x000CBDF8 File Offset: 0x000C9FF8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600357A RID: 13690 RVA: 0x000CBE04 File Offset: 0x000CA004
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600357B RID: 13691 RVA: 0x000CBE1B File Offset: 0x000CA01B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x000CBE23 File Offset: 0x000CA023
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x000CBE2B File Offset: 0x000CA02B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x000CBE34 File Offset: 0x000CA034
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x000CBE4B File Offset: 0x000CA04B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x000CBE54 File Offset: 0x000CA054
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003581 RID: 13697 RVA: 0x000CBE6B File Offset: 0x000CA06B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x000CBE74 File Offset: 0x000CA074
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x000CBE8C File Offset: 0x000CA08C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x000CBEA4 File Offset: 0x000CA0A4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000188 RID: 392
		public struct Columns
		{
			// Token: 0x04000B14 RID: 2836
			public static string Id = "id";

			// Token: 0x04000B15 RID: 2837
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000B16 RID: 2838
			public static string IdKhoachuyen = "id_khoachuyen";

			// Token: 0x04000B17 RID: 2839
			public static string TrangthaiChuyen = "trangthai_chuyen";

			// Token: 0x04000B18 RID: 2840
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000B19 RID: 2841
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000B1A RID: 2842
			public static string IdBuong = "id_buong";

			// Token: 0x04000B1B RID: 2843
			public static string IdGiuong = "id_giuong";

			// Token: 0x04000B1C RID: 2844
			public static string KieuGiuong = "kieu_giuong";

			// Token: 0x04000B1D RID: 2845
			public static string TrangThai = "trang_thai";

			// Token: 0x04000B1E RID: 2846
			public static string NgayVaokhoa = "ngay_vaokhoa";

			// Token: 0x04000B1F RID: 2847
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000B20 RID: 2848
			public static string IdBacsiChidinh = "id_bacsi_chidinh";

			// Token: 0x04000B21 RID: 2849
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x04000B22 RID: 2850
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000B23 RID: 2851
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000B24 RID: 2852
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000B25 RID: 2853
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000B26 RID: 2854
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x04000B27 RID: 2855
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000B28 RID: 2856
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x04000B29 RID: 2857
			public static string DuyetBhyt = "duyet_bhyt";

			// Token: 0x04000B2A RID: 2858
			public static string NoiTru = "noi_tru";

			// Token: 0x04000B2B RID: 2859
			public static string SoLuong = "so_luong";

			// Token: 0x04000B2C RID: 2860
			public static string IdGia = "id_gia";

			// Token: 0x04000B2D RID: 2861
			public static string DonGia = "don_gia";

			// Token: 0x04000B2E RID: 2862
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000B2F RID: 2863
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000B30 RID: 2864
			public static string IdKhoaRavien = "id_khoa_ravien";

			// Token: 0x04000B31 RID: 2865
			public static string TrangthaiRavien = "trangthai_ravien";

			// Token: 0x04000B32 RID: 2866
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000B33 RID: 2867
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000B34 RID: 2868
			public static string IdGoi = "id_goi";

			// Token: 0x04000B35 RID: 2869
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000B36 RID: 2870
			public static string IdNhanvienPhangiuong = "id_nhanvien_phangiuong";

			// Token: 0x04000B37 RID: 2871
			public static string NgayPhangiuong = "ngay_phangiuong";

			// Token: 0x04000B38 RID: 2872
			public static string NguoiPhangiuong = "nguoi_phangiuong";

			// Token: 0x04000B39 RID: 2873
			public static string PhuThu = "phu_thu";

			// Token: 0x04000B3A RID: 2874
			public static string TrangthaiXacnhan = "trangthai_xacnhan";

			// Token: 0x04000B3B RID: 2875
			public static string TenHienthi = "ten_hienthi";

			// Token: 0x04000B3C RID: 2876
			public static string GiaGoc = "gia_goc";

			// Token: 0x04000B3D RID: 2877
			public static string IdKham = "id_kham";

			// Token: 0x04000B3E RID: 2878
			public static string IdBenhLy = "ID_BENH_LY";

			// Token: 0x04000B3F RID: 2879
			public static string IdLoaiBg = "ID_LOAI_BG";

			// Token: 0x04000B40 RID: 2880
			public static string KieuThue = "KIEU_THUE";

			// Token: 0x04000B41 RID: 2881
			public static string PhuThuNgoaigoi = "PHU_THU_NGOAIGOI";

			// Token: 0x04000B42 RID: 2882
			public static string IdChuyen = "id_chuyen";

			// Token: 0x04000B43 RID: 2883
			public static string Stt = "STT";

			// Token: 0x04000B44 RID: 2884
			public static string CachtinhSoluong = "cachtinh_soluong";

			// Token: 0x04000B45 RID: 2885
			public static string CachtinhGia = "cachtinh_gia";

			// Token: 0x04000B46 RID: 2886
			public static string SoluongGio = "soluong_gio";

			// Token: 0x04000B47 RID: 2887
			public static string TrangthaiChotkhoa = "trangthai_chotkhoa";

			// Token: 0x04000B48 RID: 2888
			public static string KhoatonghopChot = "khoatonghop_chot";

			// Token: 0x04000B49 RID: 2889
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000B4A RID: 2890
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000B4B RID: 2891
			public static string IsGhepGiuong = "IsGhepGiuong";

			// Token: 0x04000B4C RID: 2892
			public static string SoLuongGhep = "SoLuongGhep";
		}
	}
}
