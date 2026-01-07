using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000113 RID: 275
	[Serializable]
	public class KcbThanhtoan : ActiveRecord<KcbThanhtoan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002511 RID: 9489 RVA: 0x0008DCB0 File Offset: 0x0008BEB0
		public KcbThanhtoan()
		{
			KcbThanhtoan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x0008DCCF File Offset: 0x0008BECF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x0008DCDC File Offset: 0x0008BEDC
		public KcbThanhtoan(bool useDatabaseDefaults)
		{
			KcbThanhtoan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x0008DD0E File Offset: 0x0008BF0E
		public KcbThanhtoan(object keyID)
		{
			KcbThanhtoan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x0008DD2E File Offset: 0x0008BF2E
		public KcbThanhtoan(string columnName, object columnValue)
		{
			KcbThanhtoan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x0008DD4F File Offset: 0x0008BF4F
		protected static void SetSQLProps()
		{
			KcbThanhtoan.GetTableSchema();
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x0008DD58 File Offset: 0x0008BF58
		public static Query CreateQuery()
		{
			return new Query(KcbThanhtoan.Schema);
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06002518 RID: 9496 RVA: 0x0008DD74 File Offset: 0x0008BF74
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

		// Token: 0x06002519 RID: 9497 RVA: 0x0008DDA0 File Offset: 0x0008BFA0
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

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x0008F5D8 File Offset: 0x0008D7D8
		// (set) Token: 0x0600251B RID: 9499 RVA: 0x0008F5F5 File Offset: 0x0008D7F5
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

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x0008F60C File Offset: 0x0008D80C
		// (set) Token: 0x0600251D RID: 9501 RVA: 0x0008F629 File Offset: 0x0008D829
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x0008F63C File Offset: 0x0008D83C
		// (set) Token: 0x0600251F RID: 9503 RVA: 0x0008F659 File Offset: 0x0008D859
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

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06002520 RID: 9504 RVA: 0x0008F670 File Offset: 0x0008D870
		// (set) Token: 0x06002521 RID: 9505 RVA: 0x0008F68D File Offset: 0x0008D88D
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

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06002522 RID: 9506 RVA: 0x0008F6A0 File Offset: 0x0008D8A0
		// (set) Token: 0x06002523 RID: 9507 RVA: 0x0008F6BD File Offset: 0x0008D8BD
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

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06002524 RID: 9508 RVA: 0x0008F6D4 File Offset: 0x0008D8D4
		// (set) Token: 0x06002525 RID: 9509 RVA: 0x0008F6F1 File Offset: 0x0008D8F1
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

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06002526 RID: 9510 RVA: 0x0008F708 File Offset: 0x0008D908
		// (set) Token: 0x06002527 RID: 9511 RVA: 0x0008F725 File Offset: 0x0008D925
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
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

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x0008F73C File Offset: 0x0008D93C
		// (set) Token: 0x06002529 RID: 9513 RVA: 0x0008F759 File Offset: 0x0008D959
		[XmlAttribute("IdNhanvienThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x0600252A RID: 9514 RVA: 0x0008F770 File Offset: 0x0008D970
		// (set) Token: 0x0600252B RID: 9515 RVA: 0x0008F78D File Offset: 0x0008D98D
		[Bindable(true)]
		[XmlAttribute("MaThanhtoan")]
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

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x0600252C RID: 9516 RVA: 0x0008F7A0 File Offset: 0x0008D9A0
		// (set) Token: 0x0600252D RID: 9517 RVA: 0x0008F7BD File Offset: 0x0008D9BD
		[XmlAttribute("KieuThanhtoan")]
		[Bindable(true)]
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

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x0600252E RID: 9518 RVA: 0x0008F7D4 File Offset: 0x0008D9D4
		// (set) Token: 0x0600252F RID: 9519 RVA: 0x0008F7F1 File Offset: 0x0008D9F1
		[Bindable(true)]
		[XmlAttribute("TrangthaiIn")]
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

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06002530 RID: 9520 RVA: 0x0008F808 File Offset: 0x0008DA08
		// (set) Token: 0x06002531 RID: 9521 RVA: 0x0008F825 File Offset: 0x0008DA25
		[XmlAttribute("NgayIn")]
		[Bindable(true)]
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

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x0008F83C File Offset: 0x0008DA3C
		// (set) Token: 0x06002533 RID: 9523 RVA: 0x0008F859 File Offset: 0x0008DA59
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

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06002534 RID: 9524 RVA: 0x0008F86C File Offset: 0x0008DA6C
		// (set) Token: 0x06002535 RID: 9525 RVA: 0x0008F889 File Offset: 0x0008DA89
		[Bindable(true)]
		[XmlAttribute("NgayTonghop")]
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

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06002536 RID: 9526 RVA: 0x0008F8A0 File Offset: 0x0008DAA0
		// (set) Token: 0x06002537 RID: 9527 RVA: 0x0008F8BD File Offset: 0x0008DABD
		[XmlAttribute("NguoiTonghop")]
		[Bindable(true)]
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

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x0008F8D0 File Offset: 0x0008DAD0
		// (set) Token: 0x06002539 RID: 9529 RVA: 0x0008F8ED File Offset: 0x0008DAED
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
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

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x0008F900 File Offset: 0x0008DB00
		// (set) Token: 0x0600253B RID: 9531 RVA: 0x0008F91D File Offset: 0x0008DB1D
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

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x0008F934 File Offset: 0x0008DB34
		// (set) Token: 0x0600253D RID: 9533 RVA: 0x0008F951 File Offset: 0x0008DB51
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

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x0600253E RID: 9534 RVA: 0x0008F968 File Offset: 0x0008DB68
		// (set) Token: 0x0600253F RID: 9535 RVA: 0x0008F985 File Offset: 0x0008DB85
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

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x0008F99C File Offset: 0x0008DB9C
		// (set) Token: 0x06002541 RID: 9537 RVA: 0x0008F9B9 File Offset: 0x0008DBB9
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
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

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06002542 RID: 9538 RVA: 0x0008F9D0 File Offset: 0x0008DBD0
		// (set) Token: 0x06002543 RID: 9539 RVA: 0x0008F9ED File Offset: 0x0008DBED
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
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

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06002544 RID: 9540 RVA: 0x0008FA04 File Offset: 0x0008DC04
		// (set) Token: 0x06002545 RID: 9541 RVA: 0x0008FA21 File Offset: 0x0008DC21
		[XmlAttribute("PtramBhyt")]
		[Bindable(true)]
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

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x0008FA38 File Offset: 0x0008DC38
		// (set) Token: 0x06002547 RID: 9543 RVA: 0x0008FA55 File Offset: 0x0008DC55
		[XmlAttribute("TileChietkhau")]
		[Bindable(true)]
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

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x0008FA6C File Offset: 0x0008DC6C
		// (set) Token: 0x06002549 RID: 9545 RVA: 0x0008FA89 File Offset: 0x0008DC89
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

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x0008FA9C File Offset: 0x0008DC9C
		// (set) Token: 0x0600254B RID: 9547 RVA: 0x0008FAB9 File Offset: 0x0008DCB9
		[XmlAttribute("TongtienChietkhau")]
		[Bindable(true)]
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

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x0008FAD0 File Offset: 0x0008DCD0
		// (set) Token: 0x0600254D RID: 9549 RVA: 0x0008FAED File Offset: 0x0008DCED
		[Bindable(true)]
		[XmlAttribute("TongtienChietkhauHoadon")]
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

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x0600254E RID: 9550 RVA: 0x0008FB04 File Offset: 0x0008DD04
		// (set) Token: 0x0600254F RID: 9551 RVA: 0x0008FB21 File Offset: 0x0008DD21
		[XmlAttribute("TongtienChietkhauChitiet")]
		[Bindable(true)]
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

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x0008FB38 File Offset: 0x0008DD38
		// (set) Token: 0x06002551 RID: 9553 RVA: 0x0008FB55 File Offset: 0x0008DD55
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

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x0008FB68 File Offset: 0x0008DD68
		// (set) Token: 0x06002553 RID: 9555 RVA: 0x0008FB85 File Offset: 0x0008DD85
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06002554 RID: 9556 RVA: 0x0008FB98 File Offset: 0x0008DD98
		// (set) Token: 0x06002555 RID: 9557 RVA: 0x0008FBB5 File Offset: 0x0008DDB5
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06002556 RID: 9558 RVA: 0x0008FBCC File Offset: 0x0008DDCC
		// (set) Token: 0x06002557 RID: 9559 RVA: 0x0008FBE9 File Offset: 0x0008DDE9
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

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x0008FC00 File Offset: 0x0008DE00
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x0008FC1D File Offset: 0x0008DE1D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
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

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x0008FC30 File Offset: 0x0008DE30
		// (set) Token: 0x0600255B RID: 9563 RVA: 0x0008FC4D File Offset: 0x0008DE4D
		[Bindable(true)]
		[XmlAttribute("IdCapphat")]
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

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x0600255C RID: 9564 RVA: 0x0008FC64 File Offset: 0x0008DE64
		// (set) Token: 0x0600255D RID: 9565 RVA: 0x0008FC81 File Offset: 0x0008DE81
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

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x0600255E RID: 9566 RVA: 0x0008FC94 File Offset: 0x0008DE94
		// (set) Token: 0x0600255F RID: 9567 RVA: 0x0008FCB1 File Offset: 0x0008DEB1
		[Bindable(true)]
		[XmlAttribute("KiHieu")]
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

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x0008FCC4 File Offset: 0x0008DEC4
		// (set) Token: 0x06002561 RID: 9569 RVA: 0x0008FCE1 File Offset: 0x0008DEE1
		[XmlAttribute("MaQuyen")]
		[Bindable(true)]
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

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06002562 RID: 9570 RVA: 0x0008FCF4 File Offset: 0x0008DEF4
		// (set) Token: 0x06002563 RID: 9571 RVA: 0x0008FD11 File Offset: 0x0008DF11
		[XmlAttribute("Serie")]
		[Bindable(true)]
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

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06002564 RID: 9572 RVA: 0x0008FD24 File Offset: 0x0008DF24
		// (set) Token: 0x06002565 RID: 9573 RVA: 0x0008FD41 File Offset: 0x0008DF41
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

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06002566 RID: 9574 RVA: 0x0008FD58 File Offset: 0x0008DF58
		// (set) Token: 0x06002567 RID: 9575 RVA: 0x0008FD75 File Offset: 0x0008DF75
		[XmlAttribute("IdHdonLog")]
		[Bindable(true)]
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

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06002568 RID: 9576 RVA: 0x0008FD8C File Offset: 0x0008DF8C
		// (set) Token: 0x06002569 RID: 9577 RVA: 0x0008FDA9 File Offset: 0x0008DFA9
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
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

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x0600256A RID: 9578 RVA: 0x0008FDC0 File Offset: 0x0008DFC0
		// (set) Token: 0x0600256B RID: 9579 RVA: 0x0008FDDD File Offset: 0x0008DFDD
		[Bindable(true)]
		[XmlAttribute("MaPttt")]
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

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x0600256C RID: 9580 RVA: 0x0008FDF0 File Offset: 0x0008DFF0
		// (set) Token: 0x0600256D RID: 9581 RVA: 0x0008FE0D File Offset: 0x0008E00D
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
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

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x0600256E RID: 9582 RVA: 0x0008FE20 File Offset: 0x0008E020
		// (set) Token: 0x0600256F RID: 9583 RVA: 0x0008FE3D File Offset: 0x0008E03D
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

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06002570 RID: 9584 RVA: 0x0008FE50 File Offset: 0x0008E050
		// (set) Token: 0x06002571 RID: 9585 RVA: 0x0008FE6D File Offset: 0x0008E06D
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

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06002572 RID: 9586 RVA: 0x0008FE80 File Offset: 0x0008E080
		// (set) Token: 0x06002573 RID: 9587 RVA: 0x0008FE9D File Offset: 0x0008E09D
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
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

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06002574 RID: 9588 RVA: 0x0008FEB0 File Offset: 0x0008E0B0
		// (set) Token: 0x06002575 RID: 9589 RVA: 0x0008FECD File Offset: 0x0008E0CD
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

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06002576 RID: 9590 RVA: 0x0008FEE4 File Offset: 0x0008E0E4
		// (set) Token: 0x06002577 RID: 9591 RVA: 0x0008FF01 File Offset: 0x0008E101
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

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06002578 RID: 9592 RVA: 0x0008FF18 File Offset: 0x0008E118
		// (set) Token: 0x06002579 RID: 9593 RVA: 0x0008FF35 File Offset: 0x0008E135
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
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

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x0600257A RID: 9594 RVA: 0x0008FF4C File Offset: 0x0008E14C
		// (set) Token: 0x0600257B RID: 9595 RVA: 0x0008FF69 File Offset: 0x0008E169
		[XmlAttribute("MaLydoHuy")]
		[Bindable(true)]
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

		// Token: 0x0600257C RID: 9596 RVA: 0x0008FF7C File Offset: 0x0008E17C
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

		// Token: 0x0600257D RID: 9597 RVA: 0x0009017C File Offset: 0x0008E37C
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

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x0600257E RID: 9598 RVA: 0x0009038C File Offset: 0x0008E58C
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[0];
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x0600257F RID: 9599 RVA: 0x000903B0 File Offset: 0x0008E5B0
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[1];
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06002580 RID: 9600 RVA: 0x000903D4 File Offset: 0x0008E5D4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[2];
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06002581 RID: 9601 RVA: 0x000903F8 File Offset: 0x0008E5F8
		public static TableSchema.TableColumn MaDoituongKcbColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[3];
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06002582 RID: 9602 RVA: 0x0009041C File Offset: 0x0008E61C
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[4];
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06002583 RID: 9603 RVA: 0x00090440 File Offset: 0x0008E640
		public static TableSchema.TableColumn IdLoaidoituongKcbColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[5];
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06002584 RID: 9604 RVA: 0x00090464 File Offset: 0x0008E664
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[6];
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06002585 RID: 9605 RVA: 0x00090488 File Offset: 0x0008E688
		public static TableSchema.TableColumn IdNhanvienThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[7];
			}
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06002586 RID: 9606 RVA: 0x000904AC File Offset: 0x0008E6AC
		public static TableSchema.TableColumn MaThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[8];
			}
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06002587 RID: 9607 RVA: 0x000904D0 File Offset: 0x0008E6D0
		public static TableSchema.TableColumn KieuThanhtoanColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[9];
			}
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06002588 RID: 9608 RVA: 0x000904F4 File Offset: 0x0008E6F4
		public static TableSchema.TableColumn TrangthaiInColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[10];
			}
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x00090518 File Offset: 0x0008E718
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[11];
			}
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x0009053C File Offset: 0x0008E73C
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[12];
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x00090560 File Offset: 0x0008E760
		public static TableSchema.TableColumn NgayTonghopColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[13];
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x0600258C RID: 9612 RVA: 0x00090584 File Offset: 0x0008E784
		public static TableSchema.TableColumn NguoiTonghopColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[14];
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x0600258D RID: 9613 RVA: 0x000905A8 File Offset: 0x0008E7A8
		public static TableSchema.TableColumn MaKhoaThuchienColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[15];
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x0600258E RID: 9614 RVA: 0x000905CC File Offset: 0x0008E7CC
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[16];
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x0600258F RID: 9615 RVA: 0x000905F0 File Offset: 0x0008E7F0
		public static TableSchema.TableColumn TrangthaiChotColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[17];
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06002590 RID: 9616 RVA: 0x00090614 File Offset: 0x0008E814
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[18];
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06002591 RID: 9617 RVA: 0x00090638 File Offset: 0x0008E838
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[19];
			}
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06002592 RID: 9618 RVA: 0x0009065C File Offset: 0x0008E85C
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[20];
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06002593 RID: 9619 RVA: 0x00090680 File Offset: 0x0008E880
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[21];
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06002594 RID: 9620 RVA: 0x000906A4 File Offset: 0x0008E8A4
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[22];
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06002595 RID: 9621 RVA: 0x000906C8 File Offset: 0x0008E8C8
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[23];
			}
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06002596 RID: 9622 RVA: 0x000906EC File Offset: 0x0008E8EC
		public static TableSchema.TableColumn TongtienChietkhauColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[24];
			}
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x00090710 File Offset: 0x0008E910
		public static TableSchema.TableColumn TongtienChietkhauHoadonColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[25];
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06002598 RID: 9624 RVA: 0x00090734 File Offset: 0x0008E934
		public static TableSchema.TableColumn TongtienChietkhauChitietColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[26];
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x00090758 File Offset: 0x0008E958
		public static TableSchema.TableColumn MaLydoChietkhauColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[27];
			}
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x0600259A RID: 9626 RVA: 0x0009077C File Offset: 0x0008E97C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[28];
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x000907A0 File Offset: 0x0008E9A0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[29];
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x0600259C RID: 9628 RVA: 0x000907C4 File Offset: 0x0008E9C4
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[30];
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x000907E8 File Offset: 0x0008E9E8
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[31];
			}
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x0009080C File Offset: 0x0008EA0C
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[32];
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x00090830 File Offset: 0x0008EA30
		public static TableSchema.TableColumn MauHoadonColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[33];
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x00090854 File Offset: 0x0008EA54
		public static TableSchema.TableColumn KiHieuColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[34];
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x00090878 File Offset: 0x0008EA78
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[35];
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x060025A2 RID: 9634 RVA: 0x0009089C File Offset: 0x0008EA9C
		public static TableSchema.TableColumn SerieColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[36];
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x000908C0 File Offset: 0x0008EAC0
		public static TableSchema.TableColumn TrangthaiSeriColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[37];
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x060025A4 RID: 9636 RVA: 0x000908E4 File Offset: 0x0008EAE4
		public static TableSchema.TableColumn IdHdonLogColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[38];
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x00090908 File Offset: 0x0008EB08
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[39];
			}
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x060025A6 RID: 9638 RVA: 0x0009092C File Offset: 0x0008EB2C
		public static TableSchema.TableColumn MaPtttColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[40];
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x00090950 File Offset: 0x0008EB50
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[41];
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x060025A8 RID: 9640 RVA: 0x00090974 File Offset: 0x0008EB74
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[42];
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x00090998 File Offset: 0x0008EB98
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[43];
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x000909BC File Offset: 0x0008EBBC
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[44];
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x000909E0 File Offset: 0x0008EBE0
		public static TableSchema.TableColumn NgayRavienColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[45];
			}
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x00090A04 File Offset: 0x0008EC04
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[46];
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x00090A28 File Offset: 0x0008EC28
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[47];
			}
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x060025AE RID: 9646 RVA: 0x00090A4C File Offset: 0x0008EC4C
		public static TableSchema.TableColumn MaLydoHuyColumn
		{
			get
			{
				return KcbThanhtoan.Schema.Columns[48];
			}
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x00090A70 File Offset: 0x0008EC70
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x00090A88 File Offset: 0x0008EC88
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x00090AA0 File Offset: 0x0008ECA0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x00090AA8 File Offset: 0x0008ECA8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x00090AB1 File Offset: 0x0008ECB1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x00090ABA File Offset: 0x0008ECBA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x00090AC4 File Offset: 0x0008ECC4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x00090ADC File Offset: 0x0008ECDC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x00090AF4 File Offset: 0x0008ECF4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x00090B0C File Offset: 0x0008ED0C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x00090B24 File Offset: 0x0008ED24
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x00090B3C File Offset: 0x0008ED3C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x00090B53 File Offset: 0x0008ED53
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x00090B5B File Offset: 0x0008ED5B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x00090B63 File Offset: 0x0008ED63
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x00090B6C File Offset: 0x0008ED6C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x00090B84 File Offset: 0x0008ED84
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x00090B9C File Offset: 0x0008ED9C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x00090BB4 File Offset: 0x0008EDB4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x00090BCB File Offset: 0x0008EDCB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x00090BD8 File Offset: 0x0008EDD8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x00090BF0 File Offset: 0x0008EDF0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x00090C08 File Offset: 0x0008EE08
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x00090C20 File Offset: 0x0008EE20
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x00090C38 File Offset: 0x0008EE38
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x00090C50 File Offset: 0x0008EE50
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x00090C5C File Offset: 0x0008EE5C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x00090C73 File Offset: 0x0008EE73
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x00090C7C File Offset: 0x0008EE7C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x00090C88 File Offset: 0x0008EE88
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x00090C9F File Offset: 0x0008EE9F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x00090CA7 File Offset: 0x0008EEA7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x00090CAF File Offset: 0x0008EEAF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x00090CB8 File Offset: 0x0008EEB8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x00090CCF File Offset: 0x0008EECF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x00090CD8 File Offset: 0x0008EED8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x00090CEF File Offset: 0x0008EEEF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x00090CF8 File Offset: 0x0008EEF8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x00090D10 File Offset: 0x0008EF10
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x00090D28 File Offset: 0x0008EF28
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000114 RID: 276
		public struct Columns
		{
			// Token: 0x0400080A RID: 2058
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x0400080B RID: 2059
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400080C RID: 2060
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400080D RID: 2061
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x0400080E RID: 2062
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x0400080F RID: 2063
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000810 RID: 2064
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000811 RID: 2065
			public static string IdNhanvienThanhtoan = "id_nhanvien_thanhtoan";

			// Token: 0x04000812 RID: 2066
			public static string MaThanhtoan = "ma_thanhtoan";

			// Token: 0x04000813 RID: 2067
			public static string KieuThanhtoan = "kieu_thanhtoan";

			// Token: 0x04000814 RID: 2068
			public static string TrangthaiIn = "trangthai_in";

			// Token: 0x04000815 RID: 2069
			public static string NgayIn = "ngay_in";

			// Token: 0x04000816 RID: 2070
			public static string NguoiIn = "nguoi_in";

			// Token: 0x04000817 RID: 2071
			public static string NgayTonghop = "ngay_tonghop";

			// Token: 0x04000818 RID: 2072
			public static string NguoiTonghop = "nguoi_tonghop";

			// Token: 0x04000819 RID: 2073
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x0400081A RID: 2074
			public static string NgayChot = "ngay_chot";

			// Token: 0x0400081B RID: 2075
			public static string TrangthaiChot = "trangthai_chot";

			// Token: 0x0400081C RID: 2076
			public static string TongTien = "tong_tien";

			// Token: 0x0400081D RID: 2077
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x0400081E RID: 2078
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x0400081F RID: 2079
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000820 RID: 2080
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x04000821 RID: 2081
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x04000822 RID: 2082
			public static string TongtienChietkhau = "tongtien_chietkhau";

			// Token: 0x04000823 RID: 2083
			public static string TongtienChietkhauHoadon = "tongtien_chietkhau_hoadon";

			// Token: 0x04000824 RID: 2084
			public static string TongtienChietkhauChitiet = "tongtien_chietkhau_chitiet";

			// Token: 0x04000825 RID: 2085
			public static string MaLydoChietkhau = "ma_lydo_chietkhau";

			// Token: 0x04000826 RID: 2086
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000827 RID: 2087
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000828 RID: 2088
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000829 RID: 2089
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400082A RID: 2090
			public static string IdCapphat = "id_capphat";

			// Token: 0x0400082B RID: 2091
			public static string MauHoadon = "mau_hoadon";

			// Token: 0x0400082C RID: 2092
			public static string KiHieu = "ki_hieu";

			// Token: 0x0400082D RID: 2093
			public static string MaQuyen = "ma_quyen";

			// Token: 0x0400082E RID: 2094
			public static string Serie = "serie";

			// Token: 0x0400082F RID: 2095
			public static string TrangthaiSeri = "trangthai_seri";

			// Token: 0x04000830 RID: 2096
			public static string IdHdonLog = "id_hdon_log";

			// Token: 0x04000831 RID: 2097
			public static string NoiTru = "noi_tru";

			// Token: 0x04000832 RID: 2098
			public static string MaPttt = "ma_pttt";

			// Token: 0x04000833 RID: 2099
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000834 RID: 2100
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000835 RID: 2101
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000836 RID: 2102
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000837 RID: 2103
			public static string NgayRavien = "ngay_ravien";

			// Token: 0x04000838 RID: 2104
			public static string PhuThu = "phu_thu";

			// Token: 0x04000839 RID: 2105
			public static string TuTuc = "tu_tuc";

			// Token: 0x0400083A RID: 2106
			public static string MaLydoHuy = "ma_lydo_huy";
		}
	}
}
