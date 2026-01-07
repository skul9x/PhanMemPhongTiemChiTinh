using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000200 RID: 512
	[Serializable]
	public class TTongChiphi : ActiveRecord<TTongChiphi>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003C51 RID: 15441 RVA: 0x000E92C0 File Offset: 0x000E74C0
		public TTongChiphi()
		{
			TTongChiphi.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x000E92DF File Offset: 0x000E74DF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x000E92EC File Offset: 0x000E74EC
		public TTongChiphi(bool useDatabaseDefaults)
		{
			TTongChiphi.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x000E931E File Offset: 0x000E751E
		public TTongChiphi(object keyID)
		{
			TTongChiphi.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x000E933E File Offset: 0x000E753E
		public TTongChiphi(string columnName, object columnValue)
		{
			TTongChiphi.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x000E935F File Offset: 0x000E755F
		protected static void SetSQLProps()
		{
			TTongChiphi.GetTableSchema();
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x000E9368 File Offset: 0x000E7568
		public static Query CreateQuery()
		{
			return new Query(TTongChiphi.Schema);
		}

		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x06003C58 RID: 15448 RVA: 0x000E9384 File Offset: 0x000E7584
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

		// Token: 0x06003C59 RID: 15449 RVA: 0x000E93B0 File Offset: 0x000E75B0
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

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x06003C5A RID: 15450 RVA: 0x000EA594 File Offset: 0x000E8794
		// (set) Token: 0x06003C5B RID: 15451 RVA: 0x000EA5B1 File Offset: 0x000E87B1
		[Bindable(true)]
		[XmlAttribute("Id")]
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

		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x06003C5C RID: 15452 RVA: 0x000EA5C8 File Offset: 0x000E87C8
		// (set) Token: 0x06003C5D RID: 15453 RVA: 0x000EA5E5 File Offset: 0x000E87E5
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

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x06003C5E RID: 15454 RVA: 0x000EA5FC File Offset: 0x000E87FC
		// (set) Token: 0x06003C5F RID: 15455 RVA: 0x000EA619 File Offset: 0x000E8819
		[Bindable(true)]
		[XmlAttribute("PatientCode")]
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

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x06003C60 RID: 15456 RVA: 0x000EA62C File Offset: 0x000E882C
		// (set) Token: 0x06003C61 RID: 15457 RVA: 0x000EA649 File Offset: 0x000E8849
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

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x06003C62 RID: 15458 RVA: 0x000EA660 File Offset: 0x000E8860
		// (set) Token: 0x06003C63 RID: 15459 RVA: 0x000EA67D File Offset: 0x000E887D
		[XmlAttribute("IdDvu")]
		[Bindable(true)]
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

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x06003C64 RID: 15460 RVA: 0x000EA694 File Offset: 0x000E8894
		// (set) Token: 0x06003C65 RID: 15461 RVA: 0x000EA6B1 File Offset: 0x000E88B1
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

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x06003C66 RID: 15462 RVA: 0x000EA6C4 File Offset: 0x000E88C4
		// (set) Token: 0x06003C67 RID: 15463 RVA: 0x000EA6E1 File Offset: 0x000E88E1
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

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x06003C68 RID: 15464 RVA: 0x000EA6F4 File Offset: 0x000E88F4
		// (set) Token: 0x06003C69 RID: 15465 RVA: 0x000EA711 File Offset: 0x000E8911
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

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x06003C6A RID: 15466 RVA: 0x000EA728 File Offset: 0x000E8928
		// (set) Token: 0x06003C6B RID: 15467 RVA: 0x000EA745 File Offset: 0x000E8945
		[XmlAttribute("DonGia")]
		[Bindable(true)]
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

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x06003C6C RID: 15468 RVA: 0x000EA75C File Offset: 0x000E895C
		// (set) Token: 0x06003C6D RID: 15469 RVA: 0x000EA779 File Offset: 0x000E8979
		[XmlAttribute("PhuThu")]
		[Bindable(true)]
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

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06003C6E RID: 15470 RVA: 0x000EA790 File Offset: 0x000E8990
		// (set) Token: 0x06003C6F RID: 15471 RVA: 0x000EA7AD File Offset: 0x000E89AD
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

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x06003C70 RID: 15472 RVA: 0x000EA7C4 File Offset: 0x000E89C4
		// (set) Token: 0x06003C71 RID: 15473 RVA: 0x000EA7E1 File Offset: 0x000E89E1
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

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x06003C72 RID: 15474 RVA: 0x000EA7F8 File Offset: 0x000E89F8
		// (set) Token: 0x06003C73 RID: 15475 RVA: 0x000EA815 File Offset: 0x000E8A15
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

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06003C74 RID: 15476 RVA: 0x000EA82C File Offset: 0x000E8A2C
		// (set) Token: 0x06003C75 RID: 15477 RVA: 0x000EA849 File Offset: 0x000E8A49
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

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x06003C76 RID: 15478 RVA: 0x000EA860 File Offset: 0x000E8A60
		// (set) Token: 0x06003C77 RID: 15479 RVA: 0x000EA87D File Offset: 0x000E8A7D
		[XmlAttribute("IsPayment")]
		[Bindable(true)]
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

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x06003C78 RID: 15480 RVA: 0x000EA894 File Offset: 0x000E8A94
		// (set) Token: 0x06003C79 RID: 15481 RVA: 0x000EA8B1 File Offset: 0x000E8AB1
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

		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x06003C7A RID: 15482 RVA: 0x000EA8C8 File Offset: 0x000E8AC8
		// (set) Token: 0x06003C7B RID: 15483 RVA: 0x000EA8E5 File Offset: 0x000E8AE5
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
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

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x06003C7C RID: 15484 RVA: 0x000EA8F8 File Offset: 0x000E8AF8
		// (set) Token: 0x06003C7D RID: 15485 RVA: 0x000EA915 File Offset: 0x000E8B15
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x06003C7E RID: 15486 RVA: 0x000EA92C File Offset: 0x000E8B2C
		// (set) Token: 0x06003C7F RID: 15487 RVA: 0x000EA949 File Offset: 0x000E8B49
		[Bindable(true)]
		[XmlAttribute("NgayDky")]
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

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x06003C80 RID: 15488 RVA: 0x000EA960 File Offset: 0x000E8B60
		// (set) Token: 0x06003C81 RID: 15489 RVA: 0x000EA97D File Offset: 0x000E8B7D
		[XmlAttribute("IdKhoa")]
		[Bindable(true)]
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

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x06003C82 RID: 15490 RVA: 0x000EA994 File Offset: 0x000E8B94
		// (set) Token: 0x06003C83 RID: 15491 RVA: 0x000EA9B1 File Offset: 0x000E8BB1
		[Bindable(true)]
		[XmlAttribute("XacNhan")]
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

		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x06003C84 RID: 15492 RVA: 0x000EA9C8 File Offset: 0x000E8BC8
		// (set) Token: 0x06003C85 RID: 15493 RVA: 0x000EA9E5 File Offset: 0x000E8BE5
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

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x06003C86 RID: 15494 RVA: 0x000EA9FC File Offset: 0x000E8BFC
		// (set) Token: 0x06003C87 RID: 15495 RVA: 0x000EAA19 File Offset: 0x000E8C19
		[XmlAttribute("MaKieuDvu")]
		[Bindable(true)]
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

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06003C88 RID: 15496 RVA: 0x000EAA2C File Offset: 0x000E8C2C
		// (set) Token: 0x06003C89 RID: 15497 RVA: 0x000EAA49 File Offset: 0x000E8C49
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

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06003C8A RID: 15498 RVA: 0x000EAA60 File Offset: 0x000E8C60
		// (set) Token: 0x06003C8B RID: 15499 RVA: 0x000EAA7D File Offset: 0x000E8C7D
		[XmlAttribute("MaKieuTtoan")]
		[Bindable(true)]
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

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x06003C8C RID: 15500 RVA: 0x000EAA90 File Offset: 0x000E8C90
		// (set) Token: 0x06003C8D RID: 15501 RVA: 0x000EAAAD File Offset: 0x000E8CAD
		[XmlAttribute("PaymentDate")]
		[Bindable(true)]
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

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x06003C8E RID: 15502 RVA: 0x000EAAC4 File Offset: 0x000E8CC4
		// (set) Token: 0x06003C8F RID: 15503 RVA: 0x000EAAE1 File Offset: 0x000E8CE1
		[Bindable(true)]
		[XmlAttribute("TrongGoi")]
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

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x06003C90 RID: 15504 RVA: 0x000EAAF8 File Offset: 0x000E8CF8
		// (set) Token: 0x06003C91 RID: 15505 RVA: 0x000EAB15 File Offset: 0x000E8D15
		[XmlAttribute("IdLoaiDvu")]
		[Bindable(true)]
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

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x06003C92 RID: 15506 RVA: 0x000EAB2C File Offset: 0x000E8D2C
		// (set) Token: 0x06003C93 RID: 15507 RVA: 0x000EAB49 File Offset: 0x000E8D49
		[XmlAttribute("SoPhieuRavien")]
		[Bindable(true)]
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

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x06003C94 RID: 15508 RVA: 0x000EAB60 File Offset: 0x000E8D60
		// (set) Token: 0x06003C95 RID: 15509 RVA: 0x000EAB7D File Offset: 0x000E8D7D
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

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x06003C96 RID: 15510 RVA: 0x000EAB94 File Offset: 0x000E8D94
		// (set) Token: 0x06003C97 RID: 15511 RVA: 0x000EABB1 File Offset: 0x000E8DB1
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

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x06003C98 RID: 15512 RVA: 0x000EABC8 File Offset: 0x000E8DC8
		// (set) Token: 0x06003C99 RID: 15513 RVA: 0x000EABE5 File Offset: 0x000E8DE5
		[Bindable(true)]
		[XmlAttribute("TenHienThi")]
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

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x06003C9A RID: 15514 RVA: 0x000EABF8 File Offset: 0x000E8DF8
		// (set) Token: 0x06003C9B RID: 15515 RVA: 0x000EAC15 File Offset: 0x000E8E15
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

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x06003C9C RID: 15516 RVA: 0x000EAC2C File Offset: 0x000E8E2C
		// (set) Token: 0x06003C9D RID: 15517 RVA: 0x000EAC49 File Offset: 0x000E8E49
		[XmlAttribute("IdBsyCdinh")]
		[Bindable(true)]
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

		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x06003C9E RID: 15518 RVA: 0x000EAC60 File Offset: 0x000E8E60
		// (set) Token: 0x06003C9F RID: 15519 RVA: 0x000EAC7D File Offset: 0x000E8E7D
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

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x06003CA0 RID: 15520 RVA: 0x000EAC94 File Offset: 0x000E8E94
		// (set) Token: 0x06003CA1 RID: 15521 RVA: 0x000EACB1 File Offset: 0x000E8EB1
		[Bindable(true)]
		[XmlAttribute("TienBnTra")]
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

		// Token: 0x06003CA2 RID: 15522 RVA: 0x000EACC8 File Offset: 0x000E8EC8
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

		// Token: 0x06003CA3 RID: 15523 RVA: 0x000EAE54 File Offset: 0x000E9054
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

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x06003CA4 RID: 15524 RVA: 0x000EAFF0 File Offset: 0x000E91F0
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[0];
			}
		}

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x06003CA5 RID: 15525 RVA: 0x000EB014 File Offset: 0x000E9214
		public static TableSchema.TableColumn PatientIdColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[1];
			}
		}

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x06003CA6 RID: 15526 RVA: 0x000EB038 File Offset: 0x000E9238
		public static TableSchema.TableColumn PatientCodeColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[2];
			}
		}

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x000EB05C File Offset: 0x000E925C
		public static TableSchema.TableColumn PaymentTypeIdColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[3];
			}
		}

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x06003CA8 RID: 15528 RVA: 0x000EB080 File Offset: 0x000E9280
		public static TableSchema.TableColumn IdDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[4];
			}
		}

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x06003CA9 RID: 15529 RVA: 0x000EB0A4 File Offset: 0x000E92A4
		public static TableSchema.TableColumn TenDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[5];
			}
		}

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x06003CAA RID: 15530 RVA: 0x000EB0C8 File Offset: 0x000E92C8
		public static TableSchema.TableColumn DvtColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[6];
			}
		}

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x06003CAB RID: 15531 RVA: 0x000EB0EC File Offset: 0x000E92EC
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[7];
			}
		}

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x06003CAC RID: 15532 RVA: 0x000EB110 File Offset: 0x000E9310
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[8];
			}
		}

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x06003CAD RID: 15533 RVA: 0x000EB134 File Offset: 0x000E9334
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[9];
			}
		}

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x06003CAE RID: 15534 RVA: 0x000EB158 File Offset: 0x000E9358
		public static TableSchema.TableColumn BhctColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[10];
			}
		}

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x06003CAF RID: 15535 RVA: 0x000EB17C File Offset: 0x000E937C
		public static TableSchema.TableColumn BnctColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[11];
			}
		}

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x06003CB0 RID: 15536 RVA: 0x000EB1A0 File Offset: 0x000E93A0
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[12];
			}
		}

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x06003CB1 RID: 15537 RVA: 0x000EB1C4 File Offset: 0x000E93C4
		public static TableSchema.TableColumn IdPhieuCtColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[13];
			}
		}

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x06003CB2 RID: 15538 RVA: 0x000EB1E8 File Offset: 0x000E93E8
		public static TableSchema.TableColumn IsPaymentColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[14];
			}
		}

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x06003CB3 RID: 15539 RVA: 0x000EB20C File Offset: 0x000E940C
		public static TableSchema.TableColumn PaymentStatusColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[15];
			}
		}

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x06003CB4 RID: 15540 RVA: 0x000EB230 File Offset: 0x000E9430
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[16];
			}
		}

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x06003CB5 RID: 15541 RVA: 0x000EB254 File Offset: 0x000E9454
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[17];
			}
		}

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x06003CB6 RID: 15542 RVA: 0x000EB278 File Offset: 0x000E9478
		public static TableSchema.TableColumn NgayDkyColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[18];
			}
		}

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x000EB29C File Offset: 0x000E949C
		public static TableSchema.TableColumn IdKhoaColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[19];
			}
		}

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x06003CB8 RID: 15544 RVA: 0x000EB2C0 File Offset: 0x000E94C0
		public static TableSchema.TableColumn XacNhanColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[20];
			}
		}

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x06003CB9 RID: 15545 RVA: 0x000EB2E4 File Offset: 0x000E94E4
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[21];
			}
		}

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x06003CBA RID: 15546 RVA: 0x000EB308 File Offset: 0x000E9508
		public static TableSchema.TableColumn MaKieuDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[22];
			}
		}

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x06003CBB RID: 15547 RVA: 0x000EB32C File Offset: 0x000E952C
		public static TableSchema.TableColumn IdGoiDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[23];
			}
		}

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x06003CBC RID: 15548 RVA: 0x000EB350 File Offset: 0x000E9550
		public static TableSchema.TableColumn MaKieuTtoanColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[24];
			}
		}

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x06003CBD RID: 15549 RVA: 0x000EB374 File Offset: 0x000E9574
		public static TableSchema.TableColumn PaymentDateColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[25];
			}
		}

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x06003CBE RID: 15550 RVA: 0x000EB398 File Offset: 0x000E9598
		public static TableSchema.TableColumn TrongGoiColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[26];
			}
		}

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x06003CBF RID: 15551 RVA: 0x000EB3BC File Offset: 0x000E95BC
		public static TableSchema.TableColumn IdLoaiDvuColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[27];
			}
		}

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x000EB3E0 File Offset: 0x000E95E0
		public static TableSchema.TableColumn SoPhieuRavienColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[28];
			}
		}

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x06003CC1 RID: 15553 RVA: 0x000EB404 File Offset: 0x000E9604
		public static TableSchema.TableColumn PaymentIdColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[29];
			}
		}

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x000EB428 File Offset: 0x000E9628
		public static TableSchema.TableColumn DaThienColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[30];
			}
		}

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x06003CC3 RID: 15555 RVA: 0x000EB44C File Offset: 0x000E964C
		public static TableSchema.TableColumn TenHienThiColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[31];
			}
		}

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x000EB470 File Offset: 0x000E9670
		public static TableSchema.TableColumn HienThiColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[32];
			}
		}

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x000EB494 File Offset: 0x000E9694
		public static TableSchema.TableColumn IdBsyCdinhColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[33];
			}
		}

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x000EB4B8 File Offset: 0x000E96B8
		public static TableSchema.TableColumn IdKhoaCdinhColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[34];
			}
		}

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x06003CC7 RID: 15559 RVA: 0x000EB4DC File Offset: 0x000E96DC
		public static TableSchema.TableColumn TienBnTraColumn
		{
			get
			{
				return TTongChiphi.Schema.Columns[35];
			}
		}

		// Token: 0x06003CC8 RID: 15560 RVA: 0x000EB500 File Offset: 0x000E9700
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x000EB518 File Offset: 0x000E9718
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x000EB530 File Offset: 0x000E9730
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x000EB538 File Offset: 0x000E9738
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x000EB541 File Offset: 0x000E9741
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x000EB54A File Offset: 0x000E974A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x000EB554 File Offset: 0x000E9754
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003CCF RID: 15567 RVA: 0x000EB56C File Offset: 0x000E976C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x000EB584 File Offset: 0x000E9784
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x000EB59C File Offset: 0x000E979C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x000EB5B4 File Offset: 0x000E97B4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x000EB5CC File Offset: 0x000E97CC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x000EB5E3 File Offset: 0x000E97E3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x000EB5EB File Offset: 0x000E97EB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x000EB5F3 File Offset: 0x000E97F3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003CD7 RID: 15575 RVA: 0x000EB5FC File Offset: 0x000E97FC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x000EB614 File Offset: 0x000E9814
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x000EB62C File Offset: 0x000E982C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x000EB644 File Offset: 0x000E9844
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x000EB65B File Offset: 0x000E985B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x000EB668 File Offset: 0x000E9868
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x000EB680 File Offset: 0x000E9880
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x000EB698 File Offset: 0x000E9898
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x000EB6B0 File Offset: 0x000E98B0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x000EB6C8 File Offset: 0x000E98C8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x000EB6E0 File Offset: 0x000E98E0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x000EB6EC File Offset: 0x000E98EC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x000EB703 File Offset: 0x000E9903
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x000EB70C File Offset: 0x000E990C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x000EB718 File Offset: 0x000E9918
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x000EB72F File Offset: 0x000E992F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x000EB737 File Offset: 0x000E9937
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x000EB73F File Offset: 0x000E993F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x000EB748 File Offset: 0x000E9948
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x000EB75F File Offset: 0x000E995F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x000EB768 File Offset: 0x000E9968
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x000EB77F File Offset: 0x000E997F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x000EB788 File Offset: 0x000E9988
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x000EB7A0 File Offset: 0x000E99A0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x000EB7B8 File Offset: 0x000E99B8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000201 RID: 513
		public struct Columns
		{
			// Token: 0x04000AAD RID: 2733
			public static string Id = "Id";

			// Token: 0x04000AAE RID: 2734
			public static string PatientId = "Patient_ID";

			// Token: 0x04000AAF RID: 2735
			public static string PatientCode = "Patient_Code";

			// Token: 0x04000AB0 RID: 2736
			public static string PaymentTypeId = "PaymentType_ID";

			// Token: 0x04000AB1 RID: 2737
			public static string IdDvu = "ID_DVU";

			// Token: 0x04000AB2 RID: 2738
			public static string TenDvu = "TEN_DVU";

			// Token: 0x04000AB3 RID: 2739
			public static string Dvt = "DVT";

			// Token: 0x04000AB4 RID: 2740
			public static string SoLuong = "SO_LUONG";

			// Token: 0x04000AB5 RID: 2741
			public static string DonGia = "DON_GIA";

			// Token: 0x04000AB6 RID: 2742
			public static string PhuThu = "PHU_THU";

			// Token: 0x04000AB7 RID: 2743
			public static string Bhct = "BHCT";

			// Token: 0x04000AB8 RID: 2744
			public static string Bnct = "BNCT";

			// Token: 0x04000AB9 RID: 2745
			public static string IdPhieu = "ID_PHIEU";

			// Token: 0x04000ABA RID: 2746
			public static string IdPhieuCt = "ID_PHIEU_CT";

			// Token: 0x04000ABB RID: 2747
			public static string IsPayment = "IsPayment";

			// Token: 0x04000ABC RID: 2748
			public static string PaymentStatus = "Payment_Status";

			// Token: 0x04000ABD RID: 2749
			public static string NguoiTao = "NGUOI_TAO";

			// Token: 0x04000ABE RID: 2750
			public static string NgayTao = "NGAY_TAO";

			// Token: 0x04000ABF RID: 2751
			public static string NgayDky = "NGAY_DKY";

			// Token: 0x04000AC0 RID: 2752
			public static string IdKhoa = "ID_KHOA";

			// Token: 0x04000AC1 RID: 2753
			public static string XacNhan = "XAC_NHAN";

			// Token: 0x04000AC2 RID: 2754
			public static string NoiTru = "NOI_TRU";

			// Token: 0x04000AC3 RID: 2755
			public static string MaKieuDvu = "MA_KIEU_DVU";

			// Token: 0x04000AC4 RID: 2756
			public static string IdGoiDvu = "ID_GOI_DVU";

			// Token: 0x04000AC5 RID: 2757
			public static string MaKieuTtoan = "MA_KIEU_TTOAN";

			// Token: 0x04000AC6 RID: 2758
			public static string PaymentDate = "Payment_Date";

			// Token: 0x04000AC7 RID: 2759
			public static string TrongGoi = "TRONG_GOI";

			// Token: 0x04000AC8 RID: 2760
			public static string IdLoaiDvu = "ID_LOAI_DVU";

			// Token: 0x04000AC9 RID: 2761
			public static string SoPhieuRavien = "SO_PHIEU_RAVIEN";

			// Token: 0x04000ACA RID: 2762
			public static string PaymentId = "Payment_ID";

			// Token: 0x04000ACB RID: 2763
			public static string DaThien = "DA_THIEN";

			// Token: 0x04000ACC RID: 2764
			public static string TenHienThi = "TEN_HIEN_THI";

			// Token: 0x04000ACD RID: 2765
			public static string HienThi = "HIEN_THI";

			// Token: 0x04000ACE RID: 2766
			public static string IdBsyCdinh = "ID_BSY_CDINH";

			// Token: 0x04000ACF RID: 2767
			public static string IdKhoaCdinh = "ID_KHOA_CDINH";

			// Token: 0x04000AD0 RID: 2768
			public static string TienBnTra = "TIEN_BN_TRA";
		}
	}
}
