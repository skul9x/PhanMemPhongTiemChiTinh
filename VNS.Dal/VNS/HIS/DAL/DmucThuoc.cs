using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000067 RID: 103
	[Serializable]
	public class DmucThuoc : ActiveRecord<DmucThuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000999 RID: 2457 RVA: 0x000200F0 File Offset: 0x0001E2F0
		public DmucThuoc()
		{
			DmucThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0002010F File Offset: 0x0001E30F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0002011C File Offset: 0x0001E31C
		public DmucThuoc(bool useDatabaseDefaults)
		{
			DmucThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0002014E File Offset: 0x0001E34E
		public DmucThuoc(object keyID)
		{
			DmucThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0002016E File Offset: 0x0001E36E
		public DmucThuoc(string columnName, object columnValue)
		{
			DmucThuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0002018F File Offset: 0x0001E38F
		protected static void SetSQLProps()
		{
			DmucThuoc.GetTableSchema();
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00020198 File Offset: 0x0001E398
		public static Query CreateQuery()
		{
			return new Query(DmucThuoc.Schema);
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x000201B4 File Offset: 0x0001E3B4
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

		// Token: 0x060009A1 RID: 2465 RVA: 0x000201E0 File Offset: 0x0001E3E0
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
				RecordBase<DmucThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_thuoc", table);
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00021648 File Offset: 0x0001F848
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x00021665 File Offset: 0x0001F865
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

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0002167C File Offset: 0x0001F87C
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x00021699 File Offset: 0x0001F899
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

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x000216AC File Offset: 0x0001F8AC
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x000216C9 File Offset: 0x0001F8C9
		[Bindable(true)]
		[XmlAttribute("MaQD40")]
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

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x000216DC File Offset: 0x0001F8DC
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x000216F9 File Offset: 0x0001F8F9
		[XmlAttribute("MaQDTinh")]
		[Bindable(true)]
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0002170C File Offset: 0x0001F90C
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x00021729 File Offset: 0x0001F929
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

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0002173C File Offset: 0x0001F93C
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x00021759 File Offset: 0x0001F959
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

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x00021770 File Offset: 0x0001F970
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0002178D File Offset: 0x0001F98D
		[XmlAttribute("TinhChat")]
		[Bindable(true)]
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

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x000217A4 File Offset: 0x0001F9A4
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x000217C1 File Offset: 0x0001F9C1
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

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x000217D4 File Offset: 0x0001F9D4
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x000217F1 File Offset: 0x0001F9F1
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x00021804 File Offset: 0x0001FA04
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x00021821 File Offset: 0x0001FA21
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

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x00021838 File Offset: 0x0001FA38
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x00021855 File Offset: 0x0001FA55
		[Bindable(true)]
		[XmlAttribute("MaDonvitinh")]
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

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x00021868 File Offset: 0x0001FA68
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x00021885 File Offset: 0x0001FA85
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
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

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x00021898 File Offset: 0x0001FA98
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x000218B5 File Offset: 0x0001FAB5
		[XmlAttribute("HoatChat")]
		[Bindable(true)]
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

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x000218C8 File Offset: 0x0001FAC8
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x000218E5 File Offset: 0x0001FAE5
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

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x000218F8 File Offset: 0x0001FAF8
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x00021915 File Offset: 0x0001FB15
		[Bindable(true)]
		[XmlAttribute("HangSanxuat")]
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

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00021928 File Offset: 0x0001FB28
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x00021945 File Offset: 0x0001FB45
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

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00021958 File Offset: 0x0001FB58
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00021975 File Offset: 0x0001FB75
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

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00021988 File Offset: 0x0001FB88
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x000219A5 File Offset: 0x0001FBA5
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

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x000219BC File Offset: 0x0001FBBC
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x000219D9 File Offset: 0x0001FBD9
		[XmlAttribute("DangBaoche")]
		[Bindable(true)]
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

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x000219EC File Offset: 0x0001FBEC
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00021A09 File Offset: 0x0001FC09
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

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00021A20 File Offset: 0x0001FC20
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x00021A3D File Offset: 0x0001FC3D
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

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00021A54 File Offset: 0x0001FC54
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x00021A71 File Offset: 0x0001FC71
		[Bindable(true)]
		[XmlAttribute("KieuThuocvattu")]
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

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00021A84 File Offset: 0x0001FC84
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x00021AA1 File Offset: 0x0001FCA1
		[Bindable(true)]
		[XmlAttribute("NoitruNgoaitru")]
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

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00021AB4 File Offset: 0x0001FCB4
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00021AD1 File Offset: 0x0001FCD1
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00021AE8 File Offset: 0x0001FCE8
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x00021B05 File Offset: 0x0001FD05
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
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

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00021B1C File Offset: 0x0001FD1C
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x00021B39 File Offset: 0x0001FD39
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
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

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00021B50 File Offset: 0x0001FD50
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00021B6D File Offset: 0x0001FD6D
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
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

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00021B84 File Offset: 0x0001FD84
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x00021BA1 File Offset: 0x0001FDA1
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

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00021BB8 File Offset: 0x0001FDB8
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x00021BD5 File Offset: 0x0001FDD5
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

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x00021BEC File Offset: 0x0001FDEC
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x00021C09 File Offset: 0x0001FE09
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

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x00021C20 File Offset: 0x0001FE20
		// (set) Token: 0x060009DF RID: 2527 RVA: 0x00021C3D File Offset: 0x0001FE3D
		[Bindable(true)]
		[XmlAttribute("MaDvichia")]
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

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x00021C50 File Offset: 0x0001FE50
		// (set) Token: 0x060009E1 RID: 2529 RVA: 0x00021C6D File Offset: 0x0001FE6D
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

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x00021C80 File Offset: 0x0001FE80
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x00021C9D File Offset: 0x0001FE9D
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

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00021CB4 File Offset: 0x0001FEB4
		// (set) Token: 0x060009E5 RID: 2533 RVA: 0x00021CD1 File Offset: 0x0001FED1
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

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00021CE8 File Offset: 0x0001FEE8
		// (set) Token: 0x060009E7 RID: 2535 RVA: 0x00021D05 File Offset: 0x0001FF05
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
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

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x00021D18 File Offset: 0x0001FF18
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x00021D35 File Offset: 0x0001FF35
		[XmlAttribute("KieuBiendong")]
		[Bindable(true)]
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

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x00021D48 File Offset: 0x0001FF48
		// (set) Token: 0x060009EB RID: 2539 RVA: 0x00021D65 File Offset: 0x0001FF65
		[XmlAttribute("CachSudung")]
		[Bindable(true)]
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

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x00021D78 File Offset: 0x0001FF78
		// (set) Token: 0x060009ED RID: 2541 RVA: 0x00021D95 File Offset: 0x0001FF95
		[Bindable(true)]
		[XmlAttribute("SingleService")]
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

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x00021DAC File Offset: 0x0001FFAC
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x00021DC9 File Offset: 0x0001FFC9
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

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x00021DE0 File Offset: 0x0001FFE0
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x00021DFD File Offset: 0x0001FFFD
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

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00021E10 File Offset: 0x00020010
		// (set) Token: 0x060009F3 RID: 2547 RVA: 0x00021E2D File Offset: 0x0002002D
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

		// Token: 0x060009F4 RID: 2548 RVA: 0x00021E44 File Offset: 0x00020044
		public static void Insert(string varMaThuoc, string varMaQD40, string varMaQDTinh, string varQD31, short varIdLoaithuoc, byte varTinhChat, string varTenThuoc, string varTenBhyt, decimal varDonGia, string varMaDonvitinh, string varMotaThem, string varHoatChat, string varHamLuong, string varHangSanxuat, string varSoDangky, string varNuocSanxuat, byte varTrangThai, string varDangBaoche, short? varGioihanKedon, int? varDonviBut, string varKieuThuocvattu, string varNoitruNgoaitru, byte? varTuTuc, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varCoChiathuoc, int? varSluongChia, decimal? varDongiaChia, string varMaDvichia, string varNguoiTao, DateTime? varNgayTao, DateTime? varNgaySua, string varNguoiSua, string varKieuBiendong, string varCachSudung, byte? varSingleService, int? varSluongVuottran, string varLastActionName, decimal? varGiaDv)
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
			if (HttpContext.Current != null)
			{
				dmucThuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucThuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00021FFC File Offset: 0x000201FC
		public static void Update(int varIdThuoc, string varMaThuoc, string varMaQD40, string varMaQDTinh, string varQD31, short varIdLoaithuoc, byte varTinhChat, string varTenThuoc, string varTenBhyt, decimal varDonGia, string varMaDonvitinh, string varMotaThem, string varHoatChat, string varHamLuong, string varHangSanxuat, string varSoDangky, string varNuocSanxuat, byte varTrangThai, string varDangBaoche, short? varGioihanKedon, int? varDonviBut, string varKieuThuocvattu, string varNoitruNgoaitru, byte? varTuTuc, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varCoChiathuoc, int? varSluongChia, decimal? varDongiaChia, string varMaDvichia, string varNguoiTao, DateTime? varNgayTao, DateTime? varNgaySua, string varNguoiSua, string varKieuBiendong, string varCachSudung, byte? varSingleService, int? varSluongVuottran, string varLastActionName, decimal? varGiaDv)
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

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x000221C4 File Offset: 0x000203C4
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[0];
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x000221E8 File Offset: 0x000203E8
		public static TableSchema.TableColumn MaThuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[1];
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x0002220C File Offset: 0x0002040C
		public static TableSchema.TableColumn MaQD40Column
		{
			get
			{
				return DmucThuoc.Schema.Columns[2];
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x00022230 File Offset: 0x00020430
		public static TableSchema.TableColumn MaQDTinhColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[3];
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x00022254 File Offset: 0x00020454
		public static TableSchema.TableColumn QD31Column
		{
			get
			{
				return DmucThuoc.Schema.Columns[4];
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x00022278 File Offset: 0x00020478
		public static TableSchema.TableColumn IdLoaithuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[5];
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0002229C File Offset: 0x0002049C
		public static TableSchema.TableColumn TinhChatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[6];
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x000222C0 File Offset: 0x000204C0
		public static TableSchema.TableColumn TenThuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[7];
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x000222E4 File Offset: 0x000204E4
		public static TableSchema.TableColumn TenBhytColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[8];
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x00022308 File Offset: 0x00020508
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[9];
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0002232C File Offset: 0x0002052C
		public static TableSchema.TableColumn MaDonvitinhColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[10];
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x00022350 File Offset: 0x00020550
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[11];
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x00022374 File Offset: 0x00020574
		public static TableSchema.TableColumn HoatChatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[12];
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00022398 File Offset: 0x00020598
		public static TableSchema.TableColumn HamLuongColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[13];
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x000223BC File Offset: 0x000205BC
		public static TableSchema.TableColumn HangSanxuatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[14];
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x000223E0 File Offset: 0x000205E0
		public static TableSchema.TableColumn SoDangkyColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[15];
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x00022404 File Offset: 0x00020604
		public static TableSchema.TableColumn NuocSanxuatColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[16];
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x00022428 File Offset: 0x00020628
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[17];
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0002244C File Offset: 0x0002064C
		public static TableSchema.TableColumn DangBaocheColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[18];
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x00022470 File Offset: 0x00020670
		public static TableSchema.TableColumn GioihanKedonColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[19];
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00022494 File Offset: 0x00020694
		public static TableSchema.TableColumn DonviButColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[20];
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x000224B8 File Offset: 0x000206B8
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[21];
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x000224DC File Offset: 0x000206DC
		public static TableSchema.TableColumn NoitruNgoaitruColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[22];
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x00022500 File Offset: 0x00020700
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[23];
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x00022524 File Offset: 0x00020724
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[24];
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x00022548 File Offset: 0x00020748
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[25];
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x0002256C File Offset: 0x0002076C
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[26];
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00022590 File Offset: 0x00020790
		public static TableSchema.TableColumn CoChiathuocColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[27];
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x000225B4 File Offset: 0x000207B4
		public static TableSchema.TableColumn SluongChiaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[28];
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x000225D8 File Offset: 0x000207D8
		public static TableSchema.TableColumn DongiaChiaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[29];
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x000225FC File Offset: 0x000207FC
		public static TableSchema.TableColumn MaDvichiaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[30];
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x00022620 File Offset: 0x00020820
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[31];
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x00022644 File Offset: 0x00020844
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[32];
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x00022668 File Offset: 0x00020868
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[33];
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x0002268C File Offset: 0x0002088C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[34];
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x000226B0 File Offset: 0x000208B0
		public static TableSchema.TableColumn KieuBiendongColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[35];
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x000226D4 File Offset: 0x000208D4
		public static TableSchema.TableColumn CachSudungColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[36];
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x000226F8 File Offset: 0x000208F8
		public static TableSchema.TableColumn SingleServiceColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[37];
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0002271C File Offset: 0x0002091C
		public static TableSchema.TableColumn SluongVuottranColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[38];
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00022740 File Offset: 0x00020940
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[39];
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x00022764 File Offset: 0x00020964
		public static TableSchema.TableColumn GiaDvColumn
		{
			get
			{
				return DmucThuoc.Schema.Columns[40];
			}
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00022788 File Offset: 0x00020988
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x000227A0 File Offset: 0x000209A0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x000227B8 File Offset: 0x000209B8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000227C0 File Offset: 0x000209C0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000227C9 File Offset: 0x000209C9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000227D2 File Offset: 0x000209D2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000227DC File Offset: 0x000209DC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x000227F4 File Offset: 0x000209F4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0002280C File Offset: 0x00020A0C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00022824 File Offset: 0x00020A24
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0002283C File Offset: 0x00020A3C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00022854 File Offset: 0x00020A54
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0002286B File Offset: 0x00020A6B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00022873 File Offset: 0x00020A73
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0002287B File Offset: 0x00020A7B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00022884 File Offset: 0x00020A84
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0002289C File Offset: 0x00020A9C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x000228B4 File Offset: 0x00020AB4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x000228CC File Offset: 0x00020ACC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x000228E3 File Offset: 0x00020AE3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x000228F0 File Offset: 0x00020AF0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00022908 File Offset: 0x00020B08
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00022920 File Offset: 0x00020B20
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00022938 File Offset: 0x00020B38
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00022950 File Offset: 0x00020B50
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00022968 File Offset: 0x00020B68
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00022974 File Offset: 0x00020B74
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0002298B File Offset: 0x00020B8B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00022994 File Offset: 0x00020B94
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x000229A0 File Offset: 0x00020BA0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x000229B7 File Offset: 0x00020BB7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x000229BF File Offset: 0x00020BBF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x000229C7 File Offset: 0x00020BC7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x000229D0 File Offset: 0x00020BD0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x000229E7 File Offset: 0x00020BE7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x000229F0 File Offset: 0x00020BF0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00022A07 File Offset: 0x00020C07
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00022A10 File Offset: 0x00020C10
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00022A28 File Offset: 0x00020C28
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00022A40 File Offset: 0x00020C40
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000068 RID: 104
		public struct Columns
		{
			// Token: 0x040001F0 RID: 496
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040001F1 RID: 497
			public static string MaThuoc = "ma_thuoc";

			// Token: 0x040001F2 RID: 498
			public static string MaQD40 = "ma_QD40";

			// Token: 0x040001F3 RID: 499
			public static string MaQDTinh = "ma_QDTinh";

			// Token: 0x040001F4 RID: 500
			public static string QD31 = "QD31";

			// Token: 0x040001F5 RID: 501
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x040001F6 RID: 502
			public static string TinhChat = "tinh_chat";

			// Token: 0x040001F7 RID: 503
			public static string TenThuoc = "ten_thuoc";

			// Token: 0x040001F8 RID: 504
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x040001F9 RID: 505
			public static string DonGia = "don_gia";

			// Token: 0x040001FA RID: 506
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x040001FB RID: 507
			public static string MotaThem = "mota_them";

			// Token: 0x040001FC RID: 508
			public static string HoatChat = "hoat_chat";

			// Token: 0x040001FD RID: 509
			public static string HamLuong = "ham_luong";

			// Token: 0x040001FE RID: 510
			public static string HangSanxuat = "hang_sanxuat";

			// Token: 0x040001FF RID: 511
			public static string SoDangky = "so_dangky";

			// Token: 0x04000200 RID: 512
			public static string NuocSanxuat = "nuoc_sanxuat";

			// Token: 0x04000201 RID: 513
			public static string TrangThai = "trang_thai";

			// Token: 0x04000202 RID: 514
			public static string DangBaoche = "dang_baoche";

			// Token: 0x04000203 RID: 515
			public static string GioihanKedon = "gioihan_kedon";

			// Token: 0x04000204 RID: 516
			public static string DonviBut = "donvi_but";

			// Token: 0x04000205 RID: 517
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000206 RID: 518
			public static string NoitruNgoaitru = "noitru_ngoaitru";

			// Token: 0x04000207 RID: 519
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000208 RID: 520
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000209 RID: 521
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x0400020A RID: 522
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x0400020B RID: 523
			public static string CoChiathuoc = "co_chiathuoc";

			// Token: 0x0400020C RID: 524
			public static string SluongChia = "sluong_chia";

			// Token: 0x0400020D RID: 525
			public static string DongiaChia = "dongia_chia";

			// Token: 0x0400020E RID: 526
			public static string MaDvichia = "ma_dvichia";

			// Token: 0x0400020F RID: 527
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000210 RID: 528
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000211 RID: 529
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000212 RID: 530
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000213 RID: 531
			public static string KieuBiendong = "kieu_biendong";

			// Token: 0x04000214 RID: 532
			public static string CachSudung = "cach_sudung";

			// Token: 0x04000215 RID: 533
			public static string SingleService = "single_service";

			// Token: 0x04000216 RID: 534
			public static string SluongVuottran = "sluong_vuottran";

			// Token: 0x04000217 RID: 535
			public static string LastActionName = "LastActionName";

			// Token: 0x04000218 RID: 536
			public static string GiaDv = "gia_dv";
		}
	}
}
