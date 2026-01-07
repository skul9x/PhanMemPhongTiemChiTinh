using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A7 RID: 167
	[Serializable]
	public class KcbBaThaoquecay : ActiveRecord<KcbBaThaoquecay>, IActiveRecord, IRecordBase
	{
		// Token: 0x060011A8 RID: 4520 RVA: 0x0003CEC8 File Offset: 0x0003B0C8
		public KcbBaThaoquecay()
		{
			KcbBaThaoquecay.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0003CEE7 File Offset: 0x0003B0E7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0003CEF4 File Offset: 0x0003B0F4
		public KcbBaThaoquecay(bool useDatabaseDefaults)
		{
			KcbBaThaoquecay.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0003CF26 File Offset: 0x0003B126
		public KcbBaThaoquecay(object keyID)
		{
			KcbBaThaoquecay.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0003CF46 File Offset: 0x0003B146
		public KcbBaThaoquecay(string columnName, object columnValue)
		{
			KcbBaThaoquecay.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0003CF67 File Offset: 0x0003B167
		protected static void SetSQLProps()
		{
			KcbBaThaoquecay.GetTableSchema();
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x0003CF70 File Offset: 0x0003B170
		public static Query CreateQuery()
		{
			return new Query(KcbBaThaoquecay.Schema);
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x0003CF8C File Offset: 0x0003B18C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbBaThaoquecay>.BaseSchema == null)
				{
					KcbBaThaoquecay.SetSQLProps();
				}
				return RecordBase<KcbBaThaoquecay>.BaseSchema;
			}
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x0003CFB8 File Offset: 0x0003B1B8
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbBaThaoquecay>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_ba_thaoquecay", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.IsNullable = true;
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
				tableColumn3.IsNullable = true;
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
				tableColumn5.ColumnName = "so_benh_an";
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
				tableColumn6.ColumnName = "loai_benh_an";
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
				tableColumn13.MaxLength = 30;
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
				tableColumn14.MaxLength = 30;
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
				tableColumn24.ColumnName = "sk_solanmangthai";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 20;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "sk_solansaythai";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 20;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "sk_solannaohut";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 20;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "sk_solande";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 20;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "sk_socontrai";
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
				tableColumn29.ColumnName = "sk_socongai";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 20;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "sk_lancothaigannhat";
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
				tableColumn31.ColumnName = "pk_ngaykkc";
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
				tableColumn32.ColumnName = "pk_tinhtrangkinh";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 100;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "pk_benhphukhoakhac";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 100;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "bt_benhphukhoa";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 100;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "bt_thuocdadtribenh";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 255;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "bt_diungthuoc";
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
				tableColumn37.ColumnName = "bt_thuocdadtridiung";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 255;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "bt_benhnoikhoa";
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
				tableColumn39.ColumnName = "ktt_cannang";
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
				tableColumn40.ColumnName = "ktt_huyetap";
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
				tableColumn41.ColumnName = "ktt_tim";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 255;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "ktt_phoi";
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
				tableColumn43.ColumnName = "ktt_tieuhoa";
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
				tableColumn44.ColumnName = "kh_bpttdadung";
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
				tableColumn45.ColumnName = "kh_bpttdangdung";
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
				tableColumn46.ColumnName = "xn_sieuam";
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
				tableColumn47.ColumnName = "xn_huyethoc";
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
				tableColumn48.ColumnName = "xn_sinhhoa";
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
				tableColumn49.ColumnName = "xn_nuoctieu";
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
				tableColumn50.ColumnName = "ld_quehethan";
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
				tableColumn51.ColumnName = "ld_tacdungphu";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 20;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "ld_khac";
				tableColumn52.DataType = DbType.String;
				tableColumn52.MaxLength = 20;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				tableColumn52.DefaultSetting = "";
				tableColumn52.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "qtc_ngaycay";
				tableColumn53.DataType = DbType.DateTime;
				tableColumn53.MaxLength = 0;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "qtc_nguoicay";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 50;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "qtc_vitricay";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 50;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "quatrinhthao";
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
				tableColumn57.ColumnName = "xutri";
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
				tableColumn58.ColumnName = "tinhtrang_sauthao";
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
				tableColumn62.ColumnName = "ktt_mach";
				tableColumn62.DataType = DbType.String;
				tableColumn62.MaxLength = 20;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				tableColumn62.DefaultSetting = "";
				tableColumn62.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "khh_bienphap_dadung";
				tableColumn63.DataType = DbType.String;
				tableColumn63.MaxLength = 100;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				tableColumn63.DefaultSetting = "";
				tableColumn63.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "khh_bienphap_dangdung";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 100;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				tableColumn64.DefaultSetting = "";
				tableColumn64.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn64);
				RecordBase<KcbBaThaoquecay>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_ba_thaoquecay", table);
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0003EFA8 File Offset: 0x0003D1A8
		// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0003EFC5 File Offset: 0x0003D1C5
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbBaThaoquecay.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.Id, value);
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0003EFDC File Offset: 0x0003D1DC
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x0003EFF9 File Offset: 0x0003D1F9
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long? IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbBaThaoquecay.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x0003F010 File Offset: 0x0003D210
		// (set) Token: 0x060011B6 RID: 4534 RVA: 0x0003F02D File Offset: 0x0003D22D
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0003F040 File Offset: 0x0003D240
		// (set) Token: 0x060011B8 RID: 4536 RVA: 0x0003F05D File Offset: 0x0003D25D
		[XmlAttribute("TenBenhnhan")]
		[Bindable(true)]
		public string TenBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.TenBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.TenBenhnhan, value);
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x0003F070 File Offset: 0x0003D270
		// (set) Token: 0x060011BA RID: 4538 RVA: 0x0003F08D File Offset: 0x0003D28D
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
		public string SoBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.SoBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SoBenhAn, value);
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x0003F0A0 File Offset: 0x0003D2A0
		// (set) Token: 0x060011BC RID: 4540 RVA: 0x0003F0BD File Offset: 0x0003D2BD
		[Bindable(true)]
		[XmlAttribute("LoaiBenhAn")]
		public string LoaiBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.LoaiBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.LoaiBenhAn, value);
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x0003F0D0 File Offset: 0x0003D2D0
		// (set) Token: 0x060011BE RID: 4542 RVA: 0x0003F0ED File Offset: 0x0003D2ED
		[Bindable(true)]
		[XmlAttribute("IdBacsykham")]
		public int? IdBacsykham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBaThaoquecay.Columns.IdBacsykham);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.IdBacsykham, value);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x0003F104 File Offset: 0x0003D304
		// (set) Token: 0x060011C0 RID: 4544 RVA: 0x0003F121 File Offset: 0x0003D321
		[Bindable(true)]
		[XmlAttribute("NgayThuchien")]
		public DateTime? NgayThuchien
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaoquecay.Columns.NgayThuchien);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NgayThuchien, value);
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060011C1 RID: 4545 RVA: 0x0003F138 File Offset: 0x0003D338
		// (set) Token: 0x060011C2 RID: 4546 RVA: 0x0003F155 File Offset: 0x0003D355
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaoquecay.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NgayTao, value);
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x0003F16C File Offset: 0x0003D36C
		// (set) Token: 0x060011C4 RID: 4548 RVA: 0x0003F189 File Offset: 0x0003D389
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x0003F19C File Offset: 0x0003D39C
		// (set) Token: 0x060011C6 RID: 4550 RVA: 0x0003F1B9 File Offset: 0x0003D3B9
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaoquecay.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NgaySua, value);
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x0003F1D0 File Offset: 0x0003D3D0
		// (set) Token: 0x060011C8 RID: 4552 RVA: 0x0003F1ED File Offset: 0x0003D3ED
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060011C9 RID: 4553 RVA: 0x0003F200 File Offset: 0x0003D400
		// (set) Token: 0x060011CA RID: 4554 RVA: 0x0003F21D File Offset: 0x0003D41D
		[XmlAttribute("IpMactao")]
		[Bindable(true)]
		public string IpMactao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.IpMactao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.IpMactao, value);
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060011CB RID: 4555 RVA: 0x0003F230 File Offset: 0x0003D430
		// (set) Token: 0x060011CC RID: 4556 RVA: 0x0003F24D File Offset: 0x0003D44D
		[XmlAttribute("IpMacsua")]
		[Bindable(true)]
		public string IpMacsua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.IpMacsua);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.IpMacsua, value);
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x0003F260 File Offset: 0x0003D460
		// (set) Token: 0x060011CE RID: 4558 RVA: 0x0003F27D File Offset: 0x0003D47D
		[Bindable(true)]
		[XmlAttribute("NgayKham")]
		public DateTime? NgayKham
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaoquecay.Columns.NgayKham);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NgayKham, value);
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x0003F294 File Offset: 0x0003D494
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x0003F2B1 File Offset: 0x0003D4B1
		[XmlAttribute("VanHoa")]
		[Bindable(true)]
		public string VanHoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.VanHoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.VanHoa, value);
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x0003F2C4 File Offset: 0x0003D4C4
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x0003F2E1 File Offset: 0x0003D4E1
		[Bindable(true)]
		[XmlAttribute("NgheNghiep")]
		public string NgheNghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.NgheNghiep);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NgheNghiep, value);
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x0003F2F4 File Offset: 0x0003D4F4
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x0003F311 File Offset: 0x0003D511
		[XmlAttribute("DienThoai")]
		[Bindable(true)]
		public string DienThoai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.DienThoai);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.DienThoai, value);
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x0003F324 File Offset: 0x0003D524
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x0003F341 File Offset: 0x0003D541
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.DiaChi, value);
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x0003F354 File Offset: 0x0003D554
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x0003F371 File Offset: 0x0003D571
		[XmlAttribute("ChongHovaten")]
		[Bindable(true)]
		public string ChongHovaten
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.ChongHovaten);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.ChongHovaten, value);
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x0003F384 File Offset: 0x0003D584
		// (set) Token: 0x060011DA RID: 4570 RVA: 0x0003F3A1 File Offset: 0x0003D5A1
		[Bindable(true)]
		[XmlAttribute("ChongDiachi")]
		public string ChongDiachi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.ChongDiachi);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.ChongDiachi, value);
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x0003F3B4 File Offset: 0x0003D5B4
		// (set) Token: 0x060011DC RID: 4572 RVA: 0x0003F3D1 File Offset: 0x0003D5D1
		[Bindable(true)]
		[XmlAttribute("ChongVanhoa")]
		public string ChongVanhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.ChongVanhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.ChongVanhoa, value);
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x0003F3E4 File Offset: 0x0003D5E4
		// (set) Token: 0x060011DE RID: 4574 RVA: 0x0003F401 File Offset: 0x0003D601
		[Bindable(true)]
		[XmlAttribute("ChongNghenghiep")]
		public string ChongNghenghiep
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.ChongNghenghiep);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.ChongNghenghiep, value);
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x0003F414 File Offset: 0x0003D614
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x0003F431 File Offset: 0x0003D631
		[XmlAttribute("SkSolanmangthai")]
		[Bindable(true)]
		public string SkSolanmangthai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.SkSolanmangthai);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SkSolanmangthai, value);
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x0003F444 File Offset: 0x0003D644
		// (set) Token: 0x060011E2 RID: 4578 RVA: 0x0003F461 File Offset: 0x0003D661
		[Bindable(true)]
		[XmlAttribute("SkSolansaythai")]
		public string SkSolansaythai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.SkSolansaythai);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SkSolansaythai, value);
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x0003F474 File Offset: 0x0003D674
		// (set) Token: 0x060011E4 RID: 4580 RVA: 0x0003F491 File Offset: 0x0003D691
		[Bindable(true)]
		[XmlAttribute("SkSolannaohut")]
		public string SkSolannaohut
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.SkSolannaohut);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SkSolannaohut, value);
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0003F4A4 File Offset: 0x0003D6A4
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x0003F4C1 File Offset: 0x0003D6C1
		[XmlAttribute("SkSolande")]
		[Bindable(true)]
		public string SkSolande
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.SkSolande);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SkSolande, value);
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x0003F4D4 File Offset: 0x0003D6D4
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x0003F4F1 File Offset: 0x0003D6F1
		[Bindable(true)]
		[XmlAttribute("SkSocontrai")]
		public string SkSocontrai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.SkSocontrai);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SkSocontrai, value);
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x0003F504 File Offset: 0x0003D704
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x0003F521 File Offset: 0x0003D721
		[XmlAttribute("SkSocongai")]
		[Bindable(true)]
		public string SkSocongai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.SkSocongai);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SkSocongai, value);
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x0003F534 File Offset: 0x0003D734
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x0003F551 File Offset: 0x0003D751
		[Bindable(true)]
		[XmlAttribute("SkLancothaigannhat")]
		public string SkLancothaigannhat
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.SkLancothaigannhat);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SkLancothaigannhat, value);
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x0003F564 File Offset: 0x0003D764
		// (set) Token: 0x060011EE RID: 4590 RVA: 0x0003F581 File Offset: 0x0003D781
		[XmlAttribute("PkNgaykkc")]
		[Bindable(true)]
		public string PkNgaykkc
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.PkNgaykkc);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.PkNgaykkc, value);
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x0003F594 File Offset: 0x0003D794
		// (set) Token: 0x060011F0 RID: 4592 RVA: 0x0003F5B1 File Offset: 0x0003D7B1
		[Bindable(true)]
		[XmlAttribute("PkTinhtrangkinh")]
		public string PkTinhtrangkinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.PkTinhtrangkinh);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.PkTinhtrangkinh, value);
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x0003F5C4 File Offset: 0x0003D7C4
		// (set) Token: 0x060011F2 RID: 4594 RVA: 0x0003F5E1 File Offset: 0x0003D7E1
		[Bindable(true)]
		[XmlAttribute("PkBenhphukhoakhac")]
		public string PkBenhphukhoakhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.PkBenhphukhoakhac);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.PkBenhphukhoakhac, value);
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x0003F5F4 File Offset: 0x0003D7F4
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x0003F611 File Offset: 0x0003D811
		[XmlAttribute("BtBenhphukhoa")]
		[Bindable(true)]
		public string BtBenhphukhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.BtBenhphukhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.BtBenhphukhoa, value);
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x0003F624 File Offset: 0x0003D824
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x0003F641 File Offset: 0x0003D841
		[XmlAttribute("BtThuocdadtribenh")]
		[Bindable(true)]
		public string BtThuocdadtribenh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.BtThuocdadtribenh);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.BtThuocdadtribenh, value);
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x0003F654 File Offset: 0x0003D854
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x0003F671 File Offset: 0x0003D871
		[Bindable(true)]
		[XmlAttribute("BtDiungthuoc")]
		public string BtDiungthuoc
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.BtDiungthuoc);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.BtDiungthuoc, value);
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x0003F684 File Offset: 0x0003D884
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x0003F6A1 File Offset: 0x0003D8A1
		[Bindable(true)]
		[XmlAttribute("BtThuocdadtridiung")]
		public string BtThuocdadtridiung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.BtThuocdadtridiung);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.BtThuocdadtridiung, value);
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x0003F6B4 File Offset: 0x0003D8B4
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x0003F6D1 File Offset: 0x0003D8D1
		[XmlAttribute("BtBenhnoikhoa")]
		[Bindable(true)]
		public string BtBenhnoikhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.BtBenhnoikhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.BtBenhnoikhoa, value);
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x0003F6E4 File Offset: 0x0003D8E4
		// (set) Token: 0x060011FE RID: 4606 RVA: 0x0003F701 File Offset: 0x0003D901
		[XmlAttribute("KttCannang")]
		[Bindable(true)]
		public string KttCannang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KttCannang);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KttCannang, value);
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x0003F714 File Offset: 0x0003D914
		// (set) Token: 0x06001200 RID: 4608 RVA: 0x0003F731 File Offset: 0x0003D931
		[XmlAttribute("KttHuyetap")]
		[Bindable(true)]
		public string KttHuyetap
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KttHuyetap);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KttHuyetap, value);
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x0003F744 File Offset: 0x0003D944
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x0003F761 File Offset: 0x0003D961
		[Bindable(true)]
		[XmlAttribute("KttTim")]
		public string KttTim
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KttTim);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KttTim, value);
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x0003F774 File Offset: 0x0003D974
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x0003F791 File Offset: 0x0003D991
		[XmlAttribute("KttPhoi")]
		[Bindable(true)]
		public string KttPhoi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KttPhoi);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KttPhoi, value);
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x0003F7A4 File Offset: 0x0003D9A4
		// (set) Token: 0x06001206 RID: 4614 RVA: 0x0003F7C1 File Offset: 0x0003D9C1
		[XmlAttribute("KttTieuhoa")]
		[Bindable(true)]
		public string KttTieuhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KttTieuhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KttTieuhoa, value);
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x0003F7D4 File Offset: 0x0003D9D4
		// (set) Token: 0x06001208 RID: 4616 RVA: 0x0003F7F1 File Offset: 0x0003D9F1
		[Bindable(true)]
		[XmlAttribute("KhBpttdadung")]
		public string KhBpttdadung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KhBpttdadung);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KhBpttdadung, value);
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x0003F804 File Offset: 0x0003DA04
		// (set) Token: 0x0600120A RID: 4618 RVA: 0x0003F821 File Offset: 0x0003DA21
		[Bindable(true)]
		[XmlAttribute("KhBpttdangdung")]
		public string KhBpttdangdung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KhBpttdangdung);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KhBpttdangdung, value);
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x0600120B RID: 4619 RVA: 0x0003F834 File Offset: 0x0003DA34
		// (set) Token: 0x0600120C RID: 4620 RVA: 0x0003F851 File Offset: 0x0003DA51
		[Bindable(true)]
		[XmlAttribute("XnSieuam")]
		public string XnSieuam
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.XnSieuam);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.XnSieuam, value);
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x0003F864 File Offset: 0x0003DA64
		// (set) Token: 0x0600120E RID: 4622 RVA: 0x0003F881 File Offset: 0x0003DA81
		[Bindable(true)]
		[XmlAttribute("XnHuyethoc")]
		public string XnHuyethoc
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.XnHuyethoc);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.XnHuyethoc, value);
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x0003F894 File Offset: 0x0003DA94
		// (set) Token: 0x06001210 RID: 4624 RVA: 0x0003F8B1 File Offset: 0x0003DAB1
		[Bindable(true)]
		[XmlAttribute("XnSinhhoa")]
		public string XnSinhhoa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.XnSinhhoa);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.XnSinhhoa, value);
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x0003F8C4 File Offset: 0x0003DAC4
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x0003F8E1 File Offset: 0x0003DAE1
		[XmlAttribute("XnNuoctieu")]
		[Bindable(true)]
		public string XnNuoctieu
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.XnNuoctieu);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.XnNuoctieu, value);
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x0003F8F4 File Offset: 0x0003DAF4
		// (set) Token: 0x06001214 RID: 4628 RVA: 0x0003F911 File Offset: 0x0003DB11
		[XmlAttribute("LdQuehethan")]
		[Bindable(true)]
		public string LdQuehethan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.LdQuehethan);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.LdQuehethan, value);
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x0003F924 File Offset: 0x0003DB24
		// (set) Token: 0x06001216 RID: 4630 RVA: 0x0003F941 File Offset: 0x0003DB41
		[Bindable(true)]
		[XmlAttribute("LdTacdungphu")]
		public string LdTacdungphu
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.LdTacdungphu);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.LdTacdungphu, value);
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x0003F954 File Offset: 0x0003DB54
		// (set) Token: 0x06001218 RID: 4632 RVA: 0x0003F971 File Offset: 0x0003DB71
		[XmlAttribute("LdKhac")]
		[Bindable(true)]
		public string LdKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.LdKhac);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.LdKhac, value);
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x0003F984 File Offset: 0x0003DB84
		// (set) Token: 0x0600121A RID: 4634 RVA: 0x0003F9A1 File Offset: 0x0003DBA1
		[Bindable(true)]
		[XmlAttribute("QtcNgaycay")]
		public DateTime? QtcNgaycay
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaoquecay.Columns.QtcNgaycay);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.QtcNgaycay, value);
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x0003F9B8 File Offset: 0x0003DBB8
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x0003F9D5 File Offset: 0x0003DBD5
		[XmlAttribute("QtcNguoicay")]
		[Bindable(true)]
		public string QtcNguoicay
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.QtcNguoicay);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.QtcNguoicay, value);
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x0003F9E8 File Offset: 0x0003DBE8
		// (set) Token: 0x0600121E RID: 4638 RVA: 0x0003FA05 File Offset: 0x0003DC05
		[Bindable(true)]
		[XmlAttribute("QtcVitricay")]
		public string QtcVitricay
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.QtcVitricay);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.QtcVitricay, value);
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x0003FA18 File Offset: 0x0003DC18
		// (set) Token: 0x06001220 RID: 4640 RVA: 0x0003FA35 File Offset: 0x0003DC35
		[XmlAttribute("Quatrinhthao")]
		[Bindable(true)]
		public string Quatrinhthao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.Quatrinhthao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.Quatrinhthao, value);
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x0003FA48 File Offset: 0x0003DC48
		// (set) Token: 0x06001222 RID: 4642 RVA: 0x0003FA65 File Offset: 0x0003DC65
		[XmlAttribute("Xutri")]
		[Bindable(true)]
		public string Xutri
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.Xutri);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.Xutri, value);
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x0003FA78 File Offset: 0x0003DC78
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x0003FA95 File Offset: 0x0003DC95
		[Bindable(true)]
		[XmlAttribute("TinhtrangSauthao")]
		public string TinhtrangSauthao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.TinhtrangSauthao);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.TinhtrangSauthao, value);
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x0003FAA8 File Offset: 0x0003DCA8
		// (set) Token: 0x06001226 RID: 4646 RVA: 0x0003FAC5 File Offset: 0x0003DCC5
		[XmlAttribute("SolanIn")]
		[Bindable(true)]
		public int? SolanIn
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBaThaoquecay.Columns.SolanIn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.SolanIn, value);
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x0003FADC File Offset: 0x0003DCDC
		// (set) Token: 0x06001228 RID: 4648 RVA: 0x0003FAF9 File Offset: 0x0003DCF9
		[Bindable(true)]
		[XmlAttribute("NguoiIn")]
		public string NguoiIn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.NguoiIn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NguoiIn, value);
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x0003FB0C File Offset: 0x0003DD0C
		// (set) Token: 0x0600122A RID: 4650 RVA: 0x0003FB29 File Offset: 0x0003DD29
		[Bindable(true)]
		[XmlAttribute("NgayIn")]
		public DateTime? NgayIn
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBaThaoquecay.Columns.NgayIn);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.NgayIn, value);
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x0003FB40 File Offset: 0x0003DD40
		// (set) Token: 0x0600122C RID: 4652 RVA: 0x0003FB5D File Offset: 0x0003DD5D
		[XmlAttribute("KttMach")]
		[Bindable(true)]
		public string KttMach
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KttMach);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KttMach, value);
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x0003FB70 File Offset: 0x0003DD70
		// (set) Token: 0x0600122E RID: 4654 RVA: 0x0003FB8D File Offset: 0x0003DD8D
		[Bindable(true)]
		[XmlAttribute("KhhBienphapDadung")]
		public string KhhBienphapDadung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KhhBienphapDadung);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KhhBienphapDadung, value);
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x0003FBA0 File Offset: 0x0003DDA0
		// (set) Token: 0x06001230 RID: 4656 RVA: 0x0003FBBD File Offset: 0x0003DDBD
		[XmlAttribute("KhhBienphapDangdung")]
		[Bindable(true)]
		public string KhhBienphapDangdung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBaThaoquecay.Columns.KhhBienphapDangdung);
			}
			set
			{
				base.SetColumnValue(KcbBaThaoquecay.Columns.KhhBienphapDangdung, value);
			}
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x0003FBD0 File Offset: 0x0003DDD0
		public static void Insert(long? varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, string varSoBenhAn, string varLoaiBenhAn, int? varIdBacsykham, DateTime? varNgayThuchien, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMactao, string varIpMacsua, DateTime? varNgayKham, string varVanHoa, string varNgheNghiep, string varDienThoai, string varDiaChi, string varChongHovaten, string varChongDiachi, string varChongVanhoa, string varChongNghenghiep, string varSkSolanmangthai, string varSkSolansaythai, string varSkSolannaohut, string varSkSolande, string varSkSocontrai, string varSkSocongai, string varSkLancothaigannhat, string varPkNgaykkc, string varPkTinhtrangkinh, string varPkBenhphukhoakhac, string varBtBenhphukhoa, string varBtThuocdadtribenh, string varBtDiungthuoc, string varBtThuocdadtridiung, string varBtBenhnoikhoa, string varKttCannang, string varKttHuyetap, string varKttTim, string varKttPhoi, string varKttTieuhoa, string varKhBpttdadung, string varKhBpttdangdung, string varXnSieuam, string varXnHuyethoc, string varXnSinhhoa, string varXnNuoctieu, string varLdQuehethan, string varLdTacdungphu, string varLdKhac, DateTime? varQtcNgaycay, string varQtcNguoicay, string varQtcVitricay, string varQuatrinhthao, string varXutri, string varTinhtrangSauthao, int? varSolanIn, string varNguoiIn, DateTime? varNgayIn, string varKttMach, string varKhhBienphapDadung, string varKhhBienphapDangdung)
		{
			KcbBaThaoquecay kcbBaThaoquecay = new KcbBaThaoquecay();
			kcbBaThaoquecay.IdBenhnhan = varIdBenhnhan;
			kcbBaThaoquecay.MaLuotkham = varMaLuotkham;
			kcbBaThaoquecay.TenBenhnhan = varTenBenhnhan;
			kcbBaThaoquecay.SoBenhAn = varSoBenhAn;
			kcbBaThaoquecay.LoaiBenhAn = varLoaiBenhAn;
			kcbBaThaoquecay.IdBacsykham = varIdBacsykham;
			kcbBaThaoquecay.NgayThuchien = varNgayThuchien;
			kcbBaThaoquecay.NgayTao = varNgayTao;
			kcbBaThaoquecay.NguoiTao = varNguoiTao;
			kcbBaThaoquecay.NgaySua = varNgaySua;
			kcbBaThaoquecay.NguoiSua = varNguoiSua;
			kcbBaThaoquecay.IpMactao = varIpMactao;
			kcbBaThaoquecay.IpMacsua = varIpMacsua;
			kcbBaThaoquecay.NgayKham = varNgayKham;
			kcbBaThaoquecay.VanHoa = varVanHoa;
			kcbBaThaoquecay.NgheNghiep = varNgheNghiep;
			kcbBaThaoquecay.DienThoai = varDienThoai;
			kcbBaThaoquecay.DiaChi = varDiaChi;
			kcbBaThaoquecay.ChongHovaten = varChongHovaten;
			kcbBaThaoquecay.ChongDiachi = varChongDiachi;
			kcbBaThaoquecay.ChongVanhoa = varChongVanhoa;
			kcbBaThaoquecay.ChongNghenghiep = varChongNghenghiep;
			kcbBaThaoquecay.SkSolanmangthai = varSkSolanmangthai;
			kcbBaThaoquecay.SkSolansaythai = varSkSolansaythai;
			kcbBaThaoquecay.SkSolannaohut = varSkSolannaohut;
			kcbBaThaoquecay.SkSolande = varSkSolande;
			kcbBaThaoquecay.SkSocontrai = varSkSocontrai;
			kcbBaThaoquecay.SkSocongai = varSkSocongai;
			kcbBaThaoquecay.SkLancothaigannhat = varSkLancothaigannhat;
			kcbBaThaoquecay.PkNgaykkc = varPkNgaykkc;
			kcbBaThaoquecay.PkTinhtrangkinh = varPkTinhtrangkinh;
			kcbBaThaoquecay.PkBenhphukhoakhac = varPkBenhphukhoakhac;
			kcbBaThaoquecay.BtBenhphukhoa = varBtBenhphukhoa;
			kcbBaThaoquecay.BtThuocdadtribenh = varBtThuocdadtribenh;
			kcbBaThaoquecay.BtDiungthuoc = varBtDiungthuoc;
			kcbBaThaoquecay.BtThuocdadtridiung = varBtThuocdadtridiung;
			kcbBaThaoquecay.BtBenhnoikhoa = varBtBenhnoikhoa;
			kcbBaThaoquecay.KttCannang = varKttCannang;
			kcbBaThaoquecay.KttHuyetap = varKttHuyetap;
			kcbBaThaoquecay.KttTim = varKttTim;
			kcbBaThaoquecay.KttPhoi = varKttPhoi;
			kcbBaThaoquecay.KttTieuhoa = varKttTieuhoa;
			kcbBaThaoquecay.KhBpttdadung = varKhBpttdadung;
			kcbBaThaoquecay.KhBpttdangdung = varKhBpttdangdung;
			kcbBaThaoquecay.XnSieuam = varXnSieuam;
			kcbBaThaoquecay.XnHuyethoc = varXnHuyethoc;
			kcbBaThaoquecay.XnSinhhoa = varXnSinhhoa;
			kcbBaThaoquecay.XnNuoctieu = varXnNuoctieu;
			kcbBaThaoquecay.LdQuehethan = varLdQuehethan;
			kcbBaThaoquecay.LdTacdungphu = varLdTacdungphu;
			kcbBaThaoquecay.LdKhac = varLdKhac;
			kcbBaThaoquecay.QtcNgaycay = varQtcNgaycay;
			kcbBaThaoquecay.QtcNguoicay = varQtcNguoicay;
			kcbBaThaoquecay.QtcVitricay = varQtcVitricay;
			kcbBaThaoquecay.Quatrinhthao = varQuatrinhthao;
			kcbBaThaoquecay.Xutri = varXutri;
			kcbBaThaoquecay.TinhtrangSauthao = varTinhtrangSauthao;
			kcbBaThaoquecay.SolanIn = varSolanIn;
			kcbBaThaoquecay.NguoiIn = varNguoiIn;
			kcbBaThaoquecay.NgayIn = varNgayIn;
			kcbBaThaoquecay.KttMach = varKttMach;
			kcbBaThaoquecay.KhhBienphapDadung = varKhhBienphapDadung;
			kcbBaThaoquecay.KhhBienphapDangdung = varKhhBienphapDangdung;
			if (HttpContext.Current != null)
			{
				kcbBaThaoquecay.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBaThaoquecay.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x0003FE58 File Offset: 0x0003E058
		public static void Update(long varId, long? varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, string varSoBenhAn, string varLoaiBenhAn, int? varIdBacsykham, DateTime? varNgayThuchien, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua, string varIpMactao, string varIpMacsua, DateTime? varNgayKham, string varVanHoa, string varNgheNghiep, string varDienThoai, string varDiaChi, string varChongHovaten, string varChongDiachi, string varChongVanhoa, string varChongNghenghiep, string varSkSolanmangthai, string varSkSolansaythai, string varSkSolannaohut, string varSkSolande, string varSkSocontrai, string varSkSocongai, string varSkLancothaigannhat, string varPkNgaykkc, string varPkTinhtrangkinh, string varPkBenhphukhoakhac, string varBtBenhphukhoa, string varBtThuocdadtribenh, string varBtDiungthuoc, string varBtThuocdadtridiung, string varBtBenhnoikhoa, string varKttCannang, string varKttHuyetap, string varKttTim, string varKttPhoi, string varKttTieuhoa, string varKhBpttdadung, string varKhBpttdangdung, string varXnSieuam, string varXnHuyethoc, string varXnSinhhoa, string varXnNuoctieu, string varLdQuehethan, string varLdTacdungphu, string varLdKhac, DateTime? varQtcNgaycay, string varQtcNguoicay, string varQtcVitricay, string varQuatrinhthao, string varXutri, string varTinhtrangSauthao, int? varSolanIn, string varNguoiIn, DateTime? varNgayIn, string varKttMach, string varKhhBienphapDadung, string varKhhBienphapDangdung)
		{
			KcbBaThaoquecay kcbBaThaoquecay = new KcbBaThaoquecay();
			kcbBaThaoquecay.Id = varId;
			kcbBaThaoquecay.IdBenhnhan = varIdBenhnhan;
			kcbBaThaoquecay.MaLuotkham = varMaLuotkham;
			kcbBaThaoquecay.TenBenhnhan = varTenBenhnhan;
			kcbBaThaoquecay.SoBenhAn = varSoBenhAn;
			kcbBaThaoquecay.LoaiBenhAn = varLoaiBenhAn;
			kcbBaThaoquecay.IdBacsykham = varIdBacsykham;
			kcbBaThaoquecay.NgayThuchien = varNgayThuchien;
			kcbBaThaoquecay.NgayTao = varNgayTao;
			kcbBaThaoquecay.NguoiTao = varNguoiTao;
			kcbBaThaoquecay.NgaySua = varNgaySua;
			kcbBaThaoquecay.NguoiSua = varNguoiSua;
			kcbBaThaoquecay.IpMactao = varIpMactao;
			kcbBaThaoquecay.IpMacsua = varIpMacsua;
			kcbBaThaoquecay.NgayKham = varNgayKham;
			kcbBaThaoquecay.VanHoa = varVanHoa;
			kcbBaThaoquecay.NgheNghiep = varNgheNghiep;
			kcbBaThaoquecay.DienThoai = varDienThoai;
			kcbBaThaoquecay.DiaChi = varDiaChi;
			kcbBaThaoquecay.ChongHovaten = varChongHovaten;
			kcbBaThaoquecay.ChongDiachi = varChongDiachi;
			kcbBaThaoquecay.ChongVanhoa = varChongVanhoa;
			kcbBaThaoquecay.ChongNghenghiep = varChongNghenghiep;
			kcbBaThaoquecay.SkSolanmangthai = varSkSolanmangthai;
			kcbBaThaoquecay.SkSolansaythai = varSkSolansaythai;
			kcbBaThaoquecay.SkSolannaohut = varSkSolannaohut;
			kcbBaThaoquecay.SkSolande = varSkSolande;
			kcbBaThaoquecay.SkSocontrai = varSkSocontrai;
			kcbBaThaoquecay.SkSocongai = varSkSocongai;
			kcbBaThaoquecay.SkLancothaigannhat = varSkLancothaigannhat;
			kcbBaThaoquecay.PkNgaykkc = varPkNgaykkc;
			kcbBaThaoquecay.PkTinhtrangkinh = varPkTinhtrangkinh;
			kcbBaThaoquecay.PkBenhphukhoakhac = varPkBenhphukhoakhac;
			kcbBaThaoquecay.BtBenhphukhoa = varBtBenhphukhoa;
			kcbBaThaoquecay.BtThuocdadtribenh = varBtThuocdadtribenh;
			kcbBaThaoquecay.BtDiungthuoc = varBtDiungthuoc;
			kcbBaThaoquecay.BtThuocdadtridiung = varBtThuocdadtridiung;
			kcbBaThaoquecay.BtBenhnoikhoa = varBtBenhnoikhoa;
			kcbBaThaoquecay.KttCannang = varKttCannang;
			kcbBaThaoquecay.KttHuyetap = varKttHuyetap;
			kcbBaThaoquecay.KttTim = varKttTim;
			kcbBaThaoquecay.KttPhoi = varKttPhoi;
			kcbBaThaoquecay.KttTieuhoa = varKttTieuhoa;
			kcbBaThaoquecay.KhBpttdadung = varKhBpttdadung;
			kcbBaThaoquecay.KhBpttdangdung = varKhBpttdangdung;
			kcbBaThaoquecay.XnSieuam = varXnSieuam;
			kcbBaThaoquecay.XnHuyethoc = varXnHuyethoc;
			kcbBaThaoquecay.XnSinhhoa = varXnSinhhoa;
			kcbBaThaoquecay.XnNuoctieu = varXnNuoctieu;
			kcbBaThaoquecay.LdQuehethan = varLdQuehethan;
			kcbBaThaoquecay.LdTacdungphu = varLdTacdungphu;
			kcbBaThaoquecay.LdKhac = varLdKhac;
			kcbBaThaoquecay.QtcNgaycay = varQtcNgaycay;
			kcbBaThaoquecay.QtcNguoicay = varQtcNguoicay;
			kcbBaThaoquecay.QtcVitricay = varQtcVitricay;
			kcbBaThaoquecay.Quatrinhthao = varQuatrinhthao;
			kcbBaThaoquecay.Xutri = varXutri;
			kcbBaThaoquecay.TinhtrangSauthao = varTinhtrangSauthao;
			kcbBaThaoquecay.SolanIn = varSolanIn;
			kcbBaThaoquecay.NguoiIn = varNguoiIn;
			kcbBaThaoquecay.NgayIn = varNgayIn;
			kcbBaThaoquecay.KttMach = varKttMach;
			kcbBaThaoquecay.KhhBienphapDadung = varKhhBienphapDadung;
			kcbBaThaoquecay.KhhBienphapDangdung = varKhhBienphapDangdung;
			kcbBaThaoquecay.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbBaThaoquecay.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBaThaoquecay.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x000400F0 File Offset: 0x0003E2F0
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[0];
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001234 RID: 4660 RVA: 0x00040114 File Offset: 0x0003E314
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[1];
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x00040138 File Offset: 0x0003E338
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[2];
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001236 RID: 4662 RVA: 0x0004015C File Offset: 0x0003E35C
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[3];
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x00040180 File Offset: 0x0003E380
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[4];
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x000401A4 File Offset: 0x0003E3A4
		public static TableSchema.TableColumn LoaiBenhAnColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[5];
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x000401C8 File Offset: 0x0003E3C8
		public static TableSchema.TableColumn IdBacsykhamColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[6];
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x000401EC File Offset: 0x0003E3EC
		public static TableSchema.TableColumn NgayThuchienColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[7];
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x00040210 File Offset: 0x0003E410
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[8];
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x00040234 File Offset: 0x0003E434
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[9];
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x00040258 File Offset: 0x0003E458
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[10];
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x0004027C File Offset: 0x0003E47C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[11];
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x000402A0 File Offset: 0x0003E4A0
		public static TableSchema.TableColumn IpMactaoColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[12];
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x000402C4 File Offset: 0x0003E4C4
		public static TableSchema.TableColumn IpMacsuaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[13];
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x000402E8 File Offset: 0x0003E4E8
		public static TableSchema.TableColumn NgayKhamColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[14];
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x0004030C File Offset: 0x0003E50C
		public static TableSchema.TableColumn VanHoaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[15];
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x00040330 File Offset: 0x0003E530
		public static TableSchema.TableColumn NgheNghiepColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[16];
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x00040354 File Offset: 0x0003E554
		public static TableSchema.TableColumn DienThoaiColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[17];
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001245 RID: 4677 RVA: 0x00040378 File Offset: 0x0003E578
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[18];
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x0004039C File Offset: 0x0003E59C
		public static TableSchema.TableColumn ChongHovatenColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[19];
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x000403C0 File Offset: 0x0003E5C0
		public static TableSchema.TableColumn ChongDiachiColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[20];
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x000403E4 File Offset: 0x0003E5E4
		public static TableSchema.TableColumn ChongVanhoaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[21];
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x00040408 File Offset: 0x0003E608
		public static TableSchema.TableColumn ChongNghenghiepColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[22];
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x0004042C File Offset: 0x0003E62C
		public static TableSchema.TableColumn SkSolanmangthaiColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[23];
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x00040450 File Offset: 0x0003E650
		public static TableSchema.TableColumn SkSolansaythaiColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[24];
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00040474 File Offset: 0x0003E674
		public static TableSchema.TableColumn SkSolannaohutColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[25];
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x00040498 File Offset: 0x0003E698
		public static TableSchema.TableColumn SkSolandeColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[26];
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x000404BC File Offset: 0x0003E6BC
		public static TableSchema.TableColumn SkSocontraiColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[27];
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x000404E0 File Offset: 0x0003E6E0
		public static TableSchema.TableColumn SkSocongaiColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[28];
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x00040504 File Offset: 0x0003E704
		public static TableSchema.TableColumn SkLancothaigannhatColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[29];
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x00040528 File Offset: 0x0003E728
		public static TableSchema.TableColumn PkNgaykkcColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[30];
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x0004054C File Offset: 0x0003E74C
		public static TableSchema.TableColumn PkTinhtrangkinhColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[31];
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x00040570 File Offset: 0x0003E770
		public static TableSchema.TableColumn PkBenhphukhoakhacColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[32];
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x00040594 File Offset: 0x0003E794
		public static TableSchema.TableColumn BtBenhphukhoaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[33];
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x000405B8 File Offset: 0x0003E7B8
		public static TableSchema.TableColumn BtThuocdadtribenhColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[34];
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x000405DC File Offset: 0x0003E7DC
		public static TableSchema.TableColumn BtDiungthuocColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[35];
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x00040600 File Offset: 0x0003E800
		public static TableSchema.TableColumn BtThuocdadtridiungColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[36];
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x00040624 File Offset: 0x0003E824
		public static TableSchema.TableColumn BtBenhnoikhoaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[37];
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x00040648 File Offset: 0x0003E848
		public static TableSchema.TableColumn KttCannangColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[38];
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x0004066C File Offset: 0x0003E86C
		public static TableSchema.TableColumn KttHuyetapColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[39];
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x00040690 File Offset: 0x0003E890
		public static TableSchema.TableColumn KttTimColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[40];
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x000406B4 File Offset: 0x0003E8B4
		public static TableSchema.TableColumn KttPhoiColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[41];
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x000406D8 File Offset: 0x0003E8D8
		public static TableSchema.TableColumn KttTieuhoaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[42];
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600125E RID: 4702 RVA: 0x000406FC File Offset: 0x0003E8FC
		public static TableSchema.TableColumn KhBpttdadungColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[43];
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x00040720 File Offset: 0x0003E920
		public static TableSchema.TableColumn KhBpttdangdungColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[44];
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x00040744 File Offset: 0x0003E944
		public static TableSchema.TableColumn XnSieuamColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[45];
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001261 RID: 4705 RVA: 0x00040768 File Offset: 0x0003E968
		public static TableSchema.TableColumn XnHuyethocColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[46];
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x0004078C File Offset: 0x0003E98C
		public static TableSchema.TableColumn XnSinhhoaColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[47];
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x000407B0 File Offset: 0x0003E9B0
		public static TableSchema.TableColumn XnNuoctieuColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[48];
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x000407D4 File Offset: 0x0003E9D4
		public static TableSchema.TableColumn LdQuehethanColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[49];
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x000407F8 File Offset: 0x0003E9F8
		public static TableSchema.TableColumn LdTacdungphuColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[50];
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x0004081C File Offset: 0x0003EA1C
		public static TableSchema.TableColumn LdKhacColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[51];
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x00040840 File Offset: 0x0003EA40
		public static TableSchema.TableColumn QtcNgaycayColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[52];
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x00040864 File Offset: 0x0003EA64
		public static TableSchema.TableColumn QtcNguoicayColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[53];
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x00040888 File Offset: 0x0003EA88
		public static TableSchema.TableColumn QtcVitricayColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[54];
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x000408AC File Offset: 0x0003EAAC
		public static TableSchema.TableColumn QuatrinhthaoColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[55];
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x000408D0 File Offset: 0x0003EAD0
		public static TableSchema.TableColumn XutriColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[56];
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x000408F4 File Offset: 0x0003EAF4
		public static TableSchema.TableColumn TinhtrangSauthaoColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[57];
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x00040918 File Offset: 0x0003EB18
		public static TableSchema.TableColumn SolanInColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[58];
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x0004093C File Offset: 0x0003EB3C
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[59];
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x00040960 File Offset: 0x0003EB60
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[60];
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x00040984 File Offset: 0x0003EB84
		public static TableSchema.TableColumn KttMachColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[61];
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x000409A8 File Offset: 0x0003EBA8
		public static TableSchema.TableColumn KhhBienphapDadungColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[62];
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x000409CC File Offset: 0x0003EBCC
		public static TableSchema.TableColumn KhhBienphapDangdungColumn
		{
			get
			{
				return KcbBaThaoquecay.Schema.Columns[63];
			}
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x000409F0 File Offset: 0x0003EBF0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00040A08 File Offset: 0x0003EC08
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x00040A20 File Offset: 0x0003EC20
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00040A28 File Offset: 0x0003EC28
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00040A31 File Offset: 0x0003EC31
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00040A3A File Offset: 0x0003EC3A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00040A44 File Offset: 0x0003EC44
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00040A5C File Offset: 0x0003EC5C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00040A74 File Offset: 0x0003EC74
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00040A8C File Offset: 0x0003EC8C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00040AA4 File Offset: 0x0003ECA4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00040ABC File Offset: 0x0003ECBC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00040AD3 File Offset: 0x0003ECD3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00040ADB File Offset: 0x0003ECDB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00040AE3 File Offset: 0x0003ECE3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00040AEC File Offset: 0x0003ECEC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00040B04 File Offset: 0x0003ED04
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00040B1C File Offset: 0x0003ED1C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00040B34 File Offset: 0x0003ED34
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00040B4B File Offset: 0x0003ED4B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x00040B58 File Offset: 0x0003ED58
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00040B70 File Offset: 0x0003ED70
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00040B88 File Offset: 0x0003ED88
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00040BA0 File Offset: 0x0003EDA0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00040BB8 File Offset: 0x0003EDB8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00040BD0 File Offset: 0x0003EDD0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00040BDC File Offset: 0x0003EDDC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00040BF3 File Offset: 0x0003EDF3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00040BFC File Offset: 0x0003EDFC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00040C08 File Offset: 0x0003EE08
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00040C1F File Offset: 0x0003EE1F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00040C27 File Offset: 0x0003EE27
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00040C2F File Offset: 0x0003EE2F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00040C38 File Offset: 0x0003EE38
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x00040C4F File Offset: 0x0003EE4F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00040C58 File Offset: 0x0003EE58
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x00040C6F File Offset: 0x0003EE6F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x00040C78 File Offset: 0x0003EE78
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00040C90 File Offset: 0x0003EE90
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x00040CA8 File Offset: 0x0003EEA8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000A8 RID: 168
		public struct Columns
		{
			// Token: 0x04000395 RID: 917
			public static string Id = "Id";

			// Token: 0x04000396 RID: 918
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000397 RID: 919
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000398 RID: 920
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000399 RID: 921
			public static string SoBenhAn = "so_benh_an";

			// Token: 0x0400039A RID: 922
			public static string LoaiBenhAn = "loai_benh_an";

			// Token: 0x0400039B RID: 923
			public static string IdBacsykham = "id_bacsykham";

			// Token: 0x0400039C RID: 924
			public static string NgayThuchien = "ngay_thuchien";

			// Token: 0x0400039D RID: 925
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400039E RID: 926
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400039F RID: 927
			public static string NgaySua = "ngay_sua";

			// Token: 0x040003A0 RID: 928
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040003A1 RID: 929
			public static string IpMactao = "ip_mactao";

			// Token: 0x040003A2 RID: 930
			public static string IpMacsua = "ip_macsua";

			// Token: 0x040003A3 RID: 931
			public static string NgayKham = "ngay_kham";

			// Token: 0x040003A4 RID: 932
			public static string VanHoa = "van_hoa";

			// Token: 0x040003A5 RID: 933
			public static string NgheNghiep = "nghe_nghiep";

			// Token: 0x040003A6 RID: 934
			public static string DienThoai = "dien_thoai";

			// Token: 0x040003A7 RID: 935
			public static string DiaChi = "dia_chi";

			// Token: 0x040003A8 RID: 936
			public static string ChongHovaten = "chong_hovaten";

			// Token: 0x040003A9 RID: 937
			public static string ChongDiachi = "chong_diachi";

			// Token: 0x040003AA RID: 938
			public static string ChongVanhoa = "chong_vanhoa";

			// Token: 0x040003AB RID: 939
			public static string ChongNghenghiep = "chong_nghenghiep";

			// Token: 0x040003AC RID: 940
			public static string SkSolanmangthai = "sk_solanmangthai";

			// Token: 0x040003AD RID: 941
			public static string SkSolansaythai = "sk_solansaythai";

			// Token: 0x040003AE RID: 942
			public static string SkSolannaohut = "sk_solannaohut";

			// Token: 0x040003AF RID: 943
			public static string SkSolande = "sk_solande";

			// Token: 0x040003B0 RID: 944
			public static string SkSocontrai = "sk_socontrai";

			// Token: 0x040003B1 RID: 945
			public static string SkSocongai = "sk_socongai";

			// Token: 0x040003B2 RID: 946
			public static string SkLancothaigannhat = "sk_lancothaigannhat";

			// Token: 0x040003B3 RID: 947
			public static string PkNgaykkc = "pk_ngaykkc";

			// Token: 0x040003B4 RID: 948
			public static string PkTinhtrangkinh = "pk_tinhtrangkinh";

			// Token: 0x040003B5 RID: 949
			public static string PkBenhphukhoakhac = "pk_benhphukhoakhac";

			// Token: 0x040003B6 RID: 950
			public static string BtBenhphukhoa = "bt_benhphukhoa";

			// Token: 0x040003B7 RID: 951
			public static string BtThuocdadtribenh = "bt_thuocdadtribenh";

			// Token: 0x040003B8 RID: 952
			public static string BtDiungthuoc = "bt_diungthuoc";

			// Token: 0x040003B9 RID: 953
			public static string BtThuocdadtridiung = "bt_thuocdadtridiung";

			// Token: 0x040003BA RID: 954
			public static string BtBenhnoikhoa = "bt_benhnoikhoa";

			// Token: 0x040003BB RID: 955
			public static string KttCannang = "ktt_cannang";

			// Token: 0x040003BC RID: 956
			public static string KttHuyetap = "ktt_huyetap";

			// Token: 0x040003BD RID: 957
			public static string KttTim = "ktt_tim";

			// Token: 0x040003BE RID: 958
			public static string KttPhoi = "ktt_phoi";

			// Token: 0x040003BF RID: 959
			public static string KttTieuhoa = "ktt_tieuhoa";

			// Token: 0x040003C0 RID: 960
			public static string KhBpttdadung = "kh_bpttdadung";

			// Token: 0x040003C1 RID: 961
			public static string KhBpttdangdung = "kh_bpttdangdung";

			// Token: 0x040003C2 RID: 962
			public static string XnSieuam = "xn_sieuam";

			// Token: 0x040003C3 RID: 963
			public static string XnHuyethoc = "xn_huyethoc";

			// Token: 0x040003C4 RID: 964
			public static string XnSinhhoa = "xn_sinhhoa";

			// Token: 0x040003C5 RID: 965
			public static string XnNuoctieu = "xn_nuoctieu";

			// Token: 0x040003C6 RID: 966
			public static string LdQuehethan = "ld_quehethan";

			// Token: 0x040003C7 RID: 967
			public static string LdTacdungphu = "ld_tacdungphu";

			// Token: 0x040003C8 RID: 968
			public static string LdKhac = "ld_khac";

			// Token: 0x040003C9 RID: 969
			public static string QtcNgaycay = "qtc_ngaycay";

			// Token: 0x040003CA RID: 970
			public static string QtcNguoicay = "qtc_nguoicay";

			// Token: 0x040003CB RID: 971
			public static string QtcVitricay = "qtc_vitricay";

			// Token: 0x040003CC RID: 972
			public static string Quatrinhthao = "quatrinhthao";

			// Token: 0x040003CD RID: 973
			public static string Xutri = "xutri";

			// Token: 0x040003CE RID: 974
			public static string TinhtrangSauthao = "tinhtrang_sauthao";

			// Token: 0x040003CF RID: 975
			public static string SolanIn = "solan_in";

			// Token: 0x040003D0 RID: 976
			public static string NguoiIn = "nguoi_in";

			// Token: 0x040003D1 RID: 977
			public static string NgayIn = "ngay_in";

			// Token: 0x040003D2 RID: 978
			public static string KttMach = "ktt_mach";

			// Token: 0x040003D3 RID: 979
			public static string KhhBienphapDadung = "khh_bienphap_dadung";

			// Token: 0x040003D4 RID: 980
			public static string KhhBienphapDangdung = "khh_bienphap_dangdung";
		}
	}
}
