using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000238 RID: 568
	[Serializable]
	public class SysWebServicePath : ActiveRecord<SysWebServicePath>, IActiveRecord, IRecordBase
	{
		// Token: 0x060046CF RID: 18127 RVA: 0x0011E8FC File Offset: 0x0011CAFC
		public SysWebServicePath()
		{
			SysWebServicePath.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060046D0 RID: 18128 RVA: 0x0011E91B File Offset: 0x0011CB1B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060046D1 RID: 18129 RVA: 0x0011E928 File Offset: 0x0011CB28
		public SysWebServicePath(bool useDatabaseDefaults)
		{
			SysWebServicePath.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060046D2 RID: 18130 RVA: 0x0011E95A File Offset: 0x0011CB5A
		public SysWebServicePath(object keyID)
		{
			SysWebServicePath.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060046D3 RID: 18131 RVA: 0x0011E97A File Offset: 0x0011CB7A
		public SysWebServicePath(string columnName, object columnValue)
		{
			SysWebServicePath.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060046D4 RID: 18132 RVA: 0x0011E99B File Offset: 0x0011CB9B
		protected static void SetSQLProps()
		{
			SysWebServicePath.GetTableSchema();
		}

		// Token: 0x060046D5 RID: 18133 RVA: 0x0011E9A4 File Offset: 0x0011CBA4
		public static Query CreateQuery()
		{
			return new Query(SysWebServicePath.Schema);
		}

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x060046D6 RID: 18134 RVA: 0x0011E9C0 File Offset: 0x0011CBC0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysWebServicePath>.BaseSchema == null)
				{
					SysWebServicePath.SetSQLProps();
				}
				return RecordBase<SysWebServicePath>.BaseSchema;
			}
		}

		// Token: 0x060046D7 RID: 18135 RVA: 0x0011E9EC File Offset: 0x0011CBEC
		private static void GetTableSchema()
		{
			if (!RecordBase<SysWebServicePath>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_WebServicePath", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "WebPath_Code";
				tableColumn.DataType = DbType.AnsiString;
				tableColumn.MaxLength = 30;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "Ma_CoSo";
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
				tableColumn3.ColumnName = "WebPath_Name";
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
				RecordBase<SysWebServicePath>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_WebServicePath", table);
			}
		}

		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x060046D8 RID: 18136 RVA: 0x0011EBB0 File Offset: 0x0011CDB0
		// (set) Token: 0x060046D9 RID: 18137 RVA: 0x0011EBCD File Offset: 0x0011CDCD
		[XmlAttribute("WebPathCode")]
		[Bindable(true)]
		public string WebPathCode
		{
			get
			{
				return base.GetColumnValue<string>(SysWebServicePath.Columns.WebPathCode);
			}
			set
			{
				base.SetColumnValue(SysWebServicePath.Columns.WebPathCode, value);
			}
		}

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x060046DA RID: 18138 RVA: 0x0011EBE0 File Offset: 0x0011CDE0
		// (set) Token: 0x060046DB RID: 18139 RVA: 0x0011EBFD File Offset: 0x0011CDFD
		[Bindable(true)]
		[XmlAttribute("MaCoSo")]
		public string MaCoSo
		{
			get
			{
				return base.GetColumnValue<string>(SysWebServicePath.Columns.MaCoSo);
			}
			set
			{
				base.SetColumnValue(SysWebServicePath.Columns.MaCoSo, value);
			}
		}

		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x060046DC RID: 18140 RVA: 0x0011EC10 File Offset: 0x0011CE10
		// (set) Token: 0x060046DD RID: 18141 RVA: 0x0011EC2D File Offset: 0x0011CE2D
		[Bindable(true)]
		[XmlAttribute("WebPathName")]
		public string WebPathName
		{
			get
			{
				return base.GetColumnValue<string>(SysWebServicePath.Columns.WebPathName);
			}
			set
			{
				base.SetColumnValue(SysWebServicePath.Columns.WebPathName, value);
			}
		}

		// Token: 0x060046DE RID: 18142 RVA: 0x0011EC40 File Offset: 0x0011CE40
		public static void Insert(string varWebPathCode, string varMaCoSo, string varWebPathName)
		{
			SysWebServicePath sysWebServicePath = new SysWebServicePath();
			sysWebServicePath.WebPathCode = varWebPathCode;
			sysWebServicePath.MaCoSo = varMaCoSo;
			sysWebServicePath.WebPathName = varWebPathName;
			if (HttpContext.Current != null)
			{
				sysWebServicePath.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysWebServicePath.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060046DF RID: 18143 RVA: 0x0011ECAC File Offset: 0x0011CEAC
		public static void Update(string varWebPathCode, string varMaCoSo, string varWebPathName)
		{
			SysWebServicePath sysWebServicePath = new SysWebServicePath();
			sysWebServicePath.WebPathCode = varWebPathCode;
			sysWebServicePath.MaCoSo = varMaCoSo;
			sysWebServicePath.WebPathName = varWebPathName;
			sysWebServicePath.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysWebServicePath.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysWebServicePath.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x060046E0 RID: 18144 RVA: 0x0011ED20 File Offset: 0x0011CF20
		public static TableSchema.TableColumn WebPathCodeColumn
		{
			get
			{
				return SysWebServicePath.Schema.Columns[0];
			}
		}

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x060046E1 RID: 18145 RVA: 0x0011ED44 File Offset: 0x0011CF44
		public static TableSchema.TableColumn MaCoSoColumn
		{
			get
			{
				return SysWebServicePath.Schema.Columns[1];
			}
		}

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x060046E2 RID: 18146 RVA: 0x0011ED68 File Offset: 0x0011CF68
		public static TableSchema.TableColumn WebPathNameColumn
		{
			get
			{
				return SysWebServicePath.Schema.Columns[2];
			}
		}

		// Token: 0x060046E3 RID: 18147 RVA: 0x0011ED8C File Offset: 0x0011CF8C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060046E4 RID: 18148 RVA: 0x0011EDA4 File Offset: 0x0011CFA4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060046E5 RID: 18149 RVA: 0x0011EDBC File Offset: 0x0011CFBC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060046E6 RID: 18150 RVA: 0x0011EDC4 File Offset: 0x0011CFC4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060046E7 RID: 18151 RVA: 0x0011EDCD File Offset: 0x0011CFCD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060046E8 RID: 18152 RVA: 0x0011EDD6 File Offset: 0x0011CFD6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060046E9 RID: 18153 RVA: 0x0011EDE0 File Offset: 0x0011CFE0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060046EA RID: 18154 RVA: 0x0011EDF8 File Offset: 0x0011CFF8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x0011EE10 File Offset: 0x0011D010
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x0011EE28 File Offset: 0x0011D028
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x0011EE40 File Offset: 0x0011D040
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060046EE RID: 18158 RVA: 0x0011EE58 File Offset: 0x0011D058
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060046EF RID: 18159 RVA: 0x0011EE6F File Offset: 0x0011D06F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060046F0 RID: 18160 RVA: 0x0011EE77 File Offset: 0x0011D077
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060046F1 RID: 18161 RVA: 0x0011EE7F File Offset: 0x0011D07F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060046F2 RID: 18162 RVA: 0x0011EE88 File Offset: 0x0011D088
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060046F3 RID: 18163 RVA: 0x0011EEA0 File Offset: 0x0011D0A0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060046F4 RID: 18164 RVA: 0x0011EEB8 File Offset: 0x0011D0B8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060046F5 RID: 18165 RVA: 0x0011EED0 File Offset: 0x0011D0D0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060046F6 RID: 18166 RVA: 0x0011EEE7 File Offset: 0x0011D0E7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060046F7 RID: 18167 RVA: 0x0011EEF4 File Offset: 0x0011D0F4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060046F8 RID: 18168 RVA: 0x0011EF0C File Offset: 0x0011D10C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060046F9 RID: 18169 RVA: 0x0011EF24 File Offset: 0x0011D124
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060046FA RID: 18170 RVA: 0x0011EF3C File Offset: 0x0011D13C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060046FB RID: 18171 RVA: 0x0011EF54 File Offset: 0x0011D154
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x0011EF6C File Offset: 0x0011D16C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060046FD RID: 18173 RVA: 0x0011EF78 File Offset: 0x0011D178
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060046FE RID: 18174 RVA: 0x0011EF8F File Offset: 0x0011D18F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060046FF RID: 18175 RVA: 0x0011EF98 File Offset: 0x0011D198
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004700 RID: 18176 RVA: 0x0011EFA4 File Offset: 0x0011D1A4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004701 RID: 18177 RVA: 0x0011EFBB File Offset: 0x0011D1BB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004702 RID: 18178 RVA: 0x0011EFC3 File Offset: 0x0011D1C3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004703 RID: 18179 RVA: 0x0011EFCB File Offset: 0x0011D1CB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004704 RID: 18180 RVA: 0x0011EFD4 File Offset: 0x0011D1D4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004705 RID: 18181 RVA: 0x0011EFEB File Offset: 0x0011D1EB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x0011EFF4 File Offset: 0x0011D1F4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004707 RID: 18183 RVA: 0x0011F00B File Offset: 0x0011D20B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004708 RID: 18184 RVA: 0x0011F014 File Offset: 0x0011D214
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004709 RID: 18185 RVA: 0x0011F02C File Offset: 0x0011D22C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600470A RID: 18186 RVA: 0x0011F044 File Offset: 0x0011D244
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000239 RID: 569
		public struct Columns
		{
			// Token: 0x04000D1A RID: 3354
			public static string WebPathCode = "WebPath_Code";

			// Token: 0x04000D1B RID: 3355
			public static string MaCoSo = "Ma_CoSo";

			// Token: 0x04000D1C RID: 3356
			public static string WebPathName = "WebPath_Name";
		}
	}
}
