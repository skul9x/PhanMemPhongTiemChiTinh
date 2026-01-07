using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007B RID: 123
	[Serializable]
	public class DmucPhikemtheo : ActiveRecord<DmucPhikemtheo>, IActiveRecord, IRecordBase
	{
		// Token: 0x06000BD2 RID: 3026 RVA: 0x000271B4 File Offset: 0x000253B4
		public DmucPhikemtheo()
		{
			DmucPhikemtheo.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000271D3 File Offset: 0x000253D3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000271E0 File Offset: 0x000253E0
		public DmucPhikemtheo(bool useDatabaseDefaults)
		{
			DmucPhikemtheo.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00027212 File Offset: 0x00025412
		public DmucPhikemtheo(object keyID)
		{
			DmucPhikemtheo.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00027232 File Offset: 0x00025432
		public DmucPhikemtheo(string columnName, object columnValue)
		{
			DmucPhikemtheo.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00027253 File Offset: 0x00025453
		protected static void SetSQLProps()
		{
			DmucPhikemtheo.GetTableSchema();
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0002725C File Offset: 0x0002545C
		public static Query CreateQuery()
		{
			return new Query(DmucPhikemtheo.Schema);
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00027278 File Offset: 0x00025478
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

		// Token: 0x06000BDA RID: 3034 RVA: 0x000272A4 File Offset: 0x000254A4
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

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00027468 File Offset: 0x00025668
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x00027485 File Offset: 0x00025685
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

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x0002749C File Offset: 0x0002569C
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x000274B9 File Offset: 0x000256B9
		[XmlAttribute("IdPhikemtheo")]
		[Bindable(true)]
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

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x000274D0 File Offset: 0x000256D0
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x000274ED File Offset: 0x000256ED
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

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00027504 File Offset: 0x00025704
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

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00027570 File Offset: 0x00025770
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

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x000275E4 File Offset: 0x000257E4
		public static TableSchema.TableColumn IdKhoakcbColumn
		{
			get
			{
				return DmucPhikemtheo.Schema.Columns[0];
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x00027608 File Offset: 0x00025808
		public static TableSchema.TableColumn IdPhikemtheoColumn
		{
			get
			{
				return DmucPhikemtheo.Schema.Columns[1];
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x0002762C File Offset: 0x0002582C
		public static TableSchema.TableColumn IdPhikemtheongoaigioColumn
		{
			get
			{
				return DmucPhikemtheo.Schema.Columns[2];
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00027650 File Offset: 0x00025850
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00027668 File Offset: 0x00025868
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00027680 File Offset: 0x00025880
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00027688 File Offset: 0x00025888
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00027691 File Offset: 0x00025891
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0002769A File Offset: 0x0002589A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x000276A4 File Offset: 0x000258A4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x000276BC File Offset: 0x000258BC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000276D4 File Offset: 0x000258D4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x000276EC File Offset: 0x000258EC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00027704 File Offset: 0x00025904
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0002771C File Offset: 0x0002591C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00027733 File Offset: 0x00025933
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0002773B File Offset: 0x0002593B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00027743 File Offset: 0x00025943
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0002774C File Offset: 0x0002594C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00027764 File Offset: 0x00025964
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0002777C File Offset: 0x0002597C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00027794 File Offset: 0x00025994
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x000277AB File Offset: 0x000259AB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x000277B8 File Offset: 0x000259B8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x000277D0 File Offset: 0x000259D0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x000277E8 File Offset: 0x000259E8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00027800 File Offset: 0x00025A00
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00027818 File Offset: 0x00025A18
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00027830 File Offset: 0x00025A30
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0002783C File Offset: 0x00025A3C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00027853 File Offset: 0x00025A53
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0002785C File Offset: 0x00025A5C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00027868 File Offset: 0x00025A68
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0002787F File Offset: 0x00025A7F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00027887 File Offset: 0x00025A87
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0002788F File Offset: 0x00025A8F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00027898 File Offset: 0x00025A98
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x000278AF File Offset: 0x00025AAF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x000278B8 File Offset: 0x00025AB8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x000278CF File Offset: 0x00025ACF
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x000278D8 File Offset: 0x00025AD8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000278F0 File Offset: 0x00025AF0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00027908 File Offset: 0x00025B08
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200007C RID: 124
		public struct Columns
		{
			// Token: 0x04000275 RID: 629
			public static string IdKhoakcb = "id_khoakcb";

			// Token: 0x04000276 RID: 630
			public static string IdPhikemtheo = "id_phikemtheo";

			// Token: 0x04000277 RID: 631
			public static string IdPhikemtheongoaigio = "id_phikemtheongoaigio";
		}
	}
}
