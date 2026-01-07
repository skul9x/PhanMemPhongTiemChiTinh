using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B7 RID: 183
	[Serializable]
	public class KcbChandoanKetluan : ActiveRecord<KcbChandoanKetluan>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600166D RID: 5741 RVA: 0x00053244 File Offset: 0x00051444
		public KcbChandoanKetluan()
		{
			KcbChandoanKetluan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x00053263 File Offset: 0x00051463
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x00053270 File Offset: 0x00051470
		public KcbChandoanKetluan(bool useDatabaseDefaults)
		{
			KcbChandoanKetluan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x000532A2 File Offset: 0x000514A2
		public KcbChandoanKetluan(object keyID)
		{
			KcbChandoanKetluan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x000532C2 File Offset: 0x000514C2
		public KcbChandoanKetluan(string columnName, object columnValue)
		{
			KcbChandoanKetluan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x000532E3 File Offset: 0x000514E3
		protected static void SetSQLProps()
		{
			KcbChandoanKetluan.GetTableSchema();
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x000532EC File Offset: 0x000514EC
		public static Query CreateQuery()
		{
			return new Query(KcbChandoanKetluan.Schema);
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001674 RID: 5748 RVA: 0x00053308 File Offset: 0x00051508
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

		// Token: 0x06001675 RID: 5749 RVA: 0x00053334 File Offset: 0x00051534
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
				TableSchema.TableColumn tableColumn55 = new TableSchema.TableColumn(table);
				tableColumn55.ColumnName = "chedo_dinhduong";
				tableColumn55.DataType = DbType.String;
				tableColumn55.MaxLength = 1000;
				tableColumn55.AutoIncrement = false;
				tableColumn55.IsNullable = true;
				tableColumn55.IsPrimaryKey = false;
				tableColumn55.IsForeignKey = false;
				tableColumn55.IsReadOnly = false;
				tableColumn55.DefaultSetting = "";
				tableColumn55.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn55);
				TableSchema.TableColumn tableColumn56 = new TableSchema.TableColumn(table);
				tableColumn56.ColumnName = "mota_benhchinh";
				tableColumn56.DataType = DbType.String;
				tableColumn56.MaxLength = 100;
				tableColumn56.AutoIncrement = false;
				tableColumn56.IsNullable = true;
				tableColumn56.IsPrimaryKey = false;
				tableColumn56.IsForeignKey = false;
				tableColumn56.IsReadOnly = false;
				tableColumn56.DefaultSetting = "";
				tableColumn56.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn56);
				TableSchema.TableColumn tableColumn57 = new TableSchema.TableColumn(table);
				tableColumn57.ColumnName = "chiso_ibm";
				tableColumn57.DataType = DbType.Decimal;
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
				tableColumn58.ColumnName = "nhanap_mp";
				tableColumn58.DataType = DbType.AnsiString;
				tableColumn58.MaxLength = 10;
				tableColumn58.AutoIncrement = false;
				tableColumn58.IsNullable = true;
				tableColumn58.IsPrimaryKey = false;
				tableColumn58.IsForeignKey = false;
				tableColumn58.IsReadOnly = false;
				tableColumn58.DefaultSetting = "";
				tableColumn58.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn58);
				TableSchema.TableColumn tableColumn59 = new TableSchema.TableColumn(table);
				tableColumn59.ColumnName = "nhanap_mt";
				tableColumn59.DataType = DbType.AnsiString;
				tableColumn59.MaxLength = 10;
				tableColumn59.AutoIncrement = false;
				tableColumn59.IsNullable = true;
				tableColumn59.IsPrimaryKey = false;
				tableColumn59.IsForeignKey = false;
				tableColumn59.IsReadOnly = false;
				tableColumn59.DefaultSetting = "";
				tableColumn59.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn59);
				TableSchema.TableColumn tableColumn60 = new TableSchema.TableColumn(table);
				tableColumn60.ColumnName = "thiluc_mp";
				tableColumn60.DataType = DbType.AnsiString;
				tableColumn60.MaxLength = 10;
				tableColumn60.AutoIncrement = false;
				tableColumn60.IsNullable = true;
				tableColumn60.IsPrimaryKey = false;
				tableColumn60.IsForeignKey = false;
				tableColumn60.IsReadOnly = false;
				tableColumn60.DefaultSetting = "";
				tableColumn60.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn60);
				TableSchema.TableColumn tableColumn61 = new TableSchema.TableColumn(table);
				tableColumn61.ColumnName = "thiluc_mt";
				tableColumn61.DataType = DbType.AnsiString;
				tableColumn61.MaxLength = 10;
				tableColumn61.AutoIncrement = false;
				tableColumn61.IsNullable = true;
				tableColumn61.IsPrimaryKey = false;
				tableColumn61.IsForeignKey = false;
				tableColumn61.IsReadOnly = false;
				tableColumn61.DefaultSetting = "";
				tableColumn61.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn61);
				TableSchema.TableColumn tableColumn62 = new TableSchema.TableColumn(table);
				tableColumn62.ColumnName = "KPL9";
				tableColumn62.DataType = DbType.Byte;
				tableColumn62.MaxLength = 0;
				tableColumn62.AutoIncrement = false;
				tableColumn62.IsNullable = true;
				tableColumn62.IsPrimaryKey = false;
				tableColumn62.IsForeignKey = false;
				tableColumn62.IsReadOnly = false;
				tableColumn62.DefaultSetting = "((0))";
				tableColumn62.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn62);
				TableSchema.TableColumn tableColumn63 = new TableSchema.TableColumn(table);
				tableColumn63.ColumnName = "KPL10";
				tableColumn63.DataType = DbType.Byte;
				tableColumn63.MaxLength = 0;
				tableColumn63.AutoIncrement = false;
				tableColumn63.IsNullable = true;
				tableColumn63.IsPrimaryKey = false;
				tableColumn63.IsForeignKey = false;
				tableColumn63.IsReadOnly = false;
				tableColumn63.DefaultSetting = "((0))";
				tableColumn63.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn63);
				TableSchema.TableColumn tableColumn64 = new TableSchema.TableColumn(table);
				tableColumn64.ColumnName = "ketqua_hbsag";
				tableColumn64.DataType = DbType.String;
				tableColumn64.MaxLength = 30;
				tableColumn64.AutoIncrement = false;
				tableColumn64.IsNullable = true;
				tableColumn64.IsPrimaryKey = false;
				tableColumn64.IsForeignKey = false;
				tableColumn64.IsReadOnly = false;
				tableColumn64.DefaultSetting = "";
				tableColumn64.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn64);
				TableSchema.TableColumn tableColumn65 = new TableSchema.TableColumn(table);
				tableColumn65.ColumnName = "KPL11";
				tableColumn65.DataType = DbType.Byte;
				tableColumn65.MaxLength = 0;
				tableColumn65.AutoIncrement = false;
				tableColumn65.IsNullable = true;
				tableColumn65.IsPrimaryKey = false;
				tableColumn65.IsForeignKey = false;
				tableColumn65.IsReadOnly = false;
				tableColumn65.DefaultSetting = "((0))";
				tableColumn65.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn65);
				TableSchema.TableColumn tableColumn66 = new TableSchema.TableColumn(table);
				tableColumn66.ColumnName = "lydo_sangloc";
				tableColumn66.DataType = DbType.String;
				tableColumn66.MaxLength = 100;
				tableColumn66.AutoIncrement = false;
				tableColumn66.IsNullable = true;
				tableColumn66.IsPrimaryKey = false;
				tableColumn66.IsForeignKey = false;
				tableColumn66.IsReadOnly = false;
				tableColumn66.DefaultSetting = "";
				tableColumn66.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn66);
				RecordBase<KcbChandoanKetluan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_chandoan_ketluan", table);
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x000553DC File Offset: 0x000535DC
		// (set) Token: 0x06001677 RID: 5751 RVA: 0x000553F9 File Offset: 0x000535F9
		[Bindable(true)]
		[XmlAttribute("IdChandoan")]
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

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x00055410 File Offset: 0x00053610
		// (set) Token: 0x06001679 RID: 5753 RVA: 0x0005542D File Offset: 0x0005362D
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

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x0600167A RID: 5754 RVA: 0x00055444 File Offset: 0x00053644
		// (set) Token: 0x0600167B RID: 5755 RVA: 0x00055461 File Offset: 0x00053661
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

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x0600167C RID: 5756 RVA: 0x00055478 File Offset: 0x00053678
		// (set) Token: 0x0600167D RID: 5757 RVA: 0x00055495 File Offset: 0x00053695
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

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x0600167E RID: 5758 RVA: 0x000554A8 File Offset: 0x000536A8
		// (set) Token: 0x0600167F RID: 5759 RVA: 0x000554C5 File Offset: 0x000536C5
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

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001680 RID: 5760 RVA: 0x000554DC File Offset: 0x000536DC
		// (set) Token: 0x06001681 RID: 5761 RVA: 0x000554F9 File Offset: 0x000536F9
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

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001682 RID: 5762 RVA: 0x00055510 File Offset: 0x00053710
		// (set) Token: 0x06001683 RID: 5763 RVA: 0x0005552D File Offset: 0x0005372D
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x00055540 File Offset: 0x00053740
		// (set) Token: 0x06001685 RID: 5765 RVA: 0x0005555D File Offset: 0x0005375D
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

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001686 RID: 5766 RVA: 0x00055574 File Offset: 0x00053774
		// (set) Token: 0x06001687 RID: 5767 RVA: 0x00055591 File Offset: 0x00053791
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

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001688 RID: 5768 RVA: 0x000555A4 File Offset: 0x000537A4
		// (set) Token: 0x06001689 RID: 5769 RVA: 0x000555C1 File Offset: 0x000537C1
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

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x000555D8 File Offset: 0x000537D8
		// (set) Token: 0x0600168B RID: 5771 RVA: 0x000555F5 File Offset: 0x000537F5
		[Bindable(true)]
		[XmlAttribute("IdKhoanoitru")]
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

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600168C RID: 5772 RVA: 0x0005560C File Offset: 0x0005380C
		// (set) Token: 0x0600168D RID: 5773 RVA: 0x00055629 File Offset: 0x00053829
		[Bindable(true)]
		[XmlAttribute("IdBuonggiuong")]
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

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x0600168E RID: 5774 RVA: 0x00055640 File Offset: 0x00053840
		// (set) Token: 0x0600168F RID: 5775 RVA: 0x0005565D File Offset: 0x0005385D
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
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

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001690 RID: 5776 RVA: 0x00055674 File Offset: 0x00053874
		// (set) Token: 0x06001691 RID: 5777 RVA: 0x00055691 File Offset: 0x00053891
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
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

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001692 RID: 5778 RVA: 0x000556A8 File Offset: 0x000538A8
		// (set) Token: 0x06001693 RID: 5779 RVA: 0x000556C5 File Offset: 0x000538C5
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

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001694 RID: 5780 RVA: 0x000556DC File Offset: 0x000538DC
		// (set) Token: 0x06001695 RID: 5781 RVA: 0x000556F9 File Offset: 0x000538F9
		[Bindable(true)]
		[XmlAttribute("Noitru")]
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

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001696 RID: 5782 RVA: 0x00055710 File Offset: 0x00053910
		// (set) Token: 0x06001697 RID: 5783 RVA: 0x0005572D File Offset: 0x0005392D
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

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x00055744 File Offset: 0x00053944
		// (set) Token: 0x06001699 RID: 5785 RVA: 0x00055761 File Offset: 0x00053961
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

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x00055774 File Offset: 0x00053974
		// (set) Token: 0x0600169B RID: 5787 RVA: 0x00055791 File Offset: 0x00053991
		[XmlAttribute("Mach")]
		[Bindable(true)]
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

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x0600169C RID: 5788 RVA: 0x000557A4 File Offset: 0x000539A4
		// (set) Token: 0x0600169D RID: 5789 RVA: 0x000557C1 File Offset: 0x000539C1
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

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x0600169E RID: 5790 RVA: 0x000557D4 File Offset: 0x000539D4
		// (set) Token: 0x0600169F RID: 5791 RVA: 0x000557F1 File Offset: 0x000539F1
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

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x060016A0 RID: 5792 RVA: 0x00055804 File Offset: 0x00053A04
		// (set) Token: 0x060016A1 RID: 5793 RVA: 0x00055821 File Offset: 0x00053A21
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

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x060016A2 RID: 5794 RVA: 0x00055834 File Offset: 0x00053A34
		// (set) Token: 0x060016A3 RID: 5795 RVA: 0x00055851 File Offset: 0x00053A51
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

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x060016A4 RID: 5796 RVA: 0x00055864 File Offset: 0x00053A64
		// (set) Token: 0x060016A5 RID: 5797 RVA: 0x00055881 File Offset: 0x00053A81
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

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x060016A6 RID: 5798 RVA: 0x00055894 File Offset: 0x00053A94
		// (set) Token: 0x060016A7 RID: 5799 RVA: 0x000558B1 File Offset: 0x00053AB1
		[XmlAttribute("Chieucao")]
		[Bindable(true)]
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

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x060016A8 RID: 5800 RVA: 0x000558C4 File Offset: 0x00053AC4
		// (set) Token: 0x060016A9 RID: 5801 RVA: 0x000558E1 File Offset: 0x00053AE1
		[XmlAttribute("Nhommau")]
		[Bindable(true)]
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

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x060016AA RID: 5802 RVA: 0x000558F4 File Offset: 0x00053AF4
		// (set) Token: 0x060016AB RID: 5803 RVA: 0x00055911 File Offset: 0x00053B11
		[Bindable(true)]
		[XmlAttribute("Ketluan")]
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

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x060016AC RID: 5804 RVA: 0x00055924 File Offset: 0x00053B24
		// (set) Token: 0x060016AD RID: 5805 RVA: 0x00055941 File Offset: 0x00053B41
		[XmlAttribute("HuongDieutri")]
		[Bindable(true)]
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

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x060016AE RID: 5806 RVA: 0x00055954 File Offset: 0x00053B54
		// (set) Token: 0x060016AF RID: 5807 RVA: 0x00055971 File Offset: 0x00053B71
		[XmlAttribute("SongayDieutri")]
		[Bindable(true)]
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

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x060016B0 RID: 5808 RVA: 0x00055988 File Offset: 0x00053B88
		// (set) Token: 0x060016B1 RID: 5809 RVA: 0x000559A5 File Offset: 0x00053BA5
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

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x060016B2 RID: 5810 RVA: 0x000559BC File Offset: 0x00053BBC
		// (set) Token: 0x060016B3 RID: 5811 RVA: 0x000559D9 File Offset: 0x00053BD9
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

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x060016B4 RID: 5812 RVA: 0x000559EC File Offset: 0x00053BEC
		// (set) Token: 0x060016B5 RID: 5813 RVA: 0x00055A09 File Offset: 0x00053C09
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

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x060016B6 RID: 5814 RVA: 0x00055A1C File Offset: 0x00053C1C
		// (set) Token: 0x060016B7 RID: 5815 RVA: 0x00055A39 File Offset: 0x00053C39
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

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x060016B8 RID: 5816 RVA: 0x00055A4C File Offset: 0x00053C4C
		// (set) Token: 0x060016B9 RID: 5817 RVA: 0x00055A69 File Offset: 0x00053C69
		[XmlAttribute("MabenhChinh")]
		[Bindable(true)]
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

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x00055A7C File Offset: 0x00053C7C
		// (set) Token: 0x060016BB RID: 5819 RVA: 0x00055A99 File Offset: 0x00053C99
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

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x060016BC RID: 5820 RVA: 0x00055AAC File Offset: 0x00053CAC
		// (set) Token: 0x060016BD RID: 5821 RVA: 0x00055AC9 File Offset: 0x00053CC9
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

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x00055ADC File Offset: 0x00053CDC
		// (set) Token: 0x060016BF RID: 5823 RVA: 0x00055AF9 File Offset: 0x00053CF9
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

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x00055B0C File Offset: 0x00053D0C
		// (set) Token: 0x060016C1 RID: 5825 RVA: 0x00055B29 File Offset: 0x00053D29
		[XmlAttribute("TenMaytao")]
		[Bindable(true)]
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

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x00055B3C File Offset: 0x00053D3C
		// (set) Token: 0x060016C3 RID: 5827 RVA: 0x00055B59 File Offset: 0x00053D59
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

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x00055B6C File Offset: 0x00053D6C
		// (set) Token: 0x060016C5 RID: 5829 RVA: 0x00055B89 File Offset: 0x00053D89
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

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x00055B9C File Offset: 0x00053D9C
		// (set) Token: 0x060016C7 RID: 5831 RVA: 0x00055BB9 File Offset: 0x00053DB9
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

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x060016C8 RID: 5832 RVA: 0x00055BD0 File Offset: 0x00053DD0
		// (set) Token: 0x060016C9 RID: 5833 RVA: 0x00055BED File Offset: 0x00053DED
		[XmlAttribute("KPL2")]
		[Bindable(true)]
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

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x060016CA RID: 5834 RVA: 0x00055C04 File Offset: 0x00053E04
		// (set) Token: 0x060016CB RID: 5835 RVA: 0x00055C21 File Offset: 0x00053E21
		[Bindable(true)]
		[XmlAttribute("KPL3")]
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

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x060016CC RID: 5836 RVA: 0x00055C38 File Offset: 0x00053E38
		// (set) Token: 0x060016CD RID: 5837 RVA: 0x00055C55 File Offset: 0x00053E55
		[Bindable(true)]
		[XmlAttribute("KPL4")]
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

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x00055C6C File Offset: 0x00053E6C
		// (set) Token: 0x060016CF RID: 5839 RVA: 0x00055C89 File Offset: 0x00053E89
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

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x00055CA0 File Offset: 0x00053EA0
		// (set) Token: 0x060016D1 RID: 5841 RVA: 0x00055CBD File Offset: 0x00053EBD
		[XmlAttribute("KPL6")]
		[Bindable(true)]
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

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x00055CD4 File Offset: 0x00053ED4
		// (set) Token: 0x060016D3 RID: 5843 RVA: 0x00055CF1 File Offset: 0x00053EF1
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

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x00055D08 File Offset: 0x00053F08
		// (set) Token: 0x060016D5 RID: 5845 RVA: 0x00055D25 File Offset: 0x00053F25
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

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060016D6 RID: 5846 RVA: 0x00055D3C File Offset: 0x00053F3C
		// (set) Token: 0x060016D7 RID: 5847 RVA: 0x00055D59 File Offset: 0x00053F59
		[Bindable(true)]
		[XmlAttribute("KL1")]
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

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x00055D70 File Offset: 0x00053F70
		// (set) Token: 0x060016D9 RID: 5849 RVA: 0x00055D8D File Offset: 0x00053F8D
		[XmlAttribute("KL2")]
		[Bindable(true)]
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

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x060016DA RID: 5850 RVA: 0x00055DA4 File Offset: 0x00053FA4
		// (set) Token: 0x060016DB RID: 5851 RVA: 0x00055DC1 File Offset: 0x00053FC1
		[XmlAttribute("KL3")]
		[Bindable(true)]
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

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x060016DC RID: 5852 RVA: 0x00055DD8 File Offset: 0x00053FD8
		// (set) Token: 0x060016DD RID: 5853 RVA: 0x00055DF5 File Offset: 0x00053FF5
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

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x060016DE RID: 5854 RVA: 0x00055E08 File Offset: 0x00054008
		// (set) Token: 0x060016DF RID: 5855 RVA: 0x00055E25 File Offset: 0x00054025
		[Bindable(true)]
		[XmlAttribute("NhanXet")]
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

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00055E38 File Offset: 0x00054038
		// (set) Token: 0x060016E1 RID: 5857 RVA: 0x00055E55 File Offset: 0x00054055
		[XmlAttribute("ChongchidinhKhac")]
		[Bindable(true)]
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

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x060016E2 RID: 5858 RVA: 0x00055E68 File Offset: 0x00054068
		// (set) Token: 0x060016E3 RID: 5859 RVA: 0x00055E85 File Offset: 0x00054085
		[Bindable(true)]
		[XmlAttribute("ChedoDinhduong")]
		public string ChedoDinhduong
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.ChedoDinhduong);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.ChedoDinhduong, value);
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x060016E4 RID: 5860 RVA: 0x00055E98 File Offset: 0x00054098
		// (set) Token: 0x060016E5 RID: 5861 RVA: 0x00055EB5 File Offset: 0x000540B5
		[Bindable(true)]
		[XmlAttribute("MotaBenhchinh")]
		public string MotaBenhchinh
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.MotaBenhchinh);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.MotaBenhchinh, value);
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x060016E6 RID: 5862 RVA: 0x00055EC8 File Offset: 0x000540C8
		// (set) Token: 0x060016E7 RID: 5863 RVA: 0x00055EE5 File Offset: 0x000540E5
		[Bindable(true)]
		[XmlAttribute("ChisoIbm")]
		public decimal? ChisoIbm
		{
			get
			{
				return base.GetColumnValue<decimal?>(KcbChandoanKetluan.Columns.ChisoIbm);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.ChisoIbm, value);
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x060016E8 RID: 5864 RVA: 0x00055EFC File Offset: 0x000540FC
		// (set) Token: 0x060016E9 RID: 5865 RVA: 0x00055F19 File Offset: 0x00054119
		[Bindable(true)]
		[XmlAttribute("NhanapMp")]
		public string NhanapMp
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.NhanapMp);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.NhanapMp, value);
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x00055F2C File Offset: 0x0005412C
		// (set) Token: 0x060016EB RID: 5867 RVA: 0x00055F49 File Offset: 0x00054149
		[Bindable(true)]
		[XmlAttribute("NhanapMt")]
		public string NhanapMt
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.NhanapMt);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.NhanapMt, value);
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x00055F5C File Offset: 0x0005415C
		// (set) Token: 0x060016ED RID: 5869 RVA: 0x00055F79 File Offset: 0x00054179
		[XmlAttribute("ThilucMp")]
		[Bindable(true)]
		public string ThilucMp
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.ThilucMp);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.ThilucMp, value);
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x00055F8C File Offset: 0x0005418C
		// (set) Token: 0x060016EF RID: 5871 RVA: 0x00055FA9 File Offset: 0x000541A9
		[Bindable(true)]
		[XmlAttribute("ThilucMt")]
		public string ThilucMt
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.ThilucMt);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.ThilucMt, value);
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x060016F0 RID: 5872 RVA: 0x00055FBC File Offset: 0x000541BC
		// (set) Token: 0x060016F1 RID: 5873 RVA: 0x00055FD9 File Offset: 0x000541D9
		[XmlAttribute("KPL9")]
		[Bindable(true)]
		public byte? KPL9
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL9);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL9, value);
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x060016F2 RID: 5874 RVA: 0x00055FF0 File Offset: 0x000541F0
		// (set) Token: 0x060016F3 RID: 5875 RVA: 0x0005600D File Offset: 0x0005420D
		[XmlAttribute("KPL10")]
		[Bindable(true)]
		public byte? KPL10
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL10);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL10, value);
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x060016F4 RID: 5876 RVA: 0x00056024 File Offset: 0x00054224
		// (set) Token: 0x060016F5 RID: 5877 RVA: 0x00056041 File Offset: 0x00054241
		[Bindable(true)]
		[XmlAttribute("KetquaHbsag")]
		public string KetquaHbsag
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.KetquaHbsag);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KetquaHbsag, value);
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x060016F6 RID: 5878 RVA: 0x00056054 File Offset: 0x00054254
		// (set) Token: 0x060016F7 RID: 5879 RVA: 0x00056071 File Offset: 0x00054271
		[Bindable(true)]
		[XmlAttribute("KPL11")]
		public byte? KPL11
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbChandoanKetluan.Columns.KPL11);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.KPL11, value);
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x060016F8 RID: 5880 RVA: 0x00056088 File Offset: 0x00054288
		// (set) Token: 0x060016F9 RID: 5881 RVA: 0x000560A5 File Offset: 0x000542A5
		[XmlAttribute("LydoSangloc")]
		[Bindable(true)]
		public string LydoSangloc
		{
			get
			{
				return base.GetColumnValue<string>(KcbChandoanKetluan.Columns.LydoSangloc);
			}
			set
			{
				base.SetColumnValue(KcbChandoanKetluan.Columns.LydoSangloc, value);
			}
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x000560B8 File Offset: 0x000542B8
		public static void Insert(long varIdKham, long varIdBenhnhan, string varMaLuotkham, short varIdBacsikham, DateTime varNgayChandoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varIdKhoanoitru, long? varIdBuonggiuong, short? varIdBuong, short? varIdGiuong, long? varIdPhieudieutri, byte varNoitru, int? varIdPhongkham, string varTenPhongkham, string varMach, string varNhietdo, string varHuyetap, string varNhiptim, string varNhiptho, string varCannang, string varChieucao, string varNhommau, string varKetluan, string varHuongDieutri, short? varSongayDieutri, short? varSoNgayhen, string varTrieuchungBandau, string varChandoan, string varChandoanKemtheo, string varMabenhChinh, string varMabenhPhu, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varPhanungSautiemchung, byte? varKPL1, byte? varKPL2, byte? varKPL3, byte? varKPL4, byte? varKPL5, byte? varKPL6, byte? varKPL7, byte? varKPL8, byte? varKL1, byte? varKL2, byte? varKL3, string varKetluanNguyennhan, string varNhanXet, string varChongchidinhKhac, string varChedoDinhduong, string varMotaBenhchinh, decimal? varChisoIbm, string varNhanapMp, string varNhanapMt, string varThilucMp, string varThilucMt, byte? varKPL9, byte? varKPL10, string varKetquaHbsag, byte? varKPL11, string varLydoSangloc)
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
			kcbChandoanKetluan.ChedoDinhduong = varChedoDinhduong;
			kcbChandoanKetluan.MotaBenhchinh = varMotaBenhchinh;
			kcbChandoanKetluan.ChisoIbm = varChisoIbm;
			kcbChandoanKetluan.NhanapMp = varNhanapMp;
			kcbChandoanKetluan.NhanapMt = varNhanapMt;
			kcbChandoanKetluan.ThilucMp = varThilucMp;
			kcbChandoanKetluan.ThilucMt = varThilucMt;
			kcbChandoanKetluan.KPL9 = varKPL9;
			kcbChandoanKetluan.KPL10 = varKPL10;
			kcbChandoanKetluan.KetquaHbsag = varKetquaHbsag;
			kcbChandoanKetluan.KPL11 = varKPL11;
			kcbChandoanKetluan.LydoSangloc = varLydoSangloc;
			if (HttpContext.Current != null)
			{
				kcbChandoanKetluan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbChandoanKetluan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x00056350 File Offset: 0x00054550
		public static void Update(long varIdChandoan, long varIdKham, long varIdBenhnhan, string varMaLuotkham, short varIdBacsikham, DateTime varNgayChandoan, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varIdKhoanoitru, long? varIdBuonggiuong, short? varIdBuong, short? varIdGiuong, long? varIdPhieudieutri, byte varNoitru, int? varIdPhongkham, string varTenPhongkham, string varMach, string varNhietdo, string varHuyetap, string varNhiptim, string varNhiptho, string varCannang, string varChieucao, string varNhommau, string varKetluan, string varHuongDieutri, short? varSongayDieutri, short? varSoNgayhen, string varTrieuchungBandau, string varChandoan, string varChandoanKemtheo, string varMabenhChinh, string varMabenhPhu, string varIpMaytao, string varIpMaysua, string varTenMaytao, string varTenMaysua, string varPhanungSautiemchung, byte? varKPL1, byte? varKPL2, byte? varKPL3, byte? varKPL4, byte? varKPL5, byte? varKPL6, byte? varKPL7, byte? varKPL8, byte? varKL1, byte? varKL2, byte? varKL3, string varKetluanNguyennhan, string varNhanXet, string varChongchidinhKhac, string varChedoDinhduong, string varMotaBenhchinh, decimal? varChisoIbm, string varNhanapMp, string varNhanapMt, string varThilucMp, string varThilucMt, byte? varKPL9, byte? varKPL10, string varKetquaHbsag, byte? varKPL11, string varLydoSangloc)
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
			kcbChandoanKetluan.ChedoDinhduong = varChedoDinhduong;
			kcbChandoanKetluan.MotaBenhchinh = varMotaBenhchinh;
			kcbChandoanKetluan.ChisoIbm = varChisoIbm;
			kcbChandoanKetluan.NhanapMp = varNhanapMp;
			kcbChandoanKetluan.NhanapMt = varNhanapMt;
			kcbChandoanKetluan.ThilucMp = varThilucMp;
			kcbChandoanKetluan.ThilucMt = varThilucMt;
			kcbChandoanKetluan.KPL9 = varKPL9;
			kcbChandoanKetluan.KPL10 = varKPL10;
			kcbChandoanKetluan.KetquaHbsag = varKetquaHbsag;
			kcbChandoanKetluan.KPL11 = varKPL11;
			kcbChandoanKetluan.LydoSangloc = varLydoSangloc;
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

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x060016FC RID: 5884 RVA: 0x000565FC File Offset: 0x000547FC
		public static TableSchema.TableColumn IdChandoanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[0];
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x00056620 File Offset: 0x00054820
		public static TableSchema.TableColumn IdKhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[1];
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x00056644 File Offset: 0x00054844
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[2];
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x00056668 File Offset: 0x00054868
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[3];
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001700 RID: 5888 RVA: 0x0005668C File Offset: 0x0005488C
		public static TableSchema.TableColumn IdBacsikhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[4];
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001701 RID: 5889 RVA: 0x000566B0 File Offset: 0x000548B0
		public static TableSchema.TableColumn NgayChandoanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[5];
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001702 RID: 5890 RVA: 0x000566D4 File Offset: 0x000548D4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[6];
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x000566F8 File Offset: 0x000548F8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[7];
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x0005671C File Offset: 0x0005491C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[8];
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x00056740 File Offset: 0x00054940
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[9];
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001706 RID: 5894 RVA: 0x00056764 File Offset: 0x00054964
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[10];
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x00056788 File Offset: 0x00054988
		public static TableSchema.TableColumn IdBuonggiuongColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[11];
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x000567AC File Offset: 0x000549AC
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[12];
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001709 RID: 5897 RVA: 0x000567D0 File Offset: 0x000549D0
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[13];
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x0600170A RID: 5898 RVA: 0x000567F4 File Offset: 0x000549F4
		public static TableSchema.TableColumn IdPhieudieutriColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[14];
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x0600170B RID: 5899 RVA: 0x00056818 File Offset: 0x00054A18
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[15];
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x0600170C RID: 5900 RVA: 0x0005683C File Offset: 0x00054A3C
		public static TableSchema.TableColumn IdPhongkhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[16];
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x0600170D RID: 5901 RVA: 0x00056860 File Offset: 0x00054A60
		public static TableSchema.TableColumn TenPhongkhamColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[17];
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x0600170E RID: 5902 RVA: 0x00056884 File Offset: 0x00054A84
		public static TableSchema.TableColumn MachColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[18];
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x000568A8 File Offset: 0x00054AA8
		public static TableSchema.TableColumn NhietdoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[19];
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001710 RID: 5904 RVA: 0x000568CC File Offset: 0x00054ACC
		public static TableSchema.TableColumn HuyetapColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[20];
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001711 RID: 5905 RVA: 0x000568F0 File Offset: 0x00054AF0
		public static TableSchema.TableColumn NhiptimColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[21];
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001712 RID: 5906 RVA: 0x00056914 File Offset: 0x00054B14
		public static TableSchema.TableColumn NhipthoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[22];
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x00056938 File Offset: 0x00054B38
		public static TableSchema.TableColumn CannangColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[23];
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x0005695C File Offset: 0x00054B5C
		public static TableSchema.TableColumn ChieucaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[24];
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001715 RID: 5909 RVA: 0x00056980 File Offset: 0x00054B80
		public static TableSchema.TableColumn NhommauColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[25];
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x000569A4 File Offset: 0x00054BA4
		public static TableSchema.TableColumn KetluanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[26];
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x000569C8 File Offset: 0x00054BC8
		public static TableSchema.TableColumn HuongDieutriColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[27];
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x000569EC File Offset: 0x00054BEC
		public static TableSchema.TableColumn SongayDieutriColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[28];
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x00056A10 File Offset: 0x00054C10
		public static TableSchema.TableColumn SoNgayhenColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[29];
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x00056A34 File Offset: 0x00054C34
		public static TableSchema.TableColumn TrieuchungBandauColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[30];
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x0600171B RID: 5915 RVA: 0x00056A58 File Offset: 0x00054C58
		public static TableSchema.TableColumn ChandoanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[31];
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x0600171C RID: 5916 RVA: 0x00056A7C File Offset: 0x00054C7C
		public static TableSchema.TableColumn ChandoanKemtheoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[32];
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x00056AA0 File Offset: 0x00054CA0
		public static TableSchema.TableColumn MabenhChinhColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[33];
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x0600171E RID: 5918 RVA: 0x00056AC4 File Offset: 0x00054CC4
		public static TableSchema.TableColumn MabenhPhuColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[34];
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x00056AE8 File Offset: 0x00054CE8
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[35];
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001720 RID: 5920 RVA: 0x00056B0C File Offset: 0x00054D0C
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[36];
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x00056B30 File Offset: 0x00054D30
		public static TableSchema.TableColumn TenMaytaoColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[37];
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001722 RID: 5922 RVA: 0x00056B54 File Offset: 0x00054D54
		public static TableSchema.TableColumn TenMaysuaColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[38];
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001723 RID: 5923 RVA: 0x00056B78 File Offset: 0x00054D78
		public static TableSchema.TableColumn PhanungSautiemchungColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[39];
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001724 RID: 5924 RVA: 0x00056B9C File Offset: 0x00054D9C
		public static TableSchema.TableColumn KPL1Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[40];
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001725 RID: 5925 RVA: 0x00056BC0 File Offset: 0x00054DC0
		public static TableSchema.TableColumn KPL2Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[41];
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001726 RID: 5926 RVA: 0x00056BE4 File Offset: 0x00054DE4
		public static TableSchema.TableColumn KPL3Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[42];
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x00056C08 File Offset: 0x00054E08
		public static TableSchema.TableColumn KPL4Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[43];
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x00056C2C File Offset: 0x00054E2C
		public static TableSchema.TableColumn KPL5Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[44];
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001729 RID: 5929 RVA: 0x00056C50 File Offset: 0x00054E50
		public static TableSchema.TableColumn KPL6Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[45];
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x0600172A RID: 5930 RVA: 0x00056C74 File Offset: 0x00054E74
		public static TableSchema.TableColumn KPL7Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[46];
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x00056C98 File Offset: 0x00054E98
		public static TableSchema.TableColumn KPL8Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[47];
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x00056CBC File Offset: 0x00054EBC
		public static TableSchema.TableColumn KL1Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[48];
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x00056CE0 File Offset: 0x00054EE0
		public static TableSchema.TableColumn KL2Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[49];
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x0600172E RID: 5934 RVA: 0x00056D04 File Offset: 0x00054F04
		public static TableSchema.TableColumn KL3Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[50];
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x00056D28 File Offset: 0x00054F28
		public static TableSchema.TableColumn KetluanNguyennhanColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[51];
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x00056D4C File Offset: 0x00054F4C
		public static TableSchema.TableColumn NhanXetColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[52];
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x00056D70 File Offset: 0x00054F70
		public static TableSchema.TableColumn ChongchidinhKhacColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[53];
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x00056D94 File Offset: 0x00054F94
		public static TableSchema.TableColumn ChedoDinhduongColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[54];
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x00056DB8 File Offset: 0x00054FB8
		public static TableSchema.TableColumn MotaBenhchinhColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[55];
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x00056DDC File Offset: 0x00054FDC
		public static TableSchema.TableColumn ChisoIbmColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[56];
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x00056E00 File Offset: 0x00055000
		public static TableSchema.TableColumn NhanapMpColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[57];
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x00056E24 File Offset: 0x00055024
		public static TableSchema.TableColumn NhanapMtColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[58];
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x00056E48 File Offset: 0x00055048
		public static TableSchema.TableColumn ThilucMpColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[59];
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x00056E6C File Offset: 0x0005506C
		public static TableSchema.TableColumn ThilucMtColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[60];
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x00056E90 File Offset: 0x00055090
		public static TableSchema.TableColumn KPL9Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[61];
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x00056EB4 File Offset: 0x000550B4
		public static TableSchema.TableColumn KPL10Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[62];
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x00056ED8 File Offset: 0x000550D8
		public static TableSchema.TableColumn KetquaHbsagColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[63];
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x00056EFC File Offset: 0x000550FC
		public static TableSchema.TableColumn KPL11Column
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[64];
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x00056F20 File Offset: 0x00055120
		public static TableSchema.TableColumn LydoSanglocColumn
		{
			get
			{
				return KcbChandoanKetluan.Schema.Columns[65];
			}
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x00056F44 File Offset: 0x00055144
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x00056F5C File Offset: 0x0005515C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x00056F74 File Offset: 0x00055174
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x00056F7C File Offset: 0x0005517C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x00056F85 File Offset: 0x00055185
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x00056F8E File Offset: 0x0005518E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x00056F98 File Offset: 0x00055198
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x00056FB0 File Offset: 0x000551B0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x00056FC8 File Offset: 0x000551C8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x00056FE0 File Offset: 0x000551E0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x00056FF8 File Offset: 0x000551F8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x00057010 File Offset: 0x00055210
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x00057027 File Offset: 0x00055227
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0005702F File Offset: 0x0005522F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x00057037 File Offset: 0x00055237
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x00057040 File Offset: 0x00055240
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x00057058 File Offset: 0x00055258
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x00057070 File Offset: 0x00055270
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x00057088 File Offset: 0x00055288
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x0005709F File Offset: 0x0005529F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x000570AC File Offset: 0x000552AC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000570C4 File Offset: 0x000552C4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x000570DC File Offset: 0x000552DC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000570F4 File Offset: 0x000552F4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x0005710C File Offset: 0x0005530C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x00057124 File Offset: 0x00055324
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x00057130 File Offset: 0x00055330
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x00057147 File Offset: 0x00055347
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x00057150 File Offset: 0x00055350
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x0005715C File Offset: 0x0005535C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x00057173 File Offset: 0x00055373
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0005717B File Offset: 0x0005537B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x00057183 File Offset: 0x00055383
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x0005718C File Offset: 0x0005538C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x000571A3 File Offset: 0x000553A3
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x000571AC File Offset: 0x000553AC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x000571C3 File Offset: 0x000553C3
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x000571CC File Offset: 0x000553CC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x000571E4 File Offset: 0x000553E4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x000571FC File Offset: 0x000553FC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000B8 RID: 184
		public struct Columns
		{
			// Token: 0x040004E0 RID: 1248
			public static string IdChandoan = "id_chandoan";

			// Token: 0x040004E1 RID: 1249
			public static string IdKham = "id_kham";

			// Token: 0x040004E2 RID: 1250
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040004E3 RID: 1251
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040004E4 RID: 1252
			public static string IdBacsikham = "id_bacsikham";

			// Token: 0x040004E5 RID: 1253
			public static string NgayChandoan = "ngay_chandoan";

			// Token: 0x040004E6 RID: 1254
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040004E7 RID: 1255
			public static string NgayTao = "ngay_tao";

			// Token: 0x040004E8 RID: 1256
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040004E9 RID: 1257
			public static string NgaySua = "ngay_sua";

			// Token: 0x040004EA RID: 1258
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x040004EB RID: 1259
			public static string IdBuonggiuong = "id_buonggiuong";

			// Token: 0x040004EC RID: 1260
			public static string IdBuong = "id_buong";

			// Token: 0x040004ED RID: 1261
			public static string IdGiuong = "id_giuong";

			// Token: 0x040004EE RID: 1262
			public static string IdPhieudieutri = "id_phieudieutri";

			// Token: 0x040004EF RID: 1263
			public static string Noitru = "noitru";

			// Token: 0x040004F0 RID: 1264
			public static string IdPhongkham = "id_phongkham";

			// Token: 0x040004F1 RID: 1265
			public static string TenPhongkham = "ten_phongkham";

			// Token: 0x040004F2 RID: 1266
			public static string Mach = "mach";

			// Token: 0x040004F3 RID: 1267
			public static string Nhietdo = "nhietdo";

			// Token: 0x040004F4 RID: 1268
			public static string Huyetap = "huyetap";

			// Token: 0x040004F5 RID: 1269
			public static string Nhiptim = "nhiptim";

			// Token: 0x040004F6 RID: 1270
			public static string Nhiptho = "nhiptho";

			// Token: 0x040004F7 RID: 1271
			public static string Cannang = "cannang";

			// Token: 0x040004F8 RID: 1272
			public static string Chieucao = "chieucao";

			// Token: 0x040004F9 RID: 1273
			public static string Nhommau = "nhommau";

			// Token: 0x040004FA RID: 1274
			public static string Ketluan = "ketluan";

			// Token: 0x040004FB RID: 1275
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x040004FC RID: 1276
			public static string SongayDieutri = "songay_dieutri";

			// Token: 0x040004FD RID: 1277
			public static string SoNgayhen = "so_ngayhen";

			// Token: 0x040004FE RID: 1278
			public static string TrieuchungBandau = "trieuchung_bandau";

			// Token: 0x040004FF RID: 1279
			public static string Chandoan = "chandoan";

			// Token: 0x04000500 RID: 1280
			public static string ChandoanKemtheo = "chandoan_kemtheo";

			// Token: 0x04000501 RID: 1281
			public static string MabenhChinh = "mabenh_chinh";

			// Token: 0x04000502 RID: 1282
			public static string MabenhPhu = "mabenh_phu";

			// Token: 0x04000503 RID: 1283
			public static string IpMaytao = "ip_maytao";

			// Token: 0x04000504 RID: 1284
			public static string IpMaysua = "ip_maysua";

			// Token: 0x04000505 RID: 1285
			public static string TenMaytao = "ten_maytao";

			// Token: 0x04000506 RID: 1286
			public static string TenMaysua = "ten_maysua";

			// Token: 0x04000507 RID: 1287
			public static string PhanungSautiemchung = "phanung_sautiemchung";

			// Token: 0x04000508 RID: 1288
			public static string KPL1 = "KPL1";

			// Token: 0x04000509 RID: 1289
			public static string KPL2 = "KPL2";

			// Token: 0x0400050A RID: 1290
			public static string KPL3 = "KPL3";

			// Token: 0x0400050B RID: 1291
			public static string KPL4 = "KPL4";

			// Token: 0x0400050C RID: 1292
			public static string KPL5 = "KPL5";

			// Token: 0x0400050D RID: 1293
			public static string KPL6 = "KPL6";

			// Token: 0x0400050E RID: 1294
			public static string KPL7 = "KPL7";

			// Token: 0x0400050F RID: 1295
			public static string KPL8 = "KPL8";

			// Token: 0x04000510 RID: 1296
			public static string KL1 = "KL1";

			// Token: 0x04000511 RID: 1297
			public static string KL2 = "KL2";

			// Token: 0x04000512 RID: 1298
			public static string KL3 = "KL3";

			// Token: 0x04000513 RID: 1299
			public static string KetluanNguyennhan = "ketluan_nguyennhan";

			// Token: 0x04000514 RID: 1300
			public static string NhanXet = "nhan_xet";

			// Token: 0x04000515 RID: 1301
			public static string ChongchidinhKhac = "chongchidinh_khac";

			// Token: 0x04000516 RID: 1302
			public static string ChedoDinhduong = "chedo_dinhduong";

			// Token: 0x04000517 RID: 1303
			public static string MotaBenhchinh = "mota_benhchinh";

			// Token: 0x04000518 RID: 1304
			public static string ChisoIbm = "chiso_ibm";

			// Token: 0x04000519 RID: 1305
			public static string NhanapMp = "nhanap_mp";

			// Token: 0x0400051A RID: 1306
			public static string NhanapMt = "nhanap_mt";

			// Token: 0x0400051B RID: 1307
			public static string ThilucMp = "thiluc_mp";

			// Token: 0x0400051C RID: 1308
			public static string ThilucMt = "thiluc_mt";

			// Token: 0x0400051D RID: 1309
			public static string KPL9 = "KPL9";

			// Token: 0x0400051E RID: 1310
			public static string KPL10 = "KPL10";

			// Token: 0x0400051F RID: 1311
			public static string KetquaHbsag = "ketqua_hbsag";

			// Token: 0x04000520 RID: 1312
			public static string KPL11 = "KPL11";

			// Token: 0x04000521 RID: 1313
			public static string LydoSangloc = "lydo_sangloc";
		}
	}
}
