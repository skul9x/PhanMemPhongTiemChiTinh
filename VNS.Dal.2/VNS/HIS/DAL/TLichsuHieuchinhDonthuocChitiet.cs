using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000253 RID: 595
	[Serializable]
	public class TLichsuHieuchinhDonthuocChitiet : ActiveRecord<TLichsuHieuchinhDonthuocChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004998 RID: 18840 RVA: 0x001278E0 File Offset: 0x00125AE0
		public TLichsuHieuchinhDonthuocChitiet()
		{
			TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004999 RID: 18841 RVA: 0x001278FF File Offset: 0x00125AFF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600499A RID: 18842 RVA: 0x0012790C File Offset: 0x00125B0C
		public TLichsuHieuchinhDonthuocChitiet(bool useDatabaseDefaults)
		{
			TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600499B RID: 18843 RVA: 0x0012793E File Offset: 0x00125B3E
		public TLichsuHieuchinhDonthuocChitiet(object keyID)
		{
			TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600499C RID: 18844 RVA: 0x0012795E File Offset: 0x00125B5E
		public TLichsuHieuchinhDonthuocChitiet(string columnName, object columnValue)
		{
			TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600499D RID: 18845 RVA: 0x0012797F File Offset: 0x00125B7F
		protected static void SetSQLProps()
		{
			TLichsuHieuchinhDonthuocChitiet.GetTableSchema();
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x00127988 File Offset: 0x00125B88
		public static Query CreateQuery()
		{
			return new Query(TLichsuHieuchinhDonthuocChitiet.Schema);
		}

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x0600499F RID: 18847 RVA: 0x001279A4 File Offset: 0x00125BA4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TLichsuHieuchinhDonthuocChitiet>.BaseSchema == null)
				{
					TLichsuHieuchinhDonthuocChitiet.SetSQLProps();
				}
				return RecordBase<TLichsuHieuchinhDonthuocChitiet>.BaseSchema;
			}
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x001279D0 File Offset: 0x00125BD0
		private static void GetTableSchema()
		{
			if (!RecordBase<TLichsuHieuchinhDonthuocChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_lichsu_hieuchinh_donthuoc_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_hieuchinh";
				tableColumn.DataType = DbType.Int64;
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
				tableColumn2.ColumnName = "id_donthuoc";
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
				tableColumn3.ColumnName = "id_chitiet_donthuoc";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "id_thuoc";
				tableColumn4.DataType = DbType.Int32;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "((0))";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "soluong_cu";
				tableColumn5.DataType = DbType.Int32;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "soluong_moi";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<TLichsuHieuchinhDonthuocChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_lichsu_hieuchinh_donthuoc_chitiet", table);
			}
		}

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x060049A1 RID: 18849 RVA: 0x00127D08 File Offset: 0x00125F08
		// (set) Token: 0x060049A2 RID: 18850 RVA: 0x00127D25 File Offset: 0x00125F25
		[Bindable(true)]
		[XmlAttribute("IdHieuchinh")]
		public long IdHieuchinh
		{
			get
			{
				return base.GetColumnValue<long>(TLichsuHieuchinhDonthuocChitiet.Columns.IdHieuchinh);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.IdHieuchinh, value);
			}
		}

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x060049A3 RID: 18851 RVA: 0x00127D3C File Offset: 0x00125F3C
		// (set) Token: 0x060049A4 RID: 18852 RVA: 0x00127D59 File Offset: 0x00125F59
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public int IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x170018EE RID: 6382
		// (get) Token: 0x060049A5 RID: 18853 RVA: 0x00127D70 File Offset: 0x00125F70
		// (set) Token: 0x060049A6 RID: 18854 RVA: 0x00127D8D File Offset: 0x00125F8D
		[Bindable(true)]
		[XmlAttribute("IdChitietDonthuoc")]
		public int IdChitietDonthuoc
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.IdChitietDonthuoc);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.IdChitietDonthuoc, value);
			}
		}

		// Token: 0x170018EF RID: 6383
		// (get) Token: 0x060049A7 RID: 18855 RVA: 0x00127DA4 File Offset: 0x00125FA4
		// (set) Token: 0x060049A8 RID: 18856 RVA: 0x00127DC1 File Offset: 0x00125FC1
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170018F0 RID: 6384
		// (get) Token: 0x060049A9 RID: 18857 RVA: 0x00127DD8 File Offset: 0x00125FD8
		// (set) Token: 0x060049AA RID: 18858 RVA: 0x00127DF5 File Offset: 0x00125FF5
		[Bindable(true)]
		[XmlAttribute("SoluongCu")]
		public int SoluongCu
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.SoluongCu);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.SoluongCu, value);
			}
		}

		// Token: 0x170018F1 RID: 6385
		// (get) Token: 0x060049AB RID: 18859 RVA: 0x00127E0C File Offset: 0x0012600C
		// (set) Token: 0x060049AC RID: 18860 RVA: 0x00127E29 File Offset: 0x00126029
		[Bindable(true)]
		[XmlAttribute("SoluongMoi")]
		public int SoluongMoi
		{
			get
			{
				return base.GetColumnValue<int>(TLichsuHieuchinhDonthuocChitiet.Columns.SoluongMoi);
			}
			set
			{
				base.SetColumnValue(TLichsuHieuchinhDonthuocChitiet.Columns.SoluongMoi, value);
			}
		}

		// Token: 0x060049AD RID: 18861 RVA: 0x00127E40 File Offset: 0x00126040
		public static void Insert(long varIdHieuchinh, int varIdDonthuoc, int varIdChitietDonthuoc, int varIdThuoc, int varSoluongCu, int varSoluongMoi)
		{
			TLichsuHieuchinhDonthuocChitiet tlichsuHieuchinhDonthuocChitiet = new TLichsuHieuchinhDonthuocChitiet();
			tlichsuHieuchinhDonthuocChitiet.IdHieuchinh = varIdHieuchinh;
			tlichsuHieuchinhDonthuocChitiet.IdDonthuoc = varIdDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdChitietDonthuoc = varIdChitietDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdThuoc = varIdThuoc;
			tlichsuHieuchinhDonthuocChitiet.SoluongCu = varSoluongCu;
			tlichsuHieuchinhDonthuocChitiet.SoluongMoi = varSoluongMoi;
			if (HttpContext.Current != null)
			{
				tlichsuHieuchinhDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuHieuchinhDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060049AE RID: 18862 RVA: 0x00127EC8 File Offset: 0x001260C8
		public static void Update(long varIdHieuchinh, int varIdDonthuoc, int varIdChitietDonthuoc, int varIdThuoc, int varSoluongCu, int varSoluongMoi)
		{
			TLichsuHieuchinhDonthuocChitiet tlichsuHieuchinhDonthuocChitiet = new TLichsuHieuchinhDonthuocChitiet();
			tlichsuHieuchinhDonthuocChitiet.IdHieuchinh = varIdHieuchinh;
			tlichsuHieuchinhDonthuocChitiet.IdDonthuoc = varIdDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdChitietDonthuoc = varIdChitietDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdThuoc = varIdThuoc;
			tlichsuHieuchinhDonthuocChitiet.SoluongCu = varSoluongCu;
			tlichsuHieuchinhDonthuocChitiet.SoluongMoi = varSoluongMoi;
			tlichsuHieuchinhDonthuocChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tlichsuHieuchinhDonthuocChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tlichsuHieuchinhDonthuocChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170018F2 RID: 6386
		// (get) Token: 0x060049AF RID: 18863 RVA: 0x00127F58 File Offset: 0x00126158
		public static TableSchema.TableColumn IdHieuchinhColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x170018F3 RID: 6387
		// (get) Token: 0x060049B0 RID: 18864 RVA: 0x00127F7C File Offset: 0x0012617C
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170018F4 RID: 6388
		// (get) Token: 0x060049B1 RID: 18865 RVA: 0x00127FA0 File Offset: 0x001261A0
		public static TableSchema.TableColumn IdChitietDonthuocColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170018F5 RID: 6389
		// (get) Token: 0x060049B2 RID: 18866 RVA: 0x00127FC4 File Offset: 0x001261C4
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170018F6 RID: 6390
		// (get) Token: 0x060049B3 RID: 18867 RVA: 0x00127FE8 File Offset: 0x001261E8
		public static TableSchema.TableColumn SoluongCuColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170018F7 RID: 6391
		// (get) Token: 0x060049B4 RID: 18868 RVA: 0x0012800C File Offset: 0x0012620C
		public static TableSchema.TableColumn SoluongMoiColumn
		{
			get
			{
				return TLichsuHieuchinhDonthuocChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x060049B5 RID: 18869 RVA: 0x00128030 File Offset: 0x00126230
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060049B6 RID: 18870 RVA: 0x00128048 File Offset: 0x00126248
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060049B7 RID: 18871 RVA: 0x00128060 File Offset: 0x00126260
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060049B8 RID: 18872 RVA: 0x00128068 File Offset: 0x00126268
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060049B9 RID: 18873 RVA: 0x00128071 File Offset: 0x00126271
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060049BA RID: 18874 RVA: 0x0012807A File Offset: 0x0012627A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060049BB RID: 18875 RVA: 0x00128084 File Offset: 0x00126284
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060049BC RID: 18876 RVA: 0x0012809C File Offset: 0x0012629C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x001280B4 File Offset: 0x001262B4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060049BE RID: 18878 RVA: 0x001280CC File Offset: 0x001262CC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060049BF RID: 18879 RVA: 0x001280E4 File Offset: 0x001262E4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060049C0 RID: 18880 RVA: 0x001280FC File Offset: 0x001262FC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060049C1 RID: 18881 RVA: 0x00128113 File Offset: 0x00126313
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060049C2 RID: 18882 RVA: 0x0012811B File Offset: 0x0012631B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060049C3 RID: 18883 RVA: 0x00128123 File Offset: 0x00126323
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060049C4 RID: 18884 RVA: 0x0012812C File Offset: 0x0012632C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060049C5 RID: 18885 RVA: 0x00128144 File Offset: 0x00126344
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060049C6 RID: 18886 RVA: 0x0012815C File Offset: 0x0012635C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060049C7 RID: 18887 RVA: 0x00128174 File Offset: 0x00126374
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060049C8 RID: 18888 RVA: 0x0012818B File Offset: 0x0012638B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060049C9 RID: 18889 RVA: 0x00128198 File Offset: 0x00126398
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060049CA RID: 18890 RVA: 0x001281B0 File Offset: 0x001263B0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060049CB RID: 18891 RVA: 0x001281C8 File Offset: 0x001263C8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060049CC RID: 18892 RVA: 0x001281E0 File Offset: 0x001263E0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060049CD RID: 18893 RVA: 0x001281F8 File Offset: 0x001263F8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060049CE RID: 18894 RVA: 0x00128210 File Offset: 0x00126410
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060049CF RID: 18895 RVA: 0x0012821C File Offset: 0x0012641C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060049D0 RID: 18896 RVA: 0x00128233 File Offset: 0x00126433
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060049D1 RID: 18897 RVA: 0x0012823C File Offset: 0x0012643C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060049D2 RID: 18898 RVA: 0x00128248 File Offset: 0x00126448
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060049D3 RID: 18899 RVA: 0x0012825F File Offset: 0x0012645F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060049D4 RID: 18900 RVA: 0x00128267 File Offset: 0x00126467
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060049D5 RID: 18901 RVA: 0x0012826F File Offset: 0x0012646F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060049D6 RID: 18902 RVA: 0x00128278 File Offset: 0x00126478
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060049D7 RID: 18903 RVA: 0x0012828F File Offset: 0x0012648F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x060049D8 RID: 18904 RVA: 0x00128298 File Offset: 0x00126498
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060049D9 RID: 18905 RVA: 0x001282AF File Offset: 0x001264AF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x060049DA RID: 18906 RVA: 0x001282B8 File Offset: 0x001264B8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060049DB RID: 18907 RVA: 0x001282D0 File Offset: 0x001264D0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060049DC RID: 18908 RVA: 0x001282E8 File Offset: 0x001264E8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000254 RID: 596
		public struct Columns
		{
			// Token: 0x04000D83 RID: 3459
			public static string IdHieuchinh = "id_hieuchinh";

			// Token: 0x04000D84 RID: 3460
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000D85 RID: 3461
			public static string IdChitietDonthuoc = "id_chitiet_donthuoc";

			// Token: 0x04000D86 RID: 3462
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000D87 RID: 3463
			public static string SoluongCu = "soluong_cu";

			// Token: 0x04000D88 RID: 3464
			public static string SoluongMoi = "soluong_moi";
		}
	}
}
