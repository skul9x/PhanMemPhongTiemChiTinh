using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008B RID: 139
	[Serializable]
	public class KcbChandoanKetluan : ActiveRecord<KcbChandoanKetluan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000F50 RID: 3920 RVA: 0x000370B0 File Offset: 0x000352B0
		public KcbChandoanKetluan()
		{
			KcbChandoanKetluan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x000370CF File Offset: 0x000352CF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x000370DC File Offset: 0x000352DC
		public KcbChandoanKetluan(bool useDatabaseDefaults)
		{
			KcbChandoanKetluan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0003710E File Offset: 0x0003530E
		public KcbChandoanKetluan(object keyID)
		{
			KcbChandoanKetluan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0003712E File Offset: 0x0003532E
		public KcbChandoanKetluan(string columnName, object columnValue)
		{
			KcbChandoanKetluan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0003714F File Offset: 0x0003534F
		protected static void SetSQLProps()
		{
			KcbChandoanKetluan.GetTableSchema();
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00037158 File Offset: 0x00035358
		public static Query CreateQuery()
		{
			return new Query(KcbChandoanKetluan.Schema);
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x00037174 File Offset: 0x00035374
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbChandoanKetluan>.BaseSchema == null)
				{
					KcbChandoanKetluan.SetSQLProps();
				}
				return RecordBase<KcbChandoanKetluan>.BaseSchema;
			}
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000371A0 File Offset: 0x000353A0
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbChandoanKetluan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_chandoan_ketluan", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chandoan";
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
				tableColumn4.ColumnName = "ma_luotkham";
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
				tableColumn5.ColumnName = "id_bacsikham";
				tableColumn5.DataType = DbType.Int16;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_chandoan";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "(getdate())";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "nguoi_tao";
				tableColumn7.DataType = DbType.AnsiString;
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
				tableColumn8.ColumnName = "ngay_tao";
				tableColumn8.DataType = DbType.DateTime;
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
				tableColumn9.ColumnName = "nguoi_sua";
				tableColumn9.DataType = DbType.AnsiString;
				tableColumn9.MaxLength = 50;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_sua";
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
				tableColumn11.ColumnName = "id_khoanoitru";
				tableColumn11.DataType = DbType.Int32;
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
				tableColumn12.ColumnName = "id_buonggiuong";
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
				tableColumn13.ColumnName = "id_buong";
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
				tableColumn14.ColumnName = "id_giuong";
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
				tableColumn15.ColumnName = "id_phieudieutri";
				tableColumn15.DataType = DbType.Int64;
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
				tableColumn16.ColumnName = "noitru";
				tableColumn16.DataType = DbType.Byte;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_phongkham";
				tableColumn17.DataType = DbType.Int32;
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
				tableColumn18.ColumnName = "ten_phongkham";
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
				tableColumn19.ColumnName = "mach";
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
				tableColumn20.ColumnName = "nhietdo";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 15;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "huyetap";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 15;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "nhiptim";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 15;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "nhiptho";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 15;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "cannang";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 15;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "chieucao";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 15;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "nhommau";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 15;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ketluan";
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
				tableColumn28.ColumnName = "huong_dieutri";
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
				tableColumn29.ColumnName = "songay_dieutri";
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
				tableColumn30.ColumnName = "so_ngayhen";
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
				tableColumn31.ColumnName = "trieuchung_bandau";
				tableColumn31.DataType = DbType.String;
				tableColumn31.MaxLength = 500;
				tableColumn31.AutoIncrement = false;
				tableColumn31.IsNullable = true;
				tableColumn31.IsPrimaryKey = false;
				tableColumn31.IsForeignKey = false;
				tableColumn31.IsReadOnly = false;
				tableColumn31.DefaultSetting = "";
				tableColumn31.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn31);
				TableSchema.TableColumn tableColumn32 = new TableSchema.TableColumn(table);
				tableColumn32.ColumnName = "chandoan";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 500;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "chandoan_kemtheo";
				tableColumn33.DataType = DbType.String;
				tableColumn33.MaxLength = 500;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "mabenh_chinh";
				tableColumn34.DataType = DbType.String;
				tableColumn34.MaxLength = 15;
				tableColumn34.AutoIncrement = false;
				tableColumn34.IsNullable = true;
				tableColumn34.IsPrimaryKey = false;
				tableColumn34.IsForeignKey = false;
				tableColumn34.IsReadOnly = false;
				tableColumn34.DefaultSetting = "";
				tableColumn34.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn34);
				TableSchema.TableColumn tableColumn35 = new TableSchema.TableColumn(table);
				tableColumn35.ColumnName = "mabenh_phu";
				tableColumn35.DataType = DbType.String;
				tableColumn35.MaxLength = 100;
				tableColumn35.AutoIncrement = false;
				tableColumn35.IsNullable = true;
				tableColumn35.IsPrimaryKey = false;
				tableColumn35.IsForeignKey = false;
				tableColumn35.IsReadOnly = false;
				tableColumn35.DefaultSetting = "";
				tableColumn35.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn35);
				TableSchema.TableColumn tableColumn36 = new TableSchema.TableColumn(table);
				tableColumn36.ColumnName = "ip_maytao";
				tableColumn36.DataType = DbType.String;
				tableColumn36.MaxLength = 30;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				TableSchema.TableColumn tableColumn37 = new TableSchema.TableColumn(table);
				tableColumn37.ColumnName = "ip_maysua";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 30;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "ten_maytao";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 100;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "ten_maysua";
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
				tableColumn40.ColumnName = "phanung_sautiemchung";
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
				tableColumn41.ColumnName = "KPL1";
				tableColumn41.DataType = DbType.Byte;
				tableColumn41.MaxLength = 0;
				tableColumn41.AutoIncrement = false;
				tableColumn41.IsNullable = true;
				tableColumn41.IsPrimaryKey = false;
				tableColumn41.IsForeignKey = false;
				tableColumn41.IsReadOnly = false;
				tableColumn41.DefaultSetting = "";
				tableColumn41.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn41);
				TableSchema.TableColumn tableColumn42 = new TableSchema.TableColumn(table);
				tableColumn42.ColumnName = "KPL2";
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
				tableColumn43.ColumnName = "KPL3";
				tableColumn43.DataType = DbType.Byte;
				tableColumn43.MaxLength = 0;
				tableColumn43.AutoIncrement = false;
				tableColumn43.IsNullable = true;
				tableColumn43.IsPrimaryKey = false;
				tableColumn43.IsForeignKey = false;
				tableColumn43.IsReadOnly = false;
				tableColumn43.DefaultSetting = "";
				tableColumn43.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn43);
				TableSchema.TableColumn tableColumn44 = new TableSchema.TableColumn(table);
				tableColumn44.ColumnName = "KPL4";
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
				tableColumn45.ColumnName = "KPL5";
				tableColumn45.DataType = DbType.Byte;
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
				tableColumn46.ColumnName = "KPL6";
				tableColumn46.DataType = DbType.Byte;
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
				tableColumn47.ColumnName = "KPL7";
				tableColumn47.DataType = DbType.Byte;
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
				tableColumn48.ColumnName = "KPL8";
				tableColumn48.DataType = DbType.Byte;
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
				tableColumn49.ColumnName = "KL1";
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
				tableColumn50.ColumnName = "KL2";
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
				tableColumn51.ColumnName = "KL3";
				tableColumn51.DataType = DbType.Byte;
				tableColumn51.MaxLength = 0;
				tableColumn51.AutoIncrement = false;
				tableColumn51.IsNullable = true;
				tableColumn51.IsPrimaryKey = false;
				tableColumn51.IsForeignKey = false;
				tableColumn51.IsReadOnly = false;
				tableColumn51.DefaultSetting = "";
				tableColumn51.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn51);
				TableSchema.TableColumn tableColumn52 = new TableSchema.TableColumn(table);
				tableColumn52.ColumnName = "ketluan_nguyennhan";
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
				tableColumn53.ColumnName = "nhan_xet";
				tableColumn53.DataType = DbType.String;
				tableColumn53.MaxLength = 1000;
				tableColumn53.AutoIncrement = false;
				tableColumn53.IsNullable = true;
				tableColumn53.IsPrimaryKey = false;
				tableColumn53.IsForeignKey = false;
				tableColumn53.IsReadOnly = false;
				tableColumn53.DefaultSetting = "";
				tableColumn53.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn53);
				TableSchema.TableColumn tableColumn54 = new TableSchema.TableColumn(table);
				tableColumn54.ColumnName = "chongchidinh_khac";
				tableColumn54.DataType = DbType.String;
				tableColumn54.MaxLength = 500;
				tableColumn54.AutoIncrement = false;
				tableColumn54.IsNullable = true;
				tableColumn54.IsPrimaryKey = false;
				tableColumn54.IsForeignKey = false;
				tableColumn54.IsReadOnly = false;
				tableColumn54.DefaultSetting = "";
				tableColumn54.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn54);
				RecordBase<KcbChandoanKetluan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_chandoan_ketluan", table);
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x00038C68 File Offset: 0x00036E68
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x00038C85 File Offset: 0x00036E85
		[XmlAttribute("IdChandoan")]
		[Bindable(true)]
		public long IdChandoan
		{
			get
			{
				return base.GetColumnValue<long>(KcbChandoanKetluan.Columns.IdChandoan);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdChandoan, value);
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00038C9C File Offset: 0x00036E9C
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x00038CB9 File Offset: 0x00036EB9
		[Bindable(true)]
		[XmlAttribute("IdKham")]
		public long IdKham
		{
			get
			{
				return base.GetColumnValue<long>(KcbChandoanKetluan.Columns.IdKham);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdKham, value);
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x00038CD0 File Offset: 0x00036ED0
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x00038CED File Offset: 0x00036EED
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbChandoanKetluan.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x00038D04 File Offset: 0x00036F04
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x00038D21 File Offset: 0x00036F21
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00038D34 File Offset: 0x00036F34
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x00038D51 File Offset: 0x00036F51
		[XmlAttribute("IdBacsikham")]
		[Bindable(true)]
		public short IdBacsikham
		{
			get
			{
				return base.GetColumnValue<short>(KcbChandoanKetluan.Columns.IdBacsikham);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdBacsikham, value);
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x00038D68 File Offset: 0x00036F68
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x00038D85 File Offset: 0x00036F85
		[Bindable(true)]
		[XmlAttribute("NgayChandoan")]
		public DateTime NgayChandoan
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbChandoanKetluan.Columns.NgayChandoan);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.NgayChandoan, value);
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x00038D9C File Offset: 0x00036F9C
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x00038DB9 File Offset: 0x00036FB9
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x00038DCC File Offset: 0x00036FCC
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x00038DE9 File Offset: 0x00036FE9
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbChandoanKetluan.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x00038E00 File Offset: 0x00037000
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x00038E1D File Offset: 0x0003701D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x00038E30 File Offset: 0x00037030
		// (set) Token: 0x06000F6C RID: 3948 RVA: 0x00038E4D File Offset: 0x0003704D
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbChandoanKetluan.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00038E64 File Offset: 0x00037064
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x00038E81 File Offset: 0x00037081
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public int? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChandoanKetluan.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x00038E98 File Offset: 0x00037098
		// (set) Token: 0x06000F70 RID: 3952 RVA: 0x00038EB5 File Offset: 0x000370B5
		[XmlAttribute("IdBuonggiuong")]
		[Bindable(true)]
		public long? IdBuonggiuong
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChandoanKetluan.Columns.IdBuonggiuong);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdBuonggiuong, value);
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x00038ECC File Offset: 0x000370CC
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x00038EE9 File Offset: 0x000370E9
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public short? IdBuong
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChandoanKetluan.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x00038F00 File Offset: 0x00037100
		// (set) Token: 0x06000F74 RID: 3956 RVA: 0x00038F1D File Offset: 0x0003711D
		[XmlAttribute("IdGiuong")]
		[Bindable(true)]
		public short? IdGiuong
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChandoanKetluan.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdGiuong, value);
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x00038F34 File Offset: 0x00037134
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x00038F51 File Offset: 0x00037151
		[Bindable(true)]
		[XmlAttribute("IdPhieudieutri")]
		public long? IdPhieudieutri
		{
			get
			{
				return base.GetColumnValue<long?>(KcbChandoanKetluan.Columns.IdPhieudieutri);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdPhieudieutri, value);
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x00038F68 File Offset: 0x00037168
		// (set) Token: 0x06000F78 RID: 3960 RVA: 0x00038F85 File Offset: 0x00037185
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte Noitru
		{
			get
			{
				return base.GetColumnValue<byte>(KcbChandoanKetluan.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Noitru, value);
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x00038F9C File Offset: 0x0003719C
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x00038FB9 File Offset: 0x000371B9
		[Bindable(true)]
		[XmlAttribute("IdPhongkham")]
		public int? IdPhongkham
		{
			get
			{
				return base.GetColumnValue<int?>(KcbChandoanKetluan.Columns.IdPhongkham);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IdPhongkham, value);
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00038FD0 File Offset: 0x000371D0
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x00038FED File Offset: 0x000371ED
		[Bindable(true)]
		[XmlAttribute("TenPhongkham")]
		public string TenPhongkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.TenPhongkham);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.TenPhongkham, value);
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x00039000 File Offset: 0x00037200
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0003901D File Offset: 0x0003721D
		[Bindable(true)]
		[XmlAttribute("Mach")]
		public string Mach
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Mach);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Mach, value);
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00039030 File Offset: 0x00037230
		// (set) Token: 0x06000F80 RID: 3968 RVA: 0x0003904D File Offset: 0x0003724D
		[Bindable(true)]
		[XmlAttribute("Nhietdo")]
		public string Nhietdo
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Nhietdo);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Nhietdo, value);
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x00039060 File Offset: 0x00037260
		// (set) Token: 0x06000F82 RID: 3970 RVA: 0x0003907D File Offset: 0x0003727D
		[Bindable(true)]
		[XmlAttribute("Huyetap")]
		public string Huyetap
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Huyetap);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Huyetap, value);
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x00039090 File Offset: 0x00037290
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x000390AD File Offset: 0x000372AD
		[XmlAttribute("Nhiptim")]
		[Bindable(true)]
		public string Nhiptim
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Nhiptim);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Nhiptim, value);
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x000390C0 File Offset: 0x000372C0
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x000390DD File Offset: 0x000372DD
		[XmlAttribute("Nhiptho")]
		[Bindable(true)]
		public string Nhiptho
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Nhiptho);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Nhiptho, value);
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x000390F0 File Offset: 0x000372F0
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x0003910D File Offset: 0x0003730D
		[Bindable(true)]
		[XmlAttribute("Cannang")]
		public string Cannang
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Cannang);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Cannang, value);
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x00039120 File Offset: 0x00037320
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x0003913D File Offset: 0x0003733D
		[Bindable(true)]
		[XmlAttribute("Chieucao")]
		public string Chieucao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Chieucao);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Chieucao, value);
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00039150 File Offset: 0x00037350
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x0003916D File Offset: 0x0003736D
		[Bindable(true)]
		[XmlAttribute("Nhommau")]
		public string Nhommau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Nhommau);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Nhommau, value);
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x00039180 File Offset: 0x00037380
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x0003919D File Offset: 0x0003739D
		[XmlAttribute("Ketluan")]
		[Bindable(true)]
		public string Ketluan
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Ketluan);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Ketluan, value);
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x000391B0 File Offset: 0x000373B0
		// (set) Token: 0x06000F90 RID: 3984 RVA: 0x000391CD File Offset: 0x000373CD
		[Bindable(true)]
		[XmlAttribute("HuongDieutri")]
		public string HuongDieutri
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.HuongDieutri);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.HuongDieutri, value);
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x000391E0 File Offset: 0x000373E0
		// (set) Token: 0x06000F92 RID: 3986 RVA: 0x000391FD File Offset: 0x000373FD
		[Bindable(true)]
		[XmlAttribute("SongayDieutri")]
		public short? SongayDieutri
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChandoanKetluan.Columns.SongayDieutri);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.SongayDieutri, value);
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x00039214 File Offset: 0x00037414
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x00039231 File Offset: 0x00037431
		[Bindable(true)]
		[XmlAttribute("SoNgayhen")]
		public short? SoNgayhen
		{
			get
			{
				return base.GetColumnValue<short?>(KcbChandoanKetluan.Columns.SoNgayhen);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.SoNgayhen, value);
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x00039248 File Offset: 0x00037448
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x00039265 File Offset: 0x00037465
		[XmlAttribute("TrieuchungBandau")]
		[Bindable(true)]
		public string TrieuchungBandau
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.TrieuchungBandau);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.TrieuchungBandau, value);
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x00039278 File Offset: 0x00037478
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x00039295 File Offset: 0x00037495
		[XmlAttribute("Chandoan")]
		[Bindable(true)]
		public string Chandoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.Chandoan);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.Chandoan, value);
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x000392A8 File Offset: 0x000374A8
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x000392C5 File Offset: 0x000374C5
		[Bindable(true)]
		[XmlAttribute("ChandoanKemtheo")]
		public string ChandoanKemtheo
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.ChandoanKemtheo);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.ChandoanKemtheo, value);
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x000392D8 File Offset: 0x000374D8
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x000392F5 File Offset: 0x000374F5
		[Bindable(true)]
		[XmlAttribute("MabenhChinh")]
		public string MabenhChinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.MabenhChinh);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.MabenhChinh, value);
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x00039308 File Offset: 0x00037508
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x00039325 File Offset: 0x00037525
		[XmlAttribute("MabenhPhu")]
		[Bindable(true)]
		public string MabenhPhu
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.MabenhPhu);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.MabenhPhu, value);
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x00039338 File Offset: 0x00037538
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x00039355 File Offset: 0x00037555
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IpMaytao, value);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x00039368 File Offset: 0x00037568
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x00039385 File Offset: 0x00037585
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.IpMaysua, value);
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x00039398 File Offset: 0x00037598
		// (set) Token: 0x06000FA4 RID: 4004 RVA: 0x000393B5 File Offset: 0x000375B5
		[Bindable(true)]
		[XmlAttribute("TenMaytao")]
		public string TenMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.TenMaytao);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.TenMaytao, value);
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x000393C8 File Offset: 0x000375C8
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x000393E5 File Offset: 0x000375E5
		[XmlAttribute("TenMaysua")]
		[Bindable(true)]
		public string TenMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.TenMaysua);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.TenMaysua, value);
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x000393F8 File Offset: 0x000375F8
		// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x00039415 File Offset: 0x00037615
		[Bindable(true)]
		[XmlAttribute("PhanungSautiemchung")]
		public string PhanungSautiemchung
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.PhanungSautiemchung);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.PhanungSautiemchung, value);
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x00039428 File Offset: 0x00037628
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x00039445 File Offset: 0x00037645
		[XmlAttribute("KPL1")]
		[Bindable(true)]
		public byte? KPL1
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL1);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL1, value);
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x0003945C File Offset: 0x0003765C
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x00039479 File Offset: 0x00037679
		[Bindable(true)]
		[XmlAttribute("KPL2")]
		public byte? KPL2
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL2);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL2, value);
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x00039490 File Offset: 0x00037690
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x000394AD File Offset: 0x000376AD
		[XmlAttribute("KPL3")]
		[Bindable(true)]
		public byte? KPL3
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL3);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL3, value);
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x000394C4 File Offset: 0x000376C4
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x000394E1 File Offset: 0x000376E1
		[XmlAttribute("KPL4")]
		[Bindable(true)]
		public byte? KPL4
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL4);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL4, value);
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x000394F8 File Offset: 0x000376F8
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x00039515 File Offset: 0x00037715
		[Bindable(true)]
		[XmlAttribute("KPL5")]
		public byte? KPL5
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL5);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL5, value);
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0003952C File Offset: 0x0003772C
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x00039549 File Offset: 0x00037749
		[Bindable(true)]
		[XmlAttribute("KPL6")]
		public byte? KPL6
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL6);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL6, value);
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00039560 File Offset: 0x00037760
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0003957D File Offset: 0x0003777D
		[XmlAttribute("KPL7")]
		[Bindable(true)]
		public byte? KPL7
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL7);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL7, value);
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x00039594 File Offset: 0x00037794
		// (set) Token: 0x06000FB8 RID: 4024 RVA: 0x000395B1 File Offset: 0x000377B1
		[Bindable(true)]
		[XmlAttribute("KPL8")]
		public byte? KPL8
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL8);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL8, value);
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x000395C8 File Offset: 0x000377C8
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x000395E5 File Offset: 0x000377E5
		[XmlAttribute("KL1")]
		[Bindable(true)]
		public byte? KL1
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KL1);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KL1, value);
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x000395FC File Offset: 0x000377FC
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x00039619 File Offset: 0x00037819
		[Bindable(true)]
		[XmlAttribute("KL2")]
		public byte? KL2
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KL2);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KL2, value);
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00039630 File Offset: 0x00037830
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0003964D File Offset: 0x0003784D
		[Bindable(true)]
		[XmlAttribute("KL3")]
		public byte? KL3
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KL3);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KL3, value);
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x00039664 File Offset: 0x00037864
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x00039681 File Offset: 0x00037881
		[Bindable(true)]
		[XmlAttribute("KetluanNguyennhan")]
		public string KetluanNguyennhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.KetluanNguyennhan);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KetluanNguyennhan, value);
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x00039694 File Offset: 0x00037894
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x000396B1 File Offset: 0x000378B1
		[XmlAttribute("NhanXet")]
		[Bindable(true)]
		public string NhanXet
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.NhanXet);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.NhanXet, value);
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x000396C4 File Offset: 0x000378C4
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x000396E1 File Offset: 0x000378E1
		[Bindable(true)]
		[XmlAttribute("ChongchidinhKhac")]
		public string ChongchidinhKhac
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.ChongchidinhKhac);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.ChongchidinhKhac, value);
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x000396F4 File Offset: 0x000378F4
		public static void Insert(long varIdKham, long varIdBenhnhan, string varMaLuotkham, short varIdBacsikham, DateTime varNgayChandoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varIdKhoanoitru, long? varIdBuonggiuong, short? varIdBuong, short? varIdGiuong, long? varIdPhieudieutri, byte varNoitru, int? varIdPhongkham, string varTenPhongkham, string varMach, string varNhietdo, string varHuyetap, string varNhiptim, string varNhiptho, string varCannang, string varChieucao, string varNhommau, string varKetluan, string varHuongDieutri, short? varSongayDieutri, short? varSoNgayhen, string varTrieuchungBandau, string varChandoan, string varChandoanKemtheo, string varMabenhChinh, string varMabenhPhu, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varPhanungSautiemchung, byte? varKPL1, byte? varKPL2, byte? varKPL3, byte? varKPL4, byte? varKPL5, byte? varKPL6, byte? varKPL7, byte? varKPL8, byte? varKL1, byte? varKL2, byte? varKL3, string varKetluanNguyennhan, string varNhanXet, string varChongchidinhKhac)
		{
			KcbChandoanKetluan kcbChandoanKetluan = new KcbChandoanKetluan();
			kcbChandoanKetluan.IdKham = varIdKham;
			kcbChandoanKetluan.IdBenhnhan = varIdBenhnhan;
			kcbChandoanKetluan.MaLuotkham = varMaLuotkham;
			kcbChandoanKetluan.IdBacsikham = varIdBacsikham;
			kcbChandoanKetluan.NgayChandoan = varNgayChandoan;
			kcbChandoanKetluan.NguoiTao = varNguoiTao;
			kcbChandoanKetluan.NgayTao = varNgayTao;
			kcbChandoanKetluan.NguoiSua = varNguoiSua;
			kcbChandoanKetluan.NgaySua = varNgaySua;
			kcbChandoanKetluan.IdKhoanoitru = varIdKhoanoitru;
			kcbChandoanKetluan.IdBuonggiuong = varIdBuonggiuong;
			kcbChandoanKetluan.IdBuong = varIdBuong;
			kcbChandoanKetluan.IdGiuong = varIdGiuong;
			kcbChandoanKetluan.IdPhieudieutri = varIdPhieudieutri;
			kcbChandoanKetluan.Noitru = varNoitru;
			kcbChandoanKetluan.IdPhongkham = varIdPhongkham;
			kcbChandoanKetluan.TenPhongkham = varTenPhongkham;
			kcbChandoanKetluan.Mach = varMach;
			kcbChandoanKetluan.Nhietdo = varNhietdo;
			kcbChandoanKetluan.Huyetap = varHuyetap;
			kcbChandoanKetluan.Nhiptim = varNhiptim;
			kcbChandoanKetluan.Nhiptho = varNhiptho;
			kcbChandoanKetluan.Cannang = varCannang;
			kcbChandoanKetluan.Chieucao = varChieucao;
			kcbChandoanKetluan.Nhommau = varNhommau;
			kcbChandoanKetluan.Ketluan = varKetluan;
			kcbChandoanKetluan.HuongDieutri = varHuongDieutri;
			kcbChandoanKetluan.SongayDieutri = varSongayDieutri;
			kcbChandoanKetluan.SoNgayhen = varSoNgayhen;
			kcbChandoanKetluan.TrieuchungBandau = varTrieuchungBandau;
			kcbChandoanKetluan.Chandoan = varChandoan;
			kcbChandoanKetluan.ChandoanKemtheo = varChandoanKemtheo;
			kcbChandoanKetluan.MabenhChinh = varMabenhChinh;
			kcbChandoanKetluan.MabenhPhu = varMabenhPhu;
			kcbChandoanKetluan.IpMaytao = varIpMaytao;
			kcbChandoanKetluan.IpMaysua = varIpMaysua;
			kcbChandoanKetluan.TenMaytao = varTenMaytao;
			kcbChandoanKetluan.TenMaysua = varTenMaysua;
			kcbChandoanKetluan.PhanungSautiemchung = varPhanungSautiemchung;
			kcbChandoanKetluan.KPL1 = varKPL1;
			kcbChandoanKetluan.KPL2 = varKPL2;
			kcbChandoanKetluan.KPL3 = varKPL3;
			kcbChandoanKetluan.KPL4 = varKPL4;
			kcbChandoanKetluan.KPL5 = varKPL5;
			kcbChandoanKetluan.KPL6 = varKPL6;
			kcbChandoanKetluan.KPL7 = varKPL7;
			kcbChandoanKetluan.KPL8 = varKPL8;
			kcbChandoanKetluan.KL1 = varKL1;
			kcbChandoanKetluan.KL2 = varKL2;
			kcbChandoanKetluan.KL3 = varKL3;
			kcbChandoanKetluan.KetluanNguyennhan = varKetluanNguyennhan;
			kcbChandoanKetluan.NhanXet = varNhanXet;
			kcbChandoanKetluan.ChongchidinhKhac = varChongchidinhKhac;
			if (HttpContext.Current != null)
			{
				kcbChandoanKetluan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChandoanKetluan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x00039920 File Offset: 0x00037B20
		public static void Update(long varIdChandoan, long varIdKham, long varIdBenhnhan, string varMaLuotkham, short varIdBacsikham, DateTime varNgayChandoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varIdKhoanoitru, long? varIdBuonggiuong, short? varIdBuong, short? varIdGiuong, long? varIdPhieudieutri, byte varNoitru, int? varIdPhongkham, string varTenPhongkham, string varMach, string varNhietdo, string varHuyetap, string varNhiptim, string varNhiptho, string varCannang, string varChieucao, string varNhommau, string varKetluan, string varHuongDieutri, short? varSongayDieutri, short? varSoNgayhen, string varTrieuchungBandau, string varChandoan, string varChandoanKemtheo, string varMabenhChinh, string varMabenhPhu, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varPhanungSautiemchung, byte? varKPL1, byte? varKPL2, byte? varKPL3, byte? varKPL4, byte? varKPL5, byte? varKPL6, byte? varKPL7, byte? varKPL8, byte? varKL1, byte? varKL2, byte? varKL3, string varKetluanNguyennhan, string varNhanXet, string varChongchidinhKhac)
		{
			KcbChandoanKetluan kcbChandoanKetluan = new KcbChandoanKetluan();
			kcbChandoanKetluan.IdChandoan = varIdChandoan;
			kcbChandoanKetluan.IdKham = varIdKham;
			kcbChandoanKetluan.IdBenhnhan = varIdBenhnhan;
			kcbChandoanKetluan.MaLuotkham = varMaLuotkham;
			kcbChandoanKetluan.IdBacsikham = varIdBacsikham;
			kcbChandoanKetluan.NgayChandoan = varNgayChandoan;
			kcbChandoanKetluan.NguoiTao = varNguoiTao;
			kcbChandoanKetluan.NgayTao = varNgayTao;
			kcbChandoanKetluan.NguoiSua = varNguoiSua;
			kcbChandoanKetluan.NgaySua = varNgaySua;
			kcbChandoanKetluan.IdKhoanoitru = varIdKhoanoitru;
			kcbChandoanKetluan.IdBuonggiuong = varIdBuonggiuong;
			kcbChandoanKetluan.IdBuong = varIdBuong;
			kcbChandoanKetluan.IdGiuong = varIdGiuong;
			kcbChandoanKetluan.IdPhieudieutri = varIdPhieudieutri;
			kcbChandoanKetluan.Noitru = varNoitru;
			kcbChandoanKetluan.IdPhongkham = varIdPhongkham;
			kcbChandoanKetluan.TenPhongkham = varTenPhongkham;
			kcbChandoanKetluan.Mach = varMach;
			kcbChandoanKetluan.Nhietdo = varNhietdo;
			kcbChandoanKetluan.Huyetap = varHuyetap;
			kcbChandoanKetluan.Nhiptim = varNhiptim;
			kcbChandoanKetluan.Nhiptho = varNhiptho;
			kcbChandoanKetluan.Cannang = varCannang;
			kcbChandoanKetluan.Chieucao = varChieucao;
			kcbChandoanKetluan.Nhommau = varNhommau;
			kcbChandoanKetluan.Ketluan = varKetluan;
			kcbChandoanKetluan.HuongDieutri = varHuongDieutri;
			kcbChandoanKetluan.SongayDieutri = varSongayDieutri;
			kcbChandoanKetluan.SoNgayhen = varSoNgayhen;
			kcbChandoanKetluan.TrieuchungBandau = varTrieuchungBandau;
			kcbChandoanKetluan.Chandoan = varChandoan;
			kcbChandoanKetluan.ChandoanKemtheo = varChandoanKemtheo;
			kcbChandoanKetluan.MabenhChinh = varMabenhChinh;
			kcbChandoanKetluan.MabenhPhu = varMabenhPhu;
			kcbChandoanKetluan.IpMaytao = varIpMaytao;
			kcbChandoanKetluan.IpMaysua = varIpMaysua;
			kcbChandoanKetluan.TenMaytao = varTenMaytao;
			kcbChandoanKetluan.TenMaysua = varTenMaysua;
			kcbChandoanKetluan.PhanungSautiemchung = varPhanungSautiemchung;
			kcbChandoanKetluan.KPL1 = varKPL1;
			kcbChandoanKetluan.KPL2 = varKPL2;
			kcbChandoanKetluan.KPL3 = varKPL3;
			kcbChandoanKetluan.KPL4 = varKPL4;
			kcbChandoanKetluan.KPL5 = varKPL5;
			kcbChandoanKetluan.KPL6 = varKPL6;
			kcbChandoanKetluan.KPL7 = varKPL7;
			kcbChandoanKetluan.KPL8 = varKPL8;
			kcbChandoanKetluan.KL1 = varKL1;
			kcbChandoanKetluan.KL2 = varKL2;
			kcbChandoanKetluan.KL3 = varKL3;
			kcbChandoanKetluan.KetluanNguyennhan = varKetluanNguyennhan;
			kcbChandoanKetluan.NhanXet = varNhanXet;
			kcbChandoanKetluan.ChongchidinhKhac = varChongchidinhKhac;
			kcbChandoanKetluan.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbChandoanKetluan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChandoanKetluan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x00039B60 File Offset: 0x00037D60
		public static TableSchema.TableColumn IdChandoanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[0];
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x00039B84 File Offset: 0x00037D84
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[1];
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x00039BA8 File Offset: 0x00037DA8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[2];
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00039BCC File Offset: 0x00037DCC
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[3];
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x00039BF0 File Offset: 0x00037DF0
		public static TableSchema.TableColumn IdBacsikhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[4];
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x00039C14 File Offset: 0x00037E14
		public static TableSchema.TableColumn NgayChandoanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[5];
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x00039C38 File Offset: 0x00037E38
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[6];
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x00039C5C File Offset: 0x00037E5C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[7];
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x00039C80 File Offset: 0x00037E80
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[8];
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00039CA4 File Offset: 0x00037EA4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[9];
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x00039CC8 File Offset: 0x00037EC8
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[10];
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x00039CEC File Offset: 0x00037EEC
		public static TableSchema.TableColumn IdBuonggiuongColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[11];
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x00039D10 File Offset: 0x00037F10
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[12];
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00039D34 File Offset: 0x00037F34
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[13];
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x00039D58 File Offset: 0x00037F58
		public static TableSchema.TableColumn IdPhieudieutriColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[14];
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x00039D7C File Offset: 0x00037F7C
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[15];
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x00039DA0 File Offset: 0x00037FA0
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[16];
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x00039DC4 File Offset: 0x00037FC4
		public static TableSchema.TableColumn TenPhongkhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[17];
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00039DE8 File Offset: 0x00037FE8
		public static TableSchema.TableColumn MachColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[18];
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x00039E0C File Offset: 0x0003800C
		public static TableSchema.TableColumn NhietdoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[19];
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x00039E30 File Offset: 0x00038030
		public static TableSchema.TableColumn HuyetapColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[20];
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x00039E54 File Offset: 0x00038054
		public static TableSchema.TableColumn NhiptimColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[21];
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x00039E78 File Offset: 0x00038078
		public static TableSchema.TableColumn NhipthoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[22];
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x00039E9C File Offset: 0x0003809C
		public static TableSchema.TableColumn CannangColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[23];
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x00039EC0 File Offset: 0x000380C0
		public static TableSchema.TableColumn ChieucaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[24];
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x00039EE4 File Offset: 0x000380E4
		public static TableSchema.TableColumn NhommauColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[25];
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x00039F08 File Offset: 0x00038108
		public static TableSchema.TableColumn KetluanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[26];
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x00039F2C File Offset: 0x0003812C
		public static TableSchema.TableColumn HuongDieutriColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[27];
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x00039F50 File Offset: 0x00038150
		public static TableSchema.TableColumn SongayDieutriColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[28];
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x00039F74 File Offset: 0x00038174
		public static TableSchema.TableColumn SoNgayhenColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[29];
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x00039F98 File Offset: 0x00038198
		public static TableSchema.TableColumn TrieuchungBandauColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[30];
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00039FBC File Offset: 0x000381BC
		public static TableSchema.TableColumn ChandoanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[31];
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x00039FE0 File Offset: 0x000381E0
		public static TableSchema.TableColumn ChandoanKemtheoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[32];
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x0003A004 File Offset: 0x00038204
		public static TableSchema.TableColumn MabenhChinhColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[33];
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0003A028 File Offset: 0x00038228
		public static TableSchema.TableColumn MabenhPhuColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[34];
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0003A04C File Offset: 0x0003824C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[35];
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0003A070 File Offset: 0x00038270
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[36];
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x0003A094 File Offset: 0x00038294
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[37];
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0003A0B8 File Offset: 0x000382B8
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[38];
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x0003A0DC File Offset: 0x000382DC
		public static TableSchema.TableColumn PhanungSautiemchungColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[39];
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0003A100 File Offset: 0x00038300
		public static TableSchema.TableColumn KPL1Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[40];
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x0003A124 File Offset: 0x00038324
		public static TableSchema.TableColumn KPL2Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[41];
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x0003A148 File Offset: 0x00038348
		public static TableSchema.TableColumn KPL3Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[42];
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x0003A16C File Offset: 0x0003836C
		public static TableSchema.TableColumn KPL4Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[43];
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x0003A190 File Offset: 0x00038390
		public static TableSchema.TableColumn KPL5Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[44];
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x0003A1B4 File Offset: 0x000383B4
		public static TableSchema.TableColumn KPL6Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[45];
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0003A1D8 File Offset: 0x000383D8
		public static TableSchema.TableColumn KPL7Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[46];
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x0003A1FC File Offset: 0x000383FC
		public static TableSchema.TableColumn KPL8Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[47];
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0003A220 File Offset: 0x00038420
		public static TableSchema.TableColumn KL1Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[48];
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x0003A244 File Offset: 0x00038444
		public static TableSchema.TableColumn KL2Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[49];
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0003A268 File Offset: 0x00038468
		public static TableSchema.TableColumn KL3Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[50];
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x0003A28C File Offset: 0x0003848C
		public static TableSchema.TableColumn KetluanNguyennhanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[51];
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0003A2B0 File Offset: 0x000384B0
		public static TableSchema.TableColumn NhanXetColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[52];
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x0003A2D4 File Offset: 0x000384D4
		public static TableSchema.TableColumn ChongchidinhKhacColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[53];
			}
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0003A2F8 File Offset: 0x000384F8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0003A310 File Offset: 0x00038510
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0003A328 File Offset: 0x00038528
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0003A330 File Offset: 0x00038530
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0003A339 File Offset: 0x00038539
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0003A342 File Offset: 0x00038542
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0003A34C File Offset: 0x0003854C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0003A364 File Offset: 0x00038564
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0003A37C File Offset: 0x0003857C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0003A394 File Offset: 0x00038594
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0003A3AC File Offset: 0x000385AC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0003A3C4 File Offset: 0x000385C4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0003A3DB File Offset: 0x000385DB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0003A3E3 File Offset: 0x000385E3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0003A3EB File Offset: 0x000385EB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x0003A3F4 File Offset: 0x000385F4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x0003A40C File Offset: 0x0003860C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x0003A424 File Offset: 0x00038624
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x0003A43C File Offset: 0x0003863C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0003A453 File Offset: 0x00038653
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x0003A460 File Offset: 0x00038660
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0003A478 File Offset: 0x00038678
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x0003A490 File Offset: 0x00038690
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x0003A4A8 File Offset: 0x000386A8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0003A4C0 File Offset: 0x000386C0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0003A4D8 File Offset: 0x000386D8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0003A4E4 File Offset: 0x000386E4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0003A4FB File Offset: 0x000386FB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0003A504 File Offset: 0x00038704
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0003A510 File Offset: 0x00038710
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0003A527 File Offset: 0x00038727
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0003A52F File Offset: 0x0003872F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x0003A537 File Offset: 0x00038737
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0003A540 File Offset: 0x00038740
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0003A557 File Offset: 0x00038757
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0003A560 File Offset: 0x00038760
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x0003A577 File Offset: 0x00038777
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0003A580 File Offset: 0x00038780
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x0003A598 File Offset: 0x00038798
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0003A5B0 File Offset: 0x000387B0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200008C RID: 140
		public struct Columns
		{
			// Token: 0x0400032C RID: 812
			public static string IdChandoan = "id_chandoan";

			// Token: 0x0400032D RID: 813
			public static string IdKham = "id_kham";

			// Token: 0x0400032E RID: 814
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400032F RID: 815
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000330 RID: 816
			public static string IdBacsikham = "id_bacsikham";

			// Token: 0x04000331 RID: 817
			public static string NgayChandoan = "ngay_chandoan";

			// Token: 0x04000332 RID: 818
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000333 RID: 819
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000334 RID: 820
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000335 RID: 821
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000336 RID: 822
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000337 RID: 823
			public static string IdBuonggiuong = "id_buonggiuong";

			// Token: 0x04000338 RID: 824
			public static string IdBuong = "id_buong";

			// Token: 0x04000339 RID: 825
			public static string IdGiuong = "id_giuong";

			// Token: 0x0400033A RID: 826
			public static string IdPhieudieutri = "id_phieudieutri";

			// Token: 0x0400033B RID: 827
			public static string Noitru = "noitru";

			// Token: 0x0400033C RID: 828
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x0400033D RID: 829
			public static string TenPhongkham = "ten_phongkham";

			// Token: 0x0400033E RID: 830
			public static string Mach = "mach";

			// Token: 0x0400033F RID: 831
			public static string Nhietdo = "nhietdo";

			// Token: 0x04000340 RID: 832
			public static string Huyetap = "huyetap";

			// Token: 0x04000341 RID: 833
			public static string Nhiptim = "nhiptim";

			// Token: 0x04000342 RID: 834
			public static string Nhiptho = "nhiptho";

			// Token: 0x04000343 RID: 835
			public static string Cannang = "cannang";

			// Token: 0x04000344 RID: 836
			public static string Chieucao = "chieucao";

			// Token: 0x04000345 RID: 837
			public static string Nhommau = "nhommau";

			// Token: 0x04000346 RID: 838
			public static string Ketluan = "ketluan";

			// Token: 0x04000347 RID: 839
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x04000348 RID: 840
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x04000349 RID: 841
			public static string SoNgayhen = "so_ngayhen";

			// Token: 0x0400034A RID: 842
			public static string TrieuchungBandau = "trieuchung_bandau";

			// Token: 0x0400034B RID: 843
			public static string Chandoan = "chandoan";

			// Token: 0x0400034C RID: 844
			public static string ChandoanKemtheo = "chandoan_kemtheo";

			// Token: 0x0400034D RID: 845
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x0400034E RID: 846
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x0400034F RID: 847
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000350 RID: 848
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000351 RID: 849
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000352 RID: 850
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000353 RID: 851
			public static string PhanungSautiemchung = "phanung_sautiemchung";

			// Token: 0x04000354 RID: 852
			public static string KPL1 = "KPL1";

			// Token: 0x04000355 RID: 853
			public static string KPL2 = "KPL2";

			// Token: 0x04000356 RID: 854
			public static string KPL3 = "KPL3";

			// Token: 0x04000357 RID: 855
			public static string KPL4 = "KPL4";

			// Token: 0x04000358 RID: 856
			public static string KPL5 = "KPL5";

			// Token: 0x04000359 RID: 857
			public static string KPL6 = "KPL6";

			// Token: 0x0400035A RID: 858
			public static string KPL7 = "KPL7";

			// Token: 0x0400035B RID: 859
			public static string KPL8 = "KPL8";

			// Token: 0x0400035C RID: 860
			public static string KL1 = "KL1";

			// Token: 0x0400035D RID: 861
			public static string KL2 = "KL2";

			// Token: 0x0400035E RID: 862
			public static string KL3 = "KL3";

			// Token: 0x0400035F RID: 863
			public static string KetluanNguyennhan = "ketluan_nguyennhan";

			// Token: 0x04000360 RID: 864
			public static string NhanXet = "nhan_xet";

			// Token: 0x04000361 RID: 865
			public static string ChongchidinhKhac = "chongchidinh_khac";
		}
	}
}
