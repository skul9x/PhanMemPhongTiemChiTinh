using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007F RID: 127
	[Serializable]
	public class DmucThuoc : ActiveRecord<DmucThuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000C1B RID: 3099 RVA: 0x00027C7C File Offset: 0x00025E7C
		public DmucThuoc()
		{
			DmucThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x00027C9B File Offset: 0x00025E9B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00027CA8 File Offset: 0x00025EA8
		public DmucThuoc(bool useDatabaseDefaults)
		{
			DmucThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00027CDA File Offset: 0x00025EDA
		public DmucThuoc(object keyID)
		{
			DmucThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00027CFA File Offset: 0x00025EFA
		public DmucThuoc(string columnName, object columnValue)
		{
			DmucThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00027D1B File Offset: 0x00025F1B
		protected static void SetSQLProps()
		{
			DmucThuoc.GetTableSchema();
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00027D24 File Offset: 0x00025F24
		public static Query CreateQuery()
		{
			return new Query(DmucThuoc.Schema);
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x00027D40 File Offset: 0x00025F40
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucThuoc>.BaseSchema == null)
				{
					DmucThuoc.SetSQLProps();
				}
				return RecordBase<DmucThuoc>.BaseSchema;
			}
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00027D6C File Offset: 0x00025F6C
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucThuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_thuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thuoc";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "ma_thuoc";
				tableColumn2.DataType = DbType.AnsiString;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_QD40";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_QDTinh";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "QD31";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_loaithuoc";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "tinh_chat";
				tableColumn7.DataType = DbType.Byte;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "((0))";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ten_thuoc";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 200;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ten_bhyt";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 200;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "don_gia";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ma_donvitinh";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "mota_them";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 255;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "hoat_chat";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 255;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ham_luong";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 255;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "hang_sanxuat";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 100;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "so_dangky";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nuoc_sanxuat";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 100;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "trang_thai";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "((1))";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "dang_baoche";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 200;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "gioihan_kedon";
				tableColumn20.DataType = DbType.Int16;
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
				tableColumn21.ColumnName = "donvi_but";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "kieu_thuocvattu";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 10;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "noitru_ngoaitru";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 5;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "tu_tuc";
				tableColumn24.DataType = DbType.Byte;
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
				tableColumn25.ColumnName = "gia_bhyt";
				tableColumn25.DataType = DbType.Decimal;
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
				tableColumn26.ColumnName = "phuthu_dungtuyen";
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
				tableColumn27.ColumnName = "phuthu_traituyen";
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
				tableColumn28.ColumnName = "co_chiathuoc";
				tableColumn28.DataType = DbType.Byte;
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
				tableColumn29.ColumnName = "sluong_chia";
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
				tableColumn30.ColumnName = "dongia_chia";
				tableColumn30.DataType = DbType.Decimal;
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
				tableColumn31.ColumnName = "ma_dvichia";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 20;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "nguoi_tao";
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
				tableColumn33.ColumnName = "ngay_tao";
				tableColumn33.DataType = DbType.DateTime;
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
				tableColumn34.ColumnName = "ngay_sua";
				tableColumn34.DataType = DbType.DateTime;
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
				tableColumn35.ColumnName = "nguoi_sua";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 50;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "kieu_biendong";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 30;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "cach_sudung";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 20;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "single_service";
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
				tableColumn39.ColumnName = "sluong_vuottran";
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
				tableColumn40.ColumnName = "LastActionName";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 100;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "gia_dv";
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
				tableColumn42.ColumnName = "cong_bo";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 20;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "id_nhathau";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 20;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "loai_thau";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 30;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "nhom_thau";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 20;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "id_hoatchat";
				tableColumn46.DataType = DbType.Int32;
				tableColumn46.MaxLength = 0;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "((-1))";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "canh_bao";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 255;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				RecordBase<DmucThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_thuoc", table);
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x000294CC File Offset: 0x000276CC
		// (set) Token: 0x06000C25 RID: 3109 RVA: 0x000294E9 File Offset: 0x000276E9
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(DmucThuoc.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x00029500 File Offset: 0x00027700
		// (set) Token: 0x06000C27 RID: 3111 RVA: 0x0002951D File Offset: 0x0002771D
		[Bindable(true)]
		[XmlAttribute("MaThuoc")]
		public string MaThuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.MaThuoc);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.MaThuoc, value);
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x00029530 File Offset: 0x00027730
		// (set) Token: 0x06000C29 RID: 3113 RVA: 0x0002954D File Offset: 0x0002774D
		[XmlAttribute("MaQD40")]
		[Bindable(true)]
		public string MaQD40
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.MaQD40);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.MaQD40, value);
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x00029560 File Offset: 0x00027760
		// (set) Token: 0x06000C2B RID: 3115 RVA: 0x0002957D File Offset: 0x0002777D
		[Bindable(true)]
		[XmlAttribute("MaQDTinh")]
		public string MaQDTinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.MaQDTinh);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.MaQDTinh, value);
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x00029590 File Offset: 0x00027790
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x000295AD File Offset: 0x000277AD
		[XmlAttribute("QD31")]
		[Bindable(true)]
		public string QD31
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.QD31);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.QD31, value);
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x000295C0 File Offset: 0x000277C0
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x000295DD File Offset: 0x000277DD
		[XmlAttribute("IdLoaithuoc")]
		[Bindable(true)]
		public short IdLoaithuoc
		{
			get
			{
				return base.GetColumnValue<short>(DmucThuoc.Columns.IdLoaithuoc);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.IdLoaithuoc, value);
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x000295F4 File Offset: 0x000277F4
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x00029611 File Offset: 0x00027811
		[Bindable(true)]
		[XmlAttribute("TinhChat")]
		public byte TinhChat
		{
			get
			{
				return base.GetColumnValue<byte>(DmucThuoc.Columns.TinhChat);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.TinhChat, value);
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x00029628 File Offset: 0x00027828
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x00029645 File Offset: 0x00027845
		[Bindable(true)]
		[XmlAttribute("TenThuoc")]
		public string TenThuoc
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.TenThuoc);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.TenThuoc, value);
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x00029658 File Offset: 0x00027858
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x00029675 File Offset: 0x00027875
		[Bindable(true)]
		[XmlAttribute("TenBhyt")]
		public string TenBhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.TenBhyt);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.TenBhyt, value);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00029688 File Offset: 0x00027888
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x000296A5 File Offset: 0x000278A5
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucThuoc.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.DonGia, value);
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x000296BC File Offset: 0x000278BC
		// (set) Token: 0x06000C39 RID: 3129 RVA: 0x000296D9 File Offset: 0x000278D9
		[XmlAttribute("MaDonvitinh")]
		[Bindable(true)]
		public string MaDonvitinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.MaDonvitinh);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.MaDonvitinh, value);
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x000296EC File Offset: 0x000278EC
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x00029709 File Offset: 0x00027909
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.MotaThem, value);
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x0002971C File Offset: 0x0002791C
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x00029739 File Offset: 0x00027939
		[Bindable(true)]
		[XmlAttribute("HoatChat")]
		public string HoatChat
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.HoatChat);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.HoatChat, value);
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x0002974C File Offset: 0x0002794C
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x00029769 File Offset: 0x00027969
		[XmlAttribute("HamLuong")]
		[Bindable(true)]
		public string HamLuong
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.HamLuong);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.HamLuong, value);
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x0002977C File Offset: 0x0002797C
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00029799 File Offset: 0x00027999
		[XmlAttribute("HangSanxuat")]
		[Bindable(true)]
		public string HangSanxuat
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.HangSanxuat);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.HangSanxuat, value);
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x000297AC File Offset: 0x000279AC
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x000297C9 File Offset: 0x000279C9
		[Bindable(true)]
		[XmlAttribute("SoDangky")]
		public string SoDangky
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.SoDangky);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.SoDangky, value);
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x000297DC File Offset: 0x000279DC
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x000297F9 File Offset: 0x000279F9
		[Bindable(true)]
		[XmlAttribute("NuocSanxuat")]
		public string NuocSanxuat
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.NuocSanxuat);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.NuocSanxuat, value);
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x0002980C File Offset: 0x00027A0C
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x00029829 File Offset: 0x00027A29
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(DmucThuoc.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.TrangThai, value);
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00029840 File Offset: 0x00027A40
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x0002985D File Offset: 0x00027A5D
		[Bindable(true)]
		[XmlAttribute("DangBaoche")]
		public string DangBaoche
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.DangBaoche);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.DangBaoche, value);
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00029870 File Offset: 0x00027A70
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0002988D File Offset: 0x00027A8D
		[XmlAttribute("GioihanKedon")]
		[Bindable(true)]
		public short? GioihanKedon
		{
			get
			{
				return base.GetColumnValue<short?>(DmucThuoc.Columns.GioihanKedon);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.GioihanKedon, value);
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x000298A4 File Offset: 0x00027AA4
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x000298C1 File Offset: 0x00027AC1
		[Bindable(true)]
		[XmlAttribute("DonviBut")]
		public int? DonviBut
		{
			get
			{
				return base.GetColumnValue<int?>(DmucThuoc.Columns.DonviBut);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.DonviBut, value);
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x000298D8 File Offset: 0x00027AD8
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x000298F5 File Offset: 0x00027AF5
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x00029908 File Offset: 0x00027B08
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x00029925 File Offset: 0x00027B25
		[XmlAttribute("NoitruNgoaitru")]
		[Bindable(true)]
		public string NoitruNgoaitru
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.NoitruNgoaitru);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.NoitruNgoaitru, value);
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x00029938 File Offset: 0x00027B38
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x00029955 File Offset: 0x00027B55
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucThuoc.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.TuTuc, value);
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0002996C File Offset: 0x00027B6C
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x00029989 File Offset: 0x00027B89
		[Bindable(true)]
		[XmlAttribute("GiaBhyt")]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucThuoc.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x000299A0 File Offset: 0x00027BA0
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x000299BD File Offset: 0x00027BBD
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucThuoc.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x000299D4 File Offset: 0x00027BD4
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x000299F1 File Offset: 0x00027BF1
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucThuoc.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x00029A08 File Offset: 0x00027C08
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x00029A25 File Offset: 0x00027C25
		[XmlAttribute("CoChiathuoc")]
		[Bindable(true)]
		public byte? CoChiathuoc
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucThuoc.Columns.CoChiathuoc);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.CoChiathuoc, value);
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x00029A3C File Offset: 0x00027C3C
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x00029A59 File Offset: 0x00027C59
		[Bindable(true)]
		[XmlAttribute("SluongChia")]
		public int? SluongChia
		{
			get
			{
				return base.GetColumnValue<int?>(DmucThuoc.Columns.SluongChia);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.SluongChia, value);
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x00029A70 File Offset: 0x00027C70
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x00029A8D File Offset: 0x00027C8D
		[XmlAttribute("DongiaChia")]
		[Bindable(true)]
		public decimal? DongiaChia
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucThuoc.Columns.DongiaChia);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.DongiaChia, value);
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00029AA4 File Offset: 0x00027CA4
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x00029AC1 File Offset: 0x00027CC1
		[XmlAttribute("MaDvichia")]
		[Bindable(true)]
		public string MaDvichia
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.MaDvichia);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.MaDvichia, value);
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00029AD4 File Offset: 0x00027CD4
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x00029AF1 File Offset: 0x00027CF1
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00029B04 File Offset: 0x00027D04
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x00029B21 File Offset: 0x00027D21
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucThuoc.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.NgayTao, value);
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x00029B38 File Offset: 0x00027D38
		// (set) Token: 0x06000C67 RID: 3175 RVA: 0x00029B55 File Offset: 0x00027D55
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucThuoc.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.NgaySua, value);
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x00029B6C File Offset: 0x00027D6C
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x00029B89 File Offset: 0x00027D89
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x00029B9C File Offset: 0x00027D9C
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x00029BB9 File Offset: 0x00027DB9
		[Bindable(true)]
		[XmlAttribute("KieuBiendong")]
		public string KieuBiendong
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.KieuBiendong);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.KieuBiendong, value);
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00029BCC File Offset: 0x00027DCC
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x00029BE9 File Offset: 0x00027DE9
		[Bindable(true)]
		[XmlAttribute("CachSudung")]
		public string CachSudung
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.CachSudung);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.CachSudung, value);
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x00029BFC File Offset: 0x00027DFC
		// (set) Token: 0x06000C6F RID: 3183 RVA: 0x00029C19 File Offset: 0x00027E19
		[XmlAttribute("SingleService")]
		[Bindable(true)]
		public byte? SingleService
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucThuoc.Columns.SingleService);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.SingleService, value);
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x00029C30 File Offset: 0x00027E30
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x00029C4D File Offset: 0x00027E4D
		[XmlAttribute("SluongVuottran")]
		[Bindable(true)]
		public int? SluongVuottran
		{
			get
			{
				return base.GetColumnValue<int?>(DmucThuoc.Columns.SluongVuottran);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.SluongVuottran, value);
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x00029C64 File Offset: 0x00027E64
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x00029C81 File Offset: 0x00027E81
		[XmlAttribute("LastActionName")]
		[Bindable(true)]
		public string LastActionName
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.LastActionName);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.LastActionName, value);
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x00029C94 File Offset: 0x00027E94
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x00029CB1 File Offset: 0x00027EB1
		[XmlAttribute("GiaDv")]
		[Bindable(true)]
		public decimal? GiaDv
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucThuoc.Columns.GiaDv);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.GiaDv, value);
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x00029CC8 File Offset: 0x00027EC8
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x00029CE5 File Offset: 0x00027EE5
		[Bindable(true)]
		[XmlAttribute("CongBo")]
		public string CongBo
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.CongBo);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.CongBo, value);
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00029CF8 File Offset: 0x00027EF8
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x00029D15 File Offset: 0x00027F15
		[XmlAttribute("IdNhathau")]
		[Bindable(true)]
		public string IdNhathau
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.IdNhathau);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.IdNhathau, value);
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x00029D28 File Offset: 0x00027F28
		// (set) Token: 0x06000C7B RID: 3195 RVA: 0x00029D45 File Offset: 0x00027F45
		[XmlAttribute("LoaiThau")]
		[Bindable(true)]
		public string LoaiThau
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.LoaiThau);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.LoaiThau, value);
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000C7C RID: 3196 RVA: 0x00029D58 File Offset: 0x00027F58
		// (set) Token: 0x06000C7D RID: 3197 RVA: 0x00029D75 File Offset: 0x00027F75
		[Bindable(true)]
		[XmlAttribute("NhomThau")]
		public string NhomThau
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.NhomThau);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.NhomThau, value);
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x00029D88 File Offset: 0x00027F88
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x00029DA5 File Offset: 0x00027FA5
		[Bindable(true)]
		[XmlAttribute("IdHoatchat")]
		public int? IdHoatchat
		{
			get
			{
				return base.GetColumnValue<int?>(DmucThuoc.Columns.IdHoatchat);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.IdHoatchat, value);
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x00029DBC File Offset: 0x00027FBC
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x00029DD9 File Offset: 0x00027FD9
		[XmlAttribute("CanhBao")]
		[Bindable(true)]
		public string CanhBao
		{
			get
			{
				return base.GetColumnValue<string>(DmucThuoc.Columns.CanhBao);
			}
			set
			{
				base.SetColumnValue(DmucThuoc.Columns.CanhBao, value);
			}
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x00029DEC File Offset: 0x00027FEC
		public static void Insert(string varMaThuoc, string varMaQD40, string varMaQDTinh, string varQD31, short varIdLoaithuoc, byte varTinhChat, string varTenThuoc, string varTenBhyt, decimal varDonGia, string varMaDonvitinh, string varMotaThem, string varHoatChat, string varHamLuong, string varHangSanxuat, string varSoDangky, string varNuocSanxuat, byte varTrangThai, string varDangBaoche, short? varGioihanKedon, int? varDonviBut, string varKieuThuocvattu, string varNoitruNgoaitru, byte? varTuTuc, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varCoChiathuoc, int? varSluongChia, decimal? varDongiaChia, string varMaDvichia, string varNguoiTao, DateTime? varNgayTao, DateTime? varNgaySua, string varNguoiSua, string varKieuBiendong, string varCachSudung, byte? varSingleService, int? varSluongVuottran, string varLastActionName, decimal? varGiaDv, string varCongBo, string varIdNhathau, string varLoaiThau, string varNhomThau, int? varIdHoatchat, string varCanhBao)
		{
			DmucThuoc dmucThuoc = new DmucThuoc();
			dmucThuoc.MaThuoc = varMaThuoc;
			dmucThuoc.MaQD40 = varMaQD40;
			dmucThuoc.MaQDTinh = varMaQDTinh;
			dmucThuoc.QD31 = varQD31;
			dmucThuoc.IdLoaithuoc = varIdLoaithuoc;
			dmucThuoc.TinhChat = varTinhChat;
			dmucThuoc.TenThuoc = varTenThuoc;
			dmucThuoc.TenBhyt = varTenBhyt;
			dmucThuoc.DonGia = varDonGia;
			dmucThuoc.MaDonvitinh = varMaDonvitinh;
			dmucThuoc.MotaThem = varMotaThem;
			dmucThuoc.HoatChat = varHoatChat;
			dmucThuoc.HamLuong = varHamLuong;
			dmucThuoc.HangSanxuat = varHangSanxuat;
			dmucThuoc.SoDangky = varSoDangky;
			dmucThuoc.NuocSanxuat = varNuocSanxuat;
			dmucThuoc.TrangThai = varTrangThai;
			dmucThuoc.DangBaoche = varDangBaoche;
			dmucThuoc.GioihanKedon = varGioihanKedon;
			dmucThuoc.DonviBut = varDonviBut;
			dmucThuoc.KieuThuocvattu = varKieuThuocvattu;
			dmucThuoc.NoitruNgoaitru = varNoitruNgoaitru;
			dmucThuoc.TuTuc = varTuTuc;
			dmucThuoc.GiaBhyt = varGiaBhyt;
			dmucThuoc.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucThuoc.PhuthuTraituyen = varPhuthuTraituyen;
			dmucThuoc.CoChiathuoc = varCoChiathuoc;
			dmucThuoc.SluongChia = varSluongChia;
			dmucThuoc.DongiaChia = varDongiaChia;
			dmucThuoc.MaDvichia = varMaDvichia;
			dmucThuoc.NguoiTao = varNguoiTao;
			dmucThuoc.NgayTao = varNgayTao;
			dmucThuoc.NgaySua = varNgaySua;
			dmucThuoc.NguoiSua = varNguoiSua;
			dmucThuoc.KieuBiendong = varKieuBiendong;
			dmucThuoc.CachSudung = varCachSudung;
			dmucThuoc.SingleService = varSingleService;
			dmucThuoc.SluongVuottran = varSluongVuottran;
			dmucThuoc.LastActionName = varLastActionName;
			dmucThuoc.GiaDv = varGiaDv;
			dmucThuoc.CongBo = varCongBo;
			dmucThuoc.IdNhathau = varIdNhathau;
			dmucThuoc.LoaiThau = varLoaiThau;
			dmucThuoc.NhomThau = varNhomThau;
			dmucThuoc.IdHoatchat = varIdHoatchat;
			dmucThuoc.CanhBao = varCanhBao;
			if (HttpContext.Current != null)
			{
				dmucThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00029FDC File Offset: 0x000281DC
		public static void Update(int varIdThuoc, string varMaThuoc, string varMaQD40, string varMaQDTinh, string varQD31, short varIdLoaithuoc, byte varTinhChat, string varTenThuoc, string varTenBhyt, decimal varDonGia, string varMaDonvitinh, string varMotaThem, string varHoatChat, string varHamLuong, string varHangSanxuat, string varSoDangky, string varNuocSanxuat, byte varTrangThai, string varDangBaoche, short? varGioihanKedon, int? varDonviBut, string varKieuThuocvattu, string varNoitruNgoaitru, byte? varTuTuc, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varCoChiathuoc, int? varSluongChia, decimal? varDongiaChia, string varMaDvichia, string varNguoiTao, DateTime? varNgayTao, DateTime? varNgaySua, string varNguoiSua, string varKieuBiendong, string varCachSudung, byte? varSingleService, int? varSluongVuottran, string varLastActionName, decimal? varGiaDv, string varCongBo, string varIdNhathau, string varLoaiThau, string varNhomThau, int? varIdHoatchat, string varCanhBao)
		{
			DmucThuoc dmucThuoc = new DmucThuoc();
			dmucThuoc.IdThuoc = varIdThuoc;
			dmucThuoc.MaThuoc = varMaThuoc;
			dmucThuoc.MaQD40 = varMaQD40;
			dmucThuoc.MaQDTinh = varMaQDTinh;
			dmucThuoc.QD31 = varQD31;
			dmucThuoc.IdLoaithuoc = varIdLoaithuoc;
			dmucThuoc.TinhChat = varTinhChat;
			dmucThuoc.TenThuoc = varTenThuoc;
			dmucThuoc.TenBhyt = varTenBhyt;
			dmucThuoc.DonGia = varDonGia;
			dmucThuoc.MaDonvitinh = varMaDonvitinh;
			dmucThuoc.MotaThem = varMotaThem;
			dmucThuoc.HoatChat = varHoatChat;
			dmucThuoc.HamLuong = varHamLuong;
			dmucThuoc.HangSanxuat = varHangSanxuat;
			dmucThuoc.SoDangky = varSoDangky;
			dmucThuoc.NuocSanxuat = varNuocSanxuat;
			dmucThuoc.TrangThai = varTrangThai;
			dmucThuoc.DangBaoche = varDangBaoche;
			dmucThuoc.GioihanKedon = varGioihanKedon;
			dmucThuoc.DonviBut = varDonviBut;
			dmucThuoc.KieuThuocvattu = varKieuThuocvattu;
			dmucThuoc.NoitruNgoaitru = varNoitruNgoaitru;
			dmucThuoc.TuTuc = varTuTuc;
			dmucThuoc.GiaBhyt = varGiaBhyt;
			dmucThuoc.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucThuoc.PhuthuTraituyen = varPhuthuTraituyen;
			dmucThuoc.CoChiathuoc = varCoChiathuoc;
			dmucThuoc.SluongChia = varSluongChia;
			dmucThuoc.DongiaChia = varDongiaChia;
			dmucThuoc.MaDvichia = varMaDvichia;
			dmucThuoc.NguoiTao = varNguoiTao;
			dmucThuoc.NgayTao = varNgayTao;
			dmucThuoc.NgaySua = varNgaySua;
			dmucThuoc.NguoiSua = varNguoiSua;
			dmucThuoc.KieuBiendong = varKieuBiendong;
			dmucThuoc.CachSudung = varCachSudung;
			dmucThuoc.SingleService = varSingleService;
			dmucThuoc.SluongVuottran = varSluongVuottran;
			dmucThuoc.LastActionName = varLastActionName;
			dmucThuoc.GiaDv = varGiaDv;
			dmucThuoc.CongBo = varCongBo;
			dmucThuoc.IdNhathau = varIdNhathau;
			dmucThuoc.LoaiThau = varLoaiThau;
			dmucThuoc.NhomThau = varNhomThau;
			dmucThuoc.IdHoatchat = varIdHoatchat;
			dmucThuoc.CanhBao = varCanhBao;
			dmucThuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0002A1DC File Offset: 0x000283DC
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0002A200 File Offset: 0x00028400
		public static TableSchema.TableColumn MaThuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0002A224 File Offset: 0x00028424
		public static TableSchema.TableColumn MaQD40Column
		{
			get
			{
				return DmucThuoc.Schema.Columns[2];
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x0002A248 File Offset: 0x00028448
		public static TableSchema.TableColumn MaQDTinhColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[3];
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0002A26C File Offset: 0x0002846C
		public static TableSchema.TableColumn QD31Column
		{
			get
			{
				return DmucThuoc.Schema.Columns[4];
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x0002A290 File Offset: 0x00028490
		public static TableSchema.TableColumn IdLoaithuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[5];
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0002A2B4 File Offset: 0x000284B4
		public static TableSchema.TableColumn TinhChatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[6];
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x0002A2D8 File Offset: 0x000284D8
		public static TableSchema.TableColumn TenThuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[7];
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0002A2FC File Offset: 0x000284FC
		public static TableSchema.TableColumn TenBhytColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[8];
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0002A320 File Offset: 0x00028520
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[9];
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x0002A344 File Offset: 0x00028544
		public static TableSchema.TableColumn MaDonvitinhColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[10];
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x0002A368 File Offset: 0x00028568
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[11];
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0002A38C File Offset: 0x0002858C
		public static TableSchema.TableColumn HoatChatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[12];
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0002A3B0 File Offset: 0x000285B0
		public static TableSchema.TableColumn HamLuongColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[13];
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0002A3D4 File Offset: 0x000285D4
		public static TableSchema.TableColumn HangSanxuatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[14];
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0002A3F8 File Offset: 0x000285F8
		public static TableSchema.TableColumn SoDangkyColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[15];
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0002A41C File Offset: 0x0002861C
		public static TableSchema.TableColumn NuocSanxuatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[16];
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0002A440 File Offset: 0x00028640
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[17];
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0002A464 File Offset: 0x00028664
		public static TableSchema.TableColumn DangBaocheColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[18];
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0002A488 File Offset: 0x00028688
		public static TableSchema.TableColumn GioihanKedonColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[19];
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x0002A4AC File Offset: 0x000286AC
		public static TableSchema.TableColumn DonviButColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[20];
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x0002A4D0 File Offset: 0x000286D0
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[21];
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0002A4F4 File Offset: 0x000286F4
		public static TableSchema.TableColumn NoitruNgoaitruColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[22];
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0002A518 File Offset: 0x00028718
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[23];
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x0002A53C File Offset: 0x0002873C
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[24];
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0002A560 File Offset: 0x00028760
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[25];
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0002A584 File Offset: 0x00028784
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[26];
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0002A5A8 File Offset: 0x000287A8
		public static TableSchema.TableColumn CoChiathuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[27];
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0002A5CC File Offset: 0x000287CC
		public static TableSchema.TableColumn SluongChiaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[28];
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0002A5F0 File Offset: 0x000287F0
		public static TableSchema.TableColumn DongiaChiaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[29];
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x0002A614 File Offset: 0x00028814
		public static TableSchema.TableColumn MaDvichiaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[30];
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x0002A638 File Offset: 0x00028838
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[31];
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x0002A65C File Offset: 0x0002885C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[32];
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x0002A680 File Offset: 0x00028880
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[33];
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0002A6A4 File Offset: 0x000288A4
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[34];
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x0002A6C8 File Offset: 0x000288C8
		public static TableSchema.TableColumn KieuBiendongColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[35];
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x0002A6EC File Offset: 0x000288EC
		public static TableSchema.TableColumn CachSudungColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[36];
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x0002A710 File Offset: 0x00028910
		public static TableSchema.TableColumn SingleServiceColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[37];
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x0002A734 File Offset: 0x00028934
		public static TableSchema.TableColumn SluongVuottranColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[38];
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0002A758 File Offset: 0x00028958
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[39];
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x0002A77C File Offset: 0x0002897C
		public static TableSchema.TableColumn GiaDvColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[40];
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0002A7A0 File Offset: 0x000289A0
		public static TableSchema.TableColumn CongBoColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[41];
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x0002A7C4 File Offset: 0x000289C4
		public static TableSchema.TableColumn IdNhathauColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[42];
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0002A7E8 File Offset: 0x000289E8
		public static TableSchema.TableColumn LoaiThauColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[43];
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x0002A80C File Offset: 0x00028A0C
		public static TableSchema.TableColumn NhomThauColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[44];
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0002A830 File Offset: 0x00028A30
		public static TableSchema.TableColumn IdHoatchatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[45];
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0002A854 File Offset: 0x00028A54
		public static TableSchema.TableColumn CanhBaoColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[46];
			}
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0002A878 File Offset: 0x00028A78
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0002A890 File Offset: 0x00028A90
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0002A8A8 File Offset: 0x00028AA8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0002A8B0 File Offset: 0x00028AB0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0002A8B9 File Offset: 0x00028AB9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0002A8C2 File Offset: 0x00028AC2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0002A8CC File Offset: 0x00028ACC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0002A8E4 File Offset: 0x00028AE4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0002A8FC File Offset: 0x00028AFC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0002A914 File Offset: 0x00028B14
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0002A92C File Offset: 0x00028B2C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0002A944 File Offset: 0x00028B44
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0002A95B File Offset: 0x00028B5B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0002A963 File Offset: 0x00028B63
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0002A96B File Offset: 0x00028B6B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0002A974 File Offset: 0x00028B74
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0002A98C File Offset: 0x00028B8C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0002A9A4 File Offset: 0x00028BA4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0002A9BC File Offset: 0x00028BBC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0002A9D3 File Offset: 0x00028BD3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0002A9E0 File Offset: 0x00028BE0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0002A9F8 File Offset: 0x00028BF8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0002AA10 File Offset: 0x00028C10
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0002AA28 File Offset: 0x00028C28
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0002AA40 File Offset: 0x00028C40
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0002AA58 File Offset: 0x00028C58
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0002AA64 File Offset: 0x00028C64
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0002AA7B File Offset: 0x00028C7B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0002AA84 File Offset: 0x00028C84
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0002AA90 File Offset: 0x00028C90
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0002AAA7 File Offset: 0x00028CA7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0002AAAF File Offset: 0x00028CAF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0002AAB7 File Offset: 0x00028CB7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0002AAC0 File Offset: 0x00028CC0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0002AAD7 File Offset: 0x00028CD7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0002AAE0 File Offset: 0x00028CE0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0002AAF7 File Offset: 0x00028CF7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0002AB00 File Offset: 0x00028D00
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0002AB18 File Offset: 0x00028D18
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0002AB30 File Offset: 0x00028D30
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000080 RID: 128
		public struct Columns
		{
			// Token: 0x0400027A RID: 634
			public static string IdThuoc = "id_thuoc";

			// Token: 0x0400027B RID: 635
			public static string MaThuoc = "ma_thuoc";

			// Token: 0x0400027C RID: 636
			public static string MaQD40 = "ma_QD40";

			// Token: 0x0400027D RID: 637
			public static string MaQDTinh = "ma_QDTinh";

			// Token: 0x0400027E RID: 638
			public static string QD31 = "QD31";

			// Token: 0x0400027F RID: 639
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04000280 RID: 640
			public static string TinhChat = "tinh_chat";

			// Token: 0x04000281 RID: 641
			public static string TenThuoc = "ten_thuoc";

			// Token: 0x04000282 RID: 642
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000283 RID: 643
			public static string DonGia = "don_gia";

			// Token: 0x04000284 RID: 644
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000285 RID: 645
			public static string MotaThem = "mota_them";

			// Token: 0x04000286 RID: 646
			public static string HoatChat = "hoat_chat";

			// Token: 0x04000287 RID: 647
			public static string HamLuong = "ham_luong";

			// Token: 0x04000288 RID: 648
			public static string HangSanxuat = "hang_sanxuat";

			// Token: 0x04000289 RID: 649
			public static string SoDangky = "so_dangky";

			// Token: 0x0400028A RID: 650
			public static string NuocSanxuat = "nuoc_sanxuat";

			// Token: 0x0400028B RID: 651
			public static string TrangThai = "trang_thai";

			// Token: 0x0400028C RID: 652
			public static string DangBaoche = "dang_baoche";

			// Token: 0x0400028D RID: 653
			public static string GioihanKedon = "gioihan_kedon";

			// Token: 0x0400028E RID: 654
			public static string DonviBut = "donvi_but";

			// Token: 0x0400028F RID: 655
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000290 RID: 656
			public static string NoitruNgoaitru = "noitru_ngoaitru";

			// Token: 0x04000291 RID: 657
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000292 RID: 658
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000293 RID: 659
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000294 RID: 660
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000295 RID: 661
			public static string CoChiathuoc = "co_chiathuoc";

			// Token: 0x04000296 RID: 662
			public static string SluongChia = "sluong_chia";

			// Token: 0x04000297 RID: 663
			public static string DongiaChia = "dongia_chia";

			// Token: 0x04000298 RID: 664
			public static string MaDvichia = "ma_dvichia";

			// Token: 0x04000299 RID: 665
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400029A RID: 666
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400029B RID: 667
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400029C RID: 668
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x0400029D RID: 669
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x0400029E RID: 670
			public static string CachSudung = "cach_sudung";

			// Token: 0x0400029F RID: 671
			public static string SingleService = "single_service";

			// Token: 0x040002A0 RID: 672
			public static string SluongVuottran = "sluong_vuottran";

			// Token: 0x040002A1 RID: 673
			public static string LastActionName = "LastActionName";

			// Token: 0x040002A2 RID: 674
			public static string GiaDv = "gia_dv";

			// Token: 0x040002A3 RID: 675
			public static string CongBo = "cong_bo";

			// Token: 0x040002A4 RID: 676
			public static string IdNhathau = "id_nhathau";

			// Token: 0x040002A5 RID: 677
			public static string LoaiThau = "loai_thau";

			// Token: 0x040002A6 RID: 678
			public static string NhomThau = "nhom_thau";

			// Token: 0x040002A7 RID: 679
			public static string IdHoatchat = "id_hoatchat";

			// Token: 0x040002A8 RID: 680
			public static string CanhBao = "canh_bao";
		}
	}
}
