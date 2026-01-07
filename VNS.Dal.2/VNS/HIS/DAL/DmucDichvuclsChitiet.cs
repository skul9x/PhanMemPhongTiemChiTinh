using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class DmucDichvuclsChitiet : ActiveRecord<DmucDichvuclsChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000428 RID: 1064 RVA: 0x0000E5DC File Offset: 0x0000C7DC
		public DmucDichvuclsChitiet()
		{
			DmucDichvuclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000E5FB File Offset: 0x0000C7FB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000E608 File Offset: 0x0000C808
		public DmucDichvuclsChitiet(bool useDatabaseDefaults)
		{
			DmucDichvuclsChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000E63A File Offset: 0x0000C83A
		public DmucDichvuclsChitiet(object keyID)
		{
			DmucDichvuclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000E65A File Offset: 0x0000C85A
		public DmucDichvuclsChitiet(string columnName, object columnValue)
		{
			DmucDichvuclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000E67B File Offset: 0x0000C87B
		protected static void SetSQLProps()
		{
			DmucDichvuclsChitiet.GetTableSchema();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000E684 File Offset: 0x0000C884
		public static Query CreateQuery()
		{
			return new Query(DmucDichvuclsChitiet.Schema);
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0000E6A0 File Offset: 0x0000C8A0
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

		// Token: 0x06000430 RID: 1072 RVA: 0x0000E6CC File Offset: 0x0000C8CC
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
				tableColumn3.ColumnName = "ma_chitietdichvu_bhyt";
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
				tableColumn4.ColumnName = "ma_QD";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "stt_dmbhyt";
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
				tableColumn6.ColumnName = "ten_chitietdichvu";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 300;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ten_chitietdichvu_bhyt";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 300;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_dichvu";
				tableColumn8.DataType = DbType.Int16;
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
				tableColumn9.ColumnName = "ma_donvitinh";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 20;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "binhthuong_nam";
				tableColumn10.DataType = DbType.AnsiString;
				tableColumn10.MaxLength = 50;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "binhthuong_nu";
				tableColumn11.DataType = DbType.AnsiString;
				tableColumn11.MaxLength = 50;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "trang_thai";
				tableColumn12.DataType = DbType.Byte;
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
				tableColumn13.ColumnName = "hien_thi";
				tableColumn13.DataType = DbType.Byte;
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
				tableColumn14.ColumnName = "don_gia";
				tableColumn14.DataType = DbType.Decimal;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "((0))";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "mota_them";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 255;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "stt_hthi";
				tableColumn16.DataType = DbType.Int32;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_khoa_thuchien";
				tableColumn17.DataType = DbType.Int16;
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
				tableColumn18.ColumnName = "id_phong_thuchien";
				tableColumn18.DataType = DbType.Int16;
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
				tableColumn19.ColumnName = "chi_dan";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 255;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "nhom_baocao";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 20;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "ngay_tao";
				tableColumn21.DataType = DbType.DateTime;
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
				tableColumn22.ColumnName = "nguoi_tao";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 50;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ngay_sua";
				tableColumn23.DataType = DbType.DateTime;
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
				tableColumn24.ColumnName = "nguoi_sua";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 50;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ma_khoathuchien";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 10;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "tu_tuc";
				tableColumn26.DataType = DbType.Byte;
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
				tableColumn27.ColumnName = "gia_bhyt";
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
				tableColumn28.ColumnName = "phuthu_dungtuyen";
				tableColumn28.DataType = DbType.Decimal;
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
				tableColumn29.ColumnName = "phuthu_traituyen";
				tableColumn29.DataType = DbType.Decimal;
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
				tableColumn30.ColumnName = "co_chitiet";
				tableColumn30.DataType = DbType.Byte;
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
				tableColumn31.ColumnName = "id_cha";
				tableColumn31.DataType = DbType.Int32;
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
				tableColumn32.ColumnName = "id_vungkhaosat";
				tableColumn32.DataType = DbType.Int32;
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
				tableColumn33.ColumnName = "Bodypart";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 50;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ViewPosition";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 50;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "mau_chuan";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 200;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "mau_canhan";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 200;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "la_chiphithem";
				tableColumn37.DataType = DbType.Byte;
				tableColumn37.MaxLength = 0;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "soluong_chitieu";
				tableColumn38.DataType = DbType.Int32;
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
				tableColumn39.ColumnName = "ma_phuongphapthu";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 100;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "kihieu_dinhtinh_dat";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 30;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "id_camchidinhchungphieu";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 1000;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "single_service";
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
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "nhom_inphoiBHYT";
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
				tableColumn44.ColumnName = "la_dvu_kiemnghiem";
				tableColumn44.DataType = DbType.Byte;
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
				tableColumn45.ColumnName = "loai_pttt";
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
				tableColumn46.ColumnName = "pp_vocam";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 50;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ngay_batdau";
				tableColumn47.DataType = DbType.DateTime;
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
				tableColumn48.ColumnName = "ngay_congbo";
				tableColumn48.DataType = DbType.DateTime;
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
				tableColumn49.ColumnName = "ngay_ketthuc";
				tableColumn49.DataType = DbType.DateTime;
				tableColumn49.MaxLength = 0;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				tableColumn49.DefaultSetting = "";
				tableColumn49.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "xml_madichvu";
				tableColumn50.DataType = DbType.String;
				tableColumn50.MaxLength = 20;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "xml_machiso";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 50;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "xml_tenchiso";
				tableColumn52.DataType = DbType.String;
				tableColumn52.MaxLength = 255;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				tableColumn52.DefaultSetting = "";
				tableColumn52.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "xml_mamay";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 50;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				RecordBase<DmucDichvuclsChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_dichvucls_chitiet", table);
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0001011C File Offset: 0x0000E31C
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00010139 File Offset: 0x0000E339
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

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00010150 File Offset: 0x0000E350
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0001016D File Offset: 0x0000E36D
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

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00010180 File Offset: 0x0000E380
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0001019D File Offset: 0x0000E39D
		[Bindable(true)]
		[XmlAttribute("MaChitietdichvuBhyt")]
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

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x000101B0 File Offset: 0x0000E3B0
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x000101CD File Offset: 0x0000E3CD
		[XmlAttribute("MaQd")]
		[Bindable(true)]
		public string MaQd
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.MaQd);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.MaQd, value);
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x000101E0 File Offset: 0x0000E3E0
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x000101FD File Offset: 0x0000E3FD
		[Bindable(true)]
		[XmlAttribute("SttDmbhyt")]
		public string SttDmbhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.SttDmbhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.SttDmbhyt, value);
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00010210 File Offset: 0x0000E410
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0001022D File Offset: 0x0000E42D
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

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00010240 File Offset: 0x0000E440
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0001025D File Offset: 0x0000E45D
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

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00010270 File Offset: 0x0000E470
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0001028D File Offset: 0x0000E48D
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x000102A4 File Offset: 0x0000E4A4
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x000102C1 File Offset: 0x0000E4C1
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

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000102D4 File Offset: 0x0000E4D4
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x000102F1 File Offset: 0x0000E4F1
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

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00010304 File Offset: 0x0000E504
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00010321 File Offset: 0x0000E521
		[XmlAttribute("BinhthuongNu")]
		[Bindable(true)]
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

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00010334 File Offset: 0x0000E534
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00010351 File Offset: 0x0000E551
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

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00010368 File Offset: 0x0000E568
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00010385 File Offset: 0x0000E585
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

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0001039C File Offset: 0x0000E59C
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x000103B9 File Offset: 0x0000E5B9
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

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x000103D0 File Offset: 0x0000E5D0
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x000103ED File Offset: 0x0000E5ED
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00010400 File Offset: 0x0000E600
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x0001041D File Offset: 0x0000E61D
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

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00010434 File Offset: 0x0000E634
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00010451 File Offset: 0x0000E651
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

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00010468 File Offset: 0x0000E668
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00010485 File Offset: 0x0000E685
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

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0001049C File Offset: 0x0000E69C
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x000104B9 File Offset: 0x0000E6B9
		[Bindable(true)]
		[XmlAttribute("ChiDan")]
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

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x000104CC File Offset: 0x0000E6CC
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x000104E9 File Offset: 0x0000E6E9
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

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x000104FC File Offset: 0x0000E6FC
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00010519 File Offset: 0x0000E719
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

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00010530 File Offset: 0x0000E730
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0001054D File Offset: 0x0000E74D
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

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00010560 File Offset: 0x0000E760
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0001057D File Offset: 0x0000E77D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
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

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00010594 File Offset: 0x0000E794
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x000105B1 File Offset: 0x0000E7B1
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

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000105C4 File Offset: 0x0000E7C4
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x000105E1 File Offset: 0x0000E7E1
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

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x000105F4 File Offset: 0x0000E7F4
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00010611 File Offset: 0x0000E811
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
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

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00010628 File Offset: 0x0000E828
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x00010645 File Offset: 0x0000E845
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

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0001065C File Offset: 0x0000E85C
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00010679 File Offset: 0x0000E879
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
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

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00010690 File Offset: 0x0000E890
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x000106AD File Offset: 0x0000E8AD
		[Bindable(true)]
		[XmlAttribute("PhuthuTraituyen")]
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

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x000106C4 File Offset: 0x0000E8C4
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x000106E1 File Offset: 0x0000E8E1
		[XmlAttribute("CoChitiet")]
		[Bindable(true)]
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

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x000106F8 File Offset: 0x0000E8F8
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x00010715 File Offset: 0x0000E915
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

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0001072C File Offset: 0x0000E92C
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00010749 File Offset: 0x0000E949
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00010760 File Offset: 0x0000E960
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x0001077D File Offset: 0x0000E97D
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

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00010790 File Offset: 0x0000E990
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x000107AD File Offset: 0x0000E9AD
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

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x000107C0 File Offset: 0x0000E9C0
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x000107DD File Offset: 0x0000E9DD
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

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x000107F0 File Offset: 0x0000E9F0
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0001080D File Offset: 0x0000EA0D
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

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00010820 File Offset: 0x0000EA20
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x0001083D File Offset: 0x0000EA3D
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

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00010854 File Offset: 0x0000EA54
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00010871 File Offset: 0x0000EA71
		[XmlAttribute("SoluongChitieu")]
		[Bindable(true)]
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

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00010888 File Offset: 0x0000EA88
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x000108A5 File Offset: 0x0000EAA5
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

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x000108B8 File Offset: 0x0000EAB8
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x000108D5 File Offset: 0x0000EAD5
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

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x000108E8 File Offset: 0x0000EAE8
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00010905 File Offset: 0x0000EB05
		[Bindable(true)]
		[XmlAttribute("IdCamchidinhchungphieu")]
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

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00010918 File Offset: 0x0000EB18
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x00010935 File Offset: 0x0000EB35
		[XmlAttribute("SingleService")]
		[Bindable(true)]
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

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0001094C File Offset: 0x0000EB4C
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00010969 File Offset: 0x0000EB69
		[XmlAttribute("NhomInphoiBHYT")]
		[Bindable(true)]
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

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0001097C File Offset: 0x0000EB7C
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x00010999 File Offset: 0x0000EB99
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

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x000109B0 File Offset: 0x0000EBB0
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x000109CD File Offset: 0x0000EBCD
		[Bindable(true)]
		[XmlAttribute("LoaiPttt")]
		public string LoaiPttt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.LoaiPttt);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.LoaiPttt, value);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x000109E0 File Offset: 0x0000EBE0
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x000109FD File Offset: 0x0000EBFD
		[XmlAttribute("PpVocam")]
		[Bindable(true)]
		public string PpVocam
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.PpVocam);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.PpVocam, value);
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00010A10 File Offset: 0x0000EC10
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00010A2D File Offset: 0x0000EC2D
		[XmlAttribute("NgayBatdau")]
		[Bindable(true)]
		public DateTime? NgayBatdau
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvuclsChitiet.Columns.NgayBatdau);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NgayBatdau, value);
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00010A44 File Offset: 0x0000EC44
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00010A61 File Offset: 0x0000EC61
		[XmlAttribute("NgayCongbo")]
		[Bindable(true)]
		public DateTime? NgayCongbo
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvuclsChitiet.Columns.NgayCongbo);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NgayCongbo, value);
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00010A78 File Offset: 0x0000EC78
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x00010A95 File Offset: 0x0000EC95
		[XmlAttribute("NgayKetthuc")]
		[Bindable(true)]
		public DateTime? NgayKetthuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvuclsChitiet.Columns.NgayKetthuc);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.NgayKetthuc, value);
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00010AAC File Offset: 0x0000ECAC
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x00010AC9 File Offset: 0x0000ECC9
		[Bindable(true)]
		[XmlAttribute("XmlMadichvu")]
		public string XmlMadichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.XmlMadichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.XmlMadichvu, value);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00010ADC File Offset: 0x0000ECDC
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x00010AF9 File Offset: 0x0000ECF9
		[XmlAttribute("XmlMachiso")]
		[Bindable(true)]
		public string XmlMachiso
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.XmlMachiso);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.XmlMachiso, value);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00010B0C File Offset: 0x0000ED0C
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x00010B29 File Offset: 0x0000ED29
		[Bindable(true)]
		[XmlAttribute("XmlTenchiso")]
		public string XmlTenchiso
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.XmlTenchiso);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.XmlTenchiso, value);
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00010B3C File Offset: 0x0000ED3C
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x00010B59 File Offset: 0x0000ED59
		[XmlAttribute("XmlMamay")]
		[Bindable(true)]
		public string XmlMamay
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvuclsChitiet.Columns.XmlMamay);
			}
			set
			{
				base.SetColumnValue(DmucDichvuclsChitiet.Columns.XmlMamay, value);
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00010B6C File Offset: 0x0000ED6C
		public static void Insert(string varMaChitietdichvu, string varMaChitietdichvuBhyt, string varMaQd, string varSttDmbhyt, string varTenChitietdichvu, string varTenChitietdichvuBhyt, short varIdDichvu, string varMaDonvitinh, string varBinhthuongNam, string varBinhthuongNu, byte? varTrangThai, byte? varHienThi, decimal? varDonGia, string varMotaThem, int? varSttHthi, short? varIdKhoaThuchien, short? varIdPhongThuchien, string varChiDan, string varNhomBaocao, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoathuchien, byte? varTuTuc, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varCoChitiet, int? varIdCha, int? varIdVungkhaosat, string varBodypart, string varViewPosition, string varMauChuan, string varMauCanhan, byte? varLaChiphithem, int? varSoluongChitieu, string varMaPhuongphapthu, string varKihieuDinhtinhDat, string varIdCamchidinhchungphieu, byte? varSingleService, string varNhomInphoiBHYT, byte? varLaDvuKiemnghiem, string varLoaiPttt, string varPpVocam, DateTime? varNgayBatdau, DateTime? varNgayCongbo, DateTime? varNgayKetthuc, string varXmlMadichvu, string varXmlMachiso, string varXmlTenchiso, string varXmlMamay)
		{
			DmucDichvuclsChitiet dmucDichvuclsChitiet = new DmucDichvuclsChitiet();
			dmucDichvuclsChitiet.MaChitietdichvu = varMaChitietdichvu;
			dmucDichvuclsChitiet.MaChitietdichvuBhyt = varMaChitietdichvuBhyt;
			dmucDichvuclsChitiet.MaQd = varMaQd;
			dmucDichvuclsChitiet.SttDmbhyt = varSttDmbhyt;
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
			dmucDichvuclsChitiet.NhomInphoiBHYT = varNhomInphoiBHYT;
			dmucDichvuclsChitiet.LaDvuKiemnghiem = varLaDvuKiemnghiem;
			dmucDichvuclsChitiet.LoaiPttt = varLoaiPttt;
			dmucDichvuclsChitiet.PpVocam = varPpVocam;
			dmucDichvuclsChitiet.NgayBatdau = varNgayBatdau;
			dmucDichvuclsChitiet.NgayCongbo = varNgayCongbo;
			dmucDichvuclsChitiet.NgayKetthuc = varNgayKetthuc;
			dmucDichvuclsChitiet.XmlMadichvu = varXmlMadichvu;
			dmucDichvuclsChitiet.XmlMachiso = varXmlMachiso;
			dmucDichvuclsChitiet.XmlTenchiso = varXmlTenchiso;
			dmucDichvuclsChitiet.XmlMamay = varXmlMamay;
			if (HttpContext.Current != null)
			{
				dmucDichvuclsChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvuclsChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00010D90 File Offset: 0x0000EF90
		public static void Update(int varIdChitietdichvu, string varMaChitietdichvu, string varMaChitietdichvuBhyt, string varMaQd, string varSttDmbhyt, string varTenChitietdichvu, string varTenChitietdichvuBhyt, short varIdDichvu, string varMaDonvitinh, string varBinhthuongNam, string varBinhthuongNu, byte? varTrangThai, byte? varHienThi, decimal? varDonGia, string varMotaThem, int? varSttHthi, short? varIdKhoaThuchien, short? varIdPhongThuchien, string varChiDan, string varNhomBaocao, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varMaKhoathuchien, byte? varTuTuc, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, byte? varCoChitiet, int? varIdCha, int? varIdVungkhaosat, string varBodypart, string varViewPosition, string varMauChuan, string varMauCanhan, byte? varLaChiphithem, int? varSoluongChitieu, string varMaPhuongphapthu, string varKihieuDinhtinhDat, string varIdCamchidinhchungphieu, byte? varSingleService, string varNhomInphoiBHYT, byte? varLaDvuKiemnghiem, string varLoaiPttt, string varPpVocam, DateTime? varNgayBatdau, DateTime? varNgayCongbo, DateTime? varNgayKetthuc, string varXmlMadichvu, string varXmlMachiso, string varXmlTenchiso, string varXmlMamay)
		{
			DmucDichvuclsChitiet dmucDichvuclsChitiet = new DmucDichvuclsChitiet();
			dmucDichvuclsChitiet.IdChitietdichvu = varIdChitietdichvu;
			dmucDichvuclsChitiet.MaChitietdichvu = varMaChitietdichvu;
			dmucDichvuclsChitiet.MaChitietdichvuBhyt = varMaChitietdichvuBhyt;
			dmucDichvuclsChitiet.MaQd = varMaQd;
			dmucDichvuclsChitiet.SttDmbhyt = varSttDmbhyt;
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
			dmucDichvuclsChitiet.NhomInphoiBHYT = varNhomInphoiBHYT;
			dmucDichvuclsChitiet.LaDvuKiemnghiem = varLaDvuKiemnghiem;
			dmucDichvuclsChitiet.LoaiPttt = varLoaiPttt;
			dmucDichvuclsChitiet.PpVocam = varPpVocam;
			dmucDichvuclsChitiet.NgayBatdau = varNgayBatdau;
			dmucDichvuclsChitiet.NgayCongbo = varNgayCongbo;
			dmucDichvuclsChitiet.NgayKetthuc = varNgayKetthuc;
			dmucDichvuclsChitiet.XmlMadichvu = varXmlMadichvu;
			dmucDichvuclsChitiet.XmlMachiso = varXmlMachiso;
			dmucDichvuclsChitiet.XmlTenchiso = varXmlTenchiso;
			dmucDichvuclsChitiet.XmlMamay = varXmlMamay;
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

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00010FC4 File Offset: 0x0000F1C4
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00010FE8 File Offset: 0x0000F1E8
		public static TableSchema.TableColumn MaChitietdichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0001100C File Offset: 0x0000F20C
		public static TableSchema.TableColumn MaChitietdichvuBhytColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00011030 File Offset: 0x0000F230
		public static TableSchema.TableColumn MaQdColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00011054 File Offset: 0x0000F254
		public static TableSchema.TableColumn SttDmbhytColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00011078 File Offset: 0x0000F278
		public static TableSchema.TableColumn TenChitietdichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0001109C File Offset: 0x0000F29C
		public static TableSchema.TableColumn TenChitietdichvuBhytColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x000110C0 File Offset: 0x0000F2C0
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x000110E4 File Offset: 0x0000F2E4
		public static TableSchema.TableColumn MaDonvitinhColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00011108 File Offset: 0x0000F308
		public static TableSchema.TableColumn BinhthuongNamColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001112C File Offset: 0x0000F32C
		public static TableSchema.TableColumn BinhthuongNuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00011150 File Offset: 0x0000F350
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00011174 File Offset: 0x0000F374
		public static TableSchema.TableColumn HienThiColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00011198 File Offset: 0x0000F398
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x000111BC File Offset: 0x0000F3BC
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x000111E0 File Offset: 0x0000F3E0
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00011204 File Offset: 0x0000F404
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00011228 File Offset: 0x0000F428
		public static TableSchema.TableColumn IdPhongThuchienColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0001124C File Offset: 0x0000F44C
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00011270 File Offset: 0x0000F470
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00011294 File Offset: 0x0000F494
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x000112B8 File Offset: 0x0000F4B8
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x000112DC File Offset: 0x0000F4DC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00011300 File Offset: 0x0000F500
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00011324 File Offset: 0x0000F524
		public static TableSchema.TableColumn MaKhoathuchienColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00011348 File Offset: 0x0000F548
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0001136C File Offset: 0x0000F56C
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00011390 File Offset: 0x0000F590
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x000113B4 File Offset: 0x0000F5B4
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x000113D8 File Offset: 0x0000F5D8
		public static TableSchema.TableColumn CoChitietColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x000113FC File Offset: 0x0000F5FC
		public static TableSchema.TableColumn IdChaColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00011420 File Offset: 0x0000F620
		public static TableSchema.TableColumn IdVungkhaosatColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00011444 File Offset: 0x0000F644
		public static TableSchema.TableColumn BodypartColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00011468 File Offset: 0x0000F668
		public static TableSchema.TableColumn ViewPositionColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0001148C File Offset: 0x0000F68C
		public static TableSchema.TableColumn MauChuanColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x000114B0 File Offset: 0x0000F6B0
		public static TableSchema.TableColumn MauCanhanColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[35];
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x000114D4 File Offset: 0x0000F6D4
		public static TableSchema.TableColumn LaChiphithemColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[36];
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x000114F8 File Offset: 0x0000F6F8
		public static TableSchema.TableColumn SoluongChitieuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[37];
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001151C File Offset: 0x0000F71C
		public static TableSchema.TableColumn MaPhuongphapthuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[38];
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00011540 File Offset: 0x0000F740
		public static TableSchema.TableColumn KihieuDinhtinhDatColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[39];
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00011564 File Offset: 0x0000F764
		public static TableSchema.TableColumn IdCamchidinhchungphieuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[40];
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00011588 File Offset: 0x0000F788
		public static TableSchema.TableColumn SingleServiceColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[41];
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x000115AC File Offset: 0x0000F7AC
		public static TableSchema.TableColumn NhomInphoiBHYTColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[42];
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x000115D0 File Offset: 0x0000F7D0
		public static TableSchema.TableColumn LaDvuKiemnghiemColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[43];
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x000115F4 File Offset: 0x0000F7F4
		public static TableSchema.TableColumn LoaiPtttColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[44];
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00011618 File Offset: 0x0000F818
		public static TableSchema.TableColumn PpVocamColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[45];
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0001163C File Offset: 0x0000F83C
		public static TableSchema.TableColumn NgayBatdauColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[46];
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00011660 File Offset: 0x0000F860
		public static TableSchema.TableColumn NgayCongboColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[47];
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00011684 File Offset: 0x0000F884
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[48];
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x000116A8 File Offset: 0x0000F8A8
		public static TableSchema.TableColumn XmlMadichvuColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[49];
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x000116CC File Offset: 0x0000F8CC
		public static TableSchema.TableColumn XmlMachisoColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[50];
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x000116F0 File Offset: 0x0000F8F0
		public static TableSchema.TableColumn XmlTenchisoColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[51];
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00011714 File Offset: 0x0000F914
		public static TableSchema.TableColumn XmlMamayColumn
		{
			get
			{
				return DmucDichvuclsChitiet.Schema.Columns[52];
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00011738 File Offset: 0x0000F938
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00011750 File Offset: 0x0000F950
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00011768 File Offset: 0x0000F968
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00011770 File Offset: 0x0000F970
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00011779 File Offset: 0x0000F979
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00011782 File Offset: 0x0000F982
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001178C File Offset: 0x0000F98C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000117A4 File Offset: 0x0000F9A4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000117BC File Offset: 0x0000F9BC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x000117D4 File Offset: 0x0000F9D4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000117EC File Offset: 0x0000F9EC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00011804 File Offset: 0x0000FA04
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001181B File Offset: 0x0000FA1B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00011823 File Offset: 0x0000FA23
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001182B File Offset: 0x0000FA2B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00011834 File Offset: 0x0000FA34
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001184C File Offset: 0x0000FA4C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00011864 File Offset: 0x0000FA64
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001187C File Offset: 0x0000FA7C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00011893 File Offset: 0x0000FA93
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000118A0 File Offset: 0x0000FAA0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000118B8 File Offset: 0x0000FAB8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000118D0 File Offset: 0x0000FAD0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x000118E8 File Offset: 0x0000FAE8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00011900 File Offset: 0x0000FB00
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00011918 File Offset: 0x0000FB18
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00011924 File Offset: 0x0000FB24
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001193B File Offset: 0x0000FB3B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00011944 File Offset: 0x0000FB44
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00011950 File Offset: 0x0000FB50
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00011967 File Offset: 0x0000FB67
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001196F File Offset: 0x0000FB6F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00011977 File Offset: 0x0000FB77
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00011980 File Offset: 0x0000FB80
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00011997 File Offset: 0x0000FB97
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000119A0 File Offset: 0x0000FBA0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000119B7 File Offset: 0x0000FBB7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000119C0 File Offset: 0x0000FBC0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000119D8 File Offset: 0x0000FBD8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000119F0 File Offset: 0x0000FBF0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000030 RID: 48
		public struct Columns
		{
			// Token: 0x04000150 RID: 336
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x04000151 RID: 337
			public static string MaChitietdichvu = "ma_chitietdichvu";

			// Token: 0x04000152 RID: 338
			public static string MaChitietdichvuBhyt = "ma_chitietdichvu_bhyt";

			// Token: 0x04000153 RID: 339
			public static string MaQd = "ma_QD";

			// Token: 0x04000154 RID: 340
			public static string SttDmbhyt = "stt_dmbhyt";

			// Token: 0x04000155 RID: 341
			public static string TenChitietdichvu = "ten_chitietdichvu";

			// Token: 0x04000156 RID: 342
			public static string TenChitietdichvuBhyt = "ten_chitietdichvu_bhyt";

			// Token: 0x04000157 RID: 343
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000158 RID: 344
			public static string MaDonvitinh = "ma_donvitinh";

			// Token: 0x04000159 RID: 345
			public static string BinhthuongNam = "binhthuong_nam";

			// Token: 0x0400015A RID: 346
			public static string BinhthuongNu = "binhthuong_nu";

			// Token: 0x0400015B RID: 347
			public static string TrangThai = "trang_thai";

			// Token: 0x0400015C RID: 348
			public static string HienThi = "hien_thi";

			// Token: 0x0400015D RID: 349
			public static string DonGia = "don_gia";

			// Token: 0x0400015E RID: 350
			public static string MotaThem = "mota_them";

			// Token: 0x0400015F RID: 351
			public static string SttHthi = "stt_hthi";

			// Token: 0x04000160 RID: 352
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x04000161 RID: 353
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x04000162 RID: 354
			public static string ChiDan = "chi_dan";

			// Token: 0x04000163 RID: 355
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x04000164 RID: 356
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000165 RID: 357
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000166 RID: 358
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000167 RID: 359
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000168 RID: 360
			public static string MaKhoathuchien = "ma_khoathuchien";

			// Token: 0x04000169 RID: 361
			public static string TuTuc = "tu_tuc";

			// Token: 0x0400016A RID: 362
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x0400016B RID: 363
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x0400016C RID: 364
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x0400016D RID: 365
			public static string CoChitiet = "co_chitiet";

			// Token: 0x0400016E RID: 366
			public static string IdCha = "id_cha";

			// Token: 0x0400016F RID: 367
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000170 RID: 368
			public static string Bodypart = "Bodypart";

			// Token: 0x04000171 RID: 369
			public static string ViewPosition = "ViewPosition";

			// Token: 0x04000172 RID: 370
			public static string MauChuan = "mau_chuan";

			// Token: 0x04000173 RID: 371
			public static string MauCanhan = "mau_canhan";

			// Token: 0x04000174 RID: 372
			public static string LaChiphithem = "la_chiphithem";

			// Token: 0x04000175 RID: 373
			public static string SoluongChitieu = "soluong_chitieu";

			// Token: 0x04000176 RID: 374
			public static string MaPhuongphapthu = "ma_phuongphapthu";

			// Token: 0x04000177 RID: 375
			public static string KihieuDinhtinhDat = "kihieu_dinhtinh_dat";

			// Token: 0x04000178 RID: 376
			public static string IdCamchidinhchungphieu = "id_camchidinhchungphieu";

			// Token: 0x04000179 RID: 377
			public static string SingleService = "single_service";

			// Token: 0x0400017A RID: 378
			public static string NhomInphoiBHYT = "nhom_inphoiBHYT";

			// Token: 0x0400017B RID: 379
			public static string LaDvuKiemnghiem = "la_dvu_kiemnghiem";

			// Token: 0x0400017C RID: 380
			public static string LoaiPttt = "loai_pttt";

			// Token: 0x0400017D RID: 381
			public static string PpVocam = "pp_vocam";

			// Token: 0x0400017E RID: 382
			public static string NgayBatdau = "ngay_batdau";

			// Token: 0x0400017F RID: 383
			public static string NgayCongbo = "ngay_congbo";

			// Token: 0x04000180 RID: 384
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000181 RID: 385
			public static string XmlMadichvu = "xml_madichvu";

			// Token: 0x04000182 RID: 386
			public static string XmlMachiso = "xml_machiso";

			// Token: 0x04000183 RID: 387
			public static string XmlTenchiso = "xml_tenchiso";

			// Token: 0x04000184 RID: 388
			public static string XmlMamay = "xml_mamay";
		}
	}
}
