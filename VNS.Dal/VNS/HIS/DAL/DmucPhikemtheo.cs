using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000063 RID: 99
	[Serializable]
	public class DmucPhikemtheo : ActiveRecord<DmucPhikemtheo>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000950 RID: 2384 RVA: 0x0001F628 File Offset: 0x0001D828
		public DmucPhikemtheo()
		{
			DmucPhikemtheo.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0001F647 File Offset: 0x0001D847
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0001F654 File Offset: 0x0001D854
		public DmucPhikemtheo(bool useDatabaseDefaults)
		{
			DmucPhikemtheo.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0001F686 File Offset: 0x0001D886
		public DmucPhikemtheo(object keyID)
		{
			DmucPhikemtheo.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0001F6A6 File Offset: 0x0001D8A6
		public DmucPhikemtheo(string columnName, object columnValue)
		{
			DmucPhikemtheo.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0001F6C7 File Offset: 0x0001D8C7
		protected static void SetSQLProps()
		{
			DmucPhikemtheo.GetTableSchema();
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0001F6D0 File Offset: 0x0001D8D0
		public static Query CreateQuery()
		{
			return new Query(DmucPhikemtheo.Schema);
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0001F6EC File Offset: 0x0001D8EC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucPhikemtheo>.BaseSchema == null)
				{
					DmucPhikemtheo.SetSQLProps();
				}
				return RecordBase<DmucPhikemtheo>.BaseSchema;
			}
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0001F718 File Offset: 0x0001D918
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucPhikemtheo>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_phikemtheo", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_khoakcb";
				tableColumn.DataType = DbType.Int16;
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
				tableColumn2.ColumnName = "id_phikemtheo";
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
				tableColumn3.ColumnName = "id_phikemtheongoaigio";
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
				RecordBase<DmucPhikemtheo>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_phikemtheo", table);
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x0001F8DC File Offset: 0x0001DADC
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x0001F8F9 File Offset: 0x0001DAF9
		[Bindable(true)]
		[XmlAttribute("IdKhoakcb")]
		public short IdKhoakcb
		{
			get
			{
				return base.GetColumnValue<short>(DmucPhikemtheo.Columns.IdKhoakcb);
			}
			set
			{
				base.SetColumnValue(DmucPhikemtheo.Columns.IdKhoakcb, value);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x0001F910 File Offset: 0x0001DB10
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x0001F92D File Offset: 0x0001DB2D
		[Bindable(true)]
		[XmlAttribute("IdPhikemtheo")]
		public int IdPhikemtheo
		{
			get
			{
				return base.GetColumnValue<int>(DmucPhikemtheo.Columns.IdPhikemtheo);
			}
			set
			{
				base.SetColumnValue(DmucPhikemtheo.Columns.IdPhikemtheo, value);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0001F944 File Offset: 0x0001DB44
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x0001F961 File Offset: 0x0001DB61
		[Bindable(true)]
		[XmlAttribute("IdPhikemtheongoaigio")]
		public int IdPhikemtheongoaigio
		{
			get
			{
				return base.GetColumnValue<int>(DmucPhikemtheo.Columns.IdPhikemtheongoaigio);
			}
			set
			{
				base.SetColumnValue(DmucPhikemtheo.Columns.IdPhikemtheongoaigio, value);
			}
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0001F978 File Offset: 0x0001DB78
		public static void Insert(short varIdKhoakcb, int varIdPhikemtheo, int varIdPhikemtheongoaigio)
		{
			DmucPhikemtheo dmucPhikemtheo = new DmucPhikemtheo();
			dmucPhikemtheo.IdKhoakcb = varIdKhoakcb;
			dmucPhikemtheo.IdPhikemtheo = varIdPhikemtheo;
			dmucPhikemtheo.IdPhikemtheongoaigio = varIdPhikemtheongoaigio;
			if (HttpContext.Current != null)
			{
				dmucPhikemtheo.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucPhikemtheo.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0001F9E4 File Offset: 0x0001DBE4
		public static void Update(short varIdKhoakcb, int varIdPhikemtheo, int varIdPhikemtheongoaigio)
		{
			DmucPhikemtheo dmucPhikemtheo = new DmucPhikemtheo();
			dmucPhikemtheo.IdKhoakcb = varIdKhoakcb;
			dmucPhikemtheo.IdPhikemtheo = varIdPhikemtheo;
			dmucPhikemtheo.IdPhikemtheongoaigio = varIdPhikemtheongoaigio;
			dmucPhikemtheo.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucPhikemtheo.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucPhikemtheo.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0001FA58 File Offset: 0x0001DC58
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return DmucPhikemtheo.Schema.Columns[0];
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0001FA7C File Offset: 0x0001DC7C
		public static TableSchema.TableColumn IdPhikemtheoColumn
		{
			get
			{
				return DmucPhikemtheo.Schema.Columns[1];
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0001FAA0 File Offset: 0x0001DCA0
		public static TableSchema.TableColumn IdPhikemtheongoaigioColumn
		{
			get
			{
				return DmucPhikemtheo.Schema.Columns[2];
			}
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0001FAC4 File Offset: 0x0001DCC4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0001FADC File Offset: 0x0001DCDC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0001FAF4 File Offset: 0x0001DCF4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0001FAFC File Offset: 0x0001DCFC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0001FB05 File Offset: 0x0001DD05
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0001FB0E File Offset: 0x0001DD0E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0001FB18 File Offset: 0x0001DD18
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0001FB30 File Offset: 0x0001DD30
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0001FB48 File Offset: 0x0001DD48
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0001FB60 File Offset: 0x0001DD60
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0001FB78 File Offset: 0x0001DD78
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0001FB90 File Offset: 0x0001DD90
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0001FBA7 File Offset: 0x0001DDA7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0001FBAF File Offset: 0x0001DDAF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0001FBB7 File Offset: 0x0001DDB7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0001FBC0 File Offset: 0x0001DDC0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0001FBD8 File Offset: 0x0001DDD8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0001FBF0 File Offset: 0x0001DDF0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0001FC08 File Offset: 0x0001DE08
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0001FC1F File Offset: 0x0001DE1F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0001FC2C File Offset: 0x0001DE2C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0001FC44 File Offset: 0x0001DE44
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0001FC5C File Offset: 0x0001DE5C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0001FC74 File Offset: 0x0001DE74
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0001FC8C File Offset: 0x0001DE8C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0001FCA4 File Offset: 0x0001DEA4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0001FCB0 File Offset: 0x0001DEB0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0001FCC7 File Offset: 0x0001DEC7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0001FCD0 File Offset: 0x0001DED0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0001FCDC File Offset: 0x0001DEDC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0001FCF3 File Offset: 0x0001DEF3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0001FCFB File Offset: 0x0001DEFB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0001FD03 File Offset: 0x0001DF03
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0001FD0C File Offset: 0x0001DF0C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0001FD23 File Offset: 0x0001DF23
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0001FD2C File Offset: 0x0001DF2C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0001FD43 File Offset: 0x0001DF43
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0001FD4C File Offset: 0x0001DF4C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0001FD64 File Offset: 0x0001DF64
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0001FD7C File Offset: 0x0001DF7C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000064 RID: 100
		public struct Columns
		{
			// Token: 0x040001EB RID: 491
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x040001EC RID: 492
			public static string IdPhikemtheo = "id_phikemtheo";

			// Token: 0x040001ED RID: 493
			public static string IdPhikemtheongoaigio = "id_phikemtheongoaigio";
		}
	}
}
