using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002DC RID: 732
	[Serializable]
	public class Xml1917 : ActiveRecord<Xml1917>, IActiveRecord, IRecordBase
	{
		// Token: 0x06005C07 RID: 23559 RVA: 0x00173C20 File Offset: 0x00171E20
		public Xml1917()
		{
			Xml1917.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005C08 RID: 23560 RVA: 0x00173C3F File Offset: 0x00171E3F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06005C09 RID: 23561 RVA: 0x00173C4C File Offset: 0x00171E4C
		public Xml1917(bool useDatabaseDefaults)
		{
			Xml1917.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005C0A RID: 23562 RVA: 0x00173C7E File Offset: 0x00171E7E
		public Xml1917(object keyID)
		{
			Xml1917.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005C0B RID: 23563 RVA: 0x00173C9E File Offset: 0x00171E9E
		public Xml1917(string columnName, object columnValue)
		{
			Xml1917.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06005C0C RID: 23564 RVA: 0x00173CBF File Offset: 0x00171EBF
		protected static void SetSQLProps()
		{
			Xml1917.GetTableSchema();
		}

		// Token: 0x06005C0D RID: 23565 RVA: 0x00173CC8 File Offset: 0x00171EC8
		public static Query CreateQuery()
		{
			return new Query(Xml1917.Schema);
		}

		// Token: 0x17002049 RID: 8265
		// (get) Token: 0x06005C0E RID: 23566 RVA: 0x00173CE4 File Offset: 0x00171EE4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<Xml1917>.BaseSchema == null)
				{
					Xml1917.SetSQLProps();
				}
				return RecordBase<Xml1917>.BaseSchema;
			}
		}

		// Token: 0x06005C0F RID: 23567 RVA: 0x00173D10 File Offset: 0x00171F10
		private static void GetTableSchema()
		{
			if (!RecordBase<Xml1917>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("XML_1_917", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "MA_LK";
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
				tableColumn2.ColumnName = "STT";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "MA_BN";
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
				tableColumn4.ColumnName = "HO_TEN";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "NGAY_SINH";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 8;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "GIOI_TINH";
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
				tableColumn7.ColumnName = "DIA_CHI";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 1024;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "MA_THE";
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
				tableColumn9.ColumnName = "MA_DKBD";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 5;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "GT_THE_TU";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 50;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "GT_THE_DEN";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 50;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "MIEN_CUNG_CT";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 8;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "TEN_BENH";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 255;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "MA_BENH";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 15;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "MA_BENHKHAC";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 255;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "MA_LYDO_VVIEN";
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
				tableColumn17.ColumnName = "MA_NOI_CHUYEN";
				tableColumn17.DataType = DbType.AnsiString;
				tableColumn17.MaxLength = 5;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "MA_TAI_NAN";
				tableColumn18.DataType = DbType.Int32;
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
				tableColumn19.ColumnName = "NGAY_VAO";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 12;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "NGAY_RA";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 12;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "SO_NGAY_DTRI";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 12;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "KET_QUA_DTRI";
				tableColumn22.DataType = DbType.Int32;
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
				tableColumn23.ColumnName = "TINH_TRANG_RV";
				tableColumn23.DataType = DbType.Int32;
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
				tableColumn24.ColumnName = "NGAY_TTOAN";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 12;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "MUC_HUONG";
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
				tableColumn26.ColumnName = "T_THUOC";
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
				tableColumn27.ColumnName = "T_VTYT";
				tableColumn27.DataType = DbType.Decimal;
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
				tableColumn28.ColumnName = "T_TONGCHI";
				tableColumn28.DataType = DbType.Decimal;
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
				tableColumn29.ColumnName = "T_BNTT";
				tableColumn29.DataType = DbType.Decimal;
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
				tableColumn30.ColumnName = "T_BNCCT";
				tableColumn30.DataType = DbType.Decimal;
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
				tableColumn31.ColumnName = "T_BHTT";
				tableColumn31.DataType = DbType.Decimal;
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
				tableColumn32.ColumnName = "T_NGUONKHAC";
				tableColumn32.DataType = DbType.Decimal;
				tableColumn32.MaxLength = 0;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "T_NGOAIDS";
				tableColumn33.DataType = DbType.Decimal;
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
				tableColumn34.ColumnName = "NAM_QT";
				tableColumn34.DataType = DbType.Int32;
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
				tableColumn35.ColumnName = "THANG_QT";
				tableColumn35.DataType = DbType.Int32;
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
				tableColumn36.ColumnName = "MA_LOAI_KCB";
				tableColumn36.DataType = DbType.Int32;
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
				tableColumn37.ColumnName = "MA_KHOA";
				tableColumn37.DataType = DbType.String;
				tableColumn37.MaxLength = 15;
				tableColumn37.AutoIncrement = false;
				tableColumn37.IsNullable = true;
				tableColumn37.IsPrimaryKey = false;
				tableColumn37.IsForeignKey = false;
				tableColumn37.IsReadOnly = false;
				tableColumn37.DefaultSetting = "";
				tableColumn37.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn37);
				TableSchema.TableColumn tableColumn38 = new TableSchema.TableColumn(table);
				tableColumn38.ColumnName = "MA_CSKCB";
				tableColumn38.DataType = DbType.String;
				tableColumn38.MaxLength = 5;
				tableColumn38.AutoIncrement = false;
				tableColumn38.IsNullable = true;
				tableColumn38.IsPrimaryKey = false;
				tableColumn38.IsForeignKey = false;
				tableColumn38.IsReadOnly = false;
				tableColumn38.DefaultSetting = "";
				tableColumn38.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn38);
				TableSchema.TableColumn tableColumn39 = new TableSchema.TableColumn(table);
				tableColumn39.ColumnName = "MA_KHUVUC";
				tableColumn39.DataType = DbType.String;
				tableColumn39.MaxLength = 2;
				tableColumn39.AutoIncrement = false;
				tableColumn39.IsNullable = true;
				tableColumn39.IsPrimaryKey = false;
				tableColumn39.IsForeignKey = false;
				tableColumn39.IsReadOnly = false;
				tableColumn39.DefaultSetting = "";
				tableColumn39.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn39);
				TableSchema.TableColumn tableColumn40 = new TableSchema.TableColumn(table);
				tableColumn40.ColumnName = "MA_PTTT_QT";
				tableColumn40.DataType = DbType.String;
				tableColumn40.MaxLength = 255;
				tableColumn40.AutoIncrement = false;
				tableColumn40.IsNullable = true;
				tableColumn40.IsPrimaryKey = false;
				tableColumn40.IsForeignKey = false;
				tableColumn40.IsReadOnly = false;
				tableColumn40.DefaultSetting = "";
				tableColumn40.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn40);
				TableSchema.TableColumn tableColumn41 = new TableSchema.TableColumn(table);
				tableColumn41.ColumnName = "CAN_NANG";
				tableColumn41.DataType = DbType.Decimal;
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
				tableColumn42.ColumnName = "timeprocess";
				tableColumn42.DataType = DbType.DateTime;
				tableColumn42.MaxLength = 0;
				tableColumn42.AutoIncrement = false;
				tableColumn42.IsNullable = true;
				tableColumn42.IsPrimaryKey = false;
				tableColumn42.IsForeignKey = false;
				tableColumn42.IsReadOnly = false;
				tableColumn42.DefaultSetting = "(getdate())";
				tableColumn42.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn42);
				RecordBase<Xml1917>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("XML_1_917", table);
			}
		}

		// Token: 0x1700204A RID: 8266
		// (get) Token: 0x06005C10 RID: 23568 RVA: 0x001751EC File Offset: 0x001733EC
		// (set) Token: 0x06005C11 RID: 23569 RVA: 0x00175209 File Offset: 0x00173409
		[Bindable(true)]
		[XmlAttribute("MaLk")]
		public string MaLk
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaLk);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaLk, value);
			}
		}

		// Token: 0x1700204B RID: 8267
		// (get) Token: 0x06005C12 RID: 23570 RVA: 0x0017521C File Offset: 0x0017341C
		// (set) Token: 0x06005C13 RID: 23571 RVA: 0x00175239 File Offset: 0x00173439
		[XmlAttribute("Stt")]
		[Bindable(true)]
		public int? Stt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.Stt, value);
			}
		}

		// Token: 0x1700204C RID: 8268
		// (get) Token: 0x06005C14 RID: 23572 RVA: 0x00175250 File Offset: 0x00173450
		// (set) Token: 0x06005C15 RID: 23573 RVA: 0x0017526D File Offset: 0x0017346D
		[Bindable(true)]
		[XmlAttribute("MaBn")]
		public string MaBn
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaBn);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaBn, value);
			}
		}

		// Token: 0x1700204D RID: 8269
		// (get) Token: 0x06005C16 RID: 23574 RVA: 0x00175280 File Offset: 0x00173480
		// (set) Token: 0x06005C17 RID: 23575 RVA: 0x0017529D File Offset: 0x0017349D
		[XmlAttribute("HoTen")]
		[Bindable(true)]
		public string HoTen
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.HoTen);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.HoTen, value);
			}
		}

		// Token: 0x1700204E RID: 8270
		// (get) Token: 0x06005C18 RID: 23576 RVA: 0x001752B0 File Offset: 0x001734B0
		// (set) Token: 0x06005C19 RID: 23577 RVA: 0x001752CD File Offset: 0x001734CD
		[XmlAttribute("NgaySinh")]
		[Bindable(true)]
		public string NgaySinh
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.NgaySinh);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.NgaySinh, value);
			}
		}

		// Token: 0x1700204F RID: 8271
		// (get) Token: 0x06005C1A RID: 23578 RVA: 0x001752E0 File Offset: 0x001734E0
		// (set) Token: 0x06005C1B RID: 23579 RVA: 0x001752FD File Offset: 0x001734FD
		[Bindable(true)]
		[XmlAttribute("GioiTinh")]
		public byte? GioiTinh
		{
			get
			{
				return base.GetColumnValue<byte?>(Xml1917.Columns.GioiTinh);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.GioiTinh, value);
			}
		}

		// Token: 0x17002050 RID: 8272
		// (get) Token: 0x06005C1C RID: 23580 RVA: 0x00175314 File Offset: 0x00173514
		// (set) Token: 0x06005C1D RID: 23581 RVA: 0x00175331 File Offset: 0x00173531
		[XmlAttribute("DiaChi")]
		[Bindable(true)]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.DiaChi, value);
			}
		}

		// Token: 0x17002051 RID: 8273
		// (get) Token: 0x06005C1E RID: 23582 RVA: 0x00175344 File Offset: 0x00173544
		// (set) Token: 0x06005C1F RID: 23583 RVA: 0x00175361 File Offset: 0x00173561
		[Bindable(true)]
		[XmlAttribute("MaThe")]
		public string MaThe
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaThe);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaThe, value);
			}
		}

		// Token: 0x17002052 RID: 8274
		// (get) Token: 0x06005C20 RID: 23584 RVA: 0x00175374 File Offset: 0x00173574
		// (set) Token: 0x06005C21 RID: 23585 RVA: 0x00175391 File Offset: 0x00173591
		[Bindable(true)]
		[XmlAttribute("MaDkbd")]
		public string MaDkbd
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaDkbd);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaDkbd, value);
			}
		}

		// Token: 0x17002053 RID: 8275
		// (get) Token: 0x06005C22 RID: 23586 RVA: 0x001753A4 File Offset: 0x001735A4
		// (set) Token: 0x06005C23 RID: 23587 RVA: 0x001753C1 File Offset: 0x001735C1
		[Bindable(true)]
		[XmlAttribute("GtTheTu")]
		public string GtTheTu
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.GtTheTu);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.GtTheTu, value);
			}
		}

		// Token: 0x17002054 RID: 8276
		// (get) Token: 0x06005C24 RID: 23588 RVA: 0x001753D4 File Offset: 0x001735D4
		// (set) Token: 0x06005C25 RID: 23589 RVA: 0x001753F1 File Offset: 0x001735F1
		[XmlAttribute("GtTheDen")]
		[Bindable(true)]
		public string GtTheDen
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.GtTheDen);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.GtTheDen, value);
			}
		}

		// Token: 0x17002055 RID: 8277
		// (get) Token: 0x06005C26 RID: 23590 RVA: 0x00175404 File Offset: 0x00173604
		// (set) Token: 0x06005C27 RID: 23591 RVA: 0x00175421 File Offset: 0x00173621
		[XmlAttribute("MienCungCt")]
		[Bindable(true)]
		public string MienCungCt
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MienCungCt);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MienCungCt, value);
			}
		}

		// Token: 0x17002056 RID: 8278
		// (get) Token: 0x06005C28 RID: 23592 RVA: 0x00175434 File Offset: 0x00173634
		// (set) Token: 0x06005C29 RID: 23593 RVA: 0x00175451 File Offset: 0x00173651
		[Bindable(true)]
		[XmlAttribute("TenBenh")]
		public string TenBenh
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.TenBenh);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TenBenh, value);
			}
		}

		// Token: 0x17002057 RID: 8279
		// (get) Token: 0x06005C2A RID: 23594 RVA: 0x00175464 File Offset: 0x00173664
		// (set) Token: 0x06005C2B RID: 23595 RVA: 0x00175481 File Offset: 0x00173681
		[XmlAttribute("MaBenh")]
		[Bindable(true)]
		public string MaBenh
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaBenh);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaBenh, value);
			}
		}

		// Token: 0x17002058 RID: 8280
		// (get) Token: 0x06005C2C RID: 23596 RVA: 0x00175494 File Offset: 0x00173694
		// (set) Token: 0x06005C2D RID: 23597 RVA: 0x001754B1 File Offset: 0x001736B1
		[XmlAttribute("MaBenhkhac")]
		[Bindable(true)]
		public string MaBenhkhac
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaBenhkhac);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaBenhkhac, value);
			}
		}

		// Token: 0x17002059 RID: 8281
		// (get) Token: 0x06005C2E RID: 23598 RVA: 0x001754C4 File Offset: 0x001736C4
		// (set) Token: 0x06005C2F RID: 23599 RVA: 0x001754E1 File Offset: 0x001736E1
		[Bindable(true)]
		[XmlAttribute("MaLydoVvien")]
		public int? MaLydoVvien
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.MaLydoVvien);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaLydoVvien, value);
			}
		}

		// Token: 0x1700205A RID: 8282
		// (get) Token: 0x06005C30 RID: 23600 RVA: 0x001754F8 File Offset: 0x001736F8
		// (set) Token: 0x06005C31 RID: 23601 RVA: 0x00175515 File Offset: 0x00173715
		[Bindable(true)]
		[XmlAttribute("MaNoiChuyen")]
		public string MaNoiChuyen
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaNoiChuyen);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaNoiChuyen, value);
			}
		}

		// Token: 0x1700205B RID: 8283
		// (get) Token: 0x06005C32 RID: 23602 RVA: 0x00175528 File Offset: 0x00173728
		// (set) Token: 0x06005C33 RID: 23603 RVA: 0x00175545 File Offset: 0x00173745
		[XmlAttribute("MaTaiNan")]
		[Bindable(true)]
		public int? MaTaiNan
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.MaTaiNan);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaTaiNan, value);
			}
		}

		// Token: 0x1700205C RID: 8284
		// (get) Token: 0x06005C34 RID: 23604 RVA: 0x0017555C File Offset: 0x0017375C
		// (set) Token: 0x06005C35 RID: 23605 RVA: 0x00175579 File Offset: 0x00173779
		[Bindable(true)]
		[XmlAttribute("NgayVao")]
		public string NgayVao
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.NgayVao);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.NgayVao, value);
			}
		}

		// Token: 0x1700205D RID: 8285
		// (get) Token: 0x06005C36 RID: 23606 RVA: 0x0017558C File Offset: 0x0017378C
		// (set) Token: 0x06005C37 RID: 23607 RVA: 0x001755A9 File Offset: 0x001737A9
		[XmlAttribute("NgayRa")]
		[Bindable(true)]
		public string NgayRa
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.NgayRa);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.NgayRa, value);
			}
		}

		// Token: 0x1700205E RID: 8286
		// (get) Token: 0x06005C38 RID: 23608 RVA: 0x001755BC File Offset: 0x001737BC
		// (set) Token: 0x06005C39 RID: 23609 RVA: 0x001755D9 File Offset: 0x001737D9
		[Bindable(true)]
		[XmlAttribute("SoNgayDtri")]
		public string SoNgayDtri
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.SoNgayDtri);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.SoNgayDtri, value);
			}
		}

		// Token: 0x1700205F RID: 8287
		// (get) Token: 0x06005C3A RID: 23610 RVA: 0x001755EC File Offset: 0x001737EC
		// (set) Token: 0x06005C3B RID: 23611 RVA: 0x00175609 File Offset: 0x00173809
		[XmlAttribute("KetQuaDtri")]
		[Bindable(true)]
		public int? KetQuaDtri
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.KetQuaDtri);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.KetQuaDtri, value);
			}
		}

		// Token: 0x17002060 RID: 8288
		// (get) Token: 0x06005C3C RID: 23612 RVA: 0x00175620 File Offset: 0x00173820
		// (set) Token: 0x06005C3D RID: 23613 RVA: 0x0017563D File Offset: 0x0017383D
		[Bindable(true)]
		[XmlAttribute("TinhTrangRv")]
		public int? TinhTrangRv
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.TinhTrangRv);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TinhTrangRv, value);
			}
		}

		// Token: 0x17002061 RID: 8289
		// (get) Token: 0x06005C3E RID: 23614 RVA: 0x00175654 File Offset: 0x00173854
		// (set) Token: 0x06005C3F RID: 23615 RVA: 0x00175671 File Offset: 0x00173871
		[Bindable(true)]
		[XmlAttribute("NgayTtoan")]
		public string NgayTtoan
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.NgayTtoan);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.NgayTtoan, value);
			}
		}

		// Token: 0x17002062 RID: 8290
		// (get) Token: 0x06005C40 RID: 23616 RVA: 0x00175684 File Offset: 0x00173884
		// (set) Token: 0x06005C41 RID: 23617 RVA: 0x001756A1 File Offset: 0x001738A1
		[Bindable(true)]
		[XmlAttribute("MucHuong")]
		public int? MucHuong
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.MucHuong);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MucHuong, value);
			}
		}

		// Token: 0x17002063 RID: 8291
		// (get) Token: 0x06005C42 RID: 23618 RVA: 0x001756B8 File Offset: 0x001738B8
		// (set) Token: 0x06005C43 RID: 23619 RVA: 0x001756D5 File Offset: 0x001738D5
		[XmlAttribute("TThuoc")]
		[Bindable(true)]
		public decimal? TThuoc
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.TThuoc);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TThuoc, value);
			}
		}

		// Token: 0x17002064 RID: 8292
		// (get) Token: 0x06005C44 RID: 23620 RVA: 0x001756EC File Offset: 0x001738EC
		// (set) Token: 0x06005C45 RID: 23621 RVA: 0x00175709 File Offset: 0x00173909
		[Bindable(true)]
		[XmlAttribute("TVtyt")]
		public decimal? TVtyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.TVtyt);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TVtyt, value);
			}
		}

		// Token: 0x17002065 RID: 8293
		// (get) Token: 0x06005C46 RID: 23622 RVA: 0x00175720 File Offset: 0x00173920
		// (set) Token: 0x06005C47 RID: 23623 RVA: 0x0017573D File Offset: 0x0017393D
		[Bindable(true)]
		[XmlAttribute("TTongchi")]
		public decimal? TTongchi
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.TTongchi);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TTongchi, value);
			}
		}

		// Token: 0x17002066 RID: 8294
		// (get) Token: 0x06005C48 RID: 23624 RVA: 0x00175754 File Offset: 0x00173954
		// (set) Token: 0x06005C49 RID: 23625 RVA: 0x00175771 File Offset: 0x00173971
		[XmlAttribute("TBntt")]
		[Bindable(true)]
		public decimal? TBntt
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.TBntt);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TBntt, value);
			}
		}

		// Token: 0x17002067 RID: 8295
		// (get) Token: 0x06005C4A RID: 23626 RVA: 0x00175788 File Offset: 0x00173988
		// (set) Token: 0x06005C4B RID: 23627 RVA: 0x001757A5 File Offset: 0x001739A5
		[Bindable(true)]
		[XmlAttribute("TBncct")]
		public decimal? TBncct
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.TBncct);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TBncct, value);
			}
		}

		// Token: 0x17002068 RID: 8296
		// (get) Token: 0x06005C4C RID: 23628 RVA: 0x001757BC File Offset: 0x001739BC
		// (set) Token: 0x06005C4D RID: 23629 RVA: 0x001757D9 File Offset: 0x001739D9
		[Bindable(true)]
		[XmlAttribute("TBhtt")]
		public decimal? TBhtt
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.TBhtt);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TBhtt, value);
			}
		}

		// Token: 0x17002069 RID: 8297
		// (get) Token: 0x06005C4E RID: 23630 RVA: 0x001757F0 File Offset: 0x001739F0
		// (set) Token: 0x06005C4F RID: 23631 RVA: 0x0017580D File Offset: 0x00173A0D
		[Bindable(true)]
		[XmlAttribute("TNguonkhac")]
		public decimal? TNguonkhac
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.TNguonkhac);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TNguonkhac, value);
			}
		}

		// Token: 0x1700206A RID: 8298
		// (get) Token: 0x06005C50 RID: 23632 RVA: 0x00175824 File Offset: 0x00173A24
		// (set) Token: 0x06005C51 RID: 23633 RVA: 0x00175841 File Offset: 0x00173A41
		[XmlAttribute("TNgoaids")]
		[Bindable(true)]
		public decimal? TNgoaids
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.TNgoaids);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.TNgoaids, value);
			}
		}

		// Token: 0x1700206B RID: 8299
		// (get) Token: 0x06005C52 RID: 23634 RVA: 0x00175858 File Offset: 0x00173A58
		// (set) Token: 0x06005C53 RID: 23635 RVA: 0x00175875 File Offset: 0x00173A75
		[XmlAttribute("NamQt")]
		[Bindable(true)]
		public int? NamQt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.NamQt);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.NamQt, value);
			}
		}

		// Token: 0x1700206C RID: 8300
		// (get) Token: 0x06005C54 RID: 23636 RVA: 0x0017588C File Offset: 0x00173A8C
		// (set) Token: 0x06005C55 RID: 23637 RVA: 0x001758A9 File Offset: 0x00173AA9
		[Bindable(true)]
		[XmlAttribute("ThangQt")]
		public int? ThangQt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.ThangQt);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.ThangQt, value);
			}
		}

		// Token: 0x1700206D RID: 8301
		// (get) Token: 0x06005C56 RID: 23638 RVA: 0x001758C0 File Offset: 0x00173AC0
		// (set) Token: 0x06005C57 RID: 23639 RVA: 0x001758DD File Offset: 0x00173ADD
		[Bindable(true)]
		[XmlAttribute("MaLoaiKcb")]
		public int? MaLoaiKcb
		{
			get
			{
				return base.GetColumnValue<int?>(Xml1917.Columns.MaLoaiKcb);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaLoaiKcb, value);
			}
		}

		// Token: 0x1700206E RID: 8302
		// (get) Token: 0x06005C58 RID: 23640 RVA: 0x001758F4 File Offset: 0x00173AF4
		// (set) Token: 0x06005C59 RID: 23641 RVA: 0x00175911 File Offset: 0x00173B11
		[XmlAttribute("MaKhoa")]
		[Bindable(true)]
		public string MaKhoa
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaKhoa);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaKhoa, value);
			}
		}

		// Token: 0x1700206F RID: 8303
		// (get) Token: 0x06005C5A RID: 23642 RVA: 0x00175924 File Offset: 0x00173B24
		// (set) Token: 0x06005C5B RID: 23643 RVA: 0x00175941 File Offset: 0x00173B41
		[Bindable(true)]
		[XmlAttribute("MaCskcb")]
		public string MaCskcb
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaCskcb);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaCskcb, value);
			}
		}

		// Token: 0x17002070 RID: 8304
		// (get) Token: 0x06005C5C RID: 23644 RVA: 0x00175954 File Offset: 0x00173B54
		// (set) Token: 0x06005C5D RID: 23645 RVA: 0x00175971 File Offset: 0x00173B71
		[XmlAttribute("MaKhuvuc")]
		[Bindable(true)]
		public string MaKhuvuc
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaKhuvuc);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaKhuvuc, value);
			}
		}

		// Token: 0x17002071 RID: 8305
		// (get) Token: 0x06005C5E RID: 23646 RVA: 0x00175984 File Offset: 0x00173B84
		// (set) Token: 0x06005C5F RID: 23647 RVA: 0x001759A1 File Offset: 0x00173BA1
		[Bindable(true)]
		[XmlAttribute("MaPtttQt")]
		public string MaPtttQt
		{
			get
			{
				return base.GetColumnValue<string>(Xml1917.Columns.MaPtttQt);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.MaPtttQt, value);
			}
		}

		// Token: 0x17002072 RID: 8306
		// (get) Token: 0x06005C60 RID: 23648 RVA: 0x001759B4 File Offset: 0x00173BB4
		// (set) Token: 0x06005C61 RID: 23649 RVA: 0x001759D1 File Offset: 0x00173BD1
		[XmlAttribute("CanNang")]
		[Bindable(true)]
		public decimal? CanNang
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml1917.Columns.CanNang);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.CanNang, value);
			}
		}

		// Token: 0x17002073 RID: 8307
		// (get) Token: 0x06005C62 RID: 23650 RVA: 0x001759E8 File Offset: 0x00173BE8
		// (set) Token: 0x06005C63 RID: 23651 RVA: 0x00175A05 File Offset: 0x00173C05
		[XmlAttribute("Timeprocess")]
		[Bindable(true)]
		public DateTime? Timeprocess
		{
			get
			{
				return base.GetColumnValue<DateTime?>(Xml1917.Columns.Timeprocess);
			}
			set
			{
				base.SetColumnValue(Xml1917.Columns.Timeprocess, value);
			}
		}

		// Token: 0x06005C64 RID: 23652 RVA: 0x00175A1C File Offset: 0x00173C1C
		public static void Insert(string varMaLk, int? varStt, string varMaBn, string varHoTen, string varNgaySinh, byte? varGioiTinh, string varDiaChi, string varMaThe, string varMaDkbd, string varGtTheTu, string varGtTheDen, string varMienCungCt, string varTenBenh, string varMaBenh, string varMaBenhkhac, int? varMaLydoVvien, string varMaNoiChuyen, int? varMaTaiNan, string varNgayVao, string varNgayRa, string varSoNgayDtri, int? varKetQuaDtri, int? varTinhTrangRv, string varNgayTtoan, int? varMucHuong, decimal? varTThuoc, decimal? varTVtyt, decimal? varTTongchi, decimal? varTBntt, decimal? varTBncct, decimal? varTBhtt, decimal? varTNguonkhac, decimal? varTNgoaids, int? varNamQt, int? varThangQt, int? varMaLoaiKcb, string varMaKhoa, string varMaCskcb, string varMaKhuvuc, string varMaPtttQt, decimal? varCanNang, DateTime? varTimeprocess)
		{
			Xml1917 xml = new Xml1917();
			xml.MaLk = varMaLk;
			xml.Stt = varStt;
			xml.MaBn = varMaBn;
			xml.HoTen = varHoTen;
			xml.NgaySinh = varNgaySinh;
			xml.GioiTinh = varGioiTinh;
			xml.DiaChi = varDiaChi;
			xml.MaThe = varMaThe;
			xml.MaDkbd = varMaDkbd;
			xml.GtTheTu = varGtTheTu;
			xml.GtTheDen = varGtTheDen;
			xml.MienCungCt = varMienCungCt;
			xml.TenBenh = varTenBenh;
			xml.MaBenh = varMaBenh;
			xml.MaBenhkhac = varMaBenhkhac;
			xml.MaLydoVvien = varMaLydoVvien;
			xml.MaNoiChuyen = varMaNoiChuyen;
			xml.MaTaiNan = varMaTaiNan;
			xml.NgayVao = varNgayVao;
			xml.NgayRa = varNgayRa;
			xml.SoNgayDtri = varSoNgayDtri;
			xml.KetQuaDtri = varKetQuaDtri;
			xml.TinhTrangRv = varTinhTrangRv;
			xml.NgayTtoan = varNgayTtoan;
			xml.MucHuong = varMucHuong;
			xml.TThuoc = varTThuoc;
			xml.TVtyt = varTVtyt;
			xml.TTongchi = varTTongchi;
			xml.TBntt = varTBntt;
			xml.TBncct = varTBncct;
			xml.TBhtt = varTBhtt;
			xml.TNguonkhac = varTNguonkhac;
			xml.TNgoaids = varTNgoaids;
			xml.NamQt = varNamQt;
			xml.ThangQt = varThangQt;
			xml.MaLoaiKcb = varMaLoaiKcb;
			xml.MaKhoa = varMaKhoa;
			xml.MaCskcb = varMaCskcb;
			xml.MaKhuvuc = varMaKhuvuc;
			xml.MaPtttQt = varMaPtttQt;
			xml.CanNang = varCanNang;
			xml.Timeprocess = varTimeprocess;
			if (HttpContext.Current != null)
			{
				xml.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				xml.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06005C65 RID: 23653 RVA: 0x00175BE8 File Offset: 0x00173DE8
		public static void Update(string varMaLk, int? varStt, string varMaBn, string varHoTen, string varNgaySinh, byte? varGioiTinh, string varDiaChi, string varMaThe, string varMaDkbd, string varGtTheTu, string varGtTheDen, string varMienCungCt, string varTenBenh, string varMaBenh, string varMaBenhkhac, int? varMaLydoVvien, string varMaNoiChuyen, int? varMaTaiNan, string varNgayVao, string varNgayRa, string varSoNgayDtri, int? varKetQuaDtri, int? varTinhTrangRv, string varNgayTtoan, int? varMucHuong, decimal? varTThuoc, decimal? varTVtyt, decimal? varTTongchi, decimal? varTBntt, decimal? varTBncct, decimal? varTBhtt, decimal? varTNguonkhac, decimal? varTNgoaids, int? varNamQt, int? varThangQt, int? varMaLoaiKcb, string varMaKhoa, string varMaCskcb, string varMaKhuvuc, string varMaPtttQt, decimal? varCanNang, DateTime? varTimeprocess)
		{
			Xml1917 xml = new Xml1917();
			xml.MaLk = varMaLk;
			xml.Stt = varStt;
			xml.MaBn = varMaBn;
			xml.HoTen = varHoTen;
			xml.NgaySinh = varNgaySinh;
			xml.GioiTinh = varGioiTinh;
			xml.DiaChi = varDiaChi;
			xml.MaThe = varMaThe;
			xml.MaDkbd = varMaDkbd;
			xml.GtTheTu = varGtTheTu;
			xml.GtTheDen = varGtTheDen;
			xml.MienCungCt = varMienCungCt;
			xml.TenBenh = varTenBenh;
			xml.MaBenh = varMaBenh;
			xml.MaBenhkhac = varMaBenhkhac;
			xml.MaLydoVvien = varMaLydoVvien;
			xml.MaNoiChuyen = varMaNoiChuyen;
			xml.MaTaiNan = varMaTaiNan;
			xml.NgayVao = varNgayVao;
			xml.NgayRa = varNgayRa;
			xml.SoNgayDtri = varSoNgayDtri;
			xml.KetQuaDtri = varKetQuaDtri;
			xml.TinhTrangRv = varTinhTrangRv;
			xml.NgayTtoan = varNgayTtoan;
			xml.MucHuong = varMucHuong;
			xml.TThuoc = varTThuoc;
			xml.TVtyt = varTVtyt;
			xml.TTongchi = varTTongchi;
			xml.TBntt = varTBntt;
			xml.TBncct = varTBncct;
			xml.TBhtt = varTBhtt;
			xml.TNguonkhac = varTNguonkhac;
			xml.TNgoaids = varTNgoaids;
			xml.NamQt = varNamQt;
			xml.ThangQt = varThangQt;
			xml.MaLoaiKcb = varMaLoaiKcb;
			xml.MaKhoa = varMaKhoa;
			xml.MaCskcb = varMaCskcb;
			xml.MaKhuvuc = varMaKhuvuc;
			xml.MaPtttQt = varMaPtttQt;
			xml.CanNang = varCanNang;
			xml.Timeprocess = varTimeprocess;
			xml.IsNew = false;
			if (HttpContext.Current != null)
			{
				xml.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				xml.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17002074 RID: 8308
		// (get) Token: 0x06005C66 RID: 23654 RVA: 0x00175DBC File Offset: 0x00173FBC
		public static TableSchema.TableColumn MaLkColumn
		{
			get
			{
				return Xml1917.Schema.Columns[0];
			}
		}

		// Token: 0x17002075 RID: 8309
		// (get) Token: 0x06005C67 RID: 23655 RVA: 0x00175DE0 File Offset: 0x00173FE0
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return Xml1917.Schema.Columns[1];
			}
		}

		// Token: 0x17002076 RID: 8310
		// (get) Token: 0x06005C68 RID: 23656 RVA: 0x00175E04 File Offset: 0x00174004
		public static TableSchema.TableColumn MaBnColumn
		{
			get
			{
				return Xml1917.Schema.Columns[2];
			}
		}

		// Token: 0x17002077 RID: 8311
		// (get) Token: 0x06005C69 RID: 23657 RVA: 0x00175E28 File Offset: 0x00174028
		public static TableSchema.TableColumn HoTenColumn
		{
			get
			{
				return Xml1917.Schema.Columns[3];
			}
		}

		// Token: 0x17002078 RID: 8312
		// (get) Token: 0x06005C6A RID: 23658 RVA: 0x00175E4C File Offset: 0x0017404C
		public static TableSchema.TableColumn NgaySinhColumn
		{
			get
			{
				return Xml1917.Schema.Columns[4];
			}
		}

		// Token: 0x17002079 RID: 8313
		// (get) Token: 0x06005C6B RID: 23659 RVA: 0x00175E70 File Offset: 0x00174070
		public static TableSchema.TableColumn GioiTinhColumn
		{
			get
			{
				return Xml1917.Schema.Columns[5];
			}
		}

		// Token: 0x1700207A RID: 8314
		// (get) Token: 0x06005C6C RID: 23660 RVA: 0x00175E94 File Offset: 0x00174094
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return Xml1917.Schema.Columns[6];
			}
		}

		// Token: 0x1700207B RID: 8315
		// (get) Token: 0x06005C6D RID: 23661 RVA: 0x00175EB8 File Offset: 0x001740B8
		public static TableSchema.TableColumn MaTheColumn
		{
			get
			{
				return Xml1917.Schema.Columns[7];
			}
		}

		// Token: 0x1700207C RID: 8316
		// (get) Token: 0x06005C6E RID: 23662 RVA: 0x00175EDC File Offset: 0x001740DC
		public static TableSchema.TableColumn MaDkbdColumn
		{
			get
			{
				return Xml1917.Schema.Columns[8];
			}
		}

		// Token: 0x1700207D RID: 8317
		// (get) Token: 0x06005C6F RID: 23663 RVA: 0x00175F00 File Offset: 0x00174100
		public static TableSchema.TableColumn GtTheTuColumn
		{
			get
			{
				return Xml1917.Schema.Columns[9];
			}
		}

		// Token: 0x1700207E RID: 8318
		// (get) Token: 0x06005C70 RID: 23664 RVA: 0x00175F24 File Offset: 0x00174124
		public static TableSchema.TableColumn GtTheDenColumn
		{
			get
			{
				return Xml1917.Schema.Columns[10];
			}
		}

		// Token: 0x1700207F RID: 8319
		// (get) Token: 0x06005C71 RID: 23665 RVA: 0x00175F48 File Offset: 0x00174148
		public static TableSchema.TableColumn MienCungCtColumn
		{
			get
			{
				return Xml1917.Schema.Columns[11];
			}
		}

		// Token: 0x17002080 RID: 8320
		// (get) Token: 0x06005C72 RID: 23666 RVA: 0x00175F6C File Offset: 0x0017416C
		public static TableSchema.TableColumn TenBenhColumn
		{
			get
			{
				return Xml1917.Schema.Columns[12];
			}
		}

		// Token: 0x17002081 RID: 8321
		// (get) Token: 0x06005C73 RID: 23667 RVA: 0x00175F90 File Offset: 0x00174190
		public static TableSchema.TableColumn MaBenhColumn
		{
			get
			{
				return Xml1917.Schema.Columns[13];
			}
		}

		// Token: 0x17002082 RID: 8322
		// (get) Token: 0x06005C74 RID: 23668 RVA: 0x00175FB4 File Offset: 0x001741B4
		public static TableSchema.TableColumn MaBenhkhacColumn
		{
			get
			{
				return Xml1917.Schema.Columns[14];
			}
		}

		// Token: 0x17002083 RID: 8323
		// (get) Token: 0x06005C75 RID: 23669 RVA: 0x00175FD8 File Offset: 0x001741D8
		public static TableSchema.TableColumn MaLydoVvienColumn
		{
			get
			{
				return Xml1917.Schema.Columns[15];
			}
		}

		// Token: 0x17002084 RID: 8324
		// (get) Token: 0x06005C76 RID: 23670 RVA: 0x00175FFC File Offset: 0x001741FC
		public static TableSchema.TableColumn MaNoiChuyenColumn
		{
			get
			{
				return Xml1917.Schema.Columns[16];
			}
		}

		// Token: 0x17002085 RID: 8325
		// (get) Token: 0x06005C77 RID: 23671 RVA: 0x00176020 File Offset: 0x00174220
		public static TableSchema.TableColumn MaTaiNanColumn
		{
			get
			{
				return Xml1917.Schema.Columns[17];
			}
		}

		// Token: 0x17002086 RID: 8326
		// (get) Token: 0x06005C78 RID: 23672 RVA: 0x00176044 File Offset: 0x00174244
		public static TableSchema.TableColumn NgayVaoColumn
		{
			get
			{
				return Xml1917.Schema.Columns[18];
			}
		}

		// Token: 0x17002087 RID: 8327
		// (get) Token: 0x06005C79 RID: 23673 RVA: 0x00176068 File Offset: 0x00174268
		public static TableSchema.TableColumn NgayRaColumn
		{
			get
			{
				return Xml1917.Schema.Columns[19];
			}
		}

		// Token: 0x17002088 RID: 8328
		// (get) Token: 0x06005C7A RID: 23674 RVA: 0x0017608C File Offset: 0x0017428C
		public static TableSchema.TableColumn SoNgayDtriColumn
		{
			get
			{
				return Xml1917.Schema.Columns[20];
			}
		}

		// Token: 0x17002089 RID: 8329
		// (get) Token: 0x06005C7B RID: 23675 RVA: 0x001760B0 File Offset: 0x001742B0
		public static TableSchema.TableColumn KetQuaDtriColumn
		{
			get
			{
				return Xml1917.Schema.Columns[21];
			}
		}

		// Token: 0x1700208A RID: 8330
		// (get) Token: 0x06005C7C RID: 23676 RVA: 0x001760D4 File Offset: 0x001742D4
		public static TableSchema.TableColumn TinhTrangRvColumn
		{
			get
			{
				return Xml1917.Schema.Columns[22];
			}
		}

		// Token: 0x1700208B RID: 8331
		// (get) Token: 0x06005C7D RID: 23677 RVA: 0x001760F8 File Offset: 0x001742F8
		public static TableSchema.TableColumn NgayTtoanColumn
		{
			get
			{
				return Xml1917.Schema.Columns[23];
			}
		}

		// Token: 0x1700208C RID: 8332
		// (get) Token: 0x06005C7E RID: 23678 RVA: 0x0017611C File Offset: 0x0017431C
		public static TableSchema.TableColumn MucHuongColumn
		{
			get
			{
				return Xml1917.Schema.Columns[24];
			}
		}

		// Token: 0x1700208D RID: 8333
		// (get) Token: 0x06005C7F RID: 23679 RVA: 0x00176140 File Offset: 0x00174340
		public static TableSchema.TableColumn TThuocColumn
		{
			get
			{
				return Xml1917.Schema.Columns[25];
			}
		}

		// Token: 0x1700208E RID: 8334
		// (get) Token: 0x06005C80 RID: 23680 RVA: 0x00176164 File Offset: 0x00174364
		public static TableSchema.TableColumn TVtytColumn
		{
			get
			{
				return Xml1917.Schema.Columns[26];
			}
		}

		// Token: 0x1700208F RID: 8335
		// (get) Token: 0x06005C81 RID: 23681 RVA: 0x00176188 File Offset: 0x00174388
		public static TableSchema.TableColumn TTongchiColumn
		{
			get
			{
				return Xml1917.Schema.Columns[27];
			}
		}

		// Token: 0x17002090 RID: 8336
		// (get) Token: 0x06005C82 RID: 23682 RVA: 0x001761AC File Offset: 0x001743AC
		public static TableSchema.TableColumn TBnttColumn
		{
			get
			{
				return Xml1917.Schema.Columns[28];
			}
		}

		// Token: 0x17002091 RID: 8337
		// (get) Token: 0x06005C83 RID: 23683 RVA: 0x001761D0 File Offset: 0x001743D0
		public static TableSchema.TableColumn TBncctColumn
		{
			get
			{
				return Xml1917.Schema.Columns[29];
			}
		}

		// Token: 0x17002092 RID: 8338
		// (get) Token: 0x06005C84 RID: 23684 RVA: 0x001761F4 File Offset: 0x001743F4
		public static TableSchema.TableColumn TBhttColumn
		{
			get
			{
				return Xml1917.Schema.Columns[30];
			}
		}

		// Token: 0x17002093 RID: 8339
		// (get) Token: 0x06005C85 RID: 23685 RVA: 0x00176218 File Offset: 0x00174418
		public static TableSchema.TableColumn TNguonkhacColumn
		{
			get
			{
				return Xml1917.Schema.Columns[31];
			}
		}

		// Token: 0x17002094 RID: 8340
		// (get) Token: 0x06005C86 RID: 23686 RVA: 0x0017623C File Offset: 0x0017443C
		public static TableSchema.TableColumn TNgoaidsColumn
		{
			get
			{
				return Xml1917.Schema.Columns[32];
			}
		}

		// Token: 0x17002095 RID: 8341
		// (get) Token: 0x06005C87 RID: 23687 RVA: 0x00176260 File Offset: 0x00174460
		public static TableSchema.TableColumn NamQtColumn
		{
			get
			{
				return Xml1917.Schema.Columns[33];
			}
		}

		// Token: 0x17002096 RID: 8342
		// (get) Token: 0x06005C88 RID: 23688 RVA: 0x00176284 File Offset: 0x00174484
		public static TableSchema.TableColumn ThangQtColumn
		{
			get
			{
				return Xml1917.Schema.Columns[34];
			}
		}

		// Token: 0x17002097 RID: 8343
		// (get) Token: 0x06005C89 RID: 23689 RVA: 0x001762A8 File Offset: 0x001744A8
		public static TableSchema.TableColumn MaLoaiKcbColumn
		{
			get
			{
				return Xml1917.Schema.Columns[35];
			}
		}

		// Token: 0x17002098 RID: 8344
		// (get) Token: 0x06005C8A RID: 23690 RVA: 0x001762CC File Offset: 0x001744CC
		public static TableSchema.TableColumn MaKhoaColumn
		{
			get
			{
				return Xml1917.Schema.Columns[36];
			}
		}

		// Token: 0x17002099 RID: 8345
		// (get) Token: 0x06005C8B RID: 23691 RVA: 0x001762F0 File Offset: 0x001744F0
		public static TableSchema.TableColumn MaCskcbColumn
		{
			get
			{
				return Xml1917.Schema.Columns[37];
			}
		}

		// Token: 0x1700209A RID: 8346
		// (get) Token: 0x06005C8C RID: 23692 RVA: 0x00176314 File Offset: 0x00174514
		public static TableSchema.TableColumn MaKhuvucColumn
		{
			get
			{
				return Xml1917.Schema.Columns[38];
			}
		}

		// Token: 0x1700209B RID: 8347
		// (get) Token: 0x06005C8D RID: 23693 RVA: 0x00176338 File Offset: 0x00174538
		public static TableSchema.TableColumn MaPtttQtColumn
		{
			get
			{
				return Xml1917.Schema.Columns[39];
			}
		}

		// Token: 0x1700209C RID: 8348
		// (get) Token: 0x06005C8E RID: 23694 RVA: 0x0017635C File Offset: 0x0017455C
		public static TableSchema.TableColumn CanNangColumn
		{
			get
			{
				return Xml1917.Schema.Columns[40];
			}
		}

		// Token: 0x1700209D RID: 8349
		// (get) Token: 0x06005C8F RID: 23695 RVA: 0x00176380 File Offset: 0x00174580
		public static TableSchema.TableColumn TimeprocessColumn
		{
			get
			{
				return Xml1917.Schema.Columns[41];
			}
		}

		// Token: 0x06005C90 RID: 23696 RVA: 0x001763A4 File Offset: 0x001745A4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06005C91 RID: 23697 RVA: 0x001763BC File Offset: 0x001745BC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06005C92 RID: 23698 RVA: 0x001763D4 File Offset: 0x001745D4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06005C93 RID: 23699 RVA: 0x001763DC File Offset: 0x001745DC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005C94 RID: 23700 RVA: 0x001763E5 File Offset: 0x001745E5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005C95 RID: 23701 RVA: 0x001763EE File Offset: 0x001745EE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005C96 RID: 23702 RVA: 0x001763F8 File Offset: 0x001745F8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06005C97 RID: 23703 RVA: 0x00176410 File Offset: 0x00174610
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06005C98 RID: 23704 RVA: 0x00176428 File Offset: 0x00174628
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06005C99 RID: 23705 RVA: 0x00176440 File Offset: 0x00174640
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06005C9A RID: 23706 RVA: 0x00176458 File Offset: 0x00174658
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06005C9B RID: 23707 RVA: 0x00176470 File Offset: 0x00174670
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06005C9C RID: 23708 RVA: 0x00176487 File Offset: 0x00174687
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06005C9D RID: 23709 RVA: 0x0017648F File Offset: 0x0017468F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06005C9E RID: 23710 RVA: 0x00176497 File Offset: 0x00174697
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06005C9F RID: 23711 RVA: 0x001764A0 File Offset: 0x001746A0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06005CA0 RID: 23712 RVA: 0x001764B8 File Offset: 0x001746B8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06005CA1 RID: 23713 RVA: 0x001764D0 File Offset: 0x001746D0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06005CA2 RID: 23714 RVA: 0x001764E8 File Offset: 0x001746E8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06005CA3 RID: 23715 RVA: 0x001764FF File Offset: 0x001746FF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06005CA4 RID: 23716 RVA: 0x0017650C File Offset: 0x0017470C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06005CA5 RID: 23717 RVA: 0x00176524 File Offset: 0x00174724
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06005CA6 RID: 23718 RVA: 0x0017653C File Offset: 0x0017473C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06005CA7 RID: 23719 RVA: 0x00176554 File Offset: 0x00174754
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06005CA8 RID: 23720 RVA: 0x0017656C File Offset: 0x0017476C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06005CA9 RID: 23721 RVA: 0x00176584 File Offset: 0x00174784
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06005CAA RID: 23722 RVA: 0x00176590 File Offset: 0x00174790
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06005CAB RID: 23723 RVA: 0x001765A7 File Offset: 0x001747A7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06005CAC RID: 23724 RVA: 0x001765B0 File Offset: 0x001747B0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06005CAD RID: 23725 RVA: 0x001765BC File Offset: 0x001747BC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06005CAE RID: 23726 RVA: 0x001765D3 File Offset: 0x001747D3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06005CAF RID: 23727 RVA: 0x001765DB File Offset: 0x001747DB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06005CB0 RID: 23728 RVA: 0x001765E3 File Offset: 0x001747E3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06005CB1 RID: 23729 RVA: 0x001765EC File Offset: 0x001747EC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06005CB2 RID: 23730 RVA: 0x00176603 File Offset: 0x00174803
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06005CB3 RID: 23731 RVA: 0x0017660C File Offset: 0x0017480C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06005CB4 RID: 23732 RVA: 0x00176623 File Offset: 0x00174823
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06005CB5 RID: 23733 RVA: 0x0017662C File Offset: 0x0017482C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06005CB6 RID: 23734 RVA: 0x00176644 File Offset: 0x00174844
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06005CB7 RID: 23735 RVA: 0x0017665C File Offset: 0x0017485C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020002DD RID: 733
		public struct Columns
		{
			// Token: 0x0400134E RID: 4942
			public static string MaLk = "MA_LK";

			// Token: 0x0400134F RID: 4943
			public static string Stt = "STT";

			// Token: 0x04001350 RID: 4944
			public static string MaBn = "MA_BN";

			// Token: 0x04001351 RID: 4945
			public static string HoTen = "HO_TEN";

			// Token: 0x04001352 RID: 4946
			public static string NgaySinh = "NGAY_SINH";

			// Token: 0x04001353 RID: 4947
			public static string GioiTinh = "GIOI_TINH";

			// Token: 0x04001354 RID: 4948
			public static string DiaChi = "DIA_CHI";

			// Token: 0x04001355 RID: 4949
			public static string MaThe = "MA_THE";

			// Token: 0x04001356 RID: 4950
			public static string MaDkbd = "MA_DKBD";

			// Token: 0x04001357 RID: 4951
			public static string GtTheTu = "GT_THE_TU";

			// Token: 0x04001358 RID: 4952
			public static string GtTheDen = "GT_THE_DEN";

			// Token: 0x04001359 RID: 4953
			public static string MienCungCt = "MIEN_CUNG_CT";

			// Token: 0x0400135A RID: 4954
			public static string TenBenh = "TEN_BENH";

			// Token: 0x0400135B RID: 4955
			public static string MaBenh = "MA_BENH";

			// Token: 0x0400135C RID: 4956
			public static string MaBenhkhac = "MA_BENHKHAC";

			// Token: 0x0400135D RID: 4957
			public static string MaLydoVvien = "MA_LYDO_VVIEN";

			// Token: 0x0400135E RID: 4958
			public static string MaNoiChuyen = "MA_NOI_CHUYEN";

			// Token: 0x0400135F RID: 4959
			public static string MaTaiNan = "MA_TAI_NAN";

			// Token: 0x04001360 RID: 4960
			public static string NgayVao = "NGAY_VAO";

			// Token: 0x04001361 RID: 4961
			public static string NgayRa = "NGAY_RA";

			// Token: 0x04001362 RID: 4962
			public static string SoNgayDtri = "SO_NGAY_DTRI";

			// Token: 0x04001363 RID: 4963
			public static string KetQuaDtri = "KET_QUA_DTRI";

			// Token: 0x04001364 RID: 4964
			public static string TinhTrangRv = "TINH_TRANG_RV";

			// Token: 0x04001365 RID: 4965
			public static string NgayTtoan = "NGAY_TTOAN";

			// Token: 0x04001366 RID: 4966
			public static string MucHuong = "MUC_HUONG";

			// Token: 0x04001367 RID: 4967
			public static string TThuoc = "T_THUOC";

			// Token: 0x04001368 RID: 4968
			public static string TVtyt = "T_VTYT";

			// Token: 0x04001369 RID: 4969
			public static string TTongchi = "T_TONGCHI";

			// Token: 0x0400136A RID: 4970
			public static string TBntt = "T_BNTT";

			// Token: 0x0400136B RID: 4971
			public static string TBncct = "T_BNCCT";

			// Token: 0x0400136C RID: 4972
			public static string TBhtt = "T_BHTT";

			// Token: 0x0400136D RID: 4973
			public static string TNguonkhac = "T_NGUONKHAC";

			// Token: 0x0400136E RID: 4974
			public static string TNgoaids = "T_NGOAIDS";

			// Token: 0x0400136F RID: 4975
			public static string NamQt = "NAM_QT";

			// Token: 0x04001370 RID: 4976
			public static string ThangQt = "THANG_QT";

			// Token: 0x04001371 RID: 4977
			public static string MaLoaiKcb = "MA_LOAI_KCB";

			// Token: 0x04001372 RID: 4978
			public static string MaKhoa = "MA_KHOA";

			// Token: 0x04001373 RID: 4979
			public static string MaCskcb = "MA_CSKCB";

			// Token: 0x04001374 RID: 4980
			public static string MaKhuvuc = "MA_KHUVUC";

			// Token: 0x04001375 RID: 4981
			public static string MaPtttQt = "MA_PTTT_QT";

			// Token: 0x04001376 RID: 4982
			public static string CanNang = "CAN_NANG";

			// Token: 0x04001377 RID: 4983
			public static string Timeprocess = "timeprocess";
		}
	}
}
