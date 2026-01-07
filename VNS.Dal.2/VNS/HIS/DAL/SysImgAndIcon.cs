using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F4 RID: 500
	[Serializable]
	public class SysImgAndIcon : ActiveRecord<SysImgAndIcon>, IActiveRecord, IRecordBase
	{
		// Token: 0x060040CE RID: 16590 RVA: 0x0010CFA8 File Offset: 0x0010B1A8
		public SysImgAndIcon()
		{
			SysImgAndIcon.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060040CF RID: 16591 RVA: 0x0010CFC7 File Offset: 0x0010B1C7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x0010CFD4 File Offset: 0x0010B1D4
		public SysImgAndIcon(bool useDatabaseDefaults)
		{
			SysImgAndIcon.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060040D1 RID: 16593 RVA: 0x0010D006 File Offset: 0x0010B206
		public SysImgAndIcon(object keyID)
		{
			SysImgAndIcon.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060040D2 RID: 16594 RVA: 0x0010D026 File Offset: 0x0010B226
		public SysImgAndIcon(string columnName, object columnValue)
		{
			SysImgAndIcon.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060040D3 RID: 16595 RVA: 0x0010D047 File Offset: 0x0010B247
		protected static void SetSQLProps()
		{
			SysImgAndIcon.GetTableSchema();
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x0010D050 File Offset: 0x0010B250
		public static Query CreateQuery()
		{
			return new Query(SysImgAndIcon.Schema);
		}

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x060040D5 RID: 16597 RVA: 0x0010D06C File Offset: 0x0010B26C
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

		// Token: 0x060040D6 RID: 16598 RVA: 0x0010D098 File Offset: 0x0010B298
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

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x060040D7 RID: 16599 RVA: 0x0010D2E0 File Offset: 0x0010B4E0
		// (set) Token: 0x060040D8 RID: 16600 RVA: 0x0010D2FD File Offset: 0x0010B4FD
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x060040D9 RID: 16601 RVA: 0x0010D314 File Offset: 0x0010B514
		// (set) Token: 0x060040DA RID: 16602 RVA: 0x0010D331 File Offset: 0x0010B531
		[Bindable(true)]
		[XmlAttribute("SFileName")]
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

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x060040DB RID: 16603 RVA: 0x0010D344 File Offset: 0x0010B544
		// (set) Token: 0x060040DC RID: 16604 RVA: 0x0010D361 File Offset: 0x0010B561
		[Bindable(true)]
		[XmlAttribute("SFilePath")]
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

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x060040DD RID: 16605 RVA: 0x0010D374 File Offset: 0x0010B574
		// (set) Token: 0x060040DE RID: 16606 RVA: 0x0010D391 File Offset: 0x0010B591
		[XmlAttribute("Data")]
		[Bindable(true)]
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

		// Token: 0x060040DF RID: 16607 RVA: 0x0010D3A4 File Offset: 0x0010B5A4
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

		// Token: 0x060040E0 RID: 16608 RVA: 0x0010D410 File Offset: 0x0010B610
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

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x060040E1 RID: 16609 RVA: 0x0010D48C File Offset: 0x0010B68C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return SysImgAndIcon.Schema.Columns[0];
			}
		}

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x060040E2 RID: 16610 RVA: 0x0010D4B0 File Offset: 0x0010B6B0
		public static TableSchema.TableColumn SFileNameColumn
		{
			get
			{
				return SysImgAndIcon.Schema.Columns[1];
			}
		}

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x060040E3 RID: 16611 RVA: 0x0010D4D4 File Offset: 0x0010B6D4
		public static TableSchema.TableColumn SFilePathColumn
		{
			get
			{
				return SysImgAndIcon.Schema.Columns[2];
			}
		}

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x060040E4 RID: 16612 RVA: 0x0010D4F8 File Offset: 0x0010B6F8
		public static TableSchema.TableColumn DataColumn
		{
			get
			{
				return SysImgAndIcon.Schema.Columns[3];
			}
		}

		// Token: 0x060040E5 RID: 16613 RVA: 0x0010D51C File Offset: 0x0010B71C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060040E6 RID: 16614 RVA: 0x0010D534 File Offset: 0x0010B734
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060040E7 RID: 16615 RVA: 0x0010D54C File Offset: 0x0010B74C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060040E8 RID: 16616 RVA: 0x0010D554 File Offset: 0x0010B754
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060040E9 RID: 16617 RVA: 0x0010D55D File Offset: 0x0010B75D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060040EA RID: 16618 RVA: 0x0010D566 File Offset: 0x0010B766
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060040EB RID: 16619 RVA: 0x0010D570 File Offset: 0x0010B770
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060040EC RID: 16620 RVA: 0x0010D588 File Offset: 0x0010B788
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060040ED RID: 16621 RVA: 0x0010D5A0 File Offset: 0x0010B7A0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060040EE RID: 16622 RVA: 0x0010D5B8 File Offset: 0x0010B7B8
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060040EF RID: 16623 RVA: 0x0010D5D0 File Offset: 0x0010B7D0
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060040F0 RID: 16624 RVA: 0x0010D5E8 File Offset: 0x0010B7E8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060040F1 RID: 16625 RVA: 0x0010D5FF File Offset: 0x0010B7FF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060040F2 RID: 16626 RVA: 0x0010D607 File Offset: 0x0010B807
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060040F3 RID: 16627 RVA: 0x0010D60F File Offset: 0x0010B80F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x0010D618 File Offset: 0x0010B818
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x0010D630 File Offset: 0x0010B830
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060040F6 RID: 16630 RVA: 0x0010D648 File Offset: 0x0010B848
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060040F7 RID: 16631 RVA: 0x0010D660 File Offset: 0x0010B860
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060040F8 RID: 16632 RVA: 0x0010D677 File Offset: 0x0010B877
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060040F9 RID: 16633 RVA: 0x0010D684 File Offset: 0x0010B884
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060040FA RID: 16634 RVA: 0x0010D69C File Offset: 0x0010B89C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060040FB RID: 16635 RVA: 0x0010D6B4 File Offset: 0x0010B8B4
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060040FC RID: 16636 RVA: 0x0010D6CC File Offset: 0x0010B8CC
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060040FD RID: 16637 RVA: 0x0010D6E4 File Offset: 0x0010B8E4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060040FE RID: 16638 RVA: 0x0010D6FC File Offset: 0x0010B8FC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060040FF RID: 16639 RVA: 0x0010D708 File Offset: 0x0010B908
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x0010D71F File Offset: 0x0010B91F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004101 RID: 16641 RVA: 0x0010D728 File Offset: 0x0010B928
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004102 RID: 16642 RVA: 0x0010D734 File Offset: 0x0010B934
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004103 RID: 16643 RVA: 0x0010D74B File Offset: 0x0010B94B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004104 RID: 16644 RVA: 0x0010D753 File Offset: 0x0010B953
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004105 RID: 16645 RVA: 0x0010D75B File Offset: 0x0010B95B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004106 RID: 16646 RVA: 0x0010D764 File Offset: 0x0010B964
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004107 RID: 16647 RVA: 0x0010D77B File Offset: 0x0010B97B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004108 RID: 16648 RVA: 0x0010D784 File Offset: 0x0010B984
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004109 RID: 16649 RVA: 0x0010D79B File Offset: 0x0010B99B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x0010D7A4 File Offset: 0x0010B9A4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600410B RID: 16651 RVA: 0x0010D7BC File Offset: 0x0010B9BC
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600410C RID: 16652 RVA: 0x0010D7D4 File Offset: 0x0010B9D4
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001F5 RID: 501
		public struct Columns
		{
			// Token: 0x04000C5E RID: 3166
			public static string Id = "ID";

			// Token: 0x04000C5F RID: 3167
			public static string SFileName = "sFileName";

			// Token: 0x04000C60 RID: 3168
			public static string SFilePath = "sFilePath";

			// Token: 0x04000C61 RID: 3169
			public static string Data = "data";
		}
	}
}
