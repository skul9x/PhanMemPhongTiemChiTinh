using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DB RID: 219
	[Serializable]
	public class KcbThanhtoan : ActiveRecord<KcbThanhtoan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001C89 RID: 7305 RVA: 0x0006CC50 File Offset: 0x0006AE50
		public KcbThanhtoan()
		{
			KcbThanhtoan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x0006CC6F File Offset: 0x0006AE6F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x0006CC7C File Offset: 0x0006AE7C
		public KcbThanhtoan(bool useDatabaseDefaults)
		{
			KcbThanhtoan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x0006CCAE File Offset: 0x0006AEAE
		public KcbThanhtoan(object keyID)
		{
			KcbThanhtoan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x0006CCCE File Offset: 0x0006AECE
		public KcbThanhtoan(string columnName, object columnValue)
		{
			KcbThanhtoan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x0006CCEF File Offset: 0x0006AEEF
		protected static void SetSQLProps()
		{
			KcbThanhtoan.GetTableSchema();
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x0006CCF8 File Offset: 0x0006AEF8
		public static Query CreateQuery()
		{
			return new Query(KcbThanhtoan.Schema);
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x0006CD14 File Offset: 0x0006AF14
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbThanhtoan>.BaseSchema == null)
				{
					KcbThanhtoan.SetSQLProps();
				}
				return RecordBase<KcbThanhtoan>.BaseSchema;
			}
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x0006CD40 File Offset: 0x0006AF40
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbThanhtoan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_thanhtoan", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thanhtoan";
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
				tableColumn2.ColumnName = "ma_luotkham";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_benhnhan";
				tableColumn3.DataType = DbType.Int64;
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
				tableColumn4.ColumnName = "ma_doituong_kcb";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 30;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_doituong_kcb";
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
				tableColumn6.ColumnName = "id_loaidoituong_kcb";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "ngay_thanhtoan";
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
				tableColumn8.ColumnName = "id_nhanvien_thanhtoan";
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
				tableColumn9.ColumnName = "ma_thanhtoan";
				tableColumn9.DataType = DbType.AnsiString;
				tableColumn9.MaxLength = 50;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "kieu_thanhtoan";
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
				tableColumn11.ColumnName = "trangthai_in";
				tableColumn11.DataType = DbType.Int32;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "ngay_in";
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
				tableColumn13.ColumnName = "nguoi_in";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 50;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ngay_tonghop";
				tableColumn14.DataType = DbType.DateTime;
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
				tableColumn15.ColumnName = "nguoi_tonghop";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ma_khoa_thuchien";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_chot";
				tableColumn17.DataType = DbType.DateTime;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "trangthai_chot";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "((0))";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "tong_tien";
				tableColumn19.DataType = DbType.Decimal;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "bhyt_chitra";
				tableColumn20.DataType = DbType.Decimal;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = false;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "bnhan_chitra";
				tableColumn21.DataType = DbType.Decimal;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = false;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ptram_bhyt";
				tableColumn22.DataType = DbType.Int16;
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
				tableColumn23.ColumnName = "tile_chietkhau";
				tableColumn23.DataType = DbType.Decimal;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "kieu_chietkhau";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 3;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "tongtien_chietkhau";
				tableColumn25.DataType = DbType.Decimal;
				tableColumn25.MaxLength = 0;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = false;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "tongtien_chietkhau_hoadon";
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
				tableColumn27.ColumnName = "tongtien_chietkhau_chitiet";
				tableColumn27.DataType = DbType.Decimal;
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
				tableColumn28.ColumnName = "ma_lydo_chietkhau";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 20;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "nguoi_tao";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 50;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = false;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "ngay_tao";
				tableColumn30.DataType = DbType.DateTime;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = false;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "nguoi_sua";
				tableColumn31.DataType = DbType.DateTime;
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
				tableColumn32.ColumnName = "ngay_sua";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 50;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "id_capphat";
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
				tableColumn34.ColumnName = "mau_hoadon";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 15;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ki_hieu";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 10;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ma_quyen";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 15;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "serie";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 10;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "trangthai_seri";
				tableColumn38.DataType = DbType.Byte;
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
				tableColumn39.ColumnName = "id_hdon_log";
				tableColumn39.DataType = DbType.Int64;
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
				tableColumn40.ColumnName = "noi_tru";
				tableColumn40.DataType = DbType.Byte;
				tableColumn40.MaxLength = 0;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = false;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "ma_pttt";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 20;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "ip_maytao";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 30;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "ip_maysua";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 30;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "ten_maytao";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 100;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "ten_maysua";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 100;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "ngay_ravien";
				tableColumn46.DataType = DbType.DateTime;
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
				tableColumn47.ColumnName = "phu_thu";
				tableColumn47.DataType = DbType.Decimal;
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
				tableColumn48.ColumnName = "tu_tuc";
				tableColumn48.DataType = DbType.Decimal;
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
				tableColumn49.ColumnName = "ma_lydo_huy";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 20;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				tableColumn49.DefaultSetting = "";
				tableColumn49.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn49);
				RecordBase<KcbThanhtoan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_thanhtoan", table);
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06001C92 RID: 7314 RVA: 0x0006E578 File Offset: 0x0006C778
		// (set) Token: 0x06001C93 RID: 7315 RVA: 0x0006E595 File Offset: 0x0006C795
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long>(KcbThanhtoan.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06001C94 RID: 7316 RVA: 0x0006E5AC File Offset: 0x0006C7AC
		// (set) Token: 0x06001C95 RID: 7317 RVA: 0x0006E5C9 File Offset: 0x0006C7C9
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06001C96 RID: 7318 RVA: 0x0006E5DC File Offset: 0x0006C7DC
		// (set) Token: 0x06001C97 RID: 7319 RVA: 0x0006E5F9 File Offset: 0x0006C7F9
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbThanhtoan.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x0006E610 File Offset: 0x0006C810
		// (set) Token: 0x06001C99 RID: 7321 RVA: 0x0006E62D File Offset: 0x0006C82D
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MaDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MaDoituongKcb, value);
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x0006E640 File Offset: 0x0006C840
		// (set) Token: 0x06001C9B RID: 7323 RVA: 0x0006E65D File Offset: 0x0006C85D
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbThanhtoan.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x0006E674 File Offset: 0x0006C874
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x0006E691 File Offset: 0x0006C891
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public short? IdLoaidoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbThanhtoan.Columns.IdLoaidoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IdLoaidoituongKcb, value);
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x0006E6A8 File Offset: 0x0006C8A8
		// (set) Token: 0x06001C9F RID: 7327 RVA: 0x0006E6C5 File Offset: 0x0006C8C5
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbThanhtoan.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x0006E6DC File Offset: 0x0006C8DC
		// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x0006E6F9 File Offset: 0x0006C8F9
		[Bindable(true)]
		[XmlAttribute("IdNhanvienThanhtoan")]
		public int IdNhanvienThanhtoan
		{
			get
			{
				return base.GetColumnValue<int>(KcbThanhtoan.Columns.IdNhanvienThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IdNhanvienThanhtoan, value);
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x0006E710 File Offset: 0x0006C910
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x0006E72D File Offset: 0x0006C92D
		[XmlAttribute("MaThanhtoan")]
		[Bindable(true)]
		public string MaThanhtoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MaThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MaThanhtoan, value);
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x0006E740 File Offset: 0x0006C940
		// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x0006E75D File Offset: 0x0006C95D
		[Bindable(true)]
		[XmlAttribute("KieuThanhtoan")]
		public byte KieuThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte>(KcbThanhtoan.Columns.KieuThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.KieuThanhtoan, value);
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x0006E774 File Offset: 0x0006C974
		// (set) Token: 0x06001CA7 RID: 7335 RVA: 0x0006E791 File Offset: 0x0006C991
		[XmlAttribute("TrangthaiIn")]
		[Bindable(true)]
		public int? TrangthaiIn
		{
			get
			{
				return base.GetColumnValue<int?>(KcbThanhtoan.Columns.TrangthaiIn);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TrangthaiIn, value);
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x0006E7A8 File Offset: 0x0006C9A8
		// (set) Token: 0x06001CA9 RID: 7337 RVA: 0x0006E7C5 File Offset: 0x0006C9C5
		[Bindable(true)]
		[XmlAttribute("NgayIn")]
		public DateTime? NgayIn
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbThanhtoan.Columns.NgayIn);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NgayIn, value);
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06001CAA RID: 7338 RVA: 0x0006E7DC File Offset: 0x0006C9DC
		// (set) Token: 0x06001CAB RID: 7339 RVA: 0x0006E7F9 File Offset: 0x0006C9F9
		[XmlAttribute("NguoiIn")]
		[Bindable(true)]
		public string NguoiIn
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.NguoiIn);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NguoiIn, value);
			}
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06001CAC RID: 7340 RVA: 0x0006E80C File Offset: 0x0006CA0C
		// (set) Token: 0x06001CAD RID: 7341 RVA: 0x0006E829 File Offset: 0x0006CA29
		[XmlAttribute("NgayTonghop")]
		[Bindable(true)]
		public DateTime? NgayTonghop
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbThanhtoan.Columns.NgayTonghop);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NgayTonghop, value);
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06001CAE RID: 7342 RVA: 0x0006E840 File Offset: 0x0006CA40
		// (set) Token: 0x06001CAF RID: 7343 RVA: 0x0006E85D File Offset: 0x0006CA5D
		[Bindable(true)]
		[XmlAttribute("NguoiTonghop")]
		public string NguoiTonghop
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.NguoiTonghop);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NguoiTonghop, value);
			}
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06001CB0 RID: 7344 RVA: 0x0006E870 File Offset: 0x0006CA70
		// (set) Token: 0x06001CB1 RID: 7345 RVA: 0x0006E88D File Offset: 0x0006CA8D
		[Bindable(true)]
		[XmlAttribute("MaKhoaThuchien")]
		public string MaKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MaKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MaKhoaThuchien, value);
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06001CB2 RID: 7346 RVA: 0x0006E8A0 File Offset: 0x0006CAA0
		// (set) Token: 0x06001CB3 RID: 7347 RVA: 0x0006E8BD File Offset: 0x0006CABD
		[Bindable(true)]
		[XmlAttribute("NgayChot")]
		public DateTime? NgayChot
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbThanhtoan.Columns.NgayChot);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NgayChot, value);
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06001CB4 RID: 7348 RVA: 0x0006E8D4 File Offset: 0x0006CAD4
		// (set) Token: 0x06001CB5 RID: 7349 RVA: 0x0006E8F1 File Offset: 0x0006CAF1
		[XmlAttribute("TrangthaiChot")]
		[Bindable(true)]
		public byte? TrangthaiChot
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbThanhtoan.Columns.TrangthaiChot);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TrangthaiChot, value);
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x0006E908 File Offset: 0x0006CB08
		// (set) Token: 0x06001CB7 RID: 7351 RVA: 0x0006E925 File Offset: 0x0006CB25
		[XmlAttribute("TongTien")]
		[Bindable(true)]
		public decimal TongTien
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoan.Columns.TongTien);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TongTien, value);
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06001CB8 RID: 7352 RVA: 0x0006E93C File Offset: 0x0006CB3C
		// (set) Token: 0x06001CB9 RID: 7353 RVA: 0x0006E959 File Offset: 0x0006CB59
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoan.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06001CBA RID: 7354 RVA: 0x0006E970 File Offset: 0x0006CB70
		// (set) Token: 0x06001CBB RID: 7355 RVA: 0x0006E98D File Offset: 0x0006CB8D
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoan.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06001CBC RID: 7356 RVA: 0x0006E9A4 File Offset: 0x0006CBA4
		// (set) Token: 0x06001CBD RID: 7357 RVA: 0x0006E9C1 File Offset: 0x0006CBC1
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public short? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<short?>(KcbThanhtoan.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06001CBE RID: 7358 RVA: 0x0006E9D8 File Offset: 0x0006CBD8
		// (set) Token: 0x06001CBF RID: 7359 RVA: 0x0006E9F5 File Offset: 0x0006CBF5
		[Bindable(true)]
		[XmlAttribute("TileChietkhau")]
		public decimal TileChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoan.Columns.TileChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TileChietkhau, value);
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06001CC0 RID: 7360 RVA: 0x0006EA0C File Offset: 0x0006CC0C
		// (set) Token: 0x06001CC1 RID: 7361 RVA: 0x0006EA29 File Offset: 0x0006CC29
		[Bindable(true)]
		[XmlAttribute("KieuChietkhau")]
		public string KieuChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.KieuChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.KieuChietkhau, value);
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06001CC2 RID: 7362 RVA: 0x0006EA3C File Offset: 0x0006CC3C
		// (set) Token: 0x06001CC3 RID: 7363 RVA: 0x0006EA59 File Offset: 0x0006CC59
		[Bindable(true)]
		[XmlAttribute("TongtienChietkhau")]
		public decimal TongtienChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoan.Columns.TongtienChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TongtienChietkhau, value);
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06001CC4 RID: 7364 RVA: 0x0006EA70 File Offset: 0x0006CC70
		// (set) Token: 0x06001CC5 RID: 7365 RVA: 0x0006EA8D File Offset: 0x0006CC8D
		[XmlAttribute("TongtienChietkhauHoadon")]
		[Bindable(true)]
		public decimal? TongtienChietkhauHoadon
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoan.Columns.TongtienChietkhauHoadon);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TongtienChietkhauHoadon, value);
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06001CC6 RID: 7366 RVA: 0x0006EAA4 File Offset: 0x0006CCA4
		// (set) Token: 0x06001CC7 RID: 7367 RVA: 0x0006EAC1 File Offset: 0x0006CCC1
		[Bindable(true)]
		[XmlAttribute("TongtienChietkhauChitiet")]
		public decimal? TongtienChietkhauChitiet
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoan.Columns.TongtienChietkhauChitiet);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TongtienChietkhauChitiet, value);
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x0006EAD8 File Offset: 0x0006CCD8
		// (set) Token: 0x06001CC9 RID: 7369 RVA: 0x0006EAF5 File Offset: 0x0006CCF5
		[Bindable(true)]
		[XmlAttribute("MaLydoChietkhau")]
		public string MaLydoChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MaLydoChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MaLydoChietkhau, value);
			}
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06001CCA RID: 7370 RVA: 0x0006EB08 File Offset: 0x0006CD08
		// (set) Token: 0x06001CCB RID: 7371 RVA: 0x0006EB25 File Offset: 0x0006CD25
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06001CCC RID: 7372 RVA: 0x0006EB38 File Offset: 0x0006CD38
		// (set) Token: 0x06001CCD RID: 7373 RVA: 0x0006EB55 File Offset: 0x0006CD55
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbThanhtoan.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06001CCE RID: 7374 RVA: 0x0006EB6C File Offset: 0x0006CD6C
		// (set) Token: 0x06001CCF RID: 7375 RVA: 0x0006EB89 File Offset: 0x0006CD89
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public DateTime? NguoiSua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbThanhtoan.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06001CD0 RID: 7376 RVA: 0x0006EBA0 File Offset: 0x0006CDA0
		// (set) Token: 0x06001CD1 RID: 7377 RVA: 0x0006EBBD File Offset: 0x0006CDBD
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public string NgaySua
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06001CD2 RID: 7378 RVA: 0x0006EBD0 File Offset: 0x0006CDD0
		// (set) Token: 0x06001CD3 RID: 7379 RVA: 0x0006EBED File Offset: 0x0006CDED
		[XmlAttribute("IdCapphat")]
		[Bindable(true)]
		public int? IdCapphat
		{
			get
			{
				return base.GetColumnValue<int?>(KcbThanhtoan.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06001CD4 RID: 7380 RVA: 0x0006EC04 File Offset: 0x0006CE04
		// (set) Token: 0x06001CD5 RID: 7381 RVA: 0x0006EC21 File Offset: 0x0006CE21
		[XmlAttribute("MauHoadon")]
		[Bindable(true)]
		public string MauHoadon
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MauHoadon);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MauHoadon, value);
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06001CD6 RID: 7382 RVA: 0x0006EC34 File Offset: 0x0006CE34
		// (set) Token: 0x06001CD7 RID: 7383 RVA: 0x0006EC51 File Offset: 0x0006CE51
		[XmlAttribute("KiHieu")]
		[Bindable(true)]
		public string KiHieu
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.KiHieu);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.KiHieu, value);
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x0006EC64 File Offset: 0x0006CE64
		// (set) Token: 0x06001CD9 RID: 7385 RVA: 0x0006EC81 File Offset: 0x0006CE81
		[Bindable(true)]
		[XmlAttribute("MaQuyen")]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MaQuyen, value);
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06001CDA RID: 7386 RVA: 0x0006EC94 File Offset: 0x0006CE94
		// (set) Token: 0x06001CDB RID: 7387 RVA: 0x0006ECB1 File Offset: 0x0006CEB1
		[Bindable(true)]
		[XmlAttribute("Serie")]
		public string Serie
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.Serie);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.Serie, value);
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x0006ECC4 File Offset: 0x0006CEC4
		// (set) Token: 0x06001CDD RID: 7389 RVA: 0x0006ECE1 File Offset: 0x0006CEE1
		[Bindable(true)]
		[XmlAttribute("TrangthaiSeri")]
		public byte? TrangthaiSeri
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbThanhtoan.Columns.TrangthaiSeri);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TrangthaiSeri, value);
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06001CDE RID: 7390 RVA: 0x0006ECF8 File Offset: 0x0006CEF8
		// (set) Token: 0x06001CDF RID: 7391 RVA: 0x0006ED15 File Offset: 0x0006CF15
		[Bindable(true)]
		[XmlAttribute("IdHdonLog")]
		public long? IdHdonLog
		{
			get
			{
				return base.GetColumnValue<long?>(KcbThanhtoan.Columns.IdHdonLog);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IdHdonLog, value);
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x0006ED2C File Offset: 0x0006CF2C
		// (set) Token: 0x06001CE1 RID: 7393 RVA: 0x0006ED49 File Offset: 0x0006CF49
		[XmlAttribute("NoiTru")]
		[Bindable(true)]
		public byte NoiTru
		{
			get
			{
				return base.GetColumnValue<byte>(KcbThanhtoan.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x0006ED60 File Offset: 0x0006CF60
		// (set) Token: 0x06001CE3 RID: 7395 RVA: 0x0006ED7D File Offset: 0x0006CF7D
		[XmlAttribute("MaPttt")]
		[Bindable(true)]
		public string MaPttt
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MaPttt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MaPttt, value);
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x0006ED90 File Offset: 0x0006CF90
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x0006EDAD File Offset: 0x0006CFAD
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x0006EDC0 File Offset: 0x0006CFC0
		// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x0006EDDD File Offset: 0x0006CFDD
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x0006EDF0 File Offset: 0x0006CFF0
		// (set) Token: 0x06001CE9 RID: 7401 RVA: 0x0006EE0D File Offset: 0x0006D00D
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TenMaytao, value);
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x0006EE20 File Offset: 0x0006D020
		// (set) Token: 0x06001CEB RID: 7403 RVA: 0x0006EE3D File Offset: 0x0006D03D
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TenMaysua, value);
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x0006EE50 File Offset: 0x0006D050
		// (set) Token: 0x06001CED RID: 7405 RVA: 0x0006EE6D File Offset: 0x0006D06D
		[Bindable(true)]
		[XmlAttribute("NgayRavien")]
		public DateTime? NgayRavien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbThanhtoan.Columns.NgayRavien);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.NgayRavien, value);
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06001CEE RID: 7406 RVA: 0x0006EE84 File Offset: 0x0006D084
		// (set) Token: 0x06001CEF RID: 7407 RVA: 0x0006EEA1 File Offset: 0x0006D0A1
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoan.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06001CF0 RID: 7408 RVA: 0x0006EEB8 File Offset: 0x0006D0B8
		// (set) Token: 0x06001CF1 RID: 7409 RVA: 0x0006EED5 File Offset: 0x0006D0D5
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public decimal? TuTuc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbThanhtoan.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.TuTuc, value);
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06001CF2 RID: 7410 RVA: 0x0006EEEC File Offset: 0x0006D0EC
		// (set) Token: 0x06001CF3 RID: 7411 RVA: 0x0006EF09 File Offset: 0x0006D109
		[Bindable(true)]
		[XmlAttribute("MaLydoHuy")]
		public string MaLydoHuy
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoan.Columns.MaLydoHuy);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoan.Columns.MaLydoHuy, value);
			}
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x0006EF1C File Offset: 0x0006D11C
		public static void Insert(string varMaLuotkham, long varIdBenhnhan, string varMaDoituongKcb, short? varIdDoituongKcb, short? varIdLoaidoituongKcb, DateTime varNgayThanhtoan, int varIdNhanvienThanhtoan, string varMaThanhtoan, byte varKieuThanhtoan, int? varTrangthaiIn, DateTime? varNgayIn, string varNguoiIn, DateTime? varNgayTonghop, string varNguoiTonghop, string varMaKhoaThuchien, DateTime? varNgayChot, byte? varTrangthaiChot, decimal varTongTien, decimal varBhytChitra, decimal varBnhanChitra, short? varPtramBhyt, decimal varTileChietkhau, string varKieuChietkhau, decimal varTongtienChietkhau, decimal? varTongtienChietkhauHoadon, decimal? varTongtienChietkhauChitiet, string varMaLydoChietkhau, string varNguoiTao, DateTime varNgayTao, DateTime? varNguoiSua, string varNgaySua, int? varIdCapphat, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerie, byte? varTrangthaiSeri, long? varIdHdonLog, byte varNoiTru, string varMaPttt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, DateTime? varNgayRavien, decimal? varPhuThu, decimal? varTuTuc, string varMaLydoHuy)
		{
			KcbThanhtoan kcbThanhtoan = new KcbThanhtoan();
			kcbThanhtoan.MaLuotkham = varMaLuotkham;
			kcbThanhtoan.IdBenhnhan = varIdBenhnhan;
			kcbThanhtoan.MaDoituongKcb = varMaDoituongKcb;
			kcbThanhtoan.IdDoituongKcb = varIdDoituongKcb;
			kcbThanhtoan.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbThanhtoan.NgayThanhtoan = varNgayThanhtoan;
			kcbThanhtoan.IdNhanvienThanhtoan = varIdNhanvienThanhtoan;
			kcbThanhtoan.MaThanhtoan = varMaThanhtoan;
			kcbThanhtoan.KieuThanhtoan = varKieuThanhtoan;
			kcbThanhtoan.TrangthaiIn = varTrangthaiIn;
			kcbThanhtoan.NgayIn = varNgayIn;
			kcbThanhtoan.NguoiIn = varNguoiIn;
			kcbThanhtoan.NgayTonghop = varNgayTonghop;
			kcbThanhtoan.NguoiTonghop = varNguoiTonghop;
			kcbThanhtoan.MaKhoaThuchien = varMaKhoaThuchien;
			kcbThanhtoan.NgayChot = varNgayChot;
			kcbThanhtoan.TrangthaiChot = varTrangthaiChot;
			kcbThanhtoan.TongTien = varTongTien;
			kcbThanhtoan.BhytChitra = varBhytChitra;
			kcbThanhtoan.BnhanChitra = varBnhanChitra;
			kcbThanhtoan.PtramBhyt = varPtramBhyt;
			kcbThanhtoan.TileChietkhau = varTileChietkhau;
			kcbThanhtoan.KieuChietkhau = varKieuChietkhau;
			kcbThanhtoan.TongtienChietkhau = varTongtienChietkhau;
			kcbThanhtoan.TongtienChietkhauHoadon = varTongtienChietkhauHoadon;
			kcbThanhtoan.TongtienChietkhauChitiet = varTongtienChietkhauChitiet;
			kcbThanhtoan.MaLydoChietkhau = varMaLydoChietkhau;
			kcbThanhtoan.NguoiTao = varNguoiTao;
			kcbThanhtoan.NgayTao = varNgayTao;
			kcbThanhtoan.NguoiSua = varNguoiSua;
			kcbThanhtoan.NgaySua = varNgaySua;
			kcbThanhtoan.IdCapphat = varIdCapphat;
			kcbThanhtoan.MauHoadon = varMauHoadon;
			kcbThanhtoan.KiHieu = varKiHieu;
			kcbThanhtoan.MaQuyen = varMaQuyen;
			kcbThanhtoan.Serie = varSerie;
			kcbThanhtoan.TrangthaiSeri = varTrangthaiSeri;
			kcbThanhtoan.IdHdonLog = varIdHdonLog;
			kcbThanhtoan.NoiTru = varNoiTru;
			kcbThanhtoan.MaPttt = varMaPttt;
			kcbThanhtoan.IpMaytao = varIpMaytao;
			kcbThanhtoan.IpMaysua = varIpMaysua;
			kcbThanhtoan.TenMaytao = varTenMaytao;
			kcbThanhtoan.TenMaysua = varTenMaysua;
			kcbThanhtoan.NgayRavien = varNgayRavien;
			kcbThanhtoan.PhuThu = varPhuThu;
			kcbThanhtoan.TuTuc = varTuTuc;
			kcbThanhtoan.MaLydoHuy = varMaLydoHuy;
			if (HttpContext.Current != null)
			{
				kcbThanhtoan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x0006F11C File Offset: 0x0006D31C
		public static void Update(long varIdThanhtoan, string varMaLuotkham, long varIdBenhnhan, string varMaDoituongKcb, short? varIdDoituongKcb, short? varIdLoaidoituongKcb, DateTime varNgayThanhtoan, int varIdNhanvienThanhtoan, string varMaThanhtoan, byte varKieuThanhtoan, int? varTrangthaiIn, DateTime? varNgayIn, string varNguoiIn, DateTime? varNgayTonghop, string varNguoiTonghop, string varMaKhoaThuchien, DateTime? varNgayChot, byte? varTrangthaiChot, decimal varTongTien, decimal varBhytChitra, decimal varBnhanChitra, short? varPtramBhyt, decimal varTileChietkhau, string varKieuChietkhau, decimal varTongtienChietkhau, decimal? varTongtienChietkhauHoadon, decimal? varTongtienChietkhauChitiet, string varMaLydoChietkhau, string varNguoiTao, DateTime varNgayTao, DateTime? varNguoiSua, string varNgaySua, int? varIdCapphat, string varMauHoadon, string varKiHieu, string varMaQuyen, string varSerie, byte? varTrangthaiSeri, long? varIdHdonLog, byte varNoiTru, string varMaPttt, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, DateTime? varNgayRavien, decimal? varPhuThu, decimal? varTuTuc, string varMaLydoHuy)
		{
			KcbThanhtoan kcbThanhtoan = new KcbThanhtoan();
			kcbThanhtoan.IdThanhtoan = varIdThanhtoan;
			kcbThanhtoan.MaLuotkham = varMaLuotkham;
			kcbThanhtoan.IdBenhnhan = varIdBenhnhan;
			kcbThanhtoan.MaDoituongKcb = varMaDoituongKcb;
			kcbThanhtoan.IdDoituongKcb = varIdDoituongKcb;
			kcbThanhtoan.IdLoaidoituongKcb = varIdLoaidoituongKcb;
			kcbThanhtoan.NgayThanhtoan = varNgayThanhtoan;
			kcbThanhtoan.IdNhanvienThanhtoan = varIdNhanvienThanhtoan;
			kcbThanhtoan.MaThanhtoan = varMaThanhtoan;
			kcbThanhtoan.KieuThanhtoan = varKieuThanhtoan;
			kcbThanhtoan.TrangthaiIn = varTrangthaiIn;
			kcbThanhtoan.NgayIn = varNgayIn;
			kcbThanhtoan.NguoiIn = varNguoiIn;
			kcbThanhtoan.NgayTonghop = varNgayTonghop;
			kcbThanhtoan.NguoiTonghop = varNguoiTonghop;
			kcbThanhtoan.MaKhoaThuchien = varMaKhoaThuchien;
			kcbThanhtoan.NgayChot = varNgayChot;
			kcbThanhtoan.TrangthaiChot = varTrangthaiChot;
			kcbThanhtoan.TongTien = varTongTien;
			kcbThanhtoan.BhytChitra = varBhytChitra;
			kcbThanhtoan.BnhanChitra = varBnhanChitra;
			kcbThanhtoan.PtramBhyt = varPtramBhyt;
			kcbThanhtoan.TileChietkhau = varTileChietkhau;
			kcbThanhtoan.KieuChietkhau = varKieuChietkhau;
			kcbThanhtoan.TongtienChietkhau = varTongtienChietkhau;
			kcbThanhtoan.TongtienChietkhauHoadon = varTongtienChietkhauHoadon;
			kcbThanhtoan.TongtienChietkhauChitiet = varTongtienChietkhauChitiet;
			kcbThanhtoan.MaLydoChietkhau = varMaLydoChietkhau;
			kcbThanhtoan.NguoiTao = varNguoiTao;
			kcbThanhtoan.NgayTao = varNgayTao;
			kcbThanhtoan.NguoiSua = varNguoiSua;
			kcbThanhtoan.NgaySua = varNgaySua;
			kcbThanhtoan.IdCapphat = varIdCapphat;
			kcbThanhtoan.MauHoadon = varMauHoadon;
			kcbThanhtoan.KiHieu = varKiHieu;
			kcbThanhtoan.MaQuyen = varMaQuyen;
			kcbThanhtoan.Serie = varSerie;
			kcbThanhtoan.TrangthaiSeri = varTrangthaiSeri;
			kcbThanhtoan.IdHdonLog = varIdHdonLog;
			kcbThanhtoan.NoiTru = varNoiTru;
			kcbThanhtoan.MaPttt = varMaPttt;
			kcbThanhtoan.IpMaytao = varIpMaytao;
			kcbThanhtoan.IpMaysua = varIpMaysua;
			kcbThanhtoan.TenMaytao = varTenMaytao;
			kcbThanhtoan.TenMaysua = varTenMaysua;
			kcbThanhtoan.NgayRavien = varNgayRavien;
			kcbThanhtoan.PhuThu = varPhuThu;
			kcbThanhtoan.TuTuc = varTuTuc;
			kcbThanhtoan.MaLydoHuy = varMaLydoHuy;
			kcbThanhtoan.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbThanhtoan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x0006F32C File Offset: 0x0006D52C
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[0];
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x0006F350 File Offset: 0x0006D550
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[1];
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x0006F374 File Offset: 0x0006D574
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[2];
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x0006F398 File Offset: 0x0006D598
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[3];
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06001CFA RID: 7418 RVA: 0x0006F3BC File Offset: 0x0006D5BC
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[4];
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x0006F3E0 File Offset: 0x0006D5E0
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[5];
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06001CFC RID: 7420 RVA: 0x0006F404 File Offset: 0x0006D604
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[6];
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x0006F428 File Offset: 0x0006D628
		public static TableSchema.TableColumn IdNhanvienThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[7];
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06001CFE RID: 7422 RVA: 0x0006F44C File Offset: 0x0006D64C
		public static TableSchema.TableColumn MaThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[8];
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x0006F470 File Offset: 0x0006D670
		public static TableSchema.TableColumn KieuThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[9];
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06001D00 RID: 7424 RVA: 0x0006F494 File Offset: 0x0006D694
		public static TableSchema.TableColumn TrangthaiInColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[10];
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x0006F4B8 File Offset: 0x0006D6B8
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[11];
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06001D02 RID: 7426 RVA: 0x0006F4DC File Offset: 0x0006D6DC
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[12];
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06001D03 RID: 7427 RVA: 0x0006F500 File Offset: 0x0006D700
		public static TableSchema.TableColumn NgayTonghopColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[13];
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06001D04 RID: 7428 RVA: 0x0006F524 File Offset: 0x0006D724
		public static TableSchema.TableColumn NguoiTonghopColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[14];
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x0006F548 File Offset: 0x0006D748
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[15];
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x0006F56C File Offset: 0x0006D76C
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[16];
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x0006F590 File Offset: 0x0006D790
		public static TableSchema.TableColumn TrangthaiChotColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[17];
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06001D08 RID: 7432 RVA: 0x0006F5B4 File Offset: 0x0006D7B4
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[18];
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x0006F5D8 File Offset: 0x0006D7D8
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[19];
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06001D0A RID: 7434 RVA: 0x0006F5FC File Offset: 0x0006D7FC
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[20];
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x0006F620 File Offset: 0x0006D820
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[21];
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06001D0C RID: 7436 RVA: 0x0006F644 File Offset: 0x0006D844
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[22];
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x0006F668 File Offset: 0x0006D868
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[23];
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x0006F68C File Offset: 0x0006D88C
		public static TableSchema.TableColumn TongtienChietkhauColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[24];
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x0006F6B0 File Offset: 0x0006D8B0
		public static TableSchema.TableColumn TongtienChietkhauHoadonColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[25];
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x0006F6D4 File Offset: 0x0006D8D4
		public static TableSchema.TableColumn TongtienChietkhauChitietColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[26];
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x0006F6F8 File Offset: 0x0006D8F8
		public static TableSchema.TableColumn MaLydoChietkhauColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[27];
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x0006F71C File Offset: 0x0006D91C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[28];
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x0006F740 File Offset: 0x0006D940
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[29];
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x0006F764 File Offset: 0x0006D964
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[30];
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x0006F788 File Offset: 0x0006D988
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[31];
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x0006F7AC File Offset: 0x0006D9AC
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[32];
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x0006F7D0 File Offset: 0x0006D9D0
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[33];
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x0006F7F4 File Offset: 0x0006D9F4
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[34];
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x0006F818 File Offset: 0x0006DA18
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[35];
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x0006F83C File Offset: 0x0006DA3C
		public static TableSchema.TableColumn SerieColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[36];
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x0006F860 File Offset: 0x0006DA60
		public static TableSchema.TableColumn TrangthaiSeriColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[37];
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x0006F884 File Offset: 0x0006DA84
		public static TableSchema.TableColumn IdHdonLogColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[38];
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x0006F8A8 File Offset: 0x0006DAA8
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[39];
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x0006F8CC File Offset: 0x0006DACC
		public static TableSchema.TableColumn MaPtttColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[40];
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x0006F8F0 File Offset: 0x0006DAF0
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[41];
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x0006F914 File Offset: 0x0006DB14
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[42];
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x0006F938 File Offset: 0x0006DB38
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[43];
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x0006F95C File Offset: 0x0006DB5C
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[44];
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x0006F980 File Offset: 0x0006DB80
		public static TableSchema.TableColumn NgayRavienColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[45];
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x0006F9A4 File Offset: 0x0006DBA4
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[46];
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x0006F9C8 File Offset: 0x0006DBC8
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[47];
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x0006F9EC File Offset: 0x0006DBEC
		public static TableSchema.TableColumn MaLydoHuyColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[48];
			}
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x0006FA10 File Offset: 0x0006DC10
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x0006FA28 File Offset: 0x0006DC28
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x0006FA40 File Offset: 0x0006DC40
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x0006FA48 File Offset: 0x0006DC48
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x0006FA51 File Offset: 0x0006DC51
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x0006FA5A File Offset: 0x0006DC5A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x0006FA64 File Offset: 0x0006DC64
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x0006FA7C File Offset: 0x0006DC7C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x0006FA94 File Offset: 0x0006DC94
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x0006FAAC File Offset: 0x0006DCAC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x0006FAC4 File Offset: 0x0006DCC4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x0006FADC File Offset: 0x0006DCDC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x0006FAF3 File Offset: 0x0006DCF3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x0006FAFB File Offset: 0x0006DCFB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x0006FB03 File Offset: 0x0006DD03
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x0006FB0C File Offset: 0x0006DD0C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x0006FB24 File Offset: 0x0006DD24
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x0006FB3C File Offset: 0x0006DD3C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x0006FB54 File Offset: 0x0006DD54
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x0006FB6B File Offset: 0x0006DD6B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x0006FB78 File Offset: 0x0006DD78
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x0006FB90 File Offset: 0x0006DD90
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x0006FBA8 File Offset: 0x0006DDA8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x0006FBC0 File Offset: 0x0006DDC0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x0006FBD8 File Offset: 0x0006DDD8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x0006FBF0 File Offset: 0x0006DDF0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x0006FBFC File Offset: 0x0006DDFC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x0006FC13 File Offset: 0x0006DE13
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x0006FC1C File Offset: 0x0006DE1C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x0006FC28 File Offset: 0x0006DE28
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x0006FC3F File Offset: 0x0006DE3F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x0006FC47 File Offset: 0x0006DE47
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x0006FC4F File Offset: 0x0006DE4F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x0006FC58 File Offset: 0x0006DE58
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x0006FC6F File Offset: 0x0006DE6F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x0006FC78 File Offset: 0x0006DE78
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0006FC8F File Offset: 0x0006DE8F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x0006FC98 File Offset: 0x0006DE98
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x0006FCB0 File Offset: 0x0006DEB0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x0006FCC8 File Offset: 0x0006DEC8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000DC RID: 220
		public struct Columns
		{
			// Token: 0x04000618 RID: 1560
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000619 RID: 1561
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400061A RID: 1562
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400061B RID: 1563
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x0400061C RID: 1564
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400061D RID: 1565
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x0400061E RID: 1566
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x0400061F RID: 1567
			public static string IdNhanvienThanhtoan = "id_nhanvien_thanhtoan";

			// Token: 0x04000620 RID: 1568
			public static string MaThanhtoan = "ma_thanhtoan";

			// Token: 0x04000621 RID: 1569
			public static string KieuThanhtoan = "kieu_thanhtoan";

			// Token: 0x04000622 RID: 1570
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x04000623 RID: 1571
			public static string NgayIn = "ngay_in";

			// Token: 0x04000624 RID: 1572
			public static string NguoiIn = "nguoi_in";

			// Token: 0x04000625 RID: 1573
			public static string NgayTonghop = "ngay_tonghop";

			// Token: 0x04000626 RID: 1574
			public static string NguoiTonghop = "nguoi_tonghop";

			// Token: 0x04000627 RID: 1575
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000628 RID: 1576
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000629 RID: 1577
			public static string TrangthaiChot = "trangthai_chot";

			// Token: 0x0400062A RID: 1578
			public static string TongTien = "tong_tien";

			// Token: 0x0400062B RID: 1579
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x0400062C RID: 1580
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x0400062D RID: 1581
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x0400062E RID: 1582
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x0400062F RID: 1583
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x04000630 RID: 1584
			public static string TongtienChietkhau = "tongtien_chietkhau";

			// Token: 0x04000631 RID: 1585
			public static string TongtienChietkhauHoadon = "tongtien_chietkhau_hoadon";

			// Token: 0x04000632 RID: 1586
			public static string TongtienChietkhauChitiet = "tongtien_chietkhau_chitiet";

			// Token: 0x04000633 RID: 1587
			public static string MaLydoChietkhau = "ma_lydo_chietkhau";

			// Token: 0x04000634 RID: 1588
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000635 RID: 1589
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000636 RID: 1590
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000637 RID: 1591
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000638 RID: 1592
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000639 RID: 1593
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x0400063A RID: 1594
			public static string KiHieu = "ki_hieu";

			// Token: 0x0400063B RID: 1595
			public static string MaQuyen = "ma_quyen";

			// Token: 0x0400063C RID: 1596
			public static string Serie = "serie";

			// Token: 0x0400063D RID: 1597
			public static string TrangthaiSeri = "trangthai_seri";

			// Token: 0x0400063E RID: 1598
			public static string IdHdonLog = "id_hdon_log";

			// Token: 0x0400063F RID: 1599
			public static string NoiTru = "noi_tru";

			// Token: 0x04000640 RID: 1600
			public static string MaPttt = "ma_pttt";

			// Token: 0x04000641 RID: 1601
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000642 RID: 1602
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000643 RID: 1603
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000644 RID: 1604
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000645 RID: 1605
			public static string NgayRavien = "ngay_ravien";

			// Token: 0x04000646 RID: 1606
			public static string PhuThu = "phu_thu";

			// Token: 0x04000647 RID: 1607
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000648 RID: 1608
			public static string MaLydoHuy = "ma_lydo_huy";
		}
	}
}
