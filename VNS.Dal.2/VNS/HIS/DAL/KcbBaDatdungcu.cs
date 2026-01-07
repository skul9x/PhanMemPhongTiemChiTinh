using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A3 RID: 163
	[Serializable]
	public class KcbBaDatdungcu : ActiveRecord<KcbBaDatdungcu>, IActiveRecord, IRecordBase
	{
		// Token: 0x060010AF RID: 4271 RVA: 0x00038930 File Offset: 0x00036B30
		public KcbBaDatdungcu()
		{
			KcbBaDatdungcu.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0003894F File Offset: 0x00036B4F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0003895C File Offset: 0x00036B5C
		public KcbBaDatdungcu(bool useDatabaseDefaults)
		{
			KcbBaDatdungcu.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0003898E File Offset: 0x00036B8E
		public KcbBaDatdungcu(object keyID)
		{
			KcbBaDatdungcu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x000389AE File Offset: 0x00036BAE
		public KcbBaDatdungcu(string columnName, object columnValue)
		{
			KcbBaDatdungcu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x000389CF File Offset: 0x00036BCF
		protected static void SetSQLProps()
		{
			KcbBaDatdungcu.GetTableSchema();
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x000389D8 File Offset: 0x00036BD8
		public static Query CreateQuery()
		{
			return new Query(KcbBaDatdungcu.Schema);
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x000389F4 File Offset: 0x00036BF4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbBaDatdungcu>.BaseSchema == null)
				{
					KcbBaDatdungcu.SetSQLProps();
				}
				return RecordBase<KcbBaDatdungcu>.BaseSchema;
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x00038A20 File Offset: 0x00036C20
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbBaDatdungcu>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_ba_datdungcu", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn7.DataType = DbType.Int64;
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
				tableColumn18.MaxLength = 50;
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
				tableColumn20.ColumnName = "chong_hovaten";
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
				tableColumn21.ColumnName = "chong_diachi";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 255;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "chong_vanhoa";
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
				tableColumn23.ColumnName = "chong_nghenghiep";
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
				tableColumn24.ColumnName = "pk_chukykinh";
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
				tableColumn25.ColumnName = "pk_chukykhongdeu";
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
				tableColumn26.ColumnName = "pk_luonghuyet";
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
				tableColumn27.ColumnName = "pk_benhphukhoa";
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
				tableColumn28.ColumnName = "pk_dtriodau";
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
				tableColumn29.ColumnName = "pk_bpttdadung";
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
				tableColumn30.ColumnName = "sk_tongsocothai";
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
				tableColumn31.ColumnName = "sk_de";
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
				tableColumn32.ColumnName = "sk_say";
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
				tableColumn33.ColumnName = "sk_nao";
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
				tableColumn34.ColumnName = "sk_hut";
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
				tableColumn35.ColumnName = "sk_socontrai";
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
				tableColumn36.ColumnName = "sk_socongai";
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
				tableColumn37.ColumnName = "sk_tuoiconbenhat";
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
				tableColumn38.ColumnName = "sk_kykinhcuoi";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 50;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "tt_toanthan";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 255;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "tt_mach";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 50;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "tt_cannang";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 50;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "tt_huyetap";
				tableColumn42.DataType = DbType.String;
				tableColumn42.MaxLength = 50;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				TableSchema.TableColumn tableColumn43 = new TableSchema.TableColumn(table);
				tableColumn43.ColumnName = "tt_nhietdo";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 50;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "nk_noikhoa";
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
				tableColumn45.ColumnName = "ks_amho";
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
				tableColumn46.ColumnName = "ks_amdao";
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
				tableColumn47.ColumnName = "ks_cotucung";
				tableColumn47.DataType = DbType.String;
				tableColumn47.MaxLength = 50;
				tableColumn47.AutoIncrement = false;
				tableColumn47.IsNullable = true;
				tableColumn47.IsPrimaryKey = false;
				tableColumn47.IsForeignKey = false;
				tableColumn47.IsReadOnly = false;
				tableColumn47.DefaultSetting = "";
				tableColumn47.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn47);
				TableSchema.TableColumn tableColumn48 = new TableSchema.TableColumn(table);
				tableColumn48.ColumnName = "ks_phanphu";
				tableColumn48.DataType = DbType.String;
				tableColumn48.MaxLength = 50;
				tableColumn48.AutoIncrement = false;
				tableColumn48.IsNullable = true;
				tableColumn48.IsPrimaryKey = false;
				tableColumn48.IsForeignKey = false;
				tableColumn48.IsReadOnly = false;
				tableColumn48.DefaultSetting = "";
				tableColumn48.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn48);
				TableSchema.TableColumn tableColumn49 = new TableSchema.TableColumn(table);
				tableColumn49.ColumnName = "tt_dienbien";
				tableColumn49.DataType = DbType.String;
				tableColumn49.MaxLength = 255;
				tableColumn49.AutoIncrement = false;
				tableColumn49.IsNullable = true;
				tableColumn49.IsPrimaryKey = false;
				tableColumn49.IsForeignKey = false;
				tableColumn49.IsReadOnly = false;
				tableColumn49.DefaultSetting = "";
				tableColumn49.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn49);
				TableSchema.TableColumn tableColumn50 = new TableSchema.TableColumn(table);
				tableColumn50.ColumnName = "tt_loaivong";
				tableColumn50.DataType = DbType.String;
				tableColumn50.MaxLength = 50;
				tableColumn50.AutoIncrement = false;
				tableColumn50.IsNullable = true;
				tableColumn50.IsPrimaryKey = false;
				tableColumn50.IsForeignKey = false;
				tableColumn50.IsReadOnly = false;
				tableColumn50.DefaultSetting = "";
				tableColumn50.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn50);
				TableSchema.TableColumn tableColumn51 = new TableSchema.TableColumn(table);
				tableColumn51.ColumnName = "tt_nuocsx";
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
				tableColumn52.ColumnName = "tt_thuocsaudatvong";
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
				tableColumn53.ColumnName = "tt_nhanxettoantrang";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 255;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "kl_lan1";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 255;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "kl_lan2";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 255;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "kl_lan3";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 255;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				tableColumn56.DefaultSetting = "";
				tableColumn56.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "kl_lan4";
				tableColumn57.DataType = DbType.String;
				tableColumn57.MaxLength = 255;
				tableColumn57.AutoIncrement = false;
				tableColumn57.IsNullable = true;
				tableColumn57.IsPrimaryKey = false;
				tableColumn57.IsForeignKey = false;
				tableColumn57.IsReadOnly = false;
				tableColumn57.DefaultSetting = "";
				tableColumn57.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn57);
				TableSchema.TableColumn tableColumn58 = new TableSchema.TableColumn(table);
				tableColumn58.ColumnName = "kl_nhanxetchung";
				tableColumn58.DataType = DbType.String;
				tableColumn58.MaxLength = 255;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				tableColumn58.DefaultSetting = "";
				tableColumn58.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "solan_in";
				tableColumn59.DataType = DbType.Int32;
				tableColumn59.MaxLength = 0;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				tableColumn59.DefaultSetting = "((0))";
				tableColumn59.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "nguoi_in";
				tableColumn60.DataType = DbType.String;
				tableColumn60.MaxLength = 20;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				tableColumn60.DefaultSetting = "";
				tableColumn60.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "ngay_in";
				tableColumn61.DataType = DbType.DateTime;
				tableColumn61.MaxLength = 0;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				tableColumn61.DefaultSetting = "";
				tableColumn61.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "ks_tucung";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 50;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				tableColumn62.DefaultSetting = "";
				tableColumn62.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn62);
				RecordBase<KcbBaDatdungcu>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_ba_datdungcu", table);
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x0003A90C File Offset: 0x00038B0C
		// (set) Token: 0x060010B9 RID: 4281 RVA: 0x0003A929 File Offset: 0x00038B29
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbBaDatdungcu.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.Id, value);
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x0003A940 File Offset: 0x00038B40
		// (set) Token: 0x060010BB RID: 4283 RVA: 0x0003A95D File Offset: 0x00038B5D
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbBaDatdungcu.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x0003A974 File Offset: 0x00038B74
		// (set) Token: 0x060010BD RID: 4285 RVA: 0x0003A991 File Offset: 0x00038B91
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x0003A9A4 File Offset: 0x00038BA4
		// (set) Token: 0x060010BF RID: 4287 RVA: 0x0003A9C1 File Offset: 0x00038BC1
		[Bindable(true)]
		[XmlAttribute("TenBenhnhan")]
		public string TenBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TenBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TenBenhnhan, value);
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0003A9D4 File Offset: 0x00038BD4
		// (set) Token: 0x060010C1 RID: 4289 RVA: 0x0003A9F1 File Offset: 0x00038BF1
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
		public string SoBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SoBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SoBenhAn, value);
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0003AA04 File Offset: 0x00038C04
		// (set) Token: 0x060010C3 RID: 4291 RVA: 0x0003AA21 File Offset: 0x00038C21
		[XmlAttribute("LoaiBenhAn")]
		[Bindable(true)]
		public string LoaiBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.LoaiBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.LoaiBenhAn, value);
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0003AA34 File Offset: 0x00038C34
		// (set) Token: 0x060010C5 RID: 4293 RVA: 0x0003AA51 File Offset: 0x00038C51
		[XmlAttribute("IdBacsykham")]
		[Bindable(true)]
		public long? IdBacsykham
		{
			get
			{
				return base.GetColumnValue<long?>(KcbBaDatdungcu.Columns.IdBacsykham);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.IdBacsykham, value);
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0003AA68 File Offset: 0x00038C68
		// (set) Token: 0x060010C7 RID: 4295 RVA: 0x0003AA85 File Offset: 0x00038C85
		[XmlAttribute("NgayThuchien")]
		[Bindable(true)]
		public DateTime? NgayThuchien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaDatdungcu.Columns.NgayThuchien);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NgayThuchien, value);
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0003AA9C File Offset: 0x00038C9C
		// (set) Token: 0x060010C9 RID: 4297 RVA: 0x0003AAB9 File Offset: 0x00038CB9
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaDatdungcu.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0003AAD0 File Offset: 0x00038CD0
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x0003AAED File Offset: 0x00038CED
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0003AB00 File Offset: 0x00038D00
		// (set) Token: 0x060010CD RID: 4301 RVA: 0x0003AB1D File Offset: 0x00038D1D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaDatdungcu.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0003AB34 File Offset: 0x00038D34
		// (set) Token: 0x060010CF RID: 4303 RVA: 0x0003AB51 File Offset: 0x00038D51
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0003AB64 File Offset: 0x00038D64
		// (set) Token: 0x060010D1 RID: 4305 RVA: 0x0003AB81 File Offset: 0x00038D81
		[Bindable(true)]
		[XmlAttribute("IpMactao")]
		public string IpMactao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.IpMactao);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.IpMactao, value);
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x0003AB94 File Offset: 0x00038D94
		// (set) Token: 0x060010D3 RID: 4307 RVA: 0x0003ABB1 File Offset: 0x00038DB1
		[XmlAttribute("IpMacsua")]
		[Bindable(true)]
		public string IpMacsua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.IpMacsua);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.IpMacsua, value);
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x0003ABC4 File Offset: 0x00038DC4
		// (set) Token: 0x060010D5 RID: 4309 RVA: 0x0003ABE1 File Offset: 0x00038DE1
		[XmlAttribute("NgayKham")]
		[Bindable(true)]
		public DateTime? NgayKham
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaDatdungcu.Columns.NgayKham);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NgayKham, value);
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x0003ABF8 File Offset: 0x00038DF8
		// (set) Token: 0x060010D7 RID: 4311 RVA: 0x0003AC15 File Offset: 0x00038E15
		[Bindable(true)]
		[XmlAttribute("VanHoa")]
		public string VanHoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.VanHoa);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.VanHoa, value);
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060010D8 RID: 4312 RVA: 0x0003AC28 File Offset: 0x00038E28
		// (set) Token: 0x060010D9 RID: 4313 RVA: 0x0003AC45 File Offset: 0x00038E45
		[Bindable(true)]
		[XmlAttribute("NgheNghiep")]
		public string NgheNghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.NgheNghiep);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NgheNghiep, value);
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x0003AC58 File Offset: 0x00038E58
		// (set) Token: 0x060010DB RID: 4315 RVA: 0x0003AC75 File Offset: 0x00038E75
		[XmlAttribute("DienThoai")]
		[Bindable(true)]
		public string DienThoai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.DienThoai);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.DienThoai, value);
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x0003AC88 File Offset: 0x00038E88
		// (set) Token: 0x060010DD RID: 4317 RVA: 0x0003ACA5 File Offset: 0x00038EA5
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.DiaChi, value);
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x0003ACB8 File Offset: 0x00038EB8
		// (set) Token: 0x060010DF RID: 4319 RVA: 0x0003ACD5 File Offset: 0x00038ED5
		[XmlAttribute("ChongHovaten")]
		[Bindable(true)]
		public string ChongHovaten
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.ChongHovaten);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.ChongHovaten, value);
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x0003ACE8 File Offset: 0x00038EE8
		// (set) Token: 0x060010E1 RID: 4321 RVA: 0x0003AD05 File Offset: 0x00038F05
		[Bindable(true)]
		[XmlAttribute("ChongDiachi")]
		public string ChongDiachi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.ChongDiachi);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.ChongDiachi, value);
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x0003AD18 File Offset: 0x00038F18
		// (set) Token: 0x060010E3 RID: 4323 RVA: 0x0003AD35 File Offset: 0x00038F35
		[XmlAttribute("ChongVanhoa")]
		[Bindable(true)]
		public string ChongVanhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.ChongVanhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.ChongVanhoa, value);
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x0003AD48 File Offset: 0x00038F48
		// (set) Token: 0x060010E5 RID: 4325 RVA: 0x0003AD65 File Offset: 0x00038F65
		[XmlAttribute("ChongNghenghiep")]
		[Bindable(true)]
		public string ChongNghenghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.ChongNghenghiep);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.ChongNghenghiep, value);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x0003AD78 File Offset: 0x00038F78
		// (set) Token: 0x060010E7 RID: 4327 RVA: 0x0003AD95 File Offset: 0x00038F95
		[XmlAttribute("PkChukykinh")]
		[Bindable(true)]
		public string PkChukykinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.PkChukykinh);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.PkChukykinh, value);
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0003ADA8 File Offset: 0x00038FA8
		// (set) Token: 0x060010E9 RID: 4329 RVA: 0x0003ADC5 File Offset: 0x00038FC5
		[Bindable(true)]
		[XmlAttribute("PkChukykhongdeu")]
		public string PkChukykhongdeu
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.PkChukykhongdeu);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.PkChukykhongdeu, value);
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0003ADD8 File Offset: 0x00038FD8
		// (set) Token: 0x060010EB RID: 4331 RVA: 0x0003ADF5 File Offset: 0x00038FF5
		[Bindable(true)]
		[XmlAttribute("PkLuonghuyet")]
		public string PkLuonghuyet
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.PkLuonghuyet);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.PkLuonghuyet, value);
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0003AE08 File Offset: 0x00039008
		// (set) Token: 0x060010ED RID: 4333 RVA: 0x0003AE25 File Offset: 0x00039025
		[Bindable(true)]
		[XmlAttribute("PkBenhphukhoa")]
		public string PkBenhphukhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.PkBenhphukhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.PkBenhphukhoa, value);
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0003AE38 File Offset: 0x00039038
		// (set) Token: 0x060010EF RID: 4335 RVA: 0x0003AE55 File Offset: 0x00039055
		[XmlAttribute("PkDtriodau")]
		[Bindable(true)]
		public string PkDtriodau
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.PkDtriodau);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.PkDtriodau, value);
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0003AE68 File Offset: 0x00039068
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x0003AE85 File Offset: 0x00039085
		[XmlAttribute("PkBpttdadung")]
		[Bindable(true)]
		public string PkBpttdadung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.PkBpttdadung);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.PkBpttdadung, value);
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0003AE98 File Offset: 0x00039098
		// (set) Token: 0x060010F3 RID: 4339 RVA: 0x0003AEB5 File Offset: 0x000390B5
		[Bindable(true)]
		[XmlAttribute("SkTongsocothai")]
		public string SkTongsocothai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkTongsocothai);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkTongsocothai, value);
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x0003AEC8 File Offset: 0x000390C8
		// (set) Token: 0x060010F5 RID: 4341 RVA: 0x0003AEE5 File Offset: 0x000390E5
		[Bindable(true)]
		[XmlAttribute("SkDe")]
		public string SkDe
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkDe);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkDe, value);
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0003AEF8 File Offset: 0x000390F8
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x0003AF15 File Offset: 0x00039115
		[XmlAttribute("SkSay")]
		[Bindable(true)]
		public string SkSay
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkSay);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkSay, value);
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x0003AF28 File Offset: 0x00039128
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x0003AF45 File Offset: 0x00039145
		[XmlAttribute("SkNao")]
		[Bindable(true)]
		public string SkNao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkNao);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkNao, value);
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0003AF58 File Offset: 0x00039158
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x0003AF75 File Offset: 0x00039175
		[Bindable(true)]
		[XmlAttribute("SkHut")]
		public string SkHut
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkHut);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkHut, value);
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0003AF88 File Offset: 0x00039188
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x0003AFA5 File Offset: 0x000391A5
		[Bindable(true)]
		[XmlAttribute("SkSocontrai")]
		public string SkSocontrai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkSocontrai);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkSocontrai, value);
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0003AFB8 File Offset: 0x000391B8
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x0003AFD5 File Offset: 0x000391D5
		[Bindable(true)]
		[XmlAttribute("SkSocongai")]
		public string SkSocongai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkSocongai);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkSocongai, value);
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0003AFE8 File Offset: 0x000391E8
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x0003B005 File Offset: 0x00039205
		[Bindable(true)]
		[XmlAttribute("SkTuoiconbenhat")]
		public string SkTuoiconbenhat
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkTuoiconbenhat);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkTuoiconbenhat, value);
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0003B018 File Offset: 0x00039218
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x0003B035 File Offset: 0x00039235
		[XmlAttribute("SkKykinhcuoi")]
		[Bindable(true)]
		public string SkKykinhcuoi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.SkKykinhcuoi);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SkKykinhcuoi, value);
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0003B048 File Offset: 0x00039248
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x0003B065 File Offset: 0x00039265
		[XmlAttribute("TtToanthan")]
		[Bindable(true)]
		public string TtToanthan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtToanthan);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtToanthan, value);
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0003B078 File Offset: 0x00039278
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x0003B095 File Offset: 0x00039295
		[XmlAttribute("TtMach")]
		[Bindable(true)]
		public string TtMach
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtMach);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtMach, value);
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0003B0A8 File Offset: 0x000392A8
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x0003B0C5 File Offset: 0x000392C5
		[Bindable(true)]
		[XmlAttribute("TtCannang")]
		public string TtCannang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtCannang);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtCannang, value);
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x0003B0D8 File Offset: 0x000392D8
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x0003B0F5 File Offset: 0x000392F5
		[XmlAttribute("TtHuyetap")]
		[Bindable(true)]
		public string TtHuyetap
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtHuyetap);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtHuyetap, value);
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x0003B108 File Offset: 0x00039308
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x0003B125 File Offset: 0x00039325
		[Bindable(true)]
		[XmlAttribute("TtNhietdo")]
		public string TtNhietdo
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtNhietdo);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtNhietdo, value);
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0003B138 File Offset: 0x00039338
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x0003B155 File Offset: 0x00039355
		[XmlAttribute("NkNoikhoa")]
		[Bindable(true)]
		public string NkNoikhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.NkNoikhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NkNoikhoa, value);
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x0003B168 File Offset: 0x00039368
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x0003B185 File Offset: 0x00039385
		[Bindable(true)]
		[XmlAttribute("KsAmho")]
		public string KsAmho
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KsAmho);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KsAmho, value);
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x0003B198 File Offset: 0x00039398
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x0003B1B5 File Offset: 0x000393B5
		[XmlAttribute("KsAmdao")]
		[Bindable(true)]
		public string KsAmdao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KsAmdao);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KsAmdao, value);
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x0003B1C8 File Offset: 0x000393C8
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x0003B1E5 File Offset: 0x000393E5
		[XmlAttribute("KsCotucung")]
		[Bindable(true)]
		public string KsCotucung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KsCotucung);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KsCotucung, value);
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x0003B1F8 File Offset: 0x000393F8
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x0003B215 File Offset: 0x00039415
		[Bindable(true)]
		[XmlAttribute("KsPhanphu")]
		public string KsPhanphu
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KsPhanphu);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KsPhanphu, value);
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x0003B228 File Offset: 0x00039428
		// (set) Token: 0x06001119 RID: 4377 RVA: 0x0003B245 File Offset: 0x00039445
		[Bindable(true)]
		[XmlAttribute("TtDienbien")]
		public string TtDienbien
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtDienbien);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtDienbien, value);
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x0003B258 File Offset: 0x00039458
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x0003B275 File Offset: 0x00039475
		[XmlAttribute("TtLoaivong")]
		[Bindable(true)]
		public string TtLoaivong
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtLoaivong);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtLoaivong, value);
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x0003B288 File Offset: 0x00039488
		// (set) Token: 0x0600111D RID: 4381 RVA: 0x0003B2A5 File Offset: 0x000394A5
		[XmlAttribute("TtNuocsx")]
		[Bindable(true)]
		public string TtNuocsx
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtNuocsx);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtNuocsx, value);
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x0003B2B8 File Offset: 0x000394B8
		// (set) Token: 0x0600111F RID: 4383 RVA: 0x0003B2D5 File Offset: 0x000394D5
		[XmlAttribute("TtThuocsaudatvong")]
		[Bindable(true)]
		public string TtThuocsaudatvong
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtThuocsaudatvong);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtThuocsaudatvong, value);
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x0003B2E8 File Offset: 0x000394E8
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x0003B305 File Offset: 0x00039505
		[Bindable(true)]
		[XmlAttribute("TtNhanxettoantrang")]
		public string TtNhanxettoantrang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.TtNhanxettoantrang);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.TtNhanxettoantrang, value);
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x0003B318 File Offset: 0x00039518
		// (set) Token: 0x06001123 RID: 4387 RVA: 0x0003B335 File Offset: 0x00039535
		[XmlAttribute("KlLan1")]
		[Bindable(true)]
		public string KlLan1
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KlLan1);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KlLan1, value);
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x0003B348 File Offset: 0x00039548
		// (set) Token: 0x06001125 RID: 4389 RVA: 0x0003B365 File Offset: 0x00039565
		[Bindable(true)]
		[XmlAttribute("KlLan2")]
		public string KlLan2
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KlLan2);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KlLan2, value);
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x0003B378 File Offset: 0x00039578
		// (set) Token: 0x06001127 RID: 4391 RVA: 0x0003B395 File Offset: 0x00039595
		[XmlAttribute("KlLan3")]
		[Bindable(true)]
		public string KlLan3
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KlLan3);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KlLan3, value);
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x0003B3A8 File Offset: 0x000395A8
		// (set) Token: 0x06001129 RID: 4393 RVA: 0x0003B3C5 File Offset: 0x000395C5
		[XmlAttribute("KlLan4")]
		[Bindable(true)]
		public string KlLan4
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KlLan4);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KlLan4, value);
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x0003B3D8 File Offset: 0x000395D8
		// (set) Token: 0x0600112B RID: 4395 RVA: 0x0003B3F5 File Offset: 0x000395F5
		[Bindable(true)]
		[XmlAttribute("KlNhanxetchung")]
		public string KlNhanxetchung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KlNhanxetchung);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KlNhanxetchung, value);
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x0003B408 File Offset: 0x00039608
		// (set) Token: 0x0600112D RID: 4397 RVA: 0x0003B425 File Offset: 0x00039625
		[XmlAttribute("SolanIn")]
		[Bindable(true)]
		public int? SolanIn
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBaDatdungcu.Columns.SolanIn);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.SolanIn, value);
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x0003B43C File Offset: 0x0003963C
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x0003B459 File Offset: 0x00039659
		[XmlAttribute("NguoiIn")]
		[Bindable(true)]
		public string NguoiIn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.NguoiIn);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NguoiIn, value);
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x0003B46C File Offset: 0x0003966C
		// (set) Token: 0x06001131 RID: 4401 RVA: 0x0003B489 File Offset: 0x00039689
		[XmlAttribute("NgayIn")]
		[Bindable(true)]
		public DateTime? NgayIn
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaDatdungcu.Columns.NgayIn);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.NgayIn, value);
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x0003B4A0 File Offset: 0x000396A0
		// (set) Token: 0x06001133 RID: 4403 RVA: 0x0003B4BD File Offset: 0x000396BD
		[XmlAttribute("KsTucung")]
		[Bindable(true)]
		public string KsTucung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaDatdungcu.Columns.KsTucung);
			}
			set
			{
				base.SetColumnValue(KcbBaDatdungcu.Columns.KsTucung, value);
			}
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0003B4D0 File Offset: 0x000396D0
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, string varSoBenhAn, string varLoaiBenhAn, long? varIdBacsykham, DateTime? varNgayThuchien, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMactao, string varIpMacsua, DateTime? varNgayKham, string varVanHoa, string varNgheNghiep, string varDienThoai, string varDiaChi, string varChongHovaten, string varChongDiachi, string varChongVanhoa, string varChongNghenghiep, string varPkChukykinh, string varPkChukykhongdeu, string varPkLuonghuyet, string varPkBenhphukhoa, string varPkDtriodau, string varPkBpttdadung, string varSkTongsocothai, string varSkDe, string varSkSay, string varSkNao, string varSkHut, string varSkSocontrai, string varSkSocongai, string varSkTuoiconbenhat, string varSkKykinhcuoi, string varTtToanthan, string varTtMach, string varTtCannang, string varTtHuyetap, string varTtNhietdo, string varNkNoikhoa, string varKsAmho, string varKsAmdao, string varKsCotucung, string varKsPhanphu, string varTtDienbien, string varTtLoaivong, string varTtNuocsx, string varTtThuocsaudatvong, string varTtNhanxettoantrang, string varKlLan1, string varKlLan2, string varKlLan3, string varKlLan4, string varKlNhanxetchung, int? varSolanIn, string varNguoiIn, DateTime? varNgayIn, string varKsTucung)
		{
			KcbBaDatdungcu kcbBaDatdungcu = new KcbBaDatdungcu();
			kcbBaDatdungcu.IdBenhnhan = varIdBenhnhan;
			kcbBaDatdungcu.MaLuotkham = varMaLuotkham;
			kcbBaDatdungcu.TenBenhnhan = varTenBenhnhan;
			kcbBaDatdungcu.SoBenhAn = varSoBenhAn;
			kcbBaDatdungcu.LoaiBenhAn = varLoaiBenhAn;
			kcbBaDatdungcu.IdBacsykham = varIdBacsykham;
			kcbBaDatdungcu.NgayThuchien = varNgayThuchien;
			kcbBaDatdungcu.NgayTao = varNgayTao;
			kcbBaDatdungcu.NguoiTao = varNguoiTao;
			kcbBaDatdungcu.NgaySua = varNgaySua;
			kcbBaDatdungcu.NguoiSua = varNguoiSua;
			kcbBaDatdungcu.IpMactao = varIpMactao;
			kcbBaDatdungcu.IpMacsua = varIpMacsua;
			kcbBaDatdungcu.NgayKham = varNgayKham;
			kcbBaDatdungcu.VanHoa = varVanHoa;
			kcbBaDatdungcu.NgheNghiep = varNgheNghiep;
			kcbBaDatdungcu.DienThoai = varDienThoai;
			kcbBaDatdungcu.DiaChi = varDiaChi;
			kcbBaDatdungcu.ChongHovaten = varChongHovaten;
			kcbBaDatdungcu.ChongDiachi = varChongDiachi;
			kcbBaDatdungcu.ChongVanhoa = varChongVanhoa;
			kcbBaDatdungcu.ChongNghenghiep = varChongNghenghiep;
			kcbBaDatdungcu.PkChukykinh = varPkChukykinh;
			kcbBaDatdungcu.PkChukykhongdeu = varPkChukykhongdeu;
			kcbBaDatdungcu.PkLuonghuyet = varPkLuonghuyet;
			kcbBaDatdungcu.PkBenhphukhoa = varPkBenhphukhoa;
			kcbBaDatdungcu.PkDtriodau = varPkDtriodau;
			kcbBaDatdungcu.PkBpttdadung = varPkBpttdadung;
			kcbBaDatdungcu.SkTongsocothai = varSkTongsocothai;
			kcbBaDatdungcu.SkDe = varSkDe;
			kcbBaDatdungcu.SkSay = varSkSay;
			kcbBaDatdungcu.SkNao = varSkNao;
			kcbBaDatdungcu.SkHut = varSkHut;
			kcbBaDatdungcu.SkSocontrai = varSkSocontrai;
			kcbBaDatdungcu.SkSocongai = varSkSocongai;
			kcbBaDatdungcu.SkTuoiconbenhat = varSkTuoiconbenhat;
			kcbBaDatdungcu.SkKykinhcuoi = varSkKykinhcuoi;
			kcbBaDatdungcu.TtToanthan = varTtToanthan;
			kcbBaDatdungcu.TtMach = varTtMach;
			kcbBaDatdungcu.TtCannang = varTtCannang;
			kcbBaDatdungcu.TtHuyetap = varTtHuyetap;
			kcbBaDatdungcu.TtNhietdo = varTtNhietdo;
			kcbBaDatdungcu.NkNoikhoa = varNkNoikhoa;
			kcbBaDatdungcu.KsAmho = varKsAmho;
			kcbBaDatdungcu.KsAmdao = varKsAmdao;
			kcbBaDatdungcu.KsCotucung = varKsCotucung;
			kcbBaDatdungcu.KsPhanphu = varKsPhanphu;
			kcbBaDatdungcu.TtDienbien = varTtDienbien;
			kcbBaDatdungcu.TtLoaivong = varTtLoaivong;
			kcbBaDatdungcu.TtNuocsx = varTtNuocsx;
			kcbBaDatdungcu.TtThuocsaudatvong = varTtThuocsaudatvong;
			kcbBaDatdungcu.TtNhanxettoantrang = varTtNhanxettoantrang;
			kcbBaDatdungcu.KlLan1 = varKlLan1;
			kcbBaDatdungcu.KlLan2 = varKlLan2;
			kcbBaDatdungcu.KlLan3 = varKlLan3;
			kcbBaDatdungcu.KlLan4 = varKlLan4;
			kcbBaDatdungcu.KlNhanxetchung = varKlNhanxetchung;
			kcbBaDatdungcu.SolanIn = varSolanIn;
			kcbBaDatdungcu.NguoiIn = varNguoiIn;
			kcbBaDatdungcu.NgayIn = varNgayIn;
			kcbBaDatdungcu.KsTucung = varKsTucung;
			if (HttpContext.Current != null)
			{
				kcbBaDatdungcu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBaDatdungcu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0003B744 File Offset: 0x00039944
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, string varSoBenhAn, string varLoaiBenhAn, long? varIdBacsykham, DateTime? varNgayThuchien, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMactao, string varIpMacsua, DateTime? varNgayKham, string varVanHoa, string varNgheNghiep, string varDienThoai, string varDiaChi, string varChongHovaten, string varChongDiachi, string varChongVanhoa, string varChongNghenghiep, string varPkChukykinh, string varPkChukykhongdeu, string varPkLuonghuyet, string varPkBenhphukhoa, string varPkDtriodau, string varPkBpttdadung, string varSkTongsocothai, string varSkDe, string varSkSay, string varSkNao, string varSkHut, string varSkSocontrai, string varSkSocongai, string varSkTuoiconbenhat, string varSkKykinhcuoi, string varTtToanthan, string varTtMach, string varTtCannang, string varTtHuyetap, string varTtNhietdo, string varNkNoikhoa, string varKsAmho, string varKsAmdao, string varKsCotucung, string varKsPhanphu, string varTtDienbien, string varTtLoaivong, string varTtNuocsx, string varTtThuocsaudatvong, string varTtNhanxettoantrang, string varKlLan1, string varKlLan2, string varKlLan3, string varKlLan4, string varKlNhanxetchung, int? varSolanIn, string varNguoiIn, DateTime? varNgayIn, string varKsTucung)
		{
			KcbBaDatdungcu kcbBaDatdungcu = new KcbBaDatdungcu();
			kcbBaDatdungcu.Id = varId;
			kcbBaDatdungcu.IdBenhnhan = varIdBenhnhan;
			kcbBaDatdungcu.MaLuotkham = varMaLuotkham;
			kcbBaDatdungcu.TenBenhnhan = varTenBenhnhan;
			kcbBaDatdungcu.SoBenhAn = varSoBenhAn;
			kcbBaDatdungcu.LoaiBenhAn = varLoaiBenhAn;
			kcbBaDatdungcu.IdBacsykham = varIdBacsykham;
			kcbBaDatdungcu.NgayThuchien = varNgayThuchien;
			kcbBaDatdungcu.NgayTao = varNgayTao;
			kcbBaDatdungcu.NguoiTao = varNguoiTao;
			kcbBaDatdungcu.NgaySua = varNgaySua;
			kcbBaDatdungcu.NguoiSua = varNguoiSua;
			kcbBaDatdungcu.IpMactao = varIpMactao;
			kcbBaDatdungcu.IpMacsua = varIpMacsua;
			kcbBaDatdungcu.NgayKham = varNgayKham;
			kcbBaDatdungcu.VanHoa = varVanHoa;
			kcbBaDatdungcu.NgheNghiep = varNgheNghiep;
			kcbBaDatdungcu.DienThoai = varDienThoai;
			kcbBaDatdungcu.DiaChi = varDiaChi;
			kcbBaDatdungcu.ChongHovaten = varChongHovaten;
			kcbBaDatdungcu.ChongDiachi = varChongDiachi;
			kcbBaDatdungcu.ChongVanhoa = varChongVanhoa;
			kcbBaDatdungcu.ChongNghenghiep = varChongNghenghiep;
			kcbBaDatdungcu.PkChukykinh = varPkChukykinh;
			kcbBaDatdungcu.PkChukykhongdeu = varPkChukykhongdeu;
			kcbBaDatdungcu.PkLuonghuyet = varPkLuonghuyet;
			kcbBaDatdungcu.PkBenhphukhoa = varPkBenhphukhoa;
			kcbBaDatdungcu.PkDtriodau = varPkDtriodau;
			kcbBaDatdungcu.PkBpttdadung = varPkBpttdadung;
			kcbBaDatdungcu.SkTongsocothai = varSkTongsocothai;
			kcbBaDatdungcu.SkDe = varSkDe;
			kcbBaDatdungcu.SkSay = varSkSay;
			kcbBaDatdungcu.SkNao = varSkNao;
			kcbBaDatdungcu.SkHut = varSkHut;
			kcbBaDatdungcu.SkSocontrai = varSkSocontrai;
			kcbBaDatdungcu.SkSocongai = varSkSocongai;
			kcbBaDatdungcu.SkTuoiconbenhat = varSkTuoiconbenhat;
			kcbBaDatdungcu.SkKykinhcuoi = varSkKykinhcuoi;
			kcbBaDatdungcu.TtToanthan = varTtToanthan;
			kcbBaDatdungcu.TtMach = varTtMach;
			kcbBaDatdungcu.TtCannang = varTtCannang;
			kcbBaDatdungcu.TtHuyetap = varTtHuyetap;
			kcbBaDatdungcu.TtNhietdo = varTtNhietdo;
			kcbBaDatdungcu.NkNoikhoa = varNkNoikhoa;
			kcbBaDatdungcu.KsAmho = varKsAmho;
			kcbBaDatdungcu.KsAmdao = varKsAmdao;
			kcbBaDatdungcu.KsCotucung = varKsCotucung;
			kcbBaDatdungcu.KsPhanphu = varKsPhanphu;
			kcbBaDatdungcu.TtDienbien = varTtDienbien;
			kcbBaDatdungcu.TtLoaivong = varTtLoaivong;
			kcbBaDatdungcu.TtNuocsx = varTtNuocsx;
			kcbBaDatdungcu.TtThuocsaudatvong = varTtThuocsaudatvong;
			kcbBaDatdungcu.TtNhanxettoantrang = varTtNhanxettoantrang;
			kcbBaDatdungcu.KlLan1 = varKlLan1;
			kcbBaDatdungcu.KlLan2 = varKlLan2;
			kcbBaDatdungcu.KlLan3 = varKlLan3;
			kcbBaDatdungcu.KlLan4 = varKlLan4;
			kcbBaDatdungcu.KlNhanxetchung = varKlNhanxetchung;
			kcbBaDatdungcu.SolanIn = varSolanIn;
			kcbBaDatdungcu.NguoiIn = varNguoiIn;
			kcbBaDatdungcu.NgayIn = varNgayIn;
			kcbBaDatdungcu.KsTucung = varKsTucung;
			kcbBaDatdungcu.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbBaDatdungcu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBaDatdungcu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x0003B9CC File Offset: 0x00039BCC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[0];
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x0003B9F0 File Offset: 0x00039BF0
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[1];
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x0003BA14 File Offset: 0x00039C14
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[2];
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x0003BA38 File Offset: 0x00039C38
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[3];
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x0003BA5C File Offset: 0x00039C5C
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[4];
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x0003BA80 File Offset: 0x00039C80
		public static TableSchema.TableColumn LoaiBenhAnColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[5];
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x0003BAA4 File Offset: 0x00039CA4
		public static TableSchema.TableColumn IdBacsykhamColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[6];
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x0003BAC8 File Offset: 0x00039CC8
		public static TableSchema.TableColumn NgayThuchienColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[7];
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x0003BAEC File Offset: 0x00039CEC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[8];
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x0003BB10 File Offset: 0x00039D10
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[9];
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x0003BB34 File Offset: 0x00039D34
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[10];
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x0003BB58 File Offset: 0x00039D58
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[11];
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x0003BB7C File Offset: 0x00039D7C
		public static TableSchema.TableColumn IpMactaoColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[12];
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x0003BBA0 File Offset: 0x00039DA0
		public static TableSchema.TableColumn IpMacsuaColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[13];
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0003BBC4 File Offset: 0x00039DC4
		public static TableSchema.TableColumn NgayKhamColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[14];
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x0003BBE8 File Offset: 0x00039DE8
		public static TableSchema.TableColumn VanHoaColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[15];
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0003BC0C File Offset: 0x00039E0C
		public static TableSchema.TableColumn NgheNghiepColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[16];
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0003BC30 File Offset: 0x00039E30
		public static TableSchema.TableColumn DienThoaiColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[17];
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0003BC54 File Offset: 0x00039E54
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[18];
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0003BC78 File Offset: 0x00039E78
		public static TableSchema.TableColumn ChongHovatenColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[19];
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x0003BC9C File Offset: 0x00039E9C
		public static TableSchema.TableColumn ChongDiachiColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[20];
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0003BCC0 File Offset: 0x00039EC0
		public static TableSchema.TableColumn ChongVanhoaColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[21];
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x0003BCE4 File Offset: 0x00039EE4
		public static TableSchema.TableColumn ChongNghenghiepColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[22];
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x0600114D RID: 4429 RVA: 0x0003BD08 File Offset: 0x00039F08
		public static TableSchema.TableColumn PkChukykinhColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[23];
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x0600114E RID: 4430 RVA: 0x0003BD2C File Offset: 0x00039F2C
		public static TableSchema.TableColumn PkChukykhongdeuColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[24];
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0003BD50 File Offset: 0x00039F50
		public static TableSchema.TableColumn PkLuonghuyetColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[25];
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x0003BD74 File Offset: 0x00039F74
		public static TableSchema.TableColumn PkBenhphukhoaColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[26];
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0003BD98 File Offset: 0x00039F98
		public static TableSchema.TableColumn PkDtriodauColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[27];
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x0003BDBC File Offset: 0x00039FBC
		public static TableSchema.TableColumn PkBpttdadungColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[28];
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0003BDE0 File Offset: 0x00039FE0
		public static TableSchema.TableColumn SkTongsocothaiColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[29];
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x0003BE04 File Offset: 0x0003A004
		public static TableSchema.TableColumn SkDeColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[30];
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0003BE28 File Offset: 0x0003A028
		public static TableSchema.TableColumn SkSayColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[31];
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x0003BE4C File Offset: 0x0003A04C
		public static TableSchema.TableColumn SkNaoColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[32];
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x0003BE70 File Offset: 0x0003A070
		public static TableSchema.TableColumn SkHutColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[33];
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x0003BE94 File Offset: 0x0003A094
		public static TableSchema.TableColumn SkSocontraiColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[34];
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x0003BEB8 File Offset: 0x0003A0B8
		public static TableSchema.TableColumn SkSocongaiColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[35];
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x0003BEDC File Offset: 0x0003A0DC
		public static TableSchema.TableColumn SkTuoiconbenhatColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[36];
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x0003BF00 File Offset: 0x0003A100
		public static TableSchema.TableColumn SkKykinhcuoiColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[37];
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x0003BF24 File Offset: 0x0003A124
		public static TableSchema.TableColumn TtToanthanColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[38];
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x0003BF48 File Offset: 0x0003A148
		public static TableSchema.TableColumn TtMachColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[39];
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x0003BF6C File Offset: 0x0003A16C
		public static TableSchema.TableColumn TtCannangColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[40];
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x0003BF90 File Offset: 0x0003A190
		public static TableSchema.TableColumn TtHuyetapColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[41];
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x0003BFB4 File Offset: 0x0003A1B4
		public static TableSchema.TableColumn TtNhietdoColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[42];
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x0003BFD8 File Offset: 0x0003A1D8
		public static TableSchema.TableColumn NkNoikhoaColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[43];
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x0003BFFC File Offset: 0x0003A1FC
		public static TableSchema.TableColumn KsAmhoColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[44];
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x0003C020 File Offset: 0x0003A220
		public static TableSchema.TableColumn KsAmdaoColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[45];
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x0003C044 File Offset: 0x0003A244
		public static TableSchema.TableColumn KsCotucungColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[46];
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x0003C068 File Offset: 0x0003A268
		public static TableSchema.TableColumn KsPhanphuColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[47];
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x0003C08C File Offset: 0x0003A28C
		public static TableSchema.TableColumn TtDienbienColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[48];
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x0003C0B0 File Offset: 0x0003A2B0
		public static TableSchema.TableColumn TtLoaivongColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[49];
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x0003C0D4 File Offset: 0x0003A2D4
		public static TableSchema.TableColumn TtNuocsxColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[50];
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x0003C0F8 File Offset: 0x0003A2F8
		public static TableSchema.TableColumn TtThuocsaudatvongColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[51];
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x0003C11C File Offset: 0x0003A31C
		public static TableSchema.TableColumn TtNhanxettoantrangColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[52];
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0003C140 File Offset: 0x0003A340
		public static TableSchema.TableColumn KlLan1Column
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[53];
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x0003C164 File Offset: 0x0003A364
		public static TableSchema.TableColumn KlLan2Column
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[54];
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x0003C188 File Offset: 0x0003A388
		public static TableSchema.TableColumn KlLan3Column
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[55];
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x0003C1AC File Offset: 0x0003A3AC
		public static TableSchema.TableColumn KlLan4Column
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[56];
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x0003C1D0 File Offset: 0x0003A3D0
		public static TableSchema.TableColumn KlNhanxetchungColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[57];
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x0003C1F4 File Offset: 0x0003A3F4
		public static TableSchema.TableColumn SolanInColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[58];
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x0003C218 File Offset: 0x0003A418
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[59];
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x0003C23C File Offset: 0x0003A43C
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[60];
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x0003C260 File Offset: 0x0003A460
		public static TableSchema.TableColumn KsTucungColumn
		{
			get
			{
				return KcbBaDatdungcu.Schema.Columns[61];
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0003C284 File Offset: 0x0003A484
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x0003C29C File Offset: 0x0003A49C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0003C2B4 File Offset: 0x0003A4B4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0003C2BC File Offset: 0x0003A4BC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x0003C2C5 File Offset: 0x0003A4C5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0003C2CE File Offset: 0x0003A4CE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x0003C2D8 File Offset: 0x0003A4D8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x0003C2F0 File Offset: 0x0003A4F0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0003C308 File Offset: 0x0003A508
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x0003C320 File Offset: 0x0003A520
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x0003C338 File Offset: 0x0003A538
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x0003C350 File Offset: 0x0003A550
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0003C367 File Offset: 0x0003A567
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x0003C36F File Offset: 0x0003A56F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x0003C377 File Offset: 0x0003A577
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x0003C380 File Offset: 0x0003A580
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x0003C398 File Offset: 0x0003A598
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x0003C3B0 File Offset: 0x0003A5B0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x0003C3C8 File Offset: 0x0003A5C8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x0003C3DF File Offset: 0x0003A5DF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x0003C3EC File Offset: 0x0003A5EC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x0003C404 File Offset: 0x0003A604
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x0003C41C File Offset: 0x0003A61C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x0003C434 File Offset: 0x0003A634
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x0003C44C File Offset: 0x0003A64C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x0003C464 File Offset: 0x0003A664
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x0003C470 File Offset: 0x0003A670
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x0003C487 File Offset: 0x0003A687
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x0003C490 File Offset: 0x0003A690
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x0003C49C File Offset: 0x0003A69C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x0003C4B3 File Offset: 0x0003A6B3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x0003C4BB File Offset: 0x0003A6BB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x0003C4C3 File Offset: 0x0003A6C3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x0003C4CC File Offset: 0x0003A6CC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x0003C4E3 File Offset: 0x0003A6E3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x0003C4EC File Offset: 0x0003A6EC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x0003C503 File Offset: 0x0003A703
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x0003C50C File Offset: 0x0003A70C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0003C524 File Offset: 0x0003A724
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x0003C53C File Offset: 0x0003A73C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000A4 RID: 164
		public struct Columns
		{
			// Token: 0x04000355 RID: 853
			public static string Id = "Id";

			// Token: 0x04000356 RID: 854
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000357 RID: 855
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000358 RID: 856
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000359 RID: 857
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x0400035A RID: 858
			public static string LoaiBenhAn = "loai_benh_an";

			// Token: 0x0400035B RID: 859
			public static string IdBacsykham = "id_bacsykham";

			// Token: 0x0400035C RID: 860
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x0400035D RID: 861
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400035E RID: 862
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400035F RID: 863
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000360 RID: 864
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000361 RID: 865
			public static string IpMactao = "ip_mactao";

			// Token: 0x04000362 RID: 866
			public static string IpMacsua = "ip_macsua";

			// Token: 0x04000363 RID: 867
			public static string NgayKham = "ngay_kham";

			// Token: 0x04000364 RID: 868
			public static string VanHoa = "van_hoa";

			// Token: 0x04000365 RID: 869
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x04000366 RID: 870
			public static string DienThoai = "dien_thoai";

			// Token: 0x04000367 RID: 871
			public static string DiaChi = "dia_chi";

			// Token: 0x04000368 RID: 872
			public static string ChongHovaten = "chong_hovaten";

			// Token: 0x04000369 RID: 873
			public static string ChongDiachi = "chong_diachi";

			// Token: 0x0400036A RID: 874
			public static string ChongVanhoa = "chong_vanhoa";

			// Token: 0x0400036B RID: 875
			public static string ChongNghenghiep = "chong_nghenghiep";

			// Token: 0x0400036C RID: 876
			public static string PkChukykinh = "pk_chukykinh";

			// Token: 0x0400036D RID: 877
			public static string PkChukykhongdeu = "pk_chukykhongdeu";

			// Token: 0x0400036E RID: 878
			public static string PkLuonghuyet = "pk_luonghuyet";

			// Token: 0x0400036F RID: 879
			public static string PkBenhphukhoa = "pk_benhphukhoa";

			// Token: 0x04000370 RID: 880
			public static string PkDtriodau = "pk_dtriodau";

			// Token: 0x04000371 RID: 881
			public static string PkBpttdadung = "pk_bpttdadung";

			// Token: 0x04000372 RID: 882
			public static string SkTongsocothai = "sk_tongsocothai";

			// Token: 0x04000373 RID: 883
			public static string SkDe = "sk_de";

			// Token: 0x04000374 RID: 884
			public static string SkSay = "sk_say";

			// Token: 0x04000375 RID: 885
			public static string SkNao = "sk_nao";

			// Token: 0x04000376 RID: 886
			public static string SkHut = "sk_hut";

			// Token: 0x04000377 RID: 887
			public static string SkSocontrai = "sk_socontrai";

			// Token: 0x04000378 RID: 888
			public static string SkSocongai = "sk_socongai";

			// Token: 0x04000379 RID: 889
			public static string SkTuoiconbenhat = "sk_tuoiconbenhat";

			// Token: 0x0400037A RID: 890
			public static string SkKykinhcuoi = "sk_kykinhcuoi";

			// Token: 0x0400037B RID: 891
			public static string TtToanthan = "tt_toanthan";

			// Token: 0x0400037C RID: 892
			public static string TtMach = "tt_mach";

			// Token: 0x0400037D RID: 893
			public static string TtCannang = "tt_cannang";

			// Token: 0x0400037E RID: 894
			public static string TtHuyetap = "tt_huyetap";

			// Token: 0x0400037F RID: 895
			public static string TtNhietdo = "tt_nhietdo";

			// Token: 0x04000380 RID: 896
			public static string NkNoikhoa = "nk_noikhoa";

			// Token: 0x04000381 RID: 897
			public static string KsAmho = "ks_amho";

			// Token: 0x04000382 RID: 898
			public static string KsAmdao = "ks_amdao";

			// Token: 0x04000383 RID: 899
			public static string KsCotucung = "ks_cotucung";

			// Token: 0x04000384 RID: 900
			public static string KsPhanphu = "ks_phanphu";

			// Token: 0x04000385 RID: 901
			public static string TtDienbien = "tt_dienbien";

			// Token: 0x04000386 RID: 902
			public static string TtLoaivong = "tt_loaivong";

			// Token: 0x04000387 RID: 903
			public static string TtNuocsx = "tt_nuocsx";

			// Token: 0x04000388 RID: 904
			public static string TtThuocsaudatvong = "tt_thuocsaudatvong";

			// Token: 0x04000389 RID: 905
			public static string TtNhanxettoantrang = "tt_nhanxettoantrang";

			// Token: 0x0400038A RID: 906
			public static string KlLan1 = "kl_lan1";

			// Token: 0x0400038B RID: 907
			public static string KlLan2 = "kl_lan2";

			// Token: 0x0400038C RID: 908
			public static string KlLan3 = "kl_lan3";

			// Token: 0x0400038D RID: 909
			public static string KlLan4 = "kl_lan4";

			// Token: 0x0400038E RID: 910
			public static string KlNhanxetchung = "kl_nhanxetchung";

			// Token: 0x0400038F RID: 911
			public static string SolanIn = "solan_in";

			// Token: 0x04000390 RID: 912
			public static string NguoiIn = "nguoi_in";

			// Token: 0x04000391 RID: 913
			public static string NgayIn = "ngay_in";

			// Token: 0x04000392 RID: 914
			public static string KsTucung = "ks_tucung";
		}
	}
}
