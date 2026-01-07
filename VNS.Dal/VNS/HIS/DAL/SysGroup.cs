using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015C RID: 348
	[Serializable]
	public class SysGroup : ActiveRecord<SysGroup>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002B7B RID: 11131 RVA: 0x000B2180 File Offset: 0x000B0380
		public SysGroup()
		{
			SysGroup.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000B219F File Offset: 0x000B039F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000B21AC File Offset: 0x000B03AC
		public SysGroup(bool useDatabaseDefaults)
		{
			SysGroup.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000B21DE File Offset: 0x000B03DE
		public SysGroup(object keyID)
		{
			SysGroup.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000B21FE File Offset: 0x000B03FE
		public SysGroup(string columnName, object columnValue)
		{
			SysGroup.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000B221F File Offset: 0x000B041F
		protected static void SetSQLProps()
		{
			SysGroup.GetTableSchema();
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x000B2228 File Offset: 0x000B0428
		public static Query CreateQuery()
		{
			return new Query(SysGroup.Schema);
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x000B2244 File Offset: 0x000B0444
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysGroup>.BaseSchema == null)
				{
					SysGroup.SetSQLProps();
				}
				return RecordBase<SysGroup>.BaseSchema;
			}
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x000B2270 File Offset: 0x000B0470
		private static void GetTableSchema()
		{
			if (!RecordBase<SysGroup>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Groups", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "BranchID";
				tableColumn.DataType = DbType.AnsiString;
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
				tableColumn2.ColumnName = "GroupID";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = true;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "GroupName";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 100;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "IsAdmin";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "((0))";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "Desc";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 255;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "(' ')";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				RecordBase<SysGroup>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Groups", table);
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x000B2530 File Offset: 0x000B0730
		// (set) Token: 0x06002B85 RID: 11141 RVA: 0x000B254D File Offset: 0x000B074D
		[XmlAttribute("BranchID")]
		[Bindable(true)]
		public string BranchID
		{
			get
			{
				return base.GetColumnValue<string>(SysGroup.Columns.BranchID);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.BranchID, value);
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06002B86 RID: 11142 RVA: 0x000B2560 File Offset: 0x000B0760
		// (set) Token: 0x06002B87 RID: 11143 RVA: 0x000B257D File Offset: 0x000B077D
		[Bindable(true)]
		[XmlAttribute("GroupID")]
		public int GroupID
		{
			get
			{
				return base.GetColumnValue<int>(SysGroup.Columns.GroupID);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.GroupID, value);
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x000B2594 File Offset: 0x000B0794
		// (set) Token: 0x06002B89 RID: 11145 RVA: 0x000B25B1 File Offset: 0x000B07B1
		[XmlAttribute("GroupName")]
		[Bindable(true)]
		public string GroupName
		{
			get
			{
				return base.GetColumnValue<string>(SysGroup.Columns.GroupName);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.GroupName, value);
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x000B25C4 File Offset: 0x000B07C4
		// (set) Token: 0x06002B8B RID: 11147 RVA: 0x000B25E1 File Offset: 0x000B07E1
		[Bindable(true)]
		[XmlAttribute("IsAdmin")]
		public short IsAdmin
		{
			get
			{
				return base.GetColumnValue<short>(SysGroup.Columns.IsAdmin);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.IsAdmin, value);
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06002B8C RID: 11148 RVA: 0x000B25F8 File Offset: 0x000B07F8
		// (set) Token: 0x06002B8D RID: 11149 RVA: 0x000B2615 File Offset: 0x000B0815
		[XmlAttribute("Desc")]
		[Bindable(true)]
		public string Desc
		{
			get
			{
				return base.GetColumnValue<string>(SysGroup.Columns.Desc);
			}
			set
			{
				base.SetColumnValue(SysGroup.Columns.Desc, value);
			}
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x000B2628 File Offset: 0x000B0828
		public static void Insert(string varBranchID, string varGroupName, short varIsAdmin, string varDesc)
		{
			SysGroup sysGroup = new SysGroup();
			sysGroup.BranchID = varBranchID;
			sysGroup.GroupName = varGroupName;
			sysGroup.IsAdmin = varIsAdmin;
			sysGroup.Desc = varDesc;
			if (HttpContext.Current != null)
			{
				sysGroup.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroup.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x000B269C File Offset: 0x000B089C
		public static void Update(string varBranchID, int varGroupID, string varGroupName, short varIsAdmin, string varDesc)
		{
			SysGroup sysGroup = new SysGroup();
			sysGroup.BranchID = varBranchID;
			sysGroup.GroupID = varGroupID;
			sysGroup.GroupName = varGroupName;
			sysGroup.IsAdmin = varIsAdmin;
			sysGroup.Desc = varDesc;
			sysGroup.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysGroup.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysGroup.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06002B90 RID: 11152 RVA: 0x000B2720 File Offset: 0x000B0920
		public static TableSchema.TableColumn BranchIDColumn
		{
			get
			{
				return SysGroup.Schema.Columns[0];
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x000B2744 File Offset: 0x000B0944
		public static TableSchema.TableColumn GroupIDColumn
		{
			get
			{
				return SysGroup.Schema.Columns[1];
			}
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06002B92 RID: 11154 RVA: 0x000B2768 File Offset: 0x000B0968
		public static TableSchema.TableColumn GroupNameColumn
		{
			get
			{
				return SysGroup.Schema.Columns[2];
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x000B278C File Offset: 0x000B098C
		public static TableSchema.TableColumn IsAdminColumn
		{
			get
			{
				return SysGroup.Schema.Columns[3];
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06002B94 RID: 11156 RVA: 0x000B27B0 File Offset: 0x000B09B0
		public static TableSchema.TableColumn DescColumn
		{
			get
			{
				return SysGroup.Schema.Columns[4];
			}
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x000B27D4 File Offset: 0x000B09D4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x000B27EC File Offset: 0x000B09EC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x000B2804 File Offset: 0x000B0A04
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x000B280C File Offset: 0x000B0A0C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000B2815 File Offset: 0x000B0A15
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000B281E File Offset: 0x000B0A1E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x000B2828 File Offset: 0x000B0A28
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x000B2840 File Offset: 0x000B0A40
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x000B2858 File Offset: 0x000B0A58
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x000B2870 File Offset: 0x000B0A70
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x000B2888 File Offset: 0x000B0A88
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x000B28A0 File Offset: 0x000B0AA0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x000B28B7 File Offset: 0x000B0AB7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x000B28BF File Offset: 0x000B0ABF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x000B28C7 File Offset: 0x000B0AC7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x000B28D0 File Offset: 0x000B0AD0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x000B28E8 File Offset: 0x000B0AE8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x000B2900 File Offset: 0x000B0B00
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x000B2918 File Offset: 0x000B0B18
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x000B292F File Offset: 0x000B0B2F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000B293C File Offset: 0x000B0B3C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000B2954 File Offset: 0x000B0B54
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000B296C File Offset: 0x000B0B6C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000B2984 File Offset: 0x000B0B84
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x000B299C File Offset: 0x000B0B9C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x000B29B4 File Offset: 0x000B0BB4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x000B29C0 File Offset: 0x000B0BC0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000B29D7 File Offset: 0x000B0BD7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000B29E0 File Offset: 0x000B0BE0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x000B29EC File Offset: 0x000B0BEC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x000B2A03 File Offset: 0x000B0C03
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x000B2A0B File Offset: 0x000B0C0B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000B2A13 File Offset: 0x000B0C13
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x000B2A1C File Offset: 0x000B0C1C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000B2A33 File Offset: 0x000B0C33
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x000B2A3C File Offset: 0x000B0C3C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x000B2A53 File Offset: 0x000B0C53
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x000B2A5C File Offset: 0x000B0C5C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x000B2A74 File Offset: 0x000B0C74
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x000B2A8C File Offset: 0x000B0C8C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200015D RID: 349
		public struct Columns
		{
			// Token: 0x0400081F RID: 2079
			public static string BranchID = "BranchID";

			// Token: 0x04000820 RID: 2080
			public static string GroupID = "GroupID";

			// Token: 0x04000821 RID: 2081
			public static string GroupName = "GroupName";

			// Token: 0x04000822 RID: 2082
			public static string IsAdmin = "IsAdmin";

			// Token: 0x04000823 RID: 2083
			public static string Desc = "Desc";
		}
	}
}
