using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015F RID: 351
	[Serializable]
	public class MethaLuotdieutri : ActiveRecord<MethaLuotdieutri>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002FC6 RID: 12230 RVA: 0x000B6DC4 File Offset: 0x000B4FC4
		public MethaLuotdieutri()
		{
			MethaLuotdieutri.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x000B6DE3 File Offset: 0x000B4FE3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x000B6DF0 File Offset: 0x000B4FF0
		public MethaLuotdieutri(bool useDatabaseDefaults)
		{
			MethaLuotdieutri.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x000B6E22 File Offset: 0x000B5022
		public MethaLuotdieutri(object keyID)
		{
			MethaLuotdieutri.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x000B6E42 File Offset: 0x000B5042
		public MethaLuotdieutri(string columnName, object columnValue)
		{
			MethaLuotdieutri.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x000B6E63 File Offset: 0x000B5063
		protected static void SetSQLProps()
		{
			MethaLuotdieutri.GetTableSchema();
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x000B6E6C File Offset: 0x000B506C
		public static Query CreateQuery()
		{
			return new Query(MethaLuotdieutri.Schema);
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x06002FCD RID: 12237 RVA: 0x000B6E88 File Offset: 0x000B5088
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<MethaLuotdieutri>.BaseSchema == null)
				{
					MethaLuotdieutri.SetSQLProps();
				}
				return RecordBase<MethaLuotdieutri>.BaseSchema;
			}
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x000B6EB4 File Offset: 0x000B50B4
		private static void GetTableSchema()
		{
			if (!RecordBase<MethaLuotdieutri>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("metha_luotdieutri", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_dieutri";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 20;
				tableColumn.AutoIncrement = false;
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
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ngay_dieutri";
				tableColumn3.DataType = DbType.DateTime;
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
				tableColumn4.ColumnName = "tuoi";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "loai_tuoi";
				tableColumn5.DataType = DbType.Byte;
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
				tableColumn6.ColumnName = "id_doituong";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "ma_doituong";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_loaidoituong";
				tableColumn8.DataType = DbType.Byte;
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
				tableColumn9.ColumnName = "mathe_bhyt";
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
				tableColumn10.ColumnName = "ptram_goc";
				tableColumn10.DataType = DbType.Decimal;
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
				tableColumn11.ColumnName = "ptram_huong";
				tableColumn11.DataType = DbType.Decimal;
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
				tableColumn12.ColumnName = "id_the";
				tableColumn12.DataType = DbType.Int64;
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
				tableColumn13.ColumnName = "dung_tuyen";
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
				tableColumn14.ColumnName = "ngay_thanhtoan";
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
				tableColumn15.ColumnName = "luong_coban";
				tableColumn15.DataType = DbType.Decimal;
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
				tableColumn16.ColumnName = "trieu_chung";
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
				tableColumn17.ColumnName = "chan_doan";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 255;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "huong_dtri";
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
				tableColumn19.ColumnName = "songay_dtri";
				tableColumn19.DataType = DbType.Int32;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "((0))";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "da_kedon";
				tableColumn20.DataType = DbType.Byte;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "((0))";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "songay_kedon";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "((0))";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "ngay_batdaudon";
				tableColumn22.DataType = DbType.DateTime;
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
				tableColumn23.ColumnName = "so_benhan";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 20;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "solan_dtri";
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
				tableColumn25.ColumnName = "id_bacsy_dtri";
				tableColumn25.DataType = DbType.Int32;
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
				tableColumn26.ColumnName = "nguoi_tiepdon";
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
				tableColumn27.ColumnName = "coso_dtri";
				tableColumn27.DataType = DbType.Int32;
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
				tableColumn28.ColumnName = "coso_chuyen";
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
				tableColumn29.ColumnName = "trangthai_dieutri";
				tableColumn29.DataType = DbType.Byte;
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
				tableColumn30.ColumnName = "ngay_ketthuc";
				tableColumn30.DataType = DbType.DateTime;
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
				tableColumn31.ColumnName = "ngay_batdau";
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
				tableColumn32.ColumnName = "mota_them";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 255;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "nguoi_tao";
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
				tableColumn34.ColumnName = "ngay_tao";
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
				tableColumn36.ColumnName = "ngay_sua";
				tableColumn36.DataType = DbType.DateTime;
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
				tableColumn37.ColumnName = "ip_maytao";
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
				tableColumn38.ColumnName = "ip_maysua";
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
				tableColumn39.ColumnName = "ip_mac_tao";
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
				tableColumn40.ColumnName = "ip_mac_sua";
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
				tableColumn41.ColumnName = "last_Action";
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
				RecordBase<MethaLuotdieutri>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("metha_luotdieutri", table);
			}
		}

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x06002FCF RID: 12239 RVA: 0x000B830C File Offset: 0x000B650C
		// (set) Token: 0x06002FD0 RID: 12240 RVA: 0x000B8329 File Offset: 0x000B6529
		[Bindable(true)]
		[XmlAttribute("MaDieutri")]
		public string MaDieutri
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.MaDieutri);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.MaDieutri, value);
			}
		}

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x06002FD1 RID: 12241 RVA: 0x000B833C File Offset: 0x000B653C
		// (set) Token: 0x06002FD2 RID: 12242 RVA: 0x000B8359 File Offset: 0x000B6559
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(MethaLuotdieutri.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x06002FD3 RID: 12243 RVA: 0x000B8370 File Offset: 0x000B6570
		// (set) Token: 0x06002FD4 RID: 12244 RVA: 0x000B838D File Offset: 0x000B658D
		[Bindable(true)]
		[XmlAttribute("NgayDieutri")]
		public DateTime NgayDieutri
		{
			get
			{
				return base.GetColumnValue<DateTime>(MethaLuotdieutri.Columns.NgayDieutri);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NgayDieutri, value);
			}
		}

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x06002FD5 RID: 12245 RVA: 0x000B83A4 File Offset: 0x000B65A4
		// (set) Token: 0x06002FD6 RID: 12246 RVA: 0x000B83C1 File Offset: 0x000B65C1
		[XmlAttribute("Tuoi")]
		[Bindable(true)]
		public int? Tuoi
		{
			get
			{
				return base.GetColumnValue<int?>(MethaLuotdieutri.Columns.Tuoi);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.Tuoi, value);
			}
		}

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x06002FD7 RID: 12247 RVA: 0x000B83D8 File Offset: 0x000B65D8
		// (set) Token: 0x06002FD8 RID: 12248 RVA: 0x000B83F5 File Offset: 0x000B65F5
		[Bindable(true)]
		[XmlAttribute("LoaiTuoi")]
		public byte? LoaiTuoi
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaLuotdieutri.Columns.LoaiTuoi);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.LoaiTuoi, value);
			}
		}

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x06002FD9 RID: 12249 RVA: 0x000B840C File Offset: 0x000B660C
		// (set) Token: 0x06002FDA RID: 12250 RVA: 0x000B8429 File Offset: 0x000B6629
		[Bindable(true)]
		[XmlAttribute("IdDoituong")]
		public byte? IdDoituong
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaLuotdieutri.Columns.IdDoituong);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IdDoituong, value);
			}
		}

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x06002FDB RID: 12251 RVA: 0x000B8440 File Offset: 0x000B6640
		// (set) Token: 0x06002FDC RID: 12252 RVA: 0x000B845D File Offset: 0x000B665D
		[Bindable(true)]
		[XmlAttribute("MaDoituong")]
		public string MaDoituong
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.MaDoituong);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.MaDoituong, value);
			}
		}

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x06002FDD RID: 12253 RVA: 0x000B8470 File Offset: 0x000B6670
		// (set) Token: 0x06002FDE RID: 12254 RVA: 0x000B848D File Offset: 0x000B668D
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituong")]
		public byte? IdLoaidoituong
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaLuotdieutri.Columns.IdLoaidoituong);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IdLoaidoituong, value);
			}
		}

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x06002FDF RID: 12255 RVA: 0x000B84A4 File Offset: 0x000B66A4
		// (set) Token: 0x06002FE0 RID: 12256 RVA: 0x000B84C1 File Offset: 0x000B66C1
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x06002FE1 RID: 12257 RVA: 0x000B84D4 File Offset: 0x000B66D4
		// (set) Token: 0x06002FE2 RID: 12258 RVA: 0x000B84F1 File Offset: 0x000B66F1
		[XmlAttribute("PtramGoc")]
		[Bindable(true)]
		public decimal? PtramGoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaLuotdieutri.Columns.PtramGoc);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.PtramGoc, value);
			}
		}

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x06002FE3 RID: 12259 RVA: 0x000B8508 File Offset: 0x000B6708
		// (set) Token: 0x06002FE4 RID: 12260 RVA: 0x000B8525 File Offset: 0x000B6725
		[Bindable(true)]
		[XmlAttribute("PtramHuong")]
		public decimal? PtramHuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaLuotdieutri.Columns.PtramHuong);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.PtramHuong, value);
			}
		}

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x06002FE5 RID: 12261 RVA: 0x000B853C File Offset: 0x000B673C
		// (set) Token: 0x06002FE6 RID: 12262 RVA: 0x000B8559 File Offset: 0x000B6759
		[XmlAttribute("IdThe")]
		[Bindable(true)]
		public long? IdThe
		{
			get
			{
				return base.GetColumnValue<long?>(MethaLuotdieutri.Columns.IdThe);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IdThe, value);
			}
		}

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x06002FE7 RID: 12263 RVA: 0x000B8570 File Offset: 0x000B6770
		// (set) Token: 0x06002FE8 RID: 12264 RVA: 0x000B858D File Offset: 0x000B678D
		[Bindable(true)]
		[XmlAttribute("DungTuyen")]
		public byte? DungTuyen
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaLuotdieutri.Columns.DungTuyen);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.DungTuyen, value);
			}
		}

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x06002FE9 RID: 12265 RVA: 0x000B85A4 File Offset: 0x000B67A4
		// (set) Token: 0x06002FEA RID: 12266 RVA: 0x000B85C1 File Offset: 0x000B67C1
		[XmlAttribute("NgayThanhtoan")]
		[Bindable(true)]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaLuotdieutri.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x06002FEB RID: 12267 RVA: 0x000B85D8 File Offset: 0x000B67D8
		// (set) Token: 0x06002FEC RID: 12268 RVA: 0x000B85F5 File Offset: 0x000B67F5
		[XmlAttribute("LuongCoban")]
		[Bindable(true)]
		public decimal? LuongCoban
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaLuotdieutri.Columns.LuongCoban);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.LuongCoban, value);
			}
		}

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x06002FED RID: 12269 RVA: 0x000B860C File Offset: 0x000B680C
		// (set) Token: 0x06002FEE RID: 12270 RVA: 0x000B8629 File Offset: 0x000B6829
		[Bindable(true)]
		[XmlAttribute("TrieuChung")]
		public string TrieuChung
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.TrieuChung);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.TrieuChung, value);
			}
		}

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x06002FEF RID: 12271 RVA: 0x000B863C File Offset: 0x000B683C
		// (set) Token: 0x06002FF0 RID: 12272 RVA: 0x000B8659 File Offset: 0x000B6859
		[XmlAttribute("ChanDoan")]
		[Bindable(true)]
		public string ChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.ChanDoan);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.ChanDoan, value);
			}
		}

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x06002FF1 RID: 12273 RVA: 0x000B866C File Offset: 0x000B686C
		// (set) Token: 0x06002FF2 RID: 12274 RVA: 0x000B8689 File Offset: 0x000B6889
		[XmlAttribute("HuongDtri")]
		[Bindable(true)]
		public string HuongDtri
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.HuongDtri);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.HuongDtri, value);
			}
		}

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x06002FF3 RID: 12275 RVA: 0x000B869C File Offset: 0x000B689C
		// (set) Token: 0x06002FF4 RID: 12276 RVA: 0x000B86B9 File Offset: 0x000B68B9
		[XmlAttribute("SongayDtri")]
		[Bindable(true)]
		public int? SongayDtri
		{
			get
			{
				return base.GetColumnValue<int?>(MethaLuotdieutri.Columns.SongayDtri);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.SongayDtri, value);
			}
		}

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x06002FF5 RID: 12277 RVA: 0x000B86D0 File Offset: 0x000B68D0
		// (set) Token: 0x06002FF6 RID: 12278 RVA: 0x000B86ED File Offset: 0x000B68ED
		[Bindable(true)]
		[XmlAttribute("DaKedon")]
		public byte? DaKedon
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaLuotdieutri.Columns.DaKedon);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.DaKedon, value);
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x06002FF7 RID: 12279 RVA: 0x000B8704 File Offset: 0x000B6904
		// (set) Token: 0x06002FF8 RID: 12280 RVA: 0x000B8721 File Offset: 0x000B6921
		[Bindable(true)]
		[XmlAttribute("SongayKedon")]
		public int? SongayKedon
		{
			get
			{
				return base.GetColumnValue<int?>(MethaLuotdieutri.Columns.SongayKedon);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.SongayKedon, value);
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06002FF9 RID: 12281 RVA: 0x000B8738 File Offset: 0x000B6938
		// (set) Token: 0x06002FFA RID: 12282 RVA: 0x000B8755 File Offset: 0x000B6955
		[XmlAttribute("NgayBatdaudon")]
		[Bindable(true)]
		public DateTime? NgayBatdaudon
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaLuotdieutri.Columns.NgayBatdaudon);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NgayBatdaudon, value);
			}
		}

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06002FFB RID: 12283 RVA: 0x000B876C File Offset: 0x000B696C
		// (set) Token: 0x06002FFC RID: 12284 RVA: 0x000B8789 File Offset: 0x000B6989
		[Bindable(true)]
		[XmlAttribute("SoBenhan")]
		public string SoBenhan
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.SoBenhan);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.SoBenhan, value);
			}
		}

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x06002FFD RID: 12285 RVA: 0x000B879C File Offset: 0x000B699C
		// (set) Token: 0x06002FFE RID: 12286 RVA: 0x000B87B9 File Offset: 0x000B69B9
		[Bindable(true)]
		[XmlAttribute("SolanDtri")]
		public byte? SolanDtri
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaLuotdieutri.Columns.SolanDtri);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.SolanDtri, value);
			}
		}

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x06002FFF RID: 12287 RVA: 0x000B87D0 File Offset: 0x000B69D0
		// (set) Token: 0x06003000 RID: 12288 RVA: 0x000B87ED File Offset: 0x000B69ED
		[Bindable(true)]
		[XmlAttribute("IdBacsyDtri")]
		public int? IdBacsyDtri
		{
			get
			{
				return base.GetColumnValue<int?>(MethaLuotdieutri.Columns.IdBacsyDtri);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IdBacsyDtri, value);
			}
		}

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x06003001 RID: 12289 RVA: 0x000B8804 File Offset: 0x000B6A04
		// (set) Token: 0x06003002 RID: 12290 RVA: 0x000B8821 File Offset: 0x000B6A21
		[Bindable(true)]
		[XmlAttribute("NguoiTiepdon")]
		public string NguoiTiepdon
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.NguoiTiepdon);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NguoiTiepdon, value);
			}
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x06003003 RID: 12291 RVA: 0x000B8834 File Offset: 0x000B6A34
		// (set) Token: 0x06003004 RID: 12292 RVA: 0x000B8851 File Offset: 0x000B6A51
		[Bindable(true)]
		[XmlAttribute("CosoDtri")]
		public int? CosoDtri
		{
			get
			{
				return base.GetColumnValue<int?>(MethaLuotdieutri.Columns.CosoDtri);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.CosoDtri, value);
			}
		}

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x06003005 RID: 12293 RVA: 0x000B8868 File Offset: 0x000B6A68
		// (set) Token: 0x06003006 RID: 12294 RVA: 0x000B8885 File Offset: 0x000B6A85
		[XmlAttribute("CosoChuyen")]
		[Bindable(true)]
		public int? CosoChuyen
		{
			get
			{
				return base.GetColumnValue<int?>(MethaLuotdieutri.Columns.CosoChuyen);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.CosoChuyen, value);
			}
		}

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x06003007 RID: 12295 RVA: 0x000B889C File Offset: 0x000B6A9C
		// (set) Token: 0x06003008 RID: 12296 RVA: 0x000B88B9 File Offset: 0x000B6AB9
		[XmlAttribute("TrangthaiDieutri")]
		[Bindable(true)]
		public byte? TrangthaiDieutri
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaLuotdieutri.Columns.TrangthaiDieutri);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.TrangthaiDieutri, value);
			}
		}

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06003009 RID: 12297 RVA: 0x000B88D0 File Offset: 0x000B6AD0
		// (set) Token: 0x0600300A RID: 12298 RVA: 0x000B88ED File Offset: 0x000B6AED
		[Bindable(true)]
		[XmlAttribute("NgayKetthuc")]
		public DateTime? NgayKetthuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaLuotdieutri.Columns.NgayKetthuc);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NgayKetthuc, value);
			}
		}

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x0600300B RID: 12299 RVA: 0x000B8904 File Offset: 0x000B6B04
		// (set) Token: 0x0600300C RID: 12300 RVA: 0x000B8921 File Offset: 0x000B6B21
		[Bindable(true)]
		[XmlAttribute("NgayBatdau")]
		public DateTime? NgayBatdau
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaLuotdieutri.Columns.NgayBatdau);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NgayBatdau, value);
			}
		}

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x0600300D RID: 12301 RVA: 0x000B8938 File Offset: 0x000B6B38
		// (set) Token: 0x0600300E RID: 12302 RVA: 0x000B8955 File Offset: 0x000B6B55
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.MotaThem, value);
			}
		}

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x0600300F RID: 12303 RVA: 0x000B8968 File Offset: 0x000B6B68
		// (set) Token: 0x06003010 RID: 12304 RVA: 0x000B8985 File Offset: 0x000B6B85
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x06003011 RID: 12305 RVA: 0x000B8998 File Offset: 0x000B6B98
		// (set) Token: 0x06003012 RID: 12306 RVA: 0x000B89B5 File Offset: 0x000B6BB5
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaLuotdieutri.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NgayTao, value);
			}
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x06003013 RID: 12307 RVA: 0x000B89CC File Offset: 0x000B6BCC
		// (set) Token: 0x06003014 RID: 12308 RVA: 0x000B89E9 File Offset: 0x000B6BE9
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NguoiSua, value);
			}
		}

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x06003015 RID: 12309 RVA: 0x000B89FC File Offset: 0x000B6BFC
		// (set) Token: 0x06003016 RID: 12310 RVA: 0x000B8A19 File Offset: 0x000B6C19
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaLuotdieutri.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.NgaySua, value);
			}
		}

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x06003017 RID: 12311 RVA: 0x000B8A30 File Offset: 0x000B6C30
		// (set) Token: 0x06003018 RID: 12312 RVA: 0x000B8A4D File Offset: 0x000B6C4D
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IpMaytao, value);
			}
		}

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x06003019 RID: 12313 RVA: 0x000B8A60 File Offset: 0x000B6C60
		// (set) Token: 0x0600301A RID: 12314 RVA: 0x000B8A7D File Offset: 0x000B6C7D
		[Bindable(true)]
		[XmlAttribute("IpMaysua")]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IpMaysua, value);
			}
		}

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x0600301B RID: 12315 RVA: 0x000B8A90 File Offset: 0x000B6C90
		// (set) Token: 0x0600301C RID: 12316 RVA: 0x000B8AAD File Offset: 0x000B6CAD
		[Bindable(true)]
		[XmlAttribute("IpMacTao")]
		public string IpMacTao
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.IpMacTao);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IpMacTao, value);
			}
		}

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x0600301D RID: 12317 RVA: 0x000B8AC0 File Offset: 0x000B6CC0
		// (set) Token: 0x0600301E RID: 12318 RVA: 0x000B8ADD File Offset: 0x000B6CDD
		[XmlAttribute("IpMacSua")]
		[Bindable(true)]
		public string IpMacSua
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.IpMacSua);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.IpMacSua, value);
			}
		}

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x0600301F RID: 12319 RVA: 0x000B8AF0 File Offset: 0x000B6CF0
		// (set) Token: 0x06003020 RID: 12320 RVA: 0x000B8B0D File Offset: 0x000B6D0D
		[XmlAttribute("LastAction")]
		[Bindable(true)]
		public string LastAction
		{
			get
			{
				return base.GetColumnValue<string>(MethaLuotdieutri.Columns.LastAction);
			}
			set
			{
				base.SetColumnValue(MethaLuotdieutri.Columns.LastAction, value);
			}
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x000B8B20 File Offset: 0x000B6D20
		public static void Insert(string varMaDieutri, long varIdBenhnhan, DateTime varNgayDieutri, int? varTuoi, byte? varLoaiTuoi, byte? varIdDoituong, string varMaDoituong, byte? varIdLoaidoituong, string varMatheBhyt, decimal? varPtramGoc, decimal? varPtramHuong, long? varIdThe, byte? varDungTuyen, DateTime? varNgayThanhtoan, decimal? varLuongCoban, string varTrieuChung, string varChanDoan, string varHuongDtri, int? varSongayDtri, byte? varDaKedon, int? varSongayKedon, DateTime? varNgayBatdaudon, string varSoBenhan, byte? varSolanDtri, int? varIdBacsyDtri, string varNguoiTiepdon, int? varCosoDtri, int? varCosoChuyen, byte? varTrangthaiDieutri, DateTime? varNgayKetthuc, DateTime? varNgayBatdau, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMaytao, string varIpMaysua, string varIpMacTao, string varIpMacSua, string varLastAction)
		{
			MethaLuotdieutri methaLuotdieutri = new MethaLuotdieutri();
			methaLuotdieutri.MaDieutri = varMaDieutri;
			methaLuotdieutri.IdBenhnhan = varIdBenhnhan;
			methaLuotdieutri.NgayDieutri = varNgayDieutri;
			methaLuotdieutri.Tuoi = varTuoi;
			methaLuotdieutri.LoaiTuoi = varLoaiTuoi;
			methaLuotdieutri.IdDoituong = varIdDoituong;
			methaLuotdieutri.MaDoituong = varMaDoituong;
			methaLuotdieutri.IdLoaidoituong = varIdLoaidoituong;
			methaLuotdieutri.MatheBhyt = varMatheBhyt;
			methaLuotdieutri.PtramGoc = varPtramGoc;
			methaLuotdieutri.PtramHuong = varPtramHuong;
			methaLuotdieutri.IdThe = varIdThe;
			methaLuotdieutri.DungTuyen = varDungTuyen;
			methaLuotdieutri.NgayThanhtoan = varNgayThanhtoan;
			methaLuotdieutri.LuongCoban = varLuongCoban;
			methaLuotdieutri.TrieuChung = varTrieuChung;
			methaLuotdieutri.ChanDoan = varChanDoan;
			methaLuotdieutri.HuongDtri = varHuongDtri;
			methaLuotdieutri.SongayDtri = varSongayDtri;
			methaLuotdieutri.DaKedon = varDaKedon;
			methaLuotdieutri.SongayKedon = varSongayKedon;
			methaLuotdieutri.NgayBatdaudon = varNgayBatdaudon;
			methaLuotdieutri.SoBenhan = varSoBenhan;
			methaLuotdieutri.SolanDtri = varSolanDtri;
			methaLuotdieutri.IdBacsyDtri = varIdBacsyDtri;
			methaLuotdieutri.NguoiTiepdon = varNguoiTiepdon;
			methaLuotdieutri.CosoDtri = varCosoDtri;
			methaLuotdieutri.CosoChuyen = varCosoChuyen;
			methaLuotdieutri.TrangthaiDieutri = varTrangthaiDieutri;
			methaLuotdieutri.NgayKetthuc = varNgayKetthuc;
			methaLuotdieutri.NgayBatdau = varNgayBatdau;
			methaLuotdieutri.MotaThem = varMotaThem;
			methaLuotdieutri.NguoiTao = varNguoiTao;
			methaLuotdieutri.NgayTao = varNgayTao;
			methaLuotdieutri.NguoiSua = varNguoiSua;
			methaLuotdieutri.NgaySua = varNgaySua;
			methaLuotdieutri.IpMaytao = varIpMaytao;
			methaLuotdieutri.IpMaysua = varIpMaysua;
			methaLuotdieutri.IpMacTao = varIpMacTao;
			methaLuotdieutri.IpMacSua = varIpMacSua;
			methaLuotdieutri.LastAction = varLastAction;
			if (HttpContext.Current != null)
			{
				methaLuotdieutri.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaLuotdieutri.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x000B8CE0 File Offset: 0x000B6EE0
		public static void Update(string varMaDieutri, long varIdBenhnhan, DateTime varNgayDieutri, int? varTuoi, byte? varLoaiTuoi, byte? varIdDoituong, string varMaDoituong, byte? varIdLoaidoituong, string varMatheBhyt, decimal? varPtramGoc, decimal? varPtramHuong, long? varIdThe, byte? varDungTuyen, DateTime? varNgayThanhtoan, decimal? varLuongCoban, string varTrieuChung, string varChanDoan, string varHuongDtri, int? varSongayDtri, byte? varDaKedon, int? varSongayKedon, DateTime? varNgayBatdaudon, string varSoBenhan, byte? varSolanDtri, int? varIdBacsyDtri, string varNguoiTiepdon, int? varCosoDtri, int? varCosoChuyen, byte? varTrangthaiDieutri, DateTime? varNgayKetthuc, DateTime? varNgayBatdau, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMaytao, string varIpMaysua, string varIpMacTao, string varIpMacSua, string varLastAction)
		{
			MethaLuotdieutri methaLuotdieutri = new MethaLuotdieutri();
			methaLuotdieutri.MaDieutri = varMaDieutri;
			methaLuotdieutri.IdBenhnhan = varIdBenhnhan;
			methaLuotdieutri.NgayDieutri = varNgayDieutri;
			methaLuotdieutri.Tuoi = varTuoi;
			methaLuotdieutri.LoaiTuoi = varLoaiTuoi;
			methaLuotdieutri.IdDoituong = varIdDoituong;
			methaLuotdieutri.MaDoituong = varMaDoituong;
			methaLuotdieutri.IdLoaidoituong = varIdLoaidoituong;
			methaLuotdieutri.MatheBhyt = varMatheBhyt;
			methaLuotdieutri.PtramGoc = varPtramGoc;
			methaLuotdieutri.PtramHuong = varPtramHuong;
			methaLuotdieutri.IdThe = varIdThe;
			methaLuotdieutri.DungTuyen = varDungTuyen;
			methaLuotdieutri.NgayThanhtoan = varNgayThanhtoan;
			methaLuotdieutri.LuongCoban = varLuongCoban;
			methaLuotdieutri.TrieuChung = varTrieuChung;
			methaLuotdieutri.ChanDoan = varChanDoan;
			methaLuotdieutri.HuongDtri = varHuongDtri;
			methaLuotdieutri.SongayDtri = varSongayDtri;
			methaLuotdieutri.DaKedon = varDaKedon;
			methaLuotdieutri.SongayKedon = varSongayKedon;
			methaLuotdieutri.NgayBatdaudon = varNgayBatdaudon;
			methaLuotdieutri.SoBenhan = varSoBenhan;
			methaLuotdieutri.SolanDtri = varSolanDtri;
			methaLuotdieutri.IdBacsyDtri = varIdBacsyDtri;
			methaLuotdieutri.NguoiTiepdon = varNguoiTiepdon;
			methaLuotdieutri.CosoDtri = varCosoDtri;
			methaLuotdieutri.CosoChuyen = varCosoChuyen;
			methaLuotdieutri.TrangthaiDieutri = varTrangthaiDieutri;
			methaLuotdieutri.NgayKetthuc = varNgayKetthuc;
			methaLuotdieutri.NgayBatdau = varNgayBatdau;
			methaLuotdieutri.MotaThem = varMotaThem;
			methaLuotdieutri.NguoiTao = varNguoiTao;
			methaLuotdieutri.NgayTao = varNgayTao;
			methaLuotdieutri.NguoiSua = varNguoiSua;
			methaLuotdieutri.NgaySua = varNgaySua;
			methaLuotdieutri.IpMaytao = varIpMaytao;
			methaLuotdieutri.IpMaysua = varIpMaysua;
			methaLuotdieutri.IpMacTao = varIpMacTao;
			methaLuotdieutri.IpMacSua = varIpMacSua;
			methaLuotdieutri.LastAction = varLastAction;
			methaLuotdieutri.IsNew = false;
			if (HttpContext.Current != null)
			{
				methaLuotdieutri.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaLuotdieutri.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06003023 RID: 12323 RVA: 0x000B8EA8 File Offset: 0x000B70A8
		public static TableSchema.TableColumn MaDieutriColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[0];
			}
		}

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x000B8ECC File Offset: 0x000B70CC
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[1];
			}
		}

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06003025 RID: 12325 RVA: 0x000B8EF0 File Offset: 0x000B70F0
		public static TableSchema.TableColumn NgayDieutriColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[2];
			}
		}

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x000B8F14 File Offset: 0x000B7114
		public static TableSchema.TableColumn TuoiColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[3];
			}
		}

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x06003027 RID: 12327 RVA: 0x000B8F38 File Offset: 0x000B7138
		public static TableSchema.TableColumn LoaiTuoiColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[4];
			}
		}

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06003028 RID: 12328 RVA: 0x000B8F5C File Offset: 0x000B715C
		public static TableSchema.TableColumn IdDoituongColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[5];
			}
		}

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06003029 RID: 12329 RVA: 0x000B8F80 File Offset: 0x000B7180
		public static TableSchema.TableColumn MaDoituongColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[6];
			}
		}

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x0600302A RID: 12330 RVA: 0x000B8FA4 File Offset: 0x000B71A4
		public static TableSchema.TableColumn IdLoaidoituongColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[7];
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x0600302B RID: 12331 RVA: 0x000B8FC8 File Offset: 0x000B71C8
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[8];
			}
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x0600302C RID: 12332 RVA: 0x000B8FEC File Offset: 0x000B71EC
		public static TableSchema.TableColumn PtramGocColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[9];
			}
		}

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x0600302D RID: 12333 RVA: 0x000B9010 File Offset: 0x000B7210
		public static TableSchema.TableColumn PtramHuongColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[10];
			}
		}

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x0600302E RID: 12334 RVA: 0x000B9034 File Offset: 0x000B7234
		public static TableSchema.TableColumn IdTheColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[11];
			}
		}

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x000B9058 File Offset: 0x000B7258
		public static TableSchema.TableColumn DungTuyenColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[12];
			}
		}

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x000B907C File Offset: 0x000B727C
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[13];
			}
		}

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06003031 RID: 12337 RVA: 0x000B90A0 File Offset: 0x000B72A0
		public static TableSchema.TableColumn LuongCobanColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[14];
			}
		}

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x06003032 RID: 12338 RVA: 0x000B90C4 File Offset: 0x000B72C4
		public static TableSchema.TableColumn TrieuChungColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[15];
			}
		}

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06003033 RID: 12339 RVA: 0x000B90E8 File Offset: 0x000B72E8
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[16];
			}
		}

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06003034 RID: 12340 RVA: 0x000B910C File Offset: 0x000B730C
		public static TableSchema.TableColumn HuongDtriColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[17];
			}
		}

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06003035 RID: 12341 RVA: 0x000B9130 File Offset: 0x000B7330
		public static TableSchema.TableColumn SongayDtriColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[18];
			}
		}

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x06003036 RID: 12342 RVA: 0x000B9154 File Offset: 0x000B7354
		public static TableSchema.TableColumn DaKedonColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[19];
			}
		}

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x06003037 RID: 12343 RVA: 0x000B9178 File Offset: 0x000B7378
		public static TableSchema.TableColumn SongayKedonColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[20];
			}
		}

		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x06003038 RID: 12344 RVA: 0x000B919C File Offset: 0x000B739C
		public static TableSchema.TableColumn NgayBatdaudonColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[21];
			}
		}

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x06003039 RID: 12345 RVA: 0x000B91C0 File Offset: 0x000B73C0
		public static TableSchema.TableColumn SoBenhanColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[22];
			}
		}

		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x000B91E4 File Offset: 0x000B73E4
		public static TableSchema.TableColumn SolanDtriColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[23];
			}
		}

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x000B9208 File Offset: 0x000B7408
		public static TableSchema.TableColumn IdBacsyDtriColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[24];
			}
		}

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x0600303C RID: 12348 RVA: 0x000B922C File Offset: 0x000B742C
		public static TableSchema.TableColumn NguoiTiepdonColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[25];
			}
		}

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x000B9250 File Offset: 0x000B7450
		public static TableSchema.TableColumn CosoDtriColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[26];
			}
		}

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x0600303E RID: 12350 RVA: 0x000B9274 File Offset: 0x000B7474
		public static TableSchema.TableColumn CosoChuyenColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[27];
			}
		}

		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x000B9298 File Offset: 0x000B7498
		public static TableSchema.TableColumn TrangthaiDieutriColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[28];
			}
		}

		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x06003040 RID: 12352 RVA: 0x000B92BC File Offset: 0x000B74BC
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[29];
			}
		}

		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x06003041 RID: 12353 RVA: 0x000B92E0 File Offset: 0x000B74E0
		public static TableSchema.TableColumn NgayBatdauColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[30];
			}
		}

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x06003042 RID: 12354 RVA: 0x000B9304 File Offset: 0x000B7504
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[31];
			}
		}

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x000B9328 File Offset: 0x000B7528
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[32];
			}
		}

		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x000B934C File Offset: 0x000B754C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[33];
			}
		}

		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x000B9370 File Offset: 0x000B7570
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[34];
			}
		}

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x000B9394 File Offset: 0x000B7594
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[35];
			}
		}

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x000B93B8 File Offset: 0x000B75B8
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[36];
			}
		}

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06003048 RID: 12360 RVA: 0x000B93DC File Offset: 0x000B75DC
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[37];
			}
		}

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06003049 RID: 12361 RVA: 0x000B9400 File Offset: 0x000B7600
		public static TableSchema.TableColumn IpMacTaoColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[38];
			}
		}

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x0600304A RID: 12362 RVA: 0x000B9424 File Offset: 0x000B7624
		public static TableSchema.TableColumn IpMacSuaColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[39];
			}
		}

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x0600304B RID: 12363 RVA: 0x000B9448 File Offset: 0x000B7648
		public static TableSchema.TableColumn LastActionColumn
		{
			get
			{
				return MethaLuotdieutri.Schema.Columns[40];
			}
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x000B946C File Offset: 0x000B766C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600304D RID: 12365 RVA: 0x000B9484 File Offset: 0x000B7684
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600304E RID: 12366 RVA: 0x000B949C File Offset: 0x000B769C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600304F RID: 12367 RVA: 0x000B94A4 File Offset: 0x000B76A4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x000B94AD File Offset: 0x000B76AD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003051 RID: 12369 RVA: 0x000B94B6 File Offset: 0x000B76B6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003052 RID: 12370 RVA: 0x000B94C0 File Offset: 0x000B76C0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x000B94D8 File Offset: 0x000B76D8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003054 RID: 12372 RVA: 0x000B94F0 File Offset: 0x000B76F0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x000B9508 File Offset: 0x000B7708
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003056 RID: 12374 RVA: 0x000B9520 File Offset: 0x000B7720
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x000B9538 File Offset: 0x000B7738
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x000B954F File Offset: 0x000B774F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000B9557 File Offset: 0x000B7757
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x000B955F File Offset: 0x000B775F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600305B RID: 12379 RVA: 0x000B9568 File Offset: 0x000B7768
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x000B9580 File Offset: 0x000B7780
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x000B9598 File Offset: 0x000B7798
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x000B95B0 File Offset: 0x000B77B0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x000B95C7 File Offset: 0x000B77C7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x000B95D4 File Offset: 0x000B77D4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x000B95EC File Offset: 0x000B77EC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x000B9604 File Offset: 0x000B7804
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x000B961C File Offset: 0x000B781C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x000B9634 File Offset: 0x000B7834
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x000B964C File Offset: 0x000B784C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003066 RID: 12390 RVA: 0x000B9658 File Offset: 0x000B7858
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003067 RID: 12391 RVA: 0x000B966F File Offset: 0x000B786F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x000B9678 File Offset: 0x000B7878
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x000B9684 File Offset: 0x000B7884
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x000B969B File Offset: 0x000B789B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x000B96A3 File Offset: 0x000B78A3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600306C RID: 12396 RVA: 0x000B96AB File Offset: 0x000B78AB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x000B96B4 File Offset: 0x000B78B4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600306E RID: 12398 RVA: 0x000B96CB File Offset: 0x000B78CB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x000B96D4 File Offset: 0x000B78D4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x000B96EB File Offset: 0x000B78EB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x000B96F4 File Offset: 0x000B78F4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x000B970C File Offset: 0x000B790C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x000B9724 File Offset: 0x000B7924
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000160 RID: 352
		public struct Columns
		{
			// Token: 0x04000A32 RID: 2610
			public static string MaDieutri = "ma_dieutri";

			// Token: 0x04000A33 RID: 2611
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000A34 RID: 2612
			public static string NgayDieutri = "ngay_dieutri";

			// Token: 0x04000A35 RID: 2613
			public static string Tuoi = "tuoi";

			// Token: 0x04000A36 RID: 2614
			public static string LoaiTuoi = "loai_tuoi";

			// Token: 0x04000A37 RID: 2615
			public static string IdDoituong = "id_doituong";

			// Token: 0x04000A38 RID: 2616
			public static string MaDoituong = "ma_doituong";

			// Token: 0x04000A39 RID: 2617
			public static string IdLoaidoituong = "id_loaidoituong";

			// Token: 0x04000A3A RID: 2618
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000A3B RID: 2619
			public static string PtramGoc = "ptram_goc";

			// Token: 0x04000A3C RID: 2620
			public static string PtramHuong = "ptram_huong";

			// Token: 0x04000A3D RID: 2621
			public static string IdThe = "id_the";

			// Token: 0x04000A3E RID: 2622
			public static string DungTuyen = "dung_tuyen";

			// Token: 0x04000A3F RID: 2623
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x04000A40 RID: 2624
			public static string LuongCoban = "luong_coban";

			// Token: 0x04000A41 RID: 2625
			public static string TrieuChung = "trieu_chung";

			// Token: 0x04000A42 RID: 2626
			public static string ChanDoan = "chan_doan";

			// Token: 0x04000A43 RID: 2627
			public static string HuongDtri = "huong_dtri";

			// Token: 0x04000A44 RID: 2628
			public static string SongayDtri = "songay_dtri";

			// Token: 0x04000A45 RID: 2629
			public static string DaKedon = "da_kedon";

			// Token: 0x04000A46 RID: 2630
			public static string SongayKedon = "songay_kedon";

			// Token: 0x04000A47 RID: 2631
			public static string NgayBatdaudon = "ngay_batdaudon";

			// Token: 0x04000A48 RID: 2632
			public static string SoBenhan = "so_benhan";

			// Token: 0x04000A49 RID: 2633
			public static string SolanDtri = "solan_dtri";

			// Token: 0x04000A4A RID: 2634
			public static string IdBacsyDtri = "id_bacsy_dtri";

			// Token: 0x04000A4B RID: 2635
			public static string NguoiTiepdon = "nguoi_tiepdon";

			// Token: 0x04000A4C RID: 2636
			public static string CosoDtri = "coso_dtri";

			// Token: 0x04000A4D RID: 2637
			public static string CosoChuyen = "coso_chuyen";

			// Token: 0x04000A4E RID: 2638
			public static string TrangthaiDieutri = "trangthai_dieutri";

			// Token: 0x04000A4F RID: 2639
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000A50 RID: 2640
			public static string NgayBatdau = "ngay_batdau";

			// Token: 0x04000A51 RID: 2641
			public static string MotaThem = "mota_them";

			// Token: 0x04000A52 RID: 2642
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000A53 RID: 2643
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000A54 RID: 2644
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000A55 RID: 2645
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000A56 RID: 2646
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000A57 RID: 2647
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000A58 RID: 2648
			public static string IpMacTao = "ip_mac_tao";

			// Token: 0x04000A59 RID: 2649
			public static string IpMacSua = "ip_mac_sua";

			// Token: 0x04000A5A RID: 2650
			public static string LastAction = "last_Action";
		}
	}
}
