using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002E4 RID: 740
	[Serializable]
	public class Xml3917 : ActiveRecord<Xml3917>, IActiveRecord, IRecordBase
	{
		// Token: 0x06005D57 RID: 23895 RVA: 0x00179148 File Offset: 0x00177348
		public Xml3917()
		{
			Xml3917.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06005D58 RID: 23896 RVA: 0x00179167 File Offset: 0x00177367
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06005D59 RID: 23897 RVA: 0x00179174 File Offset: 0x00177374
		public Xml3917(bool useDatabaseDefaults)
		{
			Xml3917.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06005D5A RID: 23898 RVA: 0x001791A6 File Offset: 0x001773A6
		public Xml3917(object keyID)
		{
			Xml3917.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06005D5B RID: 23899 RVA: 0x001791C6 File Offset: 0x001773C6
		public Xml3917(string columnName, object columnValue)
		{
			Xml3917.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06005D5C RID: 23900 RVA: 0x001791E7 File Offset: 0x001773E7
		protected static void SetSQLProps()
		{
			Xml3917.GetTableSchema();
		}

		// Token: 0x06005D5D RID: 23901 RVA: 0x001791F0 File Offset: 0x001773F0
		public static Query CreateQuery()
		{
			return new Query(Xml3917.Schema);
		}

		// Token: 0x170020D9 RID: 8409
		// (get) Token: 0x06005D5E RID: 23902 RVA: 0x0017920C File Offset: 0x0017740C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<Xml3917>.BaseSchema == null)
				{
					Xml3917.SetSQLProps();
				}
				return RecordBase<Xml3917>.BaseSchema;
			}
		}

		// Token: 0x06005D5F RID: 23903 RVA: 0x00179238 File Offset: 0x00177438
		private static void GetTableSchema()
		{
			if (!RecordBase<Xml3917>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("XML_3_917", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "MA_LK";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 20;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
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
				tableColumn3.ColumnName = "MA_DICH_VU";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "MA_VAT_TU";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 255;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "MA_NHOM";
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
				tableColumn6.ColumnName = "TEN_DICH_VU";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 1024;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "DON_VI_TINH";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 50;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "SO_LUONG";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "DON_GIA";
				tableColumn9.DataType = DbType.Decimal;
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
				tableColumn10.ColumnName = "TYLE_TT";
				tableColumn10.DataType = DbType.Int32;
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
				tableColumn11.ColumnName = "THANH_TIEN";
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
				tableColumn12.ColumnName = "MA_KHOA";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "MA_BAC_SI";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 50;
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
				tableColumn14.MaxLength = 255;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "NGAY_YL";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 12;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "NGAY_KQ";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 12;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "MA_PTTT";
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
				tableColumn18.ColumnName = "GOI_VTYT";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 5;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "TEN_VAT_TU";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 1024;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "PHAM_VI";
				tableColumn20.DataType = DbType.Int32;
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
				tableColumn21.ColumnName = "TT_THAU";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 50;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "T_TRANTT";
				tableColumn22.DataType = DbType.Decimal;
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
				tableColumn23.ColumnName = "MUC_HUONG";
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
				tableColumn24.ColumnName = "T_NGUONKHAC";
				tableColumn24.DataType = DbType.Decimal;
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
				tableColumn25.ColumnName = "T_BNTT";
				tableColumn25.DataType = DbType.Decimal;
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
				tableColumn26.ColumnName = "T_BHTT";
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
				tableColumn27.ColumnName = "T_BNCCT";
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
				tableColumn28.ColumnName = "T_NGOAIDS";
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
				tableColumn29.ColumnName = "MA_GIUONG";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 50;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "ID_XML3";
				tableColumn30.DataType = DbType.Int64;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = true;
				tableColumn30.IsNullable = false;
				tableColumn30.IsPrimaryKey = true;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				RecordBase<Xml3917>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("XML_3_917", table);
			}
		}

		// Token: 0x170020DA RID: 8410
		// (get) Token: 0x06005D60 RID: 23904 RVA: 0x0017A13C File Offset: 0x0017833C
		// (set) Token: 0x06005D61 RID: 23905 RVA: 0x0017A159 File Offset: 0x00178359
		[XmlAttribute("MaLk")]
		[Bindable(true)]
		public string MaLk
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.MaLk);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaLk, value);
			}
		}

		// Token: 0x170020DB RID: 8411
		// (get) Token: 0x06005D62 RID: 23906 RVA: 0x0017A16C File Offset: 0x0017836C
		// (set) Token: 0x06005D63 RID: 23907 RVA: 0x0017A189 File Offset: 0x00178389
		[XmlAttribute("Stt")]
		[Bindable(true)]
		public int? Stt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml3917.Columns.Stt);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.Stt, value);
			}
		}

		// Token: 0x170020DC RID: 8412
		// (get) Token: 0x06005D64 RID: 23908 RVA: 0x0017A1A0 File Offset: 0x001783A0
		// (set) Token: 0x06005D65 RID: 23909 RVA: 0x0017A1BD File Offset: 0x001783BD
		[Bindable(true)]
		[XmlAttribute("MaDichVu")]
		public string MaDichVu
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.MaDichVu);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaDichVu, value);
			}
		}

		// Token: 0x170020DD RID: 8413
		// (get) Token: 0x06005D66 RID: 23910 RVA: 0x0017A1D0 File Offset: 0x001783D0
		// (set) Token: 0x06005D67 RID: 23911 RVA: 0x0017A1ED File Offset: 0x001783ED
		[XmlAttribute("MaVatTu")]
		[Bindable(true)]
		public string MaVatTu
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.MaVatTu);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaVatTu, value);
			}
		}

		// Token: 0x170020DE RID: 8414
		// (get) Token: 0x06005D68 RID: 23912 RVA: 0x0017A200 File Offset: 0x00178400
		// (set) Token: 0x06005D69 RID: 23913 RVA: 0x0017A21D File Offset: 0x0017841D
		[Bindable(true)]
		[XmlAttribute("MaNhom")]
		public string MaNhom
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.MaNhom);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaNhom, value);
			}
		}

		// Token: 0x170020DF RID: 8415
		// (get) Token: 0x06005D6A RID: 23914 RVA: 0x0017A230 File Offset: 0x00178430
		// (set) Token: 0x06005D6B RID: 23915 RVA: 0x0017A24D File Offset: 0x0017844D
		[XmlAttribute("TenDichVu")]
		[Bindable(true)]
		public string TenDichVu
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.TenDichVu);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TenDichVu, value);
			}
		}

		// Token: 0x170020E0 RID: 8416
		// (get) Token: 0x06005D6C RID: 23916 RVA: 0x0017A260 File Offset: 0x00178460
		// (set) Token: 0x06005D6D RID: 23917 RVA: 0x0017A27D File Offset: 0x0017847D
		[Bindable(true)]
		[XmlAttribute("DonViTinh")]
		public string DonViTinh
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.DonViTinh);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.DonViTinh, value);
			}
		}

		// Token: 0x170020E1 RID: 8417
		// (get) Token: 0x06005D6E RID: 23918 RVA: 0x0017A290 File Offset: 0x00178490
		// (set) Token: 0x06005D6F RID: 23919 RVA: 0x0017A2AD File Offset: 0x001784AD
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public decimal? SoLuong
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.SoLuong, value);
			}
		}

		// Token: 0x170020E2 RID: 8418
		// (get) Token: 0x06005D70 RID: 23920 RVA: 0x0017A2C4 File Offset: 0x001784C4
		// (set) Token: 0x06005D71 RID: 23921 RVA: 0x0017A2E1 File Offset: 0x001784E1
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.DonGia, value);
			}
		}

		// Token: 0x170020E3 RID: 8419
		// (get) Token: 0x06005D72 RID: 23922 RVA: 0x0017A2F8 File Offset: 0x001784F8
		// (set) Token: 0x06005D73 RID: 23923 RVA: 0x0017A315 File Offset: 0x00178515
		[XmlAttribute("TyleTt")]
		[Bindable(true)]
		public int? TyleTt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml3917.Columns.TyleTt);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TyleTt, value);
			}
		}

		// Token: 0x170020E4 RID: 8420
		// (get) Token: 0x06005D74 RID: 23924 RVA: 0x0017A32C File Offset: 0x0017852C
		// (set) Token: 0x06005D75 RID: 23925 RVA: 0x0017A349 File Offset: 0x00178549
		[XmlAttribute("ThanhTien")]
		[Bindable(true)]
		public decimal? ThanhTien
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.ThanhTien);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.ThanhTien, value);
			}
		}

		// Token: 0x170020E5 RID: 8421
		// (get) Token: 0x06005D76 RID: 23926 RVA: 0x0017A360 File Offset: 0x00178560
		// (set) Token: 0x06005D77 RID: 23927 RVA: 0x0017A37D File Offset: 0x0017857D
		[Bindable(true)]
		[XmlAttribute("MaKhoa")]
		public string MaKhoa
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.MaKhoa);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaKhoa, value);
			}
		}

		// Token: 0x170020E6 RID: 8422
		// (get) Token: 0x06005D78 RID: 23928 RVA: 0x0017A390 File Offset: 0x00178590
		// (set) Token: 0x06005D79 RID: 23929 RVA: 0x0017A3AD File Offset: 0x001785AD
		[Bindable(true)]
		[XmlAttribute("MaBacSi")]
		public string MaBacSi
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.MaBacSi);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaBacSi, value);
			}
		}

		// Token: 0x170020E7 RID: 8423
		// (get) Token: 0x06005D7A RID: 23930 RVA: 0x0017A3C0 File Offset: 0x001785C0
		// (set) Token: 0x06005D7B RID: 23931 RVA: 0x0017A3DD File Offset: 0x001785DD
		[Bindable(true)]
		[XmlAttribute("MaBenh")]
		public string MaBenh
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.MaBenh);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaBenh, value);
			}
		}

		// Token: 0x170020E8 RID: 8424
		// (get) Token: 0x06005D7C RID: 23932 RVA: 0x0017A3F0 File Offset: 0x001785F0
		// (set) Token: 0x06005D7D RID: 23933 RVA: 0x0017A40D File Offset: 0x0017860D
		[XmlAttribute("NgayYl")]
		[Bindable(true)]
		public string NgayYl
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.NgayYl);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.NgayYl, value);
			}
		}

		// Token: 0x170020E9 RID: 8425
		// (get) Token: 0x06005D7E RID: 23934 RVA: 0x0017A420 File Offset: 0x00178620
		// (set) Token: 0x06005D7F RID: 23935 RVA: 0x0017A43D File Offset: 0x0017863D
		[Bindable(true)]
		[XmlAttribute("NgayKq")]
		public string NgayKq
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.NgayKq);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.NgayKq, value);
			}
		}

		// Token: 0x170020EA RID: 8426
		// (get) Token: 0x06005D80 RID: 23936 RVA: 0x0017A450 File Offset: 0x00178650
		// (set) Token: 0x06005D81 RID: 23937 RVA: 0x0017A46D File Offset: 0x0017866D
		[XmlAttribute("MaPttt")]
		[Bindable(true)]
		public int? MaPttt
		{
			get
			{
				return base.GetColumnValue<int?>(Xml3917.Columns.MaPttt);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaPttt, value);
			}
		}

		// Token: 0x170020EB RID: 8427
		// (get) Token: 0x06005D82 RID: 23938 RVA: 0x0017A484 File Offset: 0x00178684
		// (set) Token: 0x06005D83 RID: 23939 RVA: 0x0017A4A1 File Offset: 0x001786A1
		[Bindable(true)]
		[XmlAttribute("GoiVtyt")]
		public string GoiVtyt
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.GoiVtyt);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.GoiVtyt, value);
			}
		}

		// Token: 0x170020EC RID: 8428
		// (get) Token: 0x06005D84 RID: 23940 RVA: 0x0017A4B4 File Offset: 0x001786B4
		// (set) Token: 0x06005D85 RID: 23941 RVA: 0x0017A4D1 File Offset: 0x001786D1
		[XmlAttribute("TenVatTu")]
		[Bindable(true)]
		public string TenVatTu
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.TenVatTu);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TenVatTu, value);
			}
		}

		// Token: 0x170020ED RID: 8429
		// (get) Token: 0x06005D86 RID: 23942 RVA: 0x0017A4E4 File Offset: 0x001786E4
		// (set) Token: 0x06005D87 RID: 23943 RVA: 0x0017A501 File Offset: 0x00178701
		[XmlAttribute("PhamVi")]
		[Bindable(true)]
		public int? PhamVi
		{
			get
			{
				return base.GetColumnValue<int?>(Xml3917.Columns.PhamVi);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.PhamVi, value);
			}
		}

		// Token: 0x170020EE RID: 8430
		// (get) Token: 0x06005D88 RID: 23944 RVA: 0x0017A518 File Offset: 0x00178718
		// (set) Token: 0x06005D89 RID: 23945 RVA: 0x0017A535 File Offset: 0x00178735
		[Bindable(true)]
		[XmlAttribute("TtThau")]
		public string TtThau
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.TtThau);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TtThau, value);
			}
		}

		// Token: 0x170020EF RID: 8431
		// (get) Token: 0x06005D8A RID: 23946 RVA: 0x0017A548 File Offset: 0x00178748
		// (set) Token: 0x06005D8B RID: 23947 RVA: 0x0017A565 File Offset: 0x00178765
		[XmlAttribute("TTrantt")]
		[Bindable(true)]
		public decimal? TTrantt
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.TTrantt);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TTrantt, value);
			}
		}

		// Token: 0x170020F0 RID: 8432
		// (get) Token: 0x06005D8C RID: 23948 RVA: 0x0017A57C File Offset: 0x0017877C
		// (set) Token: 0x06005D8D RID: 23949 RVA: 0x0017A599 File Offset: 0x00178799
		[Bindable(true)]
		[XmlAttribute("MucHuong")]
		public int? MucHuong
		{
			get
			{
				return base.GetColumnValue<int?>(Xml3917.Columns.MucHuong);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MucHuong, value);
			}
		}

		// Token: 0x170020F1 RID: 8433
		// (get) Token: 0x06005D8E RID: 23950 RVA: 0x0017A5B0 File Offset: 0x001787B0
		// (set) Token: 0x06005D8F RID: 23951 RVA: 0x0017A5CD File Offset: 0x001787CD
		[XmlAttribute("TNguonkhac")]
		[Bindable(true)]
		public decimal? TNguonkhac
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.TNguonkhac);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TNguonkhac, value);
			}
		}

		// Token: 0x170020F2 RID: 8434
		// (get) Token: 0x06005D90 RID: 23952 RVA: 0x0017A5E4 File Offset: 0x001787E4
		// (set) Token: 0x06005D91 RID: 23953 RVA: 0x0017A601 File Offset: 0x00178801
		[Bindable(true)]
		[XmlAttribute("TBntt")]
		public decimal? TBntt
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.TBntt);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TBntt, value);
			}
		}

		// Token: 0x170020F3 RID: 8435
		// (get) Token: 0x06005D92 RID: 23954 RVA: 0x0017A618 File Offset: 0x00178818
		// (set) Token: 0x06005D93 RID: 23955 RVA: 0x0017A635 File Offset: 0x00178835
		[Bindable(true)]
		[XmlAttribute("TBhtt")]
		public decimal? TBhtt
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.TBhtt);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TBhtt, value);
			}
		}

		// Token: 0x170020F4 RID: 8436
		// (get) Token: 0x06005D94 RID: 23956 RVA: 0x0017A64C File Offset: 0x0017884C
		// (set) Token: 0x06005D95 RID: 23957 RVA: 0x0017A669 File Offset: 0x00178869
		[Bindable(true)]
		[XmlAttribute("TBncct")]
		public decimal? TBncct
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.TBncct);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TBncct, value);
			}
		}

		// Token: 0x170020F5 RID: 8437
		// (get) Token: 0x06005D96 RID: 23958 RVA: 0x0017A680 File Offset: 0x00178880
		// (set) Token: 0x06005D97 RID: 23959 RVA: 0x0017A69D File Offset: 0x0017889D
		[Bindable(true)]
		[XmlAttribute("TNgoaids")]
		public decimal? TNgoaids
		{
			get
			{
				return base.GetColumnValue<decimal?>(Xml3917.Columns.TNgoaids);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.TNgoaids, value);
			}
		}

		// Token: 0x170020F6 RID: 8438
		// (get) Token: 0x06005D98 RID: 23960 RVA: 0x0017A6B4 File Offset: 0x001788B4
		// (set) Token: 0x06005D99 RID: 23961 RVA: 0x0017A6D1 File Offset: 0x001788D1
		[Bindable(true)]
		[XmlAttribute("MaGiuong")]
		public string MaGiuong
		{
			get
			{
				return base.GetColumnValue<string>(Xml3917.Columns.MaGiuong);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.MaGiuong, value);
			}
		}

		// Token: 0x170020F7 RID: 8439
		// (get) Token: 0x06005D9A RID: 23962 RVA: 0x0017A6E4 File Offset: 0x001788E4
		// (set) Token: 0x06005D9B RID: 23963 RVA: 0x0017A701 File Offset: 0x00178901
		[XmlAttribute("IdXML3")]
		[Bindable(true)]
		public long IdXML3
		{
			get
			{
				return base.GetColumnValue<long>(Xml3917.Columns.IdXML3);
			}
			set
			{
				base.SetColumnValue(Xml3917.Columns.IdXML3, value);
			}
		}

		// Token: 0x06005D9C RID: 23964 RVA: 0x0017A718 File Offset: 0x00178918
		public static void Insert(string varMaLk, int? varStt, string varMaDichVu, string varMaVatTu, string varMaNhom, string varTenDichVu, string varDonViTinh, decimal? varSoLuong, decimal? varDonGia, int? varTyleTt, decimal? varThanhTien, string varMaKhoa, string varMaBacSi, string varMaBenh, string varNgayYl, string varNgayKq, int? varMaPttt, string varGoiVtyt, string varTenVatTu, int? varPhamVi, string varTtThau, decimal? varTTrantt, int? varMucHuong, decimal? varTNguonkhac, decimal? varTBntt, decimal? varTBhtt, decimal? varTBncct, decimal? varTNgoaids, string varMaGiuong)
		{
			Xml3917 xml = new Xml3917();
			xml.MaLk = varMaLk;
			xml.Stt = varStt;
			xml.MaDichVu = varMaDichVu;
			xml.MaVatTu = varMaVatTu;
			xml.MaNhom = varMaNhom;
			xml.TenDichVu = varTenDichVu;
			xml.DonViTinh = varDonViTinh;
			xml.SoLuong = varSoLuong;
			xml.DonGia = varDonGia;
			xml.TyleTt = varTyleTt;
			xml.ThanhTien = varThanhTien;
			xml.MaKhoa = varMaKhoa;
			xml.MaBacSi = varMaBacSi;
			xml.MaBenh = varMaBenh;
			xml.NgayYl = varNgayYl;
			xml.NgayKq = varNgayKq;
			xml.MaPttt = varMaPttt;
			xml.GoiVtyt = varGoiVtyt;
			xml.TenVatTu = varTenVatTu;
			xml.PhamVi = varPhamVi;
			xml.TtThau = varTtThau;
			xml.TTrantt = varTTrantt;
			xml.MucHuong = varMucHuong;
			xml.TNguonkhac = varTNguonkhac;
			xml.TBntt = varTBntt;
			xml.TBhtt = varTBhtt;
			xml.TBncct = varTBncct;
			xml.TNgoaids = varTNgoaids;
			xml.MaGiuong = varMaGiuong;
			if (HttpContext.Current != null)
			{
				xml.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				xml.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06005D9D RID: 23965 RVA: 0x0017A86C File Offset: 0x00178A6C
		public static void Update(string varMaLk, int? varStt, string varMaDichVu, string varMaVatTu, string varMaNhom, string varTenDichVu, string varDonViTinh, decimal? varSoLuong, decimal? varDonGia, int? varTyleTt, decimal? varThanhTien, string varMaKhoa, string varMaBacSi, string varMaBenh, string varNgayYl, string varNgayKq, int? varMaPttt, string varGoiVtyt, string varTenVatTu, int? varPhamVi, string varTtThau, decimal? varTTrantt, int? varMucHuong, decimal? varTNguonkhac, decimal? varTBntt, decimal? varTBhtt, decimal? varTBncct, decimal? varTNgoaids, string varMaGiuong, long varIdXML3)
		{
			Xml3917 xml = new Xml3917();
			xml.MaLk = varMaLk;
			xml.Stt = varStt;
			xml.MaDichVu = varMaDichVu;
			xml.MaVatTu = varMaVatTu;
			xml.MaNhom = varMaNhom;
			xml.TenDichVu = varTenDichVu;
			xml.DonViTinh = varDonViTinh;
			xml.SoLuong = varSoLuong;
			xml.DonGia = varDonGia;
			xml.TyleTt = varTyleTt;
			xml.ThanhTien = varThanhTien;
			xml.MaKhoa = varMaKhoa;
			xml.MaBacSi = varMaBacSi;
			xml.MaBenh = varMaBenh;
			xml.NgayYl = varNgayYl;
			xml.NgayKq = varNgayKq;
			xml.MaPttt = varMaPttt;
			xml.GoiVtyt = varGoiVtyt;
			xml.TenVatTu = varTenVatTu;
			xml.PhamVi = varPhamVi;
			xml.TtThau = varTtThau;
			xml.TTrantt = varTTrantt;
			xml.MucHuong = varMucHuong;
			xml.TNguonkhac = varTNguonkhac;
			xml.TBntt = varTBntt;
			xml.TBhtt = varTBhtt;
			xml.TBncct = varTBncct;
			xml.TNgoaids = varTNgoaids;
			xml.MaGiuong = varMaGiuong;
			xml.IdXML3 = varIdXML3;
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

		// Token: 0x170020F8 RID: 8440
		// (get) Token: 0x06005D9E RID: 23966 RVA: 0x0017A9D4 File Offset: 0x00178BD4
		public static TableSchema.TableColumn MaLkColumn
		{
			get
			{
				return Xml3917.Schema.Columns[0];
			}
		}

		// Token: 0x170020F9 RID: 8441
		// (get) Token: 0x06005D9F RID: 23967 RVA: 0x0017A9F8 File Offset: 0x00178BF8
		public static TableSchema.TableColumn SttColumn
		{
			get
			{
				return Xml3917.Schema.Columns[1];
			}
		}

		// Token: 0x170020FA RID: 8442
		// (get) Token: 0x06005DA0 RID: 23968 RVA: 0x0017AA1C File Offset: 0x00178C1C
		public static TableSchema.TableColumn MaDichVuColumn
		{
			get
			{
				return Xml3917.Schema.Columns[2];
			}
		}

		// Token: 0x170020FB RID: 8443
		// (get) Token: 0x06005DA1 RID: 23969 RVA: 0x0017AA40 File Offset: 0x00178C40
		public static TableSchema.TableColumn MaVatTuColumn
		{
			get
			{
				return Xml3917.Schema.Columns[3];
			}
		}

		// Token: 0x170020FC RID: 8444
		// (get) Token: 0x06005DA2 RID: 23970 RVA: 0x0017AA64 File Offset: 0x00178C64
		public static TableSchema.TableColumn MaNhomColumn
		{
			get
			{
				return Xml3917.Schema.Columns[4];
			}
		}

		// Token: 0x170020FD RID: 8445
		// (get) Token: 0x06005DA3 RID: 23971 RVA: 0x0017AA88 File Offset: 0x00178C88
		public static TableSchema.TableColumn TenDichVuColumn
		{
			get
			{
				return Xml3917.Schema.Columns[5];
			}
		}

		// Token: 0x170020FE RID: 8446
		// (get) Token: 0x06005DA4 RID: 23972 RVA: 0x0017AAAC File Offset: 0x00178CAC
		public static TableSchema.TableColumn DonViTinhColumn
		{
			get
			{
				return Xml3917.Schema.Columns[6];
			}
		}

		// Token: 0x170020FF RID: 8447
		// (get) Token: 0x06005DA5 RID: 23973 RVA: 0x0017AAD0 File Offset: 0x00178CD0
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return Xml3917.Schema.Columns[7];
			}
		}

		// Token: 0x17002100 RID: 8448
		// (get) Token: 0x06005DA6 RID: 23974 RVA: 0x0017AAF4 File Offset: 0x00178CF4
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return Xml3917.Schema.Columns[8];
			}
		}

		// Token: 0x17002101 RID: 8449
		// (get) Token: 0x06005DA7 RID: 23975 RVA: 0x0017AB18 File Offset: 0x00178D18
		public static TableSchema.TableColumn TyleTtColumn
		{
			get
			{
				return Xml3917.Schema.Columns[9];
			}
		}

		// Token: 0x17002102 RID: 8450
		// (get) Token: 0x06005DA8 RID: 23976 RVA: 0x0017AB3C File Offset: 0x00178D3C
		public static TableSchema.TableColumn ThanhTienColumn
		{
			get
			{
				return Xml3917.Schema.Columns[10];
			}
		}

		// Token: 0x17002103 RID: 8451
		// (get) Token: 0x06005DA9 RID: 23977 RVA: 0x0017AB60 File Offset: 0x00178D60
		public static TableSchema.TableColumn MaKhoaColumn
		{
			get
			{
				return Xml3917.Schema.Columns[11];
			}
		}

		// Token: 0x17002104 RID: 8452
		// (get) Token: 0x06005DAA RID: 23978 RVA: 0x0017AB84 File Offset: 0x00178D84
		public static TableSchema.TableColumn MaBacSiColumn
		{
			get
			{
				return Xml3917.Schema.Columns[12];
			}
		}

		// Token: 0x17002105 RID: 8453
		// (get) Token: 0x06005DAB RID: 23979 RVA: 0x0017ABA8 File Offset: 0x00178DA8
		public static TableSchema.TableColumn MaBenhColumn
		{
			get
			{
				return Xml3917.Schema.Columns[13];
			}
		}

		// Token: 0x17002106 RID: 8454
		// (get) Token: 0x06005DAC RID: 23980 RVA: 0x0017ABCC File Offset: 0x00178DCC
		public static TableSchema.TableColumn NgayYlColumn
		{
			get
			{
				return Xml3917.Schema.Columns[14];
			}
		}

		// Token: 0x17002107 RID: 8455
		// (get) Token: 0x06005DAD RID: 23981 RVA: 0x0017ABF0 File Offset: 0x00178DF0
		public static TableSchema.TableColumn NgayKqColumn
		{
			get
			{
				return Xml3917.Schema.Columns[15];
			}
		}

		// Token: 0x17002108 RID: 8456
		// (get) Token: 0x06005DAE RID: 23982 RVA: 0x0017AC14 File Offset: 0x00178E14
		public static TableSchema.TableColumn MaPtttColumn
		{
			get
			{
				return Xml3917.Schema.Columns[16];
			}
		}

		// Token: 0x17002109 RID: 8457
		// (get) Token: 0x06005DAF RID: 23983 RVA: 0x0017AC38 File Offset: 0x00178E38
		public static TableSchema.TableColumn GoiVtytColumn
		{
			get
			{
				return Xml3917.Schema.Columns[17];
			}
		}

		// Token: 0x1700210A RID: 8458
		// (get) Token: 0x06005DB0 RID: 23984 RVA: 0x0017AC5C File Offset: 0x00178E5C
		public static TableSchema.TableColumn TenVatTuColumn
		{
			get
			{
				return Xml3917.Schema.Columns[18];
			}
		}

		// Token: 0x1700210B RID: 8459
		// (get) Token: 0x06005DB1 RID: 23985 RVA: 0x0017AC80 File Offset: 0x00178E80
		public static TableSchema.TableColumn PhamViColumn
		{
			get
			{
				return Xml3917.Schema.Columns[19];
			}
		}

		// Token: 0x1700210C RID: 8460
		// (get) Token: 0x06005DB2 RID: 23986 RVA: 0x0017ACA4 File Offset: 0x00178EA4
		public static TableSchema.TableColumn TtThauColumn
		{
			get
			{
				return Xml3917.Schema.Columns[20];
			}
		}

		// Token: 0x1700210D RID: 8461
		// (get) Token: 0x06005DB3 RID: 23987 RVA: 0x0017ACC8 File Offset: 0x00178EC8
		public static TableSchema.TableColumn TTranttColumn
		{
			get
			{
				return Xml3917.Schema.Columns[21];
			}
		}

		// Token: 0x1700210E RID: 8462
		// (get) Token: 0x06005DB4 RID: 23988 RVA: 0x0017ACEC File Offset: 0x00178EEC
		public static TableSchema.TableColumn MucHuongColumn
		{
			get
			{
				return Xml3917.Schema.Columns[22];
			}
		}

		// Token: 0x1700210F RID: 8463
		// (get) Token: 0x06005DB5 RID: 23989 RVA: 0x0017AD10 File Offset: 0x00178F10
		public static TableSchema.TableColumn TNguonkhacColumn
		{
			get
			{
				return Xml3917.Schema.Columns[23];
			}
		}

		// Token: 0x17002110 RID: 8464
		// (get) Token: 0x06005DB6 RID: 23990 RVA: 0x0017AD34 File Offset: 0x00178F34
		public static TableSchema.TableColumn TBnttColumn
		{
			get
			{
				return Xml3917.Schema.Columns[24];
			}
		}

		// Token: 0x17002111 RID: 8465
		// (get) Token: 0x06005DB7 RID: 23991 RVA: 0x0017AD58 File Offset: 0x00178F58
		public static TableSchema.TableColumn TBhttColumn
		{
			get
			{
				return Xml3917.Schema.Columns[25];
			}
		}

		// Token: 0x17002112 RID: 8466
		// (get) Token: 0x06005DB8 RID: 23992 RVA: 0x0017AD7C File Offset: 0x00178F7C
		public static TableSchema.TableColumn TBncctColumn
		{
			get
			{
				return Xml3917.Schema.Columns[26];
			}
		}

		// Token: 0x17002113 RID: 8467
		// (get) Token: 0x06005DB9 RID: 23993 RVA: 0x0017ADA0 File Offset: 0x00178FA0
		public static TableSchema.TableColumn TNgoaidsColumn
		{
			get
			{
				return Xml3917.Schema.Columns[27];
			}
		}

		// Token: 0x17002114 RID: 8468
		// (get) Token: 0x06005DBA RID: 23994 RVA: 0x0017ADC4 File Offset: 0x00178FC4
		public static TableSchema.TableColumn MaGiuongColumn
		{
			get
			{
				return Xml3917.Schema.Columns[28];
			}
		}

		// Token: 0x17002115 RID: 8469
		// (get) Token: 0x06005DBB RID: 23995 RVA: 0x0017ADE8 File Offset: 0x00178FE8
		public static TableSchema.TableColumn IdXML3Column
		{
			get
			{
				return Xml3917.Schema.Columns[29];
			}
		}

		// Token: 0x06005DBC RID: 23996 RVA: 0x0017AE0C File Offset: 0x0017900C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06005DBD RID: 23997 RVA: 0x0017AE24 File Offset: 0x00179024
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06005DBE RID: 23998 RVA: 0x0017AE3C File Offset: 0x0017903C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06005DBF RID: 23999 RVA: 0x0017AE44 File Offset: 0x00179044
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005DC0 RID: 24000 RVA: 0x0017AE4D File Offset: 0x0017904D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005DC1 RID: 24001 RVA: 0x0017AE56 File Offset: 0x00179056
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06005DC2 RID: 24002 RVA: 0x0017AE60 File Offset: 0x00179060
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06005DC3 RID: 24003 RVA: 0x0017AE78 File Offset: 0x00179078
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06005DC4 RID: 24004 RVA: 0x0017AE90 File Offset: 0x00179090
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06005DC5 RID: 24005 RVA: 0x0017AEA8 File Offset: 0x001790A8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06005DC6 RID: 24006 RVA: 0x0017AEC0 File Offset: 0x001790C0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06005DC7 RID: 24007 RVA: 0x0017AED8 File Offset: 0x001790D8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06005DC8 RID: 24008 RVA: 0x0017AEEF File Offset: 0x001790EF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06005DC9 RID: 24009 RVA: 0x0017AEF7 File Offset: 0x001790F7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06005DCA RID: 24010 RVA: 0x0017AEFF File Offset: 0x001790FF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06005DCB RID: 24011 RVA: 0x0017AF08 File Offset: 0x00179108
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06005DCC RID: 24012 RVA: 0x0017AF20 File Offset: 0x00179120
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06005DCD RID: 24013 RVA: 0x0017AF38 File Offset: 0x00179138
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06005DCE RID: 24014 RVA: 0x0017AF50 File Offset: 0x00179150
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06005DCF RID: 24015 RVA: 0x0017AF67 File Offset: 0x00179167
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06005DD0 RID: 24016 RVA: 0x0017AF74 File Offset: 0x00179174
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06005DD1 RID: 24017 RVA: 0x0017AF8C File Offset: 0x0017918C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06005DD2 RID: 24018 RVA: 0x0017AFA4 File Offset: 0x001791A4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06005DD3 RID: 24019 RVA: 0x0017AFBC File Offset: 0x001791BC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06005DD4 RID: 24020 RVA: 0x0017AFD4 File Offset: 0x001791D4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06005DD5 RID: 24021 RVA: 0x0017AFEC File Offset: 0x001791EC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06005DD6 RID: 24022 RVA: 0x0017AFF8 File Offset: 0x001791F8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06005DD7 RID: 24023 RVA: 0x0017B00F File Offset: 0x0017920F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06005DD8 RID: 24024 RVA: 0x0017B018 File Offset: 0x00179218
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06005DD9 RID: 24025 RVA: 0x0017B024 File Offset: 0x00179224
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06005DDA RID: 24026 RVA: 0x0017B03B File Offset: 0x0017923B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06005DDB RID: 24027 RVA: 0x0017B043 File Offset: 0x00179243
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06005DDC RID: 24028 RVA: 0x0017B04B File Offset: 0x0017924B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06005DDD RID: 24029 RVA: 0x0017B054 File Offset: 0x00179254
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06005DDE RID: 24030 RVA: 0x0017B06B File Offset: 0x0017926B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06005DDF RID: 24031 RVA: 0x0017B074 File Offset: 0x00179274
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06005DE0 RID: 24032 RVA: 0x0017B08B File Offset: 0x0017928B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06005DE1 RID: 24033 RVA: 0x0017B094 File Offset: 0x00179294
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06005DE2 RID: 24034 RVA: 0x0017B0AC File Offset: 0x001792AC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06005DE3 RID: 24035 RVA: 0x0017B0C4 File Offset: 0x001792C4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020002E5 RID: 741
		public struct Columns
		{
			// Token: 0x04001398 RID: 5016
			public static string MaLk = "MA_LK";

			// Token: 0x04001399 RID: 5017
			public static string Stt = "STT";

			// Token: 0x0400139A RID: 5018
			public static string MaDichVu = "MA_DICH_VU";

			// Token: 0x0400139B RID: 5019
			public static string MaVatTu = "MA_VAT_TU";

			// Token: 0x0400139C RID: 5020
			public static string MaNhom = "MA_NHOM";

			// Token: 0x0400139D RID: 5021
			public static string TenDichVu = "TEN_DICH_VU";

			// Token: 0x0400139E RID: 5022
			public static string DonViTinh = "DON_VI_TINH";

			// Token: 0x0400139F RID: 5023
			public static string SoLuong = "SO_LUONG";

			// Token: 0x040013A0 RID: 5024
			public static string DonGia = "DON_GIA";

			// Token: 0x040013A1 RID: 5025
			public static string TyleTt = "TYLE_TT";

			// Token: 0x040013A2 RID: 5026
			public static string ThanhTien = "THANH_TIEN";

			// Token: 0x040013A3 RID: 5027
			public static string MaKhoa = "MA_KHOA";

			// Token: 0x040013A4 RID: 5028
			public static string MaBacSi = "MA_BAC_SI";

			// Token: 0x040013A5 RID: 5029
			public static string MaBenh = "MA_BENH";

			// Token: 0x040013A6 RID: 5030
			public static string NgayYl = "NGAY_YL";

			// Token: 0x040013A7 RID: 5031
			public static string NgayKq = "NGAY_KQ";

			// Token: 0x040013A8 RID: 5032
			public static string MaPttt = "MA_PTTT";

			// Token: 0x040013A9 RID: 5033
			public static string GoiVtyt = "GOI_VTYT";

			// Token: 0x040013AA RID: 5034
			public static string TenVatTu = "TEN_VAT_TU";

			// Token: 0x040013AB RID: 5035
			public static string PhamVi = "PHAM_VI";

			// Token: 0x040013AC RID: 5036
			public static string TtThau = "TT_THAU";

			// Token: 0x040013AD RID: 5037
			public static string TTrantt = "T_TRANTT";

			// Token: 0x040013AE RID: 5038
			public static string MucHuong = "MUC_HUONG";

			// Token: 0x040013AF RID: 5039
			public static string TNguonkhac = "T_NGUONKHAC";

			// Token: 0x040013B0 RID: 5040
			public static string TBntt = "T_BNTT";

			// Token: 0x040013B1 RID: 5041
			public static string TBhtt = "T_BHTT";

			// Token: 0x040013B2 RID: 5042
			public static string TBncct = "T_BNCCT";

			// Token: 0x040013B3 RID: 5043
			public static string TNgoaids = "T_NGOAIDS";

			// Token: 0x040013B4 RID: 5044
			public static string MaGiuong = "MA_GIUONG";

			// Token: 0x040013B5 RID: 5045
			public static string IdXML3 = "ID_XML3";
		}
	}
}
