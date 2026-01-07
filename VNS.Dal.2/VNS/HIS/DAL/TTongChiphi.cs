using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000298 RID: 664
	[Serializable]
	public class TTongChiphi : ActiveRecord<TTongChiphi>, IActiveRecord, IRecordBase
	{
		// Token: 0x060051B1 RID: 20913 RVA: 0x0014451C File Offset: 0x0014271C
		public TTongChiphi()
		{
			TTongChiphi.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x0014453B File Offset: 0x0014273B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x00144548 File Offset: 0x00142748
		public TTongChiphi(bool useDatabaseDefaults)
		{
			TTongChiphi.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060051B4 RID: 20916 RVA: 0x0014457A File Offset: 0x0014277A
		public TTongChiphi(object keyID)
		{
			TTongChiphi.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x0014459A File Offset: 0x0014279A
		public TTongChiphi(string columnName, object columnValue)
		{
			TTongChiphi.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060051B6 RID: 20918 RVA: 0x001445BB File Offset: 0x001427BB
		protected static void SetSQLProps()
		{
			TTongChiphi.GetTableSchema();
		}

		// Token: 0x060051B7 RID: 20919 RVA: 0x001445C4 File Offset: 0x001427C4
		public static Query CreateQuery()
		{
			return new Query(TTongChiphi.Schema);
		}

		// Token: 0x17001BA2 RID: 7074
		// (get) Token: 0x060051B8 RID: 20920 RVA: 0x001445E0 File Offset: 0x001427E0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TTongChiphi>.BaseSchema == null)
				{
					TTongChiphi.SetSQLProps();
				}
				return RecordBase<TTongChiphi>.BaseSchema;
			}
		}

		// Token: 0x060051B9 RID: 20921 RVA: 0x0014460C File Offset: 0x0014280C
		private static void GetTableSchema()
		{
			if (!RecordBase<TTongChiphi>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("T_TONG_CHIPHI", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "Patient_ID";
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
				tableColumn3.ColumnName = "Patient_Code";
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
				tableColumn4.ColumnName = "PaymentType_ID";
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
				tableColumn5.ColumnName = "ID_DVU";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "TEN_DVU";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 200;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "DVT";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 30;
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
				tableColumn8.DataType = DbType.Int32;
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
				tableColumn10.ColumnName = "PHU_THU";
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
				tableColumn11.ColumnName = "BHCT";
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
				tableColumn12.ColumnName = "BNCT";
				tableColumn12.DataType = DbType.Decimal;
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
				tableColumn13.ColumnName = "ID_PHIEU";
				tableColumn13.DataType = DbType.Int32;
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
				tableColumn14.ColumnName = "ID_PHIEU_CT";
				tableColumn14.DataType = DbType.Int32;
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
				tableColumn15.ColumnName = "IsPayment";
				tableColumn15.DataType = DbType.Int32;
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
				tableColumn16.ColumnName = "Payment_Status";
				tableColumn16.DataType = DbType.Int32;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "((0))";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "NGUOI_TAO";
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
				tableColumn18.ColumnName = "NGAY_TAO";
				tableColumn18.DataType = DbType.DateTime;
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
				tableColumn19.ColumnName = "NGAY_DKY";
				tableColumn19.DataType = DbType.DateTime;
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
				tableColumn20.ColumnName = "ID_KHOA";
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
				tableColumn21.ColumnName = "XAC_NHAN";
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
				tableColumn22.ColumnName = "NOI_TRU";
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
				tableColumn23.ColumnName = "MA_KIEU_DVU";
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
				tableColumn24.ColumnName = "ID_GOI_DVU";
				tableColumn24.DataType = DbType.Int32;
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
				tableColumn25.ColumnName = "MA_KIEU_TTOAN";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 50;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "Payment_Date";
				tableColumn26.DataType = DbType.DateTime;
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
				tableColumn27.ColumnName = "TRONG_GOI";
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
				tableColumn28.ColumnName = "ID_LOAI_DVU";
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
				tableColumn29.ColumnName = "SO_PHIEU_RAVIEN";
				tableColumn29.DataType = DbType.Int32;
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
				tableColumn30.ColumnName = "Payment_ID";
				tableColumn30.DataType = DbType.Int32;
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
				tableColumn31.ColumnName = "DA_THIEN";
				tableColumn31.DataType = DbType.Int32;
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
				tableColumn32.ColumnName = "TEN_HIEN_THI";
				tableColumn32.DataType = DbType.String;
				tableColumn32.MaxLength = 200;
				tableColumn32.AutoIncrement = false;
				tableColumn32.IsNullable = true;
				tableColumn32.IsPrimaryKey = false;
				tableColumn32.IsForeignKey = false;
				tableColumn32.IsReadOnly = false;
				tableColumn32.DefaultSetting = "";
				tableColumn32.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn32);
				TableSchema.TableColumn tableColumn33 = new TableSchema.TableColumn(table);
				tableColumn33.ColumnName = "HIEN_THI";
				tableColumn33.DataType = DbType.Byte;
				tableColumn33.MaxLength = 0;
				tableColumn33.AutoIncrement = false;
				tableColumn33.IsNullable = true;
				tableColumn33.IsPrimaryKey = false;
				tableColumn33.IsForeignKey = false;
				tableColumn33.IsReadOnly = false;
				tableColumn33.DefaultSetting = "((1))";
				tableColumn33.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn33);
				TableSchema.TableColumn tableColumn34 = new TableSchema.TableColumn(table);
				tableColumn34.ColumnName = "ID_BSY_CDINH";
				tableColumn34.DataType = DbType.Int16;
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
				tableColumn35.ColumnName = "ID_KHOA_CDINH";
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
				tableColumn36.ColumnName = "TIEN_BN_TRA";
				tableColumn36.DataType = DbType.Decimal;
				tableColumn36.MaxLength = 0;
				tableColumn36.AutoIncrement = false;
				tableColumn36.IsNullable = true;
				tableColumn36.IsPrimaryKey = false;
				tableColumn36.IsForeignKey = false;
				tableColumn36.IsReadOnly = false;
				tableColumn36.DefaultSetting = "";
				tableColumn36.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn36);
				RecordBase<TTongChiphi>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("T_TONG_CHIPHI", table);
			}
		}

		// Token: 0x17001BA3 RID: 7075
		// (get) Token: 0x060051BA RID: 20922 RVA: 0x001457F0 File Offset: 0x001439F0
		// (set) Token: 0x060051BB RID: 20923 RVA: 0x0014580D File Offset: 0x00143A0D
		[XmlAttribute("Id")]
		[Bindable(true)]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(TTongChiphi.Columns.Id);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.Id, value);
			}
		}

		// Token: 0x17001BA4 RID: 7076
		// (get) Token: 0x060051BC RID: 20924 RVA: 0x00145824 File Offset: 0x00143A24
		// (set) Token: 0x060051BD RID: 20925 RVA: 0x00145841 File Offset: 0x00143A41
		[XmlAttribute("PatientId")]
		[Bindable(true)]
		public int? PatientId
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.PatientId);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.PatientId, value);
			}
		}

		// Token: 0x17001BA5 RID: 7077
		// (get) Token: 0x060051BE RID: 20926 RVA: 0x00145858 File Offset: 0x00143A58
		// (set) Token: 0x060051BF RID: 20927 RVA: 0x00145875 File Offset: 0x00143A75
		[XmlAttribute("PatientCode")]
		[Bindable(true)]
		public string PatientCode
		{
			get
			{
				return base.GetColumnValue<string>(TTongChiphi.Columns.PatientCode);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.PatientCode, value);
			}
		}

		// Token: 0x17001BA6 RID: 7078
		// (get) Token: 0x060051C0 RID: 20928 RVA: 0x00145888 File Offset: 0x00143A88
		// (set) Token: 0x060051C1 RID: 20929 RVA: 0x001458A5 File Offset: 0x00143AA5
		[XmlAttribute("PaymentTypeId")]
		[Bindable(true)]
		public int? PaymentTypeId
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.PaymentTypeId);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.PaymentTypeId, value);
			}
		}

		// Token: 0x17001BA7 RID: 7079
		// (get) Token: 0x060051C2 RID: 20930 RVA: 0x001458BC File Offset: 0x00143ABC
		// (set) Token: 0x060051C3 RID: 20931 RVA: 0x001458D9 File Offset: 0x00143AD9
		[Bindable(true)]
		[XmlAttribute("IdDvu")]
		public int? IdDvu
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.IdDvu);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IdDvu, value);
			}
		}

		// Token: 0x17001BA8 RID: 7080
		// (get) Token: 0x060051C4 RID: 20932 RVA: 0x001458F0 File Offset: 0x00143AF0
		// (set) Token: 0x060051C5 RID: 20933 RVA: 0x0014590D File Offset: 0x00143B0D
		[XmlAttribute("TenDvu")]
		[Bindable(true)]
		public string TenDvu
		{
			get
			{
				return base.GetColumnValue<string>(TTongChiphi.Columns.TenDvu);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.TenDvu, value);
			}
		}

		// Token: 0x17001BA9 RID: 7081
		// (get) Token: 0x060051C6 RID: 20934 RVA: 0x00145920 File Offset: 0x00143B20
		// (set) Token: 0x060051C7 RID: 20935 RVA: 0x0014593D File Offset: 0x00143B3D
		[Bindable(true)]
		[XmlAttribute("Dvt")]
		public string Dvt
		{
			get
			{
				return base.GetColumnValue<string>(TTongChiphi.Columns.Dvt);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.Dvt, value);
			}
		}

		// Token: 0x17001BAA RID: 7082
		// (get) Token: 0x060051C8 RID: 20936 RVA: 0x00145950 File Offset: 0x00143B50
		// (set) Token: 0x060051C9 RID: 20937 RVA: 0x0014596D File Offset: 0x00143B6D
		[XmlAttribute("SoLuong")]
		[Bindable(true)]
		public int? SoLuong
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.SoLuong, value);
			}
		}

		// Token: 0x17001BAB RID: 7083
		// (get) Token: 0x060051CA RID: 20938 RVA: 0x00145984 File Offset: 0x00143B84
		// (set) Token: 0x060051CB RID: 20939 RVA: 0x001459A1 File Offset: 0x00143BA1
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal? DonGia
		{
			get
			{
				return base.GetColumnValue<decimal?>(TTongChiphi.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.DonGia, value);
			}
		}

		// Token: 0x17001BAC RID: 7084
		// (get) Token: 0x060051CC RID: 20940 RVA: 0x001459B8 File Offset: 0x00143BB8
		// (set) Token: 0x060051CD RID: 20941 RVA: 0x001459D5 File Offset: 0x00143BD5
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal? PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal?>(TTongChiphi.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.PhuThu, value);
			}
		}

		// Token: 0x17001BAD RID: 7085
		// (get) Token: 0x060051CE RID: 20942 RVA: 0x001459EC File Offset: 0x00143BEC
		// (set) Token: 0x060051CF RID: 20943 RVA: 0x00145A09 File Offset: 0x00143C09
		[XmlAttribute("Bhct")]
		[Bindable(true)]
		public decimal? Bhct
		{
			get
			{
				return base.GetColumnValue<decimal?>(TTongChiphi.Columns.Bhct);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.Bhct, value);
			}
		}

		// Token: 0x17001BAE RID: 7086
		// (get) Token: 0x060051D0 RID: 20944 RVA: 0x00145A20 File Offset: 0x00143C20
		// (set) Token: 0x060051D1 RID: 20945 RVA: 0x00145A3D File Offset: 0x00143C3D
		[XmlAttribute("Bnct")]
		[Bindable(true)]
		public decimal? Bnct
		{
			get
			{
				return base.GetColumnValue<decimal?>(TTongChiphi.Columns.Bnct);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.Bnct, value);
			}
		}

		// Token: 0x17001BAF RID: 7087
		// (get) Token: 0x060051D2 RID: 20946 RVA: 0x00145A54 File Offset: 0x00143C54
		// (set) Token: 0x060051D3 RID: 20947 RVA: 0x00145A71 File Offset: 0x00143C71
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public int? IdPhieu
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17001BB0 RID: 7088
		// (get) Token: 0x060051D4 RID: 20948 RVA: 0x00145A88 File Offset: 0x00143C88
		// (set) Token: 0x060051D5 RID: 20949 RVA: 0x00145AA5 File Offset: 0x00143CA5
		[XmlAttribute("IdPhieuCt")]
		[Bindable(true)]
		public int? IdPhieuCt
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.IdPhieuCt);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IdPhieuCt, value);
			}
		}

		// Token: 0x17001BB1 RID: 7089
		// (get) Token: 0x060051D6 RID: 20950 RVA: 0x00145ABC File Offset: 0x00143CBC
		// (set) Token: 0x060051D7 RID: 20951 RVA: 0x00145AD9 File Offset: 0x00143CD9
		[Bindable(true)]
		[XmlAttribute("IsPayment")]
		public int? IsPayment
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.IsPayment);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IsPayment, value);
			}
		}

		// Token: 0x17001BB2 RID: 7090
		// (get) Token: 0x060051D8 RID: 20952 RVA: 0x00145AF0 File Offset: 0x00143CF0
		// (set) Token: 0x060051D9 RID: 20953 RVA: 0x00145B0D File Offset: 0x00143D0D
		[XmlAttribute("PaymentStatus")]
		[Bindable(true)]
		public int PaymentStatus
		{
			get
			{
				return base.GetColumnValue<int>(TTongChiphi.Columns.PaymentStatus);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.PaymentStatus, value);
			}
		}

		// Token: 0x17001BB3 RID: 7091
		// (get) Token: 0x060051DA RID: 20954 RVA: 0x00145B24 File Offset: 0x00143D24
		// (set) Token: 0x060051DB RID: 20955 RVA: 0x00145B41 File Offset: 0x00143D41
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TTongChiphi.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17001BB4 RID: 7092
		// (get) Token: 0x060051DC RID: 20956 RVA: 0x00145B54 File Offset: 0x00143D54
		// (set) Token: 0x060051DD RID: 20957 RVA: 0x00145B71 File Offset: 0x00143D71
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TTongChiphi.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.NgayTao, value);
			}
		}

		// Token: 0x17001BB5 RID: 7093
		// (get) Token: 0x060051DE RID: 20958 RVA: 0x00145B88 File Offset: 0x00143D88
		// (set) Token: 0x060051DF RID: 20959 RVA: 0x00145BA5 File Offset: 0x00143DA5
		[XmlAttribute("NgayDky")]
		[Bindable(true)]
		public DateTime? NgayDky
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TTongChiphi.Columns.NgayDky);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.NgayDky, value);
			}
		}

		// Token: 0x17001BB6 RID: 7094
		// (get) Token: 0x060051E0 RID: 20960 RVA: 0x00145BBC File Offset: 0x00143DBC
		// (set) Token: 0x060051E1 RID: 20961 RVA: 0x00145BD9 File Offset: 0x00143DD9
		[Bindable(true)]
		[XmlAttribute("IdKhoa")]
		public int? IdKhoa
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.IdKhoa);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IdKhoa, value);
			}
		}

		// Token: 0x17001BB7 RID: 7095
		// (get) Token: 0x060051E2 RID: 20962 RVA: 0x00145BF0 File Offset: 0x00143DF0
		// (set) Token: 0x060051E3 RID: 20963 RVA: 0x00145C0D File Offset: 0x00143E0D
		[XmlAttribute("XacNhan")]
		[Bindable(true)]
		public int? XacNhan
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.XacNhan);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.XacNhan, value);
			}
		}

		// Token: 0x17001BB8 RID: 7096
		// (get) Token: 0x060051E4 RID: 20964 RVA: 0x00145C24 File Offset: 0x00143E24
		// (set) Token: 0x060051E5 RID: 20965 RVA: 0x00145C41 File Offset: 0x00143E41
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
		public int? NoiTru
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.NoiTru, value);
			}
		}

		// Token: 0x17001BB9 RID: 7097
		// (get) Token: 0x060051E6 RID: 20966 RVA: 0x00145C58 File Offset: 0x00143E58
		// (set) Token: 0x060051E7 RID: 20967 RVA: 0x00145C75 File Offset: 0x00143E75
		[Bindable(true)]
		[XmlAttribute("MaKieuDvu")]
		public string MaKieuDvu
		{
			get
			{
				return base.GetColumnValue<string>(TTongChiphi.Columns.MaKieuDvu);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.MaKieuDvu, value);
			}
		}

		// Token: 0x17001BBA RID: 7098
		// (get) Token: 0x060051E8 RID: 20968 RVA: 0x00145C88 File Offset: 0x00143E88
		// (set) Token: 0x060051E9 RID: 20969 RVA: 0x00145CA5 File Offset: 0x00143EA5
		[XmlAttribute("IdGoiDvu")]
		[Bindable(true)]
		public int? IdGoiDvu
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.IdGoiDvu);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IdGoiDvu, value);
			}
		}

		// Token: 0x17001BBB RID: 7099
		// (get) Token: 0x060051EA RID: 20970 RVA: 0x00145CBC File Offset: 0x00143EBC
		// (set) Token: 0x060051EB RID: 20971 RVA: 0x00145CD9 File Offset: 0x00143ED9
		[Bindable(true)]
		[XmlAttribute("MaKieuTtoan")]
		public string MaKieuTtoan
		{
			get
			{
				return base.GetColumnValue<string>(TTongChiphi.Columns.MaKieuTtoan);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.MaKieuTtoan, value);
			}
		}

		// Token: 0x17001BBC RID: 7100
		// (get) Token: 0x060051EC RID: 20972 RVA: 0x00145CEC File Offset: 0x00143EEC
		// (set) Token: 0x060051ED RID: 20973 RVA: 0x00145D09 File Offset: 0x00143F09
		[Bindable(true)]
		[XmlAttribute("PaymentDate")]
		public DateTime? PaymentDate
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TTongChiphi.Columns.PaymentDate);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.PaymentDate, value);
			}
		}

		// Token: 0x17001BBD RID: 7101
		// (get) Token: 0x060051EE RID: 20974 RVA: 0x00145D20 File Offset: 0x00143F20
		// (set) Token: 0x060051EF RID: 20975 RVA: 0x00145D3D File Offset: 0x00143F3D
		[XmlAttribute("TrongGoi")]
		[Bindable(true)]
		public int? TrongGoi
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.TrongGoi);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.TrongGoi, value);
			}
		}

		// Token: 0x17001BBE RID: 7102
		// (get) Token: 0x060051F0 RID: 20976 RVA: 0x00145D54 File Offset: 0x00143F54
		// (set) Token: 0x060051F1 RID: 20977 RVA: 0x00145D71 File Offset: 0x00143F71
		[Bindable(true)]
		[XmlAttribute("IdLoaiDvu")]
		public int? IdLoaiDvu
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.IdLoaiDvu);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IdLoaiDvu, value);
			}
		}

		// Token: 0x17001BBF RID: 7103
		// (get) Token: 0x060051F2 RID: 20978 RVA: 0x00145D88 File Offset: 0x00143F88
		// (set) Token: 0x060051F3 RID: 20979 RVA: 0x00145DA5 File Offset: 0x00143FA5
		[Bindable(true)]
		[XmlAttribute("SoPhieuRavien")]
		public int? SoPhieuRavien
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.SoPhieuRavien);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.SoPhieuRavien, value);
			}
		}

		// Token: 0x17001BC0 RID: 7104
		// (get) Token: 0x060051F4 RID: 20980 RVA: 0x00145DBC File Offset: 0x00143FBC
		// (set) Token: 0x060051F5 RID: 20981 RVA: 0x00145DD9 File Offset: 0x00143FD9
		[Bindable(true)]
		[XmlAttribute("PaymentId")]
		public int? PaymentId
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.PaymentId);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.PaymentId, value);
			}
		}

		// Token: 0x17001BC1 RID: 7105
		// (get) Token: 0x060051F6 RID: 20982 RVA: 0x00145DF0 File Offset: 0x00143FF0
		// (set) Token: 0x060051F7 RID: 20983 RVA: 0x00145E0D File Offset: 0x0014400D
		[XmlAttribute("DaThien")]
		[Bindable(true)]
		public int? DaThien
		{
			get
			{
				return base.GetColumnValue<int?>(TTongChiphi.Columns.DaThien);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.DaThien, value);
			}
		}

		// Token: 0x17001BC2 RID: 7106
		// (get) Token: 0x060051F8 RID: 20984 RVA: 0x00145E24 File Offset: 0x00144024
		// (set) Token: 0x060051F9 RID: 20985 RVA: 0x00145E41 File Offset: 0x00144041
		[XmlAttribute("TenHienThi")]
		[Bindable(true)]
		public string TenHienThi
		{
			get
			{
				return base.GetColumnValue<string>(TTongChiphi.Columns.TenHienThi);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.TenHienThi, value);
			}
		}

		// Token: 0x17001BC3 RID: 7107
		// (get) Token: 0x060051FA RID: 20986 RVA: 0x00145E54 File Offset: 0x00144054
		// (set) Token: 0x060051FB RID: 20987 RVA: 0x00145E71 File Offset: 0x00144071
		[XmlAttribute("HienThi")]
		[Bindable(true)]
		public byte? HienThi
		{
			get
			{
				return base.GetColumnValue<byte?>(TTongChiphi.Columns.HienThi);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.HienThi, value);
			}
		}

		// Token: 0x17001BC4 RID: 7108
		// (get) Token: 0x060051FC RID: 20988 RVA: 0x00145E88 File Offset: 0x00144088
		// (set) Token: 0x060051FD RID: 20989 RVA: 0x00145EA5 File Offset: 0x001440A5
		[Bindable(true)]
		[XmlAttribute("IdBsyCdinh")]
		public short? IdBsyCdinh
		{
			get
			{
				return base.GetColumnValue<short?>(TTongChiphi.Columns.IdBsyCdinh);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IdBsyCdinh, value);
			}
		}

		// Token: 0x17001BC5 RID: 7109
		// (get) Token: 0x060051FE RID: 20990 RVA: 0x00145EBC File Offset: 0x001440BC
		// (set) Token: 0x060051FF RID: 20991 RVA: 0x00145ED9 File Offset: 0x001440D9
		[Bindable(true)]
		[XmlAttribute("IdKhoaCdinh")]
		public short? IdKhoaCdinh
		{
			get
			{
				return base.GetColumnValue<short?>(TTongChiphi.Columns.IdKhoaCdinh);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.IdKhoaCdinh, value);
			}
		}

		// Token: 0x17001BC6 RID: 7110
		// (get) Token: 0x06005200 RID: 20992 RVA: 0x00145EF0 File Offset: 0x001440F0
		// (set) Token: 0x06005201 RID: 20993 RVA: 0x00145F0D File Offset: 0x0014410D
		[XmlAttribute("TienBnTra")]
		[Bindable(true)]
		public decimal? TienBnTra
		{
			get
			{
				return base.GetColumnValue<decimal?>(TTongChiphi.Columns.TienBnTra);
			}
			set
			{
				base.SetColumnValue(TTongChiphi.Columns.TienBnTra, value);
			}
		}

		// Token: 0x06005202 RID: 20994 RVA: 0x00145F24 File Offset: 0x00144124
		public static void Insert(int? varPatientId, string varPatientCode, int? varPaymentTypeId, int? varIdDvu, string varTenDvu, string varDvt, int? varSoLuong, decimal? varDonGia, decimal? varPhuThu, decimal? varBhct, decimal? varBnct, int? varIdPhieu, int? varIdPhieuCt, int? varIsPayment, int varPaymentStatus, string varNguoiTao, DateTime? varNgayTao, DateTime? varNgayDky, int? varIdKhoa, int? varXacNhan, int? varNoiTru, string varMaKieuDvu, int? varIdGoiDvu, string varMaKieuTtoan, DateTime? varPaymentDate, int? varTrongGoi, int? varIdLoaiDvu, int? varSoPhieuRavien, int? varPaymentId, int? varDaThien, string varTenHienThi, byte? varHienThi, short? varIdBsyCdinh, short? varIdKhoaCdinh, decimal? varTienBnTra)
		{
			TTongChiphi ttongChiphi = new TTongChiphi();
			ttongChiphi.PatientId = varPatientId;
			ttongChiphi.PatientCode = varPatientCode;
			ttongChiphi.PaymentTypeId = varPaymentTypeId;
			ttongChiphi.IdDvu = varIdDvu;
			ttongChiphi.TenDvu = varTenDvu;
			ttongChiphi.Dvt = varDvt;
			ttongChiphi.SoLuong = varSoLuong;
			ttongChiphi.DonGia = varDonGia;
			ttongChiphi.PhuThu = varPhuThu;
			ttongChiphi.Bhct = varBhct;
			ttongChiphi.Bnct = varBnct;
			ttongChiphi.IdPhieu = varIdPhieu;
			ttongChiphi.IdPhieuCt = varIdPhieuCt;
			ttongChiphi.IsPayment = varIsPayment;
			ttongChiphi.PaymentStatus = varPaymentStatus;
			ttongChiphi.NguoiTao = varNguoiTao;
			ttongChiphi.NgayTao = varNgayTao;
			ttongChiphi.NgayDky = varNgayDky;
			ttongChiphi.IdKhoa = varIdKhoa;
			ttongChiphi.XacNhan = varXacNhan;
			ttongChiphi.NoiTru = varNoiTru;
			ttongChiphi.MaKieuDvu = varMaKieuDvu;
			ttongChiphi.IdGoiDvu = varIdGoiDvu;
			ttongChiphi.MaKieuTtoan = varMaKieuTtoan;
			ttongChiphi.PaymentDate = varPaymentDate;
			ttongChiphi.TrongGoi = varTrongGoi;
			ttongChiphi.IdLoaiDvu = varIdLoaiDvu;
			ttongChiphi.SoPhieuRavien = varSoPhieuRavien;
			ttongChiphi.PaymentId = varPaymentId;
			ttongChiphi.DaThien = varDaThien;
			ttongChiphi.TenHienThi = varTenHienThi;
			ttongChiphi.HienThi = varHienThi;
			ttongChiphi.IdBsyCdinh = varIdBsyCdinh;
			ttongChiphi.IdKhoaCdinh = varIdKhoaCdinh;
			ttongChiphi.TienBnTra = varTienBnTra;
			if (HttpContext.Current != null)
			{
				ttongChiphi.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				ttongChiphi.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06005203 RID: 20995 RVA: 0x001460B0 File Offset: 0x001442B0
		public static void Update(int varId, int? varPatientId, string varPatientCode, int? varPaymentTypeId, int? varIdDvu, string varTenDvu, string varDvt, int? varSoLuong, decimal? varDonGia, decimal? varPhuThu, decimal? varBhct, decimal? varBnct, int? varIdPhieu, int? varIdPhieuCt, int? varIsPayment, int varPaymentStatus, string varNguoiTao, DateTime? varNgayTao, DateTime? varNgayDky, int? varIdKhoa, int? varXacNhan, int? varNoiTru, string varMaKieuDvu, int? varIdGoiDvu, string varMaKieuTtoan, DateTime? varPaymentDate, int? varTrongGoi, int? varIdLoaiDvu, int? varSoPhieuRavien, int? varPaymentId, int? varDaThien, string varTenHienThi, byte? varHienThi, short? varIdBsyCdinh, short? varIdKhoaCdinh, decimal? varTienBnTra)
		{
			TTongChiphi ttongChiphi = new TTongChiphi();
			ttongChiphi.Id = varId;
			ttongChiphi.PatientId = varPatientId;
			ttongChiphi.PatientCode = varPatientCode;
			ttongChiphi.PaymentTypeId = varPaymentTypeId;
			ttongChiphi.IdDvu = varIdDvu;
			ttongChiphi.TenDvu = varTenDvu;
			ttongChiphi.Dvt = varDvt;
			ttongChiphi.SoLuong = varSoLuong;
			ttongChiphi.DonGia = varDonGia;
			ttongChiphi.PhuThu = varPhuThu;
			ttongChiphi.Bhct = varBhct;
			ttongChiphi.Bnct = varBnct;
			ttongChiphi.IdPhieu = varIdPhieu;
			ttongChiphi.IdPhieuCt = varIdPhieuCt;
			ttongChiphi.IsPayment = varIsPayment;
			ttongChiphi.PaymentStatus = varPaymentStatus;
			ttongChiphi.NguoiTao = varNguoiTao;
			ttongChiphi.NgayTao = varNgayTao;
			ttongChiphi.NgayDky = varNgayDky;
			ttongChiphi.IdKhoa = varIdKhoa;
			ttongChiphi.XacNhan = varXacNhan;
			ttongChiphi.NoiTru = varNoiTru;
			ttongChiphi.MaKieuDvu = varMaKieuDvu;
			ttongChiphi.IdGoiDvu = varIdGoiDvu;
			ttongChiphi.MaKieuTtoan = varMaKieuTtoan;
			ttongChiphi.PaymentDate = varPaymentDate;
			ttongChiphi.TrongGoi = varTrongGoi;
			ttongChiphi.IdLoaiDvu = varIdLoaiDvu;
			ttongChiphi.SoPhieuRavien = varSoPhieuRavien;
			ttongChiphi.PaymentId = varPaymentId;
			ttongChiphi.DaThien = varDaThien;
			ttongChiphi.TenHienThi = varTenHienThi;
			ttongChiphi.HienThi = varHienThi;
			ttongChiphi.IdBsyCdinh = varIdBsyCdinh;
			ttongChiphi.IdKhoaCdinh = varIdKhoaCdinh;
			ttongChiphi.TienBnTra = varTienBnTra;
			ttongChiphi.IsNew = false;
			if (HttpContext.Current != null)
			{
				ttongChiphi.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				ttongChiphi.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001BC7 RID: 7111
		// (get) Token: 0x06005204 RID: 20996 RVA: 0x0014624C File Offset: 0x0014444C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[0];
			}
		}

		// Token: 0x17001BC8 RID: 7112
		// (get) Token: 0x06005205 RID: 20997 RVA: 0x00146270 File Offset: 0x00144470
		public static TableSchema.TableColumn PatientIdColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[1];
			}
		}

		// Token: 0x17001BC9 RID: 7113
		// (get) Token: 0x06005206 RID: 20998 RVA: 0x00146294 File Offset: 0x00144494
		public static TableSchema.TableColumn PatientCodeColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[2];
			}
		}

		// Token: 0x17001BCA RID: 7114
		// (get) Token: 0x06005207 RID: 20999 RVA: 0x001462B8 File Offset: 0x001444B8
		public static TableSchema.TableColumn PaymentTypeIdColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[3];
			}
		}

		// Token: 0x17001BCB RID: 7115
		// (get) Token: 0x06005208 RID: 21000 RVA: 0x001462DC File Offset: 0x001444DC
		public static TableSchema.TableColumn IdDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[4];
			}
		}

		// Token: 0x17001BCC RID: 7116
		// (get) Token: 0x06005209 RID: 21001 RVA: 0x00146300 File Offset: 0x00144500
		public static TableSchema.TableColumn TenDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[5];
			}
		}

		// Token: 0x17001BCD RID: 7117
		// (get) Token: 0x0600520A RID: 21002 RVA: 0x00146324 File Offset: 0x00144524
		public static TableSchema.TableColumn DvtColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[6];
			}
		}

		// Token: 0x17001BCE RID: 7118
		// (get) Token: 0x0600520B RID: 21003 RVA: 0x00146348 File Offset: 0x00144548
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[7];
			}
		}

		// Token: 0x17001BCF RID: 7119
		// (get) Token: 0x0600520C RID: 21004 RVA: 0x0014636C File Offset: 0x0014456C
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[8];
			}
		}

		// Token: 0x17001BD0 RID: 7120
		// (get) Token: 0x0600520D RID: 21005 RVA: 0x00146390 File Offset: 0x00144590
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[9];
			}
		}

		// Token: 0x17001BD1 RID: 7121
		// (get) Token: 0x0600520E RID: 21006 RVA: 0x001463B4 File Offset: 0x001445B4
		public static TableSchema.TableColumn BhctColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[10];
			}
		}

		// Token: 0x17001BD2 RID: 7122
		// (get) Token: 0x0600520F RID: 21007 RVA: 0x001463D8 File Offset: 0x001445D8
		public static TableSchema.TableColumn BnctColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[11];
			}
		}

		// Token: 0x17001BD3 RID: 7123
		// (get) Token: 0x06005210 RID: 21008 RVA: 0x001463FC File Offset: 0x001445FC
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[12];
			}
		}

		// Token: 0x17001BD4 RID: 7124
		// (get) Token: 0x06005211 RID: 21009 RVA: 0x00146420 File Offset: 0x00144620
		public static TableSchema.TableColumn IdPhieuCtColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[13];
			}
		}

		// Token: 0x17001BD5 RID: 7125
		// (get) Token: 0x06005212 RID: 21010 RVA: 0x00146444 File Offset: 0x00144644
		public static TableSchema.TableColumn IsPaymentColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[14];
			}
		}

		// Token: 0x17001BD6 RID: 7126
		// (get) Token: 0x06005213 RID: 21011 RVA: 0x00146468 File Offset: 0x00144668
		public static TableSchema.TableColumn PaymentStatusColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[15];
			}
		}

		// Token: 0x17001BD7 RID: 7127
		// (get) Token: 0x06005214 RID: 21012 RVA: 0x0014648C File Offset: 0x0014468C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[16];
			}
		}

		// Token: 0x17001BD8 RID: 7128
		// (get) Token: 0x06005215 RID: 21013 RVA: 0x001464B0 File Offset: 0x001446B0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[17];
			}
		}

		// Token: 0x17001BD9 RID: 7129
		// (get) Token: 0x06005216 RID: 21014 RVA: 0x001464D4 File Offset: 0x001446D4
		public static TableSchema.TableColumn NgayDkyColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[18];
			}
		}

		// Token: 0x17001BDA RID: 7130
		// (get) Token: 0x06005217 RID: 21015 RVA: 0x001464F8 File Offset: 0x001446F8
		public static TableSchema.TableColumn IdKhoaColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[19];
			}
		}

		// Token: 0x17001BDB RID: 7131
		// (get) Token: 0x06005218 RID: 21016 RVA: 0x0014651C File Offset: 0x0014471C
		public static TableSchema.TableColumn XacNhanColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[20];
			}
		}

		// Token: 0x17001BDC RID: 7132
		// (get) Token: 0x06005219 RID: 21017 RVA: 0x00146540 File Offset: 0x00144740
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[21];
			}
		}

		// Token: 0x17001BDD RID: 7133
		// (get) Token: 0x0600521A RID: 21018 RVA: 0x00146564 File Offset: 0x00144764
		public static TableSchema.TableColumn MaKieuDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[22];
			}
		}

		// Token: 0x17001BDE RID: 7134
		// (get) Token: 0x0600521B RID: 21019 RVA: 0x00146588 File Offset: 0x00144788
		public static TableSchema.TableColumn IdGoiDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[23];
			}
		}

		// Token: 0x17001BDF RID: 7135
		// (get) Token: 0x0600521C RID: 21020 RVA: 0x001465AC File Offset: 0x001447AC
		public static TableSchema.TableColumn MaKieuTtoanColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[24];
			}
		}

		// Token: 0x17001BE0 RID: 7136
		// (get) Token: 0x0600521D RID: 21021 RVA: 0x001465D0 File Offset: 0x001447D0
		public static TableSchema.TableColumn PaymentDateColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[25];
			}
		}

		// Token: 0x17001BE1 RID: 7137
		// (get) Token: 0x0600521E RID: 21022 RVA: 0x001465F4 File Offset: 0x001447F4
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[26];
			}
		}

		// Token: 0x17001BE2 RID: 7138
		// (get) Token: 0x0600521F RID: 21023 RVA: 0x00146618 File Offset: 0x00144818
		public static TableSchema.TableColumn IdLoaiDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[27];
			}
		}

		// Token: 0x17001BE3 RID: 7139
		// (get) Token: 0x06005220 RID: 21024 RVA: 0x0014663C File Offset: 0x0014483C
		public static TableSchema.TableColumn SoPhieuRavienColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[28];
			}
		}

		// Token: 0x17001BE4 RID: 7140
		// (get) Token: 0x06005221 RID: 21025 RVA: 0x00146660 File Offset: 0x00144860
		public static TableSchema.TableColumn PaymentIdColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[29];
			}
		}

		// Token: 0x17001BE5 RID: 7141
		// (get) Token: 0x06005222 RID: 21026 RVA: 0x00146684 File Offset: 0x00144884
		public static TableSchema.TableColumn DaThienColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[30];
			}
		}

		// Token: 0x17001BE6 RID: 7142
		// (get) Token: 0x06005223 RID: 21027 RVA: 0x001466A8 File Offset: 0x001448A8
		public static TableSchema.TableColumn TenHienThiColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[31];
			}
		}

		// Token: 0x17001BE7 RID: 7143
		// (get) Token: 0x06005224 RID: 21028 RVA: 0x001466CC File Offset: 0x001448CC
		public static TableSchema.TableColumn HienThiColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[32];
			}
		}

		// Token: 0x17001BE8 RID: 7144
		// (get) Token: 0x06005225 RID: 21029 RVA: 0x001466F0 File Offset: 0x001448F0
		public static TableSchema.TableColumn IdBsyCdinhColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[33];
			}
		}

		// Token: 0x17001BE9 RID: 7145
		// (get) Token: 0x06005226 RID: 21030 RVA: 0x00146714 File Offset: 0x00144914
		public static TableSchema.TableColumn IdKhoaCdinhColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[34];
			}
		}

		// Token: 0x17001BEA RID: 7146
		// (get) Token: 0x06005227 RID: 21031 RVA: 0x00146738 File Offset: 0x00144938
		public static TableSchema.TableColumn TienBnTraColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[35];
			}
		}

		// Token: 0x06005228 RID: 21032 RVA: 0x0014675C File Offset: 0x0014495C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06005229 RID: 21033 RVA: 0x00146774 File Offset: 0x00144974
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600522A RID: 21034 RVA: 0x0014678C File Offset: 0x0014498C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600522B RID: 21035 RVA: 0x00146794 File Offset: 0x00144994
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600522C RID: 21036 RVA: 0x0014679D File Offset: 0x0014499D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600522D RID: 21037 RVA: 0x001467A6 File Offset: 0x001449A6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600522E RID: 21038 RVA: 0x001467B0 File Offset: 0x001449B0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600522F RID: 21039 RVA: 0x001467C8 File Offset: 0x001449C8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06005230 RID: 21040 RVA: 0x001467E0 File Offset: 0x001449E0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06005231 RID: 21041 RVA: 0x001467F8 File Offset: 0x001449F8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06005232 RID: 21042 RVA: 0x00146810 File Offset: 0x00144A10
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06005233 RID: 21043 RVA: 0x00146828 File Offset: 0x00144A28
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06005234 RID: 21044 RVA: 0x0014683F File Offset: 0x00144A3F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06005235 RID: 21045 RVA: 0x00146847 File Offset: 0x00144A47
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06005236 RID: 21046 RVA: 0x0014684F File Offset: 0x00144A4F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06005237 RID: 21047 RVA: 0x00146858 File Offset: 0x00144A58
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06005238 RID: 21048 RVA: 0x00146870 File Offset: 0x00144A70
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06005239 RID: 21049 RVA: 0x00146888 File Offset: 0x00144A88
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600523A RID: 21050 RVA: 0x001468A0 File Offset: 0x00144AA0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600523B RID: 21051 RVA: 0x001468B7 File Offset: 0x00144AB7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600523C RID: 21052 RVA: 0x001468C4 File Offset: 0x00144AC4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600523D RID: 21053 RVA: 0x001468DC File Offset: 0x00144ADC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600523E RID: 21054 RVA: 0x001468F4 File Offset: 0x00144AF4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600523F RID: 21055 RVA: 0x0014690C File Offset: 0x00144B0C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06005240 RID: 21056 RVA: 0x00146924 File Offset: 0x00144B24
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06005241 RID: 21057 RVA: 0x0014693C File Offset: 0x00144B3C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06005242 RID: 21058 RVA: 0x00146948 File Offset: 0x00144B48
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06005243 RID: 21059 RVA: 0x0014695F File Offset: 0x00144B5F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06005244 RID: 21060 RVA: 0x00146968 File Offset: 0x00144B68
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06005245 RID: 21061 RVA: 0x00146974 File Offset: 0x00144B74
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06005246 RID: 21062 RVA: 0x0014698B File Offset: 0x00144B8B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06005247 RID: 21063 RVA: 0x00146993 File Offset: 0x00144B93
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06005248 RID: 21064 RVA: 0x0014699B File Offset: 0x00144B9B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06005249 RID: 21065 RVA: 0x001469A4 File Offset: 0x00144BA4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600524A RID: 21066 RVA: 0x001469BB File Offset: 0x00144BBB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600524B RID: 21067 RVA: 0x001469C4 File Offset: 0x00144BC4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600524C RID: 21068 RVA: 0x001469DB File Offset: 0x00144BDB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600524D RID: 21069 RVA: 0x001469E4 File Offset: 0x00144BE4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600524E RID: 21070 RVA: 0x001469FC File Offset: 0x00144BFC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600524F RID: 21071 RVA: 0x00146A14 File Offset: 0x00144C14
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000299 RID: 665
		public struct Columns
		{
			// Token: 0x04000EF1 RID: 3825
			public static string Id = "Id";

			// Token: 0x04000EF2 RID: 3826
			public static string PatientId = "Patient_ID";

			// Token: 0x04000EF3 RID: 3827
			public static string PatientCode = "Patient_Code";

			// Token: 0x04000EF4 RID: 3828
			public static string PaymentTypeId = "PaymentType_ID";

			// Token: 0x04000EF5 RID: 3829
			public static string IdDvu = "ID_DVU";

			// Token: 0x04000EF6 RID: 3830
			public static string TenDvu = "TEN_DVU";

			// Token: 0x04000EF7 RID: 3831
			public static string Dvt = "DVT";

			// Token: 0x04000EF8 RID: 3832
			public static string SoLuong = "SO_LUONG";

			// Token: 0x04000EF9 RID: 3833
			public static string DonGia = "DON_GIA";

			// Token: 0x04000EFA RID: 3834
			public static string PhuThu = "PHU_THU";

			// Token: 0x04000EFB RID: 3835
			public static string Bhct = "BHCT";

			// Token: 0x04000EFC RID: 3836
			public static string Bnct = "BNCT";

			// Token: 0x04000EFD RID: 3837
			public static string IdPhieu = "ID_PHIEU";

			// Token: 0x04000EFE RID: 3838
			public static string IdPhieuCt = "ID_PHIEU_CT";

			// Token: 0x04000EFF RID: 3839
			public static string IsPayment = "IsPayment";

			// Token: 0x04000F00 RID: 3840
			public static string PaymentStatus = "Payment_Status";

			// Token: 0x04000F01 RID: 3841
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x04000F02 RID: 3842
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x04000F03 RID: 3843
			public static string NgayDky = "NGAY_DKY";

			// Token: 0x04000F04 RID: 3844
			public static string IdKhoa = "ID_KHOA";

			// Token: 0x04000F05 RID: 3845
			public static string XacNhan = "XAC_NHAN";

			// Token: 0x04000F06 RID: 3846
			public static string NoiTru = "NOI_TRU";

			// Token: 0x04000F07 RID: 3847
			public static string MaKieuDvu = "MA_KIEU_DVU";

			// Token: 0x04000F08 RID: 3848
			public static string IdGoiDvu = "ID_GOI_DVU";

			// Token: 0x04000F09 RID: 3849
			public static string MaKieuTtoan = "MA_KIEU_TTOAN";

			// Token: 0x04000F0A RID: 3850
			public static string PaymentDate = "Payment_Date";

			// Token: 0x04000F0B RID: 3851
			public static string TrongGoi = "TRONG_GOI";

			// Token: 0x04000F0C RID: 3852
			public static string IdLoaiDvu = "ID_LOAI_DVU";

			// Token: 0x04000F0D RID: 3853
			public static string SoPhieuRavien = "SO_PHIEU_RAVIEN";

			// Token: 0x04000F0E RID: 3854
			public static string PaymentId = "Payment_ID";

			// Token: 0x04000F0F RID: 3855
			public static string DaThien = "DA_THIEN";

			// Token: 0x04000F10 RID: 3856
			public static string TenHienThi = "TEN_HIEN_THI";

			// Token: 0x04000F11 RID: 3857
			public static string HienThi = "HIEN_THI";

			// Token: 0x04000F12 RID: 3858
			public static string IdBsyCdinh = "ID_BSY_CDINH";

			// Token: 0x04000F13 RID: 3859
			public static string IdKhoaCdinh = "ID_KHOA_CDINH";

			// Token: 0x04000F14 RID: 3860
			public static string TienBnTra = "TIEN_BN_TRA";
		}
	}
}
