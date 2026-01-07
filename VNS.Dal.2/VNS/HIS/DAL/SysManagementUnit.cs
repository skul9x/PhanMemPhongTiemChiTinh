using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FC RID: 508
	[Serializable]
	public class SysManagementUnit : ActiveRecord<SysManagementUnit>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600416D RID: 16749 RVA: 0x0010E970 File Offset: 0x0010CB70
		public SysManagementUnit()
		{
			SysManagementUnit.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x0010E98F File Offset: 0x0010CB8F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x0010E99C File Offset: 0x0010CB9C
		public SysManagementUnit(bool useDatabaseDefaults)
		{
			SysManagementUnit.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x0010E9CE File Offset: 0x0010CBCE
		public SysManagementUnit(object keyID)
		{
			SysManagementUnit.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x0010E9EE File Offset: 0x0010CBEE
		public SysManagementUnit(string columnName, object columnValue)
		{
			SysManagementUnit.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004172 RID: 16754 RVA: 0x0010EA0F File Offset: 0x0010CC0F
		protected static void SetSQLProps()
		{
			SysManagementUnit.GetTableSchema();
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x0010EA18 File Offset: 0x0010CC18
		public static Query CreateQuery()
		{
			return new Query(SysManagementUnit.Schema);
		}

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x06004174 RID: 16756 RVA: 0x0010EA34 File Offset: 0x0010CC34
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

		// Token: 0x06004175 RID: 16757 RVA: 0x0010EA60 File Offset: 0x0010CC60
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

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x06004176 RID: 16758 RVA: 0x0010F7F0 File Offset: 0x0010D9F0
		// (set) Token: 0x06004177 RID: 16759 RVA: 0x0010F80D File Offset: 0x0010DA0D
		[Bindable(true)]
		[XmlAttribute("PkSBranchID")]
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

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x06004178 RID: 16760 RVA: 0x0010F820 File Offset: 0x0010DA20
		// (set) Token: 0x06004179 RID: 16761 RVA: 0x0010F83D File Offset: 0x0010DA3D
		[XmlAttribute("SName")]
		[Bindable(true)]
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

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x0600417A RID: 16762 RVA: 0x0010F850 File Offset: 0x0010DA50
		// (set) Token: 0x0600417B RID: 16763 RVA: 0x0010F86D File Offset: 0x0010DA6D
		[XmlAttribute("SParentBranchName")]
		[Bindable(true)]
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

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x0600417C RID: 16764 RVA: 0x0010F880 File Offset: 0x0010DA80
		// (set) Token: 0x0600417D RID: 16765 RVA: 0x0010F89D File Offset: 0x0010DA9D
		[Bindable(true)]
		[XmlAttribute("FpSUpBranchID")]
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

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x0600417E RID: 16766 RVA: 0x0010F8B0 File Offset: 0x0010DAB0
		// (set) Token: 0x0600417F RID: 16767 RVA: 0x0010F8CD File Offset: 0x0010DACD
		[XmlAttribute("IntLevel")]
		[Bindable(true)]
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

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06004180 RID: 16768 RVA: 0x0010F8E4 File Offset: 0x0010DAE4
		// (set) Token: 0x06004181 RID: 16769 RVA: 0x0010F901 File Offset: 0x0010DB01
		[Bindable(true)]
		[XmlAttribute("SAddress")]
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

		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x06004182 RID: 16770 RVA: 0x0010F914 File Offset: 0x0010DB14
		// (set) Token: 0x06004183 RID: 16771 RVA: 0x0010F931 File Offset: 0x0010DB31
		[Bindable(true)]
		[XmlAttribute("SPhone")]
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

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x06004184 RID: 16772 RVA: 0x0010F944 File Offset: 0x0010DB44
		// (set) Token: 0x06004185 RID: 16773 RVA: 0x0010F961 File Offset: 0x0010DB61
		[Bindable(true)]
		[XmlAttribute("SBussinessPhone")]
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

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06004186 RID: 16774 RVA: 0x0010F974 File Offset: 0x0010DB74
		// (set) Token: 0x06004187 RID: 16775 RVA: 0x0010F991 File Offset: 0x0010DB91
		[XmlAttribute("SHotPhone")]
		[Bindable(true)]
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

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06004188 RID: 16776 RVA: 0x0010F9A4 File Offset: 0x0010DBA4
		// (set) Token: 0x06004189 RID: 16777 RVA: 0x0010F9C1 File Offset: 0x0010DBC1
		[XmlAttribute("SDutyPhone")]
		[Bindable(true)]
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

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x0600418A RID: 16778 RVA: 0x0010F9D4 File Offset: 0x0010DBD4
		// (set) Token: 0x0600418B RID: 16779 RVA: 0x0010F9F1 File Offset: 0x0010DBF1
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

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x0010FA04 File Offset: 0x0010DC04
		// (set) Token: 0x0600418D RID: 16781 RVA: 0x0010FA21 File Offset: 0x0010DC21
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

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x0600418E RID: 16782 RVA: 0x0010FA34 File Offset: 0x0010DC34
		// (set) Token: 0x0600418F RID: 16783 RVA: 0x0010FA51 File Offset: 0x0010DC51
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

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x06004190 RID: 16784 RVA: 0x0010FA64 File Offset: 0x0010DC64
		// (set) Token: 0x06004191 RID: 16785 RVA: 0x0010FA81 File Offset: 0x0010DC81
		[Bindable(true)]
		[XmlAttribute("SAccountID")]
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

		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x0010FA94 File Offset: 0x0010DC94
		// (set) Token: 0x06004193 RID: 16787 RVA: 0x0010FAB1 File Offset: 0x0010DCB1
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

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x06004194 RID: 16788 RVA: 0x0010FAC4 File Offset: 0x0010DCC4
		// (set) Token: 0x06004195 RID: 16789 RVA: 0x0010FAE1 File Offset: 0x0010DCE1
		[Bindable(true)]
		[XmlAttribute("SPosition")]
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

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x06004196 RID: 16790 RVA: 0x0010FAF4 File Offset: 0x0010DCF4
		// (set) Token: 0x06004197 RID: 16791 RVA: 0x0010FB11 File Offset: 0x0010DD11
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

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06004198 RID: 16792 RVA: 0x0010FB24 File Offset: 0x0010DD24
		// (set) Token: 0x06004199 RID: 16793 RVA: 0x0010FB41 File Offset: 0x0010DD41
		[XmlAttribute("TDateMandate")]
		[Bindable(true)]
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

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x0600419A RID: 16794 RVA: 0x0010FB58 File Offset: 0x0010DD58
		// (set) Token: 0x0600419B RID: 16795 RVA: 0x0010FB75 File Offset: 0x0010DD75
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

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x0600419C RID: 16796 RVA: 0x0010FB88 File Offset: 0x0010DD88
		// (set) Token: 0x0600419D RID: 16797 RVA: 0x0010FBA5 File Offset: 0x0010DDA5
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

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x0600419E RID: 16798 RVA: 0x0010FBB8 File Offset: 0x0010DDB8
		// (set) Token: 0x0600419F RID: 16799 RVA: 0x0010FBD5 File Offset: 0x0010DDD5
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

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x060041A0 RID: 16800 RVA: 0x0010FBEC File Offset: 0x0010DDEC
		// (set) Token: 0x060041A1 RID: 16801 RVA: 0x0010FC09 File Offset: 0x0010DE09
		[Bindable(true)]
		[XmlAttribute("TInputDate")]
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

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x060041A2 RID: 16802 RVA: 0x0010FC20 File Offset: 0x0010DE20
		// (set) Token: 0x060041A3 RID: 16803 RVA: 0x0010FC3D File Offset: 0x0010DE3D
		[Bindable(true)]
		[XmlAttribute("STyper")]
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

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x060041A4 RID: 16804 RVA: 0x0010FC50 File Offset: 0x0010DE50
		// (set) Token: 0x060041A5 RID: 16805 RVA: 0x0010FC6D File Offset: 0x0010DE6D
		[Bindable(true)]
		[XmlAttribute("SBankCode")]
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

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x060041A6 RID: 16806 RVA: 0x0010FC80 File Offset: 0x0010DE80
		// (set) Token: 0x060041A7 RID: 16807 RVA: 0x0010FC9D File Offset: 0x0010DE9D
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

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x060041A8 RID: 16808 RVA: 0x0010FCB0 File Offset: 0x0010DEB0
		// (set) Token: 0x060041A9 RID: 16809 RVA: 0x0010FCCD File Offset: 0x0010DECD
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

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x060041AA RID: 16810 RVA: 0x0010FCE0 File Offset: 0x0010DEE0
		// (set) Token: 0x060041AB RID: 16811 RVA: 0x0010FCFD File Offset: 0x0010DEFD
		[XmlAttribute("Logo")]
		[Bindable(true)]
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

		// Token: 0x060041AC RID: 16812 RVA: 0x0010FD10 File Offset: 0x0010DF10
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

		// Token: 0x060041AD RID: 16813 RVA: 0x0010FE54 File Offset: 0x0010E054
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

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x060041AE RID: 16814 RVA: 0x0010FFA0 File Offset: 0x0010E1A0
		public static TableSchema.TableColumn PkSBranchIDColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[0];
			}
		}

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x060041AF RID: 16815 RVA: 0x0010FFC4 File Offset: 0x0010E1C4
		public static TableSchema.TableColumn SNameColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[1];
			}
		}

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x060041B0 RID: 16816 RVA: 0x0010FFE8 File Offset: 0x0010E1E8
		public static TableSchema.TableColumn SParentBranchNameColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[2];
			}
		}

		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x060041B1 RID: 16817 RVA: 0x0011000C File Offset: 0x0010E20C
		public static TableSchema.TableColumn FpSUpBranchIDColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[3];
			}
		}

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x060041B2 RID: 16818 RVA: 0x00110030 File Offset: 0x0010E230
		public static TableSchema.TableColumn IntLevelColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[4];
			}
		}

		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x060041B3 RID: 16819 RVA: 0x00110054 File Offset: 0x0010E254
		public static TableSchema.TableColumn SAddressColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[5];
			}
		}

		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x060041B4 RID: 16820 RVA: 0x00110078 File Offset: 0x0010E278
		public static TableSchema.TableColumn SPhoneColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[6];
			}
		}

		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x060041B5 RID: 16821 RVA: 0x0011009C File Offset: 0x0010E29C
		public static TableSchema.TableColumn SBussinessPhoneColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[7];
			}
		}

		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x060041B6 RID: 16822 RVA: 0x001100C0 File Offset: 0x0010E2C0
		public static TableSchema.TableColumn SHotPhoneColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[8];
			}
		}

		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x060041B7 RID: 16823 RVA: 0x001100E4 File Offset: 0x0010E2E4
		public static TableSchema.TableColumn SDutyPhoneColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[9];
			}
		}

		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x060041B8 RID: 16824 RVA: 0x00110108 File Offset: 0x0010E308
		public static TableSchema.TableColumn SFAXColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[10];
			}
		}

		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x060041B9 RID: 16825 RVA: 0x0011012C File Offset: 0x0010E32C
		public static TableSchema.TableColumn SEMAILColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[11];
			}
		}

		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x060041BA RID: 16826 RVA: 0x00110150 File Offset: 0x0010E350
		public static TableSchema.TableColumn STaxCodeColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[12];
			}
		}

		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x00110174 File Offset: 0x0010E374
		public static TableSchema.TableColumn SAccountIDColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[13];
			}
		}

		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x060041BC RID: 16828 RVA: 0x00110198 File Offset: 0x0010E398
		public static TableSchema.TableColumn SRepresentativeColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[14];
			}
		}

		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x060041BD RID: 16829 RVA: 0x001101BC File Offset: 0x0010E3BC
		public static TableSchema.TableColumn SPositionColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[15];
			}
		}

		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x060041BE RID: 16830 RVA: 0x001101E0 File Offset: 0x0010E3E0
		public static TableSchema.TableColumn SProxyNumberColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[16];
			}
		}

		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x060041BF RID: 16831 RVA: 0x00110204 File Offset: 0x0010E404
		public static TableSchema.TableColumn TDateMandateColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[17];
			}
		}

		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x060041C0 RID: 16832 RVA: 0x00110228 File Offset: 0x0010E428
		public static TableSchema.TableColumn SMandateUnitNameColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[18];
			}
		}

		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x060041C1 RID: 16833 RVA: 0x0011024C File Offset: 0x0010E44C
		public static TableSchema.TableColumn SMandateUnitAddressColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[19];
			}
		}

		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x060041C2 RID: 16834 RVA: 0x00110270 File Offset: 0x0010E470
		public static TableSchema.TableColumn TInvalidDateColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[20];
			}
		}

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x060041C3 RID: 16835 RVA: 0x00110294 File Offset: 0x0010E494
		public static TableSchema.TableColumn TInputDateColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[21];
			}
		}

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x060041C4 RID: 16836 RVA: 0x001102B8 File Offset: 0x0010E4B8
		public static TableSchema.TableColumn STyperColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[22];
			}
		}

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x060041C5 RID: 16837 RVA: 0x001102DC File Offset: 0x0010E4DC
		public static TableSchema.TableColumn SBankCodeColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[23];
			}
		}

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x060041C6 RID: 16838 RVA: 0x00110300 File Offset: 0x0010E500
		public static TableSchema.TableColumn SLandSurveyUnitCodeColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[24];
			}
		}

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x060041C7 RID: 16839 RVA: 0x00110324 File Offset: 0x0010E524
		public static TableSchema.TableColumn WebsiteColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[25];
			}
		}

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x060041C8 RID: 16840 RVA: 0x00110348 File Offset: 0x0010E548
		public static TableSchema.TableColumn LogoColumn
		{
			get
			{
				return SysManagementUnit.Schema.Columns[26];
			}
		}

		// Token: 0x060041C9 RID: 16841 RVA: 0x0011036C File Offset: 0x0010E56C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060041CA RID: 16842 RVA: 0x00110384 File Offset: 0x0010E584
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060041CB RID: 16843 RVA: 0x0011039C File Offset: 0x0010E59C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060041CC RID: 16844 RVA: 0x001103A4 File Offset: 0x0010E5A4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060041CD RID: 16845 RVA: 0x001103AD File Offset: 0x0010E5AD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060041CE RID: 16846 RVA: 0x001103B6 File Offset: 0x0010E5B6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060041CF RID: 16847 RVA: 0x001103C0 File Offset: 0x0010E5C0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060041D0 RID: 16848 RVA: 0x001103D8 File Offset: 0x0010E5D8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060041D1 RID: 16849 RVA: 0x001103F0 File Offset: 0x0010E5F0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060041D2 RID: 16850 RVA: 0x00110408 File Offset: 0x0010E608
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060041D3 RID: 16851 RVA: 0x00110420 File Offset: 0x0010E620
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060041D4 RID: 16852 RVA: 0x00110438 File Offset: 0x0010E638
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060041D5 RID: 16853 RVA: 0x0011044F File Offset: 0x0010E64F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060041D6 RID: 16854 RVA: 0x00110457 File Offset: 0x0010E657
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060041D7 RID: 16855 RVA: 0x0011045F File Offset: 0x0010E65F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x00110468 File Offset: 0x0010E668
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x00110480 File Offset: 0x0010E680
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x00110498 File Offset: 0x0010E698
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x001104B0 File Offset: 0x0010E6B0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x001104C7 File Offset: 0x0010E6C7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x001104D4 File Offset: 0x0010E6D4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x001104EC File Offset: 0x0010E6EC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x00110504 File Offset: 0x0010E704
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x0011051C File Offset: 0x0010E71C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060041E1 RID: 16865 RVA: 0x00110534 File Offset: 0x0010E734
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060041E2 RID: 16866 RVA: 0x0011054C File Offset: 0x0010E74C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060041E3 RID: 16867 RVA: 0x00110558 File Offset: 0x0010E758
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060041E4 RID: 16868 RVA: 0x0011056F File Offset: 0x0010E76F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x00110578 File Offset: 0x0010E778
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060041E6 RID: 16870 RVA: 0x00110584 File Offset: 0x0010E784
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x0011059B File Offset: 0x0010E79B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x001105A3 File Offset: 0x0010E7A3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x001105AB File Offset: 0x0010E7AB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x001105B4 File Offset: 0x0010E7B4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x001105CB File Offset: 0x0010E7CB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x001105D4 File Offset: 0x0010E7D4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x001105EB File Offset: 0x0010E7EB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x001105F4 File Offset: 0x0010E7F4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060041EF RID: 16879 RVA: 0x0011060C File Offset: 0x0010E80C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060041F0 RID: 16880 RVA: 0x00110624 File Offset: 0x0010E824
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001FD RID: 509
		public struct Columns
		{
			// Token: 0x04000C6D RID: 3181
			public static string PkSBranchID = "PK_sBranchID";

			// Token: 0x04000C6E RID: 3182
			public static string SName = "sName";

			// Token: 0x04000C6F RID: 3183
			public static string SParentBranchName = "sParentBranchName";

			// Token: 0x04000C70 RID: 3184
			public static string FpSUpBranchID = "FP_sUpBranchID";

			// Token: 0x04000C71 RID: 3185
			public static string IntLevel = "intLevel";

			// Token: 0x04000C72 RID: 3186
			public static string SAddress = "sAddress";

			// Token: 0x04000C73 RID: 3187
			public static string SPhone = "sPhone";

			// Token: 0x04000C74 RID: 3188
			public static string SBussinessPhone = "sBussinessPhone";

			// Token: 0x04000C75 RID: 3189
			public static string SHotPhone = "sHotPhone";

			// Token: 0x04000C76 RID: 3190
			public static string SDutyPhone = "sDutyPhone";

			// Token: 0x04000C77 RID: 3191
			public static string SFAX = "sFAX";

			// Token: 0x04000C78 RID: 3192
			public static string SEMAIL = "sEMAIL";

			// Token: 0x04000C79 RID: 3193
			public static string STaxCode = "sTaxCode";

			// Token: 0x04000C7A RID: 3194
			public static string SAccountID = "sAccountID";

			// Token: 0x04000C7B RID: 3195
			public static string SRepresentative = "sRepresentative";

			// Token: 0x04000C7C RID: 3196
			public static string SPosition = "sPosition";

			// Token: 0x04000C7D RID: 3197
			public static string SProxyNumber = "sProxyNumber";

			// Token: 0x04000C7E RID: 3198
			public static string TDateMandate = "tDateMandate";

			// Token: 0x04000C7F RID: 3199
			public static string SMandateUnitName = "sMandateUnitName";

			// Token: 0x04000C80 RID: 3200
			public static string SMandateUnitAddress = "sMandateUnitAddress";

			// Token: 0x04000C81 RID: 3201
			public static string TInvalidDate = "tInvalidDate";

			// Token: 0x04000C82 RID: 3202
			public static string TInputDate = "tInputDate";

			// Token: 0x04000C83 RID: 3203
			public static string STyper = "sTyper";

			// Token: 0x04000C84 RID: 3204
			public static string SBankCode = "sBankCode";

			// Token: 0x04000C85 RID: 3205
			public static string SLandSurveyUnitCode = "sLandSurveyUnitCode";

			// Token: 0x04000C86 RID: 3206
			public static string Website = "website";

			// Token: 0x04000C87 RID: 3207
			public static string Logo = "logo";
		}
	}
}
