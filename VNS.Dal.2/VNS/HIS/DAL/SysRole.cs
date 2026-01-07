using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200020C RID: 524
	[Serializable]
	public class SysRole : ActiveRecord<SysRole>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600430E RID: 17166 RVA: 0x00113E28 File Offset: 0x00112028
		public SysRole()
		{
			SysRole.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600430F RID: 17167 RVA: 0x00113E47 File Offset: 0x00112047
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004310 RID: 17168 RVA: 0x00113E54 File Offset: 0x00112054
		public SysRole(bool useDatabaseDefaults)
		{
			SysRole.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004311 RID: 17169 RVA: 0x00113E86 File Offset: 0x00112086
		public SysRole(object keyID)
		{
			SysRole.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004312 RID: 17170 RVA: 0x00113EA6 File Offset: 0x001120A6
		public SysRole(string columnName, object columnValue)
		{
			SysRole.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004313 RID: 17171 RVA: 0x00113EC7 File Offset: 0x001120C7
		protected static void SetSQLProps()
		{
			SysRole.GetTableSchema();
		}

		// Token: 0x06004314 RID: 17172 RVA: 0x00113ED0 File Offset: 0x001120D0
		public static Query CreateQuery()
		{
			return new Query(SysRole.Schema);
		}

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x06004315 RID: 17173 RVA: 0x00113EEC File Offset: 0x001120EC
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

		// Token: 0x06004316 RID: 17174 RVA: 0x00113F18 File Offset: 0x00112118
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

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x06004317 RID: 17175 RVA: 0x00114744 File Offset: 0x00112944
		// (set) Token: 0x06004318 RID: 17176 RVA: 0x00114761 File Offset: 0x00112961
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

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x06004319 RID: 17177 RVA: 0x00114778 File Offset: 0x00112978
		// (set) Token: 0x0600431A RID: 17178 RVA: 0x00114795 File Offset: 0x00112995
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

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x0600431B RID: 17179 RVA: 0x001147A8 File Offset: 0x001129A8
		// (set) Token: 0x0600431C RID: 17180 RVA: 0x001147C5 File Offset: 0x001129C5
		[Bindable(true)]
		[XmlAttribute("IParentRole")]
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

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x0600431D RID: 17181 RVA: 0x001147DC File Offset: 0x001129DC
		// (set) Token: 0x0600431E RID: 17182 RVA: 0x001147F9 File Offset: 0x001129F9
		[Bindable(true)]
		[XmlAttribute("SRoleName")]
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

		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x0600431F RID: 17183 RVA: 0x0011480C File Offset: 0x00112A0C
		// (set) Token: 0x06004320 RID: 17184 RVA: 0x00114829 File Offset: 0x00112A29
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

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x06004321 RID: 17185 RVA: 0x0011483C File Offset: 0x00112A3C
		// (set) Token: 0x06004322 RID: 17186 RVA: 0x00114859 File Offset: 0x00112A59
		[XmlAttribute("IOrder")]
		[Bindable(true)]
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

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x06004323 RID: 17187 RVA: 0x00114870 File Offset: 0x00112A70
		// (set) Token: 0x06004324 RID: 17188 RVA: 0x0011488D File Offset: 0x00112A8D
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

		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x06004325 RID: 17189 RVA: 0x001148A4 File Offset: 0x00112AA4
		// (set) Token: 0x06004326 RID: 17190 RVA: 0x001148C1 File Offset: 0x00112AC1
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

		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x06004327 RID: 17191 RVA: 0x001148D8 File Offset: 0x00112AD8
		// (set) Token: 0x06004328 RID: 17192 RVA: 0x001148F5 File Offset: 0x00112AF5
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

		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x06004329 RID: 17193 RVA: 0x00114908 File Offset: 0x00112B08
		// (set) Token: 0x0600432A RID: 17194 RVA: 0x00114925 File Offset: 0x00112B25
		[XmlAttribute("SDesc")]
		[Bindable(true)]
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

		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x0600432B RID: 17195 RVA: 0x00114938 File Offset: 0x00112B38
		// (set) Token: 0x0600432C RID: 17196 RVA: 0x00114955 File Offset: 0x00112B55
		[XmlAttribute("SIconPath")]
		[Bindable(true)]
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

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x0600432D RID: 17197 RVA: 0x00114968 File Offset: 0x00112B68
		// (set) Token: 0x0600432E RID: 17198 RVA: 0x00114985 File Offset: 0x00112B85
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

		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x0600432F RID: 17199 RVA: 0x0011499C File Offset: 0x00112B9C
		// (set) Token: 0x06004330 RID: 17200 RVA: 0x001149B9 File Offset: 0x00112BB9
		[Bindable(true)]
		[XmlAttribute("IsTabView")]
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

		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x06004331 RID: 17201 RVA: 0x001149D0 File Offset: 0x00112BD0
		// (set) Token: 0x06004332 RID: 17202 RVA: 0x001149ED File Offset: 0x00112BED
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

		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x06004333 RID: 17203 RVA: 0x00114A00 File Offset: 0x00112C00
		// (set) Token: 0x06004334 RID: 17204 RVA: 0x00114A1D File Offset: 0x00112C1D
		[Bindable(true)]
		[XmlAttribute("IsMultiview")]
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

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x06004335 RID: 17205 RVA: 0x00114A34 File Offset: 0x00112C34
		// (set) Token: 0x06004336 RID: 17206 RVA: 0x00114A51 File Offset: 0x00112C51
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

		// Token: 0x06004337 RID: 17207 RVA: 0x00114A68 File Offset: 0x00112C68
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

		// Token: 0x06004338 RID: 17208 RVA: 0x00114B40 File Offset: 0x00112D40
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

		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x06004339 RID: 17209 RVA: 0x00114C28 File Offset: 0x00112E28
		public static TableSchema.TableColumn IRoleColumn
		{
			get
			{
				return SysRole.Schema.Columns[0];
			}
		}

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x0600433A RID: 17210 RVA: 0x00114C4C File Offset: 0x00112E4C
		public static TableSchema.TableColumn FpSBranchIDColumn
		{
			get
			{
				return SysRole.Schema.Columns[1];
			}
		}

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x0600433B RID: 17211 RVA: 0x00114C70 File Offset: 0x00112E70
		public static TableSchema.TableColumn IParentRoleColumn
		{
			get
			{
				return SysRole.Schema.Columns[2];
			}
		}

		// Token: 0x17001772 RID: 6002
		// (get) Token: 0x0600433C RID: 17212 RVA: 0x00114C94 File Offset: 0x00112E94
		public static TableSchema.TableColumn SRoleNameColumn
		{
			get
			{
				return SysRole.Schema.Columns[3];
			}
		}

		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x0600433D RID: 17213 RVA: 0x00114CB8 File Offset: 0x00112EB8
		public static TableSchema.TableColumn SEngRoleNameColumn
		{
			get
			{
				return SysRole.Schema.Columns[4];
			}
		}

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x0600433E RID: 17214 RVA: 0x00114CDC File Offset: 0x00112EDC
		public static TableSchema.TableColumn IOrderColumn
		{
			get
			{
				return SysRole.Schema.Columns[5];
			}
		}

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x0600433F RID: 17215 RVA: 0x00114D00 File Offset: 0x00112F00
		public static TableSchema.TableColumn FkIFunctionIDColumn
		{
			get
			{
				return SysRole.Schema.Columns[6];
			}
		}

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x06004340 RID: 17216 RVA: 0x00114D24 File Offset: 0x00112F24
		public static TableSchema.TableColumn TDateCreatedColumn
		{
			get
			{
				return SysRole.Schema.Columns[7];
			}
		}

		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x06004341 RID: 17217 RVA: 0x00114D48 File Offset: 0x00112F48
		public static TableSchema.TableColumn SImgPathColumn
		{
			get
			{
				return SysRole.Schema.Columns[8];
			}
		}

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x06004342 RID: 17218 RVA: 0x00114D6C File Offset: 0x00112F6C
		public static TableSchema.TableColumn SDescColumn
		{
			get
			{
				return SysRole.Schema.Columns[9];
			}
		}

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x06004343 RID: 17219 RVA: 0x00114D90 File Offset: 0x00112F90
		public static TableSchema.TableColumn SIconPathColumn
		{
			get
			{
				return SysRole.Schema.Columns[10];
			}
		}

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x06004344 RID: 17220 RVA: 0x00114DB4 File Offset: 0x00112FB4
		public static TableSchema.TableColumn IntShortCutKeyColumn
		{
			get
			{
				return SysRole.Schema.Columns[11];
			}
		}

		// Token: 0x1700177B RID: 6011
		// (get) Token: 0x06004345 RID: 17221 RVA: 0x00114DD8 File Offset: 0x00112FD8
		public static TableSchema.TableColumn IsTabViewColumn
		{
			get
			{
				return SysRole.Schema.Columns[12];
			}
		}

		// Token: 0x1700177C RID: 6012
		// (get) Token: 0x06004346 RID: 17222 RVA: 0x00114DFC File Offset: 0x00112FFC
		public static TableSchema.TableColumn SParameterListColumn
		{
			get
			{
				return SysRole.Schema.Columns[13];
			}
		}

		// Token: 0x1700177D RID: 6013
		// (get) Token: 0x06004347 RID: 17223 RVA: 0x00114E20 File Offset: 0x00113020
		public static TableSchema.TableColumn IsMultiviewColumn
		{
			get
			{
				return SysRole.Schema.Columns[14];
			}
		}

		// Token: 0x1700177E RID: 6014
		// (get) Token: 0x06004348 RID: 17224 RVA: 0x00114E44 File Offset: 0x00113044
		public static TableSchema.TableColumn BEnabledColumn
		{
			get
			{
				return SysRole.Schema.Columns[15];
			}
		}

		// Token: 0x06004349 RID: 17225 RVA: 0x00114E68 File Offset: 0x00113068
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600434A RID: 17226 RVA: 0x00114E80 File Offset: 0x00113080
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600434B RID: 17227 RVA: 0x00114E98 File Offset: 0x00113098
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600434C RID: 17228 RVA: 0x00114EA0 File Offset: 0x001130A0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600434D RID: 17229 RVA: 0x00114EA9 File Offset: 0x001130A9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600434E RID: 17230 RVA: 0x00114EB2 File Offset: 0x001130B2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600434F RID: 17231 RVA: 0x00114EBC File Offset: 0x001130BC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004350 RID: 17232 RVA: 0x00114ED4 File Offset: 0x001130D4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004351 RID: 17233 RVA: 0x00114EEC File Offset: 0x001130EC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004352 RID: 17234 RVA: 0x00114F04 File Offset: 0x00113104
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004353 RID: 17235 RVA: 0x00114F1C File Offset: 0x0011311C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004354 RID: 17236 RVA: 0x00114F34 File Offset: 0x00113134
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004355 RID: 17237 RVA: 0x00114F4B File Offset: 0x0011314B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004356 RID: 17238 RVA: 0x00114F53 File Offset: 0x00113153
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004357 RID: 17239 RVA: 0x00114F5B File Offset: 0x0011315B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x00114F64 File Offset: 0x00113164
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004359 RID: 17241 RVA: 0x00114F7C File Offset: 0x0011317C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600435A RID: 17242 RVA: 0x00114F94 File Offset: 0x00113194
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600435B RID: 17243 RVA: 0x00114FAC File Offset: 0x001131AC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600435C RID: 17244 RVA: 0x00114FC3 File Offset: 0x001131C3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600435D RID: 17245 RVA: 0x00114FD0 File Offset: 0x001131D0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600435E RID: 17246 RVA: 0x00114FE8 File Offset: 0x001131E8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600435F RID: 17247 RVA: 0x00115000 File Offset: 0x00113200
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004360 RID: 17248 RVA: 0x00115018 File Offset: 0x00113218
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x00115030 File Offset: 0x00113230
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004362 RID: 17250 RVA: 0x00115048 File Offset: 0x00113248
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004363 RID: 17251 RVA: 0x00115054 File Offset: 0x00113254
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004364 RID: 17252 RVA: 0x0011506B File Offset: 0x0011326B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004365 RID: 17253 RVA: 0x00115074 File Offset: 0x00113274
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004366 RID: 17254 RVA: 0x00115080 File Offset: 0x00113280
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004367 RID: 17255 RVA: 0x00115097 File Offset: 0x00113297
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004368 RID: 17256 RVA: 0x0011509F File Offset: 0x0011329F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004369 RID: 17257 RVA: 0x001150A7 File Offset: 0x001132A7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600436A RID: 17258 RVA: 0x001150B0 File Offset: 0x001132B0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600436B RID: 17259 RVA: 0x001150C7 File Offset: 0x001132C7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x001150D0 File Offset: 0x001132D0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600436D RID: 17261 RVA: 0x001150E7 File Offset: 0x001132E7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600436E RID: 17262 RVA: 0x001150F0 File Offset: 0x001132F0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x00115108 File Offset: 0x00113308
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004370 RID: 17264 RVA: 0x00115120 File Offset: 0x00113320
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200020D RID: 525
		public struct Columns
		{
			// Token: 0x04000CAC RID: 3244
			public static string IRole = "iRole";

			// Token: 0x04000CAD RID: 3245
			public static string FpSBranchID = "FP_sBranchID";

			// Token: 0x04000CAE RID: 3246
			public static string IParentRole = "iParentRole";

			// Token: 0x04000CAF RID: 3247
			public static string SRoleName = "sRoleName";

			// Token: 0x04000CB0 RID: 3248
			public static string SEngRoleName = "sEngRoleName";

			// Token: 0x04000CB1 RID: 3249
			public static string IOrder = "iOrder";

			// Token: 0x04000CB2 RID: 3250
			public static string FkIFunctionID = "FK_iFunctionID";

			// Token: 0x04000CB3 RID: 3251
			public static string TDateCreated = "tDateCreated";

			// Token: 0x04000CB4 RID: 3252
			public static string SImgPath = "sImgPath";

			// Token: 0x04000CB5 RID: 3253
			public static string SDesc = "sDesc";

			// Token: 0x04000CB6 RID: 3254
			public static string SIconPath = "sIconPath";

			// Token: 0x04000CB7 RID: 3255
			public static string IntShortCutKey = "intShortCutKey";

			// Token: 0x04000CB8 RID: 3256
			public static string IsTabView = "isTabView";

			// Token: 0x04000CB9 RID: 3257
			public static string SParameterList = "sParameterList";

			// Token: 0x04000CBA RID: 3258
			public static string IsMultiview = "isMultiview";

			// Token: 0x04000CBB RID: 3259
			public static string BEnabled = "bEnabled";
		}
	}
}
