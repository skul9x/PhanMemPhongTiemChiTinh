using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015B RID: 347
	[Serializable]
	public class MethaKhamDtri : ActiveRecord<MethaKhamDtri>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002F0F RID: 12047 RVA: 0x000B3E34 File Offset: 0x000B2034
		public MethaKhamDtri()
		{
			MethaKhamDtri.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x000B3E53 File Offset: 0x000B2053
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x000B3E60 File Offset: 0x000B2060
		public MethaKhamDtri(bool useDatabaseDefaults)
		{
			MethaKhamDtri.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x000B3E92 File Offset: 0x000B2092
		public MethaKhamDtri(object keyID)
		{
			MethaKhamDtri.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x000B3EB2 File Offset: 0x000B20B2
		public MethaKhamDtri(string columnName, object columnValue)
		{
			MethaKhamDtri.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x000B3ED3 File Offset: 0x000B20D3
		protected static void SetSQLProps()
		{
			MethaKhamDtri.GetTableSchema();
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x000B3EDC File Offset: 0x000B20DC
		public static Query CreateQuery()
		{
			return new Query(MethaKhamDtri.Schema);
		}

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x000B3EF8 File Offset: 0x000B20F8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<MethaKhamDtri>.BaseSchema == null)
				{
					MethaKhamDtri.SetSQLProps();
				}
				return RecordBase<MethaKhamDtri>.BaseSchema;
			}
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x000B3F24 File Offset: 0x000B2124
		private static void GetTableSchema()
		{
			if (!RecordBase<MethaKhamDtri>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("metha_kham_dtri", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kham";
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
				tableColumn2.ColumnName = "ma_dieutri";
				tableColumn2.DataType = DbType.String;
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
				tableColumn3.ColumnName = "id_benhnhan";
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
				tableColumn4.ColumnName = "ma_loaikham";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 10;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "huong_dexuat";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 10;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "songay_kham";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "ngay_batdau";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "ngay_ketthuc";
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
				tableColumn9.ColumnName = "id_bacsy_kham";
				tableColumn9.DataType = DbType.Int16;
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
				tableColumn10.ColumnName = "ngaykham_gannhat";
				tableColumn10.DataType = DbType.DateTime;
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
				tableColumn11.ColumnName = "k_themmatuy";
				tableColumn11.DataType = DbType.Byte;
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
				tableColumn12.ColumnName = "k_ngatmuiorhathoi";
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
				tableColumn13.ColumnName = "k_chaynuocmat";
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
				tableColumn14.ColumnName = "k_daucoorchuotrut";
				tableColumn14.DataType = DbType.Byte;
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
				tableColumn15.ColumnName = "k_cocungbung";
				tableColumn15.DataType = DbType.Byte;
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
				tableColumn16.ColumnName = "k_buonnonornon";
				tableColumn16.DataType = DbType.Byte;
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
				tableColumn17.ColumnName = "k_tieuchay";
				tableColumn17.DataType = DbType.Byte;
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
				tableColumn18.ColumnName = "k_kichthuocdongtu";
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
				tableColumn19.ColumnName = "k_noidagaoronlanh";
				tableColumn19.DataType = DbType.Byte;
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
				tableColumn20.ColumnName = "k_nhiptim";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 30;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "k_huyetap";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 30;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "k_cannang";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 30;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "k_ngap";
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
				tableColumn24.ColumnName = "k_ngukhongyen";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 30;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "k_giouongthuoc";
				tableColumn25.DataType = DbType.AnsiString;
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
				tableColumn26.ColumnName = "k_luonguong";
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
				tableColumn27.ColumnName = "k_ghichepkhac";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 255;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "b_hiv";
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
				tableColumn29.ColumnName = "b_nam";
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
				tableColumn30.ColumnName = "b_lao";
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
				tableColumn31.ColumnName = "b_tamthan";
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
				tableColumn32.ColumnName = "b_khac";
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
				tableColumn33.ColumnName = "coso_dtri";
				tableColumn33.DataType = DbType.Int32;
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
				tableColumn34.ColumnName = "nguoi_tao";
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
				tableColumn35.ColumnName = "ngay_tao";
				tableColumn35.DataType = DbType.DateTime;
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
				tableColumn36.ColumnName = "nguoi_sua";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 20;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "ngay_sua";
				tableColumn37.DataType = DbType.DateTime;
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
				tableColumn38.ColumnName = "ip_mac_sua";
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
				tableColumn40.ColumnName = "last_action";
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
				RecordBase<MethaKhamDtri>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("metha_kham_dtri", table);
			}
		}

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x06002F18 RID: 12056 RVA: 0x000B52F8 File Offset: 0x000B34F8
		// (set) Token: 0x06002F19 RID: 12057 RVA: 0x000B5315 File Offset: 0x000B3515
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public long IdKham
		{
			get
			{
				return base.GetColumnValue<long>(MethaKhamDtri.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.IdKham, value);
			}
		}

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x06002F1A RID: 12058 RVA: 0x000B532C File Offset: 0x000B352C
		// (set) Token: 0x06002F1B RID: 12059 RVA: 0x000B5349 File Offset: 0x000B3549
		[XmlAttribute("MaDieutri")]
		[Bindable(true)]
		public string MaDieutri
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.MaDieutri);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.MaDieutri, value);
			}
		}

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x06002F1C RID: 12060 RVA: 0x000B535C File Offset: 0x000B355C
		// (set) Token: 0x06002F1D RID: 12061 RVA: 0x000B5379 File Offset: 0x000B3579
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(MethaKhamDtri.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x06002F1E RID: 12062 RVA: 0x000B5390 File Offset: 0x000B3590
		// (set) Token: 0x06002F1F RID: 12063 RVA: 0x000B53AD File Offset: 0x000B35AD
		[Bindable(true)]
		[XmlAttribute("MaLoaikham")]
		public string MaLoaikham
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.MaLoaikham);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.MaLoaikham, value);
			}
		}

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06002F20 RID: 12064 RVA: 0x000B53C0 File Offset: 0x000B35C0
		// (set) Token: 0x06002F21 RID: 12065 RVA: 0x000B53DD File Offset: 0x000B35DD
		[Bindable(true)]
		[XmlAttribute("HuongDexuat")]
		public string HuongDexuat
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.HuongDexuat);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.HuongDexuat, value);
			}
		}

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06002F22 RID: 12066 RVA: 0x000B53F0 File Offset: 0x000B35F0
		// (set) Token: 0x06002F23 RID: 12067 RVA: 0x000B540D File Offset: 0x000B360D
		[XmlAttribute("SongayKham")]
		[Bindable(true)]
		public short? SongayKham
		{
			get
			{
				return base.GetColumnValue<short?>(MethaKhamDtri.Columns.SongayKham);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.SongayKham, value);
			}
		}

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06002F24 RID: 12068 RVA: 0x000B5424 File Offset: 0x000B3624
		// (set) Token: 0x06002F25 RID: 12069 RVA: 0x000B5441 File Offset: 0x000B3641
		[XmlAttribute("NgayBatdau")]
		[Bindable(true)]
		public DateTime? NgayBatdau
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaKhamDtri.Columns.NgayBatdau);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.NgayBatdau, value);
			}
		}

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x06002F26 RID: 12070 RVA: 0x000B5458 File Offset: 0x000B3658
		// (set) Token: 0x06002F27 RID: 12071 RVA: 0x000B5475 File Offset: 0x000B3675
		[Bindable(true)]
		[XmlAttribute("NgayKetthuc")]
		public DateTime? NgayKetthuc
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaKhamDtri.Columns.NgayKetthuc);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.NgayKetthuc, value);
			}
		}

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x06002F28 RID: 12072 RVA: 0x000B548C File Offset: 0x000B368C
		// (set) Token: 0x06002F29 RID: 12073 RVA: 0x000B54A9 File Offset: 0x000B36A9
		[XmlAttribute("IdBacsyKham")]
		[Bindable(true)]
		public short IdBacsyKham
		{
			get
			{
				return base.GetColumnValue<short>(MethaKhamDtri.Columns.IdBacsyKham);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.IdBacsyKham, value);
			}
		}

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x06002F2A RID: 12074 RVA: 0x000B54C0 File Offset: 0x000B36C0
		// (set) Token: 0x06002F2B RID: 12075 RVA: 0x000B54DD File Offset: 0x000B36DD
		[Bindable(true)]
		[XmlAttribute("NgaykhamGannhat")]
		public DateTime? NgaykhamGannhat
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaKhamDtri.Columns.NgaykhamGannhat);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.NgaykhamGannhat, value);
			}
		}

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06002F2C RID: 12076 RVA: 0x000B54F4 File Offset: 0x000B36F4
		// (set) Token: 0x06002F2D RID: 12077 RVA: 0x000B5511 File Offset: 0x000B3711
		[Bindable(true)]
		[XmlAttribute("KThemmatuy")]
		public byte? KThemmatuy
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KThemmatuy);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KThemmatuy, value);
			}
		}

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06002F2E RID: 12078 RVA: 0x000B5528 File Offset: 0x000B3728
		// (set) Token: 0x06002F2F RID: 12079 RVA: 0x000B5545 File Offset: 0x000B3745
		[XmlAttribute("KNgatmuiorhathoi")]
		[Bindable(true)]
		public byte? KNgatmuiorhathoi
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KNgatmuiorhathoi);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KNgatmuiorhathoi, value);
			}
		}

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x000B555C File Offset: 0x000B375C
		// (set) Token: 0x06002F31 RID: 12081 RVA: 0x000B5579 File Offset: 0x000B3779
		[Bindable(true)]
		[XmlAttribute("KChaynuocmat")]
		public byte? KChaynuocmat
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KChaynuocmat);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KChaynuocmat, value);
			}
		}

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06002F32 RID: 12082 RVA: 0x000B5590 File Offset: 0x000B3790
		// (set) Token: 0x06002F33 RID: 12083 RVA: 0x000B55AD File Offset: 0x000B37AD
		[Bindable(true)]
		[XmlAttribute("KDaucoorchuotrut")]
		public byte? KDaucoorchuotrut
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KDaucoorchuotrut);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KDaucoorchuotrut, value);
			}
		}

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x000B55C4 File Offset: 0x000B37C4
		// (set) Token: 0x06002F35 RID: 12085 RVA: 0x000B55E1 File Offset: 0x000B37E1
		[XmlAttribute("KCocungbung")]
		[Bindable(true)]
		public byte? KCocungbung
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KCocungbung);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KCocungbung, value);
			}
		}

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x000B55F8 File Offset: 0x000B37F8
		// (set) Token: 0x06002F37 RID: 12087 RVA: 0x000B5615 File Offset: 0x000B3815
		[Bindable(true)]
		[XmlAttribute("KBuonnonornon")]
		public byte? KBuonnonornon
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KBuonnonornon);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KBuonnonornon, value);
			}
		}

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x000B562C File Offset: 0x000B382C
		// (set) Token: 0x06002F39 RID: 12089 RVA: 0x000B5649 File Offset: 0x000B3849
		[Bindable(true)]
		[XmlAttribute("KTieuchay")]
		public byte? KTieuchay
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KTieuchay);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KTieuchay, value);
			}
		}

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x000B5660 File Offset: 0x000B3860
		// (set) Token: 0x06002F3B RID: 12091 RVA: 0x000B567D File Offset: 0x000B387D
		[Bindable(true)]
		[XmlAttribute("KKichthuocdongtu")]
		public string KKichthuocdongtu
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.KKichthuocdongtu);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KKichthuocdongtu, value);
			}
		}

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06002F3C RID: 12092 RVA: 0x000B5690 File Offset: 0x000B3890
		// (set) Token: 0x06002F3D RID: 12093 RVA: 0x000B56AD File Offset: 0x000B38AD
		[XmlAttribute("KNoidagaoronlanh")]
		[Bindable(true)]
		public byte? KNoidagaoronlanh
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KNoidagaoronlanh);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KNoidagaoronlanh, value);
			}
		}

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06002F3E RID: 12094 RVA: 0x000B56C4 File Offset: 0x000B38C4
		// (set) Token: 0x06002F3F RID: 12095 RVA: 0x000B56E1 File Offset: 0x000B38E1
		[XmlAttribute("KNhiptim")]
		[Bindable(true)]
		public string KNhiptim
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.KNhiptim);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KNhiptim, value);
			}
		}

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06002F40 RID: 12096 RVA: 0x000B56F4 File Offset: 0x000B38F4
		// (set) Token: 0x06002F41 RID: 12097 RVA: 0x000B5711 File Offset: 0x000B3911
		[Bindable(true)]
		[XmlAttribute("KHuyetap")]
		public string KHuyetap
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.KHuyetap);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KHuyetap, value);
			}
		}

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06002F42 RID: 12098 RVA: 0x000B5724 File Offset: 0x000B3924
		// (set) Token: 0x06002F43 RID: 12099 RVA: 0x000B5741 File Offset: 0x000B3941
		[Bindable(true)]
		[XmlAttribute("KCannang")]
		public string KCannang
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.KCannang);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KCannang, value);
			}
		}

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06002F44 RID: 12100 RVA: 0x000B5754 File Offset: 0x000B3954
		// (set) Token: 0x06002F45 RID: 12101 RVA: 0x000B5771 File Offset: 0x000B3971
		[XmlAttribute("KNgap")]
		[Bindable(true)]
		public byte? KNgap
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.KNgap);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KNgap, value);
			}
		}

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06002F46 RID: 12102 RVA: 0x000B5788 File Offset: 0x000B3988
		// (set) Token: 0x06002F47 RID: 12103 RVA: 0x000B57A5 File Offset: 0x000B39A5
		[Bindable(true)]
		[XmlAttribute("KNgukhongyen")]
		public string KNgukhongyen
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.KNgukhongyen);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KNgukhongyen, value);
			}
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06002F48 RID: 12104 RVA: 0x000B57B8 File Offset: 0x000B39B8
		// (set) Token: 0x06002F49 RID: 12105 RVA: 0x000B57D5 File Offset: 0x000B39D5
		[XmlAttribute("KGiouongthuoc")]
		[Bindable(true)]
		public string KGiouongthuoc
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.KGiouongthuoc);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KGiouongthuoc, value);
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x06002F4A RID: 12106 RVA: 0x000B57E8 File Offset: 0x000B39E8
		// (set) Token: 0x06002F4B RID: 12107 RVA: 0x000B5805 File Offset: 0x000B3A05
		[Bindable(true)]
		[XmlAttribute("KLuonguong")]
		public decimal? KLuonguong
		{
			get
			{
				return base.GetColumnValue<decimal?>(MethaKhamDtri.Columns.KLuonguong);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KLuonguong, value);
			}
		}

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x06002F4C RID: 12108 RVA: 0x000B581C File Offset: 0x000B3A1C
		// (set) Token: 0x06002F4D RID: 12109 RVA: 0x000B5839 File Offset: 0x000B3A39
		[XmlAttribute("KGhichepkhac")]
		[Bindable(true)]
		public string KGhichepkhac
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.KGhichepkhac);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.KGhichepkhac, value);
			}
		}

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x06002F4E RID: 12110 RVA: 0x000B584C File Offset: 0x000B3A4C
		// (set) Token: 0x06002F4F RID: 12111 RVA: 0x000B5869 File Offset: 0x000B3A69
		[XmlAttribute("BHiv")]
		[Bindable(true)]
		public byte? BHiv
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.BHiv);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.BHiv, value);
			}
		}

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06002F50 RID: 12112 RVA: 0x000B5880 File Offset: 0x000B3A80
		// (set) Token: 0x06002F51 RID: 12113 RVA: 0x000B589D File Offset: 0x000B3A9D
		[Bindable(true)]
		[XmlAttribute("BNam")]
		public byte? BNam
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.BNam);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.BNam, value);
			}
		}

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06002F52 RID: 12114 RVA: 0x000B58B4 File Offset: 0x000B3AB4
		// (set) Token: 0x06002F53 RID: 12115 RVA: 0x000B58D1 File Offset: 0x000B3AD1
		[XmlAttribute("BLao")]
		[Bindable(true)]
		public byte? BLao
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.BLao);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.BLao, value);
			}
		}

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x06002F54 RID: 12116 RVA: 0x000B58E8 File Offset: 0x000B3AE8
		// (set) Token: 0x06002F55 RID: 12117 RVA: 0x000B5905 File Offset: 0x000B3B05
		[Bindable(true)]
		[XmlAttribute("BTamthan")]
		public byte? BTamthan
		{
			get
			{
				return base.GetColumnValue<byte?>(MethaKhamDtri.Columns.BTamthan);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.BTamthan, value);
			}
		}

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x06002F56 RID: 12118 RVA: 0x000B591C File Offset: 0x000B3B1C
		// (set) Token: 0x06002F57 RID: 12119 RVA: 0x000B5939 File Offset: 0x000B3B39
		[Bindable(true)]
		[XmlAttribute("BKhac")]
		public string BKhac
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.BKhac);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.BKhac, value);
			}
		}

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x06002F58 RID: 12120 RVA: 0x000B594C File Offset: 0x000B3B4C
		// (set) Token: 0x06002F59 RID: 12121 RVA: 0x000B5969 File Offset: 0x000B3B69
		[Bindable(true)]
		[XmlAttribute("CosoDtri")]
		public int? CosoDtri
		{
			get
			{
				return base.GetColumnValue<int?>(MethaKhamDtri.Columns.CosoDtri);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.CosoDtri, value);
			}
		}

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x06002F5A RID: 12122 RVA: 0x000B5980 File Offset: 0x000B3B80
		// (set) Token: 0x06002F5B RID: 12123 RVA: 0x000B599D File Offset: 0x000B3B9D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06002F5C RID: 12124 RVA: 0x000B59B0 File Offset: 0x000B3BB0
		// (set) Token: 0x06002F5D RID: 12125 RVA: 0x000B59CD File Offset: 0x000B3BCD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaKhamDtri.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06002F5E RID: 12126 RVA: 0x000B59E4 File Offset: 0x000B3BE4
		// (set) Token: 0x06002F5F RID: 12127 RVA: 0x000B5A01 File Offset: 0x000B3C01
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06002F60 RID: 12128 RVA: 0x000B5A14 File Offset: 0x000B3C14
		// (set) Token: 0x06002F61 RID: 12129 RVA: 0x000B5A31 File Offset: 0x000B3C31
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(MethaKhamDtri.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x06002F62 RID: 12130 RVA: 0x000B5A48 File Offset: 0x000B3C48
		// (set) Token: 0x06002F63 RID: 12131 RVA: 0x000B5A65 File Offset: 0x000B3C65
		[XmlAttribute("IpMacSua")]
		[Bindable(true)]
		public string IpMacSua
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.IpMacSua);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.IpMacSua, value);
			}
		}

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x06002F64 RID: 12132 RVA: 0x000B5A78 File Offset: 0x000B3C78
		// (set) Token: 0x06002F65 RID: 12133 RVA: 0x000B5A95 File Offset: 0x000B3C95
		[XmlAttribute("IpMacTao")]
		[Bindable(true)]
		public string IpMacTao
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.IpMacTao);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.IpMacTao, value);
			}
		}

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x06002F66 RID: 12134 RVA: 0x000B5AA8 File Offset: 0x000B3CA8
		// (set) Token: 0x06002F67 RID: 12135 RVA: 0x000B5AC5 File Offset: 0x000B3CC5
		[Bindable(true)]
		[XmlAttribute("LastAction")]
		public string LastAction
		{
			get
			{
				return base.GetColumnValue<string>(MethaKhamDtri.Columns.LastAction);
			}
			set
			{
				base.SetColumnValue(MethaKhamDtri.Columns.LastAction, value);
			}
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x000B5AD8 File Offset: 0x000B3CD8
		public static void Insert(string varMaDieutri, long varIdBenhnhan, string varMaLoaikham, string varHuongDexuat, short? varSongayKham, DateTime? varNgayBatdau, DateTime? varNgayKetthuc, short varIdBacsyKham, DateTime? varNgaykhamGannhat, byte? varKThemmatuy, byte? varKNgatmuiorhathoi, byte? varKChaynuocmat, byte? varKDaucoorchuotrut, byte? varKCocungbung, byte? varKBuonnonornon, byte? varKTieuchay, string varKKichthuocdongtu, byte? varKNoidagaoronlanh, string varKNhiptim, string varKHuyetap, string varKCannang, byte? varKNgap, string varKNgukhongyen, string varKGiouongthuoc, decimal? varKLuonguong, string varKGhichepkhac, byte? varBHiv, byte? varBNam, byte? varBLao, byte? varBTamthan, string varBKhac, int? varCosoDtri, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMacSua, string varIpMacTao, string varLastAction)
		{
			MethaKhamDtri methaKhamDtri = new MethaKhamDtri();
			methaKhamDtri.MaDieutri = varMaDieutri;
			methaKhamDtri.IdBenhnhan = varIdBenhnhan;
			methaKhamDtri.MaLoaikham = varMaLoaikham;
			methaKhamDtri.HuongDexuat = varHuongDexuat;
			methaKhamDtri.SongayKham = varSongayKham;
			methaKhamDtri.NgayBatdau = varNgayBatdau;
			methaKhamDtri.NgayKetthuc = varNgayKetthuc;
			methaKhamDtri.IdBacsyKham = varIdBacsyKham;
			methaKhamDtri.NgaykhamGannhat = varNgaykhamGannhat;
			methaKhamDtri.KThemmatuy = varKThemmatuy;
			methaKhamDtri.KNgatmuiorhathoi = varKNgatmuiorhathoi;
			methaKhamDtri.KChaynuocmat = varKChaynuocmat;
			methaKhamDtri.KDaucoorchuotrut = varKDaucoorchuotrut;
			methaKhamDtri.KCocungbung = varKCocungbung;
			methaKhamDtri.KBuonnonornon = varKBuonnonornon;
			methaKhamDtri.KTieuchay = varKTieuchay;
			methaKhamDtri.KKichthuocdongtu = varKKichthuocdongtu;
			methaKhamDtri.KNoidagaoronlanh = varKNoidagaoronlanh;
			methaKhamDtri.KNhiptim = varKNhiptim;
			methaKhamDtri.KHuyetap = varKHuyetap;
			methaKhamDtri.KCannang = varKCannang;
			methaKhamDtri.KNgap = varKNgap;
			methaKhamDtri.KNgukhongyen = varKNgukhongyen;
			methaKhamDtri.KGiouongthuoc = varKGiouongthuoc;
			methaKhamDtri.KLuonguong = varKLuonguong;
			methaKhamDtri.KGhichepkhac = varKGhichepkhac;
			methaKhamDtri.BHiv = varBHiv;
			methaKhamDtri.BNam = varBNam;
			methaKhamDtri.BLao = varBLao;
			methaKhamDtri.BTamthan = varBTamthan;
			methaKhamDtri.BKhac = varBKhac;
			methaKhamDtri.CosoDtri = varCosoDtri;
			methaKhamDtri.NguoiTao = varNguoiTao;
			methaKhamDtri.NgayTao = varNgayTao;
			methaKhamDtri.NguoiSua = varNguoiSua;
			methaKhamDtri.NgaySua = varNgaySua;
			methaKhamDtri.IpMacSua = varIpMacSua;
			methaKhamDtri.IpMacTao = varIpMacTao;
			methaKhamDtri.LastAction = varLastAction;
			if (HttpContext.Current != null)
			{
				methaKhamDtri.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaKhamDtri.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x000B5C88 File Offset: 0x000B3E88
		public static void Update(long varIdKham, string varMaDieutri, long varIdBenhnhan, string varMaLoaikham, string varHuongDexuat, short? varSongayKham, DateTime? varNgayBatdau, DateTime? varNgayKetthuc, short varIdBacsyKham, DateTime? varNgaykhamGannhat, byte? varKThemmatuy, byte? varKNgatmuiorhathoi, byte? varKChaynuocmat, byte? varKDaucoorchuotrut, byte? varKCocungbung, byte? varKBuonnonornon, byte? varKTieuchay, string varKKichthuocdongtu, byte? varKNoidagaoronlanh, string varKNhiptim, string varKHuyetap, string varKCannang, byte? varKNgap, string varKNgukhongyen, string varKGiouongthuoc, decimal? varKLuonguong, string varKGhichepkhac, byte? varBHiv, byte? varBNam, byte? varBLao, byte? varBTamthan, string varBKhac, int? varCosoDtri, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, string varIpMacSua, string varIpMacTao, string varLastAction)
		{
			MethaKhamDtri methaKhamDtri = new MethaKhamDtri();
			methaKhamDtri.IdKham = varIdKham;
			methaKhamDtri.MaDieutri = varMaDieutri;
			methaKhamDtri.IdBenhnhan = varIdBenhnhan;
			methaKhamDtri.MaLoaikham = varMaLoaikham;
			methaKhamDtri.HuongDexuat = varHuongDexuat;
			methaKhamDtri.SongayKham = varSongayKham;
			methaKhamDtri.NgayBatdau = varNgayBatdau;
			methaKhamDtri.NgayKetthuc = varNgayKetthuc;
			methaKhamDtri.IdBacsyKham = varIdBacsyKham;
			methaKhamDtri.NgaykhamGannhat = varNgaykhamGannhat;
			methaKhamDtri.KThemmatuy = varKThemmatuy;
			methaKhamDtri.KNgatmuiorhathoi = varKNgatmuiorhathoi;
			methaKhamDtri.KChaynuocmat = varKChaynuocmat;
			methaKhamDtri.KDaucoorchuotrut = varKDaucoorchuotrut;
			methaKhamDtri.KCocungbung = varKCocungbung;
			methaKhamDtri.KBuonnonornon = varKBuonnonornon;
			methaKhamDtri.KTieuchay = varKTieuchay;
			methaKhamDtri.KKichthuocdongtu = varKKichthuocdongtu;
			methaKhamDtri.KNoidagaoronlanh = varKNoidagaoronlanh;
			methaKhamDtri.KNhiptim = varKNhiptim;
			methaKhamDtri.KHuyetap = varKHuyetap;
			methaKhamDtri.KCannang = varKCannang;
			methaKhamDtri.KNgap = varKNgap;
			methaKhamDtri.KNgukhongyen = varKNgukhongyen;
			methaKhamDtri.KGiouongthuoc = varKGiouongthuoc;
			methaKhamDtri.KLuonguong = varKLuonguong;
			methaKhamDtri.KGhichepkhac = varKGhichepkhac;
			methaKhamDtri.BHiv = varBHiv;
			methaKhamDtri.BNam = varBNam;
			methaKhamDtri.BLao = varBLao;
			methaKhamDtri.BTamthan = varBTamthan;
			methaKhamDtri.BKhac = varBKhac;
			methaKhamDtri.CosoDtri = varCosoDtri;
			methaKhamDtri.NguoiTao = varNguoiTao;
			methaKhamDtri.NgayTao = varNgayTao;
			methaKhamDtri.NguoiSua = varNguoiSua;
			methaKhamDtri.NgaySua = varNgaySua;
			methaKhamDtri.IpMacSua = varIpMacSua;
			methaKhamDtri.IpMacTao = varIpMacTao;
			methaKhamDtri.LastAction = varLastAction;
			methaKhamDtri.IsNew = false;
			if (HttpContext.Current != null)
			{
				methaKhamDtri.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				methaKhamDtri.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x06002F6A RID: 12138 RVA: 0x000B5E48 File Offset: 0x000B4048
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[0];
			}
		}

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x000B5E6C File Offset: 0x000B406C
		public static TableSchema.TableColumn MaDieutriColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[1];
			}
		}

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x000B5E90 File Offset: 0x000B4090
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[2];
			}
		}

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x000B5EB4 File Offset: 0x000B40B4
		public static TableSchema.TableColumn MaLoaikhamColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[3];
			}
		}

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x000B5ED8 File Offset: 0x000B40D8
		public static TableSchema.TableColumn HuongDexuatColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[4];
			}
		}

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x000B5EFC File Offset: 0x000B40FC
		public static TableSchema.TableColumn SongayKhamColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[5];
			}
		}

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x06002F70 RID: 12144 RVA: 0x000B5F20 File Offset: 0x000B4120
		public static TableSchema.TableColumn NgayBatdauColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[6];
			}
		}

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x000B5F44 File Offset: 0x000B4144
		public static TableSchema.TableColumn NgayKetthucColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[7];
			}
		}

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06002F72 RID: 12146 RVA: 0x000B5F68 File Offset: 0x000B4168
		public static TableSchema.TableColumn IdBacsyKhamColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[8];
			}
		}

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06002F73 RID: 12147 RVA: 0x000B5F8C File Offset: 0x000B418C
		public static TableSchema.TableColumn NgaykhamGannhatColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[9];
			}
		}

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06002F74 RID: 12148 RVA: 0x000B5FB0 File Offset: 0x000B41B0
		public static TableSchema.TableColumn KThemmatuyColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[10];
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x000B5FD4 File Offset: 0x000B41D4
		public static TableSchema.TableColumn KNgatmuiorhathoiColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[11];
			}
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06002F76 RID: 12150 RVA: 0x000B5FF8 File Offset: 0x000B41F8
		public static TableSchema.TableColumn KChaynuocmatColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[12];
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x000B601C File Offset: 0x000B421C
		public static TableSchema.TableColumn KDaucoorchuotrutColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[13];
			}
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06002F78 RID: 12152 RVA: 0x000B6040 File Offset: 0x000B4240
		public static TableSchema.TableColumn KCocungbungColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[14];
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x06002F79 RID: 12153 RVA: 0x000B6064 File Offset: 0x000B4264
		public static TableSchema.TableColumn KBuonnonornonColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[15];
			}
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06002F7A RID: 12154 RVA: 0x000B6088 File Offset: 0x000B4288
		public static TableSchema.TableColumn KTieuchayColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[16];
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06002F7B RID: 12155 RVA: 0x000B60AC File Offset: 0x000B42AC
		public static TableSchema.TableColumn KKichthuocdongtuColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[17];
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06002F7C RID: 12156 RVA: 0x000B60D0 File Offset: 0x000B42D0
		public static TableSchema.TableColumn KNoidagaoronlanhColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[18];
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06002F7D RID: 12157 RVA: 0x000B60F4 File Offset: 0x000B42F4
		public static TableSchema.TableColumn KNhiptimColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[19];
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06002F7E RID: 12158 RVA: 0x000B6118 File Offset: 0x000B4318
		public static TableSchema.TableColumn KHuyetapColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[20];
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06002F7F RID: 12159 RVA: 0x000B613C File Offset: 0x000B433C
		public static TableSchema.TableColumn KCannangColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[21];
			}
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06002F80 RID: 12160 RVA: 0x000B6160 File Offset: 0x000B4360
		public static TableSchema.TableColumn KNgapColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[22];
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x000B6184 File Offset: 0x000B4384
		public static TableSchema.TableColumn KNgukhongyenColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[23];
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06002F82 RID: 12162 RVA: 0x000B61A8 File Offset: 0x000B43A8
		public static TableSchema.TableColumn KGiouongthuocColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[24];
			}
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x000B61CC File Offset: 0x000B43CC
		public static TableSchema.TableColumn KLuonguongColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[25];
			}
		}

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06002F84 RID: 12164 RVA: 0x000B61F0 File Offset: 0x000B43F0
		public static TableSchema.TableColumn KGhichepkhacColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[26];
			}
		}

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06002F85 RID: 12165 RVA: 0x000B6214 File Offset: 0x000B4414
		public static TableSchema.TableColumn BHivColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[27];
			}
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06002F86 RID: 12166 RVA: 0x000B6238 File Offset: 0x000B4438
		public static TableSchema.TableColumn BNamColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[28];
			}
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06002F87 RID: 12167 RVA: 0x000B625C File Offset: 0x000B445C
		public static TableSchema.TableColumn BLaoColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[29];
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06002F88 RID: 12168 RVA: 0x000B6280 File Offset: 0x000B4480
		public static TableSchema.TableColumn BTamthanColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[30];
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x000B62A4 File Offset: 0x000B44A4
		public static TableSchema.TableColumn BKhacColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[31];
			}
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x06002F8A RID: 12170 RVA: 0x000B62C8 File Offset: 0x000B44C8
		public static TableSchema.TableColumn CosoDtriColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[32];
			}
		}

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x06002F8B RID: 12171 RVA: 0x000B62EC File Offset: 0x000B44EC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[33];
			}
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06002F8C RID: 12172 RVA: 0x000B6310 File Offset: 0x000B4510
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[34];
			}
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06002F8D RID: 12173 RVA: 0x000B6334 File Offset: 0x000B4534
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[35];
			}
		}

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06002F8E RID: 12174 RVA: 0x000B6358 File Offset: 0x000B4558
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[36];
			}
		}

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06002F8F RID: 12175 RVA: 0x000B637C File Offset: 0x000B457C
		public static TableSchema.TableColumn IpMacSuaColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[37];
			}
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06002F90 RID: 12176 RVA: 0x000B63A0 File Offset: 0x000B45A0
		public static TableSchema.TableColumn IpMacTaoColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[38];
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06002F91 RID: 12177 RVA: 0x000B63C4 File Offset: 0x000B45C4
		public static TableSchema.TableColumn LastActionColumn
		{
			get
			{
				return MethaKhamDtri.Schema.Columns[39];
			}
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000B63E8 File Offset: 0x000B45E8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x000B6400 File Offset: 0x000B4600
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x000B6418 File Offset: 0x000B4618
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x000B6420 File Offset: 0x000B4620
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x000B6429 File Offset: 0x000B4629
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x000B6432 File Offset: 0x000B4632
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x000B643C File Offset: 0x000B463C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x000B6454 File Offset: 0x000B4654
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x000B646C File Offset: 0x000B466C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x000B6484 File Offset: 0x000B4684
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x000B649C File Offset: 0x000B469C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x000B64B4 File Offset: 0x000B46B4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x000B64CB File Offset: 0x000B46CB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x000B64D3 File Offset: 0x000B46D3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x000B64DB File Offset: 0x000B46DB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x000B64E4 File Offset: 0x000B46E4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x000B64FC File Offset: 0x000B46FC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x000B6514 File Offset: 0x000B4714
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x000B652C File Offset: 0x000B472C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x000B6543 File Offset: 0x000B4743
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x000B6550 File Offset: 0x000B4750
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x000B6568 File Offset: 0x000B4768
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x000B6580 File Offset: 0x000B4780
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x000B6598 File Offset: 0x000B4798
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x000B65B0 File Offset: 0x000B47B0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x000B65C8 File Offset: 0x000B47C8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x000B65D4 File Offset: 0x000B47D4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x000B65EB File Offset: 0x000B47EB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x000B65F4 File Offset: 0x000B47F4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x000B6600 File Offset: 0x000B4800
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x000B6617 File Offset: 0x000B4817
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x000B661F File Offset: 0x000B481F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x000B6627 File Offset: 0x000B4827
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x000B6630 File Offset: 0x000B4830
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x000B6647 File Offset: 0x000B4847
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x000B6650 File Offset: 0x000B4850
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x000B6667 File Offset: 0x000B4867
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x000B6670 File Offset: 0x000B4870
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x000B6688 File Offset: 0x000B4888
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x000B66A0 File Offset: 0x000B48A0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200015C RID: 348
		public struct Columns
		{
			// Token: 0x04000A08 RID: 2568
			public static string IdKham = "id_kham";

			// Token: 0x04000A09 RID: 2569
			public static string MaDieutri = "ma_dieutri";

			// Token: 0x04000A0A RID: 2570
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000A0B RID: 2571
			public static string MaLoaikham = "ma_loaikham";

			// Token: 0x04000A0C RID: 2572
			public static string HuongDexuat = "huong_dexuat";

			// Token: 0x04000A0D RID: 2573
			public static string SongayKham = "songay_kham";

			// Token: 0x04000A0E RID: 2574
			public static string NgayBatdau = "ngay_batdau";

			// Token: 0x04000A0F RID: 2575
			public static string NgayKetthuc = "ngay_ketthuc";

			// Token: 0x04000A10 RID: 2576
			public static string IdBacsyKham = "id_bacsy_kham";

			// Token: 0x04000A11 RID: 2577
			public static string NgaykhamGannhat = "ngaykham_gannhat";

			// Token: 0x04000A12 RID: 2578
			public static string KThemmatuy = "k_themmatuy";

			// Token: 0x04000A13 RID: 2579
			public static string KNgatmuiorhathoi = "k_ngatmuiorhathoi";

			// Token: 0x04000A14 RID: 2580
			public static string KChaynuocmat = "k_chaynuocmat";

			// Token: 0x04000A15 RID: 2581
			public static string KDaucoorchuotrut = "k_daucoorchuotrut";

			// Token: 0x04000A16 RID: 2582
			public static string KCocungbung = "k_cocungbung";

			// Token: 0x04000A17 RID: 2583
			public static string KBuonnonornon = "k_buonnonornon";

			// Token: 0x04000A18 RID: 2584
			public static string KTieuchay = "k_tieuchay";

			// Token: 0x04000A19 RID: 2585
			public static string KKichthuocdongtu = "k_kichthuocdongtu";

			// Token: 0x04000A1A RID: 2586
			public static string KNoidagaoronlanh = "k_noidagaoronlanh";

			// Token: 0x04000A1B RID: 2587
			public static string KNhiptim = "k_nhiptim";

			// Token: 0x04000A1C RID: 2588
			public static string KHuyetap = "k_huyetap";

			// Token: 0x04000A1D RID: 2589
			public static string KCannang = "k_cannang";

			// Token: 0x04000A1E RID: 2590
			public static string KNgap = "k_ngap";

			// Token: 0x04000A1F RID: 2591
			public static string KNgukhongyen = "k_ngukhongyen";

			// Token: 0x04000A20 RID: 2592
			public static string KGiouongthuoc = "k_giouongthuoc";

			// Token: 0x04000A21 RID: 2593
			public static string KLuonguong = "k_luonguong";

			// Token: 0x04000A22 RID: 2594
			public static string KGhichepkhac = "k_ghichepkhac";

			// Token: 0x04000A23 RID: 2595
			public static string BHiv = "b_hiv";

			// Token: 0x04000A24 RID: 2596
			public static string BNam = "b_nam";

			// Token: 0x04000A25 RID: 2597
			public static string BLao = "b_lao";

			// Token: 0x04000A26 RID: 2598
			public static string BTamthan = "b_tamthan";

			// Token: 0x04000A27 RID: 2599
			public static string BKhac = "b_khac";

			// Token: 0x04000A28 RID: 2600
			public static string CosoDtri = "coso_dtri";

			// Token: 0x04000A29 RID: 2601
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000A2A RID: 2602
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000A2B RID: 2603
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000A2C RID: 2604
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000A2D RID: 2605
			public static string IpMacSua = "ip_mac_sua";

			// Token: 0x04000A2E RID: 2606
			public static string IpMacTao = "ip_mac_tao";

			// Token: 0x04000A2F RID: 2607
			public static string LastAction = "last_action";
		}
	}
}
