using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200028C RID: 652
	[Serializable]
	public class TThuocCapphatChitiet : ActiveRecord<TThuocCapphatChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06005099 RID: 20633 RVA: 0x00141078 File Offset: 0x0013F278
		public TThuocCapphatChitiet()
		{
			TThuocCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600509A RID: 20634 RVA: 0x00141097 File Offset: 0x0013F297
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600509B RID: 20635 RVA: 0x001410A4 File Offset: 0x0013F2A4
		public TThuocCapphatChitiet(bool useDatabaseDefaults)
		{
			TThuocCapphatChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600509C RID: 20636 RVA: 0x001410D6 File Offset: 0x0013F2D6
		public TThuocCapphatChitiet(object keyID)
		{
			TThuocCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600509D RID: 20637 RVA: 0x001410F6 File Offset: 0x0013F2F6
		public TThuocCapphatChitiet(string columnName, object columnValue)
		{
			TThuocCapphatChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600509E RID: 20638 RVA: 0x00141117 File Offset: 0x0013F317
		protected static void SetSQLProps()
		{
			TThuocCapphatChitiet.GetTableSchema();
		}

		// Token: 0x0600509F RID: 20639 RVA: 0x00141120 File Offset: 0x0013F320
		public static Query CreateQuery()
		{
			return new Query(TThuocCapphatChitiet.Schema);
		}

		// Token: 0x17001B60 RID: 7008
		// (get) Token: 0x060050A0 RID: 20640 RVA: 0x0014113C File Offset: 0x0013F33C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TThuocCapphatChitiet>.BaseSchema == null)
				{
					TThuocCapphatChitiet.SetSQLProps();
				}
				return RecordBase<TThuocCapphatChitiet>.BaseSchema;
			}
		}

		// Token: 0x060050A1 RID: 20641 RVA: 0x00141168 File Offset: 0x0013F368
		private static void GetTableSchema()
		{
			if (!RecordBase<TThuocCapphatChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_thuoc_capphat_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_ctiet";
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
				tableColumn2.ColumnName = "id_capphat";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_thuoc";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "so_luong";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<TThuocCapphatChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_thuoc_capphat_chitiet", table);
			}
		}

		// Token: 0x17001B61 RID: 7009
		// (get) Token: 0x060050A2 RID: 20642 RVA: 0x001413A8 File Offset: 0x0013F5A8
		// (set) Token: 0x060050A3 RID: 20643 RVA: 0x001413C5 File Offset: 0x0013F5C5
		[XmlAttribute("IdCtiet")]
		[Bindable(true)]
		public long IdCtiet
		{
			get
			{
				return base.GetColumnValue<long>(TThuocCapphatChitiet.Columns.IdCtiet);
			}
			set
			{
				base.SetColumnValue(TThuocCapphatChitiet.Columns.IdCtiet, value);
			}
		}

		// Token: 0x17001B62 RID: 7010
		// (get) Token: 0x060050A4 RID: 20644 RVA: 0x001413DC File Offset: 0x0013F5DC
		// (set) Token: 0x060050A5 RID: 20645 RVA: 0x001413F9 File Offset: 0x0013F5F9
		[Bindable(true)]
		[XmlAttribute("IdCapphat")]
		public long IdCapphat
		{
			get
			{
				return base.GetColumnValue<long>(TThuocCapphatChitiet.Columns.IdCapphat);
			}
			set
			{
				base.SetColumnValue(TThuocCapphatChitiet.Columns.IdCapphat, value);
			}
		}

		// Token: 0x17001B63 RID: 7011
		// (get) Token: 0x060050A6 RID: 20646 RVA: 0x00141410 File Offset: 0x0013F610
		// (set) Token: 0x060050A7 RID: 20647 RVA: 0x0014142D File Offset: 0x0013F62D
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TThuocCapphatChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TThuocCapphatChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001B64 RID: 7012
		// (get) Token: 0x060050A8 RID: 20648 RVA: 0x00141444 File Offset: 0x0013F644
		// (set) Token: 0x060050A9 RID: 20649 RVA: 0x00141461 File Offset: 0x0013F661
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TThuocCapphatChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TThuocCapphatChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x060050AA RID: 20650 RVA: 0x00141478 File Offset: 0x0013F678
		public static void Insert(long varIdCapphat, int varIdThuoc, int varSoLuong)
		{
			TThuocCapphatChitiet tthuocCapphatChitiet = new TThuocCapphatChitiet();
			tthuocCapphatChitiet.IdCapphat = varIdCapphat;
			tthuocCapphatChitiet.IdThuoc = varIdThuoc;
			tthuocCapphatChitiet.SoLuong = varSoLuong;
			if (HttpContext.Current != null)
			{
				tthuocCapphatChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuocCapphatChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060050AB RID: 20651 RVA: 0x001414E4 File Offset: 0x0013F6E4
		public static void Update(long varIdCtiet, long varIdCapphat, int varIdThuoc, int varSoLuong)
		{
			TThuocCapphatChitiet tthuocCapphatChitiet = new TThuocCapphatChitiet();
			tthuocCapphatChitiet.IdCtiet = varIdCtiet;
			tthuocCapphatChitiet.IdCapphat = varIdCapphat;
			tthuocCapphatChitiet.IdThuoc = varIdThuoc;
			tthuocCapphatChitiet.SoLuong = varSoLuong;
			tthuocCapphatChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tthuocCapphatChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tthuocCapphatChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001B65 RID: 7013
		// (get) Token: 0x060050AC RID: 20652 RVA: 0x00141560 File Offset: 0x0013F760
		public static TableSchema.TableColumn IdCtietColumn
		{
			get
			{
				return TThuocCapphatChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x17001B66 RID: 7014
		// (get) Token: 0x060050AD RID: 20653 RVA: 0x00141584 File Offset: 0x0013F784
		public static TableSchema.TableColumn IdCapphatColumn
		{
			get
			{
				return TThuocCapphatChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x17001B67 RID: 7015
		// (get) Token: 0x060050AE RID: 20654 RVA: 0x001415A8 File Offset: 0x0013F7A8
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TThuocCapphatChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x17001B68 RID: 7016
		// (get) Token: 0x060050AF RID: 20655 RVA: 0x001415CC File Offset: 0x0013F7CC
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TThuocCapphatChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x060050B0 RID: 20656 RVA: 0x001415F0 File Offset: 0x0013F7F0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060050B1 RID: 20657 RVA: 0x00141608 File Offset: 0x0013F808
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060050B2 RID: 20658 RVA: 0x00141620 File Offset: 0x0013F820
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060050B3 RID: 20659 RVA: 0x00141628 File Offset: 0x0013F828
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060050B4 RID: 20660 RVA: 0x00141631 File Offset: 0x0013F831
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060050B5 RID: 20661 RVA: 0x0014163A File Offset: 0x0013F83A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060050B6 RID: 20662 RVA: 0x00141644 File Offset: 0x0013F844
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060050B7 RID: 20663 RVA: 0x0014165C File Offset: 0x0013F85C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060050B8 RID: 20664 RVA: 0x00141674 File Offset: 0x0013F874
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060050B9 RID: 20665 RVA: 0x0014168C File Offset: 0x0013F88C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060050BA RID: 20666 RVA: 0x001416A4 File Offset: 0x0013F8A4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060050BB RID: 20667 RVA: 0x001416BC File Offset: 0x0013F8BC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060050BC RID: 20668 RVA: 0x001416D3 File Offset: 0x0013F8D3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060050BD RID: 20669 RVA: 0x001416DB File Offset: 0x0013F8DB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060050BE RID: 20670 RVA: 0x001416E3 File Offset: 0x0013F8E3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060050BF RID: 20671 RVA: 0x001416EC File Offset: 0x0013F8EC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060050C0 RID: 20672 RVA: 0x00141704 File Offset: 0x0013F904
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060050C1 RID: 20673 RVA: 0x0014171C File Offset: 0x0013F91C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060050C2 RID: 20674 RVA: 0x00141734 File Offset: 0x0013F934
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060050C3 RID: 20675 RVA: 0x0014174B File Offset: 0x0013F94B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060050C4 RID: 20676 RVA: 0x00141758 File Offset: 0x0013F958
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060050C5 RID: 20677 RVA: 0x00141770 File Offset: 0x0013F970
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060050C6 RID: 20678 RVA: 0x00141788 File Offset: 0x0013F988
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060050C7 RID: 20679 RVA: 0x001417A0 File Offset: 0x0013F9A0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060050C8 RID: 20680 RVA: 0x001417B8 File Offset: 0x0013F9B8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060050C9 RID: 20681 RVA: 0x001417D0 File Offset: 0x0013F9D0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060050CA RID: 20682 RVA: 0x001417DC File Offset: 0x0013F9DC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060050CB RID: 20683 RVA: 0x001417F3 File Offset: 0x0013F9F3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060050CC RID: 20684 RVA: 0x001417FC File Offset: 0x0013F9FC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060050CD RID: 20685 RVA: 0x00141808 File Offset: 0x0013FA08
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060050CE RID: 20686 RVA: 0x0014181F File Offset: 0x0013FA1F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060050CF RID: 20687 RVA: 0x00141827 File Offset: 0x0013FA27
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060050D0 RID: 20688 RVA: 0x0014182F File Offset: 0x0013FA2F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060050D1 RID: 20689 RVA: 0x00141838 File Offset: 0x0013FA38
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060050D2 RID: 20690 RVA: 0x0014184F File Offset: 0x0013FA4F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060050D3 RID: 20691 RVA: 0x00141858 File Offset: 0x0013FA58
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060050D4 RID: 20692 RVA: 0x0014186F File Offset: 0x0013FA6F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060050D5 RID: 20693 RVA: 0x00141878 File Offset: 0x0013FA78
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060050D6 RID: 20694 RVA: 0x00141890 File Offset: 0x0013FA90
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060050D7 RID: 20695 RVA: 0x001418A8 File Offset: 0x0013FAA8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200028D RID: 653
		public struct Columns
		{
			// Token: 0x04000ECD RID: 3789
			public static string IdCtiet = "id_ctiet";

			// Token: 0x04000ECE RID: 3790
			public static string IdCapphat = "id_capphat";

			// Token: 0x04000ECF RID: 3791
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000ED0 RID: 3792
			public static string SoLuong = "so_luong";
		}
	}
}
