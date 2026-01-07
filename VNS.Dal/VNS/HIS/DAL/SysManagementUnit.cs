using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000170 RID: 368
	[Serializable]
	public class SysManagementUnit : ActiveRecord<SysManagementUnit>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002CFE RID: 11518 RVA: 0x000B5E68 File Offset: 0x000B4068
		public SysManagementUnit()
		{
			SysManagementUnit.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000B5E87 File Offset: 0x000B4087
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x000B5E94 File Offset: 0x000B4094
		public SysManagementUnit(bool useDatabaseDefaults)
		{
			SysManagementUnit.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000B5EC6 File Offset: 0x000B40C6
		public SysManagementUnit(object keyID)
		{
			SysManagementUnit.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000B5EE6 File Offset: 0x000B40E6
		public SysManagementUnit(string columnName, object columnValue)
		{
			SysManagementUnit.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000B5F07 File Offset: 0x000B4107
		protected static void SetSQLProps()
		{
			SysManagementUnit.GetTableSchema();
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000B5F10 File Offset: 0x000B4110
		public static Query CreateQuery()
		{
			return new Query(SysManagementUnit.Schema);
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06002D05 RID: 11525 RVA: 0x000B5F2C File Offset: 0x000B412C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysManagementUnit>.BaseSchema == null)
				{
					SysManagementUnit.SetSQLProps();
				}
				return RecordBase<SysManagementUnit>.BaseSchema;
			}
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x000B5F58 File Offset: 0x000B4158
		private static void GetTableSchema()
		{
			if (!RecordBase<SysManagementUnit>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_ManagementUnit", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "PK_sBranchID";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 10;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "sName";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 100;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "sParentBranchName";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "FP_sUpBranchID";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 10;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "intLevel";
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
				tableColumn6.ColumnName = "sAddress";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 100;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "sPhone";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 20;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "sBussinessPhone";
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
				tableColumn9.ColumnName = "sHotPhone";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 20;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "sDutyPhone";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 20;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "sFAX";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 13;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "sEMAIL";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "sTaxCode";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 17;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "sAccountID";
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
				tableColumn15.ColumnName = "sRepresentative";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 50;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "sPosition";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "sProxyNumber";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 20;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "tDateMandate";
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
				tableColumn19.ColumnName = "sMandateUnitName";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 50;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "sMandateUnitAddress";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 50;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "tInvalidDate";
				tableColumn21.DataType = DbType.DateTime;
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
				tableColumn22.ColumnName = "tInputDate";
				tableColumn22.DataType = DbType.DateTime;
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
				tableColumn23.ColumnName = "sTyper";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 20;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "sBankCode";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 7;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "sLandSurveyUnitCode";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 7;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "website";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 100;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "('')";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "logo";
				tableColumn27.DataType = DbType.Binary;
				tableColumn27.MaxLength = int.MaxValue;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				RecordBase<SysManagementUnit>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_ManagementUnit", table);
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06002D07 RID: 11527 RVA: 0x000B6CE8 File Offset: 0x000B4EE8
		// (set) Token: 0x06002D08 RID: 11528 RVA: 0x000B6D05 File Offset: 0x000B4F05
		[XmlAttribute("PkSBranchID")]
		[Bindable(true)]
		public string PkSBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.PkSBranchID);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.PkSBranchID, value);
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x000B6D18 File Offset: 0x000B4F18
		// (set) Token: 0x06002D0A RID: 11530 RVA: 0x000B6D35 File Offset: 0x000B4F35
		[Bindable(true)]
		[XmlAttribute("SName")]
		public string SName
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SName);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SName, value);
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06002D0B RID: 11531 RVA: 0x000B6D48 File Offset: 0x000B4F48
		// (set) Token: 0x06002D0C RID: 11532 RVA: 0x000B6D65 File Offset: 0x000B4F65
		[Bindable(true)]
		[XmlAttribute("SParentBranchName")]
		public string SParentBranchName
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SParentBranchName);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SParentBranchName, value);
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06002D0D RID: 11533 RVA: 0x000B6D78 File Offset: 0x000B4F78
		// (set) Token: 0x06002D0E RID: 11534 RVA: 0x000B6D95 File Offset: 0x000B4F95
		[XmlAttribute("FpSUpBranchID")]
		[Bindable(true)]
		public string FpSUpBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.FpSUpBranchID);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.FpSUpBranchID, value);
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06002D0F RID: 11535 RVA: 0x000B6DA8 File Offset: 0x000B4FA8
		// (set) Token: 0x06002D10 RID: 11536 RVA: 0x000B6DC5 File Offset: 0x000B4FC5
		[Bindable(true)]
		[XmlAttribute("IntLevel")]
		public int? IntLevel
		{
			get
			{
				return base.GetColumnValue<int?>(SysManagementUnit.Columns.IntLevel);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.IntLevel, value);
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06002D11 RID: 11537 RVA: 0x000B6DDC File Offset: 0x000B4FDC
		// (set) Token: 0x06002D12 RID: 11538 RVA: 0x000B6DF9 File Offset: 0x000B4FF9
		[XmlAttribute("SAddress")]
		[Bindable(true)]
		public string SAddress
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SAddress);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SAddress, value);
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06002D13 RID: 11539 RVA: 0x000B6E0C File Offset: 0x000B500C
		// (set) Token: 0x06002D14 RID: 11540 RVA: 0x000B6E29 File Offset: 0x000B5029
		[XmlAttribute("SPhone")]
		[Bindable(true)]
		public string SPhone
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SPhone);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SPhone, value);
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06002D15 RID: 11541 RVA: 0x000B6E3C File Offset: 0x000B503C
		// (set) Token: 0x06002D16 RID: 11542 RVA: 0x000B6E59 File Offset: 0x000B5059
		[XmlAttribute("SBussinessPhone")]
		[Bindable(true)]
		public string SBussinessPhone
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SBussinessPhone);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SBussinessPhone, value);
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06002D17 RID: 11543 RVA: 0x000B6E6C File Offset: 0x000B506C
		// (set) Token: 0x06002D18 RID: 11544 RVA: 0x000B6E89 File Offset: 0x000B5089
		[Bindable(true)]
		[XmlAttribute("SHotPhone")]
		public string SHotPhone
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SHotPhone);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SHotPhone, value);
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x000B6E9C File Offset: 0x000B509C
		// (set) Token: 0x06002D1A RID: 11546 RVA: 0x000B6EB9 File Offset: 0x000B50B9
		[Bindable(true)]
		[XmlAttribute("SDutyPhone")]
		public string SDutyPhone
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SDutyPhone);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SDutyPhone, value);
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x000B6ECC File Offset: 0x000B50CC
		// (set) Token: 0x06002D1C RID: 11548 RVA: 0x000B6EE9 File Offset: 0x000B50E9
		[Bindable(true)]
		[XmlAttribute("SFAX")]
		public string SFAX
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SFAX);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SFAX, value);
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x000B6EFC File Offset: 0x000B50FC
		// (set) Token: 0x06002D1E RID: 11550 RVA: 0x000B6F19 File Offset: 0x000B5119
		[XmlAttribute("SEMAIL")]
		[Bindable(true)]
		public string SEMAIL
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SEMAIL);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SEMAIL, value);
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06002D1F RID: 11551 RVA: 0x000B6F2C File Offset: 0x000B512C
		// (set) Token: 0x06002D20 RID: 11552 RVA: 0x000B6F49 File Offset: 0x000B5149
		[Bindable(true)]
		[XmlAttribute("STaxCode")]
		public string STaxCode
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.STaxCode);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.STaxCode, value);
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06002D21 RID: 11553 RVA: 0x000B6F5C File Offset: 0x000B515C
		// (set) Token: 0x06002D22 RID: 11554 RVA: 0x000B6F79 File Offset: 0x000B5179
		[XmlAttribute("SAccountID")]
		[Bindable(true)]
		public string SAccountID
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SAccountID);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SAccountID, value);
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06002D23 RID: 11555 RVA: 0x000B6F8C File Offset: 0x000B518C
		// (set) Token: 0x06002D24 RID: 11556 RVA: 0x000B6FA9 File Offset: 0x000B51A9
		[XmlAttribute("SRepresentative")]
		[Bindable(true)]
		public string SRepresentative
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SRepresentative);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SRepresentative, value);
			}
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x000B6FBC File Offset: 0x000B51BC
		// (set) Token: 0x06002D26 RID: 11558 RVA: 0x000B6FD9 File Offset: 0x000B51D9
		[XmlAttribute("SPosition")]
		[Bindable(true)]
		public string SPosition
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SPosition);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SPosition, value);
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x000B6FEC File Offset: 0x000B51EC
		// (set) Token: 0x06002D28 RID: 11560 RVA: 0x000B7009 File Offset: 0x000B5209
		[XmlAttribute("SProxyNumber")]
		[Bindable(true)]
		public string SProxyNumber
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SProxyNumber);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SProxyNumber, value);
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06002D29 RID: 11561 RVA: 0x000B701C File Offset: 0x000B521C
		// (set) Token: 0x06002D2A RID: 11562 RVA: 0x000B7039 File Offset: 0x000B5239
		[Bindable(true)]
		[XmlAttribute("TDateMandate")]
		public DateTime? TDateMandate
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysManagementUnit.Columns.TDateMandate);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.TDateMandate, value);
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06002D2B RID: 11563 RVA: 0x000B7050 File Offset: 0x000B5250
		// (set) Token: 0x06002D2C RID: 11564 RVA: 0x000B706D File Offset: 0x000B526D
		[XmlAttribute("SMandateUnitName")]
		[Bindable(true)]
		public string SMandateUnitName
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SMandateUnitName);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SMandateUnitName, value);
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06002D2D RID: 11565 RVA: 0x000B7080 File Offset: 0x000B5280
		// (set) Token: 0x06002D2E RID: 11566 RVA: 0x000B709D File Offset: 0x000B529D
		[Bindable(true)]
		[XmlAttribute("SMandateUnitAddress")]
		public string SMandateUnitAddress
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SMandateUnitAddress);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SMandateUnitAddress, value);
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06002D2F RID: 11567 RVA: 0x000B70B0 File Offset: 0x000B52B0
		// (set) Token: 0x06002D30 RID: 11568 RVA: 0x000B70CD File Offset: 0x000B52CD
		[XmlAttribute("TInvalidDate")]
		[Bindable(true)]
		public DateTime? TInvalidDate
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysManagementUnit.Columns.TInvalidDate);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.TInvalidDate, value);
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06002D31 RID: 11569 RVA: 0x000B70E4 File Offset: 0x000B52E4
		// (set) Token: 0x06002D32 RID: 11570 RVA: 0x000B7101 File Offset: 0x000B5301
		[XmlAttribute("TInputDate")]
		[Bindable(true)]
		public DateTime? TInputDate
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysManagementUnit.Columns.TInputDate);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.TInputDate, value);
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06002D33 RID: 11571 RVA: 0x000B7118 File Offset: 0x000B5318
		// (set) Token: 0x06002D34 RID: 11572 RVA: 0x000B7135 File Offset: 0x000B5335
		[XmlAttribute("STyper")]
		[Bindable(true)]
		public string STyper
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.STyper);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.STyper, value);
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06002D35 RID: 11573 RVA: 0x000B7148 File Offset: 0x000B5348
		// (set) Token: 0x06002D36 RID: 11574 RVA: 0x000B7165 File Offset: 0x000B5365
		[XmlAttribute("SBankCode")]
		[Bindable(true)]
		public string SBankCode
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SBankCode);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SBankCode, value);
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06002D37 RID: 11575 RVA: 0x000B7178 File Offset: 0x000B5378
		// (set) Token: 0x06002D38 RID: 11576 RVA: 0x000B7195 File Offset: 0x000B5395
		[XmlAttribute("SLandSurveyUnitCode")]
		[Bindable(true)]
		public string SLandSurveyUnitCode
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.SLandSurveyUnitCode);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.SLandSurveyUnitCode, value);
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06002D39 RID: 11577 RVA: 0x000B71A8 File Offset: 0x000B53A8
		// (set) Token: 0x06002D3A RID: 11578 RVA: 0x000B71C5 File Offset: 0x000B53C5
		[Bindable(true)]
		[XmlAttribute("Website")]
		public string Website
		{
			get
			{
				return base.GetColumnValue<string>(SysManagementUnit.Columns.Website);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.Website, value);
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06002D3B RID: 11579 RVA: 0x000B71D8 File Offset: 0x000B53D8
		// (set) Token: 0x06002D3C RID: 11580 RVA: 0x000B71F5 File Offset: 0x000B53F5
		[Bindable(true)]
		[XmlAttribute("Logo")]
		public byte[] Logo
		{
			get
			{
				return base.GetColumnValue<byte[]>(SysManagementUnit.Columns.Logo);
			}
			set
			{
				base.SetColumnValue(SysManagementUnit.Columns.Logo, value);
			}
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x000B7208 File Offset: 0x000B5408
		public static void Insert(string varPkSBranchID, string varSName, string varSParentBranchName, string varFpSUpBranchID, int? varIntLevel, string varSAddress, string varSPhone, string varSBussinessPhone, string varSHotPhone, string varSDutyPhone, string varSFAX, string varSEMAIL, string varSTaxCode, string varSAccountID, string varSRepresentative, string varSPosition, string varSProxyNumber, DateTime? varTDateMandate, string varSMandateUnitName, string varSMandateUnitAddress, DateTime? varTInvalidDate, DateTime? varTInputDate, string varSTyper, string varSBankCode, string varSLandSurveyUnitCode, string varWebsite, byte[] varLogo)
		{
			SysManagementUnit sysManagementUnit = new SysManagementUnit();
			sysManagementUnit.PkSBranchID = varPkSBranchID;
			sysManagementUnit.SName = varSName;
			sysManagementUnit.SParentBranchName = varSParentBranchName;
			sysManagementUnit.FpSUpBranchID = varFpSUpBranchID;
			sysManagementUnit.IntLevel = varIntLevel;
			sysManagementUnit.SAddress = varSAddress;
			sysManagementUnit.SPhone = varSPhone;
			sysManagementUnit.SBussinessPhone = varSBussinessPhone;
			sysManagementUnit.SHotPhone = varSHotPhone;
			sysManagementUnit.SDutyPhone = varSDutyPhone;
			sysManagementUnit.SFAX = varSFAX;
			sysManagementUnit.SEMAIL = varSEMAIL;
			sysManagementUnit.STaxCode = varSTaxCode;
			sysManagementUnit.SAccountID = varSAccountID;
			sysManagementUnit.SRepresentative = varSRepresentative;
			sysManagementUnit.SPosition = varSPosition;
			sysManagementUnit.SProxyNumber = varSProxyNumber;
			sysManagementUnit.TDateMandate = varTDateMandate;
			sysManagementUnit.SMandateUnitName = varSMandateUnitName;
			sysManagementUnit.SMandateUnitAddress = varSMandateUnitAddress;
			sysManagementUnit.TInvalidDate = varTInvalidDate;
			sysManagementUnit.TInputDate = varTInputDate;
			sysManagementUnit.STyper = varSTyper;
			sysManagementUnit.SBankCode = varSBankCode;
			sysManagementUnit.SLandSurveyUnitCode = varSLandSurveyUnitCode;
			sysManagementUnit.Website = varWebsite;
			sysManagementUnit.Logo = varLogo;
			if (HttpContext.Current != null)
			{
				sysManagementUnit.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysManagementUnit.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x000B734C File Offset: 0x000B554C
		public static void Update(string varPkSBranchID, string varSName, string varSParentBranchName, string varFpSUpBranchID, int? varIntLevel, string varSAddress, string varSPhone, string varSBussinessPhone, string varSHotPhone, string varSDutyPhone, string varSFAX, string varSEMAIL, string varSTaxCode, string varSAccountID, string varSRepresentative, string varSPosition, string varSProxyNumber, DateTime? varTDateMandate, string varSMandateUnitName, string varSMandateUnitAddress, DateTime? varTInvalidDate, DateTime? varTInputDate, string varSTyper, string varSBankCode, string varSLandSurveyUnitCode, string varWebsite, byte[] varLogo)
		{
			SysManagementUnit sysManagementUnit = new SysManagementUnit();
			sysManagementUnit.PkSBranchID = varPkSBranchID;
			sysManagementUnit.SName = varSName;
			sysManagementUnit.SParentBranchName = varSParentBranchName;
			sysManagementUnit.FpSUpBranchID = varFpSUpBranchID;
			sysManagementUnit.IntLevel = varIntLevel;
			sysManagementUnit.SAddress = varSAddress;
			sysManagementUnit.SPhone = varSPhone;
			sysManagementUnit.SBussinessPhone = varSBussinessPhone;
			sysManagementUnit.SHotPhone = varSHotPhone;
			sysManagementUnit.SDutyPhone = varSDutyPhone;
			sysManagementUnit.SFAX = varSFAX;
			sysManagementUnit.SEMAIL = varSEMAIL;
			sysManagementUnit.STaxCode = varSTaxCode;
			sysManagementUnit.SAccountID = varSAccountID;
			sysManagementUnit.SRepresentative = varSRepresentative;
			sysManagementUnit.SPosition = varSPosition;
			sysManagementUnit.SProxyNumber = varSProxyNumber;
			sysManagementUnit.TDateMandate = varTDateMandate;
			sysManagementUnit.SMandateUnitName = varSMandateUnitName;
			sysManagementUnit.SMandateUnitAddress = varSMandateUnitAddress;
			sysManagementUnit.TInvalidDate = varTInvalidDate;
			sysManagementUnit.TInputDate = varTInputDate;
			sysManagementUnit.STyper = varSTyper;
			sysManagementUnit.SBankCode = varSBankCode;
			sysManagementUnit.SLandSurveyUnitCode = varSLandSurveyUnitCode;
			sysManagementUnit.Website = varWebsite;
			sysManagementUnit.Logo = varLogo;
			sysManagementUnit.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysManagementUnit.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysManagementUnit.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06002D3F RID: 11583 RVA: 0x000B7498 File Offset: 0x000B5698
		public static TableSchema.TableColumn PkSBranchIDColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[0];
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06002D40 RID: 11584 RVA: 0x000B74BC File Offset: 0x000B56BC
		public static TableSchema.TableColumn SNameColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[1];
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06002D41 RID: 11585 RVA: 0x000B74E0 File Offset: 0x000B56E0
		public static TableSchema.TableColumn SParentBranchNameColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[2];
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06002D42 RID: 11586 RVA: 0x000B7504 File Offset: 0x000B5704
		public static TableSchema.TableColumn FpSUpBranchIDColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[3];
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06002D43 RID: 11587 RVA: 0x000B7528 File Offset: 0x000B5728
		public static TableSchema.TableColumn IntLevelColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[4];
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06002D44 RID: 11588 RVA: 0x000B754C File Offset: 0x000B574C
		public static TableSchema.TableColumn SAddressColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[5];
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06002D45 RID: 11589 RVA: 0x000B7570 File Offset: 0x000B5770
		public static TableSchema.TableColumn SPhoneColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[6];
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06002D46 RID: 11590 RVA: 0x000B7594 File Offset: 0x000B5794
		public static TableSchema.TableColumn SBussinessPhoneColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[7];
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x000B75B8 File Offset: 0x000B57B8
		public static TableSchema.TableColumn SHotPhoneColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[8];
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06002D48 RID: 11592 RVA: 0x000B75DC File Offset: 0x000B57DC
		public static TableSchema.TableColumn SDutyPhoneColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[9];
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x000B7600 File Offset: 0x000B5800
		public static TableSchema.TableColumn SFAXColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[10];
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06002D4A RID: 11594 RVA: 0x000B7624 File Offset: 0x000B5824
		public static TableSchema.TableColumn SEMAILColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[11];
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x000B7648 File Offset: 0x000B5848
		public static TableSchema.TableColumn STaxCodeColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[12];
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06002D4C RID: 11596 RVA: 0x000B766C File Offset: 0x000B586C
		public static TableSchema.TableColumn SAccountIDColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[13];
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x000B7690 File Offset: 0x000B5890
		public static TableSchema.TableColumn SRepresentativeColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[14];
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06002D4E RID: 11598 RVA: 0x000B76B4 File Offset: 0x000B58B4
		public static TableSchema.TableColumn SPositionColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[15];
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x000B76D8 File Offset: 0x000B58D8
		public static TableSchema.TableColumn SProxyNumberColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[16];
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06002D50 RID: 11600 RVA: 0x000B76FC File Offset: 0x000B58FC
		public static TableSchema.TableColumn TDateMandateColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[17];
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x000B7720 File Offset: 0x000B5920
		public static TableSchema.TableColumn SMandateUnitNameColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[18];
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x000B7744 File Offset: 0x000B5944
		public static TableSchema.TableColumn SMandateUnitAddressColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[19];
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06002D53 RID: 11603 RVA: 0x000B7768 File Offset: 0x000B5968
		public static TableSchema.TableColumn TInvalidDateColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[20];
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06002D54 RID: 11604 RVA: 0x000B778C File Offset: 0x000B598C
		public static TableSchema.TableColumn TInputDateColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[21];
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x000B77B0 File Offset: 0x000B59B0
		public static TableSchema.TableColumn STyperColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[22];
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x000B77D4 File Offset: 0x000B59D4
		public static TableSchema.TableColumn SBankCodeColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[23];
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x000B77F8 File Offset: 0x000B59F8
		public static TableSchema.TableColumn SLandSurveyUnitCodeColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[24];
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06002D58 RID: 11608 RVA: 0x000B781C File Offset: 0x000B5A1C
		public static TableSchema.TableColumn WebsiteColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[25];
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06002D59 RID: 11609 RVA: 0x000B7840 File Offset: 0x000B5A40
		public static TableSchema.TableColumn LogoColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[26];
			}
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x000B7864 File Offset: 0x000B5A64
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x000B787C File Offset: 0x000B5A7C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x000B7894 File Offset: 0x000B5A94
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x000B789C File Offset: 0x000B5A9C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x000B78A5 File Offset: 0x000B5AA5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x000B78AE File Offset: 0x000B5AAE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x000B78B8 File Offset: 0x000B5AB8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x000B78D0 File Offset: 0x000B5AD0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x000B78E8 File Offset: 0x000B5AE8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x000B7900 File Offset: 0x000B5B00
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x000B7918 File Offset: 0x000B5B18
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x000B7930 File Offset: 0x000B5B30
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x000B7947 File Offset: 0x000B5B47
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x000B794F File Offset: 0x000B5B4F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x000B7957 File Offset: 0x000B5B57
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x000B7960 File Offset: 0x000B5B60
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x000B7978 File Offset: 0x000B5B78
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x000B7990 File Offset: 0x000B5B90
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x000B79A8 File Offset: 0x000B5BA8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x000B79BF File Offset: 0x000B5BBF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x000B79CC File Offset: 0x000B5BCC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x000B79E4 File Offset: 0x000B5BE4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x000B79FC File Offset: 0x000B5BFC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000B7A14 File Offset: 0x000B5C14
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x000B7A2C File Offset: 0x000B5C2C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x000B7A44 File Offset: 0x000B5C44
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x000B7A50 File Offset: 0x000B5C50
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x000B7A67 File Offset: 0x000B5C67
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x000B7A70 File Offset: 0x000B5C70
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x000B7A7C File Offset: 0x000B5C7C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002D78 RID: 11640 RVA: 0x000B7A93 File Offset: 0x000B5C93
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x000B7A9B File Offset: 0x000B5C9B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x000B7AA3 File Offset: 0x000B5CA3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x000B7AAC File Offset: 0x000B5CAC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x000B7AC3 File Offset: 0x000B5CC3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x000B7ACC File Offset: 0x000B5CCC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x000B7AE3 File Offset: 0x000B5CE3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x000B7AEC File Offset: 0x000B5CEC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x000B7B04 File Offset: 0x000B5D04
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000B7B1C File Offset: 0x000B5D1C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000171 RID: 369
		public struct Columns
		{
			// Token: 0x04000840 RID: 2112
			public static string PkSBranchID = "PK_sBranchID";

			// Token: 0x04000841 RID: 2113
			public static string SName = "sName";

			// Token: 0x04000842 RID: 2114
			public static string SParentBranchName = "sParentBranchName";

			// Token: 0x04000843 RID: 2115
			public static string FpSUpBranchID = "FP_sUpBranchID";

			// Token: 0x04000844 RID: 2116
			public static string IntLevel = "intLevel";

			// Token: 0x04000845 RID: 2117
			public static string SAddress = "sAddress";

			// Token: 0x04000846 RID: 2118
			public static string SPhone = "sPhone";

			// Token: 0x04000847 RID: 2119
			public static string SBussinessPhone = "sBussinessPhone";

			// Token: 0x04000848 RID: 2120
			public static string SHotPhone = "sHotPhone";

			// Token: 0x04000849 RID: 2121
			public static string SDutyPhone = "sDutyPhone";

			// Token: 0x0400084A RID: 2122
			public static string SFAX = "sFAX";

			// Token: 0x0400084B RID: 2123
			public static string SEMAIL = "sEMAIL";

			// Token: 0x0400084C RID: 2124
			public static string STaxCode = "sTaxCode";

			// Token: 0x0400084D RID: 2125
			public static string SAccountID = "sAccountID";

			// Token: 0x0400084E RID: 2126
			public static string SRepresentative = "sRepresentative";

			// Token: 0x0400084F RID: 2127
			public static string SPosition = "sPosition";

			// Token: 0x04000850 RID: 2128
			public static string SProxyNumber = "sProxyNumber";

			// Token: 0x04000851 RID: 2129
			public static string TDateMandate = "tDateMandate";

			// Token: 0x04000852 RID: 2130
			public static string SMandateUnitName = "sMandateUnitName";

			// Token: 0x04000853 RID: 2131
			public static string SMandateUnitAddress = "sMandateUnitAddress";

			// Token: 0x04000854 RID: 2132
			public static string TInvalidDate = "tInvalidDate";

			// Token: 0x04000855 RID: 2133
			public static string TInputDate = "tInputDate";

			// Token: 0x04000856 RID: 2134
			public static string STyper = "sTyper";

			// Token: 0x04000857 RID: 2135
			public static string SBankCode = "sBankCode";

			// Token: 0x04000858 RID: 2136
			public static string SLandSurveyUnitCode = "sLandSurveyUnitCode";

			// Token: 0x04000859 RID: 2137
			public static string Website = "website";

			// Token: 0x0400085A RID: 2138
			public static string Logo = "logo";
		}
	}
}
