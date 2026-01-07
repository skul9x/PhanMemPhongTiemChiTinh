using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public class MethaDanhsachBenhnhan : ActiveRecord<MethaDanhsachBenhnhan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002CE7 RID: 11495 RVA: 0x000AAE68 File Offset: 0x000A9068
		public MethaDanhsachBenhnhan()
		{
			MethaDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000AAE87 File Offset: 0x000A9087
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000AAE94 File Offset: 0x000A9094
		public MethaDanhsachBenhnhan(bool useDatabaseDefaults)
		{
			MethaDanhsachBenhnhan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000AAEC6 File Offset: 0x000A90C6
		public MethaDanhsachBenhnhan(object keyID)
		{
			MethaDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000AAEE6 File Offset: 0x000A90E6
		public MethaDanhsachBenhnhan(string columnName, object columnValue)
		{
			MethaDanhsachBenhnhan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x000AAF07 File Offset: 0x000A9107
		protected static void SetSQLProps()
		{
			MethaDanhsachBenhnhan.GetTableSchema();
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x000AAF10 File Offset: 0x000A9110
		public static Query CreateQuery()
		{
			return new Query(MethaDanhsachBenhnhan.Schema);
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06002CEE RID: 11502 RVA: 0x000AAF2C File Offset: 0x000A912C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<MethaDanhsachBenhnhan>.BaseSchema == null)
				{
					MethaDanhsachBenhnhan.SetSQLProps();
				}
				return RecordBase<MethaDanhsachBenhnhan>.BaseSchema;
			}
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000AAF58 File Offset: 0x000A9158
		private static void GetTableSchema()
		{
			if (!RecordBase<MethaDanhsachBenhnhan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("metha_danhsach_benhnhan", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_benhnhan";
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
				tableColumn2.ColumnName = "ma_lienket";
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
				tableColumn3.ColumnName = "ma_benhnhan";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_benhnhan";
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
				tableColumn5.ColumnName = "tt_matinh";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "tt_maquan";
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
				tableColumn7.ColumnName = "tt_maxa";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "tt_thonap";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 20;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "diachi_thuongtru";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "tamtru_matinh";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 20;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "tamtru_maquan";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "tamtru_maxa";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 20;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "tamtru_thonap";
				tableColumn13.DataType = DbType.String;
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
				tableColumn14.ColumnName = "diachi_tamtru";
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
				tableColumn15.ColumnName = "ngay_sinh";
				tableColumn15.DataType = DbType.DateTime;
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
				tableColumn16.ColumnName = "nam_sinh";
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
				tableColumn17.ColumnName = "gioi_tinh";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 10;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_gioitinh";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 10;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "so_dienthoai";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 15;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "nghe_nghiep";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 50;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "dan_toc";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 20;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ton_giao";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 20;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "email";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 50;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "image_benhnhan";
				tableColumn24.DataType = DbType.Binary;
				tableColumn24.MaxLength = int.MaxValue;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "tt_honnhan";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 50;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "tt_hocvan";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 50;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "tt_taichinh";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 50;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "tt_dieutri";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 50;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = false;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "noi_gioithieu";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 255;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "coso_dtri";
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
				tableColumn31.ColumnName = "lacoso_giamgiu";
				tableColumn31.DataType = DbType.Byte;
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
				tableColumn32.ColumnName = "loai_giayto";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 20;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "so_giayto";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 20;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ngaycap";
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
				tableColumn35.ColumnName = "noicap";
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
				tableColumn36.ColumnName = "nguoithan_hovaten";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 50;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "nguoithan_moiquanhe";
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
				tableColumn38.ColumnName = "nguoithan_diachi";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 255;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "nguoithan_sdt";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 15;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "ngay_batdaudtri";
				tableColumn40.DataType = DbType.DateTime;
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
				tableColumn41.ColumnName = "nguoi_tiepdon";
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
				tableColumn42.ColumnName = "ngay_tiepdon";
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
				tableColumn43.ColumnName = "mota_them";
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
				tableColumn44.ColumnName = "nguoitao";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 20;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "ngaytao";
				tableColumn45.DataType = DbType.DateTime;
				tableColumn45.MaxLength = 0;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "nguoisua";
				tableColumn46.DataType = DbType.String;
				tableColumn46.MaxLength = 20;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "ngaysua";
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
				tableColumn48.ColumnName = "ipmaytao";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 20;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "ipmaysua";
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
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "last_action";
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
				RecordBase<MethaDanhsachBenhnhan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("metha_danhsach_benhnhan", table);
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x000AC840 File Offset: 0x000AAA40
		// (set) Token: 0x06002CF1 RID: 11505 RVA: 0x000AC85D File Offset: 0x000AAA5D
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(MethaDanhsachBenhnhan.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06002CF2 RID: 11506 RVA: 0x000AC874 File Offset: 0x000AAA74
		// (set) Token: 0x06002CF3 RID: 11507 RVA: 0x000AC891 File Offset: 0x000AAA91
		[Bindable(true)]
		[XmlAttribute("MaLienket")]
		public string MaLienket
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.MaLienket);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.MaLienket, value);
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x000AC8A4 File Offset: 0x000AAAA4
		// (set) Token: 0x06002CF5 RID: 11509 RVA: 0x000AC8C1 File Offset: 0x000AAAC1
		[Bindable(true)]
		[XmlAttribute("MaBenhnhan")]
		public string MaBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.MaBenhnhan);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.MaBenhnhan, value);
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06002CF6 RID: 11510 RVA: 0x000AC8D4 File Offset: 0x000AAAD4
		// (set) Token: 0x06002CF7 RID: 11511 RVA: 0x000AC8F1 File Offset: 0x000AAAF1
		[XmlAttribute("TenBenhnhan")]
		[Bindable(true)]
		public string TenBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TenBenhnhan);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TenBenhnhan, value);
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06002CF8 RID: 11512 RVA: 0x000AC904 File Offset: 0x000AAB04
		// (set) Token: 0x06002CF9 RID: 11513 RVA: 0x000AC921 File Offset: 0x000AAB21
		[XmlAttribute("TtMatinh")]
		[Bindable(true)]
		public string TtMatinh
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TtMatinh);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TtMatinh, value);
			}
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06002CFA RID: 11514 RVA: 0x000AC934 File Offset: 0x000AAB34
		// (set) Token: 0x06002CFB RID: 11515 RVA: 0x000AC951 File Offset: 0x000AAB51
		[Bindable(true)]
		[XmlAttribute("TtMaquan")]
		public string TtMaquan
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TtMaquan);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TtMaquan, value);
			}
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06002CFC RID: 11516 RVA: 0x000AC964 File Offset: 0x000AAB64
		// (set) Token: 0x06002CFD RID: 11517 RVA: 0x000AC981 File Offset: 0x000AAB81
		[Bindable(true)]
		[XmlAttribute("TtMaxa")]
		public string TtMaxa
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TtMaxa);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TtMaxa, value);
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06002CFE RID: 11518 RVA: 0x000AC994 File Offset: 0x000AAB94
		// (set) Token: 0x06002CFF RID: 11519 RVA: 0x000AC9B1 File Offset: 0x000AABB1
		[Bindable(true)]
		[XmlAttribute("TtThonap")]
		public string TtThonap
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TtThonap);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TtThonap, value);
			}
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x000AC9C4 File Offset: 0x000AABC4
		// (set) Token: 0x06002D01 RID: 11521 RVA: 0x000AC9E1 File Offset: 0x000AABE1
		[XmlAttribute("DiachiThuongtru")]
		[Bindable(true)]
		public string DiachiThuongtru
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.DiachiThuongtru);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.DiachiThuongtru, value);
			}
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06002D02 RID: 11522 RVA: 0x000AC9F4 File Offset: 0x000AABF4
		// (set) Token: 0x06002D03 RID: 11523 RVA: 0x000ACA11 File Offset: 0x000AAC11
		[Bindable(true)]
		[XmlAttribute("TamtruMatinh")]
		public string TamtruMatinh
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TamtruMatinh);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TamtruMatinh, value);
			}
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06002D04 RID: 11524 RVA: 0x000ACA24 File Offset: 0x000AAC24
		// (set) Token: 0x06002D05 RID: 11525 RVA: 0x000ACA41 File Offset: 0x000AAC41
		[XmlAttribute("TamtruMaquan")]
		[Bindable(true)]
		public string TamtruMaquan
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TamtruMaquan);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TamtruMaquan, value);
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06002D06 RID: 11526 RVA: 0x000ACA54 File Offset: 0x000AAC54
		// (set) Token: 0x06002D07 RID: 11527 RVA: 0x000ACA71 File Offset: 0x000AAC71
		[Bindable(true)]
		[XmlAttribute("TamtruMaxa")]
		public string TamtruMaxa
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TamtruMaxa);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TamtruMaxa, value);
			}
		}

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06002D08 RID: 11528 RVA: 0x000ACA84 File Offset: 0x000AAC84
		// (set) Token: 0x06002D09 RID: 11529 RVA: 0x000ACAA1 File Offset: 0x000AACA1
		[XmlAttribute("TamtruThonap")]
		[Bindable(true)]
		public string TamtruThonap
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TamtruThonap);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TamtruThonap, value);
			}
		}

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06002D0A RID: 11530 RVA: 0x000ACAB4 File Offset: 0x000AACB4
		// (set) Token: 0x06002D0B RID: 11531 RVA: 0x000ACAD1 File Offset: 0x000AACD1
		[Bindable(true)]
		[XmlAttribute("DiachiTamtru")]
		public string DiachiTamtru
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.DiachiTamtru);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.DiachiTamtru, value);
			}
		}

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06002D0C RID: 11532 RVA: 0x000ACAE4 File Offset: 0x000AACE4
		// (set) Token: 0x06002D0D RID: 11533 RVA: 0x000ACB01 File Offset: 0x000AAD01
		[Bindable(true)]
		[XmlAttribute("NgaySinh")]
		public DateTime? NgaySinh
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDanhsachBenhnhan.Columns.NgaySinh);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NgaySinh, value);
			}
		}

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06002D0E RID: 11534 RVA: 0x000ACB18 File Offset: 0x000AAD18
		// (set) Token: 0x06002D0F RID: 11535 RVA: 0x000ACB35 File Offset: 0x000AAD35
		[XmlAttribute("NamSinh")]
		[Bindable(true)]
		public int? NamSinh
		{
			get
			{
				return base.GetColumnValue<int?>(MethaDanhsachBenhnhan.Columns.NamSinh);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NamSinh, value);
			}
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06002D10 RID: 11536 RVA: 0x000ACB4C File Offset: 0x000AAD4C
		// (set) Token: 0x06002D11 RID: 11537 RVA: 0x000ACB69 File Offset: 0x000AAD69
		[Bindable(true)]
		[XmlAttribute("GioiTinh")]
		public string GioiTinh
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.GioiTinh);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.GioiTinh, value);
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06002D12 RID: 11538 RVA: 0x000ACB7C File Offset: 0x000AAD7C
		// (set) Token: 0x06002D13 RID: 11539 RVA: 0x000ACB99 File Offset: 0x000AAD99
		[Bindable(true)]
		[XmlAttribute("IdGioitinh")]
		public string IdGioitinh
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.IdGioitinh);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.IdGioitinh, value);
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06002D14 RID: 11540 RVA: 0x000ACBAC File Offset: 0x000AADAC
		// (set) Token: 0x06002D15 RID: 11541 RVA: 0x000ACBC9 File Offset: 0x000AADC9
		[XmlAttribute("SoDienthoai")]
		[Bindable(true)]
		public string SoDienthoai
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.SoDienthoai);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.SoDienthoai, value);
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06002D16 RID: 11542 RVA: 0x000ACBDC File Offset: 0x000AADDC
		// (set) Token: 0x06002D17 RID: 11543 RVA: 0x000ACBF9 File Offset: 0x000AADF9
		[Bindable(true)]
		[XmlAttribute("NgheNghiep")]
		public string NgheNghiep
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.NgheNghiep);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NgheNghiep, value);
			}
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06002D18 RID: 11544 RVA: 0x000ACC0C File Offset: 0x000AAE0C
		// (set) Token: 0x06002D19 RID: 11545 RVA: 0x000ACC29 File Offset: 0x000AAE29
		[XmlAttribute("DanToc")]
		[Bindable(true)]
		public string DanToc
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.DanToc);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.DanToc, value);
			}
		}

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06002D1A RID: 11546 RVA: 0x000ACC3C File Offset: 0x000AAE3C
		// (set) Token: 0x06002D1B RID: 11547 RVA: 0x000ACC59 File Offset: 0x000AAE59
		[Bindable(true)]
		[XmlAttribute("TonGiao")]
		public string TonGiao
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TonGiao);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TonGiao, value);
			}
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06002D1C RID: 11548 RVA: 0x000ACC6C File Offset: 0x000AAE6C
		// (set) Token: 0x06002D1D RID: 11549 RVA: 0x000ACC89 File Offset: 0x000AAE89
		[XmlAttribute("Email")]
		[Bindable(true)]
		public string Email
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.Email);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Email, value);
			}
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06002D1E RID: 11550 RVA: 0x000ACC9C File Offset: 0x000AAE9C
		// (set) Token: 0x06002D1F RID: 11551 RVA: 0x000ACCB9 File Offset: 0x000AAEB9
		[XmlAttribute("ImageBenhnhan")]
		[Bindable(true)]
		public byte[] ImageBenhnhan
		{
			get
			{
				return base.GetColumnValue<byte[]>(MethaDanhsachBenhnhan.Columns.ImageBenhnhan);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.ImageBenhnhan, value);
			}
		}

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06002D20 RID: 11552 RVA: 0x000ACCCC File Offset: 0x000AAECC
		// (set) Token: 0x06002D21 RID: 11553 RVA: 0x000ACCE9 File Offset: 0x000AAEE9
		[Bindable(true)]
		[XmlAttribute("TtHonnhan")]
		public string TtHonnhan
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TtHonnhan);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TtHonnhan, value);
			}
		}

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06002D22 RID: 11554 RVA: 0x000ACCFC File Offset: 0x000AAEFC
		// (set) Token: 0x06002D23 RID: 11555 RVA: 0x000ACD19 File Offset: 0x000AAF19
		[XmlAttribute("TtHocvan")]
		[Bindable(true)]
		public string TtHocvan
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TtHocvan);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TtHocvan, value);
			}
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x000ACD2C File Offset: 0x000AAF2C
		// (set) Token: 0x06002D25 RID: 11557 RVA: 0x000ACD49 File Offset: 0x000AAF49
		[Bindable(true)]
		[XmlAttribute("TtTaichinh")]
		public string TtTaichinh
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TtTaichinh);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TtTaichinh, value);
			}
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x06002D26 RID: 11558 RVA: 0x000ACD5C File Offset: 0x000AAF5C
		// (set) Token: 0x06002D27 RID: 11559 RVA: 0x000ACD79 File Offset: 0x000AAF79
		[Bindable(true)]
		[XmlAttribute("TtDieutri")]
		public string TtDieutri
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.TtDieutri);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.TtDieutri, value);
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x000ACD8C File Offset: 0x000AAF8C
		// (set) Token: 0x06002D29 RID: 11561 RVA: 0x000ACDA9 File Offset: 0x000AAFA9
		[Bindable(true)]
		[XmlAttribute("NoiGioithieu")]
		public string NoiGioithieu
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.NoiGioithieu);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NoiGioithieu, value);
			}
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x000ACDBC File Offset: 0x000AAFBC
		// (set) Token: 0x06002D2B RID: 11563 RVA: 0x000ACDD9 File Offset: 0x000AAFD9
		[XmlAttribute("CosoDtri")]
		[Bindable(true)]
		public int? CosoDtri
		{
			get
			{
				return base.GetColumnValue<int?>(MethaDanhsachBenhnhan.Columns.CosoDtri);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.CosoDtri, value);
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x000ACDF0 File Offset: 0x000AAFF0
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x000ACE0D File Offset: 0x000AB00D
		[XmlAttribute("LacosoGiamgiu")]
		[Bindable(true)]
		public byte? LacosoGiamgiu
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaDanhsachBenhnhan.Columns.LacosoGiamgiu);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.LacosoGiamgiu, value);
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06002D2E RID: 11566 RVA: 0x000ACE24 File Offset: 0x000AB024
		// (set) Token: 0x06002D2F RID: 11567 RVA: 0x000ACE41 File Offset: 0x000AB041
		[XmlAttribute("LoaiGiayto")]
		[Bindable(true)]
		public string LoaiGiayto
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.LoaiGiayto);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.LoaiGiayto, value);
			}
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x000ACE54 File Offset: 0x000AB054
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x000ACE71 File Offset: 0x000AB071
		[Bindable(true)]
		[XmlAttribute("SoGiayto")]
		public string SoGiayto
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.SoGiayto);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.SoGiayto, value);
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x000ACE84 File Offset: 0x000AB084
		// (set) Token: 0x06002D33 RID: 11571 RVA: 0x000ACEA1 File Offset: 0x000AB0A1
		[Bindable(true)]
		[XmlAttribute("Ngaycap")]
		public DateTime? Ngaycap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDanhsachBenhnhan.Columns.Ngaycap);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Ngaycap, value);
			}
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06002D34 RID: 11572 RVA: 0x000ACEB8 File Offset: 0x000AB0B8
		// (set) Token: 0x06002D35 RID: 11573 RVA: 0x000ACED5 File Offset: 0x000AB0D5
		[Bindable(true)]
		[XmlAttribute("Noicap")]
		public string Noicap
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.Noicap);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Noicap, value);
			}
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06002D36 RID: 11574 RVA: 0x000ACEE8 File Offset: 0x000AB0E8
		// (set) Token: 0x06002D37 RID: 11575 RVA: 0x000ACF05 File Offset: 0x000AB105
		[Bindable(true)]
		[XmlAttribute("NguoithanHovaten")]
		public string NguoithanHovaten
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.NguoithanHovaten);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NguoithanHovaten, value);
			}
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x000ACF18 File Offset: 0x000AB118
		// (set) Token: 0x06002D39 RID: 11577 RVA: 0x000ACF35 File Offset: 0x000AB135
		[Bindable(true)]
		[XmlAttribute("NguoithanMoiquanhe")]
		public string NguoithanMoiquanhe
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.NguoithanMoiquanhe);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NguoithanMoiquanhe, value);
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06002D3A RID: 11578 RVA: 0x000ACF48 File Offset: 0x000AB148
		// (set) Token: 0x06002D3B RID: 11579 RVA: 0x000ACF65 File Offset: 0x000AB165
		[Bindable(true)]
		[XmlAttribute("NguoithanDiachi")]
		public string NguoithanDiachi
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.NguoithanDiachi);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NguoithanDiachi, value);
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06002D3C RID: 11580 RVA: 0x000ACF78 File Offset: 0x000AB178
		// (set) Token: 0x06002D3D RID: 11581 RVA: 0x000ACF95 File Offset: 0x000AB195
		[XmlAttribute("NguoithanSdt")]
		[Bindable(true)]
		public string NguoithanSdt
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.NguoithanSdt);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NguoithanSdt, value);
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06002D3E RID: 11582 RVA: 0x000ACFA8 File Offset: 0x000AB1A8
		// (set) Token: 0x06002D3F RID: 11583 RVA: 0x000ACFC5 File Offset: 0x000AB1C5
		[XmlAttribute("NgayBatdaudtri")]
		[Bindable(true)]
		public DateTime? NgayBatdaudtri
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDanhsachBenhnhan.Columns.NgayBatdaudtri);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NgayBatdaudtri, value);
			}
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x06002D40 RID: 11584 RVA: 0x000ACFDC File Offset: 0x000AB1DC
		// (set) Token: 0x06002D41 RID: 11585 RVA: 0x000ACFF9 File Offset: 0x000AB1F9
		[Bindable(true)]
		[XmlAttribute("NguoiTiepdon")]
		public string NguoiTiepdon
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.NguoiTiepdon);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NguoiTiepdon, value);
			}
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06002D42 RID: 11586 RVA: 0x000AD00C File Offset: 0x000AB20C
		// (set) Token: 0x06002D43 RID: 11587 RVA: 0x000AD029 File Offset: 0x000AB229
		[XmlAttribute("NgayTiepdon")]
		[Bindable(true)]
		public DateTime? NgayTiepdon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDanhsachBenhnhan.Columns.NgayTiepdon);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.NgayTiepdon, value);
			}
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06002D44 RID: 11588 RVA: 0x000AD040 File Offset: 0x000AB240
		// (set) Token: 0x06002D45 RID: 11589 RVA: 0x000AD05D File Offset: 0x000AB25D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.MotaThem, value);
			}
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06002D46 RID: 11590 RVA: 0x000AD070 File Offset: 0x000AB270
		// (set) Token: 0x06002D47 RID: 11591 RVA: 0x000AD08D File Offset: 0x000AB28D
		[Bindable(true)]
		[XmlAttribute("Nguoitao")]
		public string Nguoitao
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.Nguoitao);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Nguoitao, value);
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06002D48 RID: 11592 RVA: 0x000AD0A0 File Offset: 0x000AB2A0
		// (set) Token: 0x06002D49 RID: 11593 RVA: 0x000AD0BD File Offset: 0x000AB2BD
		[Bindable(true)]
		[XmlAttribute("Ngaytao")]
		public DateTime? Ngaytao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDanhsachBenhnhan.Columns.Ngaytao);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Ngaytao, value);
			}
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06002D4A RID: 11594 RVA: 0x000AD0D4 File Offset: 0x000AB2D4
		// (set) Token: 0x06002D4B RID: 11595 RVA: 0x000AD0F1 File Offset: 0x000AB2F1
		[XmlAttribute("Nguoisua")]
		[Bindable(true)]
		public string Nguoisua
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.Nguoisua);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Nguoisua, value);
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06002D4C RID: 11596 RVA: 0x000AD104 File Offset: 0x000AB304
		// (set) Token: 0x06002D4D RID: 11597 RVA: 0x000AD121 File Offset: 0x000AB321
		[XmlAttribute("Ngaysua")]
		[Bindable(true)]
		public DateTime? Ngaysua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaDanhsachBenhnhan.Columns.Ngaysua);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Ngaysua, value);
			}
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06002D4E RID: 11598 RVA: 0x000AD138 File Offset: 0x000AB338
		// (set) Token: 0x06002D4F RID: 11599 RVA: 0x000AD155 File Offset: 0x000AB355
		[XmlAttribute("Ipmaytao")]
		[Bindable(true)]
		public string Ipmaytao
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.Ipmaytao);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Ipmaytao, value);
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06002D50 RID: 11600 RVA: 0x000AD168 File Offset: 0x000AB368
		// (set) Token: 0x06002D51 RID: 11601 RVA: 0x000AD185 File Offset: 0x000AB385
		[Bindable(true)]
		[XmlAttribute("Ipmaysua")]
		public string Ipmaysua
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.Ipmaysua);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.Ipmaysua, value);
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x000AD198 File Offset: 0x000AB398
		// (set) Token: 0x06002D53 RID: 11603 RVA: 0x000AD1B5 File Offset: 0x000AB3B5
		[XmlAttribute("LastAction")]
		[Bindable(true)]
		public string LastAction
		{
			get
			{
				return base.GetColumnValue<string>(MethaDanhsachBenhnhan.Columns.LastAction);
			}
			set
			{
				base.SetColumnValue(MethaDanhsachBenhnhan.Columns.LastAction, value);
			}
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x000AD1C8 File Offset: 0x000AB3C8
		public static void Insert(string varMaLienket, string varMaBenhnhan, string varTenBenhnhan, string varTtMatinh, string varTtMaquan, string varTtMaxa, string varTtThonap, string varDiachiThuongtru, string varTamtruMatinh, string varTamtruMaquan, string varTamtruMaxa, string varTamtruThonap, string varDiachiTamtru, DateTime? varNgaySinh, int? varNamSinh, string varGioiTinh, string varIdGioitinh, string varSoDienthoai, string varNgheNghiep, string varDanToc, string varTonGiao, string varEmail, byte[] varImageBenhnhan, string varTtHonnhan, string varTtHocvan, string varTtTaichinh, string varTtDieutri, string varNoiGioithieu, int? varCosoDtri, byte? varLacosoGiamgiu, string varLoaiGiayto, string varSoGiayto, DateTime? varNgaycap, string varNoicap, string varNguoithanHovaten, string varNguoithanMoiquanhe, string varNguoithanDiachi, string varNguoithanSdt, DateTime? varNgayBatdaudtri, string varNguoiTiepdon, DateTime? varNgayTiepdon, string varMotaThem, string varNguoitao, DateTime? varNgaytao, string varNguoisua, DateTime? varNgaysua, string varIpmaytao, string varIpmaysua, string varLastAction)
		{
			MethaDanhsachBenhnhan methaDanhsachBenhnhan = new MethaDanhsachBenhnhan();
			methaDanhsachBenhnhan.MaLienket = varMaLienket;
			methaDanhsachBenhnhan.MaBenhnhan = varMaBenhnhan;
			methaDanhsachBenhnhan.TenBenhnhan = varTenBenhnhan;
			methaDanhsachBenhnhan.TtMatinh = varTtMatinh;
			methaDanhsachBenhnhan.TtMaquan = varTtMaquan;
			methaDanhsachBenhnhan.TtMaxa = varTtMaxa;
			methaDanhsachBenhnhan.TtThonap = varTtThonap;
			methaDanhsachBenhnhan.DiachiThuongtru = varDiachiThuongtru;
			methaDanhsachBenhnhan.TamtruMatinh = varTamtruMatinh;
			methaDanhsachBenhnhan.TamtruMaquan = varTamtruMaquan;
			methaDanhsachBenhnhan.TamtruMaxa = varTamtruMaxa;
			methaDanhsachBenhnhan.TamtruThonap = varTamtruThonap;
			methaDanhsachBenhnhan.DiachiTamtru = varDiachiTamtru;
			methaDanhsachBenhnhan.NgaySinh = varNgaySinh;
			methaDanhsachBenhnhan.NamSinh = varNamSinh;
			methaDanhsachBenhnhan.GioiTinh = varGioiTinh;
			methaDanhsachBenhnhan.IdGioitinh = varIdGioitinh;
			methaDanhsachBenhnhan.SoDienthoai = varSoDienthoai;
			methaDanhsachBenhnhan.NgheNghiep = varNgheNghiep;
			methaDanhsachBenhnhan.DanToc = varDanToc;
			methaDanhsachBenhnhan.TonGiao = varTonGiao;
			methaDanhsachBenhnhan.Email = varEmail;
			methaDanhsachBenhnhan.ImageBenhnhan = varImageBenhnhan;
			methaDanhsachBenhnhan.TtHonnhan = varTtHonnhan;
			methaDanhsachBenhnhan.TtHocvan = varTtHocvan;
			methaDanhsachBenhnhan.TtTaichinh = varTtTaichinh;
			methaDanhsachBenhnhan.TtDieutri = varTtDieutri;
			methaDanhsachBenhnhan.NoiGioithieu = varNoiGioithieu;
			methaDanhsachBenhnhan.CosoDtri = varCosoDtri;
			methaDanhsachBenhnhan.LacosoGiamgiu = varLacosoGiamgiu;
			methaDanhsachBenhnhan.LoaiGiayto = varLoaiGiayto;
			methaDanhsachBenhnhan.SoGiayto = varSoGiayto;
			methaDanhsachBenhnhan.Ngaycap = varNgaycap;
			methaDanhsachBenhnhan.Noicap = varNoicap;
			methaDanhsachBenhnhan.NguoithanHovaten = varNguoithanHovaten;
			methaDanhsachBenhnhan.NguoithanMoiquanhe = varNguoithanMoiquanhe;
			methaDanhsachBenhnhan.NguoithanDiachi = varNguoithanDiachi;
			methaDanhsachBenhnhan.NguoithanSdt = varNguoithanSdt;
			methaDanhsachBenhnhan.NgayBatdaudtri = varNgayBatdaudtri;
			methaDanhsachBenhnhan.NguoiTiepdon = varNguoiTiepdon;
			methaDanhsachBenhnhan.NgayTiepdon = varNgayTiepdon;
			methaDanhsachBenhnhan.MotaThem = varMotaThem;
			methaDanhsachBenhnhan.Nguoitao = varNguoitao;
			methaDanhsachBenhnhan.Ngaytao = varNgaytao;
			methaDanhsachBenhnhan.Nguoisua = varNguoisua;
			methaDanhsachBenhnhan.Ngaysua = varNgaysua;
			methaDanhsachBenhnhan.Ipmaytao = varIpmaytao;
			methaDanhsachBenhnhan.Ipmaysua = varIpmaysua;
			methaDanhsachBenhnhan.LastAction = varLastAction;
			if (HttpContext.Current != null)
			{
				methaDanhsachBenhnhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaDanhsachBenhnhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x000AD3D0 File Offset: 0x000AB5D0
		public static void Update(long varIdBenhnhan, string varMaLienket, string varMaBenhnhan, string varTenBenhnhan, string varTtMatinh, string varTtMaquan, string varTtMaxa, string varTtThonap, string varDiachiThuongtru, string varTamtruMatinh, string varTamtruMaquan, string varTamtruMaxa, string varTamtruThonap, string varDiachiTamtru, DateTime? varNgaySinh, int? varNamSinh, string varGioiTinh, string varIdGioitinh, string varSoDienthoai, string varNgheNghiep, string varDanToc, string varTonGiao, string varEmail, byte[] varImageBenhnhan, string varTtHonnhan, string varTtHocvan, string varTtTaichinh, string varTtDieutri, string varNoiGioithieu, int? varCosoDtri, byte? varLacosoGiamgiu, string varLoaiGiayto, string varSoGiayto, DateTime? varNgaycap, string varNoicap, string varNguoithanHovaten, string varNguoithanMoiquanhe, string varNguoithanDiachi, string varNguoithanSdt, DateTime? varNgayBatdaudtri, string varNguoiTiepdon, DateTime? varNgayTiepdon, string varMotaThem, string varNguoitao, DateTime? varNgaytao, string varNguoisua, DateTime? varNgaysua, string varIpmaytao, string varIpmaysua, string varLastAction)
		{
			MethaDanhsachBenhnhan methaDanhsachBenhnhan = new MethaDanhsachBenhnhan();
			methaDanhsachBenhnhan.IdBenhnhan = varIdBenhnhan;
			methaDanhsachBenhnhan.MaLienket = varMaLienket;
			methaDanhsachBenhnhan.MaBenhnhan = varMaBenhnhan;
			methaDanhsachBenhnhan.TenBenhnhan = varTenBenhnhan;
			methaDanhsachBenhnhan.TtMatinh = varTtMatinh;
			methaDanhsachBenhnhan.TtMaquan = varTtMaquan;
			methaDanhsachBenhnhan.TtMaxa = varTtMaxa;
			methaDanhsachBenhnhan.TtThonap = varTtThonap;
			methaDanhsachBenhnhan.DiachiThuongtru = varDiachiThuongtru;
			methaDanhsachBenhnhan.TamtruMatinh = varTamtruMatinh;
			methaDanhsachBenhnhan.TamtruMaquan = varTamtruMaquan;
			methaDanhsachBenhnhan.TamtruMaxa = varTamtruMaxa;
			methaDanhsachBenhnhan.TamtruThonap = varTamtruThonap;
			methaDanhsachBenhnhan.DiachiTamtru = varDiachiTamtru;
			methaDanhsachBenhnhan.NgaySinh = varNgaySinh;
			methaDanhsachBenhnhan.NamSinh = varNamSinh;
			methaDanhsachBenhnhan.GioiTinh = varGioiTinh;
			methaDanhsachBenhnhan.IdGioitinh = varIdGioitinh;
			methaDanhsachBenhnhan.SoDienthoai = varSoDienthoai;
			methaDanhsachBenhnhan.NgheNghiep = varNgheNghiep;
			methaDanhsachBenhnhan.DanToc = varDanToc;
			methaDanhsachBenhnhan.TonGiao = varTonGiao;
			methaDanhsachBenhnhan.Email = varEmail;
			methaDanhsachBenhnhan.ImageBenhnhan = varImageBenhnhan;
			methaDanhsachBenhnhan.TtHonnhan = varTtHonnhan;
			methaDanhsachBenhnhan.TtHocvan = varTtHocvan;
			methaDanhsachBenhnhan.TtTaichinh = varTtTaichinh;
			methaDanhsachBenhnhan.TtDieutri = varTtDieutri;
			methaDanhsachBenhnhan.NoiGioithieu = varNoiGioithieu;
			methaDanhsachBenhnhan.CosoDtri = varCosoDtri;
			methaDanhsachBenhnhan.LacosoGiamgiu = varLacosoGiamgiu;
			methaDanhsachBenhnhan.LoaiGiayto = varLoaiGiayto;
			methaDanhsachBenhnhan.SoGiayto = varSoGiayto;
			methaDanhsachBenhnhan.Ngaycap = varNgaycap;
			methaDanhsachBenhnhan.Noicap = varNoicap;
			methaDanhsachBenhnhan.NguoithanHovaten = varNguoithanHovaten;
			methaDanhsachBenhnhan.NguoithanMoiquanhe = varNguoithanMoiquanhe;
			methaDanhsachBenhnhan.NguoithanDiachi = varNguoithanDiachi;
			methaDanhsachBenhnhan.NguoithanSdt = varNguoithanSdt;
			methaDanhsachBenhnhan.NgayBatdaudtri = varNgayBatdaudtri;
			methaDanhsachBenhnhan.NguoiTiepdon = varNguoiTiepdon;
			methaDanhsachBenhnhan.NgayTiepdon = varNgayTiepdon;
			methaDanhsachBenhnhan.MotaThem = varMotaThem;
			methaDanhsachBenhnhan.Nguoitao = varNguoitao;
			methaDanhsachBenhnhan.Ngaytao = varNgaytao;
			methaDanhsachBenhnhan.Nguoisua = varNguoisua;
			methaDanhsachBenhnhan.Ngaysua = varNgaysua;
			methaDanhsachBenhnhan.Ipmaytao = varIpmaytao;
			methaDanhsachBenhnhan.Ipmaysua = varIpmaysua;
			methaDanhsachBenhnhan.LastAction = varLastAction;
			methaDanhsachBenhnhan.IsNew = false;
			if (HttpContext.Current != null)
			{
				methaDanhsachBenhnhan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaDanhsachBenhnhan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x000AD5EC File Offset: 0x000AB7EC
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[0];
			}
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x000AD610 File Offset: 0x000AB810
		public static TableSchema.TableColumn MaLienketColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[1];
			}
		}

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06002D58 RID: 11608 RVA: 0x000AD634 File Offset: 0x000AB834
		public static TableSchema.TableColumn MaBenhnhanColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[2];
			}
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06002D59 RID: 11609 RVA: 0x000AD658 File Offset: 0x000AB858
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[3];
			}
		}

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06002D5A RID: 11610 RVA: 0x000AD67C File Offset: 0x000AB87C
		public static TableSchema.TableColumn TtMatinhColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[4];
			}
		}

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x000AD6A0 File Offset: 0x000AB8A0
		public static TableSchema.TableColumn TtMaquanColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[5];
			}
		}

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06002D5C RID: 11612 RVA: 0x000AD6C4 File Offset: 0x000AB8C4
		public static TableSchema.TableColumn TtMaxaColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[6];
			}
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06002D5D RID: 11613 RVA: 0x000AD6E8 File Offset: 0x000AB8E8
		public static TableSchema.TableColumn TtThonapColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[7];
			}
		}

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06002D5E RID: 11614 RVA: 0x000AD70C File Offset: 0x000AB90C
		public static TableSchema.TableColumn DiachiThuongtruColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[8];
			}
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x000AD730 File Offset: 0x000AB930
		public static TableSchema.TableColumn TamtruMatinhColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[9];
			}
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x000AD754 File Offset: 0x000AB954
		public static TableSchema.TableColumn TamtruMaquanColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[10];
			}
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06002D61 RID: 11617 RVA: 0x000AD778 File Offset: 0x000AB978
		public static TableSchema.TableColumn TamtruMaxaColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[11];
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x000AD79C File Offset: 0x000AB99C
		public static TableSchema.TableColumn TamtruThonapColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[12];
			}
		}

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06002D63 RID: 11619 RVA: 0x000AD7C0 File Offset: 0x000AB9C0
		public static TableSchema.TableColumn DiachiTamtruColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[13];
			}
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x000AD7E4 File Offset: 0x000AB9E4
		public static TableSchema.TableColumn NgaySinhColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[14];
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06002D65 RID: 11621 RVA: 0x000AD808 File Offset: 0x000ABA08
		public static TableSchema.TableColumn NamSinhColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[15];
			}
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x000AD82C File Offset: 0x000ABA2C
		public static TableSchema.TableColumn GioiTinhColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[16];
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x000AD850 File Offset: 0x000ABA50
		public static TableSchema.TableColumn IdGioitinhColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[17];
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x000AD874 File Offset: 0x000ABA74
		public static TableSchema.TableColumn SoDienthoaiColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[18];
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x000AD898 File Offset: 0x000ABA98
		public static TableSchema.TableColumn NgheNghiepColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[19];
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x000AD8BC File Offset: 0x000ABABC
		public static TableSchema.TableColumn DanTocColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[20];
			}
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x000AD8E0 File Offset: 0x000ABAE0
		public static TableSchema.TableColumn TonGiaoColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[21];
			}
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x000AD904 File Offset: 0x000ABB04
		public static TableSchema.TableColumn EmailColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[22];
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06002D6D RID: 11629 RVA: 0x000AD928 File Offset: 0x000ABB28
		public static TableSchema.TableColumn ImageBenhnhanColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[23];
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x000AD94C File Offset: 0x000ABB4C
		public static TableSchema.TableColumn TtHonnhanColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[24];
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x000AD970 File Offset: 0x000ABB70
		public static TableSchema.TableColumn TtHocvanColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[25];
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x000AD994 File Offset: 0x000ABB94
		public static TableSchema.TableColumn TtTaichinhColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[26];
			}
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x000AD9B8 File Offset: 0x000ABBB8
		public static TableSchema.TableColumn TtDieutriColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[27];
			}
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06002D72 RID: 11634 RVA: 0x000AD9DC File Offset: 0x000ABBDC
		public static TableSchema.TableColumn NoiGioithieuColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[28];
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x000ADA00 File Offset: 0x000ABC00
		public static TableSchema.TableColumn CosoDtriColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[29];
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06002D74 RID: 11636 RVA: 0x000ADA24 File Offset: 0x000ABC24
		public static TableSchema.TableColumn LacosoGiamgiuColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[30];
			}
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x000ADA48 File Offset: 0x000ABC48
		public static TableSchema.TableColumn LoaiGiaytoColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[31];
			}
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06002D76 RID: 11638 RVA: 0x000ADA6C File Offset: 0x000ABC6C
		public static TableSchema.TableColumn SoGiaytoColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[32];
			}
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x000ADA90 File Offset: 0x000ABC90
		public static TableSchema.TableColumn NgaycapColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[33];
			}
		}

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x06002D78 RID: 11640 RVA: 0x000ADAB4 File Offset: 0x000ABCB4
		public static TableSchema.TableColumn NoicapColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[34];
			}
		}

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x000ADAD8 File Offset: 0x000ABCD8
		public static TableSchema.TableColumn NguoithanHovatenColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[35];
			}
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06002D7A RID: 11642 RVA: 0x000ADAFC File Offset: 0x000ABCFC
		public static TableSchema.TableColumn NguoithanMoiquanheColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[36];
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x06002D7B RID: 11643 RVA: 0x000ADB20 File Offset: 0x000ABD20
		public static TableSchema.TableColumn NguoithanDiachiColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[37];
			}
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x06002D7C RID: 11644 RVA: 0x000ADB44 File Offset: 0x000ABD44
		public static TableSchema.TableColumn NguoithanSdtColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[38];
			}
		}

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x06002D7D RID: 11645 RVA: 0x000ADB68 File Offset: 0x000ABD68
		public static TableSchema.TableColumn NgayBatdaudtriColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[39];
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x000ADB8C File Offset: 0x000ABD8C
		public static TableSchema.TableColumn NguoiTiepdonColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[40];
			}
		}

		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06002D7F RID: 11647 RVA: 0x000ADBB0 File Offset: 0x000ABDB0
		public static TableSchema.TableColumn NgayTiepdonColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[41];
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06002D80 RID: 11648 RVA: 0x000ADBD4 File Offset: 0x000ABDD4
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[42];
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06002D81 RID: 11649 RVA: 0x000ADBF8 File Offset: 0x000ABDF8
		public static TableSchema.TableColumn NguoitaoColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[43];
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06002D82 RID: 11650 RVA: 0x000ADC1C File Offset: 0x000ABE1C
		public static TableSchema.TableColumn NgaytaoColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[44];
			}
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x000ADC40 File Offset: 0x000ABE40
		public static TableSchema.TableColumn NguoisuaColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[45];
			}
		}

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x000ADC64 File Offset: 0x000ABE64
		public static TableSchema.TableColumn NgaysuaColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[46];
			}
		}

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x06002D85 RID: 11653 RVA: 0x000ADC88 File Offset: 0x000ABE88
		public static TableSchema.TableColumn IpmaytaoColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[47];
			}
		}

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06002D86 RID: 11654 RVA: 0x000ADCAC File Offset: 0x000ABEAC
		public static TableSchema.TableColumn IpmaysuaColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[48];
			}
		}

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x06002D87 RID: 11655 RVA: 0x000ADCD0 File Offset: 0x000ABED0
		public static TableSchema.TableColumn LastActionColumn
		{
			get
			{
				return MethaDanhsachBenhnhan.Schema.Columns[49];
			}
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000ADCF4 File Offset: 0x000ABEF4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x000ADD0C File Offset: 0x000ABF0C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x000ADD24 File Offset: 0x000ABF24
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x000ADD2C File Offset: 0x000ABF2C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x000ADD35 File Offset: 0x000ABF35
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x000ADD3E File Offset: 0x000ABF3E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000ADD48 File Offset: 0x000ABF48
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000ADD60 File Offset: 0x000ABF60
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x000ADD78 File Offset: 0x000ABF78
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x000ADD90 File Offset: 0x000ABF90
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000ADDA8 File Offset: 0x000ABFA8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000ADDC0 File Offset: 0x000ABFC0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000ADDD7 File Offset: 0x000ABFD7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000ADDDF File Offset: 0x000ABFDF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x000ADDE7 File Offset: 0x000ABFE7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x000ADDF0 File Offset: 0x000ABFF0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000ADE08 File Offset: 0x000AC008
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x000ADE20 File Offset: 0x000AC020
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x000ADE38 File Offset: 0x000AC038
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x000ADE4F File Offset: 0x000AC04F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x000ADE5C File Offset: 0x000AC05C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x000ADE74 File Offset: 0x000AC074
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x000ADE8C File Offset: 0x000AC08C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x000ADEA4 File Offset: 0x000AC0A4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x000ADEBC File Offset: 0x000AC0BC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000ADED4 File Offset: 0x000AC0D4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x000ADEE0 File Offset: 0x000AC0E0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x000ADEF7 File Offset: 0x000AC0F7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x000ADF00 File Offset: 0x000AC100
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x000ADF0C File Offset: 0x000AC10C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x000ADF23 File Offset: 0x000AC123
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000ADF2B File Offset: 0x000AC12B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000ADF33 File Offset: 0x000AC133
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000ADF3C File Offset: 0x000AC13C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000ADF53 File Offset: 0x000AC153
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x000ADF5C File Offset: 0x000AC15C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x000ADF73 File Offset: 0x000AC173
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x000ADF7C File Offset: 0x000AC17C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x000ADF94 File Offset: 0x000AC194
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x000ADFAC File Offset: 0x000AC1AC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000150 RID: 336
		public struct Columns
		{
			// Token: 0x04000989 RID: 2441
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400098A RID: 2442
			public static string MaLienket = "ma_lienket";

			// Token: 0x0400098B RID: 2443
			public static string MaBenhnhan = "ma_benhnhan";

			// Token: 0x0400098C RID: 2444
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x0400098D RID: 2445
			public static string TtMatinh = "tt_matinh";

			// Token: 0x0400098E RID: 2446
			public static string TtMaquan = "tt_maquan";

			// Token: 0x0400098F RID: 2447
			public static string TtMaxa = "tt_maxa";

			// Token: 0x04000990 RID: 2448
			public static string TtThonap = "tt_thonap";

			// Token: 0x04000991 RID: 2449
			public static string DiachiThuongtru = "diachi_thuongtru";

			// Token: 0x04000992 RID: 2450
			public static string TamtruMatinh = "tamtru_matinh";

			// Token: 0x04000993 RID: 2451
			public static string TamtruMaquan = "tamtru_maquan";

			// Token: 0x04000994 RID: 2452
			public static string TamtruMaxa = "tamtru_maxa";

			// Token: 0x04000995 RID: 2453
			public static string TamtruThonap = "tamtru_thonap";

			// Token: 0x04000996 RID: 2454
			public static string DiachiTamtru = "diachi_tamtru";

			// Token: 0x04000997 RID: 2455
			public static string NgaySinh = "ngay_sinh";

			// Token: 0x04000998 RID: 2456
			public static string NamSinh = "nam_sinh";

			// Token: 0x04000999 RID: 2457
			public static string GioiTinh = "gioi_tinh";

			// Token: 0x0400099A RID: 2458
			public static string IdGioitinh = "id_gioitinh";

			// Token: 0x0400099B RID: 2459
			public static string SoDienthoai = "so_dienthoai";

			// Token: 0x0400099C RID: 2460
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x0400099D RID: 2461
			public static string DanToc = "dan_toc";

			// Token: 0x0400099E RID: 2462
			public static string TonGiao = "ton_giao";

			// Token: 0x0400099F RID: 2463
			public static string Email = "email";

			// Token: 0x040009A0 RID: 2464
			public static string ImageBenhnhan = "image_benhnhan";

			// Token: 0x040009A1 RID: 2465
			public static string TtHonnhan = "tt_honnhan";

			// Token: 0x040009A2 RID: 2466
			public static string TtHocvan = "tt_hocvan";

			// Token: 0x040009A3 RID: 2467
			public static string TtTaichinh = "tt_taichinh";

			// Token: 0x040009A4 RID: 2468
			public static string TtDieutri = "tt_dieutri";

			// Token: 0x040009A5 RID: 2469
			public static string NoiGioithieu = "noi_gioithieu";

			// Token: 0x040009A6 RID: 2470
			public static string CosoDtri = "coso_dtri";

			// Token: 0x040009A7 RID: 2471
			public static string LacosoGiamgiu = "lacoso_giamgiu";

			// Token: 0x040009A8 RID: 2472
			public static string LoaiGiayto = "loai_giayto";

			// Token: 0x040009A9 RID: 2473
			public static string SoGiayto = "so_giayto";

			// Token: 0x040009AA RID: 2474
			public static string Ngaycap = "ngaycap";

			// Token: 0x040009AB RID: 2475
			public static string Noicap = "noicap";

			// Token: 0x040009AC RID: 2476
			public static string NguoithanHovaten = "nguoithan_hovaten";

			// Token: 0x040009AD RID: 2477
			public static string NguoithanMoiquanhe = "nguoithan_moiquanhe";

			// Token: 0x040009AE RID: 2478
			public static string NguoithanDiachi = "nguoithan_diachi";

			// Token: 0x040009AF RID: 2479
			public static string NguoithanSdt = "nguoithan_sdt";

			// Token: 0x040009B0 RID: 2480
			public static string NgayBatdaudtri = "ngay_batdaudtri";

			// Token: 0x040009B1 RID: 2481
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x040009B2 RID: 2482
			public static string NgayTiepdon = "ngay_tiepdon";

			// Token: 0x040009B3 RID: 2483
			public static string MotaThem = "mota_them";

			// Token: 0x040009B4 RID: 2484
			public static string Nguoitao = "nguoitao";

			// Token: 0x040009B5 RID: 2485
			public static string Ngaytao = "ngaytao";

			// Token: 0x040009B6 RID: 2486
			public static string Nguoisua = "nguoisua";

			// Token: 0x040009B7 RID: 2487
			public static string Ngaysua = "ngaysua";

			// Token: 0x040009B8 RID: 2488
			public static string Ipmaytao = "ipmaytao";

			// Token: 0x040009B9 RID: 2489
			public static string Ipmaysua = "ipmaysua";

			// Token: 0x040009BA RID: 2490
			public static string LastAction = "last_action";
		}
	}
}
