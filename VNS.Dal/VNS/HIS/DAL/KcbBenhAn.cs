using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000087 RID: 135
	[Serializable]
	public class KcbBenhAn : ActiveRecord<KcbBenhAn>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000CD7 RID: 3287 RVA: 0x0002A8E4 File Offset: 0x00028AE4
		public KcbBenhAn()
		{
			KcbBenhAn.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0002A903 File Offset: 0x00028B03
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0002A910 File Offset: 0x00028B10
		public KcbBenhAn(bool useDatabaseDefaults)
		{
			KcbBenhAn.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0002A942 File Offset: 0x00028B42
		public KcbBenhAn(object keyID)
		{
			KcbBenhAn.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0002A962 File Offset: 0x00028B62
		public KcbBenhAn(string columnName, object columnValue)
		{
			KcbBenhAn.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0002A983 File Offset: 0x00028B83
		protected static void SetSQLProps()
		{
			KcbBenhAn.GetTableSchema();
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0002A98C File Offset: 0x00028B8C
		public static Query CreateQuery()
		{
			return new Query(KcbBenhAn.Schema);
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0002A9A8 File Offset: 0x00028BA8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbBenhAn>.BaseSchema == null)
				{
					KcbBenhAn.SetSQLProps();
				}
				return RecordBase<KcbBenhAn>.BaseSchema;
			}
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0002A9D4 File Offset: 0x00028BD4
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbBenhAn>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_benh_an", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID";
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
				tableColumn2.ColumnName = "SO_BENH_AN";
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
				tableColumn3.ColumnName = "LOAI_BA";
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
				tableColumn4.ColumnName = "ID_BNHAN";
				tableColumn4.DataType = DbType.Int64;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "MA_LUOTKHAM";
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
				tableColumn6.ColumnName = "NGAY_SINH";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 10;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "THANG_SINH";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 10;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "DAN_TOC";
				tableColumn8.DataType = DbType.String;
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
				tableColumn9.ColumnName = "NOI_LAMVIEC";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 250;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "THONGTIN_LHE";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 250;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "DTHOAI_LHE";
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
				tableColumn12.ColumnName = "CDOAN_GIOITHIEU";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 500;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "Y_TE";
				tableColumn13.DataType = DbType.Int16;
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
				tableColumn14.ColumnName = "LDO_VAOVIEN_MM";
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
				tableColumn15.ColumnName = "LDO_VAOVIEN_GSC";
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
				tableColumn16.ColumnName = "LDO_VAOVIEN_KNDN";
				tableColumn16.DataType = DbType.Int16;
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
				tableColumn17.ColumnName = "LDO_VAOVIEN_GTL";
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
				tableColumn18.ColumnName = "LDO_VAOVIEN_KHAC";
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
				tableColumn19.ColumnName = "HB_NAM";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 10;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "HB_NOI_CDOAN";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 500;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "HB_DIEU_TRI";
				tableColumn21.DataType = DbType.Int16;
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
				tableColumn22.ColumnName = "HB_TIEM_INSULIN";
				tableColumn22.DataType = DbType.Int16;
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
				tableColumn23.ColumnName = "HB_INSULIN_1";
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
				tableColumn24.ColumnName = "HB_INSULIN_2";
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
				tableColumn25.ColumnName = "HB_THUOCHA_DUONGHUYET";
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
				tableColumn26.ColumnName = "HB_HA";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 255;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "HB_RLLP";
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
				tableColumn28.ColumnName = "HB_THUOC_CHONGDONG";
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
				tableColumn29.ColumnName = "HTAI_MM";
				tableColumn29.DataType = DbType.Int16;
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
				tableColumn30.ColumnName = "HTAI_GAYSC";
				tableColumn30.DataType = DbType.Int16;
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
				tableColumn31.ColumnName = "HTAI_KG_DAU";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 10;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "HTAI_KG_SAU";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 10;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "HTAI_KHATNHIEU";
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
				tableColumn34.ColumnName = "HTAI_UONG";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 10;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "HTAI_DAINHIEU";
				tableColumn35.DataType = DbType.Int16;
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
				tableColumn36.ColumnName = "HTAI_DAI";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 10;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "HTAI_GIAMTL";
				tableColumn37.DataType = DbType.Int16;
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
				tableColumn38.ColumnName = "HTAI_KHAC";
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
				tableColumn39.ColumnName = "TSB_BT_CHUAPHATHIEN";
				tableColumn39.DataType = DbType.Int16;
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
				tableColumn40.ColumnName = "TSB_BT_NHOIMAUCOTIM";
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
				tableColumn41.ColumnName = "TSB_BT_NAM_NMCT";
				tableColumn41.DataType = DbType.String;
				tableColumn41.MaxLength = 10;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "TSB_BT_TBMN";
				tableColumn42.DataType = DbType.Int16;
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
				tableColumn43.ColumnName = "TSB_BT_NAM_TBMN";
				tableColumn43.DataType = DbType.String;
				tableColumn43.MaxLength = 10;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "TSB_HA_NAM";
				tableColumn44.DataType = DbType.String;
				tableColumn44.MaxLength = 10;
				tableColumn44.AutoIncrement = false;
				tableColumn44.IsNullable = true;
				tableColumn44.IsPrimaryKey = false;
				tableColumn44.IsForeignKey = false;
				tableColumn44.IsReadOnly = false;
				tableColumn44.DefaultSetting = "";
				tableColumn44.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn44);
				TableSchema.TableColumn tableColumn45 = new TableSchema.TableColumn(table);
				tableColumn45.ColumnName = "TSB_HA_MAX";
				tableColumn45.DataType = DbType.String;
				tableColumn45.MaxLength = 10;
				tableColumn45.AutoIncrement = false;
				tableColumn45.IsNullable = true;
				tableColumn45.IsPrimaryKey = false;
				tableColumn45.IsForeignKey = false;
				tableColumn45.IsReadOnly = false;
				tableColumn45.DefaultSetting = "";
				tableColumn45.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn45);
				TableSchema.TableColumn tableColumn46 = new TableSchema.TableColumn(table);
				tableColumn46.ColumnName = "TSB_BT_CON4000";
				tableColumn46.DataType = DbType.Int16;
				tableColumn46.MaxLength = 0;
				tableColumn46.AutoIncrement = false;
				tableColumn46.IsNullable = true;
				tableColumn46.IsPrimaryKey = false;
				tableColumn46.IsForeignKey = false;
				tableColumn46.IsReadOnly = false;
				tableColumn46.DefaultSetting = "";
				tableColumn46.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn46);
				TableSchema.TableColumn tableColumn47 = new TableSchema.TableColumn(table);
				tableColumn47.ColumnName = "TSB_BT_KHAC";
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
				tableColumn48.ColumnName = "TSGD_DTD";
				tableColumn48.DataType = DbType.Int16;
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
				tableColumn49.ColumnName = "TSGD_TANGHUYETAP";
				tableColumn49.DataType = DbType.Int16;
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
				tableColumn50.ColumnName = "TSGD_NHOIMAUCOTIM";
				tableColumn50.DataType = DbType.Int16;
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
				tableColumn51.ColumnName = "TSGD_KHAC";
				tableColumn51.DataType = DbType.String;
				tableColumn51.MaxLength = 255;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "KCB_MATNUOC";
				tableColumn52.DataType = DbType.Int16;
				tableColumn52.MaxLength = 0;
				tableColumn52.AutoIncrement = false;
				tableColumn52.IsNullable = true;
				tableColumn52.IsPrimaryKey = false;
				tableColumn52.IsForeignKey = false;
				tableColumn52.IsReadOnly = false;
				tableColumn52.DefaultSetting = "";
				tableColumn52.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn52);
				TableSchema.TableColumn tableColumn53 = new TableSchema.TableColumn(table);
				tableColumn53.ColumnName = "KCB_XUATHUYET";
				tableColumn53.DataType = DbType.Int16;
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
				tableColumn54.ColumnName = "KCB_PHU";
				tableColumn54.DataType = DbType.Int16;
				tableColumn54.MaxLength = 0;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "KCB_TOANTHAN_KHAC";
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
				tableColumn56.ColumnName = "KCB_NHIPTIM";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 50;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				tableColumn56.DefaultSetting = "";
				tableColumn56.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "KCB_TTHAI_NHIPTIM";
				tableColumn57.DataType = DbType.Int16;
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
				tableColumn58.ColumnName = "KCB_TIENGTIM";
				tableColumn58.DataType = DbType.String;
				tableColumn58.MaxLength = 50;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				tableColumn58.DefaultSetting = "";
				tableColumn58.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "KCB_HOHAP";
				tableColumn59.DataType = DbType.String;
				tableColumn59.MaxLength = 255;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				tableColumn59.DefaultSetting = "";
				tableColumn59.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "KCB_BUNG";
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
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "KCB_CHANPHAI";
				tableColumn61.DataType = DbType.Int16;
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
				tableColumn62.ColumnName = "KCB_CHANPHAI_KHAC";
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
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "KCB_CHANTRAI";
				tableColumn63.DataType = DbType.Int16;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				tableColumn63.DefaultSetting = "";
				tableColumn63.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "KCB_CHANTRAI_KHAC";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 50;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				tableColumn64.DefaultSetting = "";
				tableColumn64.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "KCB_MATPHAI";
				tableColumn65.DataType = DbType.String;
				tableColumn65.MaxLength = 255;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				tableColumn65.DefaultSetting = "";
				tableColumn65.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "KCB_MATTRAI";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 255;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				tableColumn66.DefaultSetting = "";
				tableColumn66.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn66);
				TableSchema.TableColumn tableColumn67 = new TableSchema.TableColumn(table);
				tableColumn67.ColumnName = "KCB_RANGHAMMAT";
				tableColumn67.DataType = DbType.String;
				tableColumn67.MaxLength = 255;
				tableColumn67.AutoIncrement = false;
				tableColumn67.IsNullable = true;
				tableColumn67.IsPrimaryKey = false;
				tableColumn67.IsForeignKey = false;
				tableColumn67.IsReadOnly = false;
				tableColumn67.DefaultSetting = "";
				tableColumn67.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn67);
				TableSchema.TableColumn tableColumn68 = new TableSchema.TableColumn(table);
				tableColumn68.ColumnName = "KCB_TKINH_KHAC";
				tableColumn68.DataType = DbType.String;
				tableColumn68.MaxLength = 255;
				tableColumn68.AutoIncrement = false;
				tableColumn68.IsNullable = true;
				tableColumn68.IsPrimaryKey = false;
				tableColumn68.IsForeignKey = false;
				tableColumn68.IsReadOnly = false;
				tableColumn68.DefaultSetting = "";
				tableColumn68.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn68);
				TableSchema.TableColumn tableColumn69 = new TableSchema.TableColumn(table);
				tableColumn69.ColumnName = "KCB_MACH";
				tableColumn69.DataType = DbType.String;
				tableColumn69.MaxLength = 10;
				tableColumn69.AutoIncrement = false;
				tableColumn69.IsNullable = true;
				tableColumn69.IsPrimaryKey = false;
				tableColumn69.IsForeignKey = false;
				tableColumn69.IsReadOnly = false;
				tableColumn69.DefaultSetting = "";
				tableColumn69.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn69);
				TableSchema.TableColumn tableColumn70 = new TableSchema.TableColumn(table);
				tableColumn70.ColumnName = "KCB_NHIETDO";
				tableColumn70.DataType = DbType.String;
				tableColumn70.MaxLength = 10;
				tableColumn70.AutoIncrement = false;
				tableColumn70.IsNullable = true;
				tableColumn70.IsPrimaryKey = false;
				tableColumn70.IsForeignKey = false;
				tableColumn70.IsReadOnly = false;
				tableColumn70.DefaultSetting = "";
				tableColumn70.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn70);
				TableSchema.TableColumn tableColumn71 = new TableSchema.TableColumn(table);
				tableColumn71.ColumnName = "KCB_HUYETAP_1";
				tableColumn71.DataType = DbType.String;
				tableColumn71.MaxLength = 10;
				tableColumn71.AutoIncrement = false;
				tableColumn71.IsNullable = true;
				tableColumn71.IsPrimaryKey = false;
				tableColumn71.IsForeignKey = false;
				tableColumn71.IsReadOnly = false;
				tableColumn71.DefaultSetting = "";
				tableColumn71.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn71);
				TableSchema.TableColumn tableColumn72 = new TableSchema.TableColumn(table);
				tableColumn72.ColumnName = "KCB_HUYETAP_2";
				tableColumn72.DataType = DbType.String;
				tableColumn72.MaxLength = 10;
				tableColumn72.AutoIncrement = false;
				tableColumn72.IsNullable = true;
				tableColumn72.IsPrimaryKey = false;
				tableColumn72.IsForeignKey = false;
				tableColumn72.IsReadOnly = false;
				tableColumn72.DefaultSetting = "";
				tableColumn72.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn72);
				TableSchema.TableColumn tableColumn73 = new TableSchema.TableColumn(table);
				tableColumn73.ColumnName = "KCB_NHIPTHO";
				tableColumn73.DataType = DbType.String;
				tableColumn73.MaxLength = 10;
				tableColumn73.AutoIncrement = false;
				tableColumn73.IsNullable = true;
				tableColumn73.IsPrimaryKey = false;
				tableColumn73.IsForeignKey = false;
				tableColumn73.IsReadOnly = false;
				tableColumn73.DefaultSetting = "";
				tableColumn73.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn73);
				TableSchema.TableColumn tableColumn74 = new TableSchema.TableColumn(table);
				tableColumn74.ColumnName = "KCB_CANNANG";
				tableColumn74.DataType = DbType.String;
				tableColumn74.MaxLength = 50;
				tableColumn74.AutoIncrement = false;
				tableColumn74.IsNullable = true;
				tableColumn74.IsPrimaryKey = false;
				tableColumn74.IsForeignKey = false;
				tableColumn74.IsReadOnly = false;
				tableColumn74.DefaultSetting = "";
				tableColumn74.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn74);
				TableSchema.TableColumn tableColumn75 = new TableSchema.TableColumn(table);
				tableColumn75.ColumnName = "KCB_CHIEUCAO";
				tableColumn75.DataType = DbType.String;
				tableColumn75.MaxLength = 10;
				tableColumn75.AutoIncrement = false;
				tableColumn75.IsNullable = true;
				tableColumn75.IsPrimaryKey = false;
				tableColumn75.IsForeignKey = false;
				tableColumn75.IsReadOnly = false;
				tableColumn75.DefaultSetting = "";
				tableColumn75.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn75);
				TableSchema.TableColumn tableColumn76 = new TableSchema.TableColumn(table);
				tableColumn76.ColumnName = "KCB_BMI";
				tableColumn76.DataType = DbType.String;
				tableColumn76.MaxLength = 50;
				tableColumn76.AutoIncrement = false;
				tableColumn76.IsNullable = true;
				tableColumn76.IsPrimaryKey = false;
				tableColumn76.IsForeignKey = false;
				tableColumn76.IsReadOnly = false;
				tableColumn76.DefaultSetting = "";
				tableColumn76.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn76);
				TableSchema.TableColumn tableColumn77 = new TableSchema.TableColumn(table);
				tableColumn77.ColumnName = "KCB_TOMTAT_CLS_CHINH";
				tableColumn77.DataType = DbType.String;
				tableColumn77.MaxLength = 2000;
				tableColumn77.AutoIncrement = false;
				tableColumn77.IsNullable = true;
				tableColumn77.IsPrimaryKey = false;
				tableColumn77.IsForeignKey = false;
				tableColumn77.IsReadOnly = false;
				tableColumn77.DefaultSetting = "";
				tableColumn77.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn77);
				TableSchema.TableColumn tableColumn78 = new TableSchema.TableColumn(table);
				tableColumn78.ColumnName = "KCB_CDOAN_BDAU";
				tableColumn78.DataType = DbType.String;
				tableColumn78.MaxLength = 2000;
				tableColumn78.AutoIncrement = false;
				tableColumn78.IsNullable = true;
				tableColumn78.IsPrimaryKey = false;
				tableColumn78.IsForeignKey = false;
				tableColumn78.IsReadOnly = false;
				tableColumn78.DefaultSetting = "";
				tableColumn78.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn78);
				TableSchema.TableColumn tableColumn79 = new TableSchema.TableColumn(table);
				tableColumn79.ColumnName = "KCB_DA_XLY";
				tableColumn79.DataType = DbType.String;
				tableColumn79.MaxLength = 1000;
				tableColumn79.AutoIncrement = false;
				tableColumn79.IsNullable = true;
				tableColumn79.IsPrimaryKey = false;
				tableColumn79.IsForeignKey = false;
				tableColumn79.IsReadOnly = false;
				tableColumn79.DefaultSetting = "";
				tableColumn79.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn79);
				TableSchema.TableColumn tableColumn80 = new TableSchema.TableColumn(table);
				tableColumn80.ColumnName = "KCB_CDOAN_RAVIEN";
				tableColumn80.DataType = DbType.String;
				tableColumn80.MaxLength = 1000;
				tableColumn80.AutoIncrement = false;
				tableColumn80.IsNullable = true;
				tableColumn80.IsPrimaryKey = false;
				tableColumn80.IsForeignKey = false;
				tableColumn80.IsReadOnly = false;
				tableColumn80.DefaultSetting = "";
				tableColumn80.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn80);
				TableSchema.TableColumn tableColumn81 = new TableSchema.TableColumn(table);
				tableColumn81.ColumnName = "KCB_DTRI_TUNGAY";
				tableColumn81.DataType = DbType.DateTime;
				tableColumn81.MaxLength = 0;
				tableColumn81.AutoIncrement = false;
				tableColumn81.IsNullable = true;
				tableColumn81.IsPrimaryKey = false;
				tableColumn81.IsForeignKey = false;
				tableColumn81.IsReadOnly = false;
				tableColumn81.DefaultSetting = "";
				tableColumn81.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn81);
				TableSchema.TableColumn tableColumn82 = new TableSchema.TableColumn(table);
				tableColumn82.ColumnName = "KCB_DTRI_DENNGAY";
				tableColumn82.DataType = DbType.DateTime;
				tableColumn82.MaxLength = 0;
				tableColumn82.AutoIncrement = false;
				tableColumn82.IsNullable = true;
				tableColumn82.IsPrimaryKey = false;
				tableColumn82.IsForeignKey = false;
				tableColumn82.IsReadOnly = false;
				tableColumn82.DefaultSetting = "";
				tableColumn82.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn82);
				TableSchema.TableColumn tableColumn83 = new TableSchema.TableColumn(table);
				tableColumn83.ColumnName = "TKBA_QTRINH_BENHLY_DBIEN_CLS";
				tableColumn83.DataType = DbType.String;
				tableColumn83.MaxLength = 2000;
				tableColumn83.AutoIncrement = false;
				tableColumn83.IsNullable = true;
				tableColumn83.IsPrimaryKey = false;
				tableColumn83.IsForeignKey = false;
				tableColumn83.IsReadOnly = false;
				tableColumn83.DefaultSetting = "";
				tableColumn83.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn83);
				TableSchema.TableColumn tableColumn84 = new TableSchema.TableColumn(table);
				tableColumn84.ColumnName = "TKBA_PPHAP_DTRI";
				tableColumn84.DataType = DbType.String;
				tableColumn84.MaxLength = 2000;
				tableColumn84.AutoIncrement = false;
				tableColumn84.IsNullable = true;
				tableColumn84.IsPrimaryKey = false;
				tableColumn84.IsForeignKey = false;
				tableColumn84.IsReadOnly = false;
				tableColumn84.DefaultSetting = "";
				tableColumn84.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn84);
				TableSchema.TableColumn tableColumn85 = new TableSchema.TableColumn(table);
				tableColumn85.ColumnName = "TRANG_THAI";
				tableColumn85.DataType = DbType.Int16;
				tableColumn85.MaxLength = 0;
				tableColumn85.AutoIncrement = false;
				tableColumn85.IsNullable = true;
				tableColumn85.IsPrimaryKey = false;
				tableColumn85.IsForeignKey = false;
				tableColumn85.IsReadOnly = false;
				tableColumn85.DefaultSetting = "";
				tableColumn85.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn85);
				TableSchema.TableColumn tableColumn86 = new TableSchema.TableColumn(table);
				tableColumn86.ColumnName = "NAM_SINH";
				tableColumn86.DataType = DbType.Int16;
				tableColumn86.MaxLength = 0;
				tableColumn86.AutoIncrement = false;
				tableColumn86.IsNullable = true;
				tableColumn86.IsPrimaryKey = false;
				tableColumn86.IsForeignKey = false;
				tableColumn86.IsReadOnly = false;
				tableColumn86.DefaultSetting = "";
				tableColumn86.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn86);
				TableSchema.TableColumn tableColumn87 = new TableSchema.TableColumn(table);
				tableColumn87.ColumnName = "DIA_CHI";
				tableColumn87.DataType = DbType.String;
				tableColumn87.MaxLength = 200;
				tableColumn87.AutoIncrement = false;
				tableColumn87.IsNullable = true;
				tableColumn87.IsPrimaryKey = false;
				tableColumn87.IsForeignKey = false;
				tableColumn87.IsReadOnly = false;
				tableColumn87.DefaultSetting = "";
				tableColumn87.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn87);
				TableSchema.TableColumn tableColumn88 = new TableSchema.TableColumn(table);
				tableColumn88.ColumnName = "DOI_TUONG";
				tableColumn88.DataType = DbType.String;
				tableColumn88.MaxLength = 15;
				tableColumn88.AutoIncrement = false;
				tableColumn88.IsNullable = true;
				tableColumn88.IsPrimaryKey = false;
				tableColumn88.IsForeignKey = false;
				tableColumn88.IsReadOnly = false;
				tableColumn88.DefaultSetting = "";
				tableColumn88.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn88);
				TableSchema.TableColumn tableColumn89 = new TableSchema.TableColumn(table);
				tableColumn89.ColumnName = "SO_BHYT";
				tableColumn89.DataType = DbType.String;
				tableColumn89.MaxLength = 20;
				tableColumn89.AutoIncrement = false;
				tableColumn89.IsNullable = true;
				tableColumn89.IsPrimaryKey = false;
				tableColumn89.IsForeignKey = false;
				tableColumn89.IsReadOnly = false;
				tableColumn89.DefaultSetting = "";
				tableColumn89.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn89);
				TableSchema.TableColumn tableColumn90 = new TableSchema.TableColumn(table);
				tableColumn90.ColumnName = "ICD_BENH_CHNH";
				tableColumn90.DataType = DbType.String;
				tableColumn90.MaxLength = 10;
				tableColumn90.AutoIncrement = false;
				tableColumn90.IsNullable = true;
				tableColumn90.IsPrimaryKey = false;
				tableColumn90.IsForeignKey = false;
				tableColumn90.IsReadOnly = false;
				tableColumn90.DefaultSetting = "";
				tableColumn90.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn90);
				TableSchema.TableColumn tableColumn91 = new TableSchema.TableColumn(table);
				tableColumn91.ColumnName = "TEN_BENH_CHINH";
				tableColumn91.DataType = DbType.String;
				tableColumn91.MaxLength = 100;
				tableColumn91.AutoIncrement = false;
				tableColumn91.IsNullable = true;
				tableColumn91.IsPrimaryKey = false;
				tableColumn91.IsForeignKey = false;
				tableColumn91.IsReadOnly = false;
				tableColumn91.DefaultSetting = "";
				tableColumn91.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn91);
				TableSchema.TableColumn tableColumn92 = new TableSchema.TableColumn(table);
				tableColumn92.ColumnName = "ICD_BENH_PHU";
				tableColumn92.DataType = DbType.String;
				tableColumn92.MaxLength = 30;
				tableColumn92.AutoIncrement = false;
				tableColumn92.IsNullable = true;
				tableColumn92.IsPrimaryKey = false;
				tableColumn92.IsForeignKey = false;
				tableColumn92.IsReadOnly = false;
				tableColumn92.DefaultSetting = "";
				tableColumn92.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn92);
				TableSchema.TableColumn tableColumn93 = new TableSchema.TableColumn(table);
				tableColumn93.ColumnName = "TEN_BENH_PHU";
				tableColumn93.DataType = DbType.String;
				tableColumn93.MaxLength = 500;
				tableColumn93.AutoIncrement = false;
				tableColumn93.IsNullable = true;
				tableColumn93.IsPrimaryKey = false;
				tableColumn93.IsForeignKey = false;
				tableColumn93.IsReadOnly = false;
				tableColumn93.DefaultSetting = "";
				tableColumn93.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn93);
				TableSchema.TableColumn tableColumn94 = new TableSchema.TableColumn(table);
				tableColumn94.ColumnName = "TKBA_TOMTAT_KQ_CLS";
				tableColumn94.DataType = DbType.String;
				tableColumn94.MaxLength = 500;
				tableColumn94.AutoIncrement = false;
				tableColumn94.IsNullable = true;
				tableColumn94.IsPrimaryKey = false;
				tableColumn94.IsForeignKey = false;
				tableColumn94.IsReadOnly = false;
				tableColumn94.DefaultSetting = "";
				tableColumn94.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn94);
				TableSchema.TableColumn tableColumn95 = new TableSchema.TableColumn(table);
				tableColumn95.ColumnName = "TKBA_TT_RAVIEN";
				tableColumn95.DataType = DbType.String;
				tableColumn95.MaxLength = 200;
				tableColumn95.AutoIncrement = false;
				tableColumn95.IsNullable = true;
				tableColumn95.IsPrimaryKey = false;
				tableColumn95.IsForeignKey = false;
				tableColumn95.IsReadOnly = false;
				tableColumn95.DefaultSetting = "";
				tableColumn95.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn95);
				TableSchema.TableColumn tableColumn96 = new TableSchema.TableColumn(table);
				tableColumn96.ColumnName = "TKBA_HUONG_TT_TIEPTHEO";
				tableColumn96.DataType = DbType.String;
				tableColumn96.MaxLength = 200;
				tableColumn96.AutoIncrement = false;
				tableColumn96.IsNullable = true;
				tableColumn96.IsPrimaryKey = false;
				tableColumn96.IsForeignKey = false;
				tableColumn96.IsReadOnly = false;
				tableColumn96.DefaultSetting = "";
				tableColumn96.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn96);
				TableSchema.TableColumn tableColumn97 = new TableSchema.TableColumn(table);
				tableColumn97.ColumnName = "TG_LLVV_MM";
				tableColumn97.DataType = DbType.Int16;
				tableColumn97.MaxLength = 0;
				tableColumn97.AutoIncrement = false;
				tableColumn97.IsNullable = true;
				tableColumn97.IsPrimaryKey = false;
				tableColumn97.IsForeignKey = false;
				tableColumn97.IsReadOnly = false;
				tableColumn97.DefaultSetting = "";
				tableColumn97.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn97);
				TableSchema.TableColumn tableColumn98 = new TableSchema.TableColumn(table);
				tableColumn98.ColumnName = "TG_LDVV_GSC";
				tableColumn98.DataType = DbType.Int16;
				tableColumn98.MaxLength = 0;
				tableColumn98.AutoIncrement = false;
				tableColumn98.IsNullable = true;
				tableColumn98.IsPrimaryKey = false;
				tableColumn98.IsForeignKey = false;
				tableColumn98.IsReadOnly = false;
				tableColumn98.DefaultSetting = "";
				tableColumn98.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn98);
				TableSchema.TableColumn tableColumn99 = new TableSchema.TableColumn(table);
				tableColumn99.ColumnName = "TG_LDVV_RCT";
				tableColumn99.DataType = DbType.Int16;
				tableColumn99.MaxLength = 0;
				tableColumn99.AutoIncrement = false;
				tableColumn99.IsNullable = true;
				tableColumn99.IsPrimaryKey = false;
				tableColumn99.IsForeignKey = false;
				tableColumn99.IsReadOnly = false;
				tableColumn99.DefaultSetting = "";
				tableColumn99.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn99);
				TableSchema.TableColumn tableColumn100 = new TableSchema.TableColumn(table);
				tableColumn100.ColumnName = "TG_LDVV_CT";
				tableColumn100.DataType = DbType.Int16;
				tableColumn100.MaxLength = 0;
				tableColumn100.AutoIncrement = false;
				tableColumn100.IsNullable = true;
				tableColumn100.IsPrimaryKey = false;
				tableColumn100.IsForeignKey = false;
				tableColumn100.IsReadOnly = false;
				tableColumn100.DefaultSetting = "";
				tableColumn100.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn100);
				TableSchema.TableColumn tableColumn101 = new TableSchema.TableColumn(table);
				tableColumn101.ColumnName = "TG_LDVV_ML";
				tableColumn101.DataType = DbType.Int16;
				tableColumn101.MaxLength = 0;
				tableColumn101.AutoIncrement = false;
				tableColumn101.IsNullable = true;
				tableColumn101.IsPrimaryKey = false;
				tableColumn101.IsForeignKey = false;
				tableColumn101.IsReadOnly = false;
				tableColumn101.DefaultSetting = "";
				tableColumn101.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn101);
				TableSchema.TableColumn tableColumn102 = new TableSchema.TableColumn(table);
				tableColumn102.ColumnName = "TG_LDVV_KHAC";
				tableColumn102.DataType = DbType.Int16;
				tableColumn102.MaxLength = 0;
				tableColumn102.AutoIncrement = false;
				tableColumn102.IsNullable = true;
				tableColumn102.IsPrimaryKey = false;
				tableColumn102.IsForeignKey = false;
				tableColumn102.IsReadOnly = false;
				tableColumn102.DefaultSetting = "";
				tableColumn102.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn102);
				TableSchema.TableColumn tableColumn103 = new TableSchema.TableColumn(table);
				tableColumn103.ColumnName = "TG_LDVV_KHAC1";
				tableColumn103.DataType = DbType.String;
				tableColumn103.MaxLength = 100;
				tableColumn103.AutoIncrement = false;
				tableColumn103.IsNullable = true;
				tableColumn103.IsPrimaryKey = false;
				tableColumn103.IsForeignKey = false;
				tableColumn103.IsReadOnly = false;
				tableColumn103.DefaultSetting = "";
				tableColumn103.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn103);
				TableSchema.TableColumn tableColumn104 = new TableSchema.TableColumn(table);
				tableColumn104.ColumnName = "TG_HB_QTBL_CHANDOAN";
				tableColumn104.DataType = DbType.String;
				tableColumn104.MaxLength = 250;
				tableColumn104.AutoIncrement = false;
				tableColumn104.IsNullable = true;
				tableColumn104.IsPrimaryKey = false;
				tableColumn104.IsForeignKey = false;
				tableColumn104.IsReadOnly = false;
				tableColumn104.DefaultSetting = "";
				tableColumn104.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn104);
				TableSchema.TableColumn tableColumn105 = new TableSchema.TableColumn(table);
				tableColumn105.ColumnName = "TG_HB_QTBL_NAM";
				tableColumn105.DataType = DbType.String;
				tableColumn105.MaxLength = 50;
				tableColumn105.AutoIncrement = false;
				tableColumn105.IsNullable = true;
				tableColumn105.IsPrimaryKey = false;
				tableColumn105.IsForeignKey = false;
				tableColumn105.IsReadOnly = false;
				tableColumn105.DefaultSetting = "";
				tableColumn105.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn105);
				TableSchema.TableColumn tableColumn106 = new TableSchema.TableColumn(table);
				tableColumn106.ColumnName = "TG_HB_QTBL_NOI_CHAN_DOAN";
				tableColumn106.DataType = DbType.String;
				tableColumn106.MaxLength = 250;
				tableColumn106.AutoIncrement = false;
				tableColumn106.IsNullable = true;
				tableColumn106.IsPrimaryKey = false;
				tableColumn106.IsForeignKey = false;
				tableColumn106.IsReadOnly = false;
				tableColumn106.DefaultSetting = "";
				tableColumn106.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn106);
				TableSchema.TableColumn tableColumn107 = new TableSchema.TableColumn(table);
				tableColumn107.ColumnName = "TG_HB_QTBL_DIEUTRI_DEU";
				tableColumn107.DataType = DbType.Int16;
				tableColumn107.MaxLength = 0;
				tableColumn107.AutoIncrement = false;
				tableColumn107.IsNullable = true;
				tableColumn107.IsPrimaryKey = false;
				tableColumn107.IsForeignKey = false;
				tableColumn107.IsReadOnly = false;
				tableColumn107.DefaultSetting = "";
				tableColumn107.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn107);
				TableSchema.TableColumn tableColumn108 = new TableSchema.TableColumn(table);
				tableColumn108.ColumnName = "TG_HB_QTBL_THUOC_DIEUTRI1";
				tableColumn108.DataType = DbType.String;
				tableColumn108.MaxLength = 500;
				tableColumn108.AutoIncrement = false;
				tableColumn108.IsNullable = true;
				tableColumn108.IsPrimaryKey = false;
				tableColumn108.IsForeignKey = false;
				tableColumn108.IsReadOnly = false;
				tableColumn108.DefaultSetting = "";
				tableColumn108.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn108);
				TableSchema.TableColumn tableColumn109 = new TableSchema.TableColumn(table);
				tableColumn109.ColumnName = "TG_HB_QTBL_THUOC_DIEUTRI2";
				tableColumn109.DataType = DbType.String;
				tableColumn109.MaxLength = 500;
				tableColumn109.AutoIncrement = false;
				tableColumn109.IsNullable = true;
				tableColumn109.IsPrimaryKey = false;
				tableColumn109.IsForeignKey = false;
				tableColumn109.IsReadOnly = false;
				tableColumn109.DefaultSetting = "";
				tableColumn109.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn109);
				TableSchema.TableColumn tableColumn110 = new TableSchema.TableColumn(table);
				tableColumn110.ColumnName = "TG_HB_QTBL_THUOC_DIEUTRI3";
				tableColumn110.DataType = DbType.String;
				tableColumn110.MaxLength = 500;
				tableColumn110.AutoIncrement = false;
				tableColumn110.IsNullable = true;
				tableColumn110.IsPrimaryKey = false;
				tableColumn110.IsForeignKey = false;
				tableColumn110.IsReadOnly = false;
				tableColumn110.DefaultSetting = "";
				tableColumn110.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn110);
				TableSchema.TableColumn tableColumn111 = new TableSchema.TableColumn(table);
				tableColumn111.ColumnName = "TG_HB_QTBL_THUOC_DIEUTRI4";
				tableColumn111.DataType = DbType.String;
				tableColumn111.MaxLength = 500;
				tableColumn111.AutoIncrement = false;
				tableColumn111.IsNullable = true;
				tableColumn111.IsPrimaryKey = false;
				tableColumn111.IsForeignKey = false;
				tableColumn111.IsReadOnly = false;
				tableColumn111.DefaultSetting = "";
				tableColumn111.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn111);
				TableSchema.TableColumn tableColumn112 = new TableSchema.TableColumn(table);
				tableColumn112.ColumnName = "TG_HB_QTBL_THUOC_DIEUTRI5";
				tableColumn112.DataType = DbType.String;
				tableColumn112.MaxLength = 500;
				tableColumn112.AutoIncrement = false;
				tableColumn112.IsNullable = true;
				tableColumn112.IsPrimaryKey = false;
				tableColumn112.IsForeignKey = false;
				tableColumn112.IsReadOnly = false;
				tableColumn112.DefaultSetting = "";
				tableColumn112.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn112);
				TableSchema.TableColumn tableColumn113 = new TableSchema.TableColumn(table);
				tableColumn113.ColumnName = "TG_HB_HT_MM";
				tableColumn113.DataType = DbType.Int16;
				tableColumn113.MaxLength = 0;
				tableColumn113.AutoIncrement = false;
				tableColumn113.IsNullable = true;
				tableColumn113.IsPrimaryKey = false;
				tableColumn113.IsForeignKey = false;
				tableColumn113.IsReadOnly = false;
				tableColumn113.DefaultSetting = "";
				tableColumn113.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn113);
				TableSchema.TableColumn tableColumn114 = new TableSchema.TableColumn(table);
				tableColumn114.ColumnName = "TG_HB_HT_GSC";
				tableColumn114.DataType = DbType.Int16;
				tableColumn114.MaxLength = 0;
				tableColumn114.AutoIncrement = false;
				tableColumn114.IsNullable = true;
				tableColumn114.IsPrimaryKey = false;
				tableColumn114.IsForeignKey = false;
				tableColumn114.IsReadOnly = false;
				tableColumn114.DefaultSetting = "";
				tableColumn114.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn114);
				TableSchema.TableColumn tableColumn115 = new TableSchema.TableColumn(table);
				tableColumn115.ColumnName = "TG_HB_HT_KGDAU";
				tableColumn115.DataType = DbType.String;
				tableColumn115.MaxLength = 4;
				tableColumn115.AutoIncrement = false;
				tableColumn115.IsNullable = true;
				tableColumn115.IsPrimaryKey = false;
				tableColumn115.IsForeignKey = false;
				tableColumn115.IsReadOnly = false;
				tableColumn115.DefaultSetting = "";
				tableColumn115.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn115);
				TableSchema.TableColumn tableColumn116 = new TableSchema.TableColumn(table);
				tableColumn116.ColumnName = "TG_HB_HT_KGCUOI";
				tableColumn116.DataType = DbType.String;
				tableColumn116.MaxLength = 4;
				tableColumn116.AutoIncrement = false;
				tableColumn116.IsNullable = true;
				tableColumn116.IsPrimaryKey = false;
				tableColumn116.IsForeignKey = false;
				tableColumn116.IsReadOnly = false;
				tableColumn116.DefaultSetting = "";
				tableColumn116.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn116);
				TableSchema.TableColumn tableColumn117 = new TableSchema.TableColumn(table);
				tableColumn117.ColumnName = "TG_HB_HT_RCT";
				tableColumn117.DataType = DbType.Int16;
				tableColumn117.MaxLength = 0;
				tableColumn117.AutoIncrement = false;
				tableColumn117.IsNullable = true;
				tableColumn117.IsPrimaryKey = false;
				tableColumn117.IsForeignKey = false;
				tableColumn117.IsReadOnly = false;
				tableColumn117.DefaultSetting = "";
				tableColumn117.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn117);
				TableSchema.TableColumn tableColumn118 = new TableSchema.TableColumn(table);
				tableColumn118.ColumnName = "TG_HB_HT_VTGT";
				tableColumn118.DataType = DbType.Int16;
				tableColumn118.MaxLength = 0;
				tableColumn118.AutoIncrement = false;
				tableColumn118.IsNullable = true;
				tableColumn118.IsPrimaryKey = false;
				tableColumn118.IsForeignKey = false;
				tableColumn118.IsReadOnly = false;
				tableColumn118.DefaultSetting = "";
				tableColumn118.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn118);
				TableSchema.TableColumn tableColumn119 = new TableSchema.TableColumn(table);
				tableColumn119.ColumnName = "TG_HB_HT_ML";
				tableColumn119.DataType = DbType.Int16;
				tableColumn119.MaxLength = 0;
				tableColumn119.AutoIncrement = false;
				tableColumn119.IsNullable = true;
				tableColumn119.IsPrimaryKey = false;
				tableColumn119.IsForeignKey = false;
				tableColumn119.IsReadOnly = false;
				tableColumn119.DefaultSetting = "";
				tableColumn119.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn119);
				TableSchema.TableColumn tableColumn120 = new TableSchema.TableColumn(table);
				tableColumn120.ColumnName = "TG_HB_HT_NNB";
				tableColumn120.DataType = DbType.Int16;
				tableColumn120.MaxLength = 0;
				tableColumn120.AutoIncrement = false;
				tableColumn120.IsNullable = true;
				tableColumn120.IsPrimaryKey = false;
				tableColumn120.IsForeignKey = false;
				tableColumn120.IsReadOnly = false;
				tableColumn120.DefaultSetting = "";
				tableColumn120.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn120);
				TableSchema.TableColumn tableColumn121 = new TableSchema.TableColumn(table);
				tableColumn121.ColumnName = "TG_HB_HT_RLTH";
				tableColumn121.DataType = DbType.Int16;
				tableColumn121.MaxLength = 0;
				tableColumn121.AutoIncrement = false;
				tableColumn121.IsNullable = true;
				tableColumn121.IsPrimaryKey = false;
				tableColumn121.IsForeignKey = false;
				tableColumn121.IsReadOnly = false;
				tableColumn121.DefaultSetting = "";
				tableColumn121.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn121);
				TableSchema.TableColumn tableColumn122 = new TableSchema.TableColumn(table);
				tableColumn122.ColumnName = "TG_HB_HT_TCP";
				tableColumn122.DataType = DbType.String;
				tableColumn122.MaxLength = 100;
				tableColumn122.AutoIncrement = false;
				tableColumn122.IsNullable = true;
				tableColumn122.IsPrimaryKey = false;
				tableColumn122.IsForeignKey = false;
				tableColumn122.IsReadOnly = false;
				tableColumn122.DefaultSetting = "";
				tableColumn122.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn122);
				TableSchema.TableColumn tableColumn123 = new TableSchema.TableColumn(table);
				tableColumn123.ColumnName = "TG_HB_HT_SLDN";
				tableColumn123.DataType = DbType.String;
				tableColumn123.MaxLength = 100;
				tableColumn123.AutoIncrement = false;
				tableColumn123.IsNullable = true;
				tableColumn123.IsPrimaryKey = false;
				tableColumn123.IsForeignKey = false;
				tableColumn123.IsReadOnly = false;
				tableColumn123.DefaultSetting = "";
				tableColumn123.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn123);
				TableSchema.TableColumn tableColumn124 = new TableSchema.TableColumn(table);
				tableColumn124.ColumnName = "TG_HB_HT_KHAC";
				tableColumn124.DataType = DbType.String;
				tableColumn124.MaxLength = 100;
				tableColumn124.AutoIncrement = false;
				tableColumn124.IsNullable = true;
				tableColumn124.IsPrimaryKey = false;
				tableColumn124.IsForeignKey = false;
				tableColumn124.IsReadOnly = false;
				tableColumn124.DefaultSetting = "";
				tableColumn124.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn124);
				TableSchema.TableColumn tableColumn125 = new TableSchema.TableColumn(table);
				tableColumn125.ColumnName = "TG_HB_TSB_HPQ";
				tableColumn125.DataType = DbType.Int16;
				tableColumn125.MaxLength = 0;
				tableColumn125.AutoIncrement = false;
				tableColumn125.IsNullable = true;
				tableColumn125.IsPrimaryKey = false;
				tableColumn125.IsForeignKey = false;
				tableColumn125.IsReadOnly = false;
				tableColumn125.DefaultSetting = "";
				tableColumn125.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn125);
				TableSchema.TableColumn tableColumn126 = new TableSchema.TableColumn(table);
				tableColumn126.ColumnName = "TG_HB_TSB_BLDD";
				tableColumn126.DataType = DbType.Int16;
				tableColumn126.MaxLength = 0;
				tableColumn126.AutoIncrement = false;
				tableColumn126.IsNullable = true;
				tableColumn126.IsPrimaryKey = false;
				tableColumn126.IsForeignKey = false;
				tableColumn126.IsReadOnly = false;
				tableColumn126.DefaultSetting = "";
				tableColumn126.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn126);
				TableSchema.TableColumn tableColumn127 = new TableSchema.TableColumn(table);
				tableColumn127.ColumnName = "TG_HB_TSB_KN";
				tableColumn127.DataType = DbType.Int16;
				tableColumn127.MaxLength = 0;
				tableColumn127.AutoIncrement = false;
				tableColumn127.IsNullable = true;
				tableColumn127.IsPrimaryKey = false;
				tableColumn127.IsForeignKey = false;
				tableColumn127.IsReadOnly = false;
				tableColumn127.DefaultSetting = "";
				tableColumn127.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn127);
				TableSchema.TableColumn tableColumn128 = new TableSchema.TableColumn(table);
				tableColumn128.ColumnName = "TG_HB_TSB_KHAC";
				tableColumn128.DataType = DbType.String;
				tableColumn128.MaxLength = 100;
				tableColumn128.AutoIncrement = false;
				tableColumn128.IsNullable = true;
				tableColumn128.IsPrimaryKey = false;
				tableColumn128.IsForeignKey = false;
				tableColumn128.IsReadOnly = false;
				tableColumn128.DefaultSetting = "";
				tableColumn128.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn128);
				TableSchema.TableColumn tableColumn129 = new TableSchema.TableColumn(table);
				tableColumn129.ColumnName = "TG_HB_TSB_BASEDOW";
				tableColumn129.DataType = DbType.Int16;
				tableColumn129.MaxLength = 0;
				tableColumn129.AutoIncrement = false;
				tableColumn129.IsNullable = true;
				tableColumn129.IsPrimaryKey = false;
				tableColumn129.IsForeignKey = false;
				tableColumn129.IsReadOnly = false;
				tableColumn129.DefaultSetting = "";
				tableColumn129.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn129);
				TableSchema.TableColumn tableColumn130 = new TableSchema.TableColumn(table);
				tableColumn130.ColumnName = "TG_HB_TSB_BC";
				tableColumn130.DataType = DbType.Int16;
				tableColumn130.MaxLength = 0;
				tableColumn130.AutoIncrement = false;
				tableColumn130.IsNullable = true;
				tableColumn130.IsPrimaryKey = false;
				tableColumn130.IsForeignKey = false;
				tableColumn130.IsReadOnly = false;
				tableColumn130.DefaultSetting = "";
				tableColumn130.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn130);
				TableSchema.TableColumn tableColumn131 = new TableSchema.TableColumn(table);
				tableColumn131.ColumnName = "TG_HB_TSB_KHAC1";
				tableColumn131.DataType = DbType.String;
				tableColumn131.MaxLength = 100;
				tableColumn131.AutoIncrement = false;
				tableColumn131.IsNullable = true;
				tableColumn131.IsPrimaryKey = false;
				tableColumn131.IsForeignKey = false;
				tableColumn131.IsReadOnly = false;
				tableColumn131.DefaultSetting = "";
				tableColumn131.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn131);
				TableSchema.TableColumn tableColumn132 = new TableSchema.TableColumn(table);
				tableColumn132.ColumnName = "TG_KB_KB_DNA";
				tableColumn132.DataType = DbType.Int16;
				tableColumn132.MaxLength = 0;
				tableColumn132.AutoIncrement = false;
				tableColumn132.IsNullable = true;
				tableColumn132.IsPrimaryKey = false;
				tableColumn132.IsForeignKey = false;
				tableColumn132.IsReadOnly = false;
				tableColumn132.DefaultSetting = "";
				tableColumn132.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn132);
				TableSchema.TableColumn tableColumn133 = new TableSchema.TableColumn(table);
				tableColumn133.ColumnName = "TG_KB_KB_CMMV";
				tableColumn133.DataType = DbType.Int16;
				tableColumn133.MaxLength = 0;
				tableColumn133.AutoIncrement = false;
				tableColumn133.IsNullable = true;
				tableColumn133.IsPrimaryKey = false;
				tableColumn133.IsForeignKey = false;
				tableColumn133.IsReadOnly = false;
				tableColumn133.DefaultSetting = "";
				tableColumn133.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn133);
				TableSchema.TableColumn tableColumn134 = new TableSchema.TableColumn(table);
				tableColumn134.ColumnName = "TG_KB_KB_TR";
				tableColumn134.DataType = DbType.Int16;
				tableColumn134.MaxLength = 0;
				tableColumn134.AutoIncrement = false;
				tableColumn134.IsNullable = true;
				tableColumn134.IsPrimaryKey = false;
				tableColumn134.IsForeignKey = false;
				tableColumn134.IsReadOnly = false;
				tableColumn134.DefaultSetting = "";
				tableColumn134.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn134);
				TableSchema.TableColumn tableColumn135 = new TableSchema.TableColumn(table);
				tableColumn135.ColumnName = "TG_KB_KB_NT";
				tableColumn135.DataType = DbType.String;
				tableColumn135.MaxLength = 10;
				tableColumn135.AutoIncrement = false;
				tableColumn135.IsNullable = true;
				tableColumn135.IsPrimaryKey = false;
				tableColumn135.IsForeignKey = false;
				tableColumn135.IsReadOnly = false;
				tableColumn135.DefaultSetting = "";
				tableColumn135.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn135);
				TableSchema.TableColumn tableColumn136 = new TableSchema.TableColumn(table);
				tableColumn136.ColumnName = "TG_KB_KB_NT_DEU";
				tableColumn136.DataType = DbType.Int16;
				tableColumn136.MaxLength = 0;
				tableColumn136.AutoIncrement = false;
				tableColumn136.IsNullable = true;
				tableColumn136.IsPrimaryKey = false;
				tableColumn136.IsForeignKey = false;
				tableColumn136.IsReadOnly = false;
				tableColumn136.DefaultSetting = "";
				tableColumn136.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn136);
				TableSchema.TableColumn tableColumn137 = new TableSchema.TableColumn(table);
				tableColumn137.ColumnName = "TG_KB_KB_TT";
				tableColumn137.DataType = DbType.String;
				tableColumn137.MaxLength = 50;
				tableColumn137.AutoIncrement = false;
				tableColumn137.IsNullable = true;
				tableColumn137.IsPrimaryKey = false;
				tableColumn137.IsForeignKey = false;
				tableColumn137.IsReadOnly = false;
				tableColumn137.DefaultSetting = "";
				tableColumn137.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn137);
				TableSchema.TableColumn tableColumn138 = new TableSchema.TableColumn(table);
				tableColumn138.ColumnName = "TG_KB_KB_LA";
				tableColumn138.DataType = DbType.Int16;
				tableColumn138.MaxLength = 0;
				tableColumn138.AutoIncrement = false;
				tableColumn138.IsNullable = true;
				tableColumn138.IsPrimaryKey = false;
				tableColumn138.IsForeignKey = false;
				tableColumn138.IsReadOnly = false;
				tableColumn138.DefaultSetting = "";
				tableColumn138.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn138);
				TableSchema.TableColumn tableColumn139 = new TableSchema.TableColumn(table);
				tableColumn139.ColumnName = "TG_KB_KB_LB";
				tableColumn139.DataType = DbType.Int16;
				tableColumn139.MaxLength = 0;
				tableColumn139.AutoIncrement = false;
				tableColumn139.IsNullable = true;
				tableColumn139.IsPrimaryKey = false;
				tableColumn139.IsForeignKey = false;
				tableColumn139.IsReadOnly = false;
				tableColumn139.DefaultSetting = "";
				tableColumn139.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn139);
				TableSchema.TableColumn tableColumn140 = new TableSchema.TableColumn(table);
				tableColumn140.ColumnName = "TG_KB_KB_LL";
				tableColumn140.DataType = DbType.Int16;
				tableColumn140.MaxLength = 0;
				tableColumn140.AutoIncrement = false;
				tableColumn140.IsNullable = true;
				tableColumn140.IsPrimaryKey = false;
				tableColumn140.IsForeignKey = false;
				tableColumn140.IsReadOnly = false;
				tableColumn140.DefaultSetting = "";
				tableColumn140.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn140);
				TableSchema.TableColumn tableColumn141 = new TableSchema.TableColumn(table);
				tableColumn141.ColumnName = "TG_KB_KB_LLL";
				tableColumn141.DataType = DbType.Int16;
				tableColumn141.MaxLength = 0;
				tableColumn141.AutoIncrement = false;
				tableColumn141.IsNullable = true;
				tableColumn141.IsPrimaryKey = false;
				tableColumn141.IsForeignKey = false;
				tableColumn141.IsReadOnly = false;
				tableColumn141.DefaultSetting = "";
				tableColumn141.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn141);
				TableSchema.TableColumn tableColumn142 = new TableSchema.TableColumn(table);
				tableColumn142.ColumnName = "TG_KB_KB_MDM";
				tableColumn142.DataType = DbType.Int16;
				tableColumn142.MaxLength = 0;
				tableColumn142.AutoIncrement = false;
				tableColumn142.IsNullable = true;
				tableColumn142.IsPrimaryKey = false;
				tableColumn142.IsForeignKey = false;
				tableColumn142.IsReadOnly = false;
				tableColumn142.DefaultSetting = "";
				tableColumn142.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn142);
				TableSchema.TableColumn tableColumn143 = new TableSchema.TableColumn(table);
				tableColumn143.ColumnName = "TG_KB_KB_MDC";
				tableColumn143.DataType = DbType.Int16;
				tableColumn143.MaxLength = 0;
				tableColumn143.AutoIncrement = false;
				tableColumn143.IsNullable = true;
				tableColumn143.IsPrimaryKey = false;
				tableColumn143.IsForeignKey = false;
				tableColumn143.IsReadOnly = false;
				tableColumn143.DefaultSetting = "";
				tableColumn143.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn143);
				TableSchema.TableColumn tableColumn144 = new TableSchema.TableColumn(table);
				tableColumn144.ColumnName = "TG_KB_KB_BLT";
				tableColumn144.DataType = DbType.Int16;
				tableColumn144.MaxLength = 0;
				tableColumn144.AutoIncrement = false;
				tableColumn144.IsNullable = true;
				tableColumn144.IsPrimaryKey = false;
				tableColumn144.IsForeignKey = false;
				tableColumn144.IsReadOnly = false;
				tableColumn144.DefaultSetting = "";
				tableColumn144.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn144);
				TableSchema.TableColumn tableColumn145 = new TableSchema.TableColumn(table);
				tableColumn145.ColumnName = "TG_KB_KB_BNTP";
				tableColumn145.DataType = DbType.Int16;
				tableColumn145.MaxLength = 0;
				tableColumn145.AutoIncrement = false;
				tableColumn145.IsNullable = true;
				tableColumn145.IsPrimaryKey = false;
				tableColumn145.IsForeignKey = false;
				tableColumn145.IsReadOnly = false;
				tableColumn145.DefaultSetting = "";
				tableColumn145.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn145);
				TableSchema.TableColumn tableColumn146 = new TableSchema.TableColumn(table);
				tableColumn146.ColumnName = "TG_KB_KB_BNTT";
				tableColumn146.DataType = DbType.Int16;
				tableColumn146.MaxLength = 0;
				tableColumn146.AutoIncrement = false;
				tableColumn146.IsNullable = true;
				tableColumn146.IsPrimaryKey = false;
				tableColumn146.IsForeignKey = false;
				tableColumn146.IsReadOnly = false;
				tableColumn146.DefaultSetting = "";
				tableColumn146.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn146);
				TableSchema.TableColumn tableColumn147 = new TableSchema.TableColumn(table);
				tableColumn147.ColumnName = "TG_KB_KB_BN2T";
				tableColumn147.DataType = DbType.Int16;
				tableColumn147.MaxLength = 0;
				tableColumn147.AutoIncrement = false;
				tableColumn147.IsNullable = true;
				tableColumn147.IsPrimaryKey = false;
				tableColumn147.IsForeignKey = false;
				tableColumn147.IsReadOnly = false;
				tableColumn147.DefaultSetting = "";
				tableColumn147.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn147);
				TableSchema.TableColumn tableColumn148 = new TableSchema.TableColumn(table);
				tableColumn148.ColumnName = "TG_KB_KB_TTTTP";
				tableColumn148.DataType = DbType.Int16;
				tableColumn148.MaxLength = 0;
				tableColumn148.AutoIncrement = false;
				tableColumn148.IsNullable = true;
				tableColumn148.IsPrimaryKey = false;
				tableColumn148.IsForeignKey = false;
				tableColumn148.IsReadOnly = false;
				tableColumn148.DefaultSetting = "";
				tableColumn148.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn148);
				TableSchema.TableColumn tableColumn149 = new TableSchema.TableColumn(table);
				tableColumn149.ColumnName = "TG_KB_KB_TTTTT";
				tableColumn149.DataType = DbType.Int16;
				tableColumn149.MaxLength = 0;
				tableColumn149.AutoIncrement = false;
				tableColumn149.IsNullable = true;
				tableColumn149.IsPrimaryKey = false;
				tableColumn149.IsForeignKey = false;
				tableColumn149.IsReadOnly = false;
				tableColumn149.DefaultSetting = "";
				tableColumn149.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn149);
				TableSchema.TableColumn tableColumn150 = new TableSchema.TableColumn(table);
				tableColumn150.ColumnName = "TG_KB_KB_TTLTP";
				tableColumn150.DataType = DbType.Int16;
				tableColumn150.MaxLength = 0;
				tableColumn150.AutoIncrement = false;
				tableColumn150.IsNullable = true;
				tableColumn150.IsPrimaryKey = false;
				tableColumn150.IsForeignKey = false;
				tableColumn150.IsReadOnly = false;
				tableColumn150.DefaultSetting = "";
				tableColumn150.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn150);
				TableSchema.TableColumn tableColumn151 = new TableSchema.TableColumn(table);
				tableColumn151.ColumnName = "TG_KB_KB_TTLTT";
				tableColumn151.DataType = DbType.Int16;
				tableColumn151.MaxLength = 0;
				tableColumn151.AutoIncrement = false;
				tableColumn151.IsNullable = true;
				tableColumn151.IsPrimaryKey = false;
				tableColumn151.IsForeignKey = false;
				tableColumn151.IsReadOnly = false;
				tableColumn151.DefaultSetting = "";
				tableColumn151.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn151);
				TableSchema.TableColumn tableColumn152 = new TableSchema.TableColumn(table);
				tableColumn152.ColumnName = "TG_KB_KB_MP";
				tableColumn152.DataType = DbType.String;
				tableColumn152.MaxLength = 100;
				tableColumn152.AutoIncrement = false;
				tableColumn152.IsNullable = true;
				tableColumn152.IsPrimaryKey = false;
				tableColumn152.IsForeignKey = false;
				tableColumn152.IsReadOnly = false;
				tableColumn152.DefaultSetting = "";
				tableColumn152.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn152);
				TableSchema.TableColumn tableColumn153 = new TableSchema.TableColumn(table);
				tableColumn153.ColumnName = "TG_KB_KB_MT";
				tableColumn153.DataType = DbType.String;
				tableColumn153.MaxLength = 100;
				tableColumn153.AutoIncrement = false;
				tableColumn153.IsNullable = true;
				tableColumn153.IsPrimaryKey = false;
				tableColumn153.IsForeignKey = false;
				tableColumn153.IsReadOnly = false;
				tableColumn153.DefaultSetting = "";
				tableColumn153.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn153);
				TableSchema.TableColumn tableColumn154 = new TableSchema.TableColumn(table);
				tableColumn154.ColumnName = "TG_KB_KB_B";
				tableColumn154.DataType = DbType.String;
				tableColumn154.MaxLength = 200;
				tableColumn154.AutoIncrement = false;
				tableColumn154.IsNullable = true;
				tableColumn154.IsPrimaryKey = false;
				tableColumn154.IsForeignKey = false;
				tableColumn154.IsReadOnly = false;
				tableColumn154.DefaultSetting = "";
				tableColumn154.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn154);
				TableSchema.TableColumn tableColumn155 = new TableSchema.TableColumn(table);
				tableColumn155.ColumnName = "TG_KB_KB_TK";
				tableColumn155.DataType = DbType.String;
				tableColumn155.MaxLength = 200;
				tableColumn155.AutoIncrement = false;
				tableColumn155.IsNullable = true;
				tableColumn155.IsPrimaryKey = false;
				tableColumn155.IsForeignKey = false;
				tableColumn155.IsReadOnly = false;
				tableColumn155.DefaultSetting = "";
				tableColumn155.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn155);
				TableSchema.TableColumn tableColumn156 = new TableSchema.TableColumn(table);
				tableColumn156.ColumnName = "TG_KB_KB_HH";
				tableColumn156.DataType = DbType.String;
				tableColumn156.MaxLength = 200;
				tableColumn156.AutoIncrement = false;
				tableColumn156.IsNullable = true;
				tableColumn156.IsPrimaryKey = false;
				tableColumn156.IsForeignKey = false;
				tableColumn156.IsReadOnly = false;
				tableColumn156.DefaultSetting = "";
				tableColumn156.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn156);
				TableSchema.TableColumn tableColumn157 = new TableSchema.TableColumn(table);
				tableColumn157.ColumnName = "TG_KB_KB_TTKQCKS";
				tableColumn157.DataType = DbType.String;
				tableColumn157.MaxLength = 2000;
				tableColumn157.AutoIncrement = false;
				tableColumn157.IsNullable = true;
				tableColumn157.IsPrimaryKey = false;
				tableColumn157.IsForeignKey = false;
				tableColumn157.IsReadOnly = false;
				tableColumn157.DefaultSetting = "";
				tableColumn157.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn157);
				TableSchema.TableColumn tableColumn158 = new TableSchema.TableColumn(table);
				tableColumn158.ColumnName = "TG_KB_KB_CDBD";
				tableColumn158.DataType = DbType.String;
				tableColumn158.MaxLength = 1000;
				tableColumn158.AutoIncrement = false;
				tableColumn158.IsNullable = true;
				tableColumn158.IsPrimaryKey = false;
				tableColumn158.IsForeignKey = false;
				tableColumn158.IsReadOnly = false;
				tableColumn158.DefaultSetting = "";
				tableColumn158.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn158);
				TableSchema.TableColumn tableColumn159 = new TableSchema.TableColumn(table);
				tableColumn159.ColumnName = "TG_KB_KB_DXL";
				tableColumn159.DataType = DbType.String;
				tableColumn159.MaxLength = 200;
				tableColumn159.AutoIncrement = false;
				tableColumn159.IsNullable = true;
				tableColumn159.IsPrimaryKey = false;
				tableColumn159.IsForeignKey = false;
				tableColumn159.IsReadOnly = false;
				tableColumn159.DefaultSetting = "";
				tableColumn159.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn159);
				TableSchema.TableColumn tableColumn160 = new TableSchema.TableColumn(table);
				tableColumn160.ColumnName = "TG_KB_KB_CDRV";
				tableColumn160.DataType = DbType.String;
				tableColumn160.MaxLength = 200;
				tableColumn160.AutoIncrement = false;
				tableColumn160.IsNullable = true;
				tableColumn160.IsPrimaryKey = false;
				tableColumn160.IsForeignKey = false;
				tableColumn160.IsReadOnly = false;
				tableColumn160.DefaultSetting = "";
				tableColumn160.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn160);
				TableSchema.TableColumn tableColumn161 = new TableSchema.TableColumn(table);
				tableColumn161.ColumnName = "TG_KB_KB_TUNGAY";
				tableColumn161.DataType = DbType.DateTime;
				tableColumn161.MaxLength = 0;
				tableColumn161.AutoIncrement = false;
				tableColumn161.IsNullable = true;
				tableColumn161.IsPrimaryKey = false;
				tableColumn161.IsForeignKey = false;
				tableColumn161.IsReadOnly = false;
				tableColumn161.DefaultSetting = "";
				tableColumn161.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn161);
				TableSchema.TableColumn tableColumn162 = new TableSchema.TableColumn(table);
				tableColumn162.ColumnName = "TG_KB_KB_DENNGAY";
				tableColumn162.DataType = DbType.DateTime;
				tableColumn162.MaxLength = 0;
				tableColumn162.AutoIncrement = false;
				tableColumn162.IsNullable = true;
				tableColumn162.IsPrimaryKey = false;
				tableColumn162.IsForeignKey = false;
				tableColumn162.IsReadOnly = false;
				tableColumn162.DefaultSetting = "";
				tableColumn162.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn162);
				TableSchema.TableColumn tableColumn163 = new TableSchema.TableColumn(table);
				tableColumn163.ColumnName = "TG_KB_KB_MACH";
				tableColumn163.DataType = DbType.String;
				tableColumn163.MaxLength = 10;
				tableColumn163.AutoIncrement = false;
				tableColumn163.IsNullable = true;
				tableColumn163.IsPrimaryKey = false;
				tableColumn163.IsForeignKey = false;
				tableColumn163.IsReadOnly = false;
				tableColumn163.DefaultSetting = "";
				tableColumn163.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn163);
				TableSchema.TableColumn tableColumn164 = new TableSchema.TableColumn(table);
				tableColumn164.ColumnName = "TG_KB_KB_NHIETDO";
				tableColumn164.DataType = DbType.String;
				tableColumn164.MaxLength = 10;
				tableColumn164.AutoIncrement = false;
				tableColumn164.IsNullable = true;
				tableColumn164.IsPrimaryKey = false;
				tableColumn164.IsForeignKey = false;
				tableColumn164.IsReadOnly = false;
				tableColumn164.DefaultSetting = "";
				tableColumn164.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn164);
				TableSchema.TableColumn tableColumn165 = new TableSchema.TableColumn(table);
				tableColumn165.ColumnName = "TG_KB_KB_HUYETAP";
				tableColumn165.DataType = DbType.String;
				tableColumn165.MaxLength = 10;
				tableColumn165.AutoIncrement = false;
				tableColumn165.IsNullable = true;
				tableColumn165.IsPrimaryKey = false;
				tableColumn165.IsForeignKey = false;
				tableColumn165.IsReadOnly = false;
				tableColumn165.DefaultSetting = "";
				tableColumn165.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn165);
				TableSchema.TableColumn tableColumn166 = new TableSchema.TableColumn(table);
				tableColumn166.ColumnName = "TG_KB_KB_NHIPTHO";
				tableColumn166.DataType = DbType.String;
				tableColumn166.MaxLength = 10;
				tableColumn166.AutoIncrement = false;
				tableColumn166.IsNullable = true;
				tableColumn166.IsPrimaryKey = false;
				tableColumn166.IsForeignKey = false;
				tableColumn166.IsReadOnly = false;
				tableColumn166.DefaultSetting = "";
				tableColumn166.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn166);
				TableSchema.TableColumn tableColumn167 = new TableSchema.TableColumn(table);
				tableColumn167.ColumnName = "TG_KB_KB_CANNANG";
				tableColumn167.DataType = DbType.String;
				tableColumn167.MaxLength = 10;
				tableColumn167.AutoIncrement = false;
				tableColumn167.IsNullable = true;
				tableColumn167.IsPrimaryKey = false;
				tableColumn167.IsForeignKey = false;
				tableColumn167.IsReadOnly = false;
				tableColumn167.DefaultSetting = "";
				tableColumn167.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn167);
				TableSchema.TableColumn tableColumn168 = new TableSchema.TableColumn(table);
				tableColumn168.ColumnName = "TG_KB_KB_CHIEUCAO";
				tableColumn168.DataType = DbType.String;
				tableColumn168.MaxLength = 10;
				tableColumn168.AutoIncrement = false;
				tableColumn168.IsNullable = true;
				tableColumn168.IsPrimaryKey = false;
				tableColumn168.IsForeignKey = false;
				tableColumn168.IsReadOnly = false;
				tableColumn168.DefaultSetting = "";
				tableColumn168.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn168);
				TableSchema.TableColumn tableColumn169 = new TableSchema.TableColumn(table);
				tableColumn169.ColumnName = "TG_KB_KB_BMI";
				tableColumn169.DataType = DbType.String;
				tableColumn169.MaxLength = 10;
				tableColumn169.AutoIncrement = false;
				tableColumn169.IsNullable = true;
				tableColumn169.IsPrimaryKey = false;
				tableColumn169.IsForeignKey = false;
				tableColumn169.IsReadOnly = false;
				tableColumn169.DefaultSetting = "";
				tableColumn169.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn169);
				TableSchema.TableColumn tableColumn170 = new TableSchema.TableColumn(table);
				tableColumn170.ColumnName = "IN_PHIEU_LOG";
				tableColumn170.DataType = DbType.Int16;
				tableColumn170.MaxLength = 0;
				tableColumn170.AutoIncrement = false;
				tableColumn170.IsNullable = true;
				tableColumn170.IsPrimaryKey = false;
				tableColumn170.IsForeignKey = false;
				tableColumn170.IsReadOnly = false;
				tableColumn170.DefaultSetting = "";
				tableColumn170.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn170);
				TableSchema.TableColumn tableColumn171 = new TableSchema.TableColumn(table);
				tableColumn171.ColumnName = "NGAY_IN";
				tableColumn171.DataType = DbType.DateTime;
				tableColumn171.MaxLength = 0;
				tableColumn171.AutoIncrement = false;
				tableColumn171.IsNullable = true;
				tableColumn171.IsPrimaryKey = false;
				tableColumn171.IsForeignKey = false;
				tableColumn171.IsReadOnly = false;
				tableColumn171.DefaultSetting = "";
				tableColumn171.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn171);
				TableSchema.TableColumn tableColumn172 = new TableSchema.TableColumn(table);
				tableColumn172.ColumnName = "NGUOI_IN";
				tableColumn172.DataType = DbType.String;
				tableColumn172.MaxLength = 50;
				tableColumn172.AutoIncrement = false;
				tableColumn172.IsNullable = true;
				tableColumn172.IsPrimaryKey = false;
				tableColumn172.IsForeignKey = false;
				tableColumn172.IsReadOnly = false;
				tableColumn172.DefaultSetting = "";
				tableColumn172.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn172);
				TableSchema.TableColumn tableColumn173 = new TableSchema.TableColumn(table);
				tableColumn173.ColumnName = "LOAI_BENH_AN";
				tableColumn173.DataType = DbType.Int16;
				tableColumn173.MaxLength = 0;
				tableColumn173.AutoIncrement = false;
				tableColumn173.IsNullable = true;
				tableColumn173.IsPrimaryKey = false;
				tableColumn173.IsForeignKey = false;
				tableColumn173.IsReadOnly = false;
				tableColumn173.DefaultSetting = "";
				tableColumn173.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn173);
				TableSchema.TableColumn tableColumn174 = new TableSchema.TableColumn(table);
				tableColumn174.ColumnName = "BA_LOG";
				tableColumn174.DataType = DbType.Int16;
				tableColumn174.MaxLength = 0;
				tableColumn174.AutoIncrement = false;
				tableColumn174.IsNullable = true;
				tableColumn174.IsPrimaryKey = false;
				tableColumn174.IsForeignKey = false;
				tableColumn174.IsReadOnly = false;
				tableColumn174.DefaultSetting = "";
				tableColumn174.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn174);
				TableSchema.TableColumn tableColumn175 = new TableSchema.TableColumn(table);
				tableColumn175.ColumnName = "NGAY_SUA";
				tableColumn175.DataType = DbType.DateTime;
				tableColumn175.MaxLength = 0;
				tableColumn175.AutoIncrement = false;
				tableColumn175.IsNullable = true;
				tableColumn175.IsPrimaryKey = false;
				tableColumn175.IsForeignKey = false;
				tableColumn175.IsReadOnly = false;
				tableColumn175.DefaultSetting = "";
				tableColumn175.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn175);
				TableSchema.TableColumn tableColumn176 = new TableSchema.TableColumn(table);
				tableColumn176.ColumnName = "NGUOI_SUA";
				tableColumn176.DataType = DbType.String;
				tableColumn176.MaxLength = 50;
				tableColumn176.AutoIncrement = false;
				tableColumn176.IsNullable = true;
				tableColumn176.IsPrimaryKey = false;
				tableColumn176.IsForeignKey = false;
				tableColumn176.IsReadOnly = false;
				tableColumn176.DefaultSetting = "";
				tableColumn176.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn176);
				TableSchema.TableColumn tableColumn177 = new TableSchema.TableColumn(table);
				tableColumn177.ColumnName = "BAT_LDVV";
				tableColumn177.DataType = DbType.String;
				tableColumn177.MaxLength = 1000;
				tableColumn177.AutoIncrement = false;
				tableColumn177.IsNullable = true;
				tableColumn177.IsPrimaryKey = false;
				tableColumn177.IsForeignKey = false;
				tableColumn177.IsReadOnly = false;
				tableColumn177.DefaultSetting = "";
				tableColumn177.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn177);
				TableSchema.TableColumn tableColumn178 = new TableSchema.TableColumn(table);
				tableColumn178.ColumnName = "BAT_BH_QTBL";
				tableColumn178.DataType = DbType.String;
				tableColumn178.MaxLength = 1000;
				tableColumn178.AutoIncrement = false;
				tableColumn178.IsNullable = true;
				tableColumn178.IsPrimaryKey = false;
				tableColumn178.IsForeignKey = false;
				tableColumn178.IsReadOnly = false;
				tableColumn178.DefaultSetting = "";
				tableColumn178.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn178);
				TableSchema.TableColumn tableColumn179 = new TableSchema.TableColumn(table);
				tableColumn179.ColumnName = "BAT_HB_BT";
				tableColumn179.DataType = DbType.String;
				tableColumn179.MaxLength = 1000;
				tableColumn179.AutoIncrement = false;
				tableColumn179.IsNullable = true;
				tableColumn179.IsPrimaryKey = false;
				tableColumn179.IsForeignKey = false;
				tableColumn179.IsReadOnly = false;
				tableColumn179.DefaultSetting = "";
				tableColumn179.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn179);
				TableSchema.TableColumn tableColumn180 = new TableSchema.TableColumn(table);
				tableColumn180.ColumnName = "BAT_HB_GD";
				tableColumn180.DataType = DbType.String;
				tableColumn180.MaxLength = 1000;
				tableColumn180.AutoIncrement = false;
				tableColumn180.IsNullable = true;
				tableColumn180.IsPrimaryKey = false;
				tableColumn180.IsForeignKey = false;
				tableColumn180.IsReadOnly = false;
				tableColumn180.DefaultSetting = "";
				tableColumn180.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn180);
				TableSchema.TableColumn tableColumn181 = new TableSchema.TableColumn(table);
				tableColumn181.ColumnName = "BAT_KB_TT";
				tableColumn181.DataType = DbType.String;
				tableColumn181.MaxLength = 1000;
				tableColumn181.AutoIncrement = false;
				tableColumn181.IsNullable = true;
				tableColumn181.IsPrimaryKey = false;
				tableColumn181.IsForeignKey = false;
				tableColumn181.IsReadOnly = false;
				tableColumn181.DefaultSetting = "";
				tableColumn181.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn181);
				TableSchema.TableColumn tableColumn182 = new TableSchema.TableColumn(table);
				tableColumn182.ColumnName = "BAT_KB_CBP";
				tableColumn182.DataType = DbType.String;
				tableColumn182.MaxLength = 1000;
				tableColumn182.AutoIncrement = false;
				tableColumn182.IsNullable = true;
				tableColumn182.IsPrimaryKey = false;
				tableColumn182.IsForeignKey = false;
				tableColumn182.IsReadOnly = false;
				tableColumn182.DefaultSetting = "";
				tableColumn182.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn182);
				TableSchema.TableColumn tableColumn183 = new TableSchema.TableColumn(table);
				tableColumn183.ColumnName = "BAT_KB_KQCLS";
				tableColumn183.DataType = DbType.String;
				tableColumn183.MaxLength = 1000;
				tableColumn183.AutoIncrement = false;
				tableColumn183.IsNullable = true;
				tableColumn183.IsPrimaryKey = false;
				tableColumn183.IsForeignKey = false;
				tableColumn183.IsReadOnly = false;
				tableColumn183.DefaultSetting = "";
				tableColumn183.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn183);
				TableSchema.TableColumn tableColumn184 = new TableSchema.TableColumn(table);
				tableColumn184.ColumnName = "BAT_KB_CDBD";
				tableColumn184.DataType = DbType.String;
				tableColumn184.MaxLength = 1000;
				tableColumn184.AutoIncrement = false;
				tableColumn184.IsNullable = true;
				tableColumn184.IsPrimaryKey = false;
				tableColumn184.IsForeignKey = false;
				tableColumn184.IsReadOnly = false;
				tableColumn184.DefaultSetting = "";
				tableColumn184.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn184);
				TableSchema.TableColumn tableColumn185 = new TableSchema.TableColumn(table);
				tableColumn185.ColumnName = "BAT_KB_DXL";
				tableColumn185.DataType = DbType.String;
				tableColumn185.MaxLength = 1000;
				tableColumn185.AutoIncrement = false;
				tableColumn185.IsNullable = true;
				tableColumn185.IsPrimaryKey = false;
				tableColumn185.IsForeignKey = false;
				tableColumn185.IsReadOnly = false;
				tableColumn185.DefaultSetting = "";
				tableColumn185.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn185);
				TableSchema.TableColumn tableColumn186 = new TableSchema.TableColumn(table);
				tableColumn186.ColumnName = "BAT_KB_CDRV";
				tableColumn186.DataType = DbType.String;
				tableColumn186.MaxLength = 500;
				tableColumn186.AutoIncrement = false;
				tableColumn186.IsNullable = true;
				tableColumn186.IsPrimaryKey = false;
				tableColumn186.IsForeignKey = false;
				tableColumn186.IsReadOnly = false;
				tableColumn186.DefaultSetting = "";
				tableColumn186.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn186);
				TableSchema.TableColumn tableColumn187 = new TableSchema.TableColumn(table);
				tableColumn187.ColumnName = "NGUOI_TAO";
				tableColumn187.DataType = DbType.String;
				tableColumn187.MaxLength = 50;
				tableColumn187.AutoIncrement = false;
				tableColumn187.IsNullable = true;
				tableColumn187.IsPrimaryKey = false;
				tableColumn187.IsForeignKey = false;
				tableColumn187.IsReadOnly = false;
				tableColumn187.DefaultSetting = "";
				tableColumn187.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn187);
				TableSchema.TableColumn tableColumn188 = new TableSchema.TableColumn(table);
				tableColumn188.ColumnName = "NGAY_TAO";
				tableColumn188.DataType = DbType.DateTime;
				tableColumn188.MaxLength = 0;
				tableColumn188.AutoIncrement = false;
				tableColumn188.IsNullable = true;
				tableColumn188.IsPrimaryKey = false;
				tableColumn188.IsForeignKey = false;
				tableColumn188.IsReadOnly = false;
				tableColumn188.DefaultSetting = "";
				tableColumn188.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn188);
				TableSchema.TableColumn tableColumn189 = new TableSchema.TableColumn(table);
				tableColumn189.ColumnName = "NGAY_KHAM";
				tableColumn189.DataType = DbType.DateTime;
				tableColumn189.MaxLength = 0;
				tableColumn189.AutoIncrement = false;
				tableColumn189.IsNullable = true;
				tableColumn189.IsPrimaryKey = false;
				tableColumn189.IsForeignKey = false;
				tableColumn189.IsReadOnly = false;
				tableColumn189.DefaultSetting = "";
				tableColumn189.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn189);
				TableSchema.TableColumn tableColumn190 = new TableSchema.TableColumn(table);
				tableColumn190.ColumnName = "LastActionName";
				tableColumn190.DataType = DbType.String;
				tableColumn190.MaxLength = 100;
				tableColumn190.AutoIncrement = false;
				tableColumn190.IsNullable = true;
				tableColumn190.IsPrimaryKey = false;
				tableColumn190.IsForeignKey = false;
				tableColumn190.IsReadOnly = false;
				tableColumn190.DefaultSetting = "";
				tableColumn190.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn190);
				RecordBase<KcbBenhAn>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_benh_an", table);
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x000307E8 File Offset: 0x0002E9E8
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x00030805 File Offset: 0x0002EA05
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbBenhAn.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.Id, value);
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x0003081C File Offset: 0x0002EA1C
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x00030839 File Offset: 0x0002EA39
		[XmlAttribute("SoBenhAn")]
		[Bindable(true)]
		public string SoBenhAn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.SoBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.SoBenhAn, value);
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0003084C File Offset: 0x0002EA4C
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x00030869 File Offset: 0x0002EA69
		[Bindable(true)]
		[XmlAttribute("LoaiBa")]
		public string LoaiBa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.LoaiBa);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.LoaiBa, value);
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0003087C File Offset: 0x0002EA7C
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x00030899 File Offset: 0x0002EA99
		[XmlAttribute("IdBnhan")]
		[Bindable(true)]
		public long IdBnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbBenhAn.Columns.IdBnhan);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.IdBnhan, value);
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x000308B0 File Offset: 0x0002EAB0
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x000308CD File Offset: 0x0002EACD
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x000308E0 File Offset: 0x0002EAE0
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x000308FD File Offset: 0x0002EAFD
		[Bindable(true)]
		[XmlAttribute("NgaySinh")]
		public string NgaySinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.NgaySinh);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NgaySinh, value);
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00030910 File Offset: 0x0002EB10
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x0003092D File Offset: 0x0002EB2D
		[Bindable(true)]
		[XmlAttribute("ThangSinh")]
		public string ThangSinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.ThangSinh);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.ThangSinh, value);
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00030940 File Offset: 0x0002EB40
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x0003095D File Offset: 0x0002EB5D
		[XmlAttribute("DanToc")]
		[Bindable(true)]
		public string DanToc
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.DanToc);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.DanToc, value);
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00030970 File Offset: 0x0002EB70
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x0003098D File Offset: 0x0002EB8D
		[Bindable(true)]
		[XmlAttribute("NoiLamviec")]
		public string NoiLamviec
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.NoiLamviec);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NoiLamviec, value);
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x000309A0 File Offset: 0x0002EBA0
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x000309BD File Offset: 0x0002EBBD
		[XmlAttribute("ThongtinLhe")]
		[Bindable(true)]
		public string ThongtinLhe
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.ThongtinLhe);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.ThongtinLhe, value);
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x000309D0 File Offset: 0x0002EBD0
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x000309ED File Offset: 0x0002EBED
		[XmlAttribute("DthoaiLhe")]
		[Bindable(true)]
		public string DthoaiLhe
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.DthoaiLhe);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.DthoaiLhe, value);
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x00030A00 File Offset: 0x0002EC00
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x00030A1D File Offset: 0x0002EC1D
		[XmlAttribute("CdoanGioithieu")]
		[Bindable(true)]
		public string CdoanGioithieu
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.CdoanGioithieu);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.CdoanGioithieu, value);
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x00030A30 File Offset: 0x0002EC30
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x00030A4D File Offset: 0x0002EC4D
		[XmlAttribute("YTe")]
		[Bindable(true)]
		public short? YTe
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.YTe);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.YTe, value);
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x00030A64 File Offset: 0x0002EC64
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x00030A81 File Offset: 0x0002EC81
		[XmlAttribute("LdoVaovienMm")]
		[Bindable(true)]
		public short? LdoVaovienMm
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.LdoVaovienMm);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.LdoVaovienMm, value);
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x00030A98 File Offset: 0x0002EC98
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x00030AB5 File Offset: 0x0002ECB5
		[Bindable(true)]
		[XmlAttribute("LdoVaovienGsc")]
		public short? LdoVaovienGsc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.LdoVaovienGsc);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.LdoVaovienGsc, value);
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00030ACC File Offset: 0x0002ECCC
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x00030AE9 File Offset: 0x0002ECE9
		[Bindable(true)]
		[XmlAttribute("LdoVaovienKndn")]
		public short? LdoVaovienKndn
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.LdoVaovienKndn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.LdoVaovienKndn, value);
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00030B00 File Offset: 0x0002ED00
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x00030B1D File Offset: 0x0002ED1D
		[XmlAttribute("LdoVaovienGtl")]
		[Bindable(true)]
		public short? LdoVaovienGtl
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.LdoVaovienGtl);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.LdoVaovienGtl, value);
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x00030B34 File Offset: 0x0002ED34
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x00030B51 File Offset: 0x0002ED51
		[XmlAttribute("LdoVaovienKhac")]
		[Bindable(true)]
		public short? LdoVaovienKhac
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.LdoVaovienKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.LdoVaovienKhac, value);
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00030B68 File Offset: 0x0002ED68
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x00030B85 File Offset: 0x0002ED85
		[XmlAttribute("HbNam")]
		[Bindable(true)]
		public string HbNam
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HbNam);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbNam, value);
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00030B98 File Offset: 0x0002ED98
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x00030BB5 File Offset: 0x0002EDB5
		[Bindable(true)]
		[XmlAttribute("HbNoiCdoan")]
		public string HbNoiCdoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HbNoiCdoan);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbNoiCdoan, value);
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00030BC8 File Offset: 0x0002EDC8
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x00030BE5 File Offset: 0x0002EDE5
		[XmlAttribute("HbDieuTri")]
		[Bindable(true)]
		public short? HbDieuTri
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.HbDieuTri);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbDieuTri, value);
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00030BFC File Offset: 0x0002EDFC
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x00030C19 File Offset: 0x0002EE19
		[Bindable(true)]
		[XmlAttribute("HbTiemInsulin")]
		public short? HbTiemInsulin
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.HbTiemInsulin);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbTiemInsulin, value);
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x00030C30 File Offset: 0x0002EE30
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x00030C4D File Offset: 0x0002EE4D
		[Bindable(true)]
		[XmlAttribute("HbInsulin1")]
		public string HbInsulin1
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HbInsulin1);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbInsulin1, value);
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x00030C60 File Offset: 0x0002EE60
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x00030C7D File Offset: 0x0002EE7D
		[Bindable(true)]
		[XmlAttribute("HbInsulin2")]
		public string HbInsulin2
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HbInsulin2);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbInsulin2, value);
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x00030C90 File Offset: 0x0002EE90
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x00030CAD File Offset: 0x0002EEAD
		[XmlAttribute("HbThuochaDuonghuyet")]
		[Bindable(true)]
		public string HbThuochaDuonghuyet
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HbThuochaDuonghuyet);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbThuochaDuonghuyet, value);
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x00030CC0 File Offset: 0x0002EEC0
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x00030CDD File Offset: 0x0002EEDD
		[Bindable(true)]
		[XmlAttribute("HbHa")]
		public string HbHa
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HbHa);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbHa, value);
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x00030CF0 File Offset: 0x0002EEF0
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x00030D0D File Offset: 0x0002EF0D
		[Bindable(true)]
		[XmlAttribute("HbRllp")]
		public string HbRllp
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HbRllp);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbRllp, value);
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x00030D20 File Offset: 0x0002EF20
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x00030D3D File Offset: 0x0002EF3D
		[Bindable(true)]
		[XmlAttribute("HbThuocChongdong")]
		public string HbThuocChongdong
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HbThuocChongdong);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HbThuocChongdong, value);
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x00030D50 File Offset: 0x0002EF50
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x00030D6D File Offset: 0x0002EF6D
		[XmlAttribute("HtaiMm")]
		[Bindable(true)]
		public short? HtaiMm
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.HtaiMm);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiMm, value);
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x00030D84 File Offset: 0x0002EF84
		// (set) Token: 0x06000D1B RID: 3355 RVA: 0x00030DA1 File Offset: 0x0002EFA1
		[Bindable(true)]
		[XmlAttribute("HtaiGaysc")]
		public short? HtaiGaysc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.HtaiGaysc);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiGaysc, value);
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x00030DB8 File Offset: 0x0002EFB8
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x00030DD5 File Offset: 0x0002EFD5
		[XmlAttribute("HtaiKgDau")]
		[Bindable(true)]
		public string HtaiKgDau
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HtaiKgDau);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiKgDau, value);
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x00030DE8 File Offset: 0x0002EFE8
		// (set) Token: 0x06000D1F RID: 3359 RVA: 0x00030E05 File Offset: 0x0002F005
		[XmlAttribute("HtaiKgSau")]
		[Bindable(true)]
		public string HtaiKgSau
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HtaiKgSau);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiKgSau, value);
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x00030E18 File Offset: 0x0002F018
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x00030E35 File Offset: 0x0002F035
		[XmlAttribute("HtaiKhatnhieu")]
		[Bindable(true)]
		public short? HtaiKhatnhieu
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.HtaiKhatnhieu);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiKhatnhieu, value);
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x00030E4C File Offset: 0x0002F04C
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x00030E69 File Offset: 0x0002F069
		[Bindable(true)]
		[XmlAttribute("HtaiUong")]
		public string HtaiUong
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HtaiUong);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiUong, value);
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x00030E7C File Offset: 0x0002F07C
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x00030E99 File Offset: 0x0002F099
		[Bindable(true)]
		[XmlAttribute("HtaiDainhieu")]
		public short? HtaiDainhieu
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.HtaiDainhieu);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiDainhieu, value);
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00030EB0 File Offset: 0x0002F0B0
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x00030ECD File Offset: 0x0002F0CD
		[XmlAttribute("HtaiDai")]
		[Bindable(true)]
		public string HtaiDai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HtaiDai);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiDai, value);
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00030EE0 File Offset: 0x0002F0E0
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x00030EFD File Offset: 0x0002F0FD
		[Bindable(true)]
		[XmlAttribute("HtaiGiamtl")]
		public short? HtaiGiamtl
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.HtaiGiamtl);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiGiamtl, value);
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x00030F14 File Offset: 0x0002F114
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x00030F31 File Offset: 0x0002F131
		[XmlAttribute("HtaiKhac")]
		[Bindable(true)]
		public string HtaiKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.HtaiKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.HtaiKhac, value);
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00030F44 File Offset: 0x0002F144
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x00030F61 File Offset: 0x0002F161
		[Bindable(true)]
		[XmlAttribute("TsbBtChuaphathien")]
		public short? TsbBtChuaphathien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TsbBtChuaphathien);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbBtChuaphathien, value);
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00030F78 File Offset: 0x0002F178
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x00030F95 File Offset: 0x0002F195
		[XmlAttribute("TsbBtNhoimaucotim")]
		[Bindable(true)]
		public short? TsbBtNhoimaucotim
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TsbBtNhoimaucotim);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbBtNhoimaucotim, value);
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x00030FAC File Offset: 0x0002F1AC
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x00030FC9 File Offset: 0x0002F1C9
		[Bindable(true)]
		[XmlAttribute("TsbBtNamNmct")]
		public string TsbBtNamNmct
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TsbBtNamNmct);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbBtNamNmct, value);
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x00030FDC File Offset: 0x0002F1DC
		// (set) Token: 0x06000D33 RID: 3379 RVA: 0x00030FF9 File Offset: 0x0002F1F9
		[Bindable(true)]
		[XmlAttribute("TsbBtTbmn")]
		public short? TsbBtTbmn
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TsbBtTbmn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbBtTbmn, value);
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00031010 File Offset: 0x0002F210
		// (set) Token: 0x06000D35 RID: 3381 RVA: 0x0003102D File Offset: 0x0002F22D
		[Bindable(true)]
		[XmlAttribute("TsbBtNamTbmn")]
		public string TsbBtNamTbmn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TsbBtNamTbmn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbBtNamTbmn, value);
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x00031040 File Offset: 0x0002F240
		// (set) Token: 0x06000D37 RID: 3383 RVA: 0x0003105D File Offset: 0x0002F25D
		[XmlAttribute("TsbHaNam")]
		[Bindable(true)]
		public string TsbHaNam
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TsbHaNam);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbHaNam, value);
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x00031070 File Offset: 0x0002F270
		// (set) Token: 0x06000D39 RID: 3385 RVA: 0x0003108D File Offset: 0x0002F28D
		[Bindable(true)]
		[XmlAttribute("TsbHaMax")]
		public string TsbHaMax
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TsbHaMax);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbHaMax, value);
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x000310A0 File Offset: 0x0002F2A0
		// (set) Token: 0x06000D3B RID: 3387 RVA: 0x000310BD File Offset: 0x0002F2BD
		[XmlAttribute("TsbBtCON4000")]
		[Bindable(true)]
		public short? TsbBtCON4000
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TsbBtCON4000);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbBtCON4000, value);
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x000310D4 File Offset: 0x0002F2D4
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x000310F1 File Offset: 0x0002F2F1
		[Bindable(true)]
		[XmlAttribute("TsbBtKhac")]
		public string TsbBtKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TsbBtKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsbBtKhac, value);
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00031104 File Offset: 0x0002F304
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x00031121 File Offset: 0x0002F321
		[XmlAttribute("TsgdDtd")]
		[Bindable(true)]
		public short? TsgdDtd
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TsgdDtd);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsgdDtd, value);
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00031138 File Offset: 0x0002F338
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x00031155 File Offset: 0x0002F355
		[XmlAttribute("TsgdTanghuyetap")]
		[Bindable(true)]
		public short? TsgdTanghuyetap
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TsgdTanghuyetap);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsgdTanghuyetap, value);
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0003116C File Offset: 0x0002F36C
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00031189 File Offset: 0x0002F389
		[XmlAttribute("TsgdNhoimaucotim")]
		[Bindable(true)]
		public short? TsgdNhoimaucotim
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TsgdNhoimaucotim);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsgdNhoimaucotim, value);
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x000311A0 File Offset: 0x0002F3A0
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x000311BD File Offset: 0x0002F3BD
		[Bindable(true)]
		[XmlAttribute("TsgdKhac")]
		public string TsgdKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TsgdKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TsgdKhac, value);
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x000311D0 File Offset: 0x0002F3D0
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x000311ED File Offset: 0x0002F3ED
		[XmlAttribute("KcbMatnuoc")]
		[Bindable(true)]
		public short? KcbMatnuoc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.KcbMatnuoc);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbMatnuoc, value);
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00031204 File Offset: 0x0002F404
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00031221 File Offset: 0x0002F421
		[XmlAttribute("KcbXuathuyet")]
		[Bindable(true)]
		public short? KcbXuathuyet
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.KcbXuathuyet);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbXuathuyet, value);
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00031238 File Offset: 0x0002F438
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x00031255 File Offset: 0x0002F455
		[Bindable(true)]
		[XmlAttribute("KcbPhu")]
		public short? KcbPhu
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.KcbPhu);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbPhu, value);
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0003126C File Offset: 0x0002F46C
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x00031289 File Offset: 0x0002F489
		[XmlAttribute("KcbToanthanKhac")]
		[Bindable(true)]
		public string KcbToanthanKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbToanthanKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbToanthanKhac, value);
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0003129C File Offset: 0x0002F49C
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x000312B9 File Offset: 0x0002F4B9
		[Bindable(true)]
		[XmlAttribute("KcbNhiptim")]
		public string KcbNhiptim
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbNhiptim);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbNhiptim, value);
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x000312CC File Offset: 0x0002F4CC
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x000312E9 File Offset: 0x0002F4E9
		[Bindable(true)]
		[XmlAttribute("KcbTthaiNhiptim")]
		public short? KcbTthaiNhiptim
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.KcbTthaiNhiptim);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbTthaiNhiptim, value);
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x00031300 File Offset: 0x0002F500
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x0003131D File Offset: 0x0002F51D
		[XmlAttribute("KcbTiengtim")]
		[Bindable(true)]
		public string KcbTiengtim
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbTiengtim);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbTiengtim, value);
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00031330 File Offset: 0x0002F530
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x0003134D File Offset: 0x0002F54D
		[Bindable(true)]
		[XmlAttribute("KcbHohap")]
		public string KcbHohap
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbHohap);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbHohap, value);
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00031360 File Offset: 0x0002F560
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x0003137D File Offset: 0x0002F57D
		[XmlAttribute("KcbBung")]
		[Bindable(true)]
		public string KcbBung
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbBung);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbBung, value);
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x00031390 File Offset: 0x0002F590
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x000313AD File Offset: 0x0002F5AD
		[Bindable(true)]
		[XmlAttribute("KcbChanphai")]
		public short? KcbChanphai
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.KcbChanphai);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbChanphai, value);
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x000313C4 File Offset: 0x0002F5C4
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x000313E1 File Offset: 0x0002F5E1
		[Bindable(true)]
		[XmlAttribute("KcbChanphaiKhac")]
		public string KcbChanphaiKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbChanphaiKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbChanphaiKhac, value);
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x000313F4 File Offset: 0x0002F5F4
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x00031411 File Offset: 0x0002F611
		[Bindable(true)]
		[XmlAttribute("KcbChantrai")]
		public short? KcbChantrai
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.KcbChantrai);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbChantrai, value);
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x00031428 File Offset: 0x0002F628
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x00031445 File Offset: 0x0002F645
		[XmlAttribute("KcbChantraiKhac")]
		[Bindable(true)]
		public string KcbChantraiKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbChantraiKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbChantraiKhac, value);
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x00031458 File Offset: 0x0002F658
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x00031475 File Offset: 0x0002F675
		[XmlAttribute("KcbMatphai")]
		[Bindable(true)]
		public string KcbMatphai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbMatphai);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbMatphai, value);
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x00031488 File Offset: 0x0002F688
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x000314A5 File Offset: 0x0002F6A5
		[Bindable(true)]
		[XmlAttribute("KcbMattrai")]
		public string KcbMattrai
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbMattrai);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbMattrai, value);
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x000314B8 File Offset: 0x0002F6B8
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x000314D5 File Offset: 0x0002F6D5
		[Bindable(true)]
		[XmlAttribute("KcbRanghammat")]
		public string KcbRanghammat
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbRanghammat);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbRanghammat, value);
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x000314E8 File Offset: 0x0002F6E8
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x00031505 File Offset: 0x0002F705
		[Bindable(true)]
		[XmlAttribute("KcbTkinhKhac")]
		public string KcbTkinhKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbTkinhKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbTkinhKhac, value);
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x00031518 File Offset: 0x0002F718
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x00031535 File Offset: 0x0002F735
		[XmlAttribute("KcbMach")]
		[Bindable(true)]
		public string KcbMach
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbMach);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbMach, value);
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x00031548 File Offset: 0x0002F748
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00031565 File Offset: 0x0002F765
		[Bindable(true)]
		[XmlAttribute("KcbNhietdo")]
		public string KcbNhietdo
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbNhietdo);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbNhietdo, value);
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x00031578 File Offset: 0x0002F778
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x00031595 File Offset: 0x0002F795
		[Bindable(true)]
		[XmlAttribute("KcbHuyetap1")]
		public string KcbHuyetap1
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbHuyetap1);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbHuyetap1, value);
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x000315A8 File Offset: 0x0002F7A8
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x000315C5 File Offset: 0x0002F7C5
		[Bindable(true)]
		[XmlAttribute("KcbHuyetap2")]
		public string KcbHuyetap2
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbHuyetap2);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbHuyetap2, value);
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x000315D8 File Offset: 0x0002F7D8
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x000315F5 File Offset: 0x0002F7F5
		[XmlAttribute("KcbNhiptho")]
		[Bindable(true)]
		public string KcbNhiptho
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbNhiptho);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbNhiptho, value);
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x00031608 File Offset: 0x0002F808
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x00031625 File Offset: 0x0002F825
		[XmlAttribute("KcbCannang")]
		[Bindable(true)]
		public string KcbCannang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbCannang);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbCannang, value);
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x00031638 File Offset: 0x0002F838
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x00031655 File Offset: 0x0002F855
		[Bindable(true)]
		[XmlAttribute("KcbChieucao")]
		public string KcbChieucao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbChieucao);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbChieucao, value);
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x00031668 File Offset: 0x0002F868
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x00031685 File Offset: 0x0002F885
		[XmlAttribute("KcbBmi")]
		[Bindable(true)]
		public string KcbBmi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbBmi);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbBmi, value);
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x00031698 File Offset: 0x0002F898
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x000316B5 File Offset: 0x0002F8B5
		[XmlAttribute("KcbTomtatClsChinh")]
		[Bindable(true)]
		public string KcbTomtatClsChinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbTomtatClsChinh);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbTomtatClsChinh, value);
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x000316C8 File Offset: 0x0002F8C8
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x000316E5 File Offset: 0x0002F8E5
		[XmlAttribute("KcbCdoanBdau")]
		[Bindable(true)]
		public string KcbCdoanBdau
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbCdoanBdau);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbCdoanBdau, value);
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x000316F8 File Offset: 0x0002F8F8
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x00031715 File Offset: 0x0002F915
		[Bindable(true)]
		[XmlAttribute("KcbDaXly")]
		public string KcbDaXly
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbDaXly);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbDaXly, value);
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00031728 File Offset: 0x0002F928
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x00031745 File Offset: 0x0002F945
		[Bindable(true)]
		[XmlAttribute("KcbCdoanRavien")]
		public string KcbCdoanRavien
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.KcbCdoanRavien);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbCdoanRavien, value);
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x00031758 File Offset: 0x0002F958
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x00031775 File Offset: 0x0002F975
		[XmlAttribute("KcbDtriTungay")]
		[Bindable(true)]
		public DateTime? KcbDtriTungay
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBenhAn.Columns.KcbDtriTungay);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbDtriTungay, value);
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0003178C File Offset: 0x0002F98C
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x000317A9 File Offset: 0x0002F9A9
		[Bindable(true)]
		[XmlAttribute("KcbDtriDenngay")]
		public DateTime? KcbDtriDenngay
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBenhAn.Columns.KcbDtriDenngay);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.KcbDtriDenngay, value);
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x000317C0 File Offset: 0x0002F9C0
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x000317DD File Offset: 0x0002F9DD
		[XmlAttribute("TkbaQtrinhBenhlyDbienCls")]
		[Bindable(true)]
		public string TkbaQtrinhBenhlyDbienCls
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TkbaQtrinhBenhlyDbienCls);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TkbaQtrinhBenhlyDbienCls, value);
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x000317F0 File Offset: 0x0002F9F0
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x0003180D File Offset: 0x0002FA0D
		[Bindable(true)]
		[XmlAttribute("TkbaPphapDtri")]
		public string TkbaPphapDtri
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TkbaPphapDtri);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TkbaPphapDtri, value);
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00031820 File Offset: 0x0002FA20
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0003183D File Offset: 0x0002FA3D
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public short? TrangThai
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00031854 File Offset: 0x0002FA54
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x00031871 File Offset: 0x0002FA71
		[Bindable(true)]
		[XmlAttribute("NamSinh")]
		public short? NamSinh
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.NamSinh);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NamSinh, value);
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x00031888 File Offset: 0x0002FA88
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x000318A5 File Offset: 0x0002FAA5
		[XmlAttribute("DiaChi")]
		[Bindable(true)]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.DiaChi, value);
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x000318B8 File Offset: 0x0002FAB8
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x000318D5 File Offset: 0x0002FAD5
		[XmlAttribute("DoiTuong")]
		[Bindable(true)]
		public string DoiTuong
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.DoiTuong);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.DoiTuong, value);
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x000318E8 File Offset: 0x0002FAE8
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x00031905 File Offset: 0x0002FB05
		[Bindable(true)]
		[XmlAttribute("SoBhyt")]
		public string SoBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.SoBhyt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.SoBhyt, value);
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00031918 File Offset: 0x0002FB18
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x00031935 File Offset: 0x0002FB35
		[XmlAttribute("IcdBenhChnh")]
		[Bindable(true)]
		public string IcdBenhChnh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.IcdBenhChnh);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.IcdBenhChnh, value);
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00031948 File Offset: 0x0002FB48
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x00031965 File Offset: 0x0002FB65
		[XmlAttribute("TenBenhChinh")]
		[Bindable(true)]
		public string TenBenhChinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TenBenhChinh);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TenBenhChinh, value);
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x00031978 File Offset: 0x0002FB78
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x00031995 File Offset: 0x0002FB95
		[Bindable(true)]
		[XmlAttribute("IcdBenhPhu")]
		public string IcdBenhPhu
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.IcdBenhPhu);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.IcdBenhPhu, value);
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x000319A8 File Offset: 0x0002FBA8
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x000319C5 File Offset: 0x0002FBC5
		[XmlAttribute("TenBenhPhu")]
		[Bindable(true)]
		public string TenBenhPhu
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TenBenhPhu);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TenBenhPhu, value);
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000319D8 File Offset: 0x0002FBD8
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x000319F5 File Offset: 0x0002FBF5
		[Bindable(true)]
		[XmlAttribute("TkbaTomtatKqCls")]
		public string TkbaTomtatKqCls
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TkbaTomtatKqCls);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TkbaTomtatKqCls, value);
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00031A08 File Offset: 0x0002FC08
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x00031A25 File Offset: 0x0002FC25
		[Bindable(true)]
		[XmlAttribute("TkbaTtRavien")]
		public string TkbaTtRavien
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TkbaTtRavien);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TkbaTtRavien, value);
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x00031A38 File Offset: 0x0002FC38
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x00031A55 File Offset: 0x0002FC55
		[XmlAttribute("TkbaHuongTtTieptheo")]
		[Bindable(true)]
		public string TkbaHuongTtTieptheo
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TkbaHuongTtTieptheo);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TkbaHuongTtTieptheo, value);
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00031A68 File Offset: 0x0002FC68
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00031A85 File Offset: 0x0002FC85
		[Bindable(true)]
		[XmlAttribute("TgLlvvMm")]
		public short? TgLlvvMm
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgLlvvMm);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgLlvvMm, value);
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x00031A9C File Offset: 0x0002FC9C
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x00031AB9 File Offset: 0x0002FCB9
		[Bindable(true)]
		[XmlAttribute("TgLdvvGsc")]
		public short? TgLdvvGsc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgLdvvGsc);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgLdvvGsc, value);
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00031AD0 File Offset: 0x0002FCD0
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x00031AED File Offset: 0x0002FCED
		[Bindable(true)]
		[XmlAttribute("TgLdvvRct")]
		public short? TgLdvvRct
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgLdvvRct);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgLdvvRct, value);
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00031B04 File Offset: 0x0002FD04
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x00031B21 File Offset: 0x0002FD21
		[Bindable(true)]
		[XmlAttribute("TgLdvvCt")]
		public short? TgLdvvCt
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgLdvvCt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgLdvvCt, value);
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00031B38 File Offset: 0x0002FD38
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x00031B55 File Offset: 0x0002FD55
		[XmlAttribute("TgLdvvMl")]
		[Bindable(true)]
		public short? TgLdvvMl
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgLdvvMl);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgLdvvMl, value);
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00031B6C File Offset: 0x0002FD6C
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x00031B89 File Offset: 0x0002FD89
		[XmlAttribute("TgLdvvKhac")]
		[Bindable(true)]
		public short? TgLdvvKhac
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgLdvvKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgLdvvKhac, value);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00031BA0 File Offset: 0x0002FDA0
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x00031BBD File Offset: 0x0002FDBD
		[Bindable(true)]
		[XmlAttribute("TgLdvvKHAC1")]
		public string TgLdvvKHAC1
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgLdvvKHAC1);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgLdvvKHAC1, value);
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00031BD0 File Offset: 0x0002FDD0
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x00031BED File Offset: 0x0002FDED
		[Bindable(true)]
		[XmlAttribute("TgHbQtblChandoan")]
		public string TgHbQtblChandoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbQtblChandoan);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblChandoan, value);
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00031C00 File Offset: 0x0002FE00
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x00031C1D File Offset: 0x0002FE1D
		[XmlAttribute("TgHbQtblNam")]
		[Bindable(true)]
		public string TgHbQtblNam
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbQtblNam);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblNam, value);
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00031C30 File Offset: 0x0002FE30
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x00031C4D File Offset: 0x0002FE4D
		[Bindable(true)]
		[XmlAttribute("TgHbQtblNoiChanDoan")]
		public string TgHbQtblNoiChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbQtblNoiChanDoan);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblNoiChanDoan, value);
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x00031C60 File Offset: 0x0002FE60
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00031C7D File Offset: 0x0002FE7D
		[XmlAttribute("TgHbQtblDieutriDeu")]
		[Bindable(true)]
		public short? TgHbQtblDieutriDeu
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbQtblDieutriDeu);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblDieutriDeu, value);
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00031C94 File Offset: 0x0002FE94
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x00031CB1 File Offset: 0x0002FEB1
		[Bindable(true)]
		[XmlAttribute("TgHbQtblThuocDIEUTRI1")]
		public string TgHbQtblThuocDIEUTRI1
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI1);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI1, value);
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00031CC4 File Offset: 0x0002FEC4
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x00031CE1 File Offset: 0x0002FEE1
		[XmlAttribute("TgHbQtblThuocDIEUTRI2")]
		[Bindable(true)]
		public string TgHbQtblThuocDIEUTRI2
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI2);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI2, value);
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00031CF4 File Offset: 0x0002FEF4
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x00031D11 File Offset: 0x0002FF11
		[XmlAttribute("TgHbQtblThuocDIEUTRI3")]
		[Bindable(true)]
		public string TgHbQtblThuocDIEUTRI3
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI3);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI3, value);
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x00031D24 File Offset: 0x0002FF24
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x00031D41 File Offset: 0x0002FF41
		[Bindable(true)]
		[XmlAttribute("TgHbQtblThuocDIEUTRI4")]
		public string TgHbQtblThuocDIEUTRI4
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI4);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI4, value);
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x00031D54 File Offset: 0x0002FF54
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x00031D71 File Offset: 0x0002FF71
		[XmlAttribute("TgHbQtblThuocDIEUTRI5")]
		[Bindable(true)]
		public string TgHbQtblThuocDIEUTRI5
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI5);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbQtblThuocDIEUTRI5, value);
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x00031D84 File Offset: 0x0002FF84
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x00031DA1 File Offset: 0x0002FFA1
		[XmlAttribute("TgHbHtMm")]
		[Bindable(true)]
		public short? TgHbHtMm
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbHtMm);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtMm, value);
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00031DB8 File Offset: 0x0002FFB8
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x00031DD5 File Offset: 0x0002FFD5
		[Bindable(true)]
		[XmlAttribute("TgHbHtGsc")]
		public short? TgHbHtGsc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbHtGsc);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtGsc, value);
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00031DEC File Offset: 0x0002FFEC
		// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x00031E09 File Offset: 0x00030009
		[Bindable(true)]
		[XmlAttribute("TgHbHtKgdau")]
		public string TgHbHtKgdau
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbHtKgdau);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtKgdau, value);
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x00031E1C File Offset: 0x0003001C
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x00031E39 File Offset: 0x00030039
		[Bindable(true)]
		[XmlAttribute("TgHbHtKgcuoi")]
		public string TgHbHtKgcuoi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbHtKgcuoi);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtKgcuoi, value);
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x00031E4C File Offset: 0x0003004C
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x00031E69 File Offset: 0x00030069
		[XmlAttribute("TgHbHtRct")]
		[Bindable(true)]
		public short? TgHbHtRct
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbHtRct);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtRct, value);
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x00031E80 File Offset: 0x00030080
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x00031E9D File Offset: 0x0003009D
		[Bindable(true)]
		[XmlAttribute("TgHbHtVtgt")]
		public short? TgHbHtVtgt
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbHtVtgt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtVtgt, value);
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00031EB4 File Offset: 0x000300B4
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x00031ED1 File Offset: 0x000300D1
		[Bindable(true)]
		[XmlAttribute("TgHbHtMl")]
		public short? TgHbHtMl
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbHtMl);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtMl, value);
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00031EE8 File Offset: 0x000300E8
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x00031F05 File Offset: 0x00030105
		[Bindable(true)]
		[XmlAttribute("TgHbHtNnb")]
		public short? TgHbHtNnb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbHtNnb);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtNnb, value);
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x00031F1C File Offset: 0x0003011C
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x00031F39 File Offset: 0x00030139
		[Bindable(true)]
		[XmlAttribute("TgHbHtRlth")]
		public short? TgHbHtRlth
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbHtRlth);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtRlth, value);
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x00031F50 File Offset: 0x00030150
		// (set) Token: 0x06000DD3 RID: 3539 RVA: 0x00031F6D File Offset: 0x0003016D
		[Bindable(true)]
		[XmlAttribute("TgHbHtTcp")]
		public string TgHbHtTcp
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbHtTcp);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtTcp, value);
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00031F80 File Offset: 0x00030180
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x00031F9D File Offset: 0x0003019D
		[XmlAttribute("TgHbHtSldn")]
		[Bindable(true)]
		public string TgHbHtSldn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbHtSldn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtSldn, value);
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x00031FB0 File Offset: 0x000301B0
		// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x00031FCD File Offset: 0x000301CD
		[Bindable(true)]
		[XmlAttribute("TgHbHtKhac")]
		public string TgHbHtKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbHtKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbHtKhac, value);
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00031FE0 File Offset: 0x000301E0
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x00031FFD File Offset: 0x000301FD
		[Bindable(true)]
		[XmlAttribute("TgHbTsbHpq")]
		public short? TgHbTsbHpq
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbTsbHpq);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbTsbHpq, value);
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00032014 File Offset: 0x00030214
		// (set) Token: 0x06000DDB RID: 3547 RVA: 0x00032031 File Offset: 0x00030231
		[Bindable(true)]
		[XmlAttribute("TgHbTsbBldd")]
		public short? TgHbTsbBldd
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbTsbBldd);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbTsbBldd, value);
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x00032048 File Offset: 0x00030248
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x00032065 File Offset: 0x00030265
		[XmlAttribute("TgHbTsbKn")]
		[Bindable(true)]
		public short? TgHbTsbKn
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbTsbKn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbTsbKn, value);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x0003207C File Offset: 0x0003027C
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x00032099 File Offset: 0x00030299
		[Bindable(true)]
		[XmlAttribute("TgHbTsbKhac")]
		public string TgHbTsbKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbTsbKhac);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbTsbKhac, value);
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x000320AC File Offset: 0x000302AC
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x000320C9 File Offset: 0x000302C9
		[Bindable(true)]
		[XmlAttribute("TgHbTsbBasedow")]
		public short? TgHbTsbBasedow
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbTsbBasedow);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbTsbBasedow, value);
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x000320E0 File Offset: 0x000302E0
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x000320FD File Offset: 0x000302FD
		[Bindable(true)]
		[XmlAttribute("TgHbTsbBc")]
		public short? TgHbTsbBc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgHbTsbBc);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbTsbBc, value);
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00032114 File Offset: 0x00030314
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x00032131 File Offset: 0x00030331
		[XmlAttribute("TgHbTsbKHAC1")]
		[Bindable(true)]
		public string TgHbTsbKHAC1
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgHbTsbKHAC1);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgHbTsbKHAC1, value);
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x00032144 File Offset: 0x00030344
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x00032161 File Offset: 0x00030361
		[Bindable(true)]
		[XmlAttribute("TgKbKbDna")]
		public short? TgKbKbDna
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbDna);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbDna, value);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00032178 File Offset: 0x00030378
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x00032195 File Offset: 0x00030395
		[XmlAttribute("TgKbKbCmmv")]
		[Bindable(true)]
		public short? TgKbKbCmmv
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbCmmv);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbCmmv, value);
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x000321AC File Offset: 0x000303AC
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x000321C9 File Offset: 0x000303C9
		[Bindable(true)]
		[XmlAttribute("TgKbKbTr")]
		public short? TgKbKbTr
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbTr);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTr, value);
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x000321E0 File Offset: 0x000303E0
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x000321FD File Offset: 0x000303FD
		[Bindable(true)]
		[XmlAttribute("TgKbKbNt")]
		public string TgKbKbNt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbNt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbNt, value);
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00032210 File Offset: 0x00030410
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x0003222D File Offset: 0x0003042D
		[Bindable(true)]
		[XmlAttribute("TgKbKbNtDeu")]
		public short? TgKbKbNtDeu
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbNtDeu);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbNtDeu, value);
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00032244 File Offset: 0x00030444
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x00032261 File Offset: 0x00030461
		[XmlAttribute("TgKbKbTt")]
		[Bindable(true)]
		public string TgKbKbTt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbTt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTt, value);
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00032274 File Offset: 0x00030474
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x00032291 File Offset: 0x00030491
		[XmlAttribute("TgKbKbLa")]
		[Bindable(true)]
		public short? TgKbKbLa
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbLa);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbLa, value);
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x000322A8 File Offset: 0x000304A8
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x000322C5 File Offset: 0x000304C5
		[Bindable(true)]
		[XmlAttribute("TgKbKbLb")]
		public short? TgKbKbLb
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbLb);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbLb, value);
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x000322DC File Offset: 0x000304DC
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x000322F9 File Offset: 0x000304F9
		[Bindable(true)]
		[XmlAttribute("TgKbKbLl")]
		public short? TgKbKbLl
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbLl);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbLl, value);
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00032310 File Offset: 0x00030510
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0003232D File Offset: 0x0003052D
		[Bindable(true)]
		[XmlAttribute("TgKbKbLll")]
		public short? TgKbKbLll
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbLll);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbLll, value);
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00032344 File Offset: 0x00030544
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x00032361 File Offset: 0x00030561
		[Bindable(true)]
		[XmlAttribute("TgKbKbMdm")]
		public short? TgKbKbMdm
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbMdm);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbMdm, value);
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x00032378 File Offset: 0x00030578
		// (set) Token: 0x06000DFD RID: 3581 RVA: 0x00032395 File Offset: 0x00030595
		[XmlAttribute("TgKbKbMdc")]
		[Bindable(true)]
		public short? TgKbKbMdc
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbMdc);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbMdc, value);
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x000323AC File Offset: 0x000305AC
		// (set) Token: 0x06000DFF RID: 3583 RVA: 0x000323C9 File Offset: 0x000305C9
		[Bindable(true)]
		[XmlAttribute("TgKbKbBlt")]
		public short? TgKbKbBlt
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbBlt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbBlt, value);
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x000323E0 File Offset: 0x000305E0
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x000323FD File Offset: 0x000305FD
		[XmlAttribute("TgKbKbBntp")]
		[Bindable(true)]
		public short? TgKbKbBntp
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbBntp);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbBntp, value);
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00032414 File Offset: 0x00030614
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x00032431 File Offset: 0x00030631
		[XmlAttribute("TgKbKbBntt")]
		[Bindable(true)]
		public short? TgKbKbBntt
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbBntt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbBntt, value);
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00032448 File Offset: 0x00030648
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x00032465 File Offset: 0x00030665
		[Bindable(true)]
		[XmlAttribute("TgKbKbBN2T")]
		public short? TgKbKbBN2T
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbBN2T);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbBN2T, value);
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x0003247C File Offset: 0x0003067C
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x00032499 File Offset: 0x00030699
		[Bindable(true)]
		[XmlAttribute("TgKbKbTtttp")]
		public short? TgKbKbTtttp
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbTtttp);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTtttp, value);
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x000324B0 File Offset: 0x000306B0
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x000324CD File Offset: 0x000306CD
		[XmlAttribute("TgKbKbTtttt")]
		[Bindable(true)]
		public short? TgKbKbTtttt
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbTtttt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTtttt, value);
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x000324E4 File Offset: 0x000306E4
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x00032501 File Offset: 0x00030701
		[XmlAttribute("TgKbKbTtltp")]
		[Bindable(true)]
		public short? TgKbKbTtltp
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbTtltp);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTtltp, value);
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x00032518 File Offset: 0x00030718
		// (set) Token: 0x06000E0D RID: 3597 RVA: 0x00032535 File Offset: 0x00030735
		[Bindable(true)]
		[XmlAttribute("TgKbKbTtltt")]
		public short? TgKbKbTtltt
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.TgKbKbTtltt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTtltt, value);
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0003254C File Offset: 0x0003074C
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x00032569 File Offset: 0x00030769
		[XmlAttribute("TgKbKbMp")]
		[Bindable(true)]
		public string TgKbKbMp
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbMp);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbMp, value);
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0003257C File Offset: 0x0003077C
		// (set) Token: 0x06000E11 RID: 3601 RVA: 0x00032599 File Offset: 0x00030799
		[Bindable(true)]
		[XmlAttribute("TgKbKbMt")]
		public string TgKbKbMt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbMt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbMt, value);
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x000325AC File Offset: 0x000307AC
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x000325C9 File Offset: 0x000307C9
		[XmlAttribute("TgKbKbB")]
		[Bindable(true)]
		public string TgKbKbB
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbB);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbB, value);
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x000325DC File Offset: 0x000307DC
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x000325F9 File Offset: 0x000307F9
		[Bindable(true)]
		[XmlAttribute("TgKbKbTk")]
		public string TgKbKbTk
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbTk);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTk, value);
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0003260C File Offset: 0x0003080C
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x00032629 File Offset: 0x00030829
		[Bindable(true)]
		[XmlAttribute("TgKbKbHh")]
		public string TgKbKbHh
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbHh);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbHh, value);
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0003263C File Offset: 0x0003083C
		// (set) Token: 0x06000E19 RID: 3609 RVA: 0x00032659 File Offset: 0x00030859
		[XmlAttribute("TgKbKbTtkqcks")]
		[Bindable(true)]
		public string TgKbKbTtkqcks
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbTtkqcks);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTtkqcks, value);
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0003266C File Offset: 0x0003086C
		// (set) Token: 0x06000E1B RID: 3611 RVA: 0x00032689 File Offset: 0x00030889
		[XmlAttribute("TgKbKbCdbd")]
		[Bindable(true)]
		public string TgKbKbCdbd
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbCdbd);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbCdbd, value);
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x0003269C File Offset: 0x0003089C
		// (set) Token: 0x06000E1D RID: 3613 RVA: 0x000326B9 File Offset: 0x000308B9
		[XmlAttribute("TgKbKbDxl")]
		[Bindable(true)]
		public string TgKbKbDxl
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbDxl);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbDxl, value);
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x000326CC File Offset: 0x000308CC
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x000326E9 File Offset: 0x000308E9
		[XmlAttribute("TgKbKbCdrv")]
		[Bindable(true)]
		public string TgKbKbCdrv
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbCdrv);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbCdrv, value);
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x000326FC File Offset: 0x000308FC
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x00032719 File Offset: 0x00030919
		[Bindable(true)]
		[XmlAttribute("TgKbKbTungay")]
		public DateTime? TgKbKbTungay
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBenhAn.Columns.TgKbKbTungay);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbTungay, value);
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x00032730 File Offset: 0x00030930
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x0003274D File Offset: 0x0003094D
		[XmlAttribute("TgKbKbDenngay")]
		[Bindable(true)]
		public DateTime? TgKbKbDenngay
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBenhAn.Columns.TgKbKbDenngay);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbDenngay, value);
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00032764 File Offset: 0x00030964
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x00032781 File Offset: 0x00030981
		[XmlAttribute("TgKbKbMach")]
		[Bindable(true)]
		public string TgKbKbMach
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbMach);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbMach, value);
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x00032794 File Offset: 0x00030994
		// (set) Token: 0x06000E27 RID: 3623 RVA: 0x000327B1 File Offset: 0x000309B1
		[Bindable(true)]
		[XmlAttribute("TgKbKbNhietdo")]
		public string TgKbKbNhietdo
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbNhietdo);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbNhietdo, value);
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x000327C4 File Offset: 0x000309C4
		// (set) Token: 0x06000E29 RID: 3625 RVA: 0x000327E1 File Offset: 0x000309E1
		[Bindable(true)]
		[XmlAttribute("TgKbKbHuyetap")]
		public string TgKbKbHuyetap
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbHuyetap);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbHuyetap, value);
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x000327F4 File Offset: 0x000309F4
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x00032811 File Offset: 0x00030A11
		[XmlAttribute("TgKbKbNhiptho")]
		[Bindable(true)]
		public string TgKbKbNhiptho
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbNhiptho);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbNhiptho, value);
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x00032824 File Offset: 0x00030A24
		// (set) Token: 0x06000E2D RID: 3629 RVA: 0x00032841 File Offset: 0x00030A41
		[Bindable(true)]
		[XmlAttribute("TgKbKbCannang")]
		public string TgKbKbCannang
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbCannang);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbCannang, value);
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x00032854 File Offset: 0x00030A54
		// (set) Token: 0x06000E2F RID: 3631 RVA: 0x00032871 File Offset: 0x00030A71
		[Bindable(true)]
		[XmlAttribute("TgKbKbChieucao")]
		public string TgKbKbChieucao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbChieucao);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbChieucao, value);
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x00032884 File Offset: 0x00030A84
		// (set) Token: 0x06000E31 RID: 3633 RVA: 0x000328A1 File Offset: 0x00030AA1
		[XmlAttribute("TgKbKbBmi")]
		[Bindable(true)]
		public string TgKbKbBmi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.TgKbKbBmi);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.TgKbKbBmi, value);
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x000328B4 File Offset: 0x00030AB4
		// (set) Token: 0x06000E33 RID: 3635 RVA: 0x000328D1 File Offset: 0x00030AD1
		[XmlAttribute("InPhieuLog")]
		[Bindable(true)]
		public short? InPhieuLog
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.InPhieuLog);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.InPhieuLog, value);
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x000328E8 File Offset: 0x00030AE8
		// (set) Token: 0x06000E35 RID: 3637 RVA: 0x00032905 File Offset: 0x00030B05
		[XmlAttribute("NgayIn")]
		[Bindable(true)]
		public DateTime? NgayIn
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBenhAn.Columns.NgayIn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NgayIn, value);
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x0003291C File Offset: 0x00030B1C
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x00032939 File Offset: 0x00030B39
		[Bindable(true)]
		[XmlAttribute("NguoiIn")]
		public string NguoiIn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.NguoiIn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NguoiIn, value);
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0003294C File Offset: 0x00030B4C
		// (set) Token: 0x06000E39 RID: 3641 RVA: 0x00032969 File Offset: 0x00030B69
		[Bindable(true)]
		[XmlAttribute("LoaiBenhAn")]
		public short? LoaiBenhAn
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.LoaiBenhAn);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.LoaiBenhAn, value);
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x00032980 File Offset: 0x00030B80
		// (set) Token: 0x06000E3B RID: 3643 RVA: 0x0003299D File Offset: 0x00030B9D
		[Bindable(true)]
		[XmlAttribute("BaLog")]
		public short? BaLog
		{
			get
			{
				return base.GetColumnValue<short?>(KcbBenhAn.Columns.BaLog);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BaLog, value);
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x000329B4 File Offset: 0x00030BB4
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x000329D1 File Offset: 0x00030BD1
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBenhAn.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x000329E8 File Offset: 0x00030BE8
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x00032A05 File Offset: 0x00030C05
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00032A18 File Offset: 0x00030C18
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x00032A35 File Offset: 0x00030C35
		[Bindable(true)]
		[XmlAttribute("BatLdvv")]
		public string BatLdvv
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatLdvv);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatLdvv, value);
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x00032A48 File Offset: 0x00030C48
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x00032A65 File Offset: 0x00030C65
		[Bindable(true)]
		[XmlAttribute("BatBhQtbl")]
		public string BatBhQtbl
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatBhQtbl);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatBhQtbl, value);
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x00032A78 File Offset: 0x00030C78
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x00032A95 File Offset: 0x00030C95
		[Bindable(true)]
		[XmlAttribute("BatHbBt")]
		public string BatHbBt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatHbBt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatHbBt, value);
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x00032AA8 File Offset: 0x00030CA8
		// (set) Token: 0x06000E47 RID: 3655 RVA: 0x00032AC5 File Offset: 0x00030CC5
		[Bindable(true)]
		[XmlAttribute("BatHbGd")]
		public string BatHbGd
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatHbGd);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatHbGd, value);
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x00032AD8 File Offset: 0x00030CD8
		// (set) Token: 0x06000E49 RID: 3657 RVA: 0x00032AF5 File Offset: 0x00030CF5
		[XmlAttribute("BatKbTt")]
		[Bindable(true)]
		public string BatKbTt
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatKbTt);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatKbTt, value);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00032B08 File Offset: 0x00030D08
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x00032B25 File Offset: 0x00030D25
		[Bindable(true)]
		[XmlAttribute("BatKbCbp")]
		public string BatKbCbp
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatKbCbp);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatKbCbp, value);
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00032B38 File Offset: 0x00030D38
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x00032B55 File Offset: 0x00030D55
		[Bindable(true)]
		[XmlAttribute("BatKbKqcls")]
		public string BatKbKqcls
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatKbKqcls);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatKbKqcls, value);
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x00032B68 File Offset: 0x00030D68
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x00032B85 File Offset: 0x00030D85
		[XmlAttribute("BatKbCdbd")]
		[Bindable(true)]
		public string BatKbCdbd
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatKbCdbd);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatKbCdbd, value);
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x00032B98 File Offset: 0x00030D98
		// (set) Token: 0x06000E51 RID: 3665 RVA: 0x00032BB5 File Offset: 0x00030DB5
		[XmlAttribute("BatKbDxl")]
		[Bindable(true)]
		public string BatKbDxl
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatKbDxl);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatKbDxl, value);
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00032BC8 File Offset: 0x00030DC8
		// (set) Token: 0x06000E53 RID: 3667 RVA: 0x00032BE5 File Offset: 0x00030DE5
		[Bindable(true)]
		[XmlAttribute("BatKbCdrv")]
		public string BatKbCdrv
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.BatKbCdrv);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.BatKbCdrv, value);
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x00032BF8 File Offset: 0x00030DF8
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x00032C15 File Offset: 0x00030E15
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x00032C28 File Offset: 0x00030E28
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x00032C45 File Offset: 0x00030E45
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBenhAn.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00032C5C File Offset: 0x00030E5C
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x00032C79 File Offset: 0x00030E79
		[XmlAttribute("NgayKham")]
		[Bindable(true)]
		public DateTime? NgayKham
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBenhAn.Columns.NgayKham);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.NgayKham, value);
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00032C90 File Offset: 0x00030E90
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x00032CAD File Offset: 0x00030EAD
		[XmlAttribute("LastActionName")]
		[Bindable(true)]
		public string LastActionName
		{
			get
			{
				return base.GetColumnValue<string>(KcbBenhAn.Columns.LastActionName);
			}
			set
			{
				base.SetColumnValue(KcbBenhAn.Columns.LastActionName, value);
			}
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x00032CC0 File Offset: 0x00030EC0
		public static void Insert(string varSoBenhAn, string varLoaiBa, long varIdBnhan, string varMaLuotkham, string varNgaySinh, string varThangSinh, string varDanToc, string varNoiLamviec, string varThongtinLhe, string varDthoaiLhe, string varCdoanGioithieu, short? varYTe, short? varLdoVaovienMm, short? varLdoVaovienGsc, short? varLdoVaovienKndn, short? varLdoVaovienGtl, short? varLdoVaovienKhac, string varHbNam, string varHbNoiCdoan, short? varHbDieuTri, short? varHbTiemInsulin, string varHbInsulin1, string varHbInsulin2, string varHbThuochaDuonghuyet, string varHbHa, string varHbRllp, string varHbThuocChongdong, short? varHtaiMm, short? varHtaiGaysc, string varHtaiKgDau, string varHtaiKgSau, short? varHtaiKhatnhieu, string varHtaiUong, short? varHtaiDainhieu, string varHtaiDai, short? varHtaiGiamtl, string varHtaiKhac, short? varTsbBtChuaphathien, short? varTsbBtNhoimaucotim, string varTsbBtNamNmct, short? varTsbBtTbmn, string varTsbBtNamTbmn, string varTsbHaNam, string varTsbHaMax, short? varTsbBtCON4000, string varTsbBtKhac, short? varTsgdDtd, short? varTsgdTanghuyetap, short? varTsgdNhoimaucotim, string varTsgdKhac, short? varKcbMatnuoc, short? varKcbXuathuyet, short? varKcbPhu, string varKcbToanthanKhac, string varKcbNhiptim, short? varKcbTthaiNhiptim, string varKcbTiengtim, string varKcbHohap, string varKcbBung, short? varKcbChanphai, string varKcbChanphaiKhac, short? varKcbChantrai, string varKcbChantraiKhac, string varKcbMatphai, string varKcbMattrai, string varKcbRanghammat, string varKcbTkinhKhac, string varKcbMach, string varKcbNhietdo, string varKcbHuyetap1, string varKcbHuyetap2, string varKcbNhiptho, string varKcbCannang, string varKcbChieucao, string varKcbBmi, string varKcbTomtatClsChinh, string varKcbCdoanBdau, string varKcbDaXly, string varKcbCdoanRavien, DateTime? varKcbDtriTungay, DateTime? varKcbDtriDenngay, string varTkbaQtrinhBenhlyDbienCls, string varTkbaPphapDtri, short? varTrangThai, short? varNamSinh, string varDiaChi, string varDoiTuong, string varSoBhyt, string varIcdBenhChnh, string varTenBenhChinh, string varIcdBenhPhu, string varTenBenhPhu, string varTkbaTomtatKqCls, string varTkbaTtRavien, string varTkbaHuongTtTieptheo, short? varTgLlvvMm, short? varTgLdvvGsc, short? varTgLdvvRct, short? varTgLdvvCt, short? varTgLdvvMl, short? varTgLdvvKhac, string varTgLdvvKHAC1, string varTgHbQtblChandoan, string varTgHbQtblNam, string varTgHbQtblNoiChanDoan, short? varTgHbQtblDieutriDeu, string varTgHbQtblThuocDIEUTRI1, string varTgHbQtblThuocDIEUTRI2, string varTgHbQtblThuocDIEUTRI3, string varTgHbQtblThuocDIEUTRI4, string varTgHbQtblThuocDIEUTRI5, short? varTgHbHtMm, short? varTgHbHtGsc, string varTgHbHtKgdau, string varTgHbHtKgcuoi, short? varTgHbHtRct, short? varTgHbHtVtgt, short? varTgHbHtMl, short? varTgHbHtNnb, short? varTgHbHtRlth, string varTgHbHtTcp, string varTgHbHtSldn, string varTgHbHtKhac, short? varTgHbTsbHpq, short? varTgHbTsbBldd, short? varTgHbTsbKn, string varTgHbTsbKhac, short? varTgHbTsbBasedow, short? varTgHbTsbBc, string varTgHbTsbKHAC1, short? varTgKbKbDna, short? varTgKbKbCmmv, short? varTgKbKbTr, string varTgKbKbNt, short? varTgKbKbNtDeu, string varTgKbKbTt, short? varTgKbKbLa, short? varTgKbKbLb, short? varTgKbKbLl, short? varTgKbKbLll, short? varTgKbKbMdm, short? varTgKbKbMdc, short? varTgKbKbBlt, short? varTgKbKbBntp, short? varTgKbKbBntt, short? varTgKbKbBN2T, short? varTgKbKbTtttp, short? varTgKbKbTtttt, short? varTgKbKbTtltp, short? varTgKbKbTtltt, string varTgKbKbMp, string varTgKbKbMt, string varTgKbKbB, string varTgKbKbTk, string varTgKbKbHh, string varTgKbKbTtkqcks, string varTgKbKbCdbd, string varTgKbKbDxl, string varTgKbKbCdrv, DateTime? varTgKbKbTungay, DateTime? varTgKbKbDenngay, string varTgKbKbMach, string varTgKbKbNhietdo, string varTgKbKbHuyetap, string varTgKbKbNhiptho, string varTgKbKbCannang, string varTgKbKbChieucao, string varTgKbKbBmi, short? varInPhieuLog, DateTime? varNgayIn, string varNguoiIn, short? varLoaiBenhAn, short? varBaLog, DateTime? varNgaySua, string varNguoiSua, string varBatLdvv, string varBatBhQtbl, string varBatHbBt, string varBatHbGd, string varBatKbTt, string varBatKbCbp, string varBatKbKqcls, string varBatKbCdbd, string varBatKbDxl, string varBatKbCdrv, string varNguoiTao, DateTime? varNgayTao, DateTime? varNgayKham, string varLastActionName)
		{
			KcbBenhAn kcbBenhAn = new KcbBenhAn();
			kcbBenhAn.SoBenhAn = varSoBenhAn;
			kcbBenhAn.LoaiBa = varLoaiBa;
			kcbBenhAn.IdBnhan = varIdBnhan;
			kcbBenhAn.MaLuotkham = varMaLuotkham;
			kcbBenhAn.NgaySinh = varNgaySinh;
			kcbBenhAn.ThangSinh = varThangSinh;
			kcbBenhAn.DanToc = varDanToc;
			kcbBenhAn.NoiLamviec = varNoiLamviec;
			kcbBenhAn.ThongtinLhe = varThongtinLhe;
			kcbBenhAn.DthoaiLhe = varDthoaiLhe;
			kcbBenhAn.CdoanGioithieu = varCdoanGioithieu;
			kcbBenhAn.YTe = varYTe;
			kcbBenhAn.LdoVaovienMm = varLdoVaovienMm;
			kcbBenhAn.LdoVaovienGsc = varLdoVaovienGsc;
			kcbBenhAn.LdoVaovienKndn = varLdoVaovienKndn;
			kcbBenhAn.LdoVaovienGtl = varLdoVaovienGtl;
			kcbBenhAn.LdoVaovienKhac = varLdoVaovienKhac;
			kcbBenhAn.HbNam = varHbNam;
			kcbBenhAn.HbNoiCdoan = varHbNoiCdoan;
			kcbBenhAn.HbDieuTri = varHbDieuTri;
			kcbBenhAn.HbTiemInsulin = varHbTiemInsulin;
			kcbBenhAn.HbInsulin1 = varHbInsulin1;
			kcbBenhAn.HbInsulin2 = varHbInsulin2;
			kcbBenhAn.HbThuochaDuonghuyet = varHbThuochaDuonghuyet;
			kcbBenhAn.HbHa = varHbHa;
			kcbBenhAn.HbRllp = varHbRllp;
			kcbBenhAn.HbThuocChongdong = varHbThuocChongdong;
			kcbBenhAn.HtaiMm = varHtaiMm;
			kcbBenhAn.HtaiGaysc = varHtaiGaysc;
			kcbBenhAn.HtaiKgDau = varHtaiKgDau;
			kcbBenhAn.HtaiKgSau = varHtaiKgSau;
			kcbBenhAn.HtaiKhatnhieu = varHtaiKhatnhieu;
			kcbBenhAn.HtaiUong = varHtaiUong;
			kcbBenhAn.HtaiDainhieu = varHtaiDainhieu;
			kcbBenhAn.HtaiDai = varHtaiDai;
			kcbBenhAn.HtaiGiamtl = varHtaiGiamtl;
			kcbBenhAn.HtaiKhac = varHtaiKhac;
			kcbBenhAn.TsbBtChuaphathien = varTsbBtChuaphathien;
			kcbBenhAn.TsbBtNhoimaucotim = varTsbBtNhoimaucotim;
			kcbBenhAn.TsbBtNamNmct = varTsbBtNamNmct;
			kcbBenhAn.TsbBtTbmn = varTsbBtTbmn;
			kcbBenhAn.TsbBtNamTbmn = varTsbBtNamTbmn;
			kcbBenhAn.TsbHaNam = varTsbHaNam;
			kcbBenhAn.TsbHaMax = varTsbHaMax;
			kcbBenhAn.TsbBtCON4000 = varTsbBtCON4000;
			kcbBenhAn.TsbBtKhac = varTsbBtKhac;
			kcbBenhAn.TsgdDtd = varTsgdDtd;
			kcbBenhAn.TsgdTanghuyetap = varTsgdTanghuyetap;
			kcbBenhAn.TsgdNhoimaucotim = varTsgdNhoimaucotim;
			kcbBenhAn.TsgdKhac = varTsgdKhac;
			kcbBenhAn.KcbMatnuoc = varKcbMatnuoc;
			kcbBenhAn.KcbXuathuyet = varKcbXuathuyet;
			kcbBenhAn.KcbPhu = varKcbPhu;
			kcbBenhAn.KcbToanthanKhac = varKcbToanthanKhac;
			kcbBenhAn.KcbNhiptim = varKcbNhiptim;
			kcbBenhAn.KcbTthaiNhiptim = varKcbTthaiNhiptim;
			kcbBenhAn.KcbTiengtim = varKcbTiengtim;
			kcbBenhAn.KcbHohap = varKcbHohap;
			kcbBenhAn.KcbBung = varKcbBung;
			kcbBenhAn.KcbChanphai = varKcbChanphai;
			kcbBenhAn.KcbChanphaiKhac = varKcbChanphaiKhac;
			kcbBenhAn.KcbChantrai = varKcbChantrai;
			kcbBenhAn.KcbChantraiKhac = varKcbChantraiKhac;
			kcbBenhAn.KcbMatphai = varKcbMatphai;
			kcbBenhAn.KcbMattrai = varKcbMattrai;
			kcbBenhAn.KcbRanghammat = varKcbRanghammat;
			kcbBenhAn.KcbTkinhKhac = varKcbTkinhKhac;
			kcbBenhAn.KcbMach = varKcbMach;
			kcbBenhAn.KcbNhietdo = varKcbNhietdo;
			kcbBenhAn.KcbHuyetap1 = varKcbHuyetap1;
			kcbBenhAn.KcbHuyetap2 = varKcbHuyetap2;
			kcbBenhAn.KcbNhiptho = varKcbNhiptho;
			kcbBenhAn.KcbCannang = varKcbCannang;
			kcbBenhAn.KcbChieucao = varKcbChieucao;
			kcbBenhAn.KcbBmi = varKcbBmi;
			kcbBenhAn.KcbTomtatClsChinh = varKcbTomtatClsChinh;
			kcbBenhAn.KcbCdoanBdau = varKcbCdoanBdau;
			kcbBenhAn.KcbDaXly = varKcbDaXly;
			kcbBenhAn.KcbCdoanRavien = varKcbCdoanRavien;
			kcbBenhAn.KcbDtriTungay = varKcbDtriTungay;
			kcbBenhAn.KcbDtriDenngay = varKcbDtriDenngay;
			kcbBenhAn.TkbaQtrinhBenhlyDbienCls = varTkbaQtrinhBenhlyDbienCls;
			kcbBenhAn.TkbaPphapDtri = varTkbaPphapDtri;
			kcbBenhAn.TrangThai = varTrangThai;
			kcbBenhAn.NamSinh = varNamSinh;
			kcbBenhAn.DiaChi = varDiaChi;
			kcbBenhAn.DoiTuong = varDoiTuong;
			kcbBenhAn.SoBhyt = varSoBhyt;
			kcbBenhAn.IcdBenhChnh = varIcdBenhChnh;
			kcbBenhAn.TenBenhChinh = varTenBenhChinh;
			kcbBenhAn.IcdBenhPhu = varIcdBenhPhu;
			kcbBenhAn.TenBenhPhu = varTenBenhPhu;
			kcbBenhAn.TkbaTomtatKqCls = varTkbaTomtatKqCls;
			kcbBenhAn.TkbaTtRavien = varTkbaTtRavien;
			kcbBenhAn.TkbaHuongTtTieptheo = varTkbaHuongTtTieptheo;
			kcbBenhAn.TgLlvvMm = varTgLlvvMm;
			kcbBenhAn.TgLdvvGsc = varTgLdvvGsc;
			kcbBenhAn.TgLdvvRct = varTgLdvvRct;
			kcbBenhAn.TgLdvvCt = varTgLdvvCt;
			kcbBenhAn.TgLdvvMl = varTgLdvvMl;
			kcbBenhAn.TgLdvvKhac = varTgLdvvKhac;
			kcbBenhAn.TgLdvvKHAC1 = varTgLdvvKHAC1;
			kcbBenhAn.TgHbQtblChandoan = varTgHbQtblChandoan;
			kcbBenhAn.TgHbQtblNam = varTgHbQtblNam;
			kcbBenhAn.TgHbQtblNoiChanDoan = varTgHbQtblNoiChanDoan;
			kcbBenhAn.TgHbQtblDieutriDeu = varTgHbQtblDieutriDeu;
			kcbBenhAn.TgHbQtblThuocDIEUTRI1 = varTgHbQtblThuocDIEUTRI1;
			kcbBenhAn.TgHbQtblThuocDIEUTRI2 = varTgHbQtblThuocDIEUTRI2;
			kcbBenhAn.TgHbQtblThuocDIEUTRI3 = varTgHbQtblThuocDIEUTRI3;
			kcbBenhAn.TgHbQtblThuocDIEUTRI4 = varTgHbQtblThuocDIEUTRI4;
			kcbBenhAn.TgHbQtblThuocDIEUTRI5 = varTgHbQtblThuocDIEUTRI5;
			kcbBenhAn.TgHbHtMm = varTgHbHtMm;
			kcbBenhAn.TgHbHtGsc = varTgHbHtGsc;
			kcbBenhAn.TgHbHtKgdau = varTgHbHtKgdau;
			kcbBenhAn.TgHbHtKgcuoi = varTgHbHtKgcuoi;
			kcbBenhAn.TgHbHtRct = varTgHbHtRct;
			kcbBenhAn.TgHbHtVtgt = varTgHbHtVtgt;
			kcbBenhAn.TgHbHtMl = varTgHbHtMl;
			kcbBenhAn.TgHbHtNnb = varTgHbHtNnb;
			kcbBenhAn.TgHbHtRlth = varTgHbHtRlth;
			kcbBenhAn.TgHbHtTcp = varTgHbHtTcp;
			kcbBenhAn.TgHbHtSldn = varTgHbHtSldn;
			kcbBenhAn.TgHbHtKhac = varTgHbHtKhac;
			kcbBenhAn.TgHbTsbHpq = varTgHbTsbHpq;
			kcbBenhAn.TgHbTsbBldd = varTgHbTsbBldd;
			kcbBenhAn.TgHbTsbKn = varTgHbTsbKn;
			kcbBenhAn.TgHbTsbKhac = varTgHbTsbKhac;
			kcbBenhAn.TgHbTsbBasedow = varTgHbTsbBasedow;
			kcbBenhAn.TgHbTsbBc = varTgHbTsbBc;
			kcbBenhAn.TgHbTsbKHAC1 = varTgHbTsbKHAC1;
			kcbBenhAn.TgKbKbDna = varTgKbKbDna;
			kcbBenhAn.TgKbKbCmmv = varTgKbKbCmmv;
			kcbBenhAn.TgKbKbTr = varTgKbKbTr;
			kcbBenhAn.TgKbKbNt = varTgKbKbNt;
			kcbBenhAn.TgKbKbNtDeu = varTgKbKbNtDeu;
			kcbBenhAn.TgKbKbTt = varTgKbKbTt;
			kcbBenhAn.TgKbKbLa = varTgKbKbLa;
			kcbBenhAn.TgKbKbLb = varTgKbKbLb;
			kcbBenhAn.TgKbKbLl = varTgKbKbLl;
			kcbBenhAn.TgKbKbLll = varTgKbKbLll;
			kcbBenhAn.TgKbKbMdm = varTgKbKbMdm;
			kcbBenhAn.TgKbKbMdc = varTgKbKbMdc;
			kcbBenhAn.TgKbKbBlt = varTgKbKbBlt;
			kcbBenhAn.TgKbKbBntp = varTgKbKbBntp;
			kcbBenhAn.TgKbKbBntt = varTgKbKbBntt;
			kcbBenhAn.TgKbKbBN2T = varTgKbKbBN2T;
			kcbBenhAn.TgKbKbTtttp = varTgKbKbTtttp;
			kcbBenhAn.TgKbKbTtttt = varTgKbKbTtttt;
			kcbBenhAn.TgKbKbTtltp = varTgKbKbTtltp;
			kcbBenhAn.TgKbKbTtltt = varTgKbKbTtltt;
			kcbBenhAn.TgKbKbMp = varTgKbKbMp;
			kcbBenhAn.TgKbKbMt = varTgKbKbMt;
			kcbBenhAn.TgKbKbB = varTgKbKbB;
			kcbBenhAn.TgKbKbTk = varTgKbKbTk;
			kcbBenhAn.TgKbKbHh = varTgKbKbHh;
			kcbBenhAn.TgKbKbTtkqcks = varTgKbKbTtkqcks;
			kcbBenhAn.TgKbKbCdbd = varTgKbKbCdbd;
			kcbBenhAn.TgKbKbDxl = varTgKbKbDxl;
			kcbBenhAn.TgKbKbCdrv = varTgKbKbCdrv;
			kcbBenhAn.TgKbKbTungay = varTgKbKbTungay;
			kcbBenhAn.TgKbKbDenngay = varTgKbKbDenngay;
			kcbBenhAn.TgKbKbMach = varTgKbKbMach;
			kcbBenhAn.TgKbKbNhietdo = varTgKbKbNhietdo;
			kcbBenhAn.TgKbKbHuyetap = varTgKbKbHuyetap;
			kcbBenhAn.TgKbKbNhiptho = varTgKbKbNhiptho;
			kcbBenhAn.TgKbKbCannang = varTgKbKbCannang;
			kcbBenhAn.TgKbKbChieucao = varTgKbKbChieucao;
			kcbBenhAn.TgKbKbBmi = varTgKbKbBmi;
			kcbBenhAn.InPhieuLog = varInPhieuLog;
			kcbBenhAn.NgayIn = varNgayIn;
			kcbBenhAn.NguoiIn = varNguoiIn;
			kcbBenhAn.LoaiBenhAn = varLoaiBenhAn;
			kcbBenhAn.BaLog = varBaLog;
			kcbBenhAn.NgaySua = varNgaySua;
			kcbBenhAn.NguoiSua = varNguoiSua;
			kcbBenhAn.BatLdvv = varBatLdvv;
			kcbBenhAn.BatBhQtbl = varBatBhQtbl;
			kcbBenhAn.BatHbBt = varBatHbBt;
			kcbBenhAn.BatHbGd = varBatHbGd;
			kcbBenhAn.BatKbTt = varBatKbTt;
			kcbBenhAn.BatKbCbp = varBatKbCbp;
			kcbBenhAn.BatKbKqcls = varBatKbKqcls;
			kcbBenhAn.BatKbCdbd = varBatKbCdbd;
			kcbBenhAn.BatKbDxl = varBatKbDxl;
			kcbBenhAn.BatKbCdrv = varBatKbCdrv;
			kcbBenhAn.NguoiTao = varNguoiTao;
			kcbBenhAn.NgayTao = varNgayTao;
			kcbBenhAn.NgayKham = varNgayKham;
			kcbBenhAn.LastActionName = varLastActionName;
			if (HttpContext.Current != null)
			{
				kcbBenhAn.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBenhAn.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x000333B4 File Offset: 0x000315B4
		public static void Update(long varId, string varSoBenhAn, string varLoaiBa, long varIdBnhan, string varMaLuotkham, string varNgaySinh, string varThangSinh, string varDanToc, string varNoiLamviec, string varThongtinLhe, string varDthoaiLhe, string varCdoanGioithieu, short? varYTe, short? varLdoVaovienMm, short? varLdoVaovienGsc, short? varLdoVaovienKndn, short? varLdoVaovienGtl, short? varLdoVaovienKhac, string varHbNam, string varHbNoiCdoan, short? varHbDieuTri, short? varHbTiemInsulin, string varHbInsulin1, string varHbInsulin2, string varHbThuochaDuonghuyet, string varHbHa, string varHbRllp, string varHbThuocChongdong, short? varHtaiMm, short? varHtaiGaysc, string varHtaiKgDau, string varHtaiKgSau, short? varHtaiKhatnhieu, string varHtaiUong, short? varHtaiDainhieu, string varHtaiDai, short? varHtaiGiamtl, string varHtaiKhac, short? varTsbBtChuaphathien, short? varTsbBtNhoimaucotim, string varTsbBtNamNmct, short? varTsbBtTbmn, string varTsbBtNamTbmn, string varTsbHaNam, string varTsbHaMax, short? varTsbBtCON4000, string varTsbBtKhac, short? varTsgdDtd, short? varTsgdTanghuyetap, short? varTsgdNhoimaucotim, string varTsgdKhac, short? varKcbMatnuoc, short? varKcbXuathuyet, short? varKcbPhu, string varKcbToanthanKhac, string varKcbNhiptim, short? varKcbTthaiNhiptim, string varKcbTiengtim, string varKcbHohap, string varKcbBung, short? varKcbChanphai, string varKcbChanphaiKhac, short? varKcbChantrai, string varKcbChantraiKhac, string varKcbMatphai, string varKcbMattrai, string varKcbRanghammat, string varKcbTkinhKhac, string varKcbMach, string varKcbNhietdo, string varKcbHuyetap1, string varKcbHuyetap2, string varKcbNhiptho, string varKcbCannang, string varKcbChieucao, string varKcbBmi, string varKcbTomtatClsChinh, string varKcbCdoanBdau, string varKcbDaXly, string varKcbCdoanRavien, DateTime? varKcbDtriTungay, DateTime? varKcbDtriDenngay, string varTkbaQtrinhBenhlyDbienCls, string varTkbaPphapDtri, short? varTrangThai, short? varNamSinh, string varDiaChi, string varDoiTuong, string varSoBhyt, string varIcdBenhChnh, string varTenBenhChinh, string varIcdBenhPhu, string varTenBenhPhu, string varTkbaTomtatKqCls, string varTkbaTtRavien, string varTkbaHuongTtTieptheo, short? varTgLlvvMm, short? varTgLdvvGsc, short? varTgLdvvRct, short? varTgLdvvCt, short? varTgLdvvMl, short? varTgLdvvKhac, string varTgLdvvKHAC1, string varTgHbQtblChandoan, string varTgHbQtblNam, string varTgHbQtblNoiChanDoan, short? varTgHbQtblDieutriDeu, string varTgHbQtblThuocDIEUTRI1, string varTgHbQtblThuocDIEUTRI2, string varTgHbQtblThuocDIEUTRI3, string varTgHbQtblThuocDIEUTRI4, string varTgHbQtblThuocDIEUTRI5, short? varTgHbHtMm, short? varTgHbHtGsc, string varTgHbHtKgdau, string varTgHbHtKgcuoi, short? varTgHbHtRct, short? varTgHbHtVtgt, short? varTgHbHtMl, short? varTgHbHtNnb, short? varTgHbHtRlth, string varTgHbHtTcp, string varTgHbHtSldn, string varTgHbHtKhac, short? varTgHbTsbHpq, short? varTgHbTsbBldd, short? varTgHbTsbKn, string varTgHbTsbKhac, short? varTgHbTsbBasedow, short? varTgHbTsbBc, string varTgHbTsbKHAC1, short? varTgKbKbDna, short? varTgKbKbCmmv, short? varTgKbKbTr, string varTgKbKbNt, short? varTgKbKbNtDeu, string varTgKbKbTt, short? varTgKbKbLa, short? varTgKbKbLb, short? varTgKbKbLl, short? varTgKbKbLll, short? varTgKbKbMdm, short? varTgKbKbMdc, short? varTgKbKbBlt, short? varTgKbKbBntp, short? varTgKbKbBntt, short? varTgKbKbBN2T, short? varTgKbKbTtttp, short? varTgKbKbTtttt, short? varTgKbKbTtltp, short? varTgKbKbTtltt, string varTgKbKbMp, string varTgKbKbMt, string varTgKbKbB, string varTgKbKbTk, string varTgKbKbHh, string varTgKbKbTtkqcks, string varTgKbKbCdbd, string varTgKbKbDxl, string varTgKbKbCdrv, DateTime? varTgKbKbTungay, DateTime? varTgKbKbDenngay, string varTgKbKbMach, string varTgKbKbNhietdo, string varTgKbKbHuyetap, string varTgKbKbNhiptho, string varTgKbKbCannang, string varTgKbKbChieucao, string varTgKbKbBmi, short? varInPhieuLog, DateTime? varNgayIn, string varNguoiIn, short? varLoaiBenhAn, short? varBaLog, DateTime? varNgaySua, string varNguoiSua, string varBatLdvv, string varBatBhQtbl, string varBatHbBt, string varBatHbGd, string varBatKbTt, string varBatKbCbp, string varBatKbKqcls, string varBatKbCdbd, string varBatKbDxl, string varBatKbCdrv, string varNguoiTao, DateTime? varNgayTao, DateTime? varNgayKham, string varLastActionName)
		{
			KcbBenhAn kcbBenhAn = new KcbBenhAn();
			kcbBenhAn.Id = varId;
			kcbBenhAn.SoBenhAn = varSoBenhAn;
			kcbBenhAn.LoaiBa = varLoaiBa;
			kcbBenhAn.IdBnhan = varIdBnhan;
			kcbBenhAn.MaLuotkham = varMaLuotkham;
			kcbBenhAn.NgaySinh = varNgaySinh;
			kcbBenhAn.ThangSinh = varThangSinh;
			kcbBenhAn.DanToc = varDanToc;
			kcbBenhAn.NoiLamviec = varNoiLamviec;
			kcbBenhAn.ThongtinLhe = varThongtinLhe;
			kcbBenhAn.DthoaiLhe = varDthoaiLhe;
			kcbBenhAn.CdoanGioithieu = varCdoanGioithieu;
			kcbBenhAn.YTe = varYTe;
			kcbBenhAn.LdoVaovienMm = varLdoVaovienMm;
			kcbBenhAn.LdoVaovienGsc = varLdoVaovienGsc;
			kcbBenhAn.LdoVaovienKndn = varLdoVaovienKndn;
			kcbBenhAn.LdoVaovienGtl = varLdoVaovienGtl;
			kcbBenhAn.LdoVaovienKhac = varLdoVaovienKhac;
			kcbBenhAn.HbNam = varHbNam;
			kcbBenhAn.HbNoiCdoan = varHbNoiCdoan;
			kcbBenhAn.HbDieuTri = varHbDieuTri;
			kcbBenhAn.HbTiemInsulin = varHbTiemInsulin;
			kcbBenhAn.HbInsulin1 = varHbInsulin1;
			kcbBenhAn.HbInsulin2 = varHbInsulin2;
			kcbBenhAn.HbThuochaDuonghuyet = varHbThuochaDuonghuyet;
			kcbBenhAn.HbHa = varHbHa;
			kcbBenhAn.HbRllp = varHbRllp;
			kcbBenhAn.HbThuocChongdong = varHbThuocChongdong;
			kcbBenhAn.HtaiMm = varHtaiMm;
			kcbBenhAn.HtaiGaysc = varHtaiGaysc;
			kcbBenhAn.HtaiKgDau = varHtaiKgDau;
			kcbBenhAn.HtaiKgSau = varHtaiKgSau;
			kcbBenhAn.HtaiKhatnhieu = varHtaiKhatnhieu;
			kcbBenhAn.HtaiUong = varHtaiUong;
			kcbBenhAn.HtaiDainhieu = varHtaiDainhieu;
			kcbBenhAn.HtaiDai = varHtaiDai;
			kcbBenhAn.HtaiGiamtl = varHtaiGiamtl;
			kcbBenhAn.HtaiKhac = varHtaiKhac;
			kcbBenhAn.TsbBtChuaphathien = varTsbBtChuaphathien;
			kcbBenhAn.TsbBtNhoimaucotim = varTsbBtNhoimaucotim;
			kcbBenhAn.TsbBtNamNmct = varTsbBtNamNmct;
			kcbBenhAn.TsbBtTbmn = varTsbBtTbmn;
			kcbBenhAn.TsbBtNamTbmn = varTsbBtNamTbmn;
			kcbBenhAn.TsbHaNam = varTsbHaNam;
			kcbBenhAn.TsbHaMax = varTsbHaMax;
			kcbBenhAn.TsbBtCON4000 = varTsbBtCON4000;
			kcbBenhAn.TsbBtKhac = varTsbBtKhac;
			kcbBenhAn.TsgdDtd = varTsgdDtd;
			kcbBenhAn.TsgdTanghuyetap = varTsgdTanghuyetap;
			kcbBenhAn.TsgdNhoimaucotim = varTsgdNhoimaucotim;
			kcbBenhAn.TsgdKhac = varTsgdKhac;
			kcbBenhAn.KcbMatnuoc = varKcbMatnuoc;
			kcbBenhAn.KcbXuathuyet = varKcbXuathuyet;
			kcbBenhAn.KcbPhu = varKcbPhu;
			kcbBenhAn.KcbToanthanKhac = varKcbToanthanKhac;
			kcbBenhAn.KcbNhiptim = varKcbNhiptim;
			kcbBenhAn.KcbTthaiNhiptim = varKcbTthaiNhiptim;
			kcbBenhAn.KcbTiengtim = varKcbTiengtim;
			kcbBenhAn.KcbHohap = varKcbHohap;
			kcbBenhAn.KcbBung = varKcbBung;
			kcbBenhAn.KcbChanphai = varKcbChanphai;
			kcbBenhAn.KcbChanphaiKhac = varKcbChanphaiKhac;
			kcbBenhAn.KcbChantrai = varKcbChantrai;
			kcbBenhAn.KcbChantraiKhac = varKcbChantraiKhac;
			kcbBenhAn.KcbMatphai = varKcbMatphai;
			kcbBenhAn.KcbMattrai = varKcbMattrai;
			kcbBenhAn.KcbRanghammat = varKcbRanghammat;
			kcbBenhAn.KcbTkinhKhac = varKcbTkinhKhac;
			kcbBenhAn.KcbMach = varKcbMach;
			kcbBenhAn.KcbNhietdo = varKcbNhietdo;
			kcbBenhAn.KcbHuyetap1 = varKcbHuyetap1;
			kcbBenhAn.KcbHuyetap2 = varKcbHuyetap2;
			kcbBenhAn.KcbNhiptho = varKcbNhiptho;
			kcbBenhAn.KcbCannang = varKcbCannang;
			kcbBenhAn.KcbChieucao = varKcbChieucao;
			kcbBenhAn.KcbBmi = varKcbBmi;
			kcbBenhAn.KcbTomtatClsChinh = varKcbTomtatClsChinh;
			kcbBenhAn.KcbCdoanBdau = varKcbCdoanBdau;
			kcbBenhAn.KcbDaXly = varKcbDaXly;
			kcbBenhAn.KcbCdoanRavien = varKcbCdoanRavien;
			kcbBenhAn.KcbDtriTungay = varKcbDtriTungay;
			kcbBenhAn.KcbDtriDenngay = varKcbDtriDenngay;
			kcbBenhAn.TkbaQtrinhBenhlyDbienCls = varTkbaQtrinhBenhlyDbienCls;
			kcbBenhAn.TkbaPphapDtri = varTkbaPphapDtri;
			kcbBenhAn.TrangThai = varTrangThai;
			kcbBenhAn.NamSinh = varNamSinh;
			kcbBenhAn.DiaChi = varDiaChi;
			kcbBenhAn.DoiTuong = varDoiTuong;
			kcbBenhAn.SoBhyt = varSoBhyt;
			kcbBenhAn.IcdBenhChnh = varIcdBenhChnh;
			kcbBenhAn.TenBenhChinh = varTenBenhChinh;
			kcbBenhAn.IcdBenhPhu = varIcdBenhPhu;
			kcbBenhAn.TenBenhPhu = varTenBenhPhu;
			kcbBenhAn.TkbaTomtatKqCls = varTkbaTomtatKqCls;
			kcbBenhAn.TkbaTtRavien = varTkbaTtRavien;
			kcbBenhAn.TkbaHuongTtTieptheo = varTkbaHuongTtTieptheo;
			kcbBenhAn.TgLlvvMm = varTgLlvvMm;
			kcbBenhAn.TgLdvvGsc = varTgLdvvGsc;
			kcbBenhAn.TgLdvvRct = varTgLdvvRct;
			kcbBenhAn.TgLdvvCt = varTgLdvvCt;
			kcbBenhAn.TgLdvvMl = varTgLdvvMl;
			kcbBenhAn.TgLdvvKhac = varTgLdvvKhac;
			kcbBenhAn.TgLdvvKHAC1 = varTgLdvvKHAC1;
			kcbBenhAn.TgHbQtblChandoan = varTgHbQtblChandoan;
			kcbBenhAn.TgHbQtblNam = varTgHbQtblNam;
			kcbBenhAn.TgHbQtblNoiChanDoan = varTgHbQtblNoiChanDoan;
			kcbBenhAn.TgHbQtblDieutriDeu = varTgHbQtblDieutriDeu;
			kcbBenhAn.TgHbQtblThuocDIEUTRI1 = varTgHbQtblThuocDIEUTRI1;
			kcbBenhAn.TgHbQtblThuocDIEUTRI2 = varTgHbQtblThuocDIEUTRI2;
			kcbBenhAn.TgHbQtblThuocDIEUTRI3 = varTgHbQtblThuocDIEUTRI3;
			kcbBenhAn.TgHbQtblThuocDIEUTRI4 = varTgHbQtblThuocDIEUTRI4;
			kcbBenhAn.TgHbQtblThuocDIEUTRI5 = varTgHbQtblThuocDIEUTRI5;
			kcbBenhAn.TgHbHtMm = varTgHbHtMm;
			kcbBenhAn.TgHbHtGsc = varTgHbHtGsc;
			kcbBenhAn.TgHbHtKgdau = varTgHbHtKgdau;
			kcbBenhAn.TgHbHtKgcuoi = varTgHbHtKgcuoi;
			kcbBenhAn.TgHbHtRct = varTgHbHtRct;
			kcbBenhAn.TgHbHtVtgt = varTgHbHtVtgt;
			kcbBenhAn.TgHbHtMl = varTgHbHtMl;
			kcbBenhAn.TgHbHtNnb = varTgHbHtNnb;
			kcbBenhAn.TgHbHtRlth = varTgHbHtRlth;
			kcbBenhAn.TgHbHtTcp = varTgHbHtTcp;
			kcbBenhAn.TgHbHtSldn = varTgHbHtSldn;
			kcbBenhAn.TgHbHtKhac = varTgHbHtKhac;
			kcbBenhAn.TgHbTsbHpq = varTgHbTsbHpq;
			kcbBenhAn.TgHbTsbBldd = varTgHbTsbBldd;
			kcbBenhAn.TgHbTsbKn = varTgHbTsbKn;
			kcbBenhAn.TgHbTsbKhac = varTgHbTsbKhac;
			kcbBenhAn.TgHbTsbBasedow = varTgHbTsbBasedow;
			kcbBenhAn.TgHbTsbBc = varTgHbTsbBc;
			kcbBenhAn.TgHbTsbKHAC1 = varTgHbTsbKHAC1;
			kcbBenhAn.TgKbKbDna = varTgKbKbDna;
			kcbBenhAn.TgKbKbCmmv = varTgKbKbCmmv;
			kcbBenhAn.TgKbKbTr = varTgKbKbTr;
			kcbBenhAn.TgKbKbNt = varTgKbKbNt;
			kcbBenhAn.TgKbKbNtDeu = varTgKbKbNtDeu;
			kcbBenhAn.TgKbKbTt = varTgKbKbTt;
			kcbBenhAn.TgKbKbLa = varTgKbKbLa;
			kcbBenhAn.TgKbKbLb = varTgKbKbLb;
			kcbBenhAn.TgKbKbLl = varTgKbKbLl;
			kcbBenhAn.TgKbKbLll = varTgKbKbLll;
			kcbBenhAn.TgKbKbMdm = varTgKbKbMdm;
			kcbBenhAn.TgKbKbMdc = varTgKbKbMdc;
			kcbBenhAn.TgKbKbBlt = varTgKbKbBlt;
			kcbBenhAn.TgKbKbBntp = varTgKbKbBntp;
			kcbBenhAn.TgKbKbBntt = varTgKbKbBntt;
			kcbBenhAn.TgKbKbBN2T = varTgKbKbBN2T;
			kcbBenhAn.TgKbKbTtttp = varTgKbKbTtttp;
			kcbBenhAn.TgKbKbTtttt = varTgKbKbTtttt;
			kcbBenhAn.TgKbKbTtltp = varTgKbKbTtltp;
			kcbBenhAn.TgKbKbTtltt = varTgKbKbTtltt;
			kcbBenhAn.TgKbKbMp = varTgKbKbMp;
			kcbBenhAn.TgKbKbMt = varTgKbKbMt;
			kcbBenhAn.TgKbKbB = varTgKbKbB;
			kcbBenhAn.TgKbKbTk = varTgKbKbTk;
			kcbBenhAn.TgKbKbHh = varTgKbKbHh;
			kcbBenhAn.TgKbKbTtkqcks = varTgKbKbTtkqcks;
			kcbBenhAn.TgKbKbCdbd = varTgKbKbCdbd;
			kcbBenhAn.TgKbKbDxl = varTgKbKbDxl;
			kcbBenhAn.TgKbKbCdrv = varTgKbKbCdrv;
			kcbBenhAn.TgKbKbTungay = varTgKbKbTungay;
			kcbBenhAn.TgKbKbDenngay = varTgKbKbDenngay;
			kcbBenhAn.TgKbKbMach = varTgKbKbMach;
			kcbBenhAn.TgKbKbNhietdo = varTgKbKbNhietdo;
			kcbBenhAn.TgKbKbHuyetap = varTgKbKbHuyetap;
			kcbBenhAn.TgKbKbNhiptho = varTgKbKbNhiptho;
			kcbBenhAn.TgKbKbCannang = varTgKbKbCannang;
			kcbBenhAn.TgKbKbChieucao = varTgKbKbChieucao;
			kcbBenhAn.TgKbKbBmi = varTgKbKbBmi;
			kcbBenhAn.InPhieuLog = varInPhieuLog;
			kcbBenhAn.NgayIn = varNgayIn;
			kcbBenhAn.NguoiIn = varNguoiIn;
			kcbBenhAn.LoaiBenhAn = varLoaiBenhAn;
			kcbBenhAn.BaLog = varBaLog;
			kcbBenhAn.NgaySua = varNgaySua;
			kcbBenhAn.NguoiSua = varNguoiSua;
			kcbBenhAn.BatLdvv = varBatLdvv;
			kcbBenhAn.BatBhQtbl = varBatBhQtbl;
			kcbBenhAn.BatHbBt = varBatHbBt;
			kcbBenhAn.BatHbGd = varBatHbGd;
			kcbBenhAn.BatKbTt = varBatKbTt;
			kcbBenhAn.BatKbCbp = varBatKbCbp;
			kcbBenhAn.BatKbKqcls = varBatKbKqcls;
			kcbBenhAn.BatKbCdbd = varBatKbCdbd;
			kcbBenhAn.BatKbDxl = varBatKbDxl;
			kcbBenhAn.BatKbCdrv = varBatKbCdrv;
			kcbBenhAn.NguoiTao = varNguoiTao;
			kcbBenhAn.NgayTao = varNgayTao;
			kcbBenhAn.NgayKham = varNgayKham;
			kcbBenhAn.LastActionName = varLastActionName;
			kcbBenhAn.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbBenhAn.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBenhAn.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00033ABC File Offset: 0x00031CBC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[0];
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00033AE0 File Offset: 0x00031CE0
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[1];
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00033B04 File Offset: 0x00031D04
		public static TableSchema.TableColumn LoaiBaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[2];
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00033B28 File Offset: 0x00031D28
		public static TableSchema.TableColumn IdBnhanColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[3];
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00033B4C File Offset: 0x00031D4C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[4];
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x00033B70 File Offset: 0x00031D70
		public static TableSchema.TableColumn NgaySinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[5];
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00033B94 File Offset: 0x00031D94
		public static TableSchema.TableColumn ThangSinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[6];
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x00033BB8 File Offset: 0x00031DB8
		public static TableSchema.TableColumn DanTocColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[7];
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x00033BDC File Offset: 0x00031DDC
		public static TableSchema.TableColumn NoiLamviecColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[8];
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00033C00 File Offset: 0x00031E00
		public static TableSchema.TableColumn ThongtinLheColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[9];
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x00033C24 File Offset: 0x00031E24
		public static TableSchema.TableColumn DthoaiLheColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[10];
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00033C48 File Offset: 0x00031E48
		public static TableSchema.TableColumn CdoanGioithieuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[11];
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00033C6C File Offset: 0x00031E6C
		public static TableSchema.TableColumn YTeColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[12];
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00033C90 File Offset: 0x00031E90
		public static TableSchema.TableColumn LdoVaovienMmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[13];
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00033CB4 File Offset: 0x00031EB4
		public static TableSchema.TableColumn LdoVaovienGscColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[14];
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00033CD8 File Offset: 0x00031ED8
		public static TableSchema.TableColumn LdoVaovienKndnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[15];
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x00033CFC File Offset: 0x00031EFC
		public static TableSchema.TableColumn LdoVaovienGtlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[16];
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00033D20 File Offset: 0x00031F20
		public static TableSchema.TableColumn LdoVaovienKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[17];
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00033D44 File Offset: 0x00031F44
		public static TableSchema.TableColumn HbNamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[18];
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00033D68 File Offset: 0x00031F68
		public static TableSchema.TableColumn HbNoiCdoanColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[19];
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00033D8C File Offset: 0x00031F8C
		public static TableSchema.TableColumn HbDieuTriColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[20];
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00033DB0 File Offset: 0x00031FB0
		public static TableSchema.TableColumn HbTiemInsulinColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[21];
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x00033DD4 File Offset: 0x00031FD4
		public static TableSchema.TableColumn HbInsulin1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[22];
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00033DF8 File Offset: 0x00031FF8
		public static TableSchema.TableColumn HbInsulin2Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[23];
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00033E1C File Offset: 0x0003201C
		public static TableSchema.TableColumn HbThuochaDuonghuyetColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[24];
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00033E40 File Offset: 0x00032040
		public static TableSchema.TableColumn HbHaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[25];
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00033E64 File Offset: 0x00032064
		public static TableSchema.TableColumn HbRllpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[26];
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00033E88 File Offset: 0x00032088
		public static TableSchema.TableColumn HbThuocChongdongColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[27];
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00033EAC File Offset: 0x000320AC
		public static TableSchema.TableColumn HtaiMmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[28];
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00033ED0 File Offset: 0x000320D0
		public static TableSchema.TableColumn HtaiGayscColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[29];
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x00033EF4 File Offset: 0x000320F4
		public static TableSchema.TableColumn HtaiKgDauColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[30];
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00033F18 File Offset: 0x00032118
		public static TableSchema.TableColumn HtaiKgSauColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[31];
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x00033F3C File Offset: 0x0003213C
		public static TableSchema.TableColumn HtaiKhatnhieuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[32];
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00033F60 File Offset: 0x00032160
		public static TableSchema.TableColumn HtaiUongColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[33];
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x00033F84 File Offset: 0x00032184
		public static TableSchema.TableColumn HtaiDainhieuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[34];
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00033FA8 File Offset: 0x000321A8
		public static TableSchema.TableColumn HtaiDaiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[35];
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x00033FCC File Offset: 0x000321CC
		public static TableSchema.TableColumn HtaiGiamtlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[36];
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00033FF0 File Offset: 0x000321F0
		public static TableSchema.TableColumn HtaiKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[37];
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00034014 File Offset: 0x00032214
		public static TableSchema.TableColumn TsbBtChuaphathienColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[38];
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00034038 File Offset: 0x00032238
		public static TableSchema.TableColumn TsbBtNhoimaucotimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[39];
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x0003405C File Offset: 0x0003225C
		public static TableSchema.TableColumn TsbBtNamNmctColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[40];
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00034080 File Offset: 0x00032280
		public static TableSchema.TableColumn TsbBtTbmnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[41];
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x000340A4 File Offset: 0x000322A4
		public static TableSchema.TableColumn TsbBtNamTbmnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[42];
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x000340C8 File Offset: 0x000322C8
		public static TableSchema.TableColumn TsbHaNamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[43];
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x000340EC File Offset: 0x000322EC
		public static TableSchema.TableColumn TsbHaMaxColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[44];
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00034110 File Offset: 0x00032310
		public static TableSchema.TableColumn TsbBtCON4000Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[45];
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00034134 File Offset: 0x00032334
		public static TableSchema.TableColumn TsbBtKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[46];
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x00034158 File Offset: 0x00032358
		public static TableSchema.TableColumn TsgdDtdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[47];
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x0003417C File Offset: 0x0003237C
		public static TableSchema.TableColumn TsgdTanghuyetapColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[48];
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x000341A0 File Offset: 0x000323A0
		public static TableSchema.TableColumn TsgdNhoimaucotimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[49];
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x000341C4 File Offset: 0x000323C4
		public static TableSchema.TableColumn TsgdKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[50];
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x000341E8 File Offset: 0x000323E8
		public static TableSchema.TableColumn KcbMatnuocColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[51];
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x0003420C File Offset: 0x0003240C
		public static TableSchema.TableColumn KcbXuathuyetColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[52];
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x00034230 File Offset: 0x00032430
		public static TableSchema.TableColumn KcbPhuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[53];
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x00034254 File Offset: 0x00032454
		public static TableSchema.TableColumn KcbToanthanKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[54];
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x00034278 File Offset: 0x00032478
		public static TableSchema.TableColumn KcbNhiptimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[55];
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x0003429C File Offset: 0x0003249C
		public static TableSchema.TableColumn KcbTthaiNhiptimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[56];
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x000342C0 File Offset: 0x000324C0
		public static TableSchema.TableColumn KcbTiengtimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[57];
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x000342E4 File Offset: 0x000324E4
		public static TableSchema.TableColumn KcbHohapColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[58];
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x00034308 File Offset: 0x00032508
		public static TableSchema.TableColumn KcbBungColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[59];
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x0003432C File Offset: 0x0003252C
		public static TableSchema.TableColumn KcbChanphaiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[60];
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x00034350 File Offset: 0x00032550
		public static TableSchema.TableColumn KcbChanphaiKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[61];
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x00034374 File Offset: 0x00032574
		public static TableSchema.TableColumn KcbChantraiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[62];
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00034398 File Offset: 0x00032598
		public static TableSchema.TableColumn KcbChantraiKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[63];
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x000343BC File Offset: 0x000325BC
		public static TableSchema.TableColumn KcbMatphaiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[64];
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x000343E0 File Offset: 0x000325E0
		public static TableSchema.TableColumn KcbMattraiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[65];
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x00034404 File Offset: 0x00032604
		public static TableSchema.TableColumn KcbRanghammatColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[66];
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x00034428 File Offset: 0x00032628
		public static TableSchema.TableColumn KcbTkinhKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[67];
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x0003444C File Offset: 0x0003264C
		public static TableSchema.TableColumn KcbMachColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[68];
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00034470 File Offset: 0x00032670
		public static TableSchema.TableColumn KcbNhietdoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[69];
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x00034494 File Offset: 0x00032694
		public static TableSchema.TableColumn KcbHuyetap1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[70];
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x000344B8 File Offset: 0x000326B8
		public static TableSchema.TableColumn KcbHuyetap2Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[71];
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x000344DC File Offset: 0x000326DC
		public static TableSchema.TableColumn KcbNhipthoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[72];
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x00034500 File Offset: 0x00032700
		public static TableSchema.TableColumn KcbCannangColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[73];
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x00034524 File Offset: 0x00032724
		public static TableSchema.TableColumn KcbChieucaoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[74];
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x00034548 File Offset: 0x00032748
		public static TableSchema.TableColumn KcbBmiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[75];
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x0003456C File Offset: 0x0003276C
		public static TableSchema.TableColumn KcbTomtatClsChinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[76];
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x00034590 File Offset: 0x00032790
		public static TableSchema.TableColumn KcbCdoanBdauColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[77];
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x000345B4 File Offset: 0x000327B4
		public static TableSchema.TableColumn KcbDaXlyColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[78];
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x000345D8 File Offset: 0x000327D8
		public static TableSchema.TableColumn KcbCdoanRavienColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[79];
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x000345FC File Offset: 0x000327FC
		public static TableSchema.TableColumn KcbDtriTungayColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[80];
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00034620 File Offset: 0x00032820
		public static TableSchema.TableColumn KcbDtriDenngayColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[81];
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x00034644 File Offset: 0x00032844
		public static TableSchema.TableColumn TkbaQtrinhBenhlyDbienClsColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[82];
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x00034668 File Offset: 0x00032868
		public static TableSchema.TableColumn TkbaPphapDtriColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[83];
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x0003468C File Offset: 0x0003288C
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[84];
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x000346B0 File Offset: 0x000328B0
		public static TableSchema.TableColumn NamSinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[85];
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x000346D4 File Offset: 0x000328D4
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[86];
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x000346F8 File Offset: 0x000328F8
		public static TableSchema.TableColumn DoiTuongColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[87];
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x0003471C File Offset: 0x0003291C
		public static TableSchema.TableColumn SoBhytColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[88];
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00034740 File Offset: 0x00032940
		public static TableSchema.TableColumn IcdBenhChnhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[89];
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00034764 File Offset: 0x00032964
		public static TableSchema.TableColumn TenBenhChinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[90];
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00034788 File Offset: 0x00032988
		public static TableSchema.TableColumn IcdBenhPhuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[91];
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x000347AC File Offset: 0x000329AC
		public static TableSchema.TableColumn TenBenhPhuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[92];
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x000347D0 File Offset: 0x000329D0
		public static TableSchema.TableColumn TkbaTomtatKqClsColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[93];
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x000347F4 File Offset: 0x000329F4
		public static TableSchema.TableColumn TkbaTtRavienColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[94];
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00034818 File Offset: 0x00032A18
		public static TableSchema.TableColumn TkbaHuongTtTieptheoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[95];
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x0003483C File Offset: 0x00032A3C
		public static TableSchema.TableColumn TgLlvvMmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[96];
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00034860 File Offset: 0x00032A60
		public static TableSchema.TableColumn TgLdvvGscColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[97];
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00034884 File Offset: 0x00032A84
		public static TableSchema.TableColumn TgLdvvRctColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[98];
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x000348A8 File Offset: 0x00032AA8
		public static TableSchema.TableColumn TgLdvvCtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[99];
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x000348CC File Offset: 0x00032ACC
		public static TableSchema.TableColumn TgLdvvMlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[100];
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x000348F0 File Offset: 0x00032AF0
		public static TableSchema.TableColumn TgLdvvKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[101];
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00034914 File Offset: 0x00032B14
		public static TableSchema.TableColumn TgLdvvKHAC1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[102];
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00034938 File Offset: 0x00032B38
		public static TableSchema.TableColumn TgHbQtblChandoanColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[103];
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x0003495C File Offset: 0x00032B5C
		public static TableSchema.TableColumn TgHbQtblNamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[104];
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x00034980 File Offset: 0x00032B80
		public static TableSchema.TableColumn TgHbQtblNoiChanDoanColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[105];
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x000349A4 File Offset: 0x00032BA4
		public static TableSchema.TableColumn TgHbQtblDieutriDeuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[106];
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x000349C8 File Offset: 0x00032BC8
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[107];
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x000349EC File Offset: 0x00032BEC
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI2Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[108];
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00034A10 File Offset: 0x00032C10
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI3Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[109];
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00034A34 File Offset: 0x00032C34
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI4Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[110];
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x00034A58 File Offset: 0x00032C58
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI5Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[111];
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x00034A7C File Offset: 0x00032C7C
		public static TableSchema.TableColumn TgHbHtMmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[112];
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00034AA0 File Offset: 0x00032CA0
		public static TableSchema.TableColumn TgHbHtGscColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[113];
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x00034AC4 File Offset: 0x00032CC4
		public static TableSchema.TableColumn TgHbHtKgdauColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[114];
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00034AE8 File Offset: 0x00032CE8
		public static TableSchema.TableColumn TgHbHtKgcuoiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[115];
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x00034B0C File Offset: 0x00032D0C
		public static TableSchema.TableColumn TgHbHtRctColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[116];
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x00034B30 File Offset: 0x00032D30
		public static TableSchema.TableColumn TgHbHtVtgtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[117];
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x00034B54 File Offset: 0x00032D54
		public static TableSchema.TableColumn TgHbHtMlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[118];
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x00034B78 File Offset: 0x00032D78
		public static TableSchema.TableColumn TgHbHtNnbColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[119];
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00034B9C File Offset: 0x00032D9C
		public static TableSchema.TableColumn TgHbHtRlthColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[120];
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x00034BC0 File Offset: 0x00032DC0
		public static TableSchema.TableColumn TgHbHtTcpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[121];
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00034BE4 File Offset: 0x00032DE4
		public static TableSchema.TableColumn TgHbHtSldnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[122];
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x00034C08 File Offset: 0x00032E08
		public static TableSchema.TableColumn TgHbHtKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[123];
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00034C2C File Offset: 0x00032E2C
		public static TableSchema.TableColumn TgHbTsbHpqColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[124];
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x00034C50 File Offset: 0x00032E50
		public static TableSchema.TableColumn TgHbTsbBlddColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[125];
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00034C74 File Offset: 0x00032E74
		public static TableSchema.TableColumn TgHbTsbKnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[126];
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x00034C98 File Offset: 0x00032E98
		public static TableSchema.TableColumn TgHbTsbKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[127];
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00034CBC File Offset: 0x00032EBC
		public static TableSchema.TableColumn TgHbTsbBasedowColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[128];
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x00034CE4 File Offset: 0x00032EE4
		public static TableSchema.TableColumn TgHbTsbBcColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[129];
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00034D0C File Offset: 0x00032F0C
		public static TableSchema.TableColumn TgHbTsbKHAC1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[130];
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x00034D34 File Offset: 0x00032F34
		public static TableSchema.TableColumn TgKbKbDnaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[131];
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x00034D5C File Offset: 0x00032F5C
		public static TableSchema.TableColumn TgKbKbCmmvColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[132];
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x00034D84 File Offset: 0x00032F84
		public static TableSchema.TableColumn TgKbKbTrColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[133];
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x00034DAC File Offset: 0x00032FAC
		public static TableSchema.TableColumn TgKbKbNtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[134];
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x00034DD4 File Offset: 0x00032FD4
		public static TableSchema.TableColumn TgKbKbNtDeuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[135];
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00034DFC File Offset: 0x00032FFC
		public static TableSchema.TableColumn TgKbKbTtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[136];
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x00034E24 File Offset: 0x00033024
		public static TableSchema.TableColumn TgKbKbLaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[137];
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00034E4C File Offset: 0x0003304C
		public static TableSchema.TableColumn TgKbKbLbColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[138];
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x00034E74 File Offset: 0x00033074
		public static TableSchema.TableColumn TgKbKbLlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[139];
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00034E9C File Offset: 0x0003309C
		public static TableSchema.TableColumn TgKbKbLllColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[140];
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x00034EC4 File Offset: 0x000330C4
		public static TableSchema.TableColumn TgKbKbMdmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[141];
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00034EEC File Offset: 0x000330EC
		public static TableSchema.TableColumn TgKbKbMdcColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[142];
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00034F14 File Offset: 0x00033114
		public static TableSchema.TableColumn TgKbKbBltColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[143];
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00034F3C File Offset: 0x0003313C
		public static TableSchema.TableColumn TgKbKbBntpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[144];
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x00034F64 File Offset: 0x00033164
		public static TableSchema.TableColumn TgKbKbBnttColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[145];
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00034F8C File Offset: 0x0003318C
		public static TableSchema.TableColumn TgKbKbBN2TColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[146];
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00034FB4 File Offset: 0x000331B4
		public static TableSchema.TableColumn TgKbKbTtttpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[147];
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00034FDC File Offset: 0x000331DC
		public static TableSchema.TableColumn TgKbKbTttttColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[148];
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00035004 File Offset: 0x00033204
		public static TableSchema.TableColumn TgKbKbTtltpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[149];
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x0003502C File Offset: 0x0003322C
		public static TableSchema.TableColumn TgKbKbTtlttColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[150];
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00035054 File Offset: 0x00033254
		public static TableSchema.TableColumn TgKbKbMpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[151];
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x0003507C File Offset: 0x0003327C
		public static TableSchema.TableColumn TgKbKbMtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[152];
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x000350A4 File Offset: 0x000332A4
		public static TableSchema.TableColumn TgKbKbBColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[153];
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x000350CC File Offset: 0x000332CC
		public static TableSchema.TableColumn TgKbKbTkColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[154];
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x000350F4 File Offset: 0x000332F4
		public static TableSchema.TableColumn TgKbKbHhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[155];
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x0003511C File Offset: 0x0003331C
		public static TableSchema.TableColumn TgKbKbTtkqcksColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[156];
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x00035144 File Offset: 0x00033344
		public static TableSchema.TableColumn TgKbKbCdbdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[157];
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x0003516C File Offset: 0x0003336C
		public static TableSchema.TableColumn TgKbKbDxlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[158];
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00035194 File Offset: 0x00033394
		public static TableSchema.TableColumn TgKbKbCdrvColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[159];
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x000351BC File Offset: 0x000333BC
		public static TableSchema.TableColumn TgKbKbTungayColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[160];
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x000351E4 File Offset: 0x000333E4
		public static TableSchema.TableColumn TgKbKbDenngayColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[161];
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x0003520C File Offset: 0x0003340C
		public static TableSchema.TableColumn TgKbKbMachColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[162];
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x00035234 File Offset: 0x00033434
		public static TableSchema.TableColumn TgKbKbNhietdoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[163];
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0003525C File Offset: 0x0003345C
		public static TableSchema.TableColumn TgKbKbHuyetapColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[164];
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x00035284 File Offset: 0x00033484
		public static TableSchema.TableColumn TgKbKbNhipthoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[165];
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x000352AC File Offset: 0x000334AC
		public static TableSchema.TableColumn TgKbKbCannangColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[166];
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x000352D4 File Offset: 0x000334D4
		public static TableSchema.TableColumn TgKbKbChieucaoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[167];
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x000352FC File Offset: 0x000334FC
		public static TableSchema.TableColumn TgKbKbBmiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[168];
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00035324 File Offset: 0x00033524
		public static TableSchema.TableColumn InPhieuLogColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[169];
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x0003534C File Offset: 0x0003354C
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[170];
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x00035374 File Offset: 0x00033574
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[171];
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x0003539C File Offset: 0x0003359C
		public static TableSchema.TableColumn LoaiBenhAnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[172];
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x000353C4 File Offset: 0x000335C4
		public static TableSchema.TableColumn BaLogColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[173];
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x000353EC File Offset: 0x000335EC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[174];
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x00035414 File Offset: 0x00033614
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[175];
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x0003543C File Offset: 0x0003363C
		public static TableSchema.TableColumn BatLdvvColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[176];
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x00035464 File Offset: 0x00033664
		public static TableSchema.TableColumn BatBhQtblColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[177];
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x0003548C File Offset: 0x0003368C
		public static TableSchema.TableColumn BatHbBtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[178];
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x000354B4 File Offset: 0x000336B4
		public static TableSchema.TableColumn BatHbGdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[179];
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x000354DC File Offset: 0x000336DC
		public static TableSchema.TableColumn BatKbTtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[180];
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00035504 File Offset: 0x00033704
		public static TableSchema.TableColumn BatKbCbpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[181];
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x0003552C File Offset: 0x0003372C
		public static TableSchema.TableColumn BatKbKqclsColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[182];
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x00035554 File Offset: 0x00033754
		public static TableSchema.TableColumn BatKbCdbdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[183];
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x0003557C File Offset: 0x0003377C
		public static TableSchema.TableColumn BatKbDxlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[184];
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x000355A4 File Offset: 0x000337A4
		public static TableSchema.TableColumn BatKbCdrvColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[185];
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x000355CC File Offset: 0x000337CC
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[186];
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x000355F4 File Offset: 0x000337F4
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[187];
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0003561C File Offset: 0x0003381C
		public static TableSchema.TableColumn NgayKhamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[188];
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00035644 File Offset: 0x00033844
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[189];
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x0003566C File Offset: 0x0003386C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00035684 File Offset: 0x00033884
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x0003569C File Offset: 0x0003389C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x000356A4 File Offset: 0x000338A4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x000356AD File Offset: 0x000338AD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x000356B6 File Offset: 0x000338B6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x000356C0 File Offset: 0x000338C0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x000356D8 File Offset: 0x000338D8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x000356F0 File Offset: 0x000338F0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00035708 File Offset: 0x00033908
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00035720 File Offset: 0x00033920
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00035738 File Offset: 0x00033938
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0003574F File Offset: 0x0003394F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00035757 File Offset: 0x00033957
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0003575F File Offset: 0x0003395F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00035768 File Offset: 0x00033968
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00035780 File Offset: 0x00033980
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00035798 File Offset: 0x00033998
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x000357B0 File Offset: 0x000339B0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x000357C7 File Offset: 0x000339C7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x000357D4 File Offset: 0x000339D4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x000357EC File Offset: 0x000339EC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00035804 File Offset: 0x00033A04
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0003581C File Offset: 0x00033A1C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00035834 File Offset: 0x00033A34
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0003584C File Offset: 0x00033A4C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00035858 File Offset: 0x00033A58
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0003586F File Offset: 0x00033A6F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00035878 File Offset: 0x00033A78
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00035884 File Offset: 0x00033A84
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0003589B File Offset: 0x00033A9B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x000358A3 File Offset: 0x00033AA3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x000358AB File Offset: 0x00033AAB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000358B4 File Offset: 0x00033AB4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000358CB File Offset: 0x00033ACB
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x000358D4 File Offset: 0x00033AD4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x000358EB File Offset: 0x00033AEB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000358F4 File Offset: 0x00033AF4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0003590C File Offset: 0x00033B0C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00035924 File Offset: 0x00033B24
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000088 RID: 136
		public struct Columns
		{
			// Token: 0x0400026C RID: 620
			public static string Id = "ID";

			// Token: 0x0400026D RID: 621
			public static string SoBenhAn = "SO_BENH_AN";

			// Token: 0x0400026E RID: 622
			public static string LoaiBa = "LOAI_BA";

			// Token: 0x0400026F RID: 623
			public static string IdBnhan = "ID_BNHAN";

			// Token: 0x04000270 RID: 624
			public static string MaLuotkham = "MA_LUOTKHAM";

			// Token: 0x04000271 RID: 625
			public static string NgaySinh = "NGAY_SINH";

			// Token: 0x04000272 RID: 626
			public static string ThangSinh = "THANG_SINH";

			// Token: 0x04000273 RID: 627
			public static string DanToc = "DAN_TOC";

			// Token: 0x04000274 RID: 628
			public static string NoiLamviec = "NOI_LAMVIEC";

			// Token: 0x04000275 RID: 629
			public static string ThongtinLhe = "THONGTIN_LHE";

			// Token: 0x04000276 RID: 630
			public static string DthoaiLhe = "DTHOAI_LHE";

			// Token: 0x04000277 RID: 631
			public static string CdoanGioithieu = "CDOAN_GIOITHIEU";

			// Token: 0x04000278 RID: 632
			public static string YTe = "Y_TE";

			// Token: 0x04000279 RID: 633
			public static string LdoVaovienMm = "LDO_VAOVIEN_MM";

			// Token: 0x0400027A RID: 634
			public static string LdoVaovienGsc = "LDO_VAOVIEN_GSC";

			// Token: 0x0400027B RID: 635
			public static string LdoVaovienKndn = "LDO_VAOVIEN_KNDN";

			// Token: 0x0400027C RID: 636
			public static string LdoVaovienGtl = "LDO_VAOVIEN_GTL";

			// Token: 0x0400027D RID: 637
			public static string LdoVaovienKhac = "LDO_VAOVIEN_KHAC";

			// Token: 0x0400027E RID: 638
			public static string HbNam = "HB_NAM";

			// Token: 0x0400027F RID: 639
			public static string HbNoiCdoan = "HB_NOI_CDOAN";

			// Token: 0x04000280 RID: 640
			public static string HbDieuTri = "HB_DIEU_TRI";

			// Token: 0x04000281 RID: 641
			public static string HbTiemInsulin = "HB_TIEM_INSULIN";

			// Token: 0x04000282 RID: 642
			public static string HbInsulin1 = "HB_INSULIN_1";

			// Token: 0x04000283 RID: 643
			public static string HbInsulin2 = "HB_INSULIN_2";

			// Token: 0x04000284 RID: 644
			public static string HbThuochaDuonghuyet = "HB_THUOCHA_DUONGHUYET";

			// Token: 0x04000285 RID: 645
			public static string HbHa = "HB_HA";

			// Token: 0x04000286 RID: 646
			public static string HbRllp = "HB_RLLP";

			// Token: 0x04000287 RID: 647
			public static string HbThuocChongdong = "HB_THUOC_CHONGDONG";

			// Token: 0x04000288 RID: 648
			public static string HtaiMm = "HTAI_MM";

			// Token: 0x04000289 RID: 649
			public static string HtaiGaysc = "HTAI_GAYSC";

			// Token: 0x0400028A RID: 650
			public static string HtaiKgDau = "HTAI_KG_DAU";

			// Token: 0x0400028B RID: 651
			public static string HtaiKgSau = "HTAI_KG_SAU";

			// Token: 0x0400028C RID: 652
			public static string HtaiKhatnhieu = "HTAI_KHATNHIEU";

			// Token: 0x0400028D RID: 653
			public static string HtaiUong = "HTAI_UONG";

			// Token: 0x0400028E RID: 654
			public static string HtaiDainhieu = "HTAI_DAINHIEU";

			// Token: 0x0400028F RID: 655
			public static string HtaiDai = "HTAI_DAI";

			// Token: 0x04000290 RID: 656
			public static string HtaiGiamtl = "HTAI_GIAMTL";

			// Token: 0x04000291 RID: 657
			public static string HtaiKhac = "HTAI_KHAC";

			// Token: 0x04000292 RID: 658
			public static string TsbBtChuaphathien = "TSB_BT_CHUAPHATHIEN";

			// Token: 0x04000293 RID: 659
			public static string TsbBtNhoimaucotim = "TSB_BT_NHOIMAUCOTIM";

			// Token: 0x04000294 RID: 660
			public static string TsbBtNamNmct = "TSB_BT_NAM_NMCT";

			// Token: 0x04000295 RID: 661
			public static string TsbBtTbmn = "TSB_BT_TBMN";

			// Token: 0x04000296 RID: 662
			public static string TsbBtNamTbmn = "TSB_BT_NAM_TBMN";

			// Token: 0x04000297 RID: 663
			public static string TsbHaNam = "TSB_HA_NAM";

			// Token: 0x04000298 RID: 664
			public static string TsbHaMax = "TSB_HA_MAX";

			// Token: 0x04000299 RID: 665
			public static string TsbBtCON4000 = "TSB_BT_CON4000";

			// Token: 0x0400029A RID: 666
			public static string TsbBtKhac = "TSB_BT_KHAC";

			// Token: 0x0400029B RID: 667
			public static string TsgdDtd = "TSGD_DTD";

			// Token: 0x0400029C RID: 668
			public static string TsgdTanghuyetap = "TSGD_TANGHUYETAP";

			// Token: 0x0400029D RID: 669
			public static string TsgdNhoimaucotim = "TSGD_NHOIMAUCOTIM";

			// Token: 0x0400029E RID: 670
			public static string TsgdKhac = "TSGD_KHAC";

			// Token: 0x0400029F RID: 671
			public static string KcbMatnuoc = "KCB_MATNUOC";

			// Token: 0x040002A0 RID: 672
			public static string KcbXuathuyet = "KCB_XUATHUYET";

			// Token: 0x040002A1 RID: 673
			public static string KcbPhu = "KCB_PHU";

			// Token: 0x040002A2 RID: 674
			public static string KcbToanthanKhac = "KCB_TOANTHAN_KHAC";

			// Token: 0x040002A3 RID: 675
			public static string KcbNhiptim = "KCB_NHIPTIM";

			// Token: 0x040002A4 RID: 676
			public static string KcbTthaiNhiptim = "KCB_TTHAI_NHIPTIM";

			// Token: 0x040002A5 RID: 677
			public static string KcbTiengtim = "KCB_TIENGTIM";

			// Token: 0x040002A6 RID: 678
			public static string KcbHohap = "KCB_HOHAP";

			// Token: 0x040002A7 RID: 679
			public static string KcbBung = "KCB_BUNG";

			// Token: 0x040002A8 RID: 680
			public static string KcbChanphai = "KCB_CHANPHAI";

			// Token: 0x040002A9 RID: 681
			public static string KcbChanphaiKhac = "KCB_CHANPHAI_KHAC";

			// Token: 0x040002AA RID: 682
			public static string KcbChantrai = "KCB_CHANTRAI";

			// Token: 0x040002AB RID: 683
			public static string KcbChantraiKhac = "KCB_CHANTRAI_KHAC";

			// Token: 0x040002AC RID: 684
			public static string KcbMatphai = "KCB_MATPHAI";

			// Token: 0x040002AD RID: 685
			public static string KcbMattrai = "KCB_MATTRAI";

			// Token: 0x040002AE RID: 686
			public static string KcbRanghammat = "KCB_RANGHAMMAT";

			// Token: 0x040002AF RID: 687
			public static string KcbTkinhKhac = "KCB_TKINH_KHAC";

			// Token: 0x040002B0 RID: 688
			public static string KcbMach = "KCB_MACH";

			// Token: 0x040002B1 RID: 689
			public static string KcbNhietdo = "KCB_NHIETDO";

			// Token: 0x040002B2 RID: 690
			public static string KcbHuyetap1 = "KCB_HUYETAP_1";

			// Token: 0x040002B3 RID: 691
			public static string KcbHuyetap2 = "KCB_HUYETAP_2";

			// Token: 0x040002B4 RID: 692
			public static string KcbNhiptho = "KCB_NHIPTHO";

			// Token: 0x040002B5 RID: 693
			public static string KcbCannang = "KCB_CANNANG";

			// Token: 0x040002B6 RID: 694
			public static string KcbChieucao = "KCB_CHIEUCAO";

			// Token: 0x040002B7 RID: 695
			public static string KcbBmi = "KCB_BMI";

			// Token: 0x040002B8 RID: 696
			public static string KcbTomtatClsChinh = "KCB_TOMTAT_CLS_CHINH";

			// Token: 0x040002B9 RID: 697
			public static string KcbCdoanBdau = "KCB_CDOAN_BDAU";

			// Token: 0x040002BA RID: 698
			public static string KcbDaXly = "KCB_DA_XLY";

			// Token: 0x040002BB RID: 699
			public static string KcbCdoanRavien = "KCB_CDOAN_RAVIEN";

			// Token: 0x040002BC RID: 700
			public static string KcbDtriTungay = "KCB_DTRI_TUNGAY";

			// Token: 0x040002BD RID: 701
			public static string KcbDtriDenngay = "KCB_DTRI_DENNGAY";

			// Token: 0x040002BE RID: 702
			public static string TkbaQtrinhBenhlyDbienCls = "TKBA_QTRINH_BENHLY_DBIEN_CLS";

			// Token: 0x040002BF RID: 703
			public static string TkbaPphapDtri = "TKBA_PPHAP_DTRI";

			// Token: 0x040002C0 RID: 704
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x040002C1 RID: 705
			public static string NamSinh = "NAM_SINH";

			// Token: 0x040002C2 RID: 706
			public static string DiaChi = "DIA_CHI";

			// Token: 0x040002C3 RID: 707
			public static string DoiTuong = "DOI_TUONG";

			// Token: 0x040002C4 RID: 708
			public static string SoBhyt = "SO_BHYT";

			// Token: 0x040002C5 RID: 709
			public static string IcdBenhChnh = "ICD_BENH_CHNH";

			// Token: 0x040002C6 RID: 710
			public static string TenBenhChinh = "TEN_BENH_CHINH";

			// Token: 0x040002C7 RID: 711
			public static string IcdBenhPhu = "ICD_BENH_PHU";

			// Token: 0x040002C8 RID: 712
			public static string TenBenhPhu = "TEN_BENH_PHU";

			// Token: 0x040002C9 RID: 713
			public static string TkbaTomtatKqCls = "TKBA_TOMTAT_KQ_CLS";

			// Token: 0x040002CA RID: 714
			public static string TkbaTtRavien = "TKBA_TT_RAVIEN";

			// Token: 0x040002CB RID: 715
			public static string TkbaHuongTtTieptheo = "TKBA_HUONG_TT_TIEPTHEO";

			// Token: 0x040002CC RID: 716
			public static string TgLlvvMm = "TG_LLVV_MM";

			// Token: 0x040002CD RID: 717
			public static string TgLdvvGsc = "TG_LDVV_GSC";

			// Token: 0x040002CE RID: 718
			public static string TgLdvvRct = "TG_LDVV_RCT";

			// Token: 0x040002CF RID: 719
			public static string TgLdvvCt = "TG_LDVV_CT";

			// Token: 0x040002D0 RID: 720
			public static string TgLdvvMl = "TG_LDVV_ML";

			// Token: 0x040002D1 RID: 721
			public static string TgLdvvKhac = "TG_LDVV_KHAC";

			// Token: 0x040002D2 RID: 722
			public static string TgLdvvKHAC1 = "TG_LDVV_KHAC1";

			// Token: 0x040002D3 RID: 723
			public static string TgHbQtblChandoan = "TG_HB_QTBL_CHANDOAN";

			// Token: 0x040002D4 RID: 724
			public static string TgHbQtblNam = "TG_HB_QTBL_NAM";

			// Token: 0x040002D5 RID: 725
			public static string TgHbQtblNoiChanDoan = "TG_HB_QTBL_NOI_CHAN_DOAN";

			// Token: 0x040002D6 RID: 726
			public static string TgHbQtblDieutriDeu = "TG_HB_QTBL_DIEUTRI_DEU";

			// Token: 0x040002D7 RID: 727
			public static string TgHbQtblThuocDIEUTRI1 = "TG_HB_QTBL_THUOC_DIEUTRI1";

			// Token: 0x040002D8 RID: 728
			public static string TgHbQtblThuocDIEUTRI2 = "TG_HB_QTBL_THUOC_DIEUTRI2";

			// Token: 0x040002D9 RID: 729
			public static string TgHbQtblThuocDIEUTRI3 = "TG_HB_QTBL_THUOC_DIEUTRI3";

			// Token: 0x040002DA RID: 730
			public static string TgHbQtblThuocDIEUTRI4 = "TG_HB_QTBL_THUOC_DIEUTRI4";

			// Token: 0x040002DB RID: 731
			public static string TgHbQtblThuocDIEUTRI5 = "TG_HB_QTBL_THUOC_DIEUTRI5";

			// Token: 0x040002DC RID: 732
			public static string TgHbHtMm = "TG_HB_HT_MM";

			// Token: 0x040002DD RID: 733
			public static string TgHbHtGsc = "TG_HB_HT_GSC";

			// Token: 0x040002DE RID: 734
			public static string TgHbHtKgdau = "TG_HB_HT_KGDAU";

			// Token: 0x040002DF RID: 735
			public static string TgHbHtKgcuoi = "TG_HB_HT_KGCUOI";

			// Token: 0x040002E0 RID: 736
			public static string TgHbHtRct = "TG_HB_HT_RCT";

			// Token: 0x040002E1 RID: 737
			public static string TgHbHtVtgt = "TG_HB_HT_VTGT";

			// Token: 0x040002E2 RID: 738
			public static string TgHbHtMl = "TG_HB_HT_ML";

			// Token: 0x040002E3 RID: 739
			public static string TgHbHtNnb = "TG_HB_HT_NNB";

			// Token: 0x040002E4 RID: 740
			public static string TgHbHtRlth = "TG_HB_HT_RLTH";

			// Token: 0x040002E5 RID: 741
			public static string TgHbHtTcp = "TG_HB_HT_TCP";

			// Token: 0x040002E6 RID: 742
			public static string TgHbHtSldn = "TG_HB_HT_SLDN";

			// Token: 0x040002E7 RID: 743
			public static string TgHbHtKhac = "TG_HB_HT_KHAC";

			// Token: 0x040002E8 RID: 744
			public static string TgHbTsbHpq = "TG_HB_TSB_HPQ";

			// Token: 0x040002E9 RID: 745
			public static string TgHbTsbBldd = "TG_HB_TSB_BLDD";

			// Token: 0x040002EA RID: 746
			public static string TgHbTsbKn = "TG_HB_TSB_KN";

			// Token: 0x040002EB RID: 747
			public static string TgHbTsbKhac = "TG_HB_TSB_KHAC";

			// Token: 0x040002EC RID: 748
			public static string TgHbTsbBasedow = "TG_HB_TSB_BASEDOW";

			// Token: 0x040002ED RID: 749
			public static string TgHbTsbBc = "TG_HB_TSB_BC";

			// Token: 0x040002EE RID: 750
			public static string TgHbTsbKHAC1 = "TG_HB_TSB_KHAC1";

			// Token: 0x040002EF RID: 751
			public static string TgKbKbDna = "TG_KB_KB_DNA";

			// Token: 0x040002F0 RID: 752
			public static string TgKbKbCmmv = "TG_KB_KB_CMMV";

			// Token: 0x040002F1 RID: 753
			public static string TgKbKbTr = "TG_KB_KB_TR";

			// Token: 0x040002F2 RID: 754
			public static string TgKbKbNt = "TG_KB_KB_NT";

			// Token: 0x040002F3 RID: 755
			public static string TgKbKbNtDeu = "TG_KB_KB_NT_DEU";

			// Token: 0x040002F4 RID: 756
			public static string TgKbKbTt = "TG_KB_KB_TT";

			// Token: 0x040002F5 RID: 757
			public static string TgKbKbLa = "TG_KB_KB_LA";

			// Token: 0x040002F6 RID: 758
			public static string TgKbKbLb = "TG_KB_KB_LB";

			// Token: 0x040002F7 RID: 759
			public static string TgKbKbLl = "TG_KB_KB_LL";

			// Token: 0x040002F8 RID: 760
			public static string TgKbKbLll = "TG_KB_KB_LLL";

			// Token: 0x040002F9 RID: 761
			public static string TgKbKbMdm = "TG_KB_KB_MDM";

			// Token: 0x040002FA RID: 762
			public static string TgKbKbMdc = "TG_KB_KB_MDC";

			// Token: 0x040002FB RID: 763
			public static string TgKbKbBlt = "TG_KB_KB_BLT";

			// Token: 0x040002FC RID: 764
			public static string TgKbKbBntp = "TG_KB_KB_BNTP";

			// Token: 0x040002FD RID: 765
			public static string TgKbKbBntt = "TG_KB_KB_BNTT";

			// Token: 0x040002FE RID: 766
			public static string TgKbKbBN2T = "TG_KB_KB_BN2T";

			// Token: 0x040002FF RID: 767
			public static string TgKbKbTtttp = "TG_KB_KB_TTTTP";

			// Token: 0x04000300 RID: 768
			public static string TgKbKbTtttt = "TG_KB_KB_TTTTT";

			// Token: 0x04000301 RID: 769
			public static string TgKbKbTtltp = "TG_KB_KB_TTLTP";

			// Token: 0x04000302 RID: 770
			public static string TgKbKbTtltt = "TG_KB_KB_TTLTT";

			// Token: 0x04000303 RID: 771
			public static string TgKbKbMp = "TG_KB_KB_MP";

			// Token: 0x04000304 RID: 772
			public static string TgKbKbMt = "TG_KB_KB_MT";

			// Token: 0x04000305 RID: 773
			public static string TgKbKbB = "TG_KB_KB_B";

			// Token: 0x04000306 RID: 774
			public static string TgKbKbTk = "TG_KB_KB_TK";

			// Token: 0x04000307 RID: 775
			public static string TgKbKbHh = "TG_KB_KB_HH";

			// Token: 0x04000308 RID: 776
			public static string TgKbKbTtkqcks = "TG_KB_KB_TTKQCKS";

			// Token: 0x04000309 RID: 777
			public static string TgKbKbCdbd = "TG_KB_KB_CDBD";

			// Token: 0x0400030A RID: 778
			public static string TgKbKbDxl = "TG_KB_KB_DXL";

			// Token: 0x0400030B RID: 779
			public static string TgKbKbCdrv = "TG_KB_KB_CDRV";

			// Token: 0x0400030C RID: 780
			public static string TgKbKbTungay = "TG_KB_KB_TUNGAY";

			// Token: 0x0400030D RID: 781
			public static string TgKbKbDenngay = "TG_KB_KB_DENNGAY";

			// Token: 0x0400030E RID: 782
			public static string TgKbKbMach = "TG_KB_KB_MACH";

			// Token: 0x0400030F RID: 783
			public static string TgKbKbNhietdo = "TG_KB_KB_NHIETDO";

			// Token: 0x04000310 RID: 784
			public static string TgKbKbHuyetap = "TG_KB_KB_HUYETAP";

			// Token: 0x04000311 RID: 785
			public static string TgKbKbNhiptho = "TG_KB_KB_NHIPTHO";

			// Token: 0x04000312 RID: 786
			public static string TgKbKbCannang = "TG_KB_KB_CANNANG";

			// Token: 0x04000313 RID: 787
			public static string TgKbKbChieucao = "TG_KB_KB_CHIEUCAO";

			// Token: 0x04000314 RID: 788
			public static string TgKbKbBmi = "TG_KB_KB_BMI";

			// Token: 0x04000315 RID: 789
			public static string InPhieuLog = "IN_PHIEU_LOG";

			// Token: 0x04000316 RID: 790
			public static string NgayIn = "NGAY_IN";

			// Token: 0x04000317 RID: 791
			public static string NguoiIn = "NGUOI_IN";

			// Token: 0x04000318 RID: 792
			public static string LoaiBenhAn = "LOAI_BENH_AN";

			// Token: 0x04000319 RID: 793
			public static string BaLog = "BA_LOG";

			// Token: 0x0400031A RID: 794
			public static string NgaySua = "NGAY_SUA";

			// Token: 0x0400031B RID: 795
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x0400031C RID: 796
			public static string BatLdvv = "BAT_LDVV";

			// Token: 0x0400031D RID: 797
			public static string BatBhQtbl = "BAT_BH_QTBL";

			// Token: 0x0400031E RID: 798
			public static string BatHbBt = "BAT_HB_BT";

			// Token: 0x0400031F RID: 799
			public static string BatHbGd = "BAT_HB_GD";

			// Token: 0x04000320 RID: 800
			public static string BatKbTt = "BAT_KB_TT";

			// Token: 0x04000321 RID: 801
			public static string BatKbCbp = "BAT_KB_CBP";

			// Token: 0x04000322 RID: 802
			public static string BatKbKqcls = "BAT_KB_KQCLS";

			// Token: 0x04000323 RID: 803
			public static string BatKbCdbd = "BAT_KB_CDBD";

			// Token: 0x04000324 RID: 804
			public static string BatKbDxl = "BAT_KB_DXL";

			// Token: 0x04000325 RID: 805
			public static string BatKbCdrv = "BAT_KB_CDRV";

			// Token: 0x04000326 RID: 806
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x04000327 RID: 807
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x04000328 RID: 808
			public static string NgayKham = "NGAY_KHAM";

			// Token: 0x04000329 RID: 809
			public static string LastActionName = "LastActionName";
		}
	}
}
