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
	public class TThuocThua : ActiveRecord<TThuocThua>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003C02 RID: 15362 RVA: 0x000E85EC File Offset: 0x000E67EC
		public TThuocThua()
		{
			TThuocThua.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003C03 RID: 15363 RVA: 0x000E860B File Offset: 0x000E680B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x000E8618 File Offset: 0x000E6818
		public TThuocThua(bool useDatabaseDefaults)
		{
			TThuocThua.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x000E864A File Offset: 0x000E684A
		public TThuocThua(object keyID)
		{
			TThuocThua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x000E866A File Offset: 0x000E686A
		public TThuocThua(string columnName, object columnValue)
		{
			TThuocThua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x000E868B File Offset: 0x000E688B
		protected static void SetSQLProps()
		{
			TThuocThua.GetTableSchema();
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x000E8694 File Offset: 0x000E6894
		public static Query CreateQuery()
		{
			return new Query(TThuocThua.Schema);
		}

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x06003C09 RID: 15369 RVA: 0x000E86B0 File Offset: 0x000E68B0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThuocThua>.BaseSchema == null)
				{
					TThuocThua.SetSQLProps();
				}
				return RecordBase<TThuocThua>.BaseSchema;
			}
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x000E86DC File Offset: 0x000E68DC
		private static void GetTableSchema()
		{
			if (!RecordBase<TThuocThua>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_thuoc_thua", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_kho";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_thuoc";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_donthuoc";
				tableColumn3.DataType = DbType.Int64;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_chitiet_donthuoc";
				tableColumn4.DataType = DbType.Int64;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = true;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "soluong_thua";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "((0))";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				RecordBase<TThuocThua>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_thuoc_thua", table);
			}
		}

		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x06003C0B RID: 15371 RVA: 0x000E8998 File Offset: 0x000E6B98
		// (set) Token: 0x06003C0C RID: 15372 RVA: 0x000E89B5 File Offset: 0x000E6BB5
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TThuocThua.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.IdKho, value);
			}
		}

		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x06003C0D RID: 15373 RVA: 0x000E89CC File Offset: 0x000E6BCC
		// (set) Token: 0x06003C0E RID: 15374 RVA: 0x000E89E9 File Offset: 0x000E6BE9
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TThuocThua.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x06003C0F RID: 15375 RVA: 0x000E8A00 File Offset: 0x000E6C00
		// (set) Token: 0x06003C10 RID: 15376 RVA: 0x000E8A1D File Offset: 0x000E6C1D
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public long IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TThuocThua.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x06003C11 RID: 15377 RVA: 0x000E8A34 File Offset: 0x000E6C34
		// (set) Token: 0x06003C12 RID: 15378 RVA: 0x000E8A51 File Offset: 0x000E6C51
		[XmlAttribute("IdChitietDonthuoc")]
		[Bindable(true)]
		public long IdChitietDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TThuocThua.Columns.IdChitietDonthuoc);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.IdChitietDonthuoc, value);
			}
		}

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x06003C13 RID: 15379 RVA: 0x000E8A68 File Offset: 0x000E6C68
		// (set) Token: 0x06003C14 RID: 15380 RVA: 0x000E8A85 File Offset: 0x000E6C85
		[Bindable(true)]
		[XmlAttribute("SoluongThua")]
		public int SoluongThua
		{
			get
			{
				return base.GetColumnValue<int>(TThuocThua.Columns.SoluongThua);
			}
			set
			{
				base.SetColumnValue(TThuocThua.Columns.SoluongThua, value);
			}
		}

		// Token: 0x06003C15 RID: 15381 RVA: 0x000E8A9C File Offset: 0x000E6C9C
		public static void Insert(int varIdKho, int varIdThuoc, long varIdDonthuoc, long varIdChitietDonthuoc, int varSoluongThua)
		{
			TThuocThua tthuocThua = new TThuocThua();
			tthuocThua.IdKho = varIdKho;
			tthuocThua.IdThuoc = varIdThuoc;
			tthuocThua.IdDonthuoc = varIdDonthuoc;
			tthuocThua.IdChitietDonthuoc = varIdChitietDonthuoc;
			tthuocThua.SoluongThua = varSoluongThua;
			if (HttpContext.Current != null)
			{
				tthuocThua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuocThua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003C16 RID: 15382 RVA: 0x000E8B18 File Offset: 0x000E6D18
		public static void Update(int varIdKho, int varIdThuoc, long varIdDonthuoc, long varIdChitietDonthuoc, int varSoluongThua)
		{
			TThuocThua tthuocThua = new TThuocThua();
			tthuocThua.IdKho = varIdKho;
			tthuocThua.IdThuoc = varIdThuoc;
			tthuocThua.IdDonthuoc = varIdDonthuoc;
			tthuocThua.IdChitietDonthuoc = varIdChitietDonthuoc;
			tthuocThua.SoluongThua = varSoluongThua;
			tthuocThua.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthuocThua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuocThua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x06003C17 RID: 15383 RVA: 0x000E8B9C File Offset: 0x000E6D9C
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[0];
			}
		}

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x06003C18 RID: 15384 RVA: 0x000E8BC0 File Offset: 0x000E6DC0
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[1];
			}
		}

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x06003C19 RID: 15385 RVA: 0x000E8BE4 File Offset: 0x000E6DE4
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[2];
			}
		}

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x06003C1A RID: 15386 RVA: 0x000E8C08 File Offset: 0x000E6E08
		public static TableSchema.TableColumn IdChitietDonthuocColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[3];
			}
		}

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06003C1B RID: 15387 RVA: 0x000E8C2C File Offset: 0x000E6E2C
		public static TableSchema.TableColumn SoluongThuaColumn
		{
			get
			{
				return TThuocThua.Schema.Columns[4];
			}
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x000E8C50 File Offset: 0x000E6E50
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x000E8C68 File Offset: 0x000E6E68
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003C1E RID: 15390 RVA: 0x000E8C80 File Offset: 0x000E6E80
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003C1F RID: 15391 RVA: 0x000E8C88 File Offset: 0x000E6E88
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x000E8C91 File Offset: 0x000E6E91
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x000E8C9A File Offset: 0x000E6E9A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x000E8CA4 File Offset: 0x000E6EA4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x000E8CBC File Offset: 0x000E6EBC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x000E8CD4 File Offset: 0x000E6ED4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x000E8CEC File Offset: 0x000E6EEC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x000E8D04 File Offset: 0x000E6F04
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x000E8D1C File Offset: 0x000E6F1C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x000E8D33 File Offset: 0x000E6F33
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x000E8D3B File Offset: 0x000E6F3B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x000E8D43 File Offset: 0x000E6F43
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x000E8D4C File Offset: 0x000E6F4C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x000E8D64 File Offset: 0x000E6F64
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003C2D RID: 15405 RVA: 0x000E8D7C File Offset: 0x000E6F7C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003C2E RID: 15406 RVA: 0x000E8D94 File Offset: 0x000E6F94
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003C2F RID: 15407 RVA: 0x000E8DAB File Offset: 0x000E6FAB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003C30 RID: 15408 RVA: 0x000E8DB8 File Offset: 0x000E6FB8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x000E8DD0 File Offset: 0x000E6FD0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003C32 RID: 15410 RVA: 0x000E8DE8 File Offset: 0x000E6FE8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003C33 RID: 15411 RVA: 0x000E8E00 File Offset: 0x000E7000
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003C34 RID: 15412 RVA: 0x000E8E18 File Offset: 0x000E7018
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003C35 RID: 15413 RVA: 0x000E8E30 File Offset: 0x000E7030
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x000E8E3C File Offset: 0x000E703C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x000E8E53 File Offset: 0x000E7053
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003C38 RID: 15416 RVA: 0x000E8E5C File Offset: 0x000E705C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003C39 RID: 15417 RVA: 0x000E8E68 File Offset: 0x000E7068
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003C3A RID: 15418 RVA: 0x000E8E7F File Offset: 0x000E707F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x000E8E87 File Offset: 0x000E7087
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003C3C RID: 15420 RVA: 0x000E8E8F File Offset: 0x000E708F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003C3D RID: 15421 RVA: 0x000E8E98 File Offset: 0x000E7098
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003C3E RID: 15422 RVA: 0x000E8EAF File Offset: 0x000E70AF
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x000E8EB8 File Offset: 0x000E70B8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003C40 RID: 15424 RVA: 0x000E8ECF File Offset: 0x000E70CF
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x000E8ED8 File Offset: 0x000E70D8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x000E8EF0 File Offset: 0x000E70F0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x000E8F08 File Offset: 0x000E7108
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001FD RID: 509
		public struct Columns
		{
			// Token: 0x04000AA6 RID: 2726
			public static string IdKho = "id_kho";

			// Token: 0x04000AA7 RID: 2727
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000AA8 RID: 2728
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000AA9 RID: 2729
			public static string IdChitietDonthuoc = "id_chitiet_donthuoc";

			// Token: 0x04000AAA RID: 2730
			public static string SoluongThua = "soluong_thua";
		}
	}
}
