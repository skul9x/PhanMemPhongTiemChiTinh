using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000AB RID: 171
	[Serializable]
	public class KcbBaThaovong : ActiveRecord<KcbBaThaovong>, IActiveRecord, IRecordBase
	{
		// Token: 0x060012A7 RID: 4775 RVA: 0x0004166C File Offset: 0x0003F86C
		public KcbBaThaovong()
		{
			KcbBaThaovong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0004168B File Offset: 0x0003F88B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x00041698 File Offset: 0x0003F898
		public KcbBaThaovong(bool useDatabaseDefaults)
		{
			KcbBaThaovong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x000416CA File Offset: 0x0003F8CA
		public KcbBaThaovong(object keyID)
		{
			KcbBaThaovong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x000416EA File Offset: 0x0003F8EA
		public KcbBaThaovong(string columnName, object columnValue)
		{
			KcbBaThaovong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0004170B File Offset: 0x0003F90B
		protected static void SetSQLProps()
		{
			KcbBaThaovong.GetTableSchema();
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00041714 File Offset: 0x0003F914
		public static Query CreateQuery()
		{
			return new Query(KcbBaThaovong.Schema);
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x00041730 File Offset: 0x0003F930
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbBaThaovong>.BaseSchema == null)
				{
					KcbBaThaovong.SetSQLProps();
				}
				return RecordBase<KcbBaThaovong>.BaseSchema;
			}
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0004175C File Offset: 0x0003F95C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbBaThaovong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_ba_thaovong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn3.ColumnName = "ma_luotkham";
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
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "so_benh_an";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 20;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "loai_benh_an";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 20;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "id_bacsykham";
				tableColumn7.DataType = DbType.Int32;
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
				tableColumn8.ColumnName = "ngay_thuchien";
				tableColumn8.DataType = DbType.DateTime;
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
				tableColumn9.ColumnName = "ngay_tao";
				tableColumn9.DataType = DbType.DateTime;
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
				tableColumn10.ColumnName = "nguoi_tao";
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
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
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
				tableColumn12.ColumnName = "nguoi_sua";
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
				tableColumn13.ColumnName = "ip_mactao";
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
				tableColumn14.ColumnName = "ip_macsua";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_kham";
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
				tableColumn16.ColumnName = "van_hoa";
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
				tableColumn17.ColumnName = "nghe_nghiep";
				tableColumn17.DataType = DbType.String;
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
				tableColumn18.ColumnName = "dien_thoai";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 20;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "dia_chi";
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
				tableColumn20.ColumnName = "ngay_vao";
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
				tableColumn21.ColumnName = "ngay_ra";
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
				tableColumn22.ColumnName = "chandoan_vao";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 255;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "chandoan_ra";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 255;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "chong_hovaten";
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
				tableColumn25.ColumnName = "chong_diachi";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 255;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "chong_vanhoa";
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
				tableColumn27.ColumnName = "chong_nghenghiep";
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
				tableColumn28.ColumnName = "ts_phukhoa";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 255;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ts_sankhoa";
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
				tableColumn30.ColumnName = "ts_solande";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 20;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				TableSchema.TableColumn tableColumn31 = new TableSchema.TableColumn(table);
				tableColumn31.ColumnName = "ts_soconsong";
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
				tableColumn32.ColumnName = "ts_tuoiconbenhat";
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
				tableColumn33.ColumnName = "ts_landetruoc";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 255;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ts_solansaythai";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 20;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "ts_ngaynaohuthoacde";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 20;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ts_noikhoa";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 255;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "tk_toanthan";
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
				tableColumn38.ColumnName = "tk_cangnang";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 20;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "tk_mach";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 20;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "tk_nhietdo";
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
				tableColumn41.ColumnName = "tk_huyetap";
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
				tableColumn42.ColumnName = "tk_tim";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 255;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "tk_phoi";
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
				tableColumn44.ColumnName = "tk_khamphusan";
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
				tableColumn45.ColumnName = "tt_thuoctruocpt";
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
				tableColumn46.ColumnName = "tt_dienbien";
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
				tableColumn47.ColumnName = "tt_thuoccapsautt";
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
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "tt_nhanxettoantrang";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 255;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "solan_in";
				tableColumn49.DataType = DbType.Int32;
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
				tableColumn50.ColumnName = "nguoi_in";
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
				tableColumn51.ColumnName = "ngay_in";
				tableColumn51.DataType = DbType.DateTime;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				RecordBase<KcbBaThaovong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_ba_thaovong", table);
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060012B0 RID: 4784 RVA: 0x000430DC File Offset: 0x000412DC
		// (set) Token: 0x060012B1 RID: 4785 RVA: 0x000430F9 File Offset: 0x000412F9
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbBaThaovong.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.Id, value);
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x00043110 File Offset: 0x00041310
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x0004312D File Offset: 0x0004132D
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbBaThaovong.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00043144 File Offset: 0x00041344
		// (set) Token: 0x060012B5 RID: 4789 RVA: 0x00043161 File Offset: 0x00041361
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x00043174 File Offset: 0x00041374
		// (set) Token: 0x060012B7 RID: 4791 RVA: 0x00043191 File Offset: 0x00041391
		[XmlAttribute("TenBenhnhan")]
		[Bindable(true)]
		public string TenBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TenBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TenBenhnhan, value);
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x000431A4 File Offset: 0x000413A4
		// (set) Token: 0x060012B9 RID: 4793 RVA: 0x000431C1 File Offset: 0x000413C1
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
		public string SoBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.SoBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.SoBenhAn, value);
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x000431D4 File Offset: 0x000413D4
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x000431F1 File Offset: 0x000413F1
		[Bindable(true)]
		[XmlAttribute("LoaiBenhAn")]
		public string LoaiBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.LoaiBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.LoaiBenhAn, value);
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x00043204 File Offset: 0x00041404
		// (set) Token: 0x060012BD RID: 4797 RVA: 0x00043221 File Offset: 0x00041421
		[Bindable(true)]
		[XmlAttribute("IdBacsykham")]
		public int? IdBacsykham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBaThaovong.Columns.IdBacsykham);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.IdBacsykham, value);
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x00043238 File Offset: 0x00041438
		// (set) Token: 0x060012BF RID: 4799 RVA: 0x00043255 File Offset: 0x00041455
		[XmlAttribute("NgayThuchien")]
		[Bindable(true)]
		public DateTime? NgayThuchien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaovong.Columns.NgayThuchien);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NgayThuchien, value);
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x0004326C File Offset: 0x0004146C
		// (set) Token: 0x060012C1 RID: 4801 RVA: 0x00043289 File Offset: 0x00041489
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaovong.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x000432A0 File Offset: 0x000414A0
		// (set) Token: 0x060012C3 RID: 4803 RVA: 0x000432BD File Offset: 0x000414BD
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060012C4 RID: 4804 RVA: 0x000432D0 File Offset: 0x000414D0
		// (set) Token: 0x060012C5 RID: 4805 RVA: 0x000432ED File Offset: 0x000414ED
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaovong.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x00043304 File Offset: 0x00041504
		// (set) Token: 0x060012C7 RID: 4807 RVA: 0x00043321 File Offset: 0x00041521
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x00043334 File Offset: 0x00041534
		// (set) Token: 0x060012C9 RID: 4809 RVA: 0x00043351 File Offset: 0x00041551
		[Bindable(true)]
		[XmlAttribute("IpMactao")]
		public string IpMactao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.IpMactao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.IpMactao, value);
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x00043364 File Offset: 0x00041564
		// (set) Token: 0x060012CB RID: 4811 RVA: 0x00043381 File Offset: 0x00041581
		[XmlAttribute("IpMacsua")]
		[Bindable(true)]
		public string IpMacsua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.IpMacsua);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.IpMacsua, value);
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x00043394 File Offset: 0x00041594
		// (set) Token: 0x060012CD RID: 4813 RVA: 0x000433B1 File Offset: 0x000415B1
		[XmlAttribute("NgayKham")]
		[Bindable(true)]
		public DateTime? NgayKham
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaovong.Columns.NgayKham);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NgayKham, value);
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x000433C8 File Offset: 0x000415C8
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x000433E5 File Offset: 0x000415E5
		[Bindable(true)]
		[XmlAttribute("VanHoa")]
		public string VanHoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.VanHoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.VanHoa, value);
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x000433F8 File Offset: 0x000415F8
		// (set) Token: 0x060012D1 RID: 4817 RVA: 0x00043415 File Offset: 0x00041615
		[XmlAttribute("NgheNghiep")]
		[Bindable(true)]
		public string NgheNghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.NgheNghiep);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NgheNghiep, value);
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x00043428 File Offset: 0x00041628
		// (set) Token: 0x060012D3 RID: 4819 RVA: 0x00043445 File Offset: 0x00041645
		[Bindable(true)]
		[XmlAttribute("DienThoai")]
		public string DienThoai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.DienThoai);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.DienThoai, value);
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x00043458 File Offset: 0x00041658
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x00043475 File Offset: 0x00041675
		[XmlAttribute("DiaChi")]
		[Bindable(true)]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.DiaChi, value);
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x00043488 File Offset: 0x00041688
		// (set) Token: 0x060012D7 RID: 4823 RVA: 0x000434A5 File Offset: 0x000416A5
		[XmlAttribute("NgayVao")]
		[Bindable(true)]
		public DateTime? NgayVao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaovong.Columns.NgayVao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NgayVao, value);
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x000434BC File Offset: 0x000416BC
		// (set) Token: 0x060012D9 RID: 4825 RVA: 0x000434D9 File Offset: 0x000416D9
		[Bindable(true)]
		[XmlAttribute("NgayRa")]
		public DateTime? NgayRa
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaovong.Columns.NgayRa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NgayRa, value);
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x000434F0 File Offset: 0x000416F0
		// (set) Token: 0x060012DB RID: 4827 RVA: 0x0004350D File Offset: 0x0004170D
		[XmlAttribute("ChandoanVao")]
		[Bindable(true)]
		public string ChandoanVao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.ChandoanVao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.ChandoanVao, value);
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x00043520 File Offset: 0x00041720
		// (set) Token: 0x060012DD RID: 4829 RVA: 0x0004353D File Offset: 0x0004173D
		[XmlAttribute("ChandoanRa")]
		[Bindable(true)]
		public string ChandoanRa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.ChandoanRa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.ChandoanRa, value);
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x00043550 File Offset: 0x00041750
		// (set) Token: 0x060012DF RID: 4831 RVA: 0x0004356D File Offset: 0x0004176D
		[Bindable(true)]
		[XmlAttribute("ChongHovaten")]
		public string ChongHovaten
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.ChongHovaten);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.ChongHovaten, value);
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x00043580 File Offset: 0x00041780
		// (set) Token: 0x060012E1 RID: 4833 RVA: 0x0004359D File Offset: 0x0004179D
		[Bindable(true)]
		[XmlAttribute("ChongDiachi")]
		public string ChongDiachi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.ChongDiachi);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.ChongDiachi, value);
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x000435B0 File Offset: 0x000417B0
		// (set) Token: 0x060012E3 RID: 4835 RVA: 0x000435CD File Offset: 0x000417CD
		[Bindable(true)]
		[XmlAttribute("ChongVanhoa")]
		public string ChongVanhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.ChongVanhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.ChongVanhoa, value);
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x000435E0 File Offset: 0x000417E0
		// (set) Token: 0x060012E5 RID: 4837 RVA: 0x000435FD File Offset: 0x000417FD
		[XmlAttribute("ChongNghenghiep")]
		[Bindable(true)]
		public string ChongNghenghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.ChongNghenghiep);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.ChongNghenghiep, value);
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x00043610 File Offset: 0x00041810
		// (set) Token: 0x060012E7 RID: 4839 RVA: 0x0004362D File Offset: 0x0004182D
		[XmlAttribute("TsPhukhoa")]
		[Bindable(true)]
		public string TsPhukhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsPhukhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsPhukhoa, value);
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x00043640 File Offset: 0x00041840
		// (set) Token: 0x060012E9 RID: 4841 RVA: 0x0004365D File Offset: 0x0004185D
		[Bindable(true)]
		[XmlAttribute("TsSankhoa")]
		public string TsSankhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsSankhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsSankhoa, value);
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x00043670 File Offset: 0x00041870
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x0004368D File Offset: 0x0004188D
		[Bindable(true)]
		[XmlAttribute("TsSolande")]
		public string TsSolande
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsSolande);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsSolande, value);
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x000436A0 File Offset: 0x000418A0
		// (set) Token: 0x060012ED RID: 4845 RVA: 0x000436BD File Offset: 0x000418BD
		[Bindable(true)]
		[XmlAttribute("TsSoconsong")]
		public string TsSoconsong
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsSoconsong);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsSoconsong, value);
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x000436D0 File Offset: 0x000418D0
		// (set) Token: 0x060012EF RID: 4847 RVA: 0x000436ED File Offset: 0x000418ED
		[XmlAttribute("TsTuoiconbenhat")]
		[Bindable(true)]
		public string TsTuoiconbenhat
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsTuoiconbenhat);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsTuoiconbenhat, value);
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x00043700 File Offset: 0x00041900
		// (set) Token: 0x060012F1 RID: 4849 RVA: 0x0004371D File Offset: 0x0004191D
		[XmlAttribute("TsLandetruoc")]
		[Bindable(true)]
		public string TsLandetruoc
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsLandetruoc);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsLandetruoc, value);
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x00043730 File Offset: 0x00041930
		// (set) Token: 0x060012F3 RID: 4851 RVA: 0x0004374D File Offset: 0x0004194D
		[Bindable(true)]
		[XmlAttribute("TsSolansaythai")]
		public string TsSolansaythai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsSolansaythai);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsSolansaythai, value);
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060012F4 RID: 4852 RVA: 0x00043760 File Offset: 0x00041960
		// (set) Token: 0x060012F5 RID: 4853 RVA: 0x0004377D File Offset: 0x0004197D
		[XmlAttribute("TsNgaynaohuthoacde")]
		[Bindable(true)]
		public string TsNgaynaohuthoacde
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsNgaynaohuthoacde);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsNgaynaohuthoacde, value);
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060012F6 RID: 4854 RVA: 0x00043790 File Offset: 0x00041990
		// (set) Token: 0x060012F7 RID: 4855 RVA: 0x000437AD File Offset: 0x000419AD
		[XmlAttribute("TsNoikhoa")]
		[Bindable(true)]
		public string TsNoikhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TsNoikhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TsNoikhoa, value);
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060012F8 RID: 4856 RVA: 0x000437C0 File Offset: 0x000419C0
		// (set) Token: 0x060012F9 RID: 4857 RVA: 0x000437DD File Offset: 0x000419DD
		[XmlAttribute("TkToanthan")]
		[Bindable(true)]
		public string TkToanthan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TkToanthan);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TkToanthan, value);
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060012FA RID: 4858 RVA: 0x000437F0 File Offset: 0x000419F0
		// (set) Token: 0x060012FB RID: 4859 RVA: 0x0004380D File Offset: 0x00041A0D
		[Bindable(true)]
		[XmlAttribute("TkCangnang")]
		public string TkCangnang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TkCangnang);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TkCangnang, value);
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x00043820 File Offset: 0x00041A20
		// (set) Token: 0x060012FD RID: 4861 RVA: 0x0004383D File Offset: 0x00041A3D
		[Bindable(true)]
		[XmlAttribute("TkMach")]
		public string TkMach
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TkMach);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TkMach, value);
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x00043850 File Offset: 0x00041A50
		// (set) Token: 0x060012FF RID: 4863 RVA: 0x0004386D File Offset: 0x00041A6D
		[Bindable(true)]
		[XmlAttribute("TkNhietdo")]
		public string TkNhietdo
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TkNhietdo);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TkNhietdo, value);
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001300 RID: 4864 RVA: 0x00043880 File Offset: 0x00041A80
		// (set) Token: 0x06001301 RID: 4865 RVA: 0x0004389D File Offset: 0x00041A9D
		[XmlAttribute("TkHuyetap")]
		[Bindable(true)]
		public string TkHuyetap
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TkHuyetap);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TkHuyetap, value);
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x000438B0 File Offset: 0x00041AB0
		// (set) Token: 0x06001303 RID: 4867 RVA: 0x000438CD File Offset: 0x00041ACD
		[Bindable(true)]
		[XmlAttribute("TkTim")]
		public string TkTim
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TkTim);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TkTim, value);
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x000438E0 File Offset: 0x00041AE0
		// (set) Token: 0x06001305 RID: 4869 RVA: 0x000438FD File Offset: 0x00041AFD
		[Bindable(true)]
		[XmlAttribute("TkPhoi")]
		public string TkPhoi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TkPhoi);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TkPhoi, value);
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x00043910 File Offset: 0x00041B10
		// (set) Token: 0x06001307 RID: 4871 RVA: 0x0004392D File Offset: 0x00041B2D
		[XmlAttribute("TkKhamphusan")]
		[Bindable(true)]
		public string TkKhamphusan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TkKhamphusan);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TkKhamphusan, value);
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x00043940 File Offset: 0x00041B40
		// (set) Token: 0x06001309 RID: 4873 RVA: 0x0004395D File Offset: 0x00041B5D
		[Bindable(true)]
		[XmlAttribute("TtThuoctruocpt")]
		public string TtThuoctruocpt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TtThuoctruocpt);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TtThuoctruocpt, value);
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x00043970 File Offset: 0x00041B70
		// (set) Token: 0x0600130B RID: 4875 RVA: 0x0004398D File Offset: 0x00041B8D
		[Bindable(true)]
		[XmlAttribute("TtDienbien")]
		public string TtDienbien
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TtDienbien);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TtDienbien, value);
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x000439A0 File Offset: 0x00041BA0
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x000439BD File Offset: 0x00041BBD
		[XmlAttribute("TtThuoccapsautt")]
		[Bindable(true)]
		public string TtThuoccapsautt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TtThuoccapsautt);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TtThuoccapsautt, value);
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x000439D0 File Offset: 0x00041BD0
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x000439ED File Offset: 0x00041BED
		[Bindable(true)]
		[XmlAttribute("TtNhanxettoantrang")]
		public string TtNhanxettoantrang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.TtNhanxettoantrang);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.TtNhanxettoantrang, value);
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x00043A00 File Offset: 0x00041C00
		// (set) Token: 0x06001311 RID: 4881 RVA: 0x00043A1D File Offset: 0x00041C1D
		[Bindable(true)]
		[XmlAttribute("SolanIn")]
		public int? SolanIn
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBaThaovong.Columns.SolanIn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.SolanIn, value);
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x00043A34 File Offset: 0x00041C34
		// (set) Token: 0x06001313 RID: 4883 RVA: 0x00043A51 File Offset: 0x00041C51
		[Bindable(true)]
		[XmlAttribute("NguoiIn")]
		public string NguoiIn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaovong.Columns.NguoiIn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NguoiIn, value);
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x00043A64 File Offset: 0x00041C64
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x00043A81 File Offset: 0x00041C81
		[Bindable(true)]
		[XmlAttribute("NgayIn")]
		public DateTime? NgayIn
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaovong.Columns.NgayIn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaovong.Columns.NgayIn, value);
			}
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00043A98 File Offset: 0x00041C98
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, string varSoBenhAn, string varLoaiBenhAn, int? varIdBacsykham, DateTime? varNgayThuchien, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMactao, string varIpMacsua, DateTime? varNgayKham, string varVanHoa, string varNgheNghiep, string varDienThoai, string varDiaChi, DateTime? varNgayVao, DateTime? varNgayRa, string varChandoanVao, string varChandoanRa, string varChongHovaten, string varChongDiachi, string varChongVanhoa, string varChongNghenghiep, string varTsPhukhoa, string varTsSankhoa, string varTsSolande, string varTsSoconsong, string varTsTuoiconbenhat, string varTsLandetruoc, string varTsSolansaythai, string varTsNgaynaohuthoacde, string varTsNoikhoa, string varTkToanthan, string varTkCangnang, string varTkMach, string varTkNhietdo, string varTkHuyetap, string varTkTim, string varTkPhoi, string varTkKhamphusan, string varTtThuoctruocpt, string varTtDienbien, string varTtThuoccapsautt, string varTtNhanxettoantrang, int? varSolanIn, string varNguoiIn, DateTime? varNgayIn)
		{
			KcbBaThaovong kcbBaThaovong = new KcbBaThaovong();
			kcbBaThaovong.IdBenhnhan = varIdBenhnhan;
			kcbBaThaovong.MaLuotkham = varMaLuotkham;
			kcbBaThaovong.TenBenhnhan = varTenBenhnhan;
			kcbBaThaovong.SoBenhAn = varSoBenhAn;
			kcbBaThaovong.LoaiBenhAn = varLoaiBenhAn;
			kcbBaThaovong.IdBacsykham = varIdBacsykham;
			kcbBaThaovong.NgayThuchien = varNgayThuchien;
			kcbBaThaovong.NgayTao = varNgayTao;
			kcbBaThaovong.NguoiTao = varNguoiTao;
			kcbBaThaovong.NgaySua = varNgaySua;
			kcbBaThaovong.NguoiSua = varNguoiSua;
			kcbBaThaovong.IpMactao = varIpMactao;
			kcbBaThaovong.IpMacsua = varIpMacsua;
			kcbBaThaovong.NgayKham = varNgayKham;
			kcbBaThaovong.VanHoa = varVanHoa;
			kcbBaThaovong.NgheNghiep = varNgheNghiep;
			kcbBaThaovong.DienThoai = varDienThoai;
			kcbBaThaovong.DiaChi = varDiaChi;
			kcbBaThaovong.NgayVao = varNgayVao;
			kcbBaThaovong.NgayRa = varNgayRa;
			kcbBaThaovong.ChandoanVao = varChandoanVao;
			kcbBaThaovong.ChandoanRa = varChandoanRa;
			kcbBaThaovong.ChongHovaten = varChongHovaten;
			kcbBaThaovong.ChongDiachi = varChongDiachi;
			kcbBaThaovong.ChongVanhoa = varChongVanhoa;
			kcbBaThaovong.ChongNghenghiep = varChongNghenghiep;
			kcbBaThaovong.TsPhukhoa = varTsPhukhoa;
			kcbBaThaovong.TsSankhoa = varTsSankhoa;
			kcbBaThaovong.TsSolande = varTsSolande;
			kcbBaThaovong.TsSoconsong = varTsSoconsong;
			kcbBaThaovong.TsTuoiconbenhat = varTsTuoiconbenhat;
			kcbBaThaovong.TsLandetruoc = varTsLandetruoc;
			kcbBaThaovong.TsSolansaythai = varTsSolansaythai;
			kcbBaThaovong.TsNgaynaohuthoacde = varTsNgaynaohuthoacde;
			kcbBaThaovong.TsNoikhoa = varTsNoikhoa;
			kcbBaThaovong.TkToanthan = varTkToanthan;
			kcbBaThaovong.TkCangnang = varTkCangnang;
			kcbBaThaovong.TkMach = varTkMach;
			kcbBaThaovong.TkNhietdo = varTkNhietdo;
			kcbBaThaovong.TkHuyetap = varTkHuyetap;
			kcbBaThaovong.TkTim = varTkTim;
			kcbBaThaovong.TkPhoi = varTkPhoi;
			kcbBaThaovong.TkKhamphusan = varTkKhamphusan;
			kcbBaThaovong.TtThuoctruocpt = varTtThuoctruocpt;
			kcbBaThaovong.TtDienbien = varTtDienbien;
			kcbBaThaovong.TtThuoccapsautt = varTtThuoccapsautt;
			kcbBaThaovong.TtNhanxettoantrang = varTtNhanxettoantrang;
			kcbBaThaovong.SolanIn = varSolanIn;
			kcbBaThaovong.NguoiIn = varNguoiIn;
			kcbBaThaovong.NgayIn = varNgayIn;
			if (HttpContext.Current != null)
			{
				kcbBaThaovong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBaThaovong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00043CAC File Offset: 0x00041EAC
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, string varSoBenhAn, string varLoaiBenhAn, int? varIdBacsykham, DateTime? varNgayThuchien, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMactao, string varIpMacsua, DateTime? varNgayKham, string varVanHoa, string varNgheNghiep, string varDienThoai, string varDiaChi, DateTime? varNgayVao, DateTime? varNgayRa, string varChandoanVao, string varChandoanRa, string varChongHovaten, string varChongDiachi, string varChongVanhoa, string varChongNghenghiep, string varTsPhukhoa, string varTsSankhoa, string varTsSolande, string varTsSoconsong, string varTsTuoiconbenhat, string varTsLandetruoc, string varTsSolansaythai, string varTsNgaynaohuthoacde, string varTsNoikhoa, string varTkToanthan, string varTkCangnang, string varTkMach, string varTkNhietdo, string varTkHuyetap, string varTkTim, string varTkPhoi, string varTkKhamphusan, string varTtThuoctruocpt, string varTtDienbien, string varTtThuoccapsautt, string varTtNhanxettoantrang, int? varSolanIn, string varNguoiIn, DateTime? varNgayIn)
		{
			KcbBaThaovong kcbBaThaovong = new KcbBaThaovong();
			kcbBaThaovong.Id = varId;
			kcbBaThaovong.IdBenhnhan = varIdBenhnhan;
			kcbBaThaovong.MaLuotkham = varMaLuotkham;
			kcbBaThaovong.TenBenhnhan = varTenBenhnhan;
			kcbBaThaovong.SoBenhAn = varSoBenhAn;
			kcbBaThaovong.LoaiBenhAn = varLoaiBenhAn;
			kcbBaThaovong.IdBacsykham = varIdBacsykham;
			kcbBaThaovong.NgayThuchien = varNgayThuchien;
			kcbBaThaovong.NgayTao = varNgayTao;
			kcbBaThaovong.NguoiTao = varNguoiTao;
			kcbBaThaovong.NgaySua = varNgaySua;
			kcbBaThaovong.NguoiSua = varNguoiSua;
			kcbBaThaovong.IpMactao = varIpMactao;
			kcbBaThaovong.IpMacsua = varIpMacsua;
			kcbBaThaovong.NgayKham = varNgayKham;
			kcbBaThaovong.VanHoa = varVanHoa;
			kcbBaThaovong.NgheNghiep = varNgheNghiep;
			kcbBaThaovong.DienThoai = varDienThoai;
			kcbBaThaovong.DiaChi = varDiaChi;
			kcbBaThaovong.NgayVao = varNgayVao;
			kcbBaThaovong.NgayRa = varNgayRa;
			kcbBaThaovong.ChandoanVao = varChandoanVao;
			kcbBaThaovong.ChandoanRa = varChandoanRa;
			kcbBaThaovong.ChongHovaten = varChongHovaten;
			kcbBaThaovong.ChongDiachi = varChongDiachi;
			kcbBaThaovong.ChongVanhoa = varChongVanhoa;
			kcbBaThaovong.ChongNghenghiep = varChongNghenghiep;
			kcbBaThaovong.TsPhukhoa = varTsPhukhoa;
			kcbBaThaovong.TsSankhoa = varTsSankhoa;
			kcbBaThaovong.TsSolande = varTsSolande;
			kcbBaThaovong.TsSoconsong = varTsSoconsong;
			kcbBaThaovong.TsTuoiconbenhat = varTsTuoiconbenhat;
			kcbBaThaovong.TsLandetruoc = varTsLandetruoc;
			kcbBaThaovong.TsSolansaythai = varTsSolansaythai;
			kcbBaThaovong.TsNgaynaohuthoacde = varTsNgaynaohuthoacde;
			kcbBaThaovong.TsNoikhoa = varTsNoikhoa;
			kcbBaThaovong.TkToanthan = varTkToanthan;
			kcbBaThaovong.TkCangnang = varTkCangnang;
			kcbBaThaovong.TkMach = varTkMach;
			kcbBaThaovong.TkNhietdo = varTkNhietdo;
			kcbBaThaovong.TkHuyetap = varTkHuyetap;
			kcbBaThaovong.TkTim = varTkTim;
			kcbBaThaovong.TkPhoi = varTkPhoi;
			kcbBaThaovong.TkKhamphusan = varTkKhamphusan;
			kcbBaThaovong.TtThuoctruocpt = varTtThuoctruocpt;
			kcbBaThaovong.TtDienbien = varTtDienbien;
			kcbBaThaovong.TtThuoccapsautt = varTtThuoccapsautt;
			kcbBaThaovong.TtNhanxettoantrang = varTtNhanxettoantrang;
			kcbBaThaovong.SolanIn = varSolanIn;
			kcbBaThaovong.NguoiIn = varNguoiIn;
			kcbBaThaovong.NgayIn = varNgayIn;
			kcbBaThaovong.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbBaThaovong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBaThaovong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x00043ED0 File Offset: 0x000420D0
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[0];
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001319 RID: 4889 RVA: 0x00043EF4 File Offset: 0x000420F4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[1];
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x00043F18 File Offset: 0x00042118
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[2];
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x00043F3C File Offset: 0x0004213C
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[3];
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x00043F60 File Offset: 0x00042160
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[4];
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x00043F84 File Offset: 0x00042184
		public static TableSchema.TableColumn LoaiBenhAnColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[5];
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x00043FA8 File Offset: 0x000421A8
		public static TableSchema.TableColumn IdBacsykhamColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[6];
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x00043FCC File Offset: 0x000421CC
		public static TableSchema.TableColumn NgayThuchienColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[7];
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x00043FF0 File Offset: 0x000421F0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[8];
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x00044014 File Offset: 0x00042214
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[9];
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x00044038 File Offset: 0x00042238
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[10];
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x0004405C File Offset: 0x0004225C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[11];
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x00044080 File Offset: 0x00042280
		public static TableSchema.TableColumn IpMactaoColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[12];
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x000440A4 File Offset: 0x000422A4
		public static TableSchema.TableColumn IpMacsuaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[13];
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x000440C8 File Offset: 0x000422C8
		public static TableSchema.TableColumn NgayKhamColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[14];
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x000440EC File Offset: 0x000422EC
		public static TableSchema.TableColumn VanHoaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[15];
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x00044110 File Offset: 0x00042310
		public static TableSchema.TableColumn NgheNghiepColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[16];
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x00044134 File Offset: 0x00042334
		public static TableSchema.TableColumn DienThoaiColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[17];
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x00044158 File Offset: 0x00042358
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[18];
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x0004417C File Offset: 0x0004237C
		public static TableSchema.TableColumn NgayVaoColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[19];
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x000441A0 File Offset: 0x000423A0
		public static TableSchema.TableColumn NgayRaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[20];
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x000441C4 File Offset: 0x000423C4
		public static TableSchema.TableColumn ChandoanVaoColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[21];
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x000441E8 File Offset: 0x000423E8
		public static TableSchema.TableColumn ChandoanRaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[22];
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x0004420C File Offset: 0x0004240C
		public static TableSchema.TableColumn ChongHovatenColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[23];
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x00044230 File Offset: 0x00042430
		public static TableSchema.TableColumn ChongDiachiColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[24];
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x00044254 File Offset: 0x00042454
		public static TableSchema.TableColumn ChongVanhoaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[25];
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x00044278 File Offset: 0x00042478
		public static TableSchema.TableColumn ChongNghenghiepColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[26];
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x0004429C File Offset: 0x0004249C
		public static TableSchema.TableColumn TsPhukhoaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[27];
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x000442C0 File Offset: 0x000424C0
		public static TableSchema.TableColumn TsSankhoaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[28];
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x000442E4 File Offset: 0x000424E4
		public static TableSchema.TableColumn TsSolandeColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[29];
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x00044308 File Offset: 0x00042508
		public static TableSchema.TableColumn TsSoconsongColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[30];
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x0004432C File Offset: 0x0004252C
		public static TableSchema.TableColumn TsTuoiconbenhatColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[31];
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x00044350 File Offset: 0x00042550
		public static TableSchema.TableColumn TsLandetruocColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[32];
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x00044374 File Offset: 0x00042574
		public static TableSchema.TableColumn TsSolansaythaiColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[33];
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x00044398 File Offset: 0x00042598
		public static TableSchema.TableColumn TsNgaynaohuthoacdeColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[34];
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x000443BC File Offset: 0x000425BC
		public static TableSchema.TableColumn TsNoikhoaColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[35];
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x000443E0 File Offset: 0x000425E0
		public static TableSchema.TableColumn TkToanthanColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[36];
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x00044404 File Offset: 0x00042604
		public static TableSchema.TableColumn TkCangnangColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[37];
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x00044428 File Offset: 0x00042628
		public static TableSchema.TableColumn TkMachColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[38];
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x0004444C File Offset: 0x0004264C
		public static TableSchema.TableColumn TkNhietdoColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[39];
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x00044470 File Offset: 0x00042670
		public static TableSchema.TableColumn TkHuyetapColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[40];
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x00044494 File Offset: 0x00042694
		public static TableSchema.TableColumn TkTimColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[41];
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x000444B8 File Offset: 0x000426B8
		public static TableSchema.TableColumn TkPhoiColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[42];
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x000444DC File Offset: 0x000426DC
		public static TableSchema.TableColumn TkKhamphusanColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[43];
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x00044500 File Offset: 0x00042700
		public static TableSchema.TableColumn TtThuoctruocptColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[44];
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x00044524 File Offset: 0x00042724
		public static TableSchema.TableColumn TtDienbienColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[45];
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x00044548 File Offset: 0x00042748
		public static TableSchema.TableColumn TtThuoccapsauttColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[46];
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x0004456C File Offset: 0x0004276C
		public static TableSchema.TableColumn TtNhanxettoantrangColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[47];
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x00044590 File Offset: 0x00042790
		public static TableSchema.TableColumn SolanInColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[48];
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x000445B4 File Offset: 0x000427B4
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[49];
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x000445D8 File Offset: 0x000427D8
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return KcbBaThaovong.Schema.Columns[50];
			}
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x000445FC File Offset: 0x000427FC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00044614 File Offset: 0x00042814
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x0004462C File Offset: 0x0004282C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x00044634 File Offset: 0x00042834
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x0004463D File Offset: 0x0004283D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x00044646 File Offset: 0x00042846
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x00044650 File Offset: 0x00042850
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x00044668 File Offset: 0x00042868
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00044680 File Offset: 0x00042880
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00044698 File Offset: 0x00042898
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x000446B0 File Offset: 0x000428B0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x000446C8 File Offset: 0x000428C8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x000446DF File Offset: 0x000428DF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x000446E7 File Offset: 0x000428E7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x000446EF File Offset: 0x000428EF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x000446F8 File Offset: 0x000428F8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00044710 File Offset: 0x00042910
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00044728 File Offset: 0x00042928
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x00044740 File Offset: 0x00042940
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x00044757 File Offset: 0x00042957
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x00044764 File Offset: 0x00042964
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0004477C File Offset: 0x0004297C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00044794 File Offset: 0x00042994
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x000447AC File Offset: 0x000429AC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x000447C4 File Offset: 0x000429C4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x000447DC File Offset: 0x000429DC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x000447E8 File Offset: 0x000429E8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x000447FF File Offset: 0x000429FF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x00044808 File Offset: 0x00042A08
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00044814 File Offset: 0x00042A14
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0004482B File Offset: 0x00042A2B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x00044833 File Offset: 0x00042A33
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0004483B File Offset: 0x00042A3B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00044844 File Offset: 0x00042A44
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0004485B File Offset: 0x00042A5B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x00044864 File Offset: 0x00042A64
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0004487B File Offset: 0x00042A7B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x00044884 File Offset: 0x00042A84
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0004489C File Offset: 0x00042A9C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x000448B4 File Offset: 0x00042AB4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000AC RID: 172
		public struct Columns
		{
			// Token: 0x040003D7 RID: 983
			public static string Id = "Id";

			// Token: 0x040003D8 RID: 984
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040003D9 RID: 985
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040003DA RID: 986
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x040003DB RID: 987
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x040003DC RID: 988
			public static string LoaiBenhAn = "loai_benh_an";

			// Token: 0x040003DD RID: 989
			public static string IdBacsykham = "id_bacsykham";

			// Token: 0x040003DE RID: 990
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x040003DF RID: 991
			public static string NgayTao = "ngay_tao";

			// Token: 0x040003E0 RID: 992
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040003E1 RID: 993
			public static string NgaySua = "ngay_sua";

			// Token: 0x040003E2 RID: 994
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040003E3 RID: 995
			public static string IpMactao = "ip_mactao";

			// Token: 0x040003E4 RID: 996
			public static string IpMacsua = "ip_macsua";

			// Token: 0x040003E5 RID: 997
			public static string NgayKham = "ngay_kham";

			// Token: 0x040003E6 RID: 998
			public static string VanHoa = "van_hoa";

			// Token: 0x040003E7 RID: 999
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x040003E8 RID: 1000
			public static string DienThoai = "dien_thoai";

			// Token: 0x040003E9 RID: 1001
			public static string DiaChi = "dia_chi";

			// Token: 0x040003EA RID: 1002
			public static string NgayVao = "ngay_vao";

			// Token: 0x040003EB RID: 1003
			public static string NgayRa = "ngay_ra";

			// Token: 0x040003EC RID: 1004
			public static string ChandoanVao = "chandoan_vao";

			// Token: 0x040003ED RID: 1005
			public static string ChandoanRa = "chandoan_ra";

			// Token: 0x040003EE RID: 1006
			public static string ChongHovaten = "chong_hovaten";

			// Token: 0x040003EF RID: 1007
			public static string ChongDiachi = "chong_diachi";

			// Token: 0x040003F0 RID: 1008
			public static string ChongVanhoa = "chong_vanhoa";

			// Token: 0x040003F1 RID: 1009
			public static string ChongNghenghiep = "chong_nghenghiep";

			// Token: 0x040003F2 RID: 1010
			public static string TsPhukhoa = "ts_phukhoa";

			// Token: 0x040003F3 RID: 1011
			public static string TsSankhoa = "ts_sankhoa";

			// Token: 0x040003F4 RID: 1012
			public static string TsSolande = "ts_solande";

			// Token: 0x040003F5 RID: 1013
			public static string TsSoconsong = "ts_soconsong";

			// Token: 0x040003F6 RID: 1014
			public static string TsTuoiconbenhat = "ts_tuoiconbenhat";

			// Token: 0x040003F7 RID: 1015
			public static string TsLandetruoc = "ts_landetruoc";

			// Token: 0x040003F8 RID: 1016
			public static string TsSolansaythai = "ts_solansaythai";

			// Token: 0x040003F9 RID: 1017
			public static string TsNgaynaohuthoacde = "ts_ngaynaohuthoacde";

			// Token: 0x040003FA RID: 1018
			public static string TsNoikhoa = "ts_noikhoa";

			// Token: 0x040003FB RID: 1019
			public static string TkToanthan = "tk_toanthan";

			// Token: 0x040003FC RID: 1020
			public static string TkCangnang = "tk_cangnang";

			// Token: 0x040003FD RID: 1021
			public static string TkMach = "tk_mach";

			// Token: 0x040003FE RID: 1022
			public static string TkNhietdo = "tk_nhietdo";

			// Token: 0x040003FF RID: 1023
			public static string TkHuyetap = "tk_huyetap";

			// Token: 0x04000400 RID: 1024
			public static string TkTim = "tk_tim";

			// Token: 0x04000401 RID: 1025
			public static string TkPhoi = "tk_phoi";

			// Token: 0x04000402 RID: 1026
			public static string TkKhamphusan = "tk_khamphusan";

			// Token: 0x04000403 RID: 1027
			public static string TtThuoctruocpt = "tt_thuoctruocpt";

			// Token: 0x04000404 RID: 1028
			public static string TtDienbien = "tt_dienbien";

			// Token: 0x04000405 RID: 1029
			public static string TtThuoccapsautt = "tt_thuoccapsautt";

			// Token: 0x04000406 RID: 1030
			public static string TtNhanxettoantrang = "tt_nhanxettoantrang";

			// Token: 0x04000407 RID: 1031
			public static string SolanIn = "solan_in";

			// Token: 0x04000408 RID: 1032
			public static string NguoiIn = "nguoi_in";

			// Token: 0x04000409 RID: 1033
			public static string NgayIn = "ngay_in";
		}
	}
}
