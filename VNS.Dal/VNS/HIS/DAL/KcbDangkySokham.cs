using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009B RID: 155
	[Serializable]
	public class KcbDangkySokham : ActiveRecord<KcbDangkySokham>, IActiveRecord, IRecordBase
	{
		// Token: 0x060012DD RID: 4829 RVA: 0x00046A74 File Offset: 0x00044C74
		public KcbDangkySokham()
		{
			KcbDangkySokham.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x00046A93 File Offset: 0x00044C93
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00046AA0 File Offset: 0x00044CA0
		public KcbDangkySokham(bool useDatabaseDefaults)
		{
			KcbDangkySokham.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00046AD2 File Offset: 0x00044CD2
		public KcbDangkySokham(object keyID)
		{
			KcbDangkySokham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00046AF2 File Offset: 0x00044CF2
		public KcbDangkySokham(string columnName, object columnValue)
		{
			KcbDangkySokham.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00046B13 File Offset: 0x00044D13
		protected static void SetSQLProps()
		{
			KcbDangkySokham.GetTableSchema();
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00046B1C File Offset: 0x00044D1C
		public static Query CreateQuery()
		{
			return new Query(KcbDangkySokham.Schema);
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x00046B38 File Offset: 0x00044D38
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbDangkySokham>.BaseSchema == null)
				{
					KcbDangkySokham.SetSQLProps();
				}
				return RecordBase<KcbDangkySokham>.BaseSchema;
			}
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00046B64 File Offset: 0x00044D64
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbDangkySokham>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_dangky_sokham", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_sokcb";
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
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_sokcb";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "don_gia";
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn6.ColumnName = "bhyt_chitra";
				tableColumn6.DataType = DbType.Decimal;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "bnhan_chitra";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ptram_bhyt_goc";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "ptram_bhyt";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "phu_thu";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "trangthai_thanhtoan";
				tableColumn11.DataType = DbType.Byte;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "id_thanhtoan";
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
				tableColumn13.ColumnName = "ngay_thanhtoan";
				tableColumn13.DataType = DbType.DateTime;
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
				tableColumn14.ColumnName = "nguoi_thanhtoan";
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
				tableColumn15.ColumnName = "tu_tuc";
				tableColumn15.DataType = DbType.Byte;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ma_doituongkcb";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_doituongkcb";
				tableColumn17.DataType = DbType.Int16;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_loaidoituongkcb";
				tableColumn18.DataType = DbType.Byte;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "id_khoakcb";
				tableColumn19.DataType = DbType.Int16;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = false;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "id_nhanvien";
				tableColumn20.DataType = DbType.Int16;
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
				tableColumn21.ColumnName = "id_goi";
				tableColumn21.DataType = DbType.Int32;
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
				tableColumn22.ColumnName = "trong_goi";
				tableColumn22.DataType = DbType.Byte;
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
				tableColumn23.ColumnName = "nguon_thanhtoan";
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
				tableColumn24.ColumnName = "noitru";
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
				tableColumn25.ColumnName = "id_lichsu_doituong_Kcb";
				tableColumn25.DataType = DbType.Int64;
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
				tableColumn26.ColumnName = "mathe_bhyt";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 30;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ngay_tao";
				tableColumn27.DataType = DbType.DateTime;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = false;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "nguoi_tao";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 30;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = false;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "ngay_sua";
				tableColumn29.DataType = DbType.DateTime;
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
				tableColumn30.ColumnName = "nguoi_sua";
				tableColumn30.DataType = DbType.String;
				tableColumn30.MaxLength = 30;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				RecordBase<KcbDangkySokham>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_dangky_sokham", table);
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x00047A4C File Offset: 0x00045C4C
		// (set) Token: 0x060012E7 RID: 4839 RVA: 0x00047A69 File Offset: 0x00045C69
		[XmlAttribute("IdSokcb")]
		[Bindable(true)]
		public long IdSokcb
		{
			get
			{
				return base.GetColumnValue<long>(KcbDangkySokham.Columns.IdSokcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdSokcb, value);
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x00047A80 File Offset: 0x00045C80
		// (set) Token: 0x060012E9 RID: 4841 RVA: 0x00047A9D File Offset: 0x00045C9D
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbDangkySokham.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x00047AB4 File Offset: 0x00045CB4
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x00047AD1 File Offset: 0x00045CD1
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x00047AE4 File Offset: 0x00045CE4
		// (set) Token: 0x060012ED RID: 4845 RVA: 0x00047B01 File Offset: 0x00045D01
		[Bindable(true)]
		[XmlAttribute("MaSokcb")]
		public string MaSokcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.MaSokcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.MaSokcb, value);
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x00047B14 File Offset: 0x00045D14
		// (set) Token: 0x060012EF RID: 4847 RVA: 0x00047B31 File Offset: 0x00045D31
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.DonGia, value);
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x00047B48 File Offset: 0x00045D48
		// (set) Token: 0x060012F1 RID: 4849 RVA: 0x00047B65 File Offset: 0x00045D65
		[XmlAttribute("BhytChitra")]
		[Bindable(true)]
		public decimal BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.BhytChitra, value);
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x00047B7C File Offset: 0x00045D7C
		// (set) Token: 0x060012F3 RID: 4851 RVA: 0x00047B99 File Offset: 0x00045D99
		[Bindable(true)]
		[XmlAttribute("BnhanChitra")]
		public decimal BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060012F4 RID: 4852 RVA: 0x00047BB0 File Offset: 0x00045DB0
		// (set) Token: 0x060012F5 RID: 4853 RVA: 0x00047BCD File Offset: 0x00045DCD
		[XmlAttribute("PtramBhytGoc")]
		[Bindable(true)]
		public decimal PtramBhytGoc
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.PtramBhytGoc);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.PtramBhytGoc, value);
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060012F6 RID: 4854 RVA: 0x00047BE4 File Offset: 0x00045DE4
		// (set) Token: 0x060012F7 RID: 4855 RVA: 0x00047C01 File Offset: 0x00045E01
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public decimal PtramBhyt
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060012F8 RID: 4856 RVA: 0x00047C18 File Offset: 0x00045E18
		// (set) Token: 0x060012F9 RID: 4857 RVA: 0x00047C35 File Offset: 0x00045E35
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbDangkySokham.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.PhuThu, value);
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060012FA RID: 4858 RVA: 0x00047C4C File Offset: 0x00045E4C
		// (set) Token: 0x060012FB RID: 4859 RVA: 0x00047C69 File Offset: 0x00045E69
		[Bindable(true)]
		[XmlAttribute("TrangthaiThanhtoan")]
		public byte TrangthaiThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDangkySokham.Columns.TrangthaiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.TrangthaiThanhtoan, value);
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x00047C80 File Offset: 0x00045E80
		// (set) Token: 0x060012FD RID: 4861 RVA: 0x00047C9D File Offset: 0x00045E9D
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long? IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDangkySokham.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x00047CB4 File Offset: 0x00045EB4
		// (set) Token: 0x060012FF RID: 4863 RVA: 0x00047CD1 File Offset: 0x00045ED1
		[Bindable(true)]
		[XmlAttribute("NgayThanhtoan")]
		public DateTime? NgayThanhtoan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkySokham.Columns.NgayThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NgayThanhtoan, value);
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001300 RID: 4864 RVA: 0x00047CE8 File Offset: 0x00045EE8
		// (set) Token: 0x06001301 RID: 4865 RVA: 0x00047D05 File Offset: 0x00045F05
		[XmlAttribute("NguoiThanhtoan")]
		[Bindable(true)]
		public string NguoiThanhtoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.NguoiThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NguoiThanhtoan, value);
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x00047D18 File Offset: 0x00045F18
		// (set) Token: 0x06001303 RID: 4867 RVA: 0x00047D35 File Offset: 0x00045F35
		[Bindable(true)]
		[XmlAttribute("TuTuc")]
		public byte TuTuc
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDangkySokham.Columns.TuTuc);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.TuTuc, value);
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x00047D4C File Offset: 0x00045F4C
		// (set) Token: 0x06001305 RID: 4869 RVA: 0x00047D69 File Offset: 0x00045F69
		[XmlAttribute("MaDoituongkcb")]
		[Bindable(true)]
		public string MaDoituongkcb
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.MaDoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.MaDoituongkcb, value);
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x00047D7C File Offset: 0x00045F7C
		// (set) Token: 0x06001307 RID: 4871 RVA: 0x00047D99 File Offset: 0x00045F99
		[Bindable(true)]
		[XmlAttribute("IdDoituongkcb")]
		public short IdDoituongkcb
		{
			get
			{
				return base.GetColumnValue<short>(KcbDangkySokham.Columns.IdDoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdDoituongkcb, value);
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x00047DB0 File Offset: 0x00045FB0
		// (set) Token: 0x06001309 RID: 4873 RVA: 0x00047DCD File Offset: 0x00045FCD
		[XmlAttribute("IdLoaidoituongkcb")]
		[Bindable(true)]
		public byte IdLoaidoituongkcb
		{
			get
			{
				return base.GetColumnValue<byte>(KcbDangkySokham.Columns.IdLoaidoituongkcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdLoaidoituongkcb, value);
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x00047DE4 File Offset: 0x00045FE4
		// (set) Token: 0x0600130B RID: 4875 RVA: 0x00047E01 File Offset: 0x00046001
		[XmlAttribute("IdKhoakcb")]
		[Bindable(true)]
		public short IdKhoakcb
		{
			get
			{
				return base.GetColumnValue<short>(KcbDangkySokham.Columns.IdKhoakcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdKhoakcb, value);
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x00047E18 File Offset: 0x00046018
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x00047E35 File Offset: 0x00046035
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbDangkySokham.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x00047E4C File Offset: 0x0004604C
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x00047E69 File Offset: 0x00046069
		[Bindable(true)]
		[XmlAttribute("IdGoi")]
		public int? IdGoi
		{
			get
			{
				return base.GetColumnValue<int?>(KcbDangkySokham.Columns.IdGoi);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdGoi, value);
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x00047E80 File Offset: 0x00046080
		// (set) Token: 0x06001311 RID: 4881 RVA: 0x00047E9D File Offset: 0x0004609D
		[XmlAttribute("TrongGoi")]
		[Bindable(true)]
		public byte? TrongGoi
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkySokham.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.TrongGoi, value);
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x00047EB4 File Offset: 0x000460B4
		// (set) Token: 0x06001313 RID: 4883 RVA: 0x00047ED1 File Offset: 0x000460D1
		[Bindable(true)]
		[XmlAttribute("NguonThanhtoan")]
		public byte? NguonThanhtoan
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkySokham.Columns.NguonThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NguonThanhtoan, value);
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x00047EE8 File Offset: 0x000460E8
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x00047F05 File Offset: 0x00046105
		[Bindable(true)]
		[XmlAttribute("Noitru")]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(KcbDangkySokham.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.Noitru, value);
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x00047F1C File Offset: 0x0004611C
		// (set) Token: 0x06001317 RID: 4887 RVA: 0x00047F39 File Offset: 0x00046139
		[XmlAttribute("IdLichsuDoituongKcb")]
		[Bindable(true)]
		public long? IdLichsuDoituongKcb
		{
			get
			{
				return base.GetColumnValue<long?>(KcbDangkySokham.Columns.IdLichsuDoituongKcb);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.IdLichsuDoituongKcb, value);
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x00047F50 File Offset: 0x00046150
		// (set) Token: 0x06001319 RID: 4889 RVA: 0x00047F6D File Offset: 0x0004616D
		[Bindable(true)]
		[XmlAttribute("MatheBhyt")]
		public string MatheBhyt
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.MatheBhyt);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.MatheBhyt, value);
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x00047F80 File Offset: 0x00046180
		// (set) Token: 0x0600131B RID: 4891 RVA: 0x00047F9D File Offset: 0x0004619D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbDangkySokham.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x00047FB4 File Offset: 0x000461B4
		// (set) Token: 0x0600131D RID: 4893 RVA: 0x00047FD1 File Offset: 0x000461D1
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x00047FE4 File Offset: 0x000461E4
		// (set) Token: 0x0600131F RID: 4895 RVA: 0x00048001 File Offset: 0x00046201
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbDangkySokham.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NgaySua, value);
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x00048018 File Offset: 0x00046218
		// (set) Token: 0x06001321 RID: 4897 RVA: 0x00048035 File Offset: 0x00046235
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbDangkySokham.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbDangkySokham.Columns.NguoiSua, value);
			}
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x00048048 File Offset: 0x00046248
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varMaSokcb, decimal varDonGia, decimal varBhytChitra, decimal varBnhanChitra, decimal varPtramBhytGoc, decimal varPtramBhyt, decimal varPhuThu, byte varTrangthaiThanhtoan, long? varIdThanhtoan, DateTime? varNgayThanhtoan, string varNguoiThanhtoan, byte varTuTuc, string varMaDoituongkcb, short varIdDoituongkcb, byte varIdLoaidoituongkcb, short varIdKhoakcb, short? varIdNhanvien, int? varIdGoi, byte? varTrongGoi, byte? varNguonThanhtoan, byte? varNoitru, long? varIdLichsuDoituongKcb, string varMatheBhyt, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			KcbDangkySokham kcbDangkySokham = new KcbDangkySokham();
			kcbDangkySokham.IdBenhnhan = varIdBenhnhan;
			kcbDangkySokham.MaLuotkham = varMaLuotkham;
			kcbDangkySokham.MaSokcb = varMaSokcb;
			kcbDangkySokham.DonGia = varDonGia;
			kcbDangkySokham.BhytChitra = varBhytChitra;
			kcbDangkySokham.BnhanChitra = varBnhanChitra;
			kcbDangkySokham.PtramBhytGoc = varPtramBhytGoc;
			kcbDangkySokham.PtramBhyt = varPtramBhyt;
			kcbDangkySokham.PhuThu = varPhuThu;
			kcbDangkySokham.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDangkySokham.IdThanhtoan = varIdThanhtoan;
			kcbDangkySokham.NgayThanhtoan = varNgayThanhtoan;
			kcbDangkySokham.NguoiThanhtoan = varNguoiThanhtoan;
			kcbDangkySokham.TuTuc = varTuTuc;
			kcbDangkySokham.MaDoituongkcb = varMaDoituongkcb;
			kcbDangkySokham.IdDoituongkcb = varIdDoituongkcb;
			kcbDangkySokham.IdLoaidoituongkcb = varIdLoaidoituongkcb;
			kcbDangkySokham.IdKhoakcb = varIdKhoakcb;
			kcbDangkySokham.IdNhanvien = varIdNhanvien;
			kcbDangkySokham.IdGoi = varIdGoi;
			kcbDangkySokham.TrongGoi = varTrongGoi;
			kcbDangkySokham.NguonThanhtoan = varNguonThanhtoan;
			kcbDangkySokham.Noitru = varNoitru;
			kcbDangkySokham.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbDangkySokham.MatheBhyt = varMatheBhyt;
			kcbDangkySokham.NgayTao = varNgayTao;
			kcbDangkySokham.NguoiTao = varNguoiTao;
			kcbDangkySokham.NgaySua = varNgaySua;
			kcbDangkySokham.NguoiSua = varNguoiSua;
			if (HttpContext.Current != null)
			{
				kcbDangkySokham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDangkySokham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0004819C File Offset: 0x0004639C
		public static void Update(long varIdSokcb, long varIdBenhnhan, string varMaLuotkham, string varMaSokcb, decimal varDonGia, decimal varBhytChitra, decimal varBnhanChitra, decimal varPtramBhytGoc, decimal varPtramBhyt, decimal varPhuThu, byte varTrangthaiThanhtoan, long? varIdThanhtoan, DateTime? varNgayThanhtoan, string varNguoiThanhtoan, byte varTuTuc, string varMaDoituongkcb, short varIdDoituongkcb, byte varIdLoaidoituongkcb, short varIdKhoakcb, short? varIdNhanvien, int? varIdGoi, byte? varTrongGoi, byte? varNguonThanhtoan, byte? varNoitru, long? varIdLichsuDoituongKcb, string varMatheBhyt, DateTime varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			KcbDangkySokham kcbDangkySokham = new KcbDangkySokham();
			kcbDangkySokham.IdSokcb = varIdSokcb;
			kcbDangkySokham.IdBenhnhan = varIdBenhnhan;
			kcbDangkySokham.MaLuotkham = varMaLuotkham;
			kcbDangkySokham.MaSokcb = varMaSokcb;
			kcbDangkySokham.DonGia = varDonGia;
			kcbDangkySokham.BhytChitra = varBhytChitra;
			kcbDangkySokham.BnhanChitra = varBnhanChitra;
			kcbDangkySokham.PtramBhytGoc = varPtramBhytGoc;
			kcbDangkySokham.PtramBhyt = varPtramBhyt;
			kcbDangkySokham.PhuThu = varPhuThu;
			kcbDangkySokham.TrangthaiThanhtoan = varTrangthaiThanhtoan;
			kcbDangkySokham.IdThanhtoan = varIdThanhtoan;
			kcbDangkySokham.NgayThanhtoan = varNgayThanhtoan;
			kcbDangkySokham.NguoiThanhtoan = varNguoiThanhtoan;
			kcbDangkySokham.TuTuc = varTuTuc;
			kcbDangkySokham.MaDoituongkcb = varMaDoituongkcb;
			kcbDangkySokham.IdDoituongkcb = varIdDoituongkcb;
			kcbDangkySokham.IdLoaidoituongkcb = varIdLoaidoituongkcb;
			kcbDangkySokham.IdKhoakcb = varIdKhoakcb;
			kcbDangkySokham.IdNhanvien = varIdNhanvien;
			kcbDangkySokham.IdGoi = varIdGoi;
			kcbDangkySokham.TrongGoi = varTrongGoi;
			kcbDangkySokham.NguonThanhtoan = varNguonThanhtoan;
			kcbDangkySokham.Noitru = varNoitru;
			kcbDangkySokham.IdLichsuDoituongKcb = varIdLichsuDoituongKcb;
			kcbDangkySokham.MatheBhyt = varMatheBhyt;
			kcbDangkySokham.NgayTao = varNgayTao;
			kcbDangkySokham.NguoiTao = varNguoiTao;
			kcbDangkySokham.NgaySua = varNgaySua;
			kcbDangkySokham.NguoiSua = varNguoiSua;
			kcbDangkySokham.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbDangkySokham.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbDangkySokham.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x00048304 File Offset: 0x00046504
		public static TableSchema.TableColumn IdSokcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[0];
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x00048328 File Offset: 0x00046528
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[1];
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x0004834C File Offset: 0x0004654C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[2];
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x00048370 File Offset: 0x00046570
		public static TableSchema.TableColumn MaSokcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[3];
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x00048394 File Offset: 0x00046594
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[4];
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x000483B8 File Offset: 0x000465B8
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[5];
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x000483DC File Offset: 0x000465DC
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[6];
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x00048400 File Offset: 0x00046600
		public static TableSchema.TableColumn PtramBhytGocColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[7];
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x00048424 File Offset: 0x00046624
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[8];
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x00048448 File Offset: 0x00046648
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[9];
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x0004846C File Offset: 0x0004666C
		public static TableSchema.TableColumn TrangthaiThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[10];
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x00048490 File Offset: 0x00046690
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[11];
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x000484B4 File Offset: 0x000466B4
		public static TableSchema.TableColumn NgayThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[12];
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x000484D8 File Offset: 0x000466D8
		public static TableSchema.TableColumn NguoiThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[13];
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x000484FC File Offset: 0x000466FC
		public static TableSchema.TableColumn TuTucColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[14];
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x00048520 File Offset: 0x00046720
		public static TableSchema.TableColumn MaDoituongkcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[15];
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x00048544 File Offset: 0x00046744
		public static TableSchema.TableColumn IdDoituongkcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[16];
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x00048568 File Offset: 0x00046768
		public static TableSchema.TableColumn IdLoaidoituongkcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[17];
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x0004858C File Offset: 0x0004678C
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[18];
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x000485B0 File Offset: 0x000467B0
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[19];
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x000485D4 File Offset: 0x000467D4
		public static TableSchema.TableColumn IdGoiColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[20];
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x000485F8 File Offset: 0x000467F8
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[21];
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x0004861C File Offset: 0x0004681C
		public static TableSchema.TableColumn NguonThanhtoanColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[22];
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x00048640 File Offset: 0x00046840
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[23];
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x00048664 File Offset: 0x00046864
		public static TableSchema.TableColumn IdLichsuDoituongKcbColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[24];
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x00048688 File Offset: 0x00046888
		public static TableSchema.TableColumn MatheBhytColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[25];
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x000486AC File Offset: 0x000468AC
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[26];
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x000486D0 File Offset: 0x000468D0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[27];
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x000486F4 File Offset: 0x000468F4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[28];
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x00048718 File Offset: 0x00046918
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbDangkySokham.Schema.Columns[29];
			}
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0004873C File Offset: 0x0004693C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x00048754 File Offset: 0x00046954
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0004876C File Offset: 0x0004696C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x00048774 File Offset: 0x00046974
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0004877D File Offset: 0x0004697D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00048786 File Offset: 0x00046986
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x00048790 File Offset: 0x00046990
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x000487A8 File Offset: 0x000469A8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x000487C0 File Offset: 0x000469C0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x000487D8 File Offset: 0x000469D8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x000487F0 File Offset: 0x000469F0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x00048808 File Offset: 0x00046A08
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x0004881F File Offset: 0x00046A1F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x00048827 File Offset: 0x00046A27
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x0004882F File Offset: 0x00046A2F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x00048838 File Offset: 0x00046A38
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x00048850 File Offset: 0x00046A50
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00048868 File Offset: 0x00046A68
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00048880 File Offset: 0x00046A80
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x00048897 File Offset: 0x00046A97
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x000488A4 File Offset: 0x00046AA4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x000488BC File Offset: 0x00046ABC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x000488D4 File Offset: 0x00046AD4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x000488EC File Offset: 0x00046AEC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x00048904 File Offset: 0x00046B04
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x0004891C File Offset: 0x00046B1C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00048928 File Offset: 0x00046B28
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0004893F File Offset: 0x00046B3F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x00048948 File Offset: 0x00046B48
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x00048954 File Offset: 0x00046B54
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0004896B File Offset: 0x00046B6B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00048973 File Offset: 0x00046B73
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0004897B File Offset: 0x00046B7B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00048984 File Offset: 0x00046B84
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0004899B File Offset: 0x00046B9B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x000489A4 File Offset: 0x00046BA4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x000489BB File Offset: 0x00046BBB
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x000489C4 File Offset: 0x00046BC4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x000489DC File Offset: 0x00046BDC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x000489F4 File Offset: 0x00046BF4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200009C RID: 156
		public struct Columns
		{
			// Token: 0x0400040F RID: 1039
			public static string IdSokcb = "id_sokcb";

			// Token: 0x04000410 RID: 1040
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000411 RID: 1041
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000412 RID: 1042
			public static string MaSokcb = "ma_sokcb";

			// Token: 0x04000413 RID: 1043
			public static string DonGia = "don_gia";

			// Token: 0x04000414 RID: 1044
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000415 RID: 1045
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000416 RID: 1046
			public static string PtramBhytGoc = "ptram_bhyt_goc";

			// Token: 0x04000417 RID: 1047
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000418 RID: 1048
			public static string PhuThu = "phu_thu";

			// Token: 0x04000419 RID: 1049
			public static string TrangthaiThanhtoan = "trangthai_thanhtoan";

			// Token: 0x0400041A RID: 1050
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x0400041B RID: 1051
			public static string NgayThanhtoan = "ngay_thanhtoan";

			// Token: 0x0400041C RID: 1052
			public static string NguoiThanhtoan = "nguoi_thanhtoan";

			// Token: 0x0400041D RID: 1053
			public static string TuTuc = "tu_tuc";

			// Token: 0x0400041E RID: 1054
			public static string MaDoituongkcb = "ma_doituongkcb";

			// Token: 0x0400041F RID: 1055
			public static string IdDoituongkcb = "id_doituongkcb";

			// Token: 0x04000420 RID: 1056
			public static string IdLoaidoituongkcb = "id_loaidoituongkcb";

			// Token: 0x04000421 RID: 1057
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x04000422 RID: 1058
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000423 RID: 1059
			public static string IdGoi = "id_goi";

			// Token: 0x04000424 RID: 1060
			public static string TrongGoi = "trong_goi";

			// Token: 0x04000425 RID: 1061
			public static string NguonThanhtoan = "nguon_thanhtoan";

			// Token: 0x04000426 RID: 1062
			public static string Noitru = "noitru";

			// Token: 0x04000427 RID: 1063
			public static string IdLichsuDoituongKcb = "id_lichsu_doituong_Kcb";

			// Token: 0x04000428 RID: 1064
			public static string MatheBhyt = "mathe_bhyt";

			// Token: 0x04000429 RID: 1065
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400042A RID: 1066
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400042B RID: 1067
			public static string NgaySua = "ngay_sua";

			// Token: 0x0400042C RID: 1068
			public static string NguoiSua = "nguoi_sua";
		}
	}
}
