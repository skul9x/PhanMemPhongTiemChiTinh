using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000168 RID: 360
	[Serializable]
	public class SysImgAndIcon : ActiveRecord<SysImgAndIcon>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002C5F RID: 11359 RVA: 0x000B44A0 File Offset: 0x000B26A0
		public SysImgAndIcon()
		{
			SysImgAndIcon.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x000B44BF File Offset: 0x000B26BF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x000B44CC File Offset: 0x000B26CC
		public SysImgAndIcon(bool useDatabaseDefaults)
		{
			SysImgAndIcon.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x000B44FE File Offset: 0x000B26FE
		public SysImgAndIcon(object keyID)
		{
			SysImgAndIcon.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x000B451E File Offset: 0x000B271E
		public SysImgAndIcon(string columnName, object columnValue)
		{
			SysImgAndIcon.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x000B453F File Offset: 0x000B273F
		protected static void SetSQLProps()
		{
			SysImgAndIcon.GetTableSchema();
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x000B4548 File Offset: 0x000B2748
		public static Query CreateQuery()
		{
			return new Query(SysImgAndIcon.Schema);
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06002C66 RID: 11366 RVA: 0x000B4564 File Offset: 0x000B2764
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<SysImgAndIcon>.BaseSchema == null)
				{
					SysImgAndIcon.SetSQLProps();
				}
				return RecordBase<SysImgAndIcon>.BaseSchema;
			}
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x000B4590 File Offset: 0x000B2790
		private static void GetTableSchema()
		{
			if (!RecordBase<SysImgAndIcon>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("Sys_ImgAndIcon", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "sFileName";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "sFilePath";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 250;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "data";
				tableColumn4.DataType = DbType.Binary;
				tableColumn4.MaxLength = int.MaxValue;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<SysImgAndIcon>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("Sys_ImgAndIcon", table);
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06002C68 RID: 11368 RVA: 0x000B47D8 File Offset: 0x000B29D8
		// (set) Token: 0x06002C69 RID: 11369 RVA: 0x000B47F5 File Offset: 0x000B29F5
		[Bindable(true)]
		[XmlAttribute("Id")]
		public int Id
		{
			get
			{
				return base.GetColumnValue<int>(SysImgAndIcon.Columns.Id);
			}
			set
			{
				base.SetColumnValue(SysImgAndIcon.Columns.Id, value);
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06002C6A RID: 11370 RVA: 0x000B480C File Offset: 0x000B2A0C
		// (set) Token: 0x06002C6B RID: 11371 RVA: 0x000B4829 File Offset: 0x000B2A29
		[XmlAttribute("SFileName")]
		[Bindable(true)]
		public string SFileName
		{
			get
			{
				return base.GetColumnValue<string>(SysImgAndIcon.Columns.SFileName);
			}
			set
			{
				base.SetColumnValue(SysImgAndIcon.Columns.SFileName, value);
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06002C6C RID: 11372 RVA: 0x000B483C File Offset: 0x000B2A3C
		// (set) Token: 0x06002C6D RID: 11373 RVA: 0x000B4859 File Offset: 0x000B2A59
		[XmlAttribute("SFilePath")]
		[Bindable(true)]
		public string SFilePath
		{
			get
			{
				return base.GetColumnValue<string>(SysImgAndIcon.Columns.SFilePath);
			}
			set
			{
				base.SetColumnValue(SysImgAndIcon.Columns.SFilePath, value);
			}
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06002C6E RID: 11374 RVA: 0x000B486C File Offset: 0x000B2A6C
		// (set) Token: 0x06002C6F RID: 11375 RVA: 0x000B4889 File Offset: 0x000B2A89
		[Bindable(true)]
		[XmlAttribute("Data")]
		public byte[] Data
		{
			get
			{
				return base.GetColumnValue<byte[]>(SysImgAndIcon.Columns.Data);
			}
			set
			{
				base.SetColumnValue(SysImgAndIcon.Columns.Data, value);
			}
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000B489C File Offset: 0x000B2A9C
		public static void Insert(string varSFileName, string varSFilePath, byte[] varData)
		{
			SysImgAndIcon sysImgAndIcon = new SysImgAndIcon();
			sysImgAndIcon.SFileName = varSFileName;
			sysImgAndIcon.SFilePath = varSFilePath;
			sysImgAndIcon.Data = varData;
			if (HttpContext.Current != null)
			{
				sysImgAndIcon.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysImgAndIcon.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000B4908 File Offset: 0x000B2B08
		public static void Update(int varId, string varSFileName, string varSFilePath, byte[] varData)
		{
			SysImgAndIcon sysImgAndIcon = new SysImgAndIcon();
			sysImgAndIcon.Id = varId;
			sysImgAndIcon.SFileName = varSFileName;
			sysImgAndIcon.SFilePath = varSFilePath;
			sysImgAndIcon.Data = varData;
			sysImgAndIcon.IsNew = false;
			if (HttpContext.Current != null)
			{
				sysImgAndIcon.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				sysImgAndIcon.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06002C72 RID: 11378 RVA: 0x000B4984 File Offset: 0x000B2B84
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysImgAndIcon.Schema.Columns[0];
			}
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06002C73 RID: 11379 RVA: 0x000B49A8 File Offset: 0x000B2BA8
		public static TableSchema.TableColumn SFileNameColumn
		{
			get
			{
				return SysImgAndIcon.Schema.Columns[1];
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x000B49CC File Offset: 0x000B2BCC
		public static TableSchema.TableColumn SFilePathColumn
		{
			get
			{
				return SysImgAndIcon.Schema.Columns[2];
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x000B49F0 File Offset: 0x000B2BF0
		public static TableSchema.TableColumn DataColumn
		{
			get
			{
				return SysImgAndIcon.Schema.Columns[3];
			}
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x000B4A14 File Offset: 0x000B2C14
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x000B4A2C File Offset: 0x000B2C2C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000B4A44 File Offset: 0x000B2C44
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000B4A4C File Offset: 0x000B2C4C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000B4A55 File Offset: 0x000B2C55
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000B4A5E File Offset: 0x000B2C5E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000B4A68 File Offset: 0x000B2C68
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x000B4A80 File Offset: 0x000B2C80
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x000B4A98 File Offset: 0x000B2C98
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000B4AB0 File Offset: 0x000B2CB0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000B4AC8 File Offset: 0x000B2CC8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000B4AE0 File Offset: 0x000B2CE0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000B4AF7 File Offset: 0x000B2CF7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x000B4AFF File Offset: 0x000B2CFF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x000B4B07 File Offset: 0x000B2D07
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x000B4B10 File Offset: 0x000B2D10
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002C86 RID: 11398 RVA: 0x000B4B28 File Offset: 0x000B2D28
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x000B4B40 File Offset: 0x000B2D40
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x000B4B58 File Offset: 0x000B2D58
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000B4B6F File Offset: 0x000B2D6F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x000B4B7C File Offset: 0x000B2D7C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x000B4B94 File Offset: 0x000B2D94
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x000B4BAC File Offset: 0x000B2DAC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x000B4BC4 File Offset: 0x000B2DC4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x000B4BDC File Offset: 0x000B2DDC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x000B4BF4 File Offset: 0x000B2DF4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x000B4C00 File Offset: 0x000B2E00
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002C91 RID: 11409 RVA: 0x000B4C17 File Offset: 0x000B2E17
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002C92 RID: 11410 RVA: 0x000B4C20 File Offset: 0x000B2E20
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x000B4C2C File Offset: 0x000B2E2C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x000B4C43 File Offset: 0x000B2E43
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x000B4C4B File Offset: 0x000B2E4B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002C96 RID: 11414 RVA: 0x000B4C53 File Offset: 0x000B2E53
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x000B4C5C File Offset: 0x000B2E5C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x000B4C73 File Offset: 0x000B2E73
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x000B4C7C File Offset: 0x000B2E7C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x000B4C93 File Offset: 0x000B2E93
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x000B4C9C File Offset: 0x000B2E9C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x000B4CB4 File Offset: 0x000B2EB4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x000B4CCC File Offset: 0x000B2ECC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000169 RID: 361
		public struct Columns
		{
			// Token: 0x04000831 RID: 2097
			public static string Id = "ID";

			// Token: 0x04000832 RID: 2098
			public static string SFileName = "sFileName";

			// Token: 0x04000833 RID: 2099
			public static string SFilePath = "sFilePath";

			// Token: 0x04000834 RID: 2100
			public static string Data = "data";
		}
	}
}
