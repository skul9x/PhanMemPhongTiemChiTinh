using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000214 RID: 532
	[Serializable]
	public class SysScreen : ActiveRecord<SysScreen>, IActiveRecord, IRecordBase
	{
		// Token: 0x060043CA RID: 17354 RVA: 0x001161B8 File Offset: 0x001143B8
		public SysScreen()
		{
			SysScreen.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060043CB RID: 17355 RVA: 0x001161D7 File Offset: 0x001143D7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060043CC RID: 17356 RVA: 0x001161E4 File Offset: 0x001143E4
		public SysScreen(bool useDatabaseDefaults)
		{
			SysScreen.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060043CD RID: 17357 RVA: 0x00116216 File Offset: 0x00114416
		public SysScreen(object keyID)
		{
			SysScreen.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060043CE RID: 17358 RVA: 0x00116236 File Offset: 0x00114436
		public SysScreen(string columnName, object columnValue)
		{
			SysScreen.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060043CF RID: 17359 RVA: 0x00116257 File Offset: 0x00114457
		protected static void SetSQLProps()
		{
			SysScreen.GetTableSchema();
		}

		// Token: 0x060043D0 RID: 17360 RVA: 0x00116260 File Offset: 0x00114460
		public static Query CreateQuery()
		{
			return new Query(SysScreen.Schema);
		}

		// Token: 0x1700178A RID: 6026
		// (get) Token: 0x060043D1 RID: 17361 RVA: 0x0011627C File Offset: 0x0011447C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysScreen>.BaseSchema == null)
				{
					SysScreen.SetSQLProps();
				}
				return RecordBase<SysScreen>.BaseSchema;
			}
		}

		// Token: 0x060043D2 RID: 17362 RVA: 0x001162A8 File Offset: 0x001144A8
		private static void GetTableSchema()
		{
			if (!RecordBase<SysScreen>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_Screen", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ID";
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
				tableColumn2.ColumnName = "Role_ID";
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
				tableColumn3.ColumnName = "User_ID";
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
				tableColumn4.ColumnName = "CreatedDate";
				tableColumn4.DataType = DbType.DateTime;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<SysScreen>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_Screen", table);
			}
		}

		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x060043D3 RID: 17363 RVA: 0x001164E8 File Offset: 0x001146E8
		// (set) Token: 0x060043D4 RID: 17364 RVA: 0x00116505 File Offset: 0x00114705
		[XmlAttribute("Id")]
		[Bindable(true)]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(SysScreen.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysScreen.Columns.Id, value);
			}
		}

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x060043D5 RID: 17365 RVA: 0x0011651C File Offset: 0x0011471C
		// (set) Token: 0x060043D6 RID: 17366 RVA: 0x00116539 File Offset: 0x00114739
		[Bindable(true)]
		[XmlAttribute("RoleId")]
		public int? RoleId
		{
			get
			{
				return base.GetColumnValue<int?>(SysScreen.Columns.RoleId);
			}
			set
			{
				base.SetColumnValue(SysScreen.Columns.RoleId, value);
			}
		}

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x060043D7 RID: 17367 RVA: 0x00116550 File Offset: 0x00114750
		// (set) Token: 0x060043D8 RID: 17368 RVA: 0x0011656D File Offset: 0x0011476D
		[XmlAttribute("UserId")]
		[Bindable(true)]
		public string UserId
		{
			get
			{
				return base.GetColumnValue<string>(SysScreen.Columns.UserId);
			}
			set
			{
				base.SetColumnValue(SysScreen.Columns.UserId, value);
			}
		}

		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x060043D9 RID: 17369 RVA: 0x00116580 File Offset: 0x00114780
		// (set) Token: 0x060043DA RID: 17370 RVA: 0x0011659D File Offset: 0x0011479D
		[Bindable(true)]
		[XmlAttribute("CreatedDate")]
		public DateTime? CreatedDate
		{
			get
			{
				return base.GetColumnValue<DateTime?>(SysScreen.Columns.CreatedDate);
			}
			set
			{
				base.SetColumnValue(SysScreen.Columns.CreatedDate, value);
			}
		}

		// Token: 0x060043DB RID: 17371 RVA: 0x001165B4 File Offset: 0x001147B4
		public static void Insert(int? varRoleId, string varUserId, DateTime? varCreatedDate)
		{
			SysScreen sysScreen = new SysScreen();
			sysScreen.RoleId = varRoleId;
			sysScreen.UserId = varUserId;
			sysScreen.CreatedDate = varCreatedDate;
			if (HttpContext.Current != null)
			{
				sysScreen.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysScreen.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060043DC RID: 17372 RVA: 0x00116620 File Offset: 0x00114820
		public static void Update(int varId, int? varRoleId, string varUserId, DateTime? varCreatedDate)
		{
			SysScreen sysScreen = new SysScreen();
			sysScreen.Id = varId;
			sysScreen.RoleId = varRoleId;
			sysScreen.UserId = varUserId;
			sysScreen.CreatedDate = varCreatedDate;
			sysScreen.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysScreen.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysScreen.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x060043DD RID: 17373 RVA: 0x0011669C File Offset: 0x0011489C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysScreen.Schema.Columns[0];
			}
		}

		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x060043DE RID: 17374 RVA: 0x001166C0 File Offset: 0x001148C0
		public static TableSchema.TableColumn RoleIdColumn
		{
			get
			{
				return SysScreen.Schema.Columns[1];
			}
		}

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x060043DF RID: 17375 RVA: 0x001166E4 File Offset: 0x001148E4
		public static TableSchema.TableColumn UserIdColumn
		{
			get
			{
				return SysScreen.Schema.Columns[2];
			}
		}

		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x060043E0 RID: 17376 RVA: 0x00116708 File Offset: 0x00114908
		public static TableSchema.TableColumn CreatedDateColumn
		{
			get
			{
				return SysScreen.Schema.Columns[3];
			}
		}

		// Token: 0x060043E1 RID: 17377 RVA: 0x0011672C File Offset: 0x0011492C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060043E2 RID: 17378 RVA: 0x00116744 File Offset: 0x00114944
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x0011675C File Offset: 0x0011495C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x00116764 File Offset: 0x00114964
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x0011676D File Offset: 0x0011496D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060043E6 RID: 17382 RVA: 0x00116776 File Offset: 0x00114976
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060043E7 RID: 17383 RVA: 0x00116780 File Offset: 0x00114980
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060043E8 RID: 17384 RVA: 0x00116798 File Offset: 0x00114998
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060043E9 RID: 17385 RVA: 0x001167B0 File Offset: 0x001149B0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060043EA RID: 17386 RVA: 0x001167C8 File Offset: 0x001149C8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060043EB RID: 17387 RVA: 0x001167E0 File Offset: 0x001149E0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060043EC RID: 17388 RVA: 0x001167F8 File Offset: 0x001149F8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060043ED RID: 17389 RVA: 0x0011680F File Offset: 0x00114A0F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x00116817 File Offset: 0x00114A17
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060043EF RID: 17391 RVA: 0x0011681F File Offset: 0x00114A1F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060043F0 RID: 17392 RVA: 0x00116828 File Offset: 0x00114A28
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060043F1 RID: 17393 RVA: 0x00116840 File Offset: 0x00114A40
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060043F2 RID: 17394 RVA: 0x00116858 File Offset: 0x00114A58
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060043F3 RID: 17395 RVA: 0x00116870 File Offset: 0x00114A70
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060043F4 RID: 17396 RVA: 0x00116887 File Offset: 0x00114A87
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060043F5 RID: 17397 RVA: 0x00116894 File Offset: 0x00114A94
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060043F6 RID: 17398 RVA: 0x001168AC File Offset: 0x00114AAC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060043F7 RID: 17399 RVA: 0x001168C4 File Offset: 0x00114AC4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060043F8 RID: 17400 RVA: 0x001168DC File Offset: 0x00114ADC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060043F9 RID: 17401 RVA: 0x001168F4 File Offset: 0x00114AF4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060043FA RID: 17402 RVA: 0x0011690C File Offset: 0x00114B0C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060043FB RID: 17403 RVA: 0x00116918 File Offset: 0x00114B18
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060043FC RID: 17404 RVA: 0x0011692F File Offset: 0x00114B2F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060043FD RID: 17405 RVA: 0x00116938 File Offset: 0x00114B38
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060043FE RID: 17406 RVA: 0x00116944 File Offset: 0x00114B44
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060043FF RID: 17407 RVA: 0x0011695B File Offset: 0x00114B5B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004400 RID: 17408 RVA: 0x00116963 File Offset: 0x00114B63
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004401 RID: 17409 RVA: 0x0011696B File Offset: 0x00114B6B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004402 RID: 17410 RVA: 0x00116974 File Offset: 0x00114B74
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004403 RID: 17411 RVA: 0x0011698B File Offset: 0x00114B8B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004404 RID: 17412 RVA: 0x00116994 File Offset: 0x00114B94
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004405 RID: 17413 RVA: 0x001169AB File Offset: 0x00114BAB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004406 RID: 17414 RVA: 0x001169B4 File Offset: 0x00114BB4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004407 RID: 17415 RVA: 0x001169CC File Offset: 0x00114BCC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004408 RID: 17416 RVA: 0x001169E4 File Offset: 0x00114BE4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000215 RID: 533
		public struct Columns
		{
			// Token: 0x04000CC4 RID: 3268
			public static string Id = "ID";

			// Token: 0x04000CC5 RID: 3269
			public static string RoleId = "Role_ID";

			// Token: 0x04000CC6 RID: 3270
			public static string UserId = "User_ID";

			// Token: 0x04000CC7 RID: 3271
			public static string CreatedDate = "CreatedDate";
		}
	}
}
