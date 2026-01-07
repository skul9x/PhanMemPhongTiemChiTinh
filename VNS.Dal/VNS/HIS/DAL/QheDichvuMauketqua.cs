using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000123 RID: 291
	[Serializable]
	public class QheDichvuMauketqua : ActiveRecord<QheDichvuMauketqua>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600253F RID: 9535 RVA: 0x0008C088 File Offset: 0x0008A288
		public QheDichvuMauketqua()
		{
			QheDichvuMauketqua.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x0008C0A7 File Offset: 0x0008A2A7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x0008C0B4 File Offset: 0x0008A2B4
		public QheDichvuMauketqua(bool useDatabaseDefaults)
		{
			QheDichvuMauketqua.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x0008C0E6 File Offset: 0x0008A2E6
		public QheDichvuMauketqua(object keyID)
		{
			QheDichvuMauketqua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x0008C106 File Offset: 0x0008A306
		public QheDichvuMauketqua(string columnName, object columnValue)
		{
			QheDichvuMauketqua.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x0008C127 File Offset: 0x0008A327
		protected static void SetSQLProps()
		{
			QheDichvuMauketqua.GetTableSchema();
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x0008C130 File Offset: 0x0008A330
		public static Query CreateQuery()
		{
			return new Query(QheDichvuMauketqua.Schema);
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x0008C14C File Offset: 0x0008A34C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheDichvuMauketqua>.BaseSchema == null)
				{
					QheDichvuMauketqua.SetSQLProps();
				}
				return RecordBase<QheDichvuMauketqua>.BaseSchema;
			}
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x0008C178 File Offset: 0x0008A378
		private static void GetTableSchema()
		{
			if (!RecordBase<QheDichvuMauketqua>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_dichvu_mauketqua", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvu_chitiet";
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
				tableColumn2.ColumnName = "ma_mauKQ";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "mac_dinh";
				tableColumn3.DataType = DbType.Byte;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<QheDichvuMauketqua>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_dichvu_mauketqua", table);
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x0008C33C File Offset: 0x0008A53C
		// (set) Token: 0x06002549 RID: 9545 RVA: 0x0008C359 File Offset: 0x0008A559
		[Bindable(true)]
		[XmlAttribute("IdDichvuChitiet")]
		public int IdDichvuChitiet
		{
			get
			{
				return base.GetColumnValue<int>(QheDichvuMauketqua.Columns.IdDichvuChitiet);
			}
			set
			{
				base.SetColumnValue(QheDichvuMauketqua.Columns.IdDichvuChitiet, value);
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x0008C370 File Offset: 0x0008A570
		// (set) Token: 0x0600254B RID: 9547 RVA: 0x0008C38D File Offset: 0x0008A58D
		[XmlAttribute("MaMauKQ")]
		[Bindable(true)]
		public string MaMauKQ
		{
			get
			{
				return base.GetColumnValue<string>(QheDichvuMauketqua.Columns.MaMauKQ);
			}
			set
			{
				base.SetColumnValue(QheDichvuMauketqua.Columns.MaMauKQ, value);
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x0008C3A0 File Offset: 0x0008A5A0
		// (set) Token: 0x0600254D RID: 9549 RVA: 0x0008C3BD File Offset: 0x0008A5BD
		[XmlAttribute("MacDinh")]
		[Bindable(true)]
		public byte MacDinh
		{
			get
			{
				return base.GetColumnValue<byte>(QheDichvuMauketqua.Columns.MacDinh);
			}
			set
			{
				base.SetColumnValue(QheDichvuMauketqua.Columns.MacDinh, value);
			}
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x0008C3D4 File Offset: 0x0008A5D4
		public static void Insert(int varIdDichvuChitiet, string varMaMauKQ, byte varMacDinh)
		{
			QheDichvuMauketqua qheDichvuMauketqua = new QheDichvuMauketqua();
			qheDichvuMauketqua.IdDichvuChitiet = varIdDichvuChitiet;
			qheDichvuMauketqua.MaMauKQ = varMaMauKQ;
			qheDichvuMauketqua.MacDinh = varMacDinh;
			if (HttpContext.Current != null)
			{
				qheDichvuMauketqua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDichvuMauketqua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x0008C440 File Offset: 0x0008A640
		public static void Update(int varIdDichvuChitiet, string varMaMauKQ, byte varMacDinh)
		{
			QheDichvuMauketqua qheDichvuMauketqua = new QheDichvuMauketqua();
			qheDichvuMauketqua.IdDichvuChitiet = varIdDichvuChitiet;
			qheDichvuMauketqua.MaMauKQ = varMaMauKQ;
			qheDichvuMauketqua.MacDinh = varMacDinh;
			qheDichvuMauketqua.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheDichvuMauketqua.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheDichvuMauketqua.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x0008C4B4 File Offset: 0x0008A6B4
		public static TableSchema.TableColumn IdDichvuChitietColumn
		{
			get
			{
				return QheDichvuMauketqua.Schema.Columns[0];
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x0008C4D8 File Offset: 0x0008A6D8
		public static TableSchema.TableColumn MaMauKQColumn
		{
			get
			{
				return QheDichvuMauketqua.Schema.Columns[1];
			}
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x0008C4FC File Offset: 0x0008A6FC
		public static TableSchema.TableColumn MacDinhColumn
		{
			get
			{
				return QheDichvuMauketqua.Schema.Columns[2];
			}
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x0008C520 File Offset: 0x0008A720
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x0008C538 File Offset: 0x0008A738
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x0008C550 File Offset: 0x0008A750
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x0008C558 File Offset: 0x0008A758
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x0008C561 File Offset: 0x0008A761
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x0008C56A File Offset: 0x0008A76A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x0008C574 File Offset: 0x0008A774
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x0008C58C File Offset: 0x0008A78C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x0008C5A4 File Offset: 0x0008A7A4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x0008C5BC File Offset: 0x0008A7BC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x0008C5D4 File Offset: 0x0008A7D4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x0008C5EC File Offset: 0x0008A7EC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x0008C603 File Offset: 0x0008A803
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x0008C60B File Offset: 0x0008A80B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x0008C613 File Offset: 0x0008A813
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x0008C61C File Offset: 0x0008A81C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x0008C634 File Offset: 0x0008A834
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x0008C64C File Offset: 0x0008A84C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x0008C664 File Offset: 0x0008A864
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x0008C67B File Offset: 0x0008A87B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x0008C688 File Offset: 0x0008A888
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x0008C6A0 File Offset: 0x0008A8A0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x0008C6B8 File Offset: 0x0008A8B8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x0008C6D0 File Offset: 0x0008A8D0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x0008C6E8 File Offset: 0x0008A8E8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x0008C700 File Offset: 0x0008A900
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x0008C70C File Offset: 0x0008A90C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x0008C723 File Offset: 0x0008A923
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x0008C72C File Offset: 0x0008A92C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x0008C738 File Offset: 0x0008A938
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x0008C74F File Offset: 0x0008A94F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x0008C757 File Offset: 0x0008A957
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x0008C75F File Offset: 0x0008A95F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x0008C768 File Offset: 0x0008A968
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x0008C77F File Offset: 0x0008A97F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x0008C788 File Offset: 0x0008A988
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x0008C79F File Offset: 0x0008A99F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x0008C7A8 File Offset: 0x0008A9A8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x0008C7C0 File Offset: 0x0008A9C0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x0008C7D8 File Offset: 0x0008A9D8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000124 RID: 292
		public struct Columns
		{
			// Token: 0x040007A8 RID: 1960
			public static string IdDichvuChitiet = "id_dichvu_chitiet";

			// Token: 0x040007A9 RID: 1961
			public static string MaMauKQ = "ma_mauKQ";

			// Token: 0x040007AA RID: 1962
			public static string MacDinh = "mac_dinh";
		}
	}
}
