using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017C RID: 380
	[Serializable]
	public class SysRole : ActiveRecord<SysRole>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002E48 RID: 11848 RVA: 0x000BA3C0 File Offset: 0x000B85C0
		public SysRole()
		{
			SysRole.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x000BA3DF File Offset: 0x000B85DF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x000BA3EC File Offset: 0x000B85EC
		public SysRole(bool useDatabaseDefaults)
		{
			SysRole.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x000BA41E File Offset: 0x000B861E
		public SysRole(object keyID)
		{
			SysRole.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x000BA43E File Offset: 0x000B863E
		public SysRole(string columnName, object columnValue)
		{
			SysRole.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x000BA45F File Offset: 0x000B865F
		protected static void SetSQLProps()
		{
			SysRole.GetTableSchema();
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x000BA468 File Offset: 0x000B8668
		public static Query CreateQuery()
		{
			return new Query(SysRole.Schema);
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06002E4F RID: 11855 RVA: 0x000BA484 File Offset: 0x000B8684
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysRole>.BaseSchema == null)
				{
					SysRole.SetSQLProps();
				}
				return RecordBase<SysRole>.BaseSchema;
			}
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x000BA4B0 File Offset: 0x000B86B0
		private static void GetTableSchema()
		{
			if (!RecordBase<SysRole>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Roles", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "iRole";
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
				tableColumn2.ColumnName = "FP_sBranchID";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "iParentRole";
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
				tableColumn4.ColumnName = "sRoleName";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "sEngRoleName";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 100;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "iOrder";
				tableColumn6.DataType = DbType.Int32;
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
				tableColumn7.ColumnName = "FK_iFunctionID";
				tableColumn7.DataType = DbType.Int64;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "tDateCreated";
				tableColumn8.DataType = DbType.DateTime;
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
				tableColumn9.ColumnName = "sImgPath";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "sDesc";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 255;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "sIconPath";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 255;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "intShortCutKey";
				tableColumn12.DataType = DbType.Int32;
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
				tableColumn13.ColumnName = "isTabView";
				tableColumn13.DataType = DbType.Int32;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "((0))";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "sParameterList";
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
				tableColumn15.ColumnName = "isMultiview";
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
				tableColumn16.ColumnName = "bEnabled";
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
				RecordBase<SysRole>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Roles", table);
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06002E51 RID: 11857 RVA: 0x000BACDC File Offset: 0x000B8EDC
		// (set) Token: 0x06002E52 RID: 11858 RVA: 0x000BACF9 File Offset: 0x000B8EF9
		[Bindable(true)]
		[XmlAttribute("IRole")]
		public long IRole
		{
			get
			{
				return base.GetColumnValue<long>(SysRole.Columns.IRole);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.IRole, value);
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06002E53 RID: 11859 RVA: 0x000BAD10 File Offset: 0x000B8F10
		// (set) Token: 0x06002E54 RID: 11860 RVA: 0x000BAD2D File Offset: 0x000B8F2D
		[XmlAttribute("FpSBranchID")]
		[Bindable(true)]
		public string FpSBranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysRole.Columns.FpSBranchID);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.FpSBranchID, value);
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06002E55 RID: 11861 RVA: 0x000BAD40 File Offset: 0x000B8F40
		// (set) Token: 0x06002E56 RID: 11862 RVA: 0x000BAD5D File Offset: 0x000B8F5D
		[XmlAttribute("IParentRole")]
		[Bindable(true)]
		public long IParentRole
		{
			get
			{
				return base.GetColumnValue<long>(SysRole.Columns.IParentRole);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.IParentRole, value);
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06002E57 RID: 11863 RVA: 0x000BAD74 File Offset: 0x000B8F74
		// (set) Token: 0x06002E58 RID: 11864 RVA: 0x000BAD91 File Offset: 0x000B8F91
		[XmlAttribute("SRoleName")]
		[Bindable(true)]
		public string SRoleName
		{
			get
			{
				return base.GetColumnValue<string>(SysRole.Columns.SRoleName);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.SRoleName, value);
			}
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06002E59 RID: 11865 RVA: 0x000BADA4 File Offset: 0x000B8FA4
		// (set) Token: 0x06002E5A RID: 11866 RVA: 0x000BADC1 File Offset: 0x000B8FC1
		[Bindable(true)]
		[XmlAttribute("SEngRoleName")]
		public string SEngRoleName
		{
			get
			{
				return base.GetColumnValue<string>(SysRole.Columns.SEngRoleName);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.SEngRoleName, value);
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x000BADD4 File Offset: 0x000B8FD4
		// (set) Token: 0x06002E5C RID: 11868 RVA: 0x000BADF1 File Offset: 0x000B8FF1
		[Bindable(true)]
		[XmlAttribute("IOrder")]
		public int? IOrder
		{
			get
			{
				return base.GetColumnValue<int?>(SysRole.Columns.IOrder);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.IOrder, value);
			}
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x000BAE08 File Offset: 0x000B9008
		// (set) Token: 0x06002E5E RID: 11870 RVA: 0x000BAE25 File Offset: 0x000B9025
		[XmlAttribute("FkIFunctionID")]
		[Bindable(true)]
		public long? FkIFunctionID
		{
			get
			{
				return base.GetColumnValue<long?>(SysRole.Columns.FkIFunctionID);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.FkIFunctionID, value);
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06002E5F RID: 11871 RVA: 0x000BAE3C File Offset: 0x000B903C
		// (set) Token: 0x06002E60 RID: 11872 RVA: 0x000BAE59 File Offset: 0x000B9059
		[XmlAttribute("TDateCreated")]
		[Bindable(true)]
		public DateTime? TDateCreated
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysRole.Columns.TDateCreated);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.TDateCreated, value);
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x000BAE70 File Offset: 0x000B9070
		// (set) Token: 0x06002E62 RID: 11874 RVA: 0x000BAE8D File Offset: 0x000B908D
		[XmlAttribute("SImgPath")]
		[Bindable(true)]
		public string SImgPath
		{
			get
			{
				return base.GetColumnValue<string>(SysRole.Columns.SImgPath);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.SImgPath, value);
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06002E63 RID: 11875 RVA: 0x000BAEA0 File Offset: 0x000B90A0
		// (set) Token: 0x06002E64 RID: 11876 RVA: 0x000BAEBD File Offset: 0x000B90BD
		[Bindable(true)]
		[XmlAttribute("SDesc")]
		public string SDesc
		{
			get
			{
				return base.GetColumnValue<string>(SysRole.Columns.SDesc);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.SDesc, value);
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x000BAED0 File Offset: 0x000B90D0
		// (set) Token: 0x06002E66 RID: 11878 RVA: 0x000BAEED File Offset: 0x000B90ED
		[Bindable(true)]
		[XmlAttribute("SIconPath")]
		public string SIconPath
		{
			get
			{
				return base.GetColumnValue<string>(SysRole.Columns.SIconPath);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.SIconPath, value);
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x000BAF00 File Offset: 0x000B9100
		// (set) Token: 0x06002E68 RID: 11880 RVA: 0x000BAF1D File Offset: 0x000B911D
		[XmlAttribute("IntShortCutKey")]
		[Bindable(true)]
		public int? IntShortCutKey
		{
			get
			{
				return base.GetColumnValue<int?>(SysRole.Columns.IntShortCutKey);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.IntShortCutKey, value);
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06002E69 RID: 11881 RVA: 0x000BAF34 File Offset: 0x000B9134
		// (set) Token: 0x06002E6A RID: 11882 RVA: 0x000BAF51 File Offset: 0x000B9151
		[XmlAttribute("IsTabView")]
		[Bindable(true)]
		public int? IsTabView
		{
			get
			{
				return base.GetColumnValue<int?>(SysRole.Columns.IsTabView);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.IsTabView, value);
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06002E6B RID: 11883 RVA: 0x000BAF68 File Offset: 0x000B9168
		// (set) Token: 0x06002E6C RID: 11884 RVA: 0x000BAF85 File Offset: 0x000B9185
		[Bindable(true)]
		[XmlAttribute("SParameterList")]
		public string SParameterList
		{
			get
			{
				return base.GetColumnValue<string>(SysRole.Columns.SParameterList);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.SParameterList, value);
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x000BAF98 File Offset: 0x000B9198
		// (set) Token: 0x06002E6E RID: 11886 RVA: 0x000BAFB5 File Offset: 0x000B91B5
		[XmlAttribute("IsMultiview")]
		[Bindable(true)]
		public int? IsMultiview
		{
			get
			{
				return base.GetColumnValue<int?>(SysRole.Columns.IsMultiview);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.IsMultiview, value);
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06002E6F RID: 11887 RVA: 0x000BAFCC File Offset: 0x000B91CC
		// (set) Token: 0x06002E70 RID: 11888 RVA: 0x000BAFE9 File Offset: 0x000B91E9
		[XmlAttribute("BEnabled")]
		[Bindable(true)]
		public int? BEnabled
		{
			get
			{
				return base.GetColumnValue<int?>(SysRole.Columns.BEnabled);
			}
			set
			{
				base.SetColumnValue(SysRole.Columns.BEnabled, value);
			}
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x000BB000 File Offset: 0x000B9200
		public static void Insert(string varFpSBranchID, long varIParentRole, string varSRoleName, string varSEngRoleName, int? varIOrder, long? varFkIFunctionID, DateTime? varTDateCreated, string varSImgPath, string varSDesc, string varSIconPath, int? varIntShortCutKey, int? varIsTabView, string varSParameterList, int? varIsMultiview, int? varBEnabled)
		{
			SysRole sysRole = new SysRole();
			sysRole.FpSBranchID = varFpSBranchID;
			sysRole.IParentRole = varIParentRole;
			sysRole.SRoleName = varSRoleName;
			sysRole.SEngRoleName = varSEngRoleName;
			sysRole.IOrder = varIOrder;
			sysRole.FkIFunctionID = varFkIFunctionID;
			sysRole.TDateCreated = varTDateCreated;
			sysRole.SImgPath = varSImgPath;
			sysRole.SDesc = varSDesc;
			sysRole.SIconPath = varSIconPath;
			sysRole.IntShortCutKey = varIntShortCutKey;
			sysRole.IsTabView = varIsTabView;
			sysRole.SParameterList = varSParameterList;
			sysRole.IsMultiview = varIsMultiview;
			sysRole.BEnabled = varBEnabled;
			if (HttpContext.Current != null)
			{
				sysRole.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysRole.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x000BB0D8 File Offset: 0x000B92D8
		public static void Update(long varIRole, string varFpSBranchID, long varIParentRole, string varSRoleName, string varSEngRoleName, int? varIOrder, long? varFkIFunctionID, DateTime? varTDateCreated, string varSImgPath, string varSDesc, string varSIconPath, int? varIntShortCutKey, int? varIsTabView, string varSParameterList, int? varIsMultiview, int? varBEnabled)
		{
			SysRole sysRole = new SysRole();
			sysRole.IRole = varIRole;
			sysRole.FpSBranchID = varFpSBranchID;
			sysRole.IParentRole = varIParentRole;
			sysRole.SRoleName = varSRoleName;
			sysRole.SEngRoleName = varSEngRoleName;
			sysRole.IOrder = varIOrder;
			sysRole.FkIFunctionID = varFkIFunctionID;
			sysRole.TDateCreated = varTDateCreated;
			sysRole.SImgPath = varSImgPath;
			sysRole.SDesc = varSDesc;
			sysRole.SIconPath = varSIconPath;
			sysRole.IntShortCutKey = varIntShortCutKey;
			sysRole.IsTabView = varIsTabView;
			sysRole.SParameterList = varSParameterList;
			sysRole.IsMultiview = varIsMultiview;
			sysRole.BEnabled = varBEnabled;
			sysRole.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysRole.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysRole.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06002E73 RID: 11891 RVA: 0x000BB1C0 File Offset: 0x000B93C0
		public static TableSchema.TableColumn IRoleColumn
		{
			get
			{
				return SysRole.Schema.Columns[0];
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x000BB1E4 File Offset: 0x000B93E4
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysRole.Schema.Columns[1];
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x000BB208 File Offset: 0x000B9408
		public static TableSchema.TableColumn IParentRoleColumn
		{
			get
			{
				return SysRole.Schema.Columns[2];
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06002E76 RID: 11894 RVA: 0x000BB22C File Offset: 0x000B942C
		public static TableSchema.TableColumn SRoleNameColumn
		{
			get
			{
				return SysRole.Schema.Columns[3];
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06002E77 RID: 11895 RVA: 0x000BB250 File Offset: 0x000B9450
		public static TableSchema.TableColumn SEngRoleNameColumn
		{
			get
			{
				return SysRole.Schema.Columns[4];
			}
		}

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06002E78 RID: 11896 RVA: 0x000BB274 File Offset: 0x000B9474
		public static TableSchema.TableColumn IOrderColumn
		{
			get
			{
				return SysRole.Schema.Columns[5];
			}
		}

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06002E79 RID: 11897 RVA: 0x000BB298 File Offset: 0x000B9498
		public static TableSchema.TableColumn FkIFunctionIDColumn
		{
			get
			{
				return SysRole.Schema.Columns[6];
			}
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06002E7A RID: 11898 RVA: 0x000BB2BC File Offset: 0x000B94BC
		public static TableSchema.TableColumn TDateCreatedColumn
		{
			get
			{
				return SysRole.Schema.Columns[7];
			}
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06002E7B RID: 11899 RVA: 0x000BB2E0 File Offset: 0x000B94E0
		public static TableSchema.TableColumn SImgPathColumn
		{
			get
			{
				return SysRole.Schema.Columns[8];
			}
		}

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06002E7C RID: 11900 RVA: 0x000BB304 File Offset: 0x000B9504
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysRole.Schema.Columns[9];
			}
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06002E7D RID: 11901 RVA: 0x000BB328 File Offset: 0x000B9528
		public static TableSchema.TableColumn SIconPathColumn
		{
			get
			{
				return SysRole.Schema.Columns[10];
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06002E7E RID: 11902 RVA: 0x000BB34C File Offset: 0x000B954C
		public static TableSchema.TableColumn IntShortCutKeyColumn
		{
			get
			{
				return SysRole.Schema.Columns[11];
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06002E7F RID: 11903 RVA: 0x000BB370 File Offset: 0x000B9570
		public static TableSchema.TableColumn IsTabViewColumn
		{
			get
			{
				return SysRole.Schema.Columns[12];
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06002E80 RID: 11904 RVA: 0x000BB394 File Offset: 0x000B9594
		public static TableSchema.TableColumn SParameterListColumn
		{
			get
			{
				return SysRole.Schema.Columns[13];
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x000BB3B8 File Offset: 0x000B95B8
		public static TableSchema.TableColumn IsMultiviewColumn
		{
			get
			{
				return SysRole.Schema.Columns[14];
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06002E82 RID: 11906 RVA: 0x000BB3DC File Offset: 0x000B95DC
		public static TableSchema.TableColumn BEnabledColumn
		{
			get
			{
				return SysRole.Schema.Columns[15];
			}
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x000BB400 File Offset: 0x000B9600
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x000BB418 File Offset: 0x000B9618
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x000BB430 File Offset: 0x000B9630
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x000BB438 File Offset: 0x000B9638
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x000BB441 File Offset: 0x000B9641
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x000BB44A File Offset: 0x000B964A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x000BB454 File Offset: 0x000B9654
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x000BB46C File Offset: 0x000B966C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x000BB484 File Offset: 0x000B9684
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x000BB49C File Offset: 0x000B969C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000BB4B4 File Offset: 0x000B96B4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000BB4CC File Offset: 0x000B96CC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x000BB4E3 File Offset: 0x000B96E3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x000BB4EB File Offset: 0x000B96EB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x000BB4F3 File Offset: 0x000B96F3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x000BB4FC File Offset: 0x000B96FC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x000BB514 File Offset: 0x000B9714
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x000BB52C File Offset: 0x000B972C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x000BB544 File Offset: 0x000B9744
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x000BB55B File Offset: 0x000B975B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x000BB568 File Offset: 0x000B9768
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x000BB580 File Offset: 0x000B9780
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x000BB598 File Offset: 0x000B9798
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x000BB5B0 File Offset: 0x000B97B0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x000BB5C8 File Offset: 0x000B97C8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x000BB5E0 File Offset: 0x000B97E0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x000BB5EC File Offset: 0x000B97EC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x000BB603 File Offset: 0x000B9803
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x000BB60C File Offset: 0x000B980C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002EA0 RID: 11936 RVA: 0x000BB618 File Offset: 0x000B9818
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x000BB62F File Offset: 0x000B982F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x000BB637 File Offset: 0x000B9837
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x000BB63F File Offset: 0x000B983F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x000BB648 File Offset: 0x000B9848
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x000BB65F File Offset: 0x000B985F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002EA6 RID: 11942 RVA: 0x000BB668 File Offset: 0x000B9868
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x000BB67F File Offset: 0x000B987F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x000BB688 File Offset: 0x000B9888
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x000BB6A0 File Offset: 0x000B98A0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x000BB6B8 File Offset: 0x000B98B8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200017D RID: 381
		public struct Columns
		{
			// Token: 0x04000875 RID: 2165
			public static string IRole = "iRole";

			// Token: 0x04000876 RID: 2166
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000877 RID: 2167
			public static string IParentRole = "iParentRole";

			// Token: 0x04000878 RID: 2168
			public static string SRoleName = "sRoleName";

			// Token: 0x04000879 RID: 2169
			public static string SEngRoleName = "sEngRoleName";

			// Token: 0x0400087A RID: 2170
			public static string IOrder = "iOrder";

			// Token: 0x0400087B RID: 2171
			public static string FkIFunctionID = "FK_iFunctionID";

			// Token: 0x0400087C RID: 2172
			public static string TDateCreated = "tDateCreated";

			// Token: 0x0400087D RID: 2173
			public static string SImgPath = "sImgPath";

			// Token: 0x0400087E RID: 2174
			public static string SDesc = "sDesc";

			// Token: 0x0400087F RID: 2175
			public static string SIconPath = "sIconPath";

			// Token: 0x04000880 RID: 2176
			public static string IntShortCutKey = "intShortCutKey";

			// Token: 0x04000881 RID: 2177
			public static string IsTabView = "isTabView";

			// Token: 0x04000882 RID: 2178
			public static string SParameterList = "sParameterList";

			// Token: 0x04000883 RID: 2179
			public static string IsMultiview = "isMultiview";

			// Token: 0x04000884 RID: 2180
			public static string BEnabled = "bEnabled";
		}
	}
}
