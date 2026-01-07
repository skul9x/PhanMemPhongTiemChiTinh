using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class DmucDichvuclsChitiet : ActiveRecord<DmucDichvuclsChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000395 RID: 917 RVA: 0x0000CB38 File Offset: 0x0000AD38
		public DmucDichvuclsChitiet()
		{
			DmucDichvuclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000CB57 File Offset: 0x0000AD57
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000CB64 File Offset: 0x0000AD64
		public DmucDichvuclsChitiet(bool useDatabaseDefaults)
		{
			DmucDichvuclsChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000CB96 File Offset: 0x0000AD96
		public DmucDichvuclsChitiet(object keyID)
		{
			DmucDichvuclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0000CBB6 File Offset: 0x0000ADB6
		public DmucDichvuclsChitiet(string columnName, object columnValue)
		{
			DmucDichvuclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000CBD7 File Offset: 0x0000ADD7
		protected static void SetSQLProps()
		{
			DmucDichvuclsChitiet.GetTableSchema();
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000CBE0 File Offset: 0x0000ADE0
		public static Query CreateQuery()
		{
			return new Query(DmucDichvuclsChitiet.Schema);
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDichvuclsChitiet>.BaseSchema == null)
				{
					DmucDichvuclsChitiet.SetSQLProps();
				}
				return RecordBase<DmucDichvuclsChitiet>.BaseSchema;
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000CC28 File Offset: 0x0000AE28
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDichvuclsChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_dichvucls_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitietdichvu";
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
				tableColumn2.ColumnName = "ma_chitietdichvu";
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
				tableColumn3.ColumnName = "ten_chitietdichvu";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 300;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_chitietdichvu_bhyt";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 300;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_dichvu";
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
				tableColumn6.ColumnName = "ma_donvitinh";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "binhthuong_nam";
				tableColumn7.DataType = DbType.AnsiString;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "binhthuong_nu";
				tableColumn8.DataType = DbType.AnsiString;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "trang_thai";
				tableColumn9.DataType = DbType.Byte;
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
				tableColumn10.ColumnName = "hien_thi";
				tableColumn10.DataType = DbType.Byte;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "don_gia";
				tableColumn11.DataType = DbType.Decimal;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "((0))";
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
				tableColumn13.ColumnName = "stt_hthi";
				tableColumn13.DataType = DbType.Int32;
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
				tableColumn14.ColumnName = "id_khoa_thuchien";
				tableColumn14.DataType = DbType.Int16;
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
				tableColumn15.ColumnName = "id_phong_thuchien";
				tableColumn15.DataType = DbType.Int16;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "chi_dan";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 255;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "nhom_baocao";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ngay_tao";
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
				tableColumn19.ColumnName = "nguoi_tao";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 50;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ngay_sua";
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
				tableColumn21.ColumnName = "nguoi_sua";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 50;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ma_khoathuchien";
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
				tableColumn23.ColumnName = "tu_tuc";
				tableColumn23.DataType = DbType.Byte;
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
				tableColumn24.ColumnName = "gia_bhyt";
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
				tableColumn25.ColumnName = "phuthu_dungtuyen";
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
				tableColumn26.ColumnName = "phuthu_traituyen";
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
				tableColumn27.ColumnName = "co_chitiet";
				tableColumn27.DataType = DbType.Byte;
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
				tableColumn28.ColumnName = "id_cha";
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
				tableColumn29.ColumnName = "id_vungkhaosat";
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
				tableColumn30.ColumnName = "Bodypart";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 50;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ViewPosition";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 50;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "mau_chuan";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 200;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "mau_canhan";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 200;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "la_chiphithem";
				tableColumn34.DataType = DbType.Byte;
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
				tableColumn35.ColumnName = "soluong_chitieu";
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
				tableColumn36.ColumnName = "ma_phuongphapthu";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 100;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "kihieu_dinhtinh_dat";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 30;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "id_camchidinhchungphieu";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 1000;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "single_service";
				tableColumn39.DataType = DbType.Byte;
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
				tableColumn40.ColumnName = "ma_chitietdichvu_bhyt";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 20;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "nhom_inphoiBHYT";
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
				tableColumn42.ColumnName = "la_dvu_kiemnghiem";
				tableColumn42.DataType = DbType.Byte;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				RecordBase<DmucDichvuclsChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_dichvucls_chitiet", table);
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000E110 File Offset: 0x0000C310
		// (set) Token: 0x0600039F RID: 927 RVA: 0x0000E12D File Offset: 0x0000C32D
		[XmlAttribute("IdChitietdichvu")]
		[Bindable(true)]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(DmucDichvuclsChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000E144 File Offset: 0x0000C344
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x0000E161 File Offset: 0x0000C361
		[XmlAttribute("MaChitietdichvu")]
		[Bindable(true)]
		public string MaChitietdichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MaChitietdichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MaChitietdichvu, value);
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000E174 File Offset: 0x0000C374
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x0000E191 File Offset: 0x0000C391
		[Bindable(true)]
		[XmlAttribute("TenChitietdichvu")]
		public string TenChitietdichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.TenChitietdichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.TenChitietdichvu, value);
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000E1A4 File Offset: 0x0000C3A4
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x0000E1C1 File Offset: 0x0000C3C1
		[XmlAttribute("TenChitietdichvuBhyt")]
		[Bindable(true)]
		public string TenChitietdichvuBhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.TenChitietdichvuBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.TenChitietdichvuBhyt, value);
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000E1D4 File Offset: 0x0000C3D4
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0000E1F1 File Offset: 0x0000C3F1
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public short IdDichvu
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvuclsChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000E208 File Offset: 0x0000C408
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x0000E225 File Offset: 0x0000C425
		[XmlAttribute("MaDonvitinh")]
		[Bindable(true)]
		public string MaDonvitinh
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MaDonvitinh);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MaDonvitinh, value);
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000E238 File Offset: 0x0000C438
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0000E255 File Offset: 0x0000C455
		[XmlAttribute("BinhthuongNam")]
		[Bindable(true)]
		public string BinhthuongNam
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.BinhthuongNam);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.BinhthuongNam, value);
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0000E268 File Offset: 0x0000C468
		// (set) Token: 0x060003AD RID: 941 RVA: 0x0000E285 File Offset: 0x0000C485
		[Bindable(true)]
		[XmlAttribute("BinhthuongNu")]
		public string BinhthuongNu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.BinhthuongNu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.BinhthuongNu, value);
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000E298 File Offset: 0x0000C498
		// (set) Token: 0x060003AF RID: 943 RVA: 0x0000E2B5 File Offset: 0x0000C4B5
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvuclsChitiet.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0000E2CC File Offset: 0x0000C4CC
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x0000E2E9 File Offset: 0x0000C4E9
		[XmlAttribute("HienThi")]
		[Bindable(true)]
		public byte? HienThi
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvuclsChitiet.Columns.HienThi);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.HienThi, value);
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0000E300 File Offset: 0x0000C500
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x0000E31D File Offset: 0x0000C51D
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvuclsChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000E334 File Offset: 0x0000C534
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0000E351 File Offset: 0x0000C551
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000E364 File Offset: 0x0000C564
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x0000E381 File Offset: 0x0000C581
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public int? SttHthi
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvuclsChitiet.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.SttHthi, value);
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000E398 File Offset: 0x0000C598
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0000E3B5 File Offset: 0x0000C5B5
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvuclsChitiet.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000E3CC File Offset: 0x0000C5CC
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0000E3E9 File Offset: 0x0000C5E9
		[XmlAttribute("IdPhongThuchien")]
		[Bindable(true)]
		public short? IdPhongThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvuclsChitiet.Columns.IdPhongThuchien);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.IdPhongThuchien, value);
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000E400 File Offset: 0x0000C600
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0000E41D File Offset: 0x0000C61D
		[XmlAttribute("ChiDan")]
		[Bindable(true)]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.ChiDan, value);
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0000E430 File Offset: 0x0000C630
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0000E44D File Offset: 0x0000C64D
		[XmlAttribute("NhomBaocao")]
		[Bindable(true)]
		public string NhomBaocao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.NhomBaocao);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NhomBaocao, value);
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000E460 File Offset: 0x0000C660
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0000E47D File Offset: 0x0000C67D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvuclsChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000E494 File Offset: 0x0000C694
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0000E4B1 File Offset: 0x0000C6B1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000E4C4 File Offset: 0x0000C6C4
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x0000E4E1 File Offset: 0x0000C6E1
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvuclsChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000E4F8 File Offset: 0x0000C6F8
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0000E515 File Offset: 0x0000C715
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000E528 File Offset: 0x0000C728
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0000E545 File Offset: 0x0000C745
		[Bindable(true)]
		[XmlAttribute("MaKhoathuchien")]
		public string MaKhoathuchien
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MaKhoathuchien);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MaKhoathuchien, value);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000E558 File Offset: 0x0000C758
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0000E575 File Offset: 0x0000C775
		[XmlAttribute("TuTuc")]
		[Bindable(true)]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvuclsChitiet.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.TuTuc, value);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000E58C File Offset: 0x0000C78C
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0000E5A9 File Offset: 0x0000C7A9
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvuclsChitiet.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000E5C0 File Offset: 0x0000C7C0
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0000E5DD File Offset: 0x0000C7DD
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvuclsChitiet.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000E5F4 File Offset: 0x0000C7F4
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0000E611 File Offset: 0x0000C811
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(DmucDichvuclsChitiet.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000E628 File Offset: 0x0000C828
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x0000E645 File Offset: 0x0000C845
		[Bindable(true)]
		[XmlAttribute("CoChitiet")]
		public byte? CoChitiet
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvuclsChitiet.Columns.CoChitiet);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.CoChitiet, value);
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000E65C File Offset: 0x0000C85C
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000E679 File Offset: 0x0000C879
		[XmlAttribute("IdCha")]
		[Bindable(true)]
		public int? IdCha
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvuclsChitiet.Columns.IdCha);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.IdCha, value);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000E690 File Offset: 0x0000C890
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x0000E6AD File Offset: 0x0000C8AD
		[Bindable(true)]
		[XmlAttribute("IdVungkhaosat")]
		public int? IdVungkhaosat
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvuclsChitiet.Columns.IdVungkhaosat);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.IdVungkhaosat, value);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000E6C4 File Offset: 0x0000C8C4
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0000E6E1 File Offset: 0x0000C8E1
		[Bindable(true)]
		[XmlAttribute("Bodypart")]
		public string Bodypart
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.Bodypart);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.Bodypart, value);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000E6F4 File Offset: 0x0000C8F4
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0000E711 File Offset: 0x0000C911
		[XmlAttribute("ViewPosition")]
		[Bindable(true)]
		public string ViewPosition
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.ViewPosition);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.ViewPosition, value);
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000E724 File Offset: 0x0000C924
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0000E741 File Offset: 0x0000C941
		[XmlAttribute("MauChuan")]
		[Bindable(true)]
		public string MauChuan
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MauChuan);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MauChuan, value);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000E754 File Offset: 0x0000C954
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000E771 File Offset: 0x0000C971
		[XmlAttribute("MauCanhan")]
		[Bindable(true)]
		public string MauCanhan
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MauCanhan);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MauCanhan, value);
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000E784 File Offset: 0x0000C984
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0000E7A1 File Offset: 0x0000C9A1
		[Bindable(true)]
		[XmlAttribute("LaChiphithem")]
		public byte? LaChiphithem
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvuclsChitiet.Columns.LaChiphithem);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.LaChiphithem, value);
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0000E7D5 File Offset: 0x0000C9D5
		[Bindable(true)]
		[XmlAttribute("SoluongChitieu")]
		public int? SoluongChitieu
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvuclsChitiet.Columns.SoluongChitieu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.SoluongChitieu, value);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000E7EC File Offset: 0x0000C9EC
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0000E809 File Offset: 0x0000CA09
		[XmlAttribute("MaPhuongphapthu")]
		[Bindable(true)]
		public string MaPhuongphapthu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MaPhuongphapthu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MaPhuongphapthu, value);
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000E81C File Offset: 0x0000CA1C
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0000E839 File Offset: 0x0000CA39
		[Bindable(true)]
		[XmlAttribute("KihieuDinhtinhDat")]
		public string KihieuDinhtinhDat
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.KihieuDinhtinhDat);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.KihieuDinhtinhDat, value);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000E84C File Offset: 0x0000CA4C
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000E869 File Offset: 0x0000CA69
		[XmlAttribute("IdCamchidinhchungphieu")]
		[Bindable(true)]
		public string IdCamchidinhchungphieu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.IdCamchidinhchungphieu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.IdCamchidinhchungphieu, value);
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000E87C File Offset: 0x0000CA7C
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0000E899 File Offset: 0x0000CA99
		[Bindable(true)]
		[XmlAttribute("SingleService")]
		public byte? SingleService
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvuclsChitiet.Columns.SingleService);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.SingleService, value);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000E8B0 File Offset: 0x0000CAB0
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000E8CD File Offset: 0x0000CACD
		[XmlAttribute("MaChitietdichvuBhyt")]
		[Bindable(true)]
		public string MaChitietdichvuBhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MaChitietdichvuBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MaChitietdichvuBhyt, value);
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000E8E0 File Offset: 0x0000CAE0
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x0000E8FD File Offset: 0x0000CAFD
		[Bindable(true)]
		[XmlAttribute("NhomInphoiBHYT")]
		public string NhomInphoiBHYT
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.NhomInphoiBHYT);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NhomInphoiBHYT, value);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000E910 File Offset: 0x0000CB10
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0000E92D File Offset: 0x0000CB2D
		[XmlAttribute("LaDvuKiemnghiem")]
		[Bindable(true)]
		public byte? LaDvuKiemnghiem
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvuclsChitiet.Columns.LaDvuKiemnghiem);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.LaDvuKiemnghiem, value);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000E944 File Offset: 0x0000CB44
		public static void Insert(string varMaChitietdichvu, string varTenChitietdichvu, string varTenChitietdichvuBhyt, short varIdDichvu, string varMaDonvitinh, string varBinhthuongNam, string varBinhthuongNu, byte? varTrangThai, byte? varHienThi, decimal? varDonGia, string varMotaThem, int? varSttHthi, short? varIdKhoaThuchien, short? varIdPhongThuchien, string varChiDan, string varNhomBaocao, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoathuchien, byte? varTuTuc, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varCoChitiet, int? varIdCha, int? varIdVungkhaosat, string varBodypart, string varViewPosition, string varMauChuan, string varMauCanhan, byte? varLaChiphithem, int? varSoluongChitieu, string varMaPhuongphapthu, string varKihieuDinhtinhDat, string varIdCamchidinhchungphieu, byte? varSingleService, string varMaChitietdichvuBhyt, string varNhomInphoiBHYT, byte? varLaDvuKiemnghiem)
		{
			DmucDichvuclsChitiet dmucDichvuclsChitiet = new DmucDichvuclsChitiet();
			dmucDichvuclsChitiet.MaChitietdichvu = varMaChitietdichvu;
			dmucDichvuclsChitiet.TenChitietdichvu = varTenChitietdichvu;
			dmucDichvuclsChitiet.TenChitietdichvuBhyt = varTenChitietdichvuBhyt;
			dmucDichvuclsChitiet.IdDichvu = varIdDichvu;
			dmucDichvuclsChitiet.MaDonvitinh = varMaDonvitinh;
			dmucDichvuclsChitiet.BinhthuongNam = varBinhthuongNam;
			dmucDichvuclsChitiet.BinhthuongNu = varBinhthuongNu;
			dmucDichvuclsChitiet.TrangThai = varTrangThai;
			dmucDichvuclsChitiet.HienThi = varHienThi;
			dmucDichvuclsChitiet.DonGia = varDonGia;
			dmucDichvuclsChitiet.MotaThem = varMotaThem;
			dmucDichvuclsChitiet.SttHthi = varSttHthi;
			dmucDichvuclsChitiet.IdKhoaThuchien = varIdKhoaThuchien;
			dmucDichvuclsChitiet.IdPhongThuchien = varIdPhongThuchien;
			dmucDichvuclsChitiet.ChiDan = varChiDan;
			dmucDichvuclsChitiet.NhomBaocao = varNhomBaocao;
			dmucDichvuclsChitiet.NgayTao = varNgayTao;
			dmucDichvuclsChitiet.NguoiTao = varNguoiTao;
			dmucDichvuclsChitiet.NgaySua = varNgaySua;
			dmucDichvuclsChitiet.NguoiSua = varNguoiSua;
			dmucDichvuclsChitiet.MaKhoathuchien = varMaKhoathuchien;
			dmucDichvuclsChitiet.TuTuc = varTuTuc;
			dmucDichvuclsChitiet.GiaBhyt = varGiaBhyt;
			dmucDichvuclsChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucDichvuclsChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			dmucDichvuclsChitiet.CoChitiet = varCoChitiet;
			dmucDichvuclsChitiet.IdCha = varIdCha;
			dmucDichvuclsChitiet.IdVungkhaosat = varIdVungkhaosat;
			dmucDichvuclsChitiet.Bodypart = varBodypart;
			dmucDichvuclsChitiet.ViewPosition = varViewPosition;
			dmucDichvuclsChitiet.MauChuan = varMauChuan;
			dmucDichvuclsChitiet.MauCanhan = varMauCanhan;
			dmucDichvuclsChitiet.LaChiphithem = varLaChiphithem;
			dmucDichvuclsChitiet.SoluongChitieu = varSoluongChitieu;
			dmucDichvuclsChitiet.MaPhuongphapthu = varMaPhuongphapthu;
			dmucDichvuclsChitiet.KihieuDinhtinhDat = varKihieuDinhtinhDat;
			dmucDichvuclsChitiet.IdCamchidinhchungphieu = varIdCamchidinhchungphieu;
			dmucDichvuclsChitiet.SingleService = varSingleService;
			dmucDichvuclsChitiet.MaChitietdichvuBhyt = varMaChitietdichvuBhyt;
			dmucDichvuclsChitiet.NhomInphoiBHYT = varNhomInphoiBHYT;
			dmucDichvuclsChitiet.LaDvuKiemnghiem = varLaDvuKiemnghiem;
			if (HttpContext.Current != null)
			{
				dmucDichvuclsChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvuclsChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000EB04 File Offset: 0x0000CD04
		public static void Update(int varIdChitietdichvu, string varMaChitietdichvu, string varTenChitietdichvu, string varTenChitietdichvuBhyt, short varIdDichvu, string varMaDonvitinh, string varBinhthuongNam, string varBinhthuongNu, byte? varTrangThai, byte? varHienThi, decimal? varDonGia, string varMotaThem, int? varSttHthi, short? varIdKhoaThuchien, short? varIdPhongThuchien, string varChiDan, string varNhomBaocao, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoathuchien, byte? varTuTuc, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varCoChitiet, int? varIdCha, int? varIdVungkhaosat, string varBodypart, string varViewPosition, string varMauChuan, string varMauCanhan, byte? varLaChiphithem, int? varSoluongChitieu, string varMaPhuongphapthu, string varKihieuDinhtinhDat, string varIdCamchidinhchungphieu, byte? varSingleService, string varMaChitietdichvuBhyt, string varNhomInphoiBHYT, byte? varLaDvuKiemnghiem)
		{
			DmucDichvuclsChitiet dmucDichvuclsChitiet = new DmucDichvuclsChitiet();
			dmucDichvuclsChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucDichvuclsChitiet.MaChitietdichvu = varMaChitietdichvu;
			dmucDichvuclsChitiet.TenChitietdichvu = varTenChitietdichvu;
			dmucDichvuclsChitiet.TenChitietdichvuBhyt = varTenChitietdichvuBhyt;
			dmucDichvuclsChitiet.IdDichvu = varIdDichvu;
			dmucDichvuclsChitiet.MaDonvitinh = varMaDonvitinh;
			dmucDichvuclsChitiet.BinhthuongNam = varBinhthuongNam;
			dmucDichvuclsChitiet.BinhthuongNu = varBinhthuongNu;
			dmucDichvuclsChitiet.TrangThai = varTrangThai;
			dmucDichvuclsChitiet.HienThi = varHienThi;
			dmucDichvuclsChitiet.DonGia = varDonGia;
			dmucDichvuclsChitiet.MotaThem = varMotaThem;
			dmucDichvuclsChitiet.SttHthi = varSttHthi;
			dmucDichvuclsChitiet.IdKhoaThuchien = varIdKhoaThuchien;
			dmucDichvuclsChitiet.IdPhongThuchien = varIdPhongThuchien;
			dmucDichvuclsChitiet.ChiDan = varChiDan;
			dmucDichvuclsChitiet.NhomBaocao = varNhomBaocao;
			dmucDichvuclsChitiet.NgayTao = varNgayTao;
			dmucDichvuclsChitiet.NguoiTao = varNguoiTao;
			dmucDichvuclsChitiet.NgaySua = varNgaySua;
			dmucDichvuclsChitiet.NguoiSua = varNguoiSua;
			dmucDichvuclsChitiet.MaKhoathuchien = varMaKhoathuchien;
			dmucDichvuclsChitiet.TuTuc = varTuTuc;
			dmucDichvuclsChitiet.GiaBhyt = varGiaBhyt;
			dmucDichvuclsChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			dmucDichvuclsChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			dmucDichvuclsChitiet.CoChitiet = varCoChitiet;
			dmucDichvuclsChitiet.IdCha = varIdCha;
			dmucDichvuclsChitiet.IdVungkhaosat = varIdVungkhaosat;
			dmucDichvuclsChitiet.Bodypart = varBodypart;
			dmucDichvuclsChitiet.ViewPosition = varViewPosition;
			dmucDichvuclsChitiet.MauChuan = varMauChuan;
			dmucDichvuclsChitiet.MauCanhan = varMauCanhan;
			dmucDichvuclsChitiet.LaChiphithem = varLaChiphithem;
			dmucDichvuclsChitiet.SoluongChitieu = varSoluongChitieu;
			dmucDichvuclsChitiet.MaPhuongphapthu = varMaPhuongphapthu;
			dmucDichvuclsChitiet.KihieuDinhtinhDat = varKihieuDinhtinhDat;
			dmucDichvuclsChitiet.IdCamchidinhchungphieu = varIdCamchidinhchungphieu;
			dmucDichvuclsChitiet.SingleService = varSingleService;
			dmucDichvuclsChitiet.MaChitietdichvuBhyt = varMaChitietdichvuBhyt;
			dmucDichvuclsChitiet.NhomInphoiBHYT = varNhomInphoiBHYT;
			dmucDichvuclsChitiet.LaDvuKiemnghiem = varLaDvuKiemnghiem;
			dmucDichvuclsChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDichvuclsChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvuclsChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0000ECD8 File Offset: 0x0000CED8
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0000ECFC File Offset: 0x0000CEFC
		public static TableSchema.TableColumn MaChitietdichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0000ED20 File Offset: 0x0000CF20
		public static TableSchema.TableColumn TenChitietdichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0000ED44 File Offset: 0x0000CF44
		public static TableSchema.TableColumn TenChitietdichvuBhytColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0000ED68 File Offset: 0x0000CF68
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000ED8C File Offset: 0x0000CF8C
		public static TableSchema.TableColumn MaDonvitinhColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0000EDB0 File Offset: 0x0000CFB0
		public static TableSchema.TableColumn BinhthuongNamColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000EDD4 File Offset: 0x0000CFD4
		public static TableSchema.TableColumn BinhthuongNuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000EDF8 File Offset: 0x0000CFF8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0000EE1C File Offset: 0x0000D01C
		public static TableSchema.TableColumn HienThiColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000EE40 File Offset: 0x0000D040
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000EE64 File Offset: 0x0000D064
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000EE88 File Offset: 0x0000D088
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000EEAC File Offset: 0x0000D0AC
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000EED0 File Offset: 0x0000D0D0
		public static TableSchema.TableColumn IdPhongThuchienColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000EEF4 File Offset: 0x0000D0F4
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000EF18 File Offset: 0x0000D118
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000EF3C File Offset: 0x0000D13C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000EF60 File Offset: 0x0000D160
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000EF84 File Offset: 0x0000D184
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x0000EFA8 File Offset: 0x0000D1A8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000EFCC File Offset: 0x0000D1CC
		public static TableSchema.TableColumn MaKhoathuchienColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000EFF0 File Offset: 0x0000D1F0
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000F014 File Offset: 0x0000D214
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000F038 File Offset: 0x0000D238
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000F05C File Offset: 0x0000D25C
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000F080 File Offset: 0x0000D280
		public static TableSchema.TableColumn CoChitietColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000F0A4 File Offset: 0x0000D2A4
		public static TableSchema.TableColumn IdChaColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000F0C8 File Offset: 0x0000D2C8
		public static TableSchema.TableColumn IdVungkhaosatColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000F0EC File Offset: 0x0000D2EC
		public static TableSchema.TableColumn BodypartColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000F110 File Offset: 0x0000D310
		public static TableSchema.TableColumn ViewPositionColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x0000F134 File Offset: 0x0000D334
		public static TableSchema.TableColumn MauChuanColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0000F158 File Offset: 0x0000D358
		public static TableSchema.TableColumn MauCanhanColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000F17C File Offset: 0x0000D37C
		public static TableSchema.TableColumn LaChiphithemColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0000F1A0 File Offset: 0x0000D3A0
		public static TableSchema.TableColumn SoluongChitieuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000F1C4 File Offset: 0x0000D3C4
		public static TableSchema.TableColumn MaPhuongphapthuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[35];
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000F1E8 File Offset: 0x0000D3E8
		public static TableSchema.TableColumn KihieuDinhtinhDatColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[36];
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000F20C File Offset: 0x0000D40C
		public static TableSchema.TableColumn IdCamchidinhchungphieuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[37];
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000F230 File Offset: 0x0000D430
		public static TableSchema.TableColumn SingleServiceColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[38];
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000F254 File Offset: 0x0000D454
		public static TableSchema.TableColumn MaChitietdichvuBhytColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[39];
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000F278 File Offset: 0x0000D478
		public static TableSchema.TableColumn NhomInphoiBHYTColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[40];
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000F29C File Offset: 0x0000D49C
		public static TableSchema.TableColumn LaDvuKiemnghiemColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[41];
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000F2D8 File Offset: 0x0000D4D8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000F2F0 File Offset: 0x0000D4F0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000F2F8 File Offset: 0x0000D4F8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000F301 File Offset: 0x0000D501
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000F30A File Offset: 0x0000D50A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000F314 File Offset: 0x0000D514
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000F32C File Offset: 0x0000D52C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000F344 File Offset: 0x0000D544
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000F35C File Offset: 0x0000D55C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000F374 File Offset: 0x0000D574
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000F38C File Offset: 0x0000D58C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000F3A3 File Offset: 0x0000D5A3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000F3AB File Offset: 0x0000D5AB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000F3B3 File Offset: 0x0000D5B3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000F3BC File Offset: 0x0000D5BC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000F3D4 File Offset: 0x0000D5D4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000F3EC File Offset: 0x0000D5EC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000F404 File Offset: 0x0000D604
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000F41B File Offset: 0x0000D61B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000F428 File Offset: 0x0000D628
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000F440 File Offset: 0x0000D640
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000F458 File Offset: 0x0000D658
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000F470 File Offset: 0x0000D670
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000F488 File Offset: 0x0000D688
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000F4A0 File Offset: 0x0000D6A0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000F4AC File Offset: 0x0000D6AC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000F4C3 File Offset: 0x0000D6C3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000F4CC File Offset: 0x0000D6CC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000F4D8 File Offset: 0x0000D6D8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000F4EF File Offset: 0x0000D6EF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000F4F7 File Offset: 0x0000D6F7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000F4FF File Offset: 0x0000D6FF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0000F508 File Offset: 0x0000D708
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000F51F File Offset: 0x0000D71F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000F528 File Offset: 0x0000D728
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000F53F File Offset: 0x0000D73F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000F548 File Offset: 0x0000D748
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000F560 File Offset: 0x0000D760
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000F578 File Offset: 0x0000D778
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200002C RID: 44
		public struct Columns
		{
			// Token: 0x0400010C RID: 268
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x0400010D RID: 269
			public static string MaChitietdichvu = "ma_chitietdichvu";

			// Token: 0x0400010E RID: 270
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x0400010F RID: 271
			public static string TenChitietdichvuBhyt = "ten_chitietdichvu_bhyt";

			// Token: 0x04000110 RID: 272
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000111 RID: 273
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000112 RID: 274
			public static string BinhthuongNam = "binhthuong_nam";

			// Token: 0x04000113 RID: 275
			public static string BinhthuongNu = "binhthuong_nu";

			// Token: 0x04000114 RID: 276
			public static string TrangThai = "trang_thai";

			// Token: 0x04000115 RID: 277
			public static string HienThi = "hien_thi";

			// Token: 0x04000116 RID: 278
			public static string DonGia = "don_gia";

			// Token: 0x04000117 RID: 279
			public static string MotaThem = "mota_them";

			// Token: 0x04000118 RID: 280
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000119 RID: 281
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x0400011A RID: 282
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x0400011B RID: 283
			public static string ChiDan = "chi_dan";

			// Token: 0x0400011C RID: 284
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x0400011D RID: 285
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400011E RID: 286
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400011F RID: 287
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000120 RID: 288
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000121 RID: 289
			public static string MaKhoathuchien = "ma_khoathuchien";

			// Token: 0x04000122 RID: 290
			public static string TuTuc = "tu_tuc";

			// Token: 0x04000123 RID: 291
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000124 RID: 292
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000125 RID: 293
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000126 RID: 294
			public static string CoChitiet = "co_chitiet";

			// Token: 0x04000127 RID: 295
			public static string IdCha = "id_cha";

			// Token: 0x04000128 RID: 296
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000129 RID: 297
			public static string Bodypart = "Bodypart";

			// Token: 0x0400012A RID: 298
			public static string ViewPosition = "ViewPosition";

			// Token: 0x0400012B RID: 299
			public static string MauChuan = "mau_chuan";

			// Token: 0x0400012C RID: 300
			public static string MauCanhan = "mau_canhan";

			// Token: 0x0400012D RID: 301
			public static string LaChiphithem = "la_chiphithem";

			// Token: 0x0400012E RID: 302
			public static string SoluongChitieu = "soluong_chitieu";

			// Token: 0x0400012F RID: 303
			public static string MaPhuongphapthu = "ma_phuongphapthu";

			// Token: 0x04000130 RID: 304
			public static string KihieuDinhtinhDat = "kihieu_dinhtinh_dat";

			// Token: 0x04000131 RID: 305
			public static string IdCamchidinhchungphieu = "id_camchidinhchungphieu";

			// Token: 0x04000132 RID: 306
			public static string SingleService = "single_service";

			// Token: 0x04000133 RID: 307
			public static string MaChitietdichvuBhyt = "ma_chitietdichvu_bhyt";

			// Token: 0x04000134 RID: 308
			public static string NhomInphoiBHYT = "nhom_inphoiBHYT";

			// Token: 0x04000135 RID: 309
			public static string LaDvuKiemnghiem = "la_dvu_kiemnghiem";
		}
	}
}
