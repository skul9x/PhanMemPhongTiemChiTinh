using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200024C RID: 588
	[Serializable]
	public class TLichsuChotthuoc : ActiveRecord<TLichsuChotthuoc>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600490E RID: 18702 RVA: 0x00126504 File Offset: 0x00124704
		public TLichsuChotthuoc()
		{
			TLichsuChotthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600490F RID: 18703 RVA: 0x00126523 File Offset: 0x00124723
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004910 RID: 18704 RVA: 0x00126530 File Offset: 0x00124730
		public TLichsuChotthuoc(bool useDatabaseDefaults)
		{
			TLichsuChotthuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004911 RID: 18705 RVA: 0x00126562 File Offset: 0x00124762
		public TLichsuChotthuoc(object keyID)
		{
			TLichsuChotthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004912 RID: 18706 RVA: 0x00126582 File Offset: 0x00124782
		public TLichsuChotthuoc(string columnName, object columnValue)
		{
			TLichsuChotthuoc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004913 RID: 18707 RVA: 0x001265A3 File Offset: 0x001247A3
		protected static void SetSQLProps()
		{
			TLichsuChotthuoc.GetTableSchema();
		}

		// Token: 0x06004914 RID: 18708 RVA: 0x001265AC File Offset: 0x001247AC
		public static Query CreateQuery()
		{
			return new Query(TLichsuChotthuoc.Schema);
		}

		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x06004915 RID: 18709 RVA: 0x001265C8 File Offset: 0x001247C8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TLichsuChotthuoc>.BaseSchema == null)
				{
					TLichsuChotthuoc.SetSQLProps();
				}
				return RecordBase<TLichsuChotthuoc>.BaseSchema;
			}
		}

		// Token: 0x06004916 RID: 18710 RVA: 0x001265F4 File Offset: 0x001247F4
		private static void GetTableSchema()
		{
			if (!RecordBase<TLichsuChotthuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_lichsu_chotthuoc", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chot";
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
				tableColumn2.ColumnName = "ngay_chot";
				tableColumn2.DataType = DbType.DateTime;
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
				tableColumn3.ColumnName = "nguoi_chot";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "noitru";
				tableColumn4.DataType = DbType.Byte;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<TLichsuChotthuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_lichsu_chotthuoc", table);
			}
		}

		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x06004917 RID: 18711 RVA: 0x00126834 File Offset: 0x00124A34
		// (set) Token: 0x06004918 RID: 18712 RVA: 0x00126851 File Offset: 0x00124A51
		[Bindable(true)]
		[XmlAttribute("IdChot")]
		public int IdChot
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuChotthuoc.Columns.IdChot);
			}
			set
			{
				base.SetColumnValue(TLichsuChotthuoc.Columns.IdChot, value);
			}
		}

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x06004919 RID: 18713 RVA: 0x00126868 File Offset: 0x00124A68
		// (set) Token: 0x0600491A RID: 18714 RVA: 0x00126885 File Offset: 0x00124A85
		[XmlAttribute("NgayChot")]
		[Bindable(true)]
		public DateTime NgayChot
		{
			get
			{
				return base.GetColumnValue<DateTime>(TLichsuChotthuoc.Columns.NgayChot);
			}
			set
			{
				base.SetColumnValue(TLichsuChotthuoc.Columns.NgayChot, value);
			}
		}

		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x0600491B RID: 18715 RVA: 0x0012689C File Offset: 0x00124A9C
		// (set) Token: 0x0600491C RID: 18716 RVA: 0x001268B9 File Offset: 0x00124AB9
		[Bindable(true)]
		[XmlAttribute("NguoiChot")]
		public string NguoiChot
		{
			get
			{
				return base.GetColumnValue<string>(TLichsuChotthuoc.Columns.NguoiChot);
			}
			set
			{
				base.SetColumnValue(TLichsuChotthuoc.Columns.NguoiChot, value);
			}
		}

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x0600491D RID: 18717 RVA: 0x001268CC File Offset: 0x00124ACC
		// (set) Token: 0x0600491E RID: 18718 RVA: 0x001268E9 File Offset: 0x00124AE9
		[XmlAttribute("Noitru")]
		[Bindable(true)]
		public byte? Noitru
		{
			get
			{
				return base.GetColumnValue<byte?>(TLichsuChotthuoc.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(TLichsuChotthuoc.Columns.Noitru, value);
			}
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x00126900 File Offset: 0x00124B00
		public static void Insert(DateTime varNgayChot, string varNguoiChot, byte? varNoitru)
		{
			TLichsuChotthuoc tlichsuChotthuoc = new TLichsuChotthuoc();
			tlichsuChotthuoc.NgayChot = varNgayChot;
			tlichsuChotthuoc.NguoiChot = varNguoiChot;
			tlichsuChotthuoc.Noitru = varNoitru;
			if (HttpContext.Current != null)
			{
				tlichsuChotthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuChotthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x0012696C File Offset: 0x00124B6C
		public static void Update(int varIdChot, DateTime varNgayChot, string varNguoiChot, byte? varNoitru)
		{
			TLichsuChotthuoc tlichsuChotthuoc = new TLichsuChotthuoc();
			tlichsuChotthuoc.IdChot = varIdChot;
			tlichsuChotthuoc.NgayChot = varNgayChot;
			tlichsuChotthuoc.NguoiChot = varNguoiChot;
			tlichsuChotthuoc.Noitru = varNoitru;
			tlichsuChotthuoc.IsNew = false;
			if (HttpContext.Current != null)
			{
				tlichsuChotthuoc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuChotthuoc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x06004921 RID: 18721 RVA: 0x001269E8 File Offset: 0x00124BE8
		public static TableSchema.TableColumn IdChotColumn
		{
			get
			{
				return TLichsuChotthuoc.Schema.Columns[0];
			}
		}

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x06004922 RID: 18722 RVA: 0x00126A0C File Offset: 0x00124C0C
		public static TableSchema.TableColumn NgayChotColumn
		{
			get
			{
				return TLichsuChotthuoc.Schema.Columns[1];
			}
		}

		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x06004923 RID: 18723 RVA: 0x00126A30 File Offset: 0x00124C30
		public static TableSchema.TableColumn NguoiChotColumn
		{
			get
			{
				return TLichsuChotthuoc.Schema.Columns[2];
			}
		}

		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x06004924 RID: 18724 RVA: 0x00126A54 File Offset: 0x00124C54
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return TLichsuChotthuoc.Schema.Columns[3];
			}
		}

		// Token: 0x06004925 RID: 18725 RVA: 0x00126A78 File Offset: 0x00124C78
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x00126A90 File Offset: 0x00124C90
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004927 RID: 18727 RVA: 0x00126AA8 File Offset: 0x00124CA8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004928 RID: 18728 RVA: 0x00126AB0 File Offset: 0x00124CB0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004929 RID: 18729 RVA: 0x00126AB9 File Offset: 0x00124CB9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600492A RID: 18730 RVA: 0x00126AC2 File Offset: 0x00124CC2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600492B RID: 18731 RVA: 0x00126ACC File Offset: 0x00124CCC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600492C RID: 18732 RVA: 0x00126AE4 File Offset: 0x00124CE4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600492D RID: 18733 RVA: 0x00126AFC File Offset: 0x00124CFC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600492E RID: 18734 RVA: 0x00126B14 File Offset: 0x00124D14
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600492F RID: 18735 RVA: 0x00126B2C File Offset: 0x00124D2C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004930 RID: 18736 RVA: 0x00126B44 File Offset: 0x00124D44
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004931 RID: 18737 RVA: 0x00126B5B File Offset: 0x00124D5B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004932 RID: 18738 RVA: 0x00126B63 File Offset: 0x00124D63
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004933 RID: 18739 RVA: 0x00126B6B File Offset: 0x00124D6B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004934 RID: 18740 RVA: 0x00126B74 File Offset: 0x00124D74
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004935 RID: 18741 RVA: 0x00126B8C File Offset: 0x00124D8C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004936 RID: 18742 RVA: 0x00126BA4 File Offset: 0x00124DA4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004937 RID: 18743 RVA: 0x00126BBC File Offset: 0x00124DBC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004938 RID: 18744 RVA: 0x00126BD3 File Offset: 0x00124DD3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004939 RID: 18745 RVA: 0x00126BE0 File Offset: 0x00124DE0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600493A RID: 18746 RVA: 0x00126BF8 File Offset: 0x00124DF8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600493B RID: 18747 RVA: 0x00126C10 File Offset: 0x00124E10
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600493C RID: 18748 RVA: 0x00126C28 File Offset: 0x00124E28
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600493D RID: 18749 RVA: 0x00126C40 File Offset: 0x00124E40
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600493E RID: 18750 RVA: 0x00126C58 File Offset: 0x00124E58
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600493F RID: 18751 RVA: 0x00126C64 File Offset: 0x00124E64
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004940 RID: 18752 RVA: 0x00126C7B File Offset: 0x00124E7B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004941 RID: 18753 RVA: 0x00126C84 File Offset: 0x00124E84
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004942 RID: 18754 RVA: 0x00126C90 File Offset: 0x00124E90
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004943 RID: 18755 RVA: 0x00126CA7 File Offset: 0x00124EA7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004944 RID: 18756 RVA: 0x00126CAF File Offset: 0x00124EAF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004945 RID: 18757 RVA: 0x00126CB7 File Offset: 0x00124EB7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004946 RID: 18758 RVA: 0x00126CC0 File Offset: 0x00124EC0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004947 RID: 18759 RVA: 0x00126CD7 File Offset: 0x00124ED7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004948 RID: 18760 RVA: 0x00126CE0 File Offset: 0x00124EE0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004949 RID: 18761 RVA: 0x00126CF7 File Offset: 0x00124EF7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600494A RID: 18762 RVA: 0x00126D00 File Offset: 0x00124F00
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600494B RID: 18763 RVA: 0x00126D18 File Offset: 0x00124F18
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600494C RID: 18764 RVA: 0x00126D30 File Offset: 0x00124F30
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200024D RID: 589
		public struct Columns
		{
			// Token: 0x04000D7A RID: 3450
			public static string IdChot = "id_chot";

			// Token: 0x04000D7B RID: 3451
			public static string NgayChot = "ngay_chot";

			// Token: 0x04000D7C RID: 3452
			public static string NguoiChot = "nguoi_chot";

			// Token: 0x04000D7D RID: 3453
			public static string Noitru = "noitru";
		}
	}
}
