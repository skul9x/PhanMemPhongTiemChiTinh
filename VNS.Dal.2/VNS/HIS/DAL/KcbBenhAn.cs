using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000AF RID: 175
	[Serializable]
	public class KcbBenhAn : ActiveRecord<KcbBenhAn>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600137F RID: 4991 RVA: 0x00045108 File Offset: 0x00043308
		public KcbBenhAn()
		{
			KcbBenhAn.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00045127 File Offset: 0x00043327
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x00045134 File Offset: 0x00043334
		public KcbBenhAn(bool useDatabaseDefaults)
		{
			KcbBenhAn.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00045166 File Offset: 0x00043366
		public KcbBenhAn(object keyID)
		{
			KcbBenhAn.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x00045186 File Offset: 0x00043386
		public KcbBenhAn(string columnName, object columnValue)
		{
			KcbBenhAn.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x000451A7 File Offset: 0x000433A7
		protected static void SetSQLProps()
		{
			KcbBenhAn.GetTableSchema();
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x000451B0 File Offset: 0x000433B0
		public static Query CreateQuery()
		{
			return new Query(KcbBenhAn.Schema);
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x000451CC File Offset: 0x000433CC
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

		// Token: 0x06001387 RID: 4999 RVA: 0x000451F8 File Offset: 0x000433F8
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

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x0004B00C File Offset: 0x0004920C
		// (set) Token: 0x06001389 RID: 5001 RVA: 0x0004B029 File Offset: 0x00049229
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x0004B040 File Offset: 0x00049240
		// (set) Token: 0x0600138B RID: 5003 RVA: 0x0004B05D File Offset: 0x0004925D
		[Bindable(true)]
		[XmlAttribute("SoBenhAn")]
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

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x0004B070 File Offset: 0x00049270
		// (set) Token: 0x0600138D RID: 5005 RVA: 0x0004B08D File Offset: 0x0004928D
		[XmlAttribute("LoaiBa")]
		[Bindable(true)]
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

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x0004B0A0 File Offset: 0x000492A0
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x0004B0BD File Offset: 0x000492BD
		[Bindable(true)]
		[XmlAttribute("IdBnhan")]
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

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x0004B0D4 File Offset: 0x000492D4
		// (set) Token: 0x06001391 RID: 5009 RVA: 0x0004B0F1 File Offset: 0x000492F1
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001392 RID: 5010 RVA: 0x0004B104 File Offset: 0x00049304
		// (set) Token: 0x06001393 RID: 5011 RVA: 0x0004B121 File Offset: 0x00049321
		[XmlAttribute("NgaySinh")]
		[Bindable(true)]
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

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001394 RID: 5012 RVA: 0x0004B134 File Offset: 0x00049334
		// (set) Token: 0x06001395 RID: 5013 RVA: 0x0004B151 File Offset: 0x00049351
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

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x0004B164 File Offset: 0x00049364
		// (set) Token: 0x06001397 RID: 5015 RVA: 0x0004B181 File Offset: 0x00049381
		[Bindable(true)]
		[XmlAttribute("DanToc")]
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

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001398 RID: 5016 RVA: 0x0004B194 File Offset: 0x00049394
		// (set) Token: 0x06001399 RID: 5017 RVA: 0x0004B1B1 File Offset: 0x000493B1
		[XmlAttribute("NoiLamviec")]
		[Bindable(true)]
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

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x0004B1C4 File Offset: 0x000493C4
		// (set) Token: 0x0600139B RID: 5019 RVA: 0x0004B1E1 File Offset: 0x000493E1
		[Bindable(true)]
		[XmlAttribute("ThongtinLhe")]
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

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x0600139C RID: 5020 RVA: 0x0004B1F4 File Offset: 0x000493F4
		// (set) Token: 0x0600139D RID: 5021 RVA: 0x0004B211 File Offset: 0x00049411
		[Bindable(true)]
		[XmlAttribute("DthoaiLhe")]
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

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x0600139E RID: 5022 RVA: 0x0004B224 File Offset: 0x00049424
		// (set) Token: 0x0600139F RID: 5023 RVA: 0x0004B241 File Offset: 0x00049441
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

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060013A0 RID: 5024 RVA: 0x0004B254 File Offset: 0x00049454
		// (set) Token: 0x060013A1 RID: 5025 RVA: 0x0004B271 File Offset: 0x00049471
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

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x0004B288 File Offset: 0x00049488
		// (set) Token: 0x060013A3 RID: 5027 RVA: 0x0004B2A5 File Offset: 0x000494A5
		[Bindable(true)]
		[XmlAttribute("LdoVaovienMm")]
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

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060013A4 RID: 5028 RVA: 0x0004B2BC File Offset: 0x000494BC
		// (set) Token: 0x060013A5 RID: 5029 RVA: 0x0004B2D9 File Offset: 0x000494D9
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

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x0004B2F0 File Offset: 0x000494F0
		// (set) Token: 0x060013A7 RID: 5031 RVA: 0x0004B30D File Offset: 0x0004950D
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

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x0004B324 File Offset: 0x00049524
		// (set) Token: 0x060013A9 RID: 5033 RVA: 0x0004B341 File Offset: 0x00049541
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

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x0004B358 File Offset: 0x00049558
		// (set) Token: 0x060013AB RID: 5035 RVA: 0x0004B375 File Offset: 0x00049575
		[Bindable(true)]
		[XmlAttribute("LdoVaovienKhac")]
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

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060013AC RID: 5036 RVA: 0x0004B38C File Offset: 0x0004958C
		// (set) Token: 0x060013AD RID: 5037 RVA: 0x0004B3A9 File Offset: 0x000495A9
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

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x0004B3BC File Offset: 0x000495BC
		// (set) Token: 0x060013AF RID: 5039 RVA: 0x0004B3D9 File Offset: 0x000495D9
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

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060013B0 RID: 5040 RVA: 0x0004B3EC File Offset: 0x000495EC
		// (set) Token: 0x060013B1 RID: 5041 RVA: 0x0004B409 File Offset: 0x00049609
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

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x0004B420 File Offset: 0x00049620
		// (set) Token: 0x060013B3 RID: 5043 RVA: 0x0004B43D File Offset: 0x0004963D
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

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x0004B454 File Offset: 0x00049654
		// (set) Token: 0x060013B5 RID: 5045 RVA: 0x0004B471 File Offset: 0x00049671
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

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060013B6 RID: 5046 RVA: 0x0004B484 File Offset: 0x00049684
		// (set) Token: 0x060013B7 RID: 5047 RVA: 0x0004B4A1 File Offset: 0x000496A1
		[XmlAttribute("HbInsulin2")]
		[Bindable(true)]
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

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x0004B4B4 File Offset: 0x000496B4
		// (set) Token: 0x060013B9 RID: 5049 RVA: 0x0004B4D1 File Offset: 0x000496D1
		[Bindable(true)]
		[XmlAttribute("HbThuochaDuonghuyet")]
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

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x0004B4E4 File Offset: 0x000496E4
		// (set) Token: 0x060013BB RID: 5051 RVA: 0x0004B501 File Offset: 0x00049701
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

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x0004B514 File Offset: 0x00049714
		// (set) Token: 0x060013BD RID: 5053 RVA: 0x0004B531 File Offset: 0x00049731
		[XmlAttribute("HbRllp")]
		[Bindable(true)]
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

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x0004B544 File Offset: 0x00049744
		// (set) Token: 0x060013BF RID: 5055 RVA: 0x0004B561 File Offset: 0x00049761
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

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x0004B574 File Offset: 0x00049774
		// (set) Token: 0x060013C1 RID: 5057 RVA: 0x0004B591 File Offset: 0x00049791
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

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x0004B5A8 File Offset: 0x000497A8
		// (set) Token: 0x060013C3 RID: 5059 RVA: 0x0004B5C5 File Offset: 0x000497C5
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

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x060013C4 RID: 5060 RVA: 0x0004B5DC File Offset: 0x000497DC
		// (set) Token: 0x060013C5 RID: 5061 RVA: 0x0004B5F9 File Offset: 0x000497F9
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

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x060013C6 RID: 5062 RVA: 0x0004B60C File Offset: 0x0004980C
		// (set) Token: 0x060013C7 RID: 5063 RVA: 0x0004B629 File Offset: 0x00049829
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

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x060013C8 RID: 5064 RVA: 0x0004B63C File Offset: 0x0004983C
		// (set) Token: 0x060013C9 RID: 5065 RVA: 0x0004B659 File Offset: 0x00049859
		[Bindable(true)]
		[XmlAttribute("HtaiKhatnhieu")]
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

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x060013CA RID: 5066 RVA: 0x0004B670 File Offset: 0x00049870
		// (set) Token: 0x060013CB RID: 5067 RVA: 0x0004B68D File Offset: 0x0004988D
		[XmlAttribute("HtaiUong")]
		[Bindable(true)]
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

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x0004B6A0 File Offset: 0x000498A0
		// (set) Token: 0x060013CD RID: 5069 RVA: 0x0004B6BD File Offset: 0x000498BD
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

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x0004B6D4 File Offset: 0x000498D4
		// (set) Token: 0x060013CF RID: 5071 RVA: 0x0004B6F1 File Offset: 0x000498F1
		[Bindable(true)]
		[XmlAttribute("HtaiDai")]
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

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x0004B704 File Offset: 0x00049904
		// (set) Token: 0x060013D1 RID: 5073 RVA: 0x0004B721 File Offset: 0x00049921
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

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0004B738 File Offset: 0x00049938
		// (set) Token: 0x060013D3 RID: 5075 RVA: 0x0004B755 File Offset: 0x00049955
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

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x0004B768 File Offset: 0x00049968
		// (set) Token: 0x060013D5 RID: 5077 RVA: 0x0004B785 File Offset: 0x00049985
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

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x0004B79C File Offset: 0x0004999C
		// (set) Token: 0x060013D7 RID: 5079 RVA: 0x0004B7B9 File Offset: 0x000499B9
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

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x0004B7D0 File Offset: 0x000499D0
		// (set) Token: 0x060013D9 RID: 5081 RVA: 0x0004B7ED File Offset: 0x000499ED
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

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x0004B800 File Offset: 0x00049A00
		// (set) Token: 0x060013DB RID: 5083 RVA: 0x0004B81D File Offset: 0x00049A1D
		[XmlAttribute("TsbBtTbmn")]
		[Bindable(true)]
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

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x0004B834 File Offset: 0x00049A34
		// (set) Token: 0x060013DD RID: 5085 RVA: 0x0004B851 File Offset: 0x00049A51
		[XmlAttribute("TsbBtNamTbmn")]
		[Bindable(true)]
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

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x0004B864 File Offset: 0x00049A64
		// (set) Token: 0x060013DF RID: 5087 RVA: 0x0004B881 File Offset: 0x00049A81
		[Bindable(true)]
		[XmlAttribute("TsbHaNam")]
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

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x0004B894 File Offset: 0x00049A94
		// (set) Token: 0x060013E1 RID: 5089 RVA: 0x0004B8B1 File Offset: 0x00049AB1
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

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x0004B8C4 File Offset: 0x00049AC4
		// (set) Token: 0x060013E3 RID: 5091 RVA: 0x0004B8E1 File Offset: 0x00049AE1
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

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x060013E4 RID: 5092 RVA: 0x0004B8F8 File Offset: 0x00049AF8
		// (set) Token: 0x060013E5 RID: 5093 RVA: 0x0004B915 File Offset: 0x00049B15
		[XmlAttribute("TsbBtKhac")]
		[Bindable(true)]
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

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x0004B928 File Offset: 0x00049B28
		// (set) Token: 0x060013E7 RID: 5095 RVA: 0x0004B945 File Offset: 0x00049B45
		[Bindable(true)]
		[XmlAttribute("TsgdDtd")]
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

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x060013E8 RID: 5096 RVA: 0x0004B95C File Offset: 0x00049B5C
		// (set) Token: 0x060013E9 RID: 5097 RVA: 0x0004B979 File Offset: 0x00049B79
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

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x0004B990 File Offset: 0x00049B90
		// (set) Token: 0x060013EB RID: 5099 RVA: 0x0004B9AD File Offset: 0x00049BAD
		[Bindable(true)]
		[XmlAttribute("TsgdNhoimaucotim")]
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

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x0004B9C4 File Offset: 0x00049BC4
		// (set) Token: 0x060013ED RID: 5101 RVA: 0x0004B9E1 File Offset: 0x00049BE1
		[XmlAttribute("TsgdKhac")]
		[Bindable(true)]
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

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x060013EE RID: 5102 RVA: 0x0004B9F4 File Offset: 0x00049BF4
		// (set) Token: 0x060013EF RID: 5103 RVA: 0x0004BA11 File Offset: 0x00049C11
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

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x0004BA28 File Offset: 0x00049C28
		// (set) Token: 0x060013F1 RID: 5105 RVA: 0x0004BA45 File Offset: 0x00049C45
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

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x0004BA5C File Offset: 0x00049C5C
		// (set) Token: 0x060013F3 RID: 5107 RVA: 0x0004BA79 File Offset: 0x00049C79
		[XmlAttribute("KcbPhu")]
		[Bindable(true)]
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

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x0004BA90 File Offset: 0x00049C90
		// (set) Token: 0x060013F5 RID: 5109 RVA: 0x0004BAAD File Offset: 0x00049CAD
		[Bindable(true)]
		[XmlAttribute("KcbToanthanKhac")]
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

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x0004BAC0 File Offset: 0x00049CC0
		// (set) Token: 0x060013F7 RID: 5111 RVA: 0x0004BADD File Offset: 0x00049CDD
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

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x0004BAF0 File Offset: 0x00049CF0
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x0004BB0D File Offset: 0x00049D0D
		[XmlAttribute("KcbTthaiNhiptim")]
		[Bindable(true)]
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

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x0004BB24 File Offset: 0x00049D24
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x0004BB41 File Offset: 0x00049D41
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

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x0004BB54 File Offset: 0x00049D54
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x0004BB71 File Offset: 0x00049D71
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

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x0004BB84 File Offset: 0x00049D84
		// (set) Token: 0x060013FF RID: 5119 RVA: 0x0004BBA1 File Offset: 0x00049DA1
		[Bindable(true)]
		[XmlAttribute("KcbBung")]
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

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x0004BBB4 File Offset: 0x00049DB4
		// (set) Token: 0x06001401 RID: 5121 RVA: 0x0004BBD1 File Offset: 0x00049DD1
		[XmlAttribute("KcbChanphai")]
		[Bindable(true)]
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

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x0004BBE8 File Offset: 0x00049DE8
		// (set) Token: 0x06001403 RID: 5123 RVA: 0x0004BC05 File Offset: 0x00049E05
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

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x0004BC18 File Offset: 0x00049E18
		// (set) Token: 0x06001405 RID: 5125 RVA: 0x0004BC35 File Offset: 0x00049E35
		[XmlAttribute("KcbChantrai")]
		[Bindable(true)]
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

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x0004BC4C File Offset: 0x00049E4C
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x0004BC69 File Offset: 0x00049E69
		[Bindable(true)]
		[XmlAttribute("KcbChantraiKhac")]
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

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0004BC7C File Offset: 0x00049E7C
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x0004BC99 File Offset: 0x00049E99
		[Bindable(true)]
		[XmlAttribute("KcbMatphai")]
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

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0004BCAC File Offset: 0x00049EAC
		// (set) Token: 0x0600140B RID: 5131 RVA: 0x0004BCC9 File Offset: 0x00049EC9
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

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x0004BCDC File Offset: 0x00049EDC
		// (set) Token: 0x0600140D RID: 5133 RVA: 0x0004BCF9 File Offset: 0x00049EF9
		[XmlAttribute("KcbRanghammat")]
		[Bindable(true)]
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

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x0004BD0C File Offset: 0x00049F0C
		// (set) Token: 0x0600140F RID: 5135 RVA: 0x0004BD29 File Offset: 0x00049F29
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

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x0004BD3C File Offset: 0x00049F3C
		// (set) Token: 0x06001411 RID: 5137 RVA: 0x0004BD59 File Offset: 0x00049F59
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

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x0004BD6C File Offset: 0x00049F6C
		// (set) Token: 0x06001413 RID: 5139 RVA: 0x0004BD89 File Offset: 0x00049F89
		[XmlAttribute("KcbNhietdo")]
		[Bindable(true)]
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

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x0004BD9C File Offset: 0x00049F9C
		// (set) Token: 0x06001415 RID: 5141 RVA: 0x0004BDB9 File Offset: 0x00049FB9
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

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x0004BDCC File Offset: 0x00049FCC
		// (set) Token: 0x06001417 RID: 5143 RVA: 0x0004BDE9 File Offset: 0x00049FE9
		[XmlAttribute("KcbHuyetap2")]
		[Bindable(true)]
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

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x0004BDFC File Offset: 0x00049FFC
		// (set) Token: 0x06001419 RID: 5145 RVA: 0x0004BE19 File Offset: 0x0004A019
		[Bindable(true)]
		[XmlAttribute("KcbNhiptho")]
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

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x0004BE2C File Offset: 0x0004A02C
		// (set) Token: 0x0600141B RID: 5147 RVA: 0x0004BE49 File Offset: 0x0004A049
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

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x0004BE5C File Offset: 0x0004A05C
		// (set) Token: 0x0600141D RID: 5149 RVA: 0x0004BE79 File Offset: 0x0004A079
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

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x0004BE8C File Offset: 0x0004A08C
		// (set) Token: 0x0600141F RID: 5151 RVA: 0x0004BEA9 File Offset: 0x0004A0A9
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

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x0004BEBC File Offset: 0x0004A0BC
		// (set) Token: 0x06001421 RID: 5153 RVA: 0x0004BED9 File Offset: 0x0004A0D9
		[Bindable(true)]
		[XmlAttribute("KcbTomtatClsChinh")]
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

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001422 RID: 5154 RVA: 0x0004BEEC File Offset: 0x0004A0EC
		// (set) Token: 0x06001423 RID: 5155 RVA: 0x0004BF09 File Offset: 0x0004A109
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

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x0004BF1C File Offset: 0x0004A11C
		// (set) Token: 0x06001425 RID: 5157 RVA: 0x0004BF39 File Offset: 0x0004A139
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

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001426 RID: 5158 RVA: 0x0004BF4C File Offset: 0x0004A14C
		// (set) Token: 0x06001427 RID: 5159 RVA: 0x0004BF69 File Offset: 0x0004A169
		[XmlAttribute("KcbCdoanRavien")]
		[Bindable(true)]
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

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x0004BF7C File Offset: 0x0004A17C
		// (set) Token: 0x06001429 RID: 5161 RVA: 0x0004BF99 File Offset: 0x0004A199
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

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x0004BFB0 File Offset: 0x0004A1B0
		// (set) Token: 0x0600142B RID: 5163 RVA: 0x0004BFCD File Offset: 0x0004A1CD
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

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x0600142C RID: 5164 RVA: 0x0004BFE4 File Offset: 0x0004A1E4
		// (set) Token: 0x0600142D RID: 5165 RVA: 0x0004C001 File Offset: 0x0004A201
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

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x0004C014 File Offset: 0x0004A214
		// (set) Token: 0x0600142F RID: 5167 RVA: 0x0004C031 File Offset: 0x0004A231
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

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x0004C044 File Offset: 0x0004A244
		// (set) Token: 0x06001431 RID: 5169 RVA: 0x0004C061 File Offset: 0x0004A261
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

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x0004C078 File Offset: 0x0004A278
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x0004C095 File Offset: 0x0004A295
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

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x0004C0AC File Offset: 0x0004A2AC
		// (set) Token: 0x06001435 RID: 5173 RVA: 0x0004C0C9 File Offset: 0x0004A2C9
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

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x0004C0DC File Offset: 0x0004A2DC
		// (set) Token: 0x06001437 RID: 5175 RVA: 0x0004C0F9 File Offset: 0x0004A2F9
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

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x0004C10C File Offset: 0x0004A30C
		// (set) Token: 0x06001439 RID: 5177 RVA: 0x0004C129 File Offset: 0x0004A329
		[XmlAttribute("SoBhyt")]
		[Bindable(true)]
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

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0004C13C File Offset: 0x0004A33C
		// (set) Token: 0x0600143B RID: 5179 RVA: 0x0004C159 File Offset: 0x0004A359
		[Bindable(true)]
		[XmlAttribute("IcdBenhChnh")]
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

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x0004C16C File Offset: 0x0004A36C
		// (set) Token: 0x0600143D RID: 5181 RVA: 0x0004C189 File Offset: 0x0004A389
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

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x0004C19C File Offset: 0x0004A39C
		// (set) Token: 0x0600143F RID: 5183 RVA: 0x0004C1B9 File Offset: 0x0004A3B9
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

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x0004C1CC File Offset: 0x0004A3CC
		// (set) Token: 0x06001441 RID: 5185 RVA: 0x0004C1E9 File Offset: 0x0004A3E9
		[Bindable(true)]
		[XmlAttribute("TenBenhPhu")]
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

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x0004C1FC File Offset: 0x0004A3FC
		// (set) Token: 0x06001443 RID: 5187 RVA: 0x0004C219 File Offset: 0x0004A419
		[XmlAttribute("TkbaTomtatKqCls")]
		[Bindable(true)]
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

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x0004C22C File Offset: 0x0004A42C
		// (set) Token: 0x06001445 RID: 5189 RVA: 0x0004C249 File Offset: 0x0004A449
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

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x0004C25C File Offset: 0x0004A45C
		// (set) Token: 0x06001447 RID: 5191 RVA: 0x0004C279 File Offset: 0x0004A479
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

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x0004C28C File Offset: 0x0004A48C
		// (set) Token: 0x06001449 RID: 5193 RVA: 0x0004C2A9 File Offset: 0x0004A4A9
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

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x0004C2C0 File Offset: 0x0004A4C0
		// (set) Token: 0x0600144B RID: 5195 RVA: 0x0004C2DD File Offset: 0x0004A4DD
		[XmlAttribute("TgLdvvGsc")]
		[Bindable(true)]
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

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x0004C2F4 File Offset: 0x0004A4F4
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x0004C311 File Offset: 0x0004A511
		[XmlAttribute("TgLdvvRct")]
		[Bindable(true)]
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

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x0004C328 File Offset: 0x0004A528
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x0004C345 File Offset: 0x0004A545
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

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x0004C35C File Offset: 0x0004A55C
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x0004C379 File Offset: 0x0004A579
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

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x0004C390 File Offset: 0x0004A590
		// (set) Token: 0x06001453 RID: 5203 RVA: 0x0004C3AD File Offset: 0x0004A5AD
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

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x0004C3C4 File Offset: 0x0004A5C4
		// (set) Token: 0x06001455 RID: 5205 RVA: 0x0004C3E1 File Offset: 0x0004A5E1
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

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x0004C3F4 File Offset: 0x0004A5F4
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x0004C411 File Offset: 0x0004A611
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

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x0004C424 File Offset: 0x0004A624
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x0004C441 File Offset: 0x0004A641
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

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x0004C454 File Offset: 0x0004A654
		// (set) Token: 0x0600145B RID: 5211 RVA: 0x0004C471 File Offset: 0x0004A671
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

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x0004C484 File Offset: 0x0004A684
		// (set) Token: 0x0600145D RID: 5213 RVA: 0x0004C4A1 File Offset: 0x0004A6A1
		[Bindable(true)]
		[XmlAttribute("TgHbQtblDieutriDeu")]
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

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x0004C4B8 File Offset: 0x0004A6B8
		// (set) Token: 0x0600145F RID: 5215 RVA: 0x0004C4D5 File Offset: 0x0004A6D5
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

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0004C4E8 File Offset: 0x0004A6E8
		// (set) Token: 0x06001461 RID: 5217 RVA: 0x0004C505 File Offset: 0x0004A705
		[Bindable(true)]
		[XmlAttribute("TgHbQtblThuocDIEUTRI2")]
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

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x0004C518 File Offset: 0x0004A718
		// (set) Token: 0x06001463 RID: 5219 RVA: 0x0004C535 File Offset: 0x0004A735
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

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x0004C548 File Offset: 0x0004A748
		// (set) Token: 0x06001465 RID: 5221 RVA: 0x0004C565 File Offset: 0x0004A765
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

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x0004C578 File Offset: 0x0004A778
		// (set) Token: 0x06001467 RID: 5223 RVA: 0x0004C595 File Offset: 0x0004A795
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

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x0004C5A8 File Offset: 0x0004A7A8
		// (set) Token: 0x06001469 RID: 5225 RVA: 0x0004C5C5 File Offset: 0x0004A7C5
		[Bindable(true)]
		[XmlAttribute("TgHbHtMm")]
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

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x0004C5DC File Offset: 0x0004A7DC
		// (set) Token: 0x0600146B RID: 5227 RVA: 0x0004C5F9 File Offset: 0x0004A7F9
		[XmlAttribute("TgHbHtGsc")]
		[Bindable(true)]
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

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x0004C610 File Offset: 0x0004A810
		// (set) Token: 0x0600146D RID: 5229 RVA: 0x0004C62D File Offset: 0x0004A82D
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

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x0600146E RID: 5230 RVA: 0x0004C640 File Offset: 0x0004A840
		// (set) Token: 0x0600146F RID: 5231 RVA: 0x0004C65D File Offset: 0x0004A85D
		[XmlAttribute("TgHbHtKgcuoi")]
		[Bindable(true)]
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

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x0004C670 File Offset: 0x0004A870
		// (set) Token: 0x06001471 RID: 5233 RVA: 0x0004C68D File Offset: 0x0004A88D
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

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x0004C6A4 File Offset: 0x0004A8A4
		// (set) Token: 0x06001473 RID: 5235 RVA: 0x0004C6C1 File Offset: 0x0004A8C1
		[XmlAttribute("TgHbHtVtgt")]
		[Bindable(true)]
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

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001474 RID: 5236 RVA: 0x0004C6D8 File Offset: 0x0004A8D8
		// (set) Token: 0x06001475 RID: 5237 RVA: 0x0004C6F5 File Offset: 0x0004A8F5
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

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x0004C70C File Offset: 0x0004A90C
		// (set) Token: 0x06001477 RID: 5239 RVA: 0x0004C729 File Offset: 0x0004A929
		[XmlAttribute("TgHbHtNnb")]
		[Bindable(true)]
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

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x0004C740 File Offset: 0x0004A940
		// (set) Token: 0x06001479 RID: 5241 RVA: 0x0004C75D File Offset: 0x0004A95D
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

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x0004C774 File Offset: 0x0004A974
		// (set) Token: 0x0600147B RID: 5243 RVA: 0x0004C791 File Offset: 0x0004A991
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

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x0004C7A4 File Offset: 0x0004A9A4
		// (set) Token: 0x0600147D RID: 5245 RVA: 0x0004C7C1 File Offset: 0x0004A9C1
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

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x0004C7D4 File Offset: 0x0004A9D4
		// (set) Token: 0x0600147F RID: 5247 RVA: 0x0004C7F1 File Offset: 0x0004A9F1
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

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x0004C804 File Offset: 0x0004AA04
		// (set) Token: 0x06001481 RID: 5249 RVA: 0x0004C821 File Offset: 0x0004AA21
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

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x0004C838 File Offset: 0x0004AA38
		// (set) Token: 0x06001483 RID: 5251 RVA: 0x0004C855 File Offset: 0x0004AA55
		[XmlAttribute("TgHbTsbBldd")]
		[Bindable(true)]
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

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x0004C86C File Offset: 0x0004AA6C
		// (set) Token: 0x06001485 RID: 5253 RVA: 0x0004C889 File Offset: 0x0004AA89
		[Bindable(true)]
		[XmlAttribute("TgHbTsbKn")]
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

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x0004C8A0 File Offset: 0x0004AAA0
		// (set) Token: 0x06001487 RID: 5255 RVA: 0x0004C8BD File Offset: 0x0004AABD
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

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001488 RID: 5256 RVA: 0x0004C8D0 File Offset: 0x0004AAD0
		// (set) Token: 0x06001489 RID: 5257 RVA: 0x0004C8ED File Offset: 0x0004AAED
		[XmlAttribute("TgHbTsbBasedow")]
		[Bindable(true)]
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

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x0004C904 File Offset: 0x0004AB04
		// (set) Token: 0x0600148B RID: 5259 RVA: 0x0004C921 File Offset: 0x0004AB21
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

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x0004C938 File Offset: 0x0004AB38
		// (set) Token: 0x0600148D RID: 5261 RVA: 0x0004C955 File Offset: 0x0004AB55
		[Bindable(true)]
		[XmlAttribute("TgHbTsbKHAC1")]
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

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x0004C968 File Offset: 0x0004AB68
		// (set) Token: 0x0600148F RID: 5263 RVA: 0x0004C985 File Offset: 0x0004AB85
		[XmlAttribute("TgKbKbDna")]
		[Bindable(true)]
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

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x0004C99C File Offset: 0x0004AB9C
		// (set) Token: 0x06001491 RID: 5265 RVA: 0x0004C9B9 File Offset: 0x0004ABB9
		[Bindable(true)]
		[XmlAttribute("TgKbKbCmmv")]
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

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x0004C9D0 File Offset: 0x0004ABD0
		// (set) Token: 0x06001493 RID: 5267 RVA: 0x0004C9ED File Offset: 0x0004ABED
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

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x0004CA04 File Offset: 0x0004AC04
		// (set) Token: 0x06001495 RID: 5269 RVA: 0x0004CA21 File Offset: 0x0004AC21
		[XmlAttribute("TgKbKbNt")]
		[Bindable(true)]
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

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x0004CA34 File Offset: 0x0004AC34
		// (set) Token: 0x06001497 RID: 5271 RVA: 0x0004CA51 File Offset: 0x0004AC51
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

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x0004CA68 File Offset: 0x0004AC68
		// (set) Token: 0x06001499 RID: 5273 RVA: 0x0004CA85 File Offset: 0x0004AC85
		[Bindable(true)]
		[XmlAttribute("TgKbKbTt")]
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

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x0004CA98 File Offset: 0x0004AC98
		// (set) Token: 0x0600149B RID: 5275 RVA: 0x0004CAB5 File Offset: 0x0004ACB5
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

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x0004CACC File Offset: 0x0004ACCC
		// (set) Token: 0x0600149D RID: 5277 RVA: 0x0004CAE9 File Offset: 0x0004ACE9
		[XmlAttribute("TgKbKbLb")]
		[Bindable(true)]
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

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x0004CB00 File Offset: 0x0004AD00
		// (set) Token: 0x0600149F RID: 5279 RVA: 0x0004CB1D File Offset: 0x0004AD1D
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

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x0004CB34 File Offset: 0x0004AD34
		// (set) Token: 0x060014A1 RID: 5281 RVA: 0x0004CB51 File Offset: 0x0004AD51
		[XmlAttribute("TgKbKbLll")]
		[Bindable(true)]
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

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x0004CB68 File Offset: 0x0004AD68
		// (set) Token: 0x060014A3 RID: 5283 RVA: 0x0004CB85 File Offset: 0x0004AD85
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

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x0004CB9C File Offset: 0x0004AD9C
		// (set) Token: 0x060014A5 RID: 5285 RVA: 0x0004CBB9 File Offset: 0x0004ADB9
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

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060014A6 RID: 5286 RVA: 0x0004CBD0 File Offset: 0x0004ADD0
		// (set) Token: 0x060014A7 RID: 5287 RVA: 0x0004CBED File Offset: 0x0004ADED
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

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060014A8 RID: 5288 RVA: 0x0004CC04 File Offset: 0x0004AE04
		// (set) Token: 0x060014A9 RID: 5289 RVA: 0x0004CC21 File Offset: 0x0004AE21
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

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060014AA RID: 5290 RVA: 0x0004CC38 File Offset: 0x0004AE38
		// (set) Token: 0x060014AB RID: 5291 RVA: 0x0004CC55 File Offset: 0x0004AE55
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

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x0004CC6C File Offset: 0x0004AE6C
		// (set) Token: 0x060014AD RID: 5293 RVA: 0x0004CC89 File Offset: 0x0004AE89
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

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x0004CCA0 File Offset: 0x0004AEA0
		// (set) Token: 0x060014AF RID: 5295 RVA: 0x0004CCBD File Offset: 0x0004AEBD
		[XmlAttribute("TgKbKbTtttp")]
		[Bindable(true)]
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

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0004CCD4 File Offset: 0x0004AED4
		// (set) Token: 0x060014B1 RID: 5297 RVA: 0x0004CCF1 File Offset: 0x0004AEF1
		[Bindable(true)]
		[XmlAttribute("TgKbKbTtttt")]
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

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x0004CD08 File Offset: 0x0004AF08
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x0004CD25 File Offset: 0x0004AF25
		[Bindable(true)]
		[XmlAttribute("TgKbKbTtltp")]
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

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x0004CD3C File Offset: 0x0004AF3C
		// (set) Token: 0x060014B5 RID: 5301 RVA: 0x0004CD59 File Offset: 0x0004AF59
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

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x0004CD70 File Offset: 0x0004AF70
		// (set) Token: 0x060014B7 RID: 5303 RVA: 0x0004CD8D File Offset: 0x0004AF8D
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

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0004CDA0 File Offset: 0x0004AFA0
		// (set) Token: 0x060014B9 RID: 5305 RVA: 0x0004CDBD File Offset: 0x0004AFBD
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

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x0004CDD0 File Offset: 0x0004AFD0
		// (set) Token: 0x060014BB RID: 5307 RVA: 0x0004CDED File Offset: 0x0004AFED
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

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x0004CE00 File Offset: 0x0004B000
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x0004CE1D File Offset: 0x0004B01D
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

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x0004CE30 File Offset: 0x0004B030
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x0004CE4D File Offset: 0x0004B04D
		[XmlAttribute("TgKbKbHh")]
		[Bindable(true)]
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

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x0004CE60 File Offset: 0x0004B060
		// (set) Token: 0x060014C1 RID: 5313 RVA: 0x0004CE7D File Offset: 0x0004B07D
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

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x0004CE90 File Offset: 0x0004B090
		// (set) Token: 0x060014C3 RID: 5315 RVA: 0x0004CEAD File Offset: 0x0004B0AD
		[Bindable(true)]
		[XmlAttribute("TgKbKbCdbd")]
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

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x0004CEC0 File Offset: 0x0004B0C0
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x0004CEDD File Offset: 0x0004B0DD
		[Bindable(true)]
		[XmlAttribute("TgKbKbDxl")]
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

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x0004CEF0 File Offset: 0x0004B0F0
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x0004CF0D File Offset: 0x0004B10D
		[Bindable(true)]
		[XmlAttribute("TgKbKbCdrv")]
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

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x0004CF20 File Offset: 0x0004B120
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x0004CF3D File Offset: 0x0004B13D
		[XmlAttribute("TgKbKbTungay")]
		[Bindable(true)]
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

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x0004CF54 File Offset: 0x0004B154
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x0004CF71 File Offset: 0x0004B171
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

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x0004CF88 File Offset: 0x0004B188
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x0004CFA5 File Offset: 0x0004B1A5
		[Bindable(true)]
		[XmlAttribute("TgKbKbMach")]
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

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x0004CFB8 File Offset: 0x0004B1B8
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x0004CFD5 File Offset: 0x0004B1D5
		[XmlAttribute("TgKbKbNhietdo")]
		[Bindable(true)]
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

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x0004CFE8 File Offset: 0x0004B1E8
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x0004D005 File Offset: 0x0004B205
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

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x0004D018 File Offset: 0x0004B218
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x0004D035 File Offset: 0x0004B235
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

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x0004D048 File Offset: 0x0004B248
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x0004D065 File Offset: 0x0004B265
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

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x0004D078 File Offset: 0x0004B278
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x0004D095 File Offset: 0x0004B295
		[XmlAttribute("TgKbKbChieucao")]
		[Bindable(true)]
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

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x0004D0A8 File Offset: 0x0004B2A8
		// (set) Token: 0x060014D9 RID: 5337 RVA: 0x0004D0C5 File Offset: 0x0004B2C5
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

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x0004D0D8 File Offset: 0x0004B2D8
		// (set) Token: 0x060014DB RID: 5339 RVA: 0x0004D0F5 File Offset: 0x0004B2F5
		[Bindable(true)]
		[XmlAttribute("InPhieuLog")]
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

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x0004D10C File Offset: 0x0004B30C
		// (set) Token: 0x060014DD RID: 5341 RVA: 0x0004D129 File Offset: 0x0004B329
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

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x0004D140 File Offset: 0x0004B340
		// (set) Token: 0x060014DF RID: 5343 RVA: 0x0004D15D File Offset: 0x0004B35D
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

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x0004D170 File Offset: 0x0004B370
		// (set) Token: 0x060014E1 RID: 5345 RVA: 0x0004D18D File Offset: 0x0004B38D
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

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x0004D1A4 File Offset: 0x0004B3A4
		// (set) Token: 0x060014E3 RID: 5347 RVA: 0x0004D1C1 File Offset: 0x0004B3C1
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

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x0004D1D8 File Offset: 0x0004B3D8
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x0004D1F5 File Offset: 0x0004B3F5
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

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x0004D20C File Offset: 0x0004B40C
		// (set) Token: 0x060014E7 RID: 5351 RVA: 0x0004D229 File Offset: 0x0004B429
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

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060014E8 RID: 5352 RVA: 0x0004D23C File Offset: 0x0004B43C
		// (set) Token: 0x060014E9 RID: 5353 RVA: 0x0004D259 File Offset: 0x0004B459
		[XmlAttribute("BatLdvv")]
		[Bindable(true)]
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

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x0004D26C File Offset: 0x0004B46C
		// (set) Token: 0x060014EB RID: 5355 RVA: 0x0004D289 File Offset: 0x0004B489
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

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x0004D29C File Offset: 0x0004B49C
		// (set) Token: 0x060014ED RID: 5357 RVA: 0x0004D2B9 File Offset: 0x0004B4B9
		[XmlAttribute("BatHbBt")]
		[Bindable(true)]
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

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x0004D2CC File Offset: 0x0004B4CC
		// (set) Token: 0x060014EF RID: 5359 RVA: 0x0004D2E9 File Offset: 0x0004B4E9
		[XmlAttribute("BatHbGd")]
		[Bindable(true)]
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

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060014F0 RID: 5360 RVA: 0x0004D2FC File Offset: 0x0004B4FC
		// (set) Token: 0x060014F1 RID: 5361 RVA: 0x0004D319 File Offset: 0x0004B519
		[Bindable(true)]
		[XmlAttribute("BatKbTt")]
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

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x0004D32C File Offset: 0x0004B52C
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x0004D349 File Offset: 0x0004B549
		[XmlAttribute("BatKbCbp")]
		[Bindable(true)]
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

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x0004D35C File Offset: 0x0004B55C
		// (set) Token: 0x060014F5 RID: 5365 RVA: 0x0004D379 File Offset: 0x0004B579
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

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x0004D38C File Offset: 0x0004B58C
		// (set) Token: 0x060014F7 RID: 5367 RVA: 0x0004D3A9 File Offset: 0x0004B5A9
		[Bindable(true)]
		[XmlAttribute("BatKbCdbd")]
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

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x0004D3BC File Offset: 0x0004B5BC
		// (set) Token: 0x060014F9 RID: 5369 RVA: 0x0004D3D9 File Offset: 0x0004B5D9
		[Bindable(true)]
		[XmlAttribute("BatKbDxl")]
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

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x0004D3EC File Offset: 0x0004B5EC
		// (set) Token: 0x060014FB RID: 5371 RVA: 0x0004D409 File Offset: 0x0004B609
		[XmlAttribute("BatKbCdrv")]
		[Bindable(true)]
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

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x0004D41C File Offset: 0x0004B61C
		// (set) Token: 0x060014FD RID: 5373 RVA: 0x0004D439 File Offset: 0x0004B639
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

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x0004D44C File Offset: 0x0004B64C
		// (set) Token: 0x060014FF RID: 5375 RVA: 0x0004D469 File Offset: 0x0004B669
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x0004D480 File Offset: 0x0004B680
		// (set) Token: 0x06001501 RID: 5377 RVA: 0x0004D49D File Offset: 0x0004B69D
		[Bindable(true)]
		[XmlAttribute("NgayKham")]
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

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x0004D4B4 File Offset: 0x0004B6B4
		// (set) Token: 0x06001503 RID: 5379 RVA: 0x0004D4D1 File Offset: 0x0004B6D1
		[Bindable(true)]
		[XmlAttribute("LastActionName")]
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

		// Token: 0x06001504 RID: 5380 RVA: 0x0004D4E4 File Offset: 0x0004B6E4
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

		// Token: 0x06001505 RID: 5381 RVA: 0x0004DBD8 File Offset: 0x0004BDD8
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

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001506 RID: 5382 RVA: 0x0004E2E0 File Offset: 0x0004C4E0
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[0];
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x0004E304 File Offset: 0x0004C504
		public static TableSchema.TableColumn SoBenhAnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[1];
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x0004E328 File Offset: 0x0004C528
		public static TableSchema.TableColumn LoaiBaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[2];
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x0004E34C File Offset: 0x0004C54C
		public static TableSchema.TableColumn IdBnhanColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[3];
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x0004E370 File Offset: 0x0004C570
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[4];
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x0004E394 File Offset: 0x0004C594
		public static TableSchema.TableColumn NgaySinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[5];
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x0600150C RID: 5388 RVA: 0x0004E3B8 File Offset: 0x0004C5B8
		public static TableSchema.TableColumn ThangSinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[6];
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x0004E3DC File Offset: 0x0004C5DC
		public static TableSchema.TableColumn DanTocColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[7];
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x0004E400 File Offset: 0x0004C600
		public static TableSchema.TableColumn NoiLamviecColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[8];
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x0004E424 File Offset: 0x0004C624
		public static TableSchema.TableColumn ThongtinLheColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[9];
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x0004E448 File Offset: 0x0004C648
		public static TableSchema.TableColumn DthoaiLheColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[10];
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x0004E46C File Offset: 0x0004C66C
		public static TableSchema.TableColumn CdoanGioithieuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[11];
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x0004E490 File Offset: 0x0004C690
		public static TableSchema.TableColumn YTeColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[12];
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001513 RID: 5395 RVA: 0x0004E4B4 File Offset: 0x0004C6B4
		public static TableSchema.TableColumn LdoVaovienMmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[13];
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x0004E4D8 File Offset: 0x0004C6D8
		public static TableSchema.TableColumn LdoVaovienGscColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[14];
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x0004E4FC File Offset: 0x0004C6FC
		public static TableSchema.TableColumn LdoVaovienKndnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[15];
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x0004E520 File Offset: 0x0004C720
		public static TableSchema.TableColumn LdoVaovienGtlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[16];
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x0004E544 File Offset: 0x0004C744
		public static TableSchema.TableColumn LdoVaovienKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[17];
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x0004E568 File Offset: 0x0004C768
		public static TableSchema.TableColumn HbNamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[18];
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x0004E58C File Offset: 0x0004C78C
		public static TableSchema.TableColumn HbNoiCdoanColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[19];
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x0600151A RID: 5402 RVA: 0x0004E5B0 File Offset: 0x0004C7B0
		public static TableSchema.TableColumn HbDieuTriColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[20];
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x0600151B RID: 5403 RVA: 0x0004E5D4 File Offset: 0x0004C7D4
		public static TableSchema.TableColumn HbTiemInsulinColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[21];
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x0600151C RID: 5404 RVA: 0x0004E5F8 File Offset: 0x0004C7F8
		public static TableSchema.TableColumn HbInsulin1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[22];
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x0004E61C File Offset: 0x0004C81C
		public static TableSchema.TableColumn HbInsulin2Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[23];
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x0600151E RID: 5406 RVA: 0x0004E640 File Offset: 0x0004C840
		public static TableSchema.TableColumn HbThuochaDuonghuyetColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[24];
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x0004E664 File Offset: 0x0004C864
		public static TableSchema.TableColumn HbHaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[25];
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x0004E688 File Offset: 0x0004C888
		public static TableSchema.TableColumn HbRllpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[26];
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x0004E6AC File Offset: 0x0004C8AC
		public static TableSchema.TableColumn HbThuocChongdongColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[27];
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001522 RID: 5410 RVA: 0x0004E6D0 File Offset: 0x0004C8D0
		public static TableSchema.TableColumn HtaiMmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[28];
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x0004E6F4 File Offset: 0x0004C8F4
		public static TableSchema.TableColumn HtaiGayscColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[29];
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001524 RID: 5412 RVA: 0x0004E718 File Offset: 0x0004C918
		public static TableSchema.TableColumn HtaiKgDauColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[30];
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x0004E73C File Offset: 0x0004C93C
		public static TableSchema.TableColumn HtaiKgSauColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[31];
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001526 RID: 5414 RVA: 0x0004E760 File Offset: 0x0004C960
		public static TableSchema.TableColumn HtaiKhatnhieuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[32];
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x0004E784 File Offset: 0x0004C984
		public static TableSchema.TableColumn HtaiUongColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[33];
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001528 RID: 5416 RVA: 0x0004E7A8 File Offset: 0x0004C9A8
		public static TableSchema.TableColumn HtaiDainhieuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[34];
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x0004E7CC File Offset: 0x0004C9CC
		public static TableSchema.TableColumn HtaiDaiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[35];
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x0004E7F0 File Offset: 0x0004C9F0
		public static TableSchema.TableColumn HtaiGiamtlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[36];
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x0004E814 File Offset: 0x0004CA14
		public static TableSchema.TableColumn HtaiKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[37];
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x0004E838 File Offset: 0x0004CA38
		public static TableSchema.TableColumn TsbBtChuaphathienColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[38];
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x0004E85C File Offset: 0x0004CA5C
		public static TableSchema.TableColumn TsbBtNhoimaucotimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[39];
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x0004E880 File Offset: 0x0004CA80
		public static TableSchema.TableColumn TsbBtNamNmctColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[40];
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x0004E8A4 File Offset: 0x0004CAA4
		public static TableSchema.TableColumn TsbBtTbmnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[41];
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x0004E8C8 File Offset: 0x0004CAC8
		public static TableSchema.TableColumn TsbBtNamTbmnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[42];
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x0004E8EC File Offset: 0x0004CAEC
		public static TableSchema.TableColumn TsbHaNamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[43];
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x0004E910 File Offset: 0x0004CB10
		public static TableSchema.TableColumn TsbHaMaxColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[44];
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x0004E934 File Offset: 0x0004CB34
		public static TableSchema.TableColumn TsbBtCON4000Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[45];
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x0004E958 File Offset: 0x0004CB58
		public static TableSchema.TableColumn TsbBtKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[46];
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x0004E97C File Offset: 0x0004CB7C
		public static TableSchema.TableColumn TsgdDtdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[47];
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001536 RID: 5430 RVA: 0x0004E9A0 File Offset: 0x0004CBA0
		public static TableSchema.TableColumn TsgdTanghuyetapColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[48];
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x0004E9C4 File Offset: 0x0004CBC4
		public static TableSchema.TableColumn TsgdNhoimaucotimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[49];
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001538 RID: 5432 RVA: 0x0004E9E8 File Offset: 0x0004CBE8
		public static TableSchema.TableColumn TsgdKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[50];
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x0004EA0C File Offset: 0x0004CC0C
		public static TableSchema.TableColumn KcbMatnuocColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[51];
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600153A RID: 5434 RVA: 0x0004EA30 File Offset: 0x0004CC30
		public static TableSchema.TableColumn KcbXuathuyetColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[52];
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x0004EA54 File Offset: 0x0004CC54
		public static TableSchema.TableColumn KcbPhuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[53];
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600153C RID: 5436 RVA: 0x0004EA78 File Offset: 0x0004CC78
		public static TableSchema.TableColumn KcbToanthanKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[54];
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x0004EA9C File Offset: 0x0004CC9C
		public static TableSchema.TableColumn KcbNhiptimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[55];
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x0004EAC0 File Offset: 0x0004CCC0
		public static TableSchema.TableColumn KcbTthaiNhiptimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[56];
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x0600153F RID: 5439 RVA: 0x0004EAE4 File Offset: 0x0004CCE4
		public static TableSchema.TableColumn KcbTiengtimColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[57];
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001540 RID: 5440 RVA: 0x0004EB08 File Offset: 0x0004CD08
		public static TableSchema.TableColumn KcbHohapColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[58];
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001541 RID: 5441 RVA: 0x0004EB2C File Offset: 0x0004CD2C
		public static TableSchema.TableColumn KcbBungColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[59];
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x0004EB50 File Offset: 0x0004CD50
		public static TableSchema.TableColumn KcbChanphaiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[60];
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x0004EB74 File Offset: 0x0004CD74
		public static TableSchema.TableColumn KcbChanphaiKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[61];
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001544 RID: 5444 RVA: 0x0004EB98 File Offset: 0x0004CD98
		public static TableSchema.TableColumn KcbChantraiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[62];
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x0004EBBC File Offset: 0x0004CDBC
		public static TableSchema.TableColumn KcbChantraiKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[63];
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x0004EBE0 File Offset: 0x0004CDE0
		public static TableSchema.TableColumn KcbMatphaiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[64];
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x0004EC04 File Offset: 0x0004CE04
		public static TableSchema.TableColumn KcbMattraiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[65];
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x0004EC28 File Offset: 0x0004CE28
		public static TableSchema.TableColumn KcbRanghammatColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[66];
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x0004EC4C File Offset: 0x0004CE4C
		public static TableSchema.TableColumn KcbTkinhKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[67];
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x0004EC70 File Offset: 0x0004CE70
		public static TableSchema.TableColumn KcbMachColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[68];
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x0600154B RID: 5451 RVA: 0x0004EC94 File Offset: 0x0004CE94
		public static TableSchema.TableColumn KcbNhietdoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[69];
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x0004ECB8 File Offset: 0x0004CEB8
		public static TableSchema.TableColumn KcbHuyetap1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[70];
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x0600154D RID: 5453 RVA: 0x0004ECDC File Offset: 0x0004CEDC
		public static TableSchema.TableColumn KcbHuyetap2Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[71];
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x0004ED00 File Offset: 0x0004CF00
		public static TableSchema.TableColumn KcbNhipthoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[72];
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x0004ED24 File Offset: 0x0004CF24
		public static TableSchema.TableColumn KcbCannangColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[73];
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x0004ED48 File Offset: 0x0004CF48
		public static TableSchema.TableColumn KcbChieucaoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[74];
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x0004ED6C File Offset: 0x0004CF6C
		public static TableSchema.TableColumn KcbBmiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[75];
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x0004ED90 File Offset: 0x0004CF90
		public static TableSchema.TableColumn KcbTomtatClsChinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[76];
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0004EDB4 File Offset: 0x0004CFB4
		public static TableSchema.TableColumn KcbCdoanBdauColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[77];
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x0004EDD8 File Offset: 0x0004CFD8
		public static TableSchema.TableColumn KcbDaXlyColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[78];
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x0004EDFC File Offset: 0x0004CFFC
		public static TableSchema.TableColumn KcbCdoanRavienColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[79];
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x0004EE20 File Offset: 0x0004D020
		public static TableSchema.TableColumn KcbDtriTungayColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[80];
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x0004EE44 File Offset: 0x0004D044
		public static TableSchema.TableColumn KcbDtriDenngayColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[81];
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x0004EE68 File Offset: 0x0004D068
		public static TableSchema.TableColumn TkbaQtrinhBenhlyDbienClsColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[82];
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06001559 RID: 5465 RVA: 0x0004EE8C File Offset: 0x0004D08C
		public static TableSchema.TableColumn TkbaPphapDtriColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[83];
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x0004EEB0 File Offset: 0x0004D0B0
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[84];
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x0004EED4 File Offset: 0x0004D0D4
		public static TableSchema.TableColumn NamSinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[85];
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x0004EEF8 File Offset: 0x0004D0F8
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[86];
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x0004EF1C File Offset: 0x0004D11C
		public static TableSchema.TableColumn DoiTuongColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[87];
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x0004EF40 File Offset: 0x0004D140
		public static TableSchema.TableColumn SoBhytColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[88];
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x0600155F RID: 5471 RVA: 0x0004EF64 File Offset: 0x0004D164
		public static TableSchema.TableColumn IcdBenhChnhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[89];
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x0004EF88 File Offset: 0x0004D188
		public static TableSchema.TableColumn TenBenhChinhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[90];
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x0004EFAC File Offset: 0x0004D1AC
		public static TableSchema.TableColumn IcdBenhPhuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[91];
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x0004EFD0 File Offset: 0x0004D1D0
		public static TableSchema.TableColumn TenBenhPhuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[92];
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x0004EFF4 File Offset: 0x0004D1F4
		public static TableSchema.TableColumn TkbaTomtatKqClsColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[93];
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x0004F018 File Offset: 0x0004D218
		public static TableSchema.TableColumn TkbaTtRavienColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[94];
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x0004F03C File Offset: 0x0004D23C
		public static TableSchema.TableColumn TkbaHuongTtTieptheoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[95];
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001566 RID: 5478 RVA: 0x0004F060 File Offset: 0x0004D260
		public static TableSchema.TableColumn TgLlvvMmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[96];
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x0004F084 File Offset: 0x0004D284
		public static TableSchema.TableColumn TgLdvvGscColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[97];
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x0004F0A8 File Offset: 0x0004D2A8
		public static TableSchema.TableColumn TgLdvvRctColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[98];
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x0004F0CC File Offset: 0x0004D2CC
		public static TableSchema.TableColumn TgLdvvCtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[99];
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x0004F0F0 File Offset: 0x0004D2F0
		public static TableSchema.TableColumn TgLdvvMlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[100];
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x0600156B RID: 5483 RVA: 0x0004F114 File Offset: 0x0004D314
		public static TableSchema.TableColumn TgLdvvKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[101];
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x0004F138 File Offset: 0x0004D338
		public static TableSchema.TableColumn TgLdvvKHAC1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[102];
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x0600156D RID: 5485 RVA: 0x0004F15C File Offset: 0x0004D35C
		public static TableSchema.TableColumn TgHbQtblChandoanColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[103];
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x0600156E RID: 5486 RVA: 0x0004F180 File Offset: 0x0004D380
		public static TableSchema.TableColumn TgHbQtblNamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[104];
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x0600156F RID: 5487 RVA: 0x0004F1A4 File Offset: 0x0004D3A4
		public static TableSchema.TableColumn TgHbQtblNoiChanDoanColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[105];
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x0004F1C8 File Offset: 0x0004D3C8
		public static TableSchema.TableColumn TgHbQtblDieutriDeuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[106];
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001571 RID: 5489 RVA: 0x0004F1EC File Offset: 0x0004D3EC
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[107];
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x0004F210 File Offset: 0x0004D410
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI2Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[108];
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x0004F234 File Offset: 0x0004D434
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI3Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[109];
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x0004F258 File Offset: 0x0004D458
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI4Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[110];
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x0004F27C File Offset: 0x0004D47C
		public static TableSchema.TableColumn TgHbQtblThuocDIEUTRI5Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[111];
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x0004F2A0 File Offset: 0x0004D4A0
		public static TableSchema.TableColumn TgHbHtMmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[112];
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x0004F2C4 File Offset: 0x0004D4C4
		public static TableSchema.TableColumn TgHbHtGscColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[113];
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x0004F2E8 File Offset: 0x0004D4E8
		public static TableSchema.TableColumn TgHbHtKgdauColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[114];
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0004F30C File Offset: 0x0004D50C
		public static TableSchema.TableColumn TgHbHtKgcuoiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[115];
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x0004F330 File Offset: 0x0004D530
		public static TableSchema.TableColumn TgHbHtRctColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[116];
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x0004F354 File Offset: 0x0004D554
		public static TableSchema.TableColumn TgHbHtVtgtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[117];
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x0004F378 File Offset: 0x0004D578
		public static TableSchema.TableColumn TgHbHtMlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[118];
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x0004F39C File Offset: 0x0004D59C
		public static TableSchema.TableColumn TgHbHtNnbColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[119];
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x0004F3C0 File Offset: 0x0004D5C0
		public static TableSchema.TableColumn TgHbHtRlthColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[120];
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x0004F3E4 File Offset: 0x0004D5E4
		public static TableSchema.TableColumn TgHbHtTcpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[121];
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x0004F408 File Offset: 0x0004D608
		public static TableSchema.TableColumn TgHbHtSldnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[122];
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x0004F42C File Offset: 0x0004D62C
		public static TableSchema.TableColumn TgHbHtKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[123];
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x0004F450 File Offset: 0x0004D650
		public static TableSchema.TableColumn TgHbTsbHpqColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[124];
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x0004F474 File Offset: 0x0004D674
		public static TableSchema.TableColumn TgHbTsbBlddColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[125];
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x0004F498 File Offset: 0x0004D698
		public static TableSchema.TableColumn TgHbTsbKnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[126];
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x0004F4BC File Offset: 0x0004D6BC
		public static TableSchema.TableColumn TgHbTsbKhacColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[127];
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0004F4E0 File Offset: 0x0004D6E0
		public static TableSchema.TableColumn TgHbTsbBasedowColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[128];
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x0004F508 File Offset: 0x0004D708
		public static TableSchema.TableColumn TgHbTsbBcColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[129];
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x0004F530 File Offset: 0x0004D730
		public static TableSchema.TableColumn TgHbTsbKHAC1Column
		{
			get
			{
				return KcbBenhAn.Schema.Columns[130];
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x0004F558 File Offset: 0x0004D758
		public static TableSchema.TableColumn TgKbKbDnaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[131];
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x0004F580 File Offset: 0x0004D780
		public static TableSchema.TableColumn TgKbKbCmmvColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[132];
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x0600158B RID: 5515 RVA: 0x0004F5A8 File Offset: 0x0004D7A8
		public static TableSchema.TableColumn TgKbKbTrColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[133];
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x0004F5D0 File Offset: 0x0004D7D0
		public static TableSchema.TableColumn TgKbKbNtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[134];
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x0600158D RID: 5517 RVA: 0x0004F5F8 File Offset: 0x0004D7F8
		public static TableSchema.TableColumn TgKbKbNtDeuColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[135];
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x0004F620 File Offset: 0x0004D820
		public static TableSchema.TableColumn TgKbKbTtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[136];
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x0600158F RID: 5519 RVA: 0x0004F648 File Offset: 0x0004D848
		public static TableSchema.TableColumn TgKbKbLaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[137];
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x0004F670 File Offset: 0x0004D870
		public static TableSchema.TableColumn TgKbKbLbColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[138];
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001591 RID: 5521 RVA: 0x0004F698 File Offset: 0x0004D898
		public static TableSchema.TableColumn TgKbKbLlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[139];
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x0004F6C0 File Offset: 0x0004D8C0
		public static TableSchema.TableColumn TgKbKbLllColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[140];
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001593 RID: 5523 RVA: 0x0004F6E8 File Offset: 0x0004D8E8
		public static TableSchema.TableColumn TgKbKbMdmColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[141];
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001594 RID: 5524 RVA: 0x0004F710 File Offset: 0x0004D910
		public static TableSchema.TableColumn TgKbKbMdcColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[142];
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001595 RID: 5525 RVA: 0x0004F738 File Offset: 0x0004D938
		public static TableSchema.TableColumn TgKbKbBltColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[143];
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001596 RID: 5526 RVA: 0x0004F760 File Offset: 0x0004D960
		public static TableSchema.TableColumn TgKbKbBntpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[144];
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001597 RID: 5527 RVA: 0x0004F788 File Offset: 0x0004D988
		public static TableSchema.TableColumn TgKbKbBnttColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[145];
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x0004F7B0 File Offset: 0x0004D9B0
		public static TableSchema.TableColumn TgKbKbBN2TColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[146];
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x0004F7D8 File Offset: 0x0004D9D8
		public static TableSchema.TableColumn TgKbKbTtttpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[147];
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x0004F800 File Offset: 0x0004DA00
		public static TableSchema.TableColumn TgKbKbTttttColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[148];
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x0600159B RID: 5531 RVA: 0x0004F828 File Offset: 0x0004DA28
		public static TableSchema.TableColumn TgKbKbTtltpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[149];
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x0600159C RID: 5532 RVA: 0x0004F850 File Offset: 0x0004DA50
		public static TableSchema.TableColumn TgKbKbTtlttColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[150];
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x0600159D RID: 5533 RVA: 0x0004F878 File Offset: 0x0004DA78
		public static TableSchema.TableColumn TgKbKbMpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[151];
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x0004F8A0 File Offset: 0x0004DAA0
		public static TableSchema.TableColumn TgKbKbMtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[152];
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x0004F8C8 File Offset: 0x0004DAC8
		public static TableSchema.TableColumn TgKbKbBColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[153];
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x0004F8F0 File Offset: 0x0004DAF0
		public static TableSchema.TableColumn TgKbKbTkColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[154];
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x0004F918 File Offset: 0x0004DB18
		public static TableSchema.TableColumn TgKbKbHhColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[155];
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060015A2 RID: 5538 RVA: 0x0004F940 File Offset: 0x0004DB40
		public static TableSchema.TableColumn TgKbKbTtkqcksColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[156];
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x0004F968 File Offset: 0x0004DB68
		public static TableSchema.TableColumn TgKbKbCdbdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[157];
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x0004F990 File Offset: 0x0004DB90
		public static TableSchema.TableColumn TgKbKbDxlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[158];
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x0004F9B8 File Offset: 0x0004DBB8
		public static TableSchema.TableColumn TgKbKbCdrvColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[159];
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x0004F9E0 File Offset: 0x0004DBE0
		public static TableSchema.TableColumn TgKbKbTungayColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[160];
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0004FA08 File Offset: 0x0004DC08
		public static TableSchema.TableColumn TgKbKbDenngayColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[161];
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x0004FA30 File Offset: 0x0004DC30
		public static TableSchema.TableColumn TgKbKbMachColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[162];
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x0004FA58 File Offset: 0x0004DC58
		public static TableSchema.TableColumn TgKbKbNhietdoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[163];
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x0004FA80 File Offset: 0x0004DC80
		public static TableSchema.TableColumn TgKbKbHuyetapColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[164];
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x0004FAA8 File Offset: 0x0004DCA8
		public static TableSchema.TableColumn TgKbKbNhipthoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[165];
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060015AC RID: 5548 RVA: 0x0004FAD0 File Offset: 0x0004DCD0
		public static TableSchema.TableColumn TgKbKbCannangColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[166];
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060015AD RID: 5549 RVA: 0x0004FAF8 File Offset: 0x0004DCF8
		public static TableSchema.TableColumn TgKbKbChieucaoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[167];
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x0004FB20 File Offset: 0x0004DD20
		public static TableSchema.TableColumn TgKbKbBmiColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[168];
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060015AF RID: 5551 RVA: 0x0004FB48 File Offset: 0x0004DD48
		public static TableSchema.TableColumn InPhieuLogColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[169];
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x0004FB70 File Offset: 0x0004DD70
		public static TableSchema.TableColumn NgayInColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[170];
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060015B1 RID: 5553 RVA: 0x0004FB98 File Offset: 0x0004DD98
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[171];
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x0004FBC0 File Offset: 0x0004DDC0
		public static TableSchema.TableColumn LoaiBenhAnColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[172];
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060015B3 RID: 5555 RVA: 0x0004FBE8 File Offset: 0x0004DDE8
		public static TableSchema.TableColumn BaLogColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[173];
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x0004FC10 File Offset: 0x0004DE10
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[174];
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x0004FC38 File Offset: 0x0004DE38
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[175];
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x0004FC60 File Offset: 0x0004DE60
		public static TableSchema.TableColumn BatLdvvColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[176];
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0004FC88 File Offset: 0x0004DE88
		public static TableSchema.TableColumn BatBhQtblColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[177];
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x0004FCB0 File Offset: 0x0004DEB0
		public static TableSchema.TableColumn BatHbBtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[178];
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x0004FCD8 File Offset: 0x0004DED8
		public static TableSchema.TableColumn BatHbGdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[179];
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x0004FD00 File Offset: 0x0004DF00
		public static TableSchema.TableColumn BatKbTtColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[180];
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x0004FD28 File Offset: 0x0004DF28
		public static TableSchema.TableColumn BatKbCbpColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[181];
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x0004FD50 File Offset: 0x0004DF50
		public static TableSchema.TableColumn BatKbKqclsColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[182];
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x0004FD78 File Offset: 0x0004DF78
		public static TableSchema.TableColumn BatKbCdbdColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[183];
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x0004FDA0 File Offset: 0x0004DFA0
		public static TableSchema.TableColumn BatKbDxlColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[184];
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060015BF RID: 5567 RVA: 0x0004FDC8 File Offset: 0x0004DFC8
		public static TableSchema.TableColumn BatKbCdrvColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[185];
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x0004FDF0 File Offset: 0x0004DFF0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[186];
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060015C1 RID: 5569 RVA: 0x0004FE18 File Offset: 0x0004E018
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[187];
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x0004FE40 File Offset: 0x0004E040
		public static TableSchema.TableColumn NgayKhamColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[188];
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x060015C3 RID: 5571 RVA: 0x0004FE68 File Offset: 0x0004E068
		public static TableSchema.TableColumn LastActionNameColumn
		{
			get
			{
				return KcbBenhAn.Schema.Columns[189];
			}
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x0004FE90 File Offset: 0x0004E090
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x0004FEA8 File Offset: 0x0004E0A8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x0004FEC0 File Offset: 0x0004E0C0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x0004FEC8 File Offset: 0x0004E0C8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x0004FED1 File Offset: 0x0004E0D1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x0004FEDA File Offset: 0x0004E0DA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x0004FEE4 File Offset: 0x0004E0E4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x0004FEFC File Offset: 0x0004E0FC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x0004FF14 File Offset: 0x0004E114
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x0004FF2C File Offset: 0x0004E12C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x0004FF44 File Offset: 0x0004E144
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x0004FF5C File Offset: 0x0004E15C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x0004FF73 File Offset: 0x0004E173
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x0004FF7B File Offset: 0x0004E17B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x0004FF83 File Offset: 0x0004E183
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x0004FF8C File Offset: 0x0004E18C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x0004FFA4 File Offset: 0x0004E1A4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x0004FFBC File Offset: 0x0004E1BC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x0004FFD4 File Offset: 0x0004E1D4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x0004FFEB File Offset: 0x0004E1EB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x0004FFF8 File Offset: 0x0004E1F8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x00050010 File Offset: 0x0004E210
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x00050028 File Offset: 0x0004E228
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x00050040 File Offset: 0x0004E240
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x00050058 File Offset: 0x0004E258
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x00050070 File Offset: 0x0004E270
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x0005007C File Offset: 0x0004E27C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x00050093 File Offset: 0x0004E293
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x0005009C File Offset: 0x0004E29C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x000500A8 File Offset: 0x0004E2A8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x000500BF File Offset: 0x0004E2BF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x000500C7 File Offset: 0x0004E2C7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x000500CF File Offset: 0x0004E2CF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x000500D8 File Offset: 0x0004E2D8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x000500EF File Offset: 0x0004E2EF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x000500F8 File Offset: 0x0004E2F8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x0005010F File Offset: 0x0004E30F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00050118 File Offset: 0x0004E318
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x00050130 File Offset: 0x0004E330
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x00050148 File Offset: 0x0004E348
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000B0 RID: 176
		public struct Columns
		{
			// Token: 0x0400040C RID: 1036
			public static string Id = "ID";

			// Token: 0x0400040D RID: 1037
			public static string SoBenhAn = "SO_BENH_AN";

			// Token: 0x0400040E RID: 1038
			public static string LoaiBa = "LOAI_BA";

			// Token: 0x0400040F RID: 1039
			public static string IdBnhan = "ID_BNHAN";

			// Token: 0x04000410 RID: 1040
			public static string MaLuotkham = "MA_LUOTKHAM";

			// Token: 0x04000411 RID: 1041
			public static string NgaySinh = "NGAY_SINH";

			// Token: 0x04000412 RID: 1042
			public static string ThangSinh = "THANG_SINH";

			// Token: 0x04000413 RID: 1043
			public static string DanToc = "DAN_TOC";

			// Token: 0x04000414 RID: 1044
			public static string NoiLamviec = "NOI_LAMVIEC";

			// Token: 0x04000415 RID: 1045
			public static string ThongtinLhe = "THONGTIN_LHE";

			// Token: 0x04000416 RID: 1046
			public static string DthoaiLhe = "DTHOAI_LHE";

			// Token: 0x04000417 RID: 1047
			public static string CdoanGioithieu = "CDOAN_GIOITHIEU";

			// Token: 0x04000418 RID: 1048
			public static string YTe = "Y_TE";

			// Token: 0x04000419 RID: 1049
			public static string LdoVaovienMm = "LDO_VAOVIEN_MM";

			// Token: 0x0400041A RID: 1050
			public static string LdoVaovienGsc = "LDO_VAOVIEN_GSC";

			// Token: 0x0400041B RID: 1051
			public static string LdoVaovienKndn = "LDO_VAOVIEN_KNDN";

			// Token: 0x0400041C RID: 1052
			public static string LdoVaovienGtl = "LDO_VAOVIEN_GTL";

			// Token: 0x0400041D RID: 1053
			public static string LdoVaovienKhac = "LDO_VAOVIEN_KHAC";

			// Token: 0x0400041E RID: 1054
			public static string HbNam = "HB_NAM";

			// Token: 0x0400041F RID: 1055
			public static string HbNoiCdoan = "HB_NOI_CDOAN";

			// Token: 0x04000420 RID: 1056
			public static string HbDieuTri = "HB_DIEU_TRI";

			// Token: 0x04000421 RID: 1057
			public static string HbTiemInsulin = "HB_TIEM_INSULIN";

			// Token: 0x04000422 RID: 1058
			public static string HbInsulin1 = "HB_INSULIN_1";

			// Token: 0x04000423 RID: 1059
			public static string HbInsulin2 = "HB_INSULIN_2";

			// Token: 0x04000424 RID: 1060
			public static string HbThuochaDuonghuyet = "HB_THUOCHA_DUONGHUYET";

			// Token: 0x04000425 RID: 1061
			public static string HbHa = "HB_HA";

			// Token: 0x04000426 RID: 1062
			public static string HbRllp = "HB_RLLP";

			// Token: 0x04000427 RID: 1063
			public static string HbThuocChongdong = "HB_THUOC_CHONGDONG";

			// Token: 0x04000428 RID: 1064
			public static string HtaiMm = "HTAI_MM";

			// Token: 0x04000429 RID: 1065
			public static string HtaiGaysc = "HTAI_GAYSC";

			// Token: 0x0400042A RID: 1066
			public static string HtaiKgDau = "HTAI_KG_DAU";

			// Token: 0x0400042B RID: 1067
			public static string HtaiKgSau = "HTAI_KG_SAU";

			// Token: 0x0400042C RID: 1068
			public static string HtaiKhatnhieu = "HTAI_KHATNHIEU";

			// Token: 0x0400042D RID: 1069
			public static string HtaiUong = "HTAI_UONG";

			// Token: 0x0400042E RID: 1070
			public static string HtaiDainhieu = "HTAI_DAINHIEU";

			// Token: 0x0400042F RID: 1071
			public static string HtaiDai = "HTAI_DAI";

			// Token: 0x04000430 RID: 1072
			public static string HtaiGiamtl = "HTAI_GIAMTL";

			// Token: 0x04000431 RID: 1073
			public static string HtaiKhac = "HTAI_KHAC";

			// Token: 0x04000432 RID: 1074
			public static string TsbBtChuaphathien = "TSB_BT_CHUAPHATHIEN";

			// Token: 0x04000433 RID: 1075
			public static string TsbBtNhoimaucotim = "TSB_BT_NHOIMAUCOTIM";

			// Token: 0x04000434 RID: 1076
			public static string TsbBtNamNmct = "TSB_BT_NAM_NMCT";

			// Token: 0x04000435 RID: 1077
			public static string TsbBtTbmn = "TSB_BT_TBMN";

			// Token: 0x04000436 RID: 1078
			public static string TsbBtNamTbmn = "TSB_BT_NAM_TBMN";

			// Token: 0x04000437 RID: 1079
			public static string TsbHaNam = "TSB_HA_NAM";

			// Token: 0x04000438 RID: 1080
			public static string TsbHaMax = "TSB_HA_MAX";

			// Token: 0x04000439 RID: 1081
			public static string TsbBtCON4000 = "TSB_BT_CON4000";

			// Token: 0x0400043A RID: 1082
			public static string TsbBtKhac = "TSB_BT_KHAC";

			// Token: 0x0400043B RID: 1083
			public static string TsgdDtd = "TSGD_DTD";

			// Token: 0x0400043C RID: 1084
			public static string TsgdTanghuyetap = "TSGD_TANGHUYETAP";

			// Token: 0x0400043D RID: 1085
			public static string TsgdNhoimaucotim = "TSGD_NHOIMAUCOTIM";

			// Token: 0x0400043E RID: 1086
			public static string TsgdKhac = "TSGD_KHAC";

			// Token: 0x0400043F RID: 1087
			public static string KcbMatnuoc = "KCB_MATNUOC";

			// Token: 0x04000440 RID: 1088
			public static string KcbXuathuyet = "KCB_XUATHUYET";

			// Token: 0x04000441 RID: 1089
			public static string KcbPhu = "KCB_PHU";

			// Token: 0x04000442 RID: 1090
			public static string KcbToanthanKhac = "KCB_TOANTHAN_KHAC";

			// Token: 0x04000443 RID: 1091
			public static string KcbNhiptim = "KCB_NHIPTIM";

			// Token: 0x04000444 RID: 1092
			public static string KcbTthaiNhiptim = "KCB_TTHAI_NHIPTIM";

			// Token: 0x04000445 RID: 1093
			public static string KcbTiengtim = "KCB_TIENGTIM";

			// Token: 0x04000446 RID: 1094
			public static string KcbHohap = "KCB_HOHAP";

			// Token: 0x04000447 RID: 1095
			public static string KcbBung = "KCB_BUNG";

			// Token: 0x04000448 RID: 1096
			public static string KcbChanphai = "KCB_CHANPHAI";

			// Token: 0x04000449 RID: 1097
			public static string KcbChanphaiKhac = "KCB_CHANPHAI_KHAC";

			// Token: 0x0400044A RID: 1098
			public static string KcbChantrai = "KCB_CHANTRAI";

			// Token: 0x0400044B RID: 1099
			public static string KcbChantraiKhac = "KCB_CHANTRAI_KHAC";

			// Token: 0x0400044C RID: 1100
			public static string KcbMatphai = "KCB_MATPHAI";

			// Token: 0x0400044D RID: 1101
			public static string KcbMattrai = "KCB_MATTRAI";

			// Token: 0x0400044E RID: 1102
			public static string KcbRanghammat = "KCB_RANGHAMMAT";

			// Token: 0x0400044F RID: 1103
			public static string KcbTkinhKhac = "KCB_TKINH_KHAC";

			// Token: 0x04000450 RID: 1104
			public static string KcbMach = "KCB_MACH";

			// Token: 0x04000451 RID: 1105
			public static string KcbNhietdo = "KCB_NHIETDO";

			// Token: 0x04000452 RID: 1106
			public static string KcbHuyetap1 = "KCB_HUYETAP_1";

			// Token: 0x04000453 RID: 1107
			public static string KcbHuyetap2 = "KCB_HUYETAP_2";

			// Token: 0x04000454 RID: 1108
			public static string KcbNhiptho = "KCB_NHIPTHO";

			// Token: 0x04000455 RID: 1109
			public static string KcbCannang = "KCB_CANNANG";

			// Token: 0x04000456 RID: 1110
			public static string KcbChieucao = "KCB_CHIEUCAO";

			// Token: 0x04000457 RID: 1111
			public static string KcbBmi = "KCB_BMI";

			// Token: 0x04000458 RID: 1112
			public static string KcbTomtatClsChinh = "KCB_TOMTAT_CLS_CHINH";

			// Token: 0x04000459 RID: 1113
			public static string KcbCdoanBdau = "KCB_CDOAN_BDAU";

			// Token: 0x0400045A RID: 1114
			public static string KcbDaXly = "KCB_DA_XLY";

			// Token: 0x0400045B RID: 1115
			public static string KcbCdoanRavien = "KCB_CDOAN_RAVIEN";

			// Token: 0x0400045C RID: 1116
			public static string KcbDtriTungay = "KCB_DTRI_TUNGAY";

			// Token: 0x0400045D RID: 1117
			public static string KcbDtriDenngay = "KCB_DTRI_DENNGAY";

			// Token: 0x0400045E RID: 1118
			public static string TkbaQtrinhBenhlyDbienCls = "TKBA_QTRINH_BENHLY_DBIEN_CLS";

			// Token: 0x0400045F RID: 1119
			public static string TkbaPphapDtri = "TKBA_PPHAP_DTRI";

			// Token: 0x04000460 RID: 1120
			public static string TrangThai = "TRANG_THAI";

			// Token: 0x04000461 RID: 1121
			public static string NamSinh = "NAM_SINH";

			// Token: 0x04000462 RID: 1122
			public static string DiaChi = "DIA_CHI";

			// Token: 0x04000463 RID: 1123
			public static string DoiTuong = "DOI_TUONG";

			// Token: 0x04000464 RID: 1124
			public static string SoBhyt = "SO_BHYT";

			// Token: 0x04000465 RID: 1125
			public static string IcdBenhChnh = "ICD_BENH_CHNH";

			// Token: 0x04000466 RID: 1126
			public static string TenBenhChinh = "TEN_BENH_CHINH";

			// Token: 0x04000467 RID: 1127
			public static string IcdBenhPhu = "ICD_BENH_PHU";

			// Token: 0x04000468 RID: 1128
			public static string TenBenhPhu = "TEN_BENH_PHU";

			// Token: 0x04000469 RID: 1129
			public static string TkbaTomtatKqCls = "TKBA_TOMTAT_KQ_CLS";

			// Token: 0x0400046A RID: 1130
			public static string TkbaTtRavien = "TKBA_TT_RAVIEN";

			// Token: 0x0400046B RID: 1131
			public static string TkbaHuongTtTieptheo = "TKBA_HUONG_TT_TIEPTHEO";

			// Token: 0x0400046C RID: 1132
			public static string TgLlvvMm = "TG_LLVV_MM";

			// Token: 0x0400046D RID: 1133
			public static string TgLdvvGsc = "TG_LDVV_GSC";

			// Token: 0x0400046E RID: 1134
			public static string TgLdvvRct = "TG_LDVV_RCT";

			// Token: 0x0400046F RID: 1135
			public static string TgLdvvCt = "TG_LDVV_CT";

			// Token: 0x04000470 RID: 1136
			public static string TgLdvvMl = "TG_LDVV_ML";

			// Token: 0x04000471 RID: 1137
			public static string TgLdvvKhac = "TG_LDVV_KHAC";

			// Token: 0x04000472 RID: 1138
			public static string TgLdvvKHAC1 = "TG_LDVV_KHAC1";

			// Token: 0x04000473 RID: 1139
			public static string TgHbQtblChandoan = "TG_HB_QTBL_CHANDOAN";

			// Token: 0x04000474 RID: 1140
			public static string TgHbQtblNam = "TG_HB_QTBL_NAM";

			// Token: 0x04000475 RID: 1141
			public static string TgHbQtblNoiChanDoan = "TG_HB_QTBL_NOI_CHAN_DOAN";

			// Token: 0x04000476 RID: 1142
			public static string TgHbQtblDieutriDeu = "TG_HB_QTBL_DIEUTRI_DEU";

			// Token: 0x04000477 RID: 1143
			public static string TgHbQtblThuocDIEUTRI1 = "TG_HB_QTBL_THUOC_DIEUTRI1";

			// Token: 0x04000478 RID: 1144
			public static string TgHbQtblThuocDIEUTRI2 = "TG_HB_QTBL_THUOC_DIEUTRI2";

			// Token: 0x04000479 RID: 1145
			public static string TgHbQtblThuocDIEUTRI3 = "TG_HB_QTBL_THUOC_DIEUTRI3";

			// Token: 0x0400047A RID: 1146
			public static string TgHbQtblThuocDIEUTRI4 = "TG_HB_QTBL_THUOC_DIEUTRI4";

			// Token: 0x0400047B RID: 1147
			public static string TgHbQtblThuocDIEUTRI5 = "TG_HB_QTBL_THUOC_DIEUTRI5";

			// Token: 0x0400047C RID: 1148
			public static string TgHbHtMm = "TG_HB_HT_MM";

			// Token: 0x0400047D RID: 1149
			public static string TgHbHtGsc = "TG_HB_HT_GSC";

			// Token: 0x0400047E RID: 1150
			public static string TgHbHtKgdau = "TG_HB_HT_KGDAU";

			// Token: 0x0400047F RID: 1151
			public static string TgHbHtKgcuoi = "TG_HB_HT_KGCUOI";

			// Token: 0x04000480 RID: 1152
			public static string TgHbHtRct = "TG_HB_HT_RCT";

			// Token: 0x04000481 RID: 1153
			public static string TgHbHtVtgt = "TG_HB_HT_VTGT";

			// Token: 0x04000482 RID: 1154
			public static string TgHbHtMl = "TG_HB_HT_ML";

			// Token: 0x04000483 RID: 1155
			public static string TgHbHtNnb = "TG_HB_HT_NNB";

			// Token: 0x04000484 RID: 1156
			public static string TgHbHtRlth = "TG_HB_HT_RLTH";

			// Token: 0x04000485 RID: 1157
			public static string TgHbHtTcp = "TG_HB_HT_TCP";

			// Token: 0x04000486 RID: 1158
			public static string TgHbHtSldn = "TG_HB_HT_SLDN";

			// Token: 0x04000487 RID: 1159
			public static string TgHbHtKhac = "TG_HB_HT_KHAC";

			// Token: 0x04000488 RID: 1160
			public static string TgHbTsbHpq = "TG_HB_TSB_HPQ";

			// Token: 0x04000489 RID: 1161
			public static string TgHbTsbBldd = "TG_HB_TSB_BLDD";

			// Token: 0x0400048A RID: 1162
			public static string TgHbTsbKn = "TG_HB_TSB_KN";

			// Token: 0x0400048B RID: 1163
			public static string TgHbTsbKhac = "TG_HB_TSB_KHAC";

			// Token: 0x0400048C RID: 1164
			public static string TgHbTsbBasedow = "TG_HB_TSB_BASEDOW";

			// Token: 0x0400048D RID: 1165
			public static string TgHbTsbBc = "TG_HB_TSB_BC";

			// Token: 0x0400048E RID: 1166
			public static string TgHbTsbKHAC1 = "TG_HB_TSB_KHAC1";

			// Token: 0x0400048F RID: 1167
			public static string TgKbKbDna = "TG_KB_KB_DNA";

			// Token: 0x04000490 RID: 1168
			public static string TgKbKbCmmv = "TG_KB_KB_CMMV";

			// Token: 0x04000491 RID: 1169
			public static string TgKbKbTr = "TG_KB_KB_TR";

			// Token: 0x04000492 RID: 1170
			public static string TgKbKbNt = "TG_KB_KB_NT";

			// Token: 0x04000493 RID: 1171
			public static string TgKbKbNtDeu = "TG_KB_KB_NT_DEU";

			// Token: 0x04000494 RID: 1172
			public static string TgKbKbTt = "TG_KB_KB_TT";

			// Token: 0x04000495 RID: 1173
			public static string TgKbKbLa = "TG_KB_KB_LA";

			// Token: 0x04000496 RID: 1174
			public static string TgKbKbLb = "TG_KB_KB_LB";

			// Token: 0x04000497 RID: 1175
			public static string TgKbKbLl = "TG_KB_KB_LL";

			// Token: 0x04000498 RID: 1176
			public static string TgKbKbLll = "TG_KB_KB_LLL";

			// Token: 0x04000499 RID: 1177
			public static string TgKbKbMdm = "TG_KB_KB_MDM";

			// Token: 0x0400049A RID: 1178
			public static string TgKbKbMdc = "TG_KB_KB_MDC";

			// Token: 0x0400049B RID: 1179
			public static string TgKbKbBlt = "TG_KB_KB_BLT";

			// Token: 0x0400049C RID: 1180
			public static string TgKbKbBntp = "TG_KB_KB_BNTP";

			// Token: 0x0400049D RID: 1181
			public static string TgKbKbBntt = "TG_KB_KB_BNTT";

			// Token: 0x0400049E RID: 1182
			public static string TgKbKbBN2T = "TG_KB_KB_BN2T";

			// Token: 0x0400049F RID: 1183
			public static string TgKbKbTtttp = "TG_KB_KB_TTTTP";

			// Token: 0x040004A0 RID: 1184
			public static string TgKbKbTtttt = "TG_KB_KB_TTTTT";

			// Token: 0x040004A1 RID: 1185
			public static string TgKbKbTtltp = "TG_KB_KB_TTLTP";

			// Token: 0x040004A2 RID: 1186
			public static string TgKbKbTtltt = "TG_KB_KB_TTLTT";

			// Token: 0x040004A3 RID: 1187
			public static string TgKbKbMp = "TG_KB_KB_MP";

			// Token: 0x040004A4 RID: 1188
			public static string TgKbKbMt = "TG_KB_KB_MT";

			// Token: 0x040004A5 RID: 1189
			public static string TgKbKbB = "TG_KB_KB_B";

			// Token: 0x040004A6 RID: 1190
			public static string TgKbKbTk = "TG_KB_KB_TK";

			// Token: 0x040004A7 RID: 1191
			public static string TgKbKbHh = "TG_KB_KB_HH";

			// Token: 0x040004A8 RID: 1192
			public static string TgKbKbTtkqcks = "TG_KB_KB_TTKQCKS";

			// Token: 0x040004A9 RID: 1193
			public static string TgKbKbCdbd = "TG_KB_KB_CDBD";

			// Token: 0x040004AA RID: 1194
			public static string TgKbKbDxl = "TG_KB_KB_DXL";

			// Token: 0x040004AB RID: 1195
			public static string TgKbKbCdrv = "TG_KB_KB_CDRV";

			// Token: 0x040004AC RID: 1196
			public static string TgKbKbTungay = "TG_KB_KB_TUNGAY";

			// Token: 0x040004AD RID: 1197
			public static string TgKbKbDenngay = "TG_KB_KB_DENNGAY";

			// Token: 0x040004AE RID: 1198
			public static string TgKbKbMach = "TG_KB_KB_MACH";

			// Token: 0x040004AF RID: 1199
			public static string TgKbKbNhietdo = "TG_KB_KB_NHIETDO";

			// Token: 0x040004B0 RID: 1200
			public static string TgKbKbHuyetap = "TG_KB_KB_HUYETAP";

			// Token: 0x040004B1 RID: 1201
			public static string TgKbKbNhiptho = "TG_KB_KB_NHIPTHO";

			// Token: 0x040004B2 RID: 1202
			public static string TgKbKbCannang = "TG_KB_KB_CANNANG";

			// Token: 0x040004B3 RID: 1203
			public static string TgKbKbChieucao = "TG_KB_KB_CHIEUCAO";

			// Token: 0x040004B4 RID: 1204
			public static string TgKbKbBmi = "TG_KB_KB_BMI";

			// Token: 0x040004B5 RID: 1205
			public static string InPhieuLog = "IN_PHIEU_LOG";

			// Token: 0x040004B6 RID: 1206
			public static string NgayIn = "NGAY_IN";

			// Token: 0x040004B7 RID: 1207
			public static string NguoiIn = "NGUOI_IN";

			// Token: 0x040004B8 RID: 1208
			public static string LoaiBenhAn = "LOAI_BENH_AN";

			// Token: 0x040004B9 RID: 1209
			public static string BaLog = "BA_LOG";

			// Token: 0x040004BA RID: 1210
			public static string NgaySua = "NGAY_SUA";

			// Token: 0x040004BB RID: 1211
			public static string NguoiSua = "NGUOI_SUA";

			// Token: 0x040004BC RID: 1212
			public static string BatLdvv = "BAT_LDVV";

			// Token: 0x040004BD RID: 1213
			public static string BatBhQtbl = "BAT_BH_QTBL";

			// Token: 0x040004BE RID: 1214
			public static string BatHbBt = "BAT_HB_BT";

			// Token: 0x040004BF RID: 1215
			public static string BatHbGd = "BAT_HB_GD";

			// Token: 0x040004C0 RID: 1216
			public static string BatKbTt = "BAT_KB_TT";

			// Token: 0x040004C1 RID: 1217
			public static string BatKbCbp = "BAT_KB_CBP";

			// Token: 0x040004C2 RID: 1218
			public static string BatKbKqcls = "BAT_KB_KQCLS";

			// Token: 0x040004C3 RID: 1219
			public static string BatKbCdbd = "BAT_KB_CDBD";

			// Token: 0x040004C4 RID: 1220
			public static string BatKbDxl = "BAT_KB_DXL";

			// Token: 0x040004C5 RID: 1221
			public static string BatKbCdrv = "BAT_KB_CDRV";

			// Token: 0x040004C6 RID: 1222
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x040004C7 RID: 1223
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x040004C8 RID: 1224
			public static string NgayKham = "NGAY_KHAM";

			// Token: 0x040004C9 RID: 1225
			public static string LastActionName = "LastActionName";
		}
	}
}
