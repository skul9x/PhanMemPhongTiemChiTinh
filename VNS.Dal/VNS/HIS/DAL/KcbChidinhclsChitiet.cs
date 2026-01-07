using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000093 RID: 147
	[Serializable]
	public class KcbChidinhclsChitiet : ActiveRecord<KcbChidinhclsChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x060010FD RID: 4349 RVA: 0x0003E4F8 File Offset: 0x0003C6F8
		public KcbChidinhclsChitiet()
		{
			KcbChidinhclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0003E517 File Offset: 0x0003C717
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0003E524 File Offset: 0x0003C724
		public KcbChidinhclsChitiet(bool useDatabaseDefaults)
		{
			KcbChidinhclsChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0003E556 File Offset: 0x0003C756
		public KcbChidinhclsChitiet(object keyID)
		{
			KcbChidinhclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0003E576 File Offset: 0x0003C776
		public KcbChidinhclsChitiet(string columnName, object columnValue)
		{
			KcbChidinhclsChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0003E597 File Offset: 0x0003C797
		protected static void SetSQLProps()
		{
			KcbChidinhclsChitiet.GetTableSchema();
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x0003E5A0 File Offset: 0x0003C7A0
		public static Query CreateQuery()
		{
			return new Query(KcbChidinhclsChitiet.Schema);
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0003E5BC File Offset: 0x0003C7BC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbChidinhclsChitiet>.BaseSchema == null)
				{
					KcbChidinhclsChitiet.SetSQLProps();
				}
				return RecordBase<KcbChidinhclsChitiet>.BaseSchema;
			}
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x0003E5E8 File Offset: 0x0003C7E8
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbChidinhclsChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_chidinhcls_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitietchidinh";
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
				tableColumn2.ColumnName = "id_kham";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "((-1))";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_chidinh";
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
				tableColumn4.ColumnName = "id_chidinh_chuyengoi";
				tableColumn4.DataType = DbType.Int64;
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
				tableColumn5.ColumnName = "id_dichvu";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "id_chitietdichvu";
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
				tableColumn7.ColumnName = "ptram_bhyt_goc";
				tableColumn7.DataType = DbType.Decimal;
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
				tableColumn8.ColumnName = "ptram_bhyt";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "gia_danhmuc";
				tableColumn9.DataType = DbType.Currency;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "madoituong_gia";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 5;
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
				tableColumn11.DataType = DbType.Currency;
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
				tableColumn12.ColumnName = "phu_thu";
				tableColumn12.DataType = DbType.Currency;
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
				tableColumn13.ColumnName = "nguoi_tao";
				tableColumn13.DataType = DbType.AnsiString;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "id_loaichidinh";
				tableColumn14.DataType = DbType.Byte;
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
				tableColumn15.ColumnName = "ngay_tao";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "(getdate())";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_sua";
				tableColumn16.DataType = DbType.DateTime;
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
				tableColumn17.ColumnName = "nguoi_sua";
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
				tableColumn18.ColumnName = "trangthai_thanhtoan";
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
				tableColumn19.ColumnName = "ngay_thanhtoan";
				tableColumn19.DataType = DbType.DateTime;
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
				tableColumn20.ColumnName = "trangthai_huy";
				tableColumn20.DataType = DbType.Byte;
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
				tableColumn21.ColumnName = "tu_tuc";
				tableColumn21.DataType = DbType.Byte;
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
				tableColumn22.ColumnName = "loai_chietkhau";
				tableColumn22.DataType = DbType.Byte;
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
				tableColumn23.ColumnName = "id_doituong_kcb";
				tableColumn23.DataType = DbType.Int16;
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
				tableColumn24.ColumnName = "id_benhnhan";
				tableColumn24.DataType = DbType.Int64;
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
				tableColumn25.ColumnName = "ma_luotkham";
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
				tableColumn26.ColumnName = "so_luong";
				tableColumn26.DataType = DbType.Int32;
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
				tableColumn27.ColumnName = "trang_thai";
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
				tableColumn28.ColumnName = "trangthai_bhyt";
				tableColumn28.DataType = DbType.Byte;
				tableColumn28.MaxLength = 0;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "((0))";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "hienthi_baocao";
				tableColumn29.DataType = DbType.Byte;
				tableColumn29.MaxLength = 0;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = false;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "((1))";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "bhyt_chitra";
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
				tableColumn31.ColumnName = "bnhan_chitra";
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
				tableColumn32.ColumnName = "id_thanhtoan";
				tableColumn32.DataType = DbType.Int64;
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
				tableColumn33.ColumnName = "id_khoa_thuchien";
				tableColumn33.DataType = DbType.Int16;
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
				tableColumn34.ColumnName = "id_phong_thuchien";
				tableColumn34.DataType = DbType.Int16;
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
				tableColumn35.ColumnName = "tile_chietkhau";
				tableColumn35.DataType = DbType.Decimal;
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
				tableColumn36.ColumnName = "tien_chietkhau";
				tableColumn36.DataType = DbType.Decimal;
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
				tableColumn37.ColumnName = "kieu_chietkhau";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 5;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "id_goi";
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
				tableColumn39.ColumnName = "trong_goi";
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
				tableColumn40.ColumnName = "id_bacsi_thuchien";
				tableColumn40.DataType = DbType.Int16;
				tableColumn40.MaxLength = 0;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "nguoi_thuchien";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 30;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "ngay_thuchien";
				tableColumn42.DataType = DbType.DateTime;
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
				tableColumn43.ColumnName = "imgPath1";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 255;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "imgPath2";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 255;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "imgPath3";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 255;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "imgPath4";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 255;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "FTPImage";
				tableColumn47.DataType = DbType.Byte;
				tableColumn47.MaxLength = 0;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "((0))";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "ket_qua";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 100;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "chidinh_goidichvu";
				tableColumn49.DataType = DbType.Byte;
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
				tableColumn50.ColumnName = "nguon_thanhtoan";
				tableColumn50.DataType = DbType.Byte;
				tableColumn50.MaxLength = 0;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "ip_maytao";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 30;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "ip_maysua";
				tableColumn52.DataType = DbType.String;
				tableColumn52.MaxLength = 30;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				tableColumn52.DefaultSetting = "";
				tableColumn52.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "ten_maytao";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 100;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "ten_maysua";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 100;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "chitieu_phantich";
				tableColumn55.DataType = DbType.Int16;
				tableColumn55.MaxLength = 0;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "mahoa_mau";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 30;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				tableColumn56.DefaultSetting = "";
				tableColumn56.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "mau_uutien";
				tableColumn57.DataType = DbType.Byte;
				tableColumn57.MaxLength = 0;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				tableColumn57.DefaultSetting = "";
				tableColumn57.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "ngayhen_trakq";
				tableColumn58.DataType = DbType.DateTime;
				tableColumn58.MaxLength = 0;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				tableColumn58.DefaultSetting = "";
				tableColumn58.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "thetichkhoiluong_mau";
				tableColumn59.DataType = DbType.Int16;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				tableColumn59.DefaultSetting = "";
				tableColumn59.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "tinhtrang_mau";
				tableColumn60.DataType = DbType.String;
				tableColumn60.MaxLength = 255;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				tableColumn60.DefaultSetting = "";
				tableColumn60.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn60);
				RecordBase<KcbChidinhclsChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_chidinhcls_chitiet", table);
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x00040380 File Offset: 0x0003E580
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x0004039D File Offset: 0x0003E59D
		[Bindable(true)]
		[XmlAttribute("IdChitietchidinh")]
		public long IdChitietchidinh
		{
			get
			{
				return base.GetColumnValue<long>(KcbChidinhclsChitiet.Columns.IdChitietchidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdChitietchidinh, value);
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x000403B4 File Offset: 0x0003E5B4
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x000403D1 File Offset: 0x0003E5D1
		[XmlAttribute("IdKham")]
		[Bindable(true)]
		public long? IdKham
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhclsChitiet.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdKham, value);
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x000403E8 File Offset: 0x0003E5E8
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x00040405 File Offset: 0x0003E605
		[Bindable(true)]
		[XmlAttribute("IdChidinh")]
		public long IdChidinh
		{
			get
			{
				return base.GetColumnValue<long>(KcbChidinhclsChitiet.Columns.IdChidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdChidinh, value);
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x0004041C File Offset: 0x0003E61C
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x00040439 File Offset: 0x0003E639
		[XmlAttribute("IdChidinhChuyengoi")]
		[Bindable(true)]
		public long? IdChidinhChuyengoi
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhclsChitiet.Columns.IdChidinhChuyengoi);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdChidinhChuyengoi, value);
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x00040450 File Offset: 0x0003E650
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x0004046D File Offset: 0x0003E66D
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public short? IdDichvu
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdDichvu, value);
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x00040484 File Offset: 0x0003E684
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x000404A1 File Offset: 0x0003E6A1
		[Bindable(true)]
		[XmlAttribute("IdChitietdichvu")]
		public int IdChitietdichvu
		{
			get
			{
				return base.GetColumnValue<int>(KcbChidinhclsChitiet.Columns.IdChitietdichvu);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdChitietdichvu, value);
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x000404B8 File Offset: 0x0003E6B8
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x000404D5 File Offset: 0x0003E6D5
		[Bindable(true)]
		[XmlAttribute("PtramBhytGoc")]
		public decimal? PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x000404EC File Offset: 0x0003E6EC
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x00040509 File Offset: 0x0003E709
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public decimal? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x00040520 File Offset: 0x0003E720
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x0004053D File Offset: 0x0003E73D
		[XmlAttribute("GiaDanhmuc")]
		[Bindable(true)]
		public decimal GiaDanhmuc
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbChidinhclsChitiet.Columns.GiaDanhmuc);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.GiaDanhmuc, value);
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x00040554 File Offset: 0x0003E754
		// (set) Token: 0x06001119 RID: 4377 RVA: 0x00040571 File Offset: 0x0003E771
		[XmlAttribute("MadoituongGia")]
		[Bindable(true)]
		public string MadoituongGia
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.MadoituongGia);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.MadoituongGia, value);
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x00040584 File Offset: 0x0003E784
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x000405A1 File Offset: 0x0003E7A1
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x000405B8 File Offset: 0x0003E7B8
		// (set) Token: 0x0600111D RID: 4381 RVA: 0x000405D5 File Offset: 0x0003E7D5
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.PhuThu, value);
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x000405EC File Offset: 0x0003E7EC
		// (set) Token: 0x0600111F RID: 4383 RVA: 0x00040609 File Offset: 0x0003E809
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x0004061C File Offset: 0x0003E81C
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x00040639 File Offset: 0x0003E839
		[Bindable(true)]
		[XmlAttribute("IdLoaichidinh")]
		public byte? IdLoaichidinh
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.IdLoaichidinh);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdLoaichidinh, value);
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x00040650 File Offset: 0x0003E850
		// (set) Token: 0x06001123 RID: 4387 RVA: 0x0004066D File Offset: 0x0003E86D
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x00040684 File Offset: 0x0003E884
		// (set) Token: 0x06001125 RID: 4389 RVA: 0x000406A1 File Offset: 0x0003E8A1
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x000406B8 File Offset: 0x0003E8B8
		// (set) Token: 0x06001127 RID: 4391 RVA: 0x000406D5 File Offset: 0x0003E8D5
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x000406E8 File Offset: 0x0003E8E8
		// (set) Token: 0x06001129 RID: 4393 RVA: 0x00040705 File Offset: 0x0003E905
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
		public byte? TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x0004071C File Offset: 0x0003E91C
		// (set) Token: 0x0600112B RID: 4395 RVA: 0x00040739 File Offset: 0x0003E939
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x00040750 File Offset: 0x0003E950
		// (set) Token: 0x0600112D RID: 4397 RVA: 0x0004076D File Offset: 0x0003E96D
		[XmlAttribute("TrangthaiHuy")]
		[Bindable(true)]
		public byte? TrangthaiHuy
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrangthaiHuy);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrangthaiHuy, value);
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x00040784 File Offset: 0x0003E984
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x000407A1 File Offset: 0x0003E9A1
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public byte? TuTuc
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TuTuc, value);
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x000407B8 File Offset: 0x0003E9B8
		// (set) Token: 0x06001131 RID: 4401 RVA: 0x000407D5 File Offset: 0x0003E9D5
		[XmlAttribute("LoaiChietkhau")]
		[Bindable(true)]
		public byte? LoaiChietkhau
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.LoaiChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.LoaiChietkhau, value);
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x000407EC File Offset: 0x0003E9EC
		// (set) Token: 0x06001133 RID: 4403 RVA: 0x00040809 File Offset: 0x0003EA09
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public short? IdDoituongKcb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdDoituongKcb, value);
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x00040820 File Offset: 0x0003EA20
		// (set) Token: 0x06001135 RID: 4405 RVA: 0x0004083D File Offset: 0x0003EA3D
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhclsChitiet.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x00040854 File Offset: 0x0003EA54
		// (set) Token: 0x06001137 RID: 4407 RVA: 0x00040871 File Offset: 0x0003EA71
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x00040884 File Offset: 0x0003EA84
		// (set) Token: 0x06001139 RID: 4409 RVA: 0x000408A1 File Offset: 0x0003EAA1
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int? SoLuong
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChidinhclsChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x000408B8 File Offset: 0x0003EAB8
		// (set) Token: 0x0600113B RID: 4411 RVA: 0x000408D5 File Offset: 0x0003EAD5
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrangThai, value);
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x000408EC File Offset: 0x0003EAEC
		// (set) Token: 0x0600113D RID: 4413 RVA: 0x00040909 File Offset: 0x0003EB09
		[Bindable(true)]
		[XmlAttribute("TrangthaiBhyt")]
		public byte? TrangthaiBhyt
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrangthaiBhyt);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrangthaiBhyt, value);
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x00040920 File Offset: 0x0003EB20
		// (set) Token: 0x0600113F RID: 4415 RVA: 0x0004093D File Offset: 0x0003EB3D
		[XmlAttribute("HienthiBaocao")]
		[Bindable(true)]
		public byte HienthiBaocao
		{
			get
			{
				return base.GetColumnValue<byte>(KcbChidinhclsChitiet.Columns.HienthiBaocao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.HienthiBaocao, value);
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x00040954 File Offset: 0x0003EB54
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x00040971 File Offset: 0x0003EB71
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal? BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.BhytChitra, value);
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x00040988 File Offset: 0x0003EB88
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x000409A5 File Offset: 0x0003EBA5
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
		public decimal? BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x000409BC File Offset: 0x0003EBBC
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x000409D9 File Offset: 0x0003EBD9
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long? IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChidinhclsChitiet.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x000409F0 File Offset: 0x0003EBF0
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x00040A0D File Offset: 0x0003EC0D
		[XmlAttribute("IdKhoaThuchien")]
		[Bindable(true)]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x00040A24 File Offset: 0x0003EC24
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x00040A41 File Offset: 0x0003EC41
		[Bindable(true)]
		[XmlAttribute("IdPhongThuchien")]
		public short? IdPhongThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdPhongThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdPhongThuchien, value);
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x00040A58 File Offset: 0x0003EC58
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x00040A75 File Offset: 0x0003EC75
		[Bindable(true)]
		[XmlAttribute("TileChietkhau")]
		public decimal? TileChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.TileChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TileChietkhau, value);
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x00040A8C File Offset: 0x0003EC8C
		// (set) Token: 0x0600114D RID: 4429 RVA: 0x00040AA9 File Offset: 0x0003ECA9
		[Bindable(true)]
		[XmlAttribute("TienChietkhau")]
		public decimal? TienChietkhau
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChidinhclsChitiet.Columns.TienChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TienChietkhau, value);
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x0600114E RID: 4430 RVA: 0x00040AC0 File Offset: 0x0003ECC0
		// (set) Token: 0x0600114F RID: 4431 RVA: 0x00040ADD File Offset: 0x0003ECDD
		[XmlAttribute("KieuChietkhau")]
		[Bindable(true)]
		public string KieuChietkhau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.KieuChietkhau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.KieuChietkhau, value);
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x00040AF0 File Offset: 0x0003ECF0
		// (set) Token: 0x06001151 RID: 4433 RVA: 0x00040B0D File Offset: 0x0003ED0D
		[XmlAttribute("IdGoi")]
		[Bindable(true)]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChidinhclsChitiet.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdGoi, value);
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x00040B24 File Offset: 0x0003ED24
		// (set) Token: 0x06001153 RID: 4435 RVA: 0x00040B41 File Offset: 0x0003ED41
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TrongGoi, value);
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00040B58 File Offset: 0x0003ED58
		// (set) Token: 0x06001155 RID: 4437 RVA: 0x00040B75 File Offset: 0x0003ED75
		[XmlAttribute("IdBacsiThuchien")]
		[Bindable(true)]
		public short? IdBacsiThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.IdBacsiThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IdBacsiThuchien, value);
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x00040B8C File Offset: 0x0003ED8C
		// (set) Token: 0x06001157 RID: 4439 RVA: 0x00040BA9 File Offset: 0x0003EDA9
		[XmlAttribute("NguoiThuchien")]
		[Bindable(true)]
		public string NguoiThuchien
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.NguoiThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NguoiThuchien, value);
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x00040BBC File Offset: 0x0003EDBC
		// (set) Token: 0x06001159 RID: 4441 RVA: 0x00040BD9 File Offset: 0x0003EDD9
		[XmlAttribute("NgayThuchien")]
		[Bindable(true)]
		public DateTime? NgayThuchien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgayThuchien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgayThuchien, value);
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x00040BF0 File Offset: 0x0003EDF0
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x00040C0D File Offset: 0x0003EE0D
		[Bindable(true)]
		[XmlAttribute("ImgPath1")]
		public string ImgPath1
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.ImgPath1);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ImgPath1, value);
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x00040C20 File Offset: 0x0003EE20
		// (set) Token: 0x0600115D RID: 4445 RVA: 0x00040C3D File Offset: 0x0003EE3D
		[Bindable(true)]
		[XmlAttribute("ImgPath2")]
		public string ImgPath2
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.ImgPath2);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ImgPath2, value);
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x00040C50 File Offset: 0x0003EE50
		// (set) Token: 0x0600115F RID: 4447 RVA: 0x00040C6D File Offset: 0x0003EE6D
		[Bindable(true)]
		[XmlAttribute("ImgPath3")]
		public string ImgPath3
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.ImgPath3);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ImgPath3, value);
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x00040C80 File Offset: 0x0003EE80
		// (set) Token: 0x06001161 RID: 4449 RVA: 0x00040C9D File Offset: 0x0003EE9D
		[XmlAttribute("ImgPath4")]
		[Bindable(true)]
		public string ImgPath4
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.ImgPath4);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ImgPath4, value);
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x00040CB0 File Offset: 0x0003EEB0
		// (set) Token: 0x06001163 RID: 4451 RVA: 0x00040CCD File Offset: 0x0003EECD
		[XmlAttribute("FTPImage")]
		[Bindable(true)]
		public byte? FTPImage
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.FTPImage);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.FTPImage, value);
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x00040CE4 File Offset: 0x0003EEE4
		// (set) Token: 0x06001165 RID: 4453 RVA: 0x00040D01 File Offset: 0x0003EF01
		[XmlAttribute("KetQua")]
		[Bindable(true)]
		public string KetQua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.KetQua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.KetQua, value);
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x00040D14 File Offset: 0x0003EF14
		// (set) Token: 0x06001167 RID: 4455 RVA: 0x00040D31 File Offset: 0x0003EF31
		[XmlAttribute("ChidinhGoidichvu")]
		[Bindable(true)]
		public byte? ChidinhGoidichvu
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.ChidinhGoidichvu);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ChidinhGoidichvu, value);
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x00040D48 File Offset: 0x0003EF48
		// (set) Token: 0x06001169 RID: 4457 RVA: 0x00040D65 File Offset: 0x0003EF65
		[Bindable(true)]
		[XmlAttribute("NguonThanhtoan")]
		public byte? NguonThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.NguonThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NguonThanhtoan, value);
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x00040D7C File Offset: 0x0003EF7C
		// (set) Token: 0x0600116B RID: 4459 RVA: 0x00040D99 File Offset: 0x0003EF99
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x00040DAC File Offset: 0x0003EFAC
		// (set) Token: 0x0600116D RID: 4461 RVA: 0x00040DC9 File Offset: 0x0003EFC9
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x00040DDC File Offset: 0x0003EFDC
		// (set) Token: 0x0600116F RID: 4463 RVA: 0x00040DF9 File Offset: 0x0003EFF9
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TenMaytao, value);
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x00040E0C File Offset: 0x0003F00C
		// (set) Token: 0x06001171 RID: 4465 RVA: 0x00040E29 File Offset: 0x0003F029
		[Bindable(true)]
		[XmlAttribute("TenMaysua")]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TenMaysua, value);
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x00040E3C File Offset: 0x0003F03C
		// (set) Token: 0x06001173 RID: 4467 RVA: 0x00040E59 File Offset: 0x0003F059
		[XmlAttribute("ChitieuPhantich")]
		[Bindable(true)]
		public short? ChitieuPhantich
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.ChitieuPhantich);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ChitieuPhantich, value);
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001174 RID: 4468 RVA: 0x00040E70 File Offset: 0x0003F070
		// (set) Token: 0x06001175 RID: 4469 RVA: 0x00040E8D File Offset: 0x0003F08D
		[Bindable(true)]
		[XmlAttribute("MahoaMau")]
		public string MahoaMau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.MahoaMau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.MahoaMau, value);
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001176 RID: 4470 RVA: 0x00040EA0 File Offset: 0x0003F0A0
		// (set) Token: 0x06001177 RID: 4471 RVA: 0x00040EBD File Offset: 0x0003F0BD
		[XmlAttribute("MauUutien")]
		[Bindable(true)]
		public byte? MauUutien
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChidinhclsChitiet.Columns.MauUutien);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.MauUutien, value);
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x00040ED4 File Offset: 0x0003F0D4
		// (set) Token: 0x06001179 RID: 4473 RVA: 0x00040EF1 File Offset: 0x0003F0F1
		[Bindable(true)]
		[XmlAttribute("NgayhenTrakq")]
		public DateTime? NgayhenTrakq
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChidinhclsChitiet.Columns.NgayhenTrakq);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.NgayhenTrakq, value);
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x00040F08 File Offset: 0x0003F108
		// (set) Token: 0x0600117B RID: 4475 RVA: 0x00040F25 File Offset: 0x0003F125
		[XmlAttribute("ThetichkhoiluongMau")]
		[Bindable(true)]
		public short? ThetichkhoiluongMau
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChidinhclsChitiet.Columns.ThetichkhoiluongMau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.ThetichkhoiluongMau, value);
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x00040F3C File Offset: 0x0003F13C
		// (set) Token: 0x0600117D RID: 4477 RVA: 0x00040F59 File Offset: 0x0003F159
		[XmlAttribute("TinhtrangMau")]
		[Bindable(true)]
		public string TinhtrangMau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChidinhclsChitiet.Columns.TinhtrangMau);
			}
			set
			{
				base.SetColumnValue(KcbChidinhclsChitiet.Columns.TinhtrangMau, value);
			}
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00040F6C File Offset: 0x0003F16C
		public static void Insert(long? varIdKham, long varIdChidinh, long? varIdChidinhChuyengoi, short? varIdDichvu, int varIdChitietdichvu, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal varGiaDanhmuc, string varMadoituongGia, decimal? varDonGia, decimal? varPhuThu, string varNguoiTao, byte? varIdLoaichidinh, DateTime? varNgayTao, DateTime? varNgaySua, string varNguoiSua, byte? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, byte? varTrangthaiHuy, byte? varTuTuc, byte? varLoaiChietkhau, short? varIdDoituongKcb, long? varIdBenhnhan, string varMaLuotkham, int? varSoLuong, byte? varTrangThai, byte? varTrangthaiBhyt, byte varHienthiBaocao, decimal? varBhytChitra, decimal? varBnhanChitra, long? varIdThanhtoan, short? varIdKhoaThuchien, short? varIdPhongThuchien, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, short? varIdBacsiThuchien, string varNguoiThuchien, DateTime? varNgayThuchien, string varImgPath1, string varImgPath2, string varImgPath3, string varImgPath4, byte? varFTPImage, string varKetQua, byte? varChidinhGoidichvu, byte? varNguonThanhtoan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, short? varChitieuPhantich, string varMahoaMau, byte? varMauUutien, DateTime? varNgayhenTrakq, short? varThetichkhoiluongMau, string varTinhtrangMau)
		{
			KcbChidinhclsChitiet kcbChidinhclsChitiet = new KcbChidinhclsChitiet();
			kcbChidinhclsChitiet.IdKham = varIdKham;
			kcbChidinhclsChitiet.IdChidinh = varIdChidinh;
			kcbChidinhclsChitiet.IdChidinhChuyengoi = varIdChidinhChuyengoi;
			kcbChidinhclsChitiet.IdDichvu = varIdDichvu;
			kcbChidinhclsChitiet.IdChitietdichvu = varIdChitietdichvu;
			kcbChidinhclsChitiet.PtramBhytGoc = varPtramBhytGoc;
			kcbChidinhclsChitiet.PtramBhyt = varPtramBhyt;
			kcbChidinhclsChitiet.GiaDanhmuc = varGiaDanhmuc;
			kcbChidinhclsChitiet.MadoituongGia = varMadoituongGia;
			kcbChidinhclsChitiet.DonGia = varDonGia;
			kcbChidinhclsChitiet.PhuThu = varPhuThu;
			kcbChidinhclsChitiet.NguoiTao = varNguoiTao;
			kcbChidinhclsChitiet.IdLoaichidinh = varIdLoaichidinh;
			kcbChidinhclsChitiet.NgayTao = varNgayTao;
			kcbChidinhclsChitiet.NgaySua = varNgaySua;
			kcbChidinhclsChitiet.NguoiSua = varNguoiSua;
			kcbChidinhclsChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbChidinhclsChitiet.NgayThanhtoan = varNgayThanhtoan;
			kcbChidinhclsChitiet.TrangthaiHuy = varTrangthaiHuy;
			kcbChidinhclsChitiet.TuTuc = varTuTuc;
			kcbChidinhclsChitiet.LoaiChietkhau = varLoaiChietkhau;
			kcbChidinhclsChitiet.IdDoituongKcb = varIdDoituongKcb;
			kcbChidinhclsChitiet.IdBenhnhan = varIdBenhnhan;
			kcbChidinhclsChitiet.MaLuotkham = varMaLuotkham;
			kcbChidinhclsChitiet.SoLuong = varSoLuong;
			kcbChidinhclsChitiet.TrangThai = varTrangThai;
			kcbChidinhclsChitiet.TrangthaiBhyt = varTrangthaiBhyt;
			kcbChidinhclsChitiet.HienthiBaocao = varHienthiBaocao;
			kcbChidinhclsChitiet.BhytChitra = varBhytChitra;
			kcbChidinhclsChitiet.BnhanChitra = varBnhanChitra;
			kcbChidinhclsChitiet.IdThanhtoan = varIdThanhtoan;
			kcbChidinhclsChitiet.IdKhoaThuchien = varIdKhoaThuchien;
			kcbChidinhclsChitiet.IdPhongThuchien = varIdPhongThuchien;
			kcbChidinhclsChitiet.TileChietkhau = varTileChietkhau;
			kcbChidinhclsChitiet.TienChietkhau = varTienChietkhau;
			kcbChidinhclsChitiet.KieuChietkhau = varKieuChietkhau;
			kcbChidinhclsChitiet.IdGoi = varIdGoi;
			kcbChidinhclsChitiet.TrongGoi = varTrongGoi;
			kcbChidinhclsChitiet.IdBacsiThuchien = varIdBacsiThuchien;
			kcbChidinhclsChitiet.NguoiThuchien = varNguoiThuchien;
			kcbChidinhclsChitiet.NgayThuchien = varNgayThuchien;
			kcbChidinhclsChitiet.ImgPath1 = varImgPath1;
			kcbChidinhclsChitiet.ImgPath2 = varImgPath2;
			kcbChidinhclsChitiet.ImgPath3 = varImgPath3;
			kcbChidinhclsChitiet.ImgPath4 = varImgPath4;
			kcbChidinhclsChitiet.FTPImage = varFTPImage;
			kcbChidinhclsChitiet.KetQua = varKetQua;
			kcbChidinhclsChitiet.ChidinhGoidichvu = varChidinhGoidichvu;
			kcbChidinhclsChitiet.NguonThanhtoan = varNguonThanhtoan;
			kcbChidinhclsChitiet.IpMaytao = varIpMaytao;
			kcbChidinhclsChitiet.IpMaysua = varIpMaysua;
			kcbChidinhclsChitiet.TenMaytao = varTenMaytao;
			kcbChidinhclsChitiet.TenMaysua = varTenMaysua;
			kcbChidinhclsChitiet.ChitieuPhantich = varChitieuPhantich;
			kcbChidinhclsChitiet.MahoaMau = varMahoaMau;
			kcbChidinhclsChitiet.MauUutien = varMauUutien;
			kcbChidinhclsChitiet.NgayhenTrakq = varNgayhenTrakq;
			kcbChidinhclsChitiet.ThetichkhoiluongMau = varThetichkhoiluongMau;
			kcbChidinhclsChitiet.TinhtrangMau = varTinhtrangMau;
			if (HttpContext.Current != null)
			{
				kcbChidinhclsChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChidinhclsChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x000411D0 File Offset: 0x0003F3D0
		public static void Update(long varIdChitietchidinh, long? varIdKham, long varIdChidinh, long? varIdChidinhChuyengoi, short? varIdDichvu, int varIdChitietdichvu, decimal? varPtramBhytGoc, decimal? varPtramBhyt, decimal varGiaDanhmuc, string varMadoituongGia, decimal? varDonGia, decimal? varPhuThu, string varNguoiTao, byte? varIdLoaichidinh, DateTime? varNgayTao, DateTime? varNgaySua, string varNguoiSua, byte? varTrangthaiThanhtoan, DateTime? varNgayThanhtoan, byte? varTrangthaiHuy, byte? varTuTuc, byte? varLoaiChietkhau, short? varIdDoituongKcb, long? varIdBenhnhan, string varMaLuotkham, int? varSoLuong, byte? varTrangThai, byte? varTrangthaiBhyt, byte varHienthiBaocao, decimal? varBhytChitra, decimal? varBnhanChitra, long? varIdThanhtoan, short? varIdKhoaThuchien, short? varIdPhongThuchien, decimal? varTileChietkhau, decimal? varTienChietkhau, string varKieuChietkhau, int? varIdGoi, byte? varTrongGoi, short? varIdBacsiThuchien, string varNguoiThuchien, DateTime? varNgayThuchien, string varImgPath1, string varImgPath2, string varImgPath3, string varImgPath4, byte? varFTPImage, string varKetQua, byte? varChidinhGoidichvu, byte? varNguonThanhtoan, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, short? varChitieuPhantich, string varMahoaMau, byte? varMauUutien, DateTime? varNgayhenTrakq, short? varThetichkhoiluongMau, string varTinhtrangMau)
		{
			KcbChidinhclsChitiet kcbChidinhclsChitiet = new KcbChidinhclsChitiet();
			kcbChidinhclsChitiet.IdChitietchidinh = varIdChitietchidinh;
			kcbChidinhclsChitiet.IdKham = varIdKham;
			kcbChidinhclsChitiet.IdChidinh = varIdChidinh;
			kcbChidinhclsChitiet.IdChidinhChuyengoi = varIdChidinhChuyengoi;
			kcbChidinhclsChitiet.IdDichvu = varIdDichvu;
			kcbChidinhclsChitiet.IdChitietdichvu = varIdChitietdichvu;
			kcbChidinhclsChitiet.PtramBhytGoc = varPtramBhytGoc;
			kcbChidinhclsChitiet.PtramBhyt = varPtramBhyt;
			kcbChidinhclsChitiet.GiaDanhmuc = varGiaDanhmuc;
			kcbChidinhclsChitiet.MadoituongGia = varMadoituongGia;
			kcbChidinhclsChitiet.DonGia = varDonGia;
			kcbChidinhclsChitiet.PhuThu = varPhuThu;
			kcbChidinhclsChitiet.NguoiTao = varNguoiTao;
			kcbChidinhclsChitiet.IdLoaichidinh = varIdLoaichidinh;
			kcbChidinhclsChitiet.NgayTao = varNgayTao;
			kcbChidinhclsChitiet.NgaySua = varNgaySua;
			kcbChidinhclsChitiet.NguoiSua = varNguoiSua;
			kcbChidinhclsChitiet.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbChidinhclsChitiet.NgayThanhtoan = varNgayThanhtoan;
			kcbChidinhclsChitiet.TrangthaiHuy = varTrangthaiHuy;
			kcbChidinhclsChitiet.TuTuc = varTuTuc;
			kcbChidinhclsChitiet.LoaiChietkhau = varLoaiChietkhau;
			kcbChidinhclsChitiet.IdDoituongKcb = varIdDoituongKcb;
			kcbChidinhclsChitiet.IdBenhnhan = varIdBenhnhan;
			kcbChidinhclsChitiet.MaLuotkham = varMaLuotkham;
			kcbChidinhclsChitiet.SoLuong = varSoLuong;
			kcbChidinhclsChitiet.TrangThai = varTrangThai;
			kcbChidinhclsChitiet.TrangthaiBhyt = varTrangthaiBhyt;
			kcbChidinhclsChitiet.HienthiBaocao = varHienthiBaocao;
			kcbChidinhclsChitiet.BhytChitra = varBhytChitra;
			kcbChidinhclsChitiet.BnhanChitra = varBnhanChitra;
			kcbChidinhclsChitiet.IdThanhtoan = varIdThanhtoan;
			kcbChidinhclsChitiet.IdKhoaThuchien = varIdKhoaThuchien;
			kcbChidinhclsChitiet.IdPhongThuchien = varIdPhongThuchien;
			kcbChidinhclsChitiet.TileChietkhau = varTileChietkhau;
			kcbChidinhclsChitiet.TienChietkhau = varTienChietkhau;
			kcbChidinhclsChitiet.KieuChietkhau = varKieuChietkhau;
			kcbChidinhclsChitiet.IdGoi = varIdGoi;
			kcbChidinhclsChitiet.TrongGoi = varTrongGoi;
			kcbChidinhclsChitiet.IdBacsiThuchien = varIdBacsiThuchien;
			kcbChidinhclsChitiet.NguoiThuchien = varNguoiThuchien;
			kcbChidinhclsChitiet.NgayThuchien = varNgayThuchien;
			kcbChidinhclsChitiet.ImgPath1 = varImgPath1;
			kcbChidinhclsChitiet.ImgPath2 = varImgPath2;
			kcbChidinhclsChitiet.ImgPath3 = varImgPath3;
			kcbChidinhclsChitiet.ImgPath4 = varImgPath4;
			kcbChidinhclsChitiet.FTPImage = varFTPImage;
			kcbChidinhclsChitiet.KetQua = varKetQua;
			kcbChidinhclsChitiet.ChidinhGoidichvu = varChidinhGoidichvu;
			kcbChidinhclsChitiet.NguonThanhtoan = varNguonThanhtoan;
			kcbChidinhclsChitiet.IpMaytao = varIpMaytao;
			kcbChidinhclsChitiet.IpMaysua = varIpMaysua;
			kcbChidinhclsChitiet.TenMaytao = varTenMaytao;
			kcbChidinhclsChitiet.TenMaysua = varTenMaysua;
			kcbChidinhclsChitiet.ChitieuPhantich = varChitieuPhantich;
			kcbChidinhclsChitiet.MahoaMau = varMahoaMau;
			kcbChidinhclsChitiet.MauUutien = varMauUutien;
			kcbChidinhclsChitiet.NgayhenTrakq = varNgayhenTrakq;
			kcbChidinhclsChitiet.ThetichkhoiluongMau = varThetichkhoiluongMau;
			kcbChidinhclsChitiet.TinhtrangMau = varTinhtrangMau;
			kcbChidinhclsChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbChidinhclsChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChidinhclsChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x00041444 File Offset: 0x0003F644
		public static TableSchema.TableColumn IdChitietchidinhColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x00041468 File Offset: 0x0003F668
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x0004148C File Offset: 0x0003F68C
		public static TableSchema.TableColumn IdChidinhColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x000414B0 File Offset: 0x0003F6B0
		public static TableSchema.TableColumn IdChidinhChuyengoiColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x000414D4 File Offset: 0x0003F6D4
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x000414F8 File Offset: 0x0003F6F8
		public static TableSchema.TableColumn IdChitietdichvuColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x0004151C File Offset: 0x0003F71C
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x00041540 File Offset: 0x0003F740
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x00041564 File Offset: 0x0003F764
		public static TableSchema.TableColumn GiaDanhmucColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x00041588 File Offset: 0x0003F788
		public static TableSchema.TableColumn MadoituongGiaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x000415AC File Offset: 0x0003F7AC
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x000415D0 File Offset: 0x0003F7D0
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x000415F4 File Offset: 0x0003F7F4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x00041618 File Offset: 0x0003F818
		public static TableSchema.TableColumn IdLoaichidinhColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x0004163C File Offset: 0x0003F83C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x00041660 File Offset: 0x0003F860
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x00041684 File Offset: 0x0003F884
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x000416A8 File Offset: 0x0003F8A8
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x000416CC File Offset: 0x0003F8CC
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x000416F0 File Offset: 0x0003F8F0
		public static TableSchema.TableColumn TrangthaiHuyColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x00041714 File Offset: 0x0003F914
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x00041738 File Offset: 0x0003F938
		public static TableSchema.TableColumn LoaiChietkhauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x0004175C File Offset: 0x0003F95C
		public static TableSchema.TableColumn IdDoituongKcbColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[22];
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x00041780 File Offset: 0x0003F980
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[23];
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x000417A4 File Offset: 0x0003F9A4
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[24];
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x000417C8 File Offset: 0x0003F9C8
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[25];
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x000417EC File Offset: 0x0003F9EC
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[26];
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x00041810 File Offset: 0x0003FA10
		public static TableSchema.TableColumn TrangthaiBhytColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[27];
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x00041834 File Offset: 0x0003FA34
		public static TableSchema.TableColumn HienthiBaocaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[28];
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x00041858 File Offset: 0x0003FA58
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[29];
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x0004187C File Offset: 0x0003FA7C
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[30];
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x000418A0 File Offset: 0x0003FAA0
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[31];
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x000418C4 File Offset: 0x0003FAC4
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[32];
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x000418E8 File Offset: 0x0003FAE8
		public static TableSchema.TableColumn IdPhongThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[33];
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x0004190C File Offset: 0x0003FB0C
		public static TableSchema.TableColumn TileChietkhauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[34];
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00041930 File Offset: 0x0003FB30
		public static TableSchema.TableColumn TienChietkhauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[35];
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x00041954 File Offset: 0x0003FB54
		public static TableSchema.TableColumn KieuChietkhauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[36];
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x00041978 File Offset: 0x0003FB78
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[37];
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x0004199C File Offset: 0x0003FB9C
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[38];
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x000419C0 File Offset: 0x0003FBC0
		public static TableSchema.TableColumn IdBacsiThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[39];
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x000419E4 File Offset: 0x0003FBE4
		public static TableSchema.TableColumn NguoiThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[40];
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x00041A08 File Offset: 0x0003FC08
		public static TableSchema.TableColumn NgayThuchienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[41];
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x00041A2C File Offset: 0x0003FC2C
		public static TableSchema.TableColumn ImgPath1Column
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[42];
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x00041A50 File Offset: 0x0003FC50
		public static TableSchema.TableColumn ImgPath2Column
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[43];
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x00041A74 File Offset: 0x0003FC74
		public static TableSchema.TableColumn ImgPath3Column
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[44];
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x00041A98 File Offset: 0x0003FC98
		public static TableSchema.TableColumn ImgPath4Column
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[45];
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x00041ABC File Offset: 0x0003FCBC
		public static TableSchema.TableColumn FTPImageColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[46];
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x00041AE0 File Offset: 0x0003FCE0
		public static TableSchema.TableColumn KetQuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[47];
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x00041B04 File Offset: 0x0003FD04
		public static TableSchema.TableColumn ChidinhGoidichvuColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[48];
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x00041B28 File Offset: 0x0003FD28
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[49];
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x00041B4C File Offset: 0x0003FD4C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[50];
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x00041B70 File Offset: 0x0003FD70
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[51];
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x00041B94 File Offset: 0x0003FD94
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[52];
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x00041BB8 File Offset: 0x0003FDB8
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[53];
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x00041BDC File Offset: 0x0003FDDC
		public static TableSchema.TableColumn ChitieuPhantichColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[54];
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x00041C00 File Offset: 0x0003FE00
		public static TableSchema.TableColumn MahoaMauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[55];
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x00041C24 File Offset: 0x0003FE24
		public static TableSchema.TableColumn MauUutienColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[56];
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x00041C48 File Offset: 0x0003FE48
		public static TableSchema.TableColumn NgayhenTrakqColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[57];
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x00041C6C File Offset: 0x0003FE6C
		public static TableSchema.TableColumn ThetichkhoiluongMauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[58];
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x00041C90 File Offset: 0x0003FE90
		public static TableSchema.TableColumn TinhtrangMauColumn
		{
			get
			{
				return KcbChidinhclsChitiet.Schema.Columns[59];
			}
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00041CB4 File Offset: 0x0003FEB4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x00041CCC File Offset: 0x0003FECC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00041CE4 File Offset: 0x0003FEE4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x00041CEC File Offset: 0x0003FEEC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00041CF5 File Offset: 0x0003FEF5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00041CFE File Offset: 0x0003FEFE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00041D08 File Offset: 0x0003FF08
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x00041D20 File Offset: 0x0003FF20
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x00041D38 File Offset: 0x0003FF38
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x00041D50 File Offset: 0x0003FF50
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x00041D68 File Offset: 0x0003FF68
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00041D80 File Offset: 0x0003FF80
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x00041D97 File Offset: 0x0003FF97
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x00041D9F File Offset: 0x0003FF9F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x00041DA7 File Offset: 0x0003FFA7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x00041DB0 File Offset: 0x0003FFB0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x00041DC8 File Offset: 0x0003FFC8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00041DE0 File Offset: 0x0003FFE0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00041DF8 File Offset: 0x0003FFF8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x00041E0F File Offset: 0x0004000F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x00041E1C File Offset: 0x0004001C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x00041E34 File Offset: 0x00040034
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00041E4C File Offset: 0x0004004C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00041E64 File Offset: 0x00040064
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00041E7C File Offset: 0x0004007C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00041E94 File Offset: 0x00040094
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x00041EA0 File Offset: 0x000400A0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x00041EB7 File Offset: 0x000400B7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00041EC0 File Offset: 0x000400C0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00041ECC File Offset: 0x000400CC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00041EE3 File Offset: 0x000400E3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00041EEB File Offset: 0x000400EB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00041EF3 File Offset: 0x000400F3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00041EFC File Offset: 0x000400FC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00041F13 File Offset: 0x00040113
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00041F1C File Offset: 0x0004011C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00041F33 File Offset: 0x00040133
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00041F3C File Offset: 0x0004013C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00041F54 File Offset: 0x00040154
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00041F6C File Offset: 0x0004016C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000094 RID: 148
		public struct Columns
		{
			// Token: 0x04000395 RID: 917
			public static string IdChitietchidinh = "id_chitietchidinh";

			// Token: 0x04000396 RID: 918
			public static string IdKham = "id_kham";

			// Token: 0x04000397 RID: 919
			public static string IdChidinh = "id_chidinh";

			// Token: 0x04000398 RID: 920
			public static string IdChidinhChuyengoi = "id_chidinh_chuyengoi";

			// Token: 0x04000399 RID: 921
			public static string IdDichvu = "id_dichvu";

			// Token: 0x0400039A RID: 922
			public static string IdChitietdichvu = "id_chitietdichvu";

			// Token: 0x0400039B RID: 923
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x0400039C RID: 924
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x0400039D RID: 925
			public static string GiaDanhmuc = "gia_danhmuc";

			// Token: 0x0400039E RID: 926
			public static string MadoituongGia = "madoituong_gia";

			// Token: 0x0400039F RID: 927
			public static string DonGia = "don_gia";

			// Token: 0x040003A0 RID: 928
			public static string PhuThu = "phu_thu";

			// Token: 0x040003A1 RID: 929
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040003A2 RID: 930
			public static string IdLoaichidinh = "id_loaichidinh";

			// Token: 0x040003A3 RID: 931
			public static string NgayTao = "ngay_tao";

			// Token: 0x040003A4 RID: 932
			public static string NgaySua = "ngay_sua";

			// Token: 0x040003A5 RID: 933
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040003A6 RID: 934
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x040003A7 RID: 935
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x040003A8 RID: 936
			public static string TrangthaiHuy = "trangthai_huy";

			// Token: 0x040003A9 RID: 937
			public static string TuTuc = "tu_tuc";

			// Token: 0x040003AA RID: 938
			public static string LoaiChietkhau = "loai_chietkhau";

			// Token: 0x040003AB RID: 939
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x040003AC RID: 940
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040003AD RID: 941
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040003AE RID: 942
			public static string SoLuong = "so_luong";

			// Token: 0x040003AF RID: 943
			public static string TrangThai = "trang_thai";

			// Token: 0x040003B0 RID: 944
			public static string TrangthaiBhyt = "trangthai_bhyt";

			// Token: 0x040003B1 RID: 945
			public static string HienthiBaocao = "hienthi_baocao";

			// Token: 0x040003B2 RID: 946
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x040003B3 RID: 947
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x040003B4 RID: 948
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x040003B5 RID: 949
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x040003B6 RID: 950
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x040003B7 RID: 951
			public static string TileChietkhau = "tile_chietkhau";

			// Token: 0x040003B8 RID: 952
			public static string TienChietkhau = "tien_chietkhau";

			// Token: 0x040003B9 RID: 953
			public static string KieuChietkhau = "kieu_chietkhau";

			// Token: 0x040003BA RID: 954
			public static string IdGoi = "id_goi";

			// Token: 0x040003BB RID: 955
			public static string TrongGoi = "trong_goi";

			// Token: 0x040003BC RID: 956
			public static string IdBacsiThuchien = "id_bacsi_thuchien";

			// Token: 0x040003BD RID: 957
			public static string NguoiThuchien = "nguoi_thuchien";

			// Token: 0x040003BE RID: 958
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x040003BF RID: 959
			public static string ImgPath1 = "imgPath1";

			// Token: 0x040003C0 RID: 960
			public static string ImgPath2 = "imgPath2";

			// Token: 0x040003C1 RID: 961
			public static string ImgPath3 = "imgPath3";

			// Token: 0x040003C2 RID: 962
			public static string ImgPath4 = "imgPath4";

			// Token: 0x040003C3 RID: 963
			public static string FTPImage = "FTPImage";

			// Token: 0x040003C4 RID: 964
			public static string KetQua = "ket_qua";

			// Token: 0x040003C5 RID: 965
			public static string ChidinhGoidichvu = "chidinh_goidichvu";

			// Token: 0x040003C6 RID: 966
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x040003C7 RID: 967
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040003C8 RID: 968
			public static string IpMaysua = "ip_maysua";

			// Token: 0x040003C9 RID: 969
			public static string TenMaytao = "ten_maytao";

			// Token: 0x040003CA RID: 970
			public static string TenMaysua = "ten_maysua";

			// Token: 0x040003CB RID: 971
			public static string ChitieuPhantich = "chitieu_phantich";

			// Token: 0x040003CC RID: 972
			public static string MahoaMau = "mahoa_mau";

			// Token: 0x040003CD RID: 973
			public static string MauUutien = "mau_uutien";

			// Token: 0x040003CE RID: 974
			public static string NgayhenTrakq = "ngayhen_trakq";

			// Token: 0x040003CF RID: 975
			public static string ThetichkhoiluongMau = "thetichkhoiluong_mau";

			// Token: 0x040003D0 RID: 976
			public static string TinhtrangMau = "tinhtrang_mau";
		}
	}
}
