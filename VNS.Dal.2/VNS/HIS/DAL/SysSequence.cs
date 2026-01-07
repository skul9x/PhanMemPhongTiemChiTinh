using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000218 RID: 536
	[Serializable]
	public class SysSequence : ActiveRecord<SysSequence>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004415 RID: 17429 RVA: 0x00116D0C File Offset: 0x00114F0C
		public SysSequence()
		{
			SysSequence.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004416 RID: 17430 RVA: 0x00116D2B File Offset: 0x00114F2B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004417 RID: 17431 RVA: 0x00116D38 File Offset: 0x00114F38
		public SysSequence(bool useDatabaseDefaults)
		{
			SysSequence.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004418 RID: 17432 RVA: 0x00116D6A File Offset: 0x00114F6A
		public SysSequence(object keyID)
		{
			SysSequence.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004419 RID: 17433 RVA: 0x00116D8A File Offset: 0x00114F8A
		public SysSequence(string columnName, object columnValue)
		{
			SysSequence.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600441A RID: 17434 RVA: 0x00116DAB File Offset: 0x00114FAB
		protected static void SetSQLProps()
		{
			SysSequence.GetTableSchema();
		}

		// Token: 0x0600441B RID: 17435 RVA: 0x00116DB4 File Offset: 0x00114FB4
		public static Query CreateQuery()
		{
			return new Query(SysSequence.Schema);
		}

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x0600441C RID: 17436 RVA: 0x00116DD0 File Offset: 0x00114FD0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysSequence>.BaseSchema == null)
				{
					SysSequence.SetSQLProps();
				}
				return RecordBase<SysSequence>.BaseSchema;
			}
		}

		// Token: 0x0600441D RID: 17437 RVA: 0x00116DFC File Offset: 0x00114FFC
		private static void GetTableSchema()
		{
			if (!RecordBase<SysSequence>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("sys_Sequence", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "seq_id";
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
				tableColumn2.ColumnName = "testvalue";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 10;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				RecordBase<SysSequence>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("sys_Sequence", table);
			}
		}

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x0600441E RID: 17438 RVA: 0x00116F4C File Offset: 0x0011514C
		// (set) Token: 0x0600441F RID: 17439 RVA: 0x00116F69 File Offset: 0x00115169
		[XmlAttribute("SeqId")]
		[Bindable(true)]
		public long SeqId
		{
			get
			{
				return base.GetColumnValue<long>(SysSequence.Columns.SeqId);
			}
			set
			{
				base.SetColumnValue(SysSequence.Columns.SeqId, value);
			}
		}

		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x00116F80 File Offset: 0x00115180
		// (set) Token: 0x06004421 RID: 17441 RVA: 0x00116F9D File Offset: 0x0011519D
		[Bindable(true)]
		[XmlAttribute("Testvalue")]
		public string Testvalue
		{
			get
			{
				return base.GetColumnValue<string>(SysSequence.Columns.Testvalue);
			}
			set
			{
				base.SetColumnValue(SysSequence.Columns.Testvalue, value);
			}
		}

		// Token: 0x06004422 RID: 17442 RVA: 0x00116FB0 File Offset: 0x001151B0
		public static void Insert(string varTestvalue)
		{
			SysSequence sysSequence = new SysSequence();
			sysSequence.Testvalue = varTestvalue;
			if (HttpContext.Current != null)
			{
				sysSequence.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysSequence.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004423 RID: 17443 RVA: 0x0011700C File Offset: 0x0011520C
		public static void Update(long varSeqId, string varTestvalue)
		{
			SysSequence sysSequence = new SysSequence();
			sysSequence.SeqId = varSeqId;
			sysSequence.Testvalue = varTestvalue;
			sysSequence.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysSequence.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysSequence.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x06004424 RID: 17444 RVA: 0x00117078 File Offset: 0x00115278
		public static TableSchema.TableColumn SeqIdColumn
		{
			get
			{
				return SysSequence.Schema.Columns[0];
			}
		}

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x06004425 RID: 17445 RVA: 0x0011709C File Offset: 0x0011529C
		public static TableSchema.TableColumn TestvalueColumn
		{
			get
			{
				return SysSequence.Schema.Columns[1];
			}
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x001170C0 File Offset: 0x001152C0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x001170D8 File Offset: 0x001152D8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x001170F0 File Offset: 0x001152F0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x001170F8 File Offset: 0x001152F8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x00117101 File Offset: 0x00115301
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x0011710A File Offset: 0x0011530A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x00117114 File Offset: 0x00115314
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x0011712C File Offset: 0x0011532C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x00117144 File Offset: 0x00115344
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x0011715C File Offset: 0x0011535C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x00117174 File Offset: 0x00115374
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004431 RID: 17457 RVA: 0x0011718C File Offset: 0x0011538C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004432 RID: 17458 RVA: 0x001171A3 File Offset: 0x001153A3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004433 RID: 17459 RVA: 0x001171AB File Offset: 0x001153AB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004434 RID: 17460 RVA: 0x001171B3 File Offset: 0x001153B3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004435 RID: 17461 RVA: 0x001171BC File Offset: 0x001153BC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004436 RID: 17462 RVA: 0x001171D4 File Offset: 0x001153D4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x001171EC File Offset: 0x001153EC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x00117204 File Offset: 0x00115404
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x0011721B File Offset: 0x0011541B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x00117228 File Offset: 0x00115428
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x00117240 File Offset: 0x00115440
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x00117258 File Offset: 0x00115458
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x00117270 File Offset: 0x00115470
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600443E RID: 17470 RVA: 0x00117288 File Offset: 0x00115488
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600443F RID: 17471 RVA: 0x001172A0 File Offset: 0x001154A0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004440 RID: 17472 RVA: 0x001172AC File Offset: 0x001154AC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004441 RID: 17473 RVA: 0x001172C3 File Offset: 0x001154C3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004442 RID: 17474 RVA: 0x001172CC File Offset: 0x001154CC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004443 RID: 17475 RVA: 0x001172D8 File Offset: 0x001154D8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004444 RID: 17476 RVA: 0x001172EF File Offset: 0x001154EF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004445 RID: 17477 RVA: 0x001172F7 File Offset: 0x001154F7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004446 RID: 17478 RVA: 0x001172FF File Offset: 0x001154FF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004447 RID: 17479 RVA: 0x00117308 File Offset: 0x00115508
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004448 RID: 17480 RVA: 0x0011731F File Offset: 0x0011551F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004449 RID: 17481 RVA: 0x00117328 File Offset: 0x00115528
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600444A RID: 17482 RVA: 0x0011733F File Offset: 0x0011553F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600444B RID: 17483 RVA: 0x00117348 File Offset: 0x00115548
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600444C RID: 17484 RVA: 0x00117360 File Offset: 0x00115560
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600444D RID: 17485 RVA: 0x00117378 File Offset: 0x00115578
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000219 RID: 537
		public struct Columns
		{
			// Token: 0x04000CCA RID: 3274
			public static string SeqId = "seq_id";

			// Token: 0x04000CCB RID: 3275
			public static string Testvalue = "testvalue";
		}
	}
}
