using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000188 RID: 392
	[Serializable]
	public class SysSequence : ActiveRecord<SysSequence>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002F4F RID: 12111 RVA: 0x000BD2A4 File Offset: 0x000BB4A4
		public SysSequence()
		{
			SysSequence.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000BD2C3 File Offset: 0x000BB4C3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000BD2D0 File Offset: 0x000BB4D0
		public SysSequence(bool useDatabaseDefaults)
		{
			SysSequence.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000BD302 File Offset: 0x000BB502
		public SysSequence(object keyID)
		{
			SysSequence.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x000BD322 File Offset: 0x000BB522
		public SysSequence(string columnName, object columnValue)
		{
			SysSequence.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000BD343 File Offset: 0x000BB543
		protected static void SetSQLProps()
		{
			SysSequence.GetTableSchema();
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000BD34C File Offset: 0x000BB54C
		public static Query CreateQuery()
		{
			return new Query(SysSequence.Schema);
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06002F56 RID: 12118 RVA: 0x000BD368 File Offset: 0x000BB568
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

		// Token: 0x06002F57 RID: 12119 RVA: 0x000BD394 File Offset: 0x000BB594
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

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06002F58 RID: 12120 RVA: 0x000BD4E4 File Offset: 0x000BB6E4
		// (set) Token: 0x06002F59 RID: 12121 RVA: 0x000BD501 File Offset: 0x000BB701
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

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06002F5A RID: 12122 RVA: 0x000BD518 File Offset: 0x000BB718
		// (set) Token: 0x06002F5B RID: 12123 RVA: 0x000BD535 File Offset: 0x000BB735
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

		// Token: 0x06002F5C RID: 12124 RVA: 0x000BD548 File Offset: 0x000BB748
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

		// Token: 0x06002F5D RID: 12125 RVA: 0x000BD5A4 File Offset: 0x000BB7A4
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

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06002F5E RID: 12126 RVA: 0x000BD610 File Offset: 0x000BB810
		public static TableSchema.TableColumn SeqIdColumn
		{
			get
			{
				return SysSequence.Schema.Columns[0];
			}
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06002F5F RID: 12127 RVA: 0x000BD634 File Offset: 0x000BB834
		public static TableSchema.TableColumn TestvalueColumn
		{
			get
			{
				return SysSequence.Schema.Columns[1];
			}
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x000BD658 File Offset: 0x000BB858
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x000BD670 File Offset: 0x000BB870
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x000BD688 File Offset: 0x000BB888
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x000BD690 File Offset: 0x000BB890
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x000BD699 File Offset: 0x000BB899
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x000BD6A2 File Offset: 0x000BB8A2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x000BD6AC File Offset: 0x000BB8AC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x000BD6C4 File Offset: 0x000BB8C4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x000BD6DC File Offset: 0x000BB8DC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x000BD6F4 File Offset: 0x000BB8F4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x000BD70C File Offset: 0x000BB90C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x000BD724 File Offset: 0x000BB924
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002F6C RID: 12140 RVA: 0x000BD73B File Offset: 0x000BB93B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002F6D RID: 12141 RVA: 0x000BD743 File Offset: 0x000BB943
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002F6E RID: 12142 RVA: 0x000BD74B File Offset: 0x000BB94B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x000BD754 File Offset: 0x000BB954
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x000BD76C File Offset: 0x000BB96C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x000BD784 File Offset: 0x000BB984
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x000BD79C File Offset: 0x000BB99C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x000BD7B3 File Offset: 0x000BB9B3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x000BD7C0 File Offset: 0x000BB9C0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x000BD7D8 File Offset: 0x000BB9D8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x000BD7F0 File Offset: 0x000BB9F0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x000BD808 File Offset: 0x000BBA08
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x000BD820 File Offset: 0x000BBA20
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x000BD838 File Offset: 0x000BBA38
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x000BD844 File Offset: 0x000BBA44
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x000BD85B File Offset: 0x000BBA5B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x000BD864 File Offset: 0x000BBA64
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000BD870 File Offset: 0x000BBA70
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000BD887 File Offset: 0x000BBA87
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000BD88F File Offset: 0x000BBA8F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000BD897 File Offset: 0x000BBA97
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x000BD8A0 File Offset: 0x000BBAA0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x000BD8B7 File Offset: 0x000BBAB7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x000BD8C0 File Offset: 0x000BBAC0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x000BD8D7 File Offset: 0x000BBAD7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x000BD8E0 File Offset: 0x000BBAE0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x000BD8F8 File Offset: 0x000BBAF8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x000BD910 File Offset: 0x000BBB10
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000189 RID: 393
		public struct Columns
		{
			// Token: 0x04000893 RID: 2195
			public static string SeqId = "seq_id";

			// Token: 0x04000894 RID: 2196
			public static string Testvalue = "testvalue";
		}
	}
}
