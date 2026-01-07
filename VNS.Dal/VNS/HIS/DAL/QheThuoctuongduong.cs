using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000147 RID: 327
	[Serializable]
	public class QheThuoctuongduong : ActiveRecord<QheThuoctuongduong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002842 RID: 10306 RVA: 0x0009471C File Offset: 0x0009291C
		public QheThuoctuongduong()
		{
			QheThuoctuongduong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x0009473B File Offset: 0x0009293B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x00094748 File Offset: 0x00092948
		public QheThuoctuongduong(bool useDatabaseDefaults)
		{
			QheThuoctuongduong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002845 RID: 10309 RVA: 0x0009477A File Offset: 0x0009297A
		public QheThuoctuongduong(object keyID)
		{
			QheThuoctuongduong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x0009479A File Offset: 0x0009299A
		public QheThuoctuongduong(string columnName, object columnValue)
		{
			QheThuoctuongduong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x000947BB File Offset: 0x000929BB
		protected static void SetSQLProps()
		{
			QheThuoctuongduong.GetTableSchema();
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x000947C4 File Offset: 0x000929C4
		public static Query CreateQuery()
		{
			return new Query(QheThuoctuongduong.Schema);
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06002849 RID: 10313 RVA: 0x000947E0 File Offset: 0x000929E0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheThuoctuongduong>.BaseSchema == null)
				{
					QheThuoctuongduong.SetSQLProps();
				}
				return RecordBase<QheThuoctuongduong>.BaseSchema;
			}
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x0009480C File Offset: 0x00092A0C
		private static void GetTableSchema()
		{
			if (!RecordBase<QheThuoctuongduong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_thuoctuongduong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thuoc";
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
				tableColumn2.ColumnName = "id_thuoctuongduong";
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
				RecordBase<QheThuoctuongduong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_thuoctuongduong", table);
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x0009495C File Offset: 0x00092B5C
		// (set) Token: 0x0600284C RID: 10316 RVA: 0x00094979 File Offset: 0x00092B79
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(QheThuoctuongduong.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(QheThuoctuongduong.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x00094990 File Offset: 0x00092B90
		// (set) Token: 0x0600284E RID: 10318 RVA: 0x000949AD File Offset: 0x00092BAD
		[Bindable(true)]
		[XmlAttribute("IdThuoctuongduong")]
		public int IdThuoctuongduong
		{
			get
			{
				return base.GetColumnValue<int>(QheThuoctuongduong.Columns.IdThuoctuongduong);
			}
			set
			{
				base.SetColumnValue(QheThuoctuongduong.Columns.IdThuoctuongduong, value);
			}
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x000949C4 File Offset: 0x00092BC4
		public static void Insert(int varIdThuoc, int varIdThuoctuongduong)
		{
			QheThuoctuongduong qheThuoctuongduong = new QheThuoctuongduong();
			qheThuoctuongduong.IdThuoc = varIdThuoc;
			qheThuoctuongduong.IdThuoctuongduong = varIdThuoctuongduong;
			if (HttpContext.Current != null)
			{
				qheThuoctuongduong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheThuoctuongduong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x00094A28 File Offset: 0x00092C28
		public static void Update(int varIdThuoc, int varIdThuoctuongduong)
		{
			QheThuoctuongduong qheThuoctuongduong = new QheThuoctuongduong();
			qheThuoctuongduong.IdThuoc = varIdThuoc;
			qheThuoctuongduong.IdThuoctuongduong = varIdThuoctuongduong;
			qheThuoctuongduong.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheThuoctuongduong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheThuoctuongduong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x00094A94 File Offset: 0x00092C94
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return QheThuoctuongduong.Schema.Columns[0];
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06002852 RID: 10322 RVA: 0x00094AB8 File Offset: 0x00092CB8
		public static TableSchema.TableColumn IdThuoctuongduongColumn
		{
			get
			{
				return QheThuoctuongduong.Schema.Columns[1];
			}
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x00094ADC File Offset: 0x00092CDC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x00094AF4 File Offset: 0x00092CF4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x00094B0C File Offset: 0x00092D0C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x00094B14 File Offset: 0x00092D14
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x00094B1D File Offset: 0x00092D1D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x00094B26 File Offset: 0x00092D26
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x00094B30 File Offset: 0x00092D30
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x00094B48 File Offset: 0x00092D48
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x00094B60 File Offset: 0x00092D60
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x00094B78 File Offset: 0x00092D78
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x00094B90 File Offset: 0x00092D90
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x00094BA8 File Offset: 0x00092DA8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600285F RID: 10335 RVA: 0x00094BBF File Offset: 0x00092DBF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x00094BC7 File Offset: 0x00092DC7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x00094BCF File Offset: 0x00092DCF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x00094BD8 File Offset: 0x00092DD8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002863 RID: 10339 RVA: 0x00094BF0 File Offset: 0x00092DF0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x00094C08 File Offset: 0x00092E08
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x00094C20 File Offset: 0x00092E20
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x00094C37 File Offset: 0x00092E37
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x00094C44 File Offset: 0x00092E44
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x00094C5C File Offset: 0x00092E5C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x00094C74 File Offset: 0x00092E74
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x00094C8C File Offset: 0x00092E8C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x00094CA4 File Offset: 0x00092EA4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x00094CBC File Offset: 0x00092EBC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x00094CC8 File Offset: 0x00092EC8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x00094CDF File Offset: 0x00092EDF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x00094CE8 File Offset: 0x00092EE8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x00094CF4 File Offset: 0x00092EF4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x00094D0B File Offset: 0x00092F0B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x00094D13 File Offset: 0x00092F13
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x00094D1B File Offset: 0x00092F1B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x00094D24 File Offset: 0x00092F24
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x00094D3B File Offset: 0x00092F3B
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x00094D44 File Offset: 0x00092F44
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x00094D5B File Offset: 0x00092F5B
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x00094D64 File Offset: 0x00092F64
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x00094D7C File Offset: 0x00092F7C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x00094D94 File Offset: 0x00092F94
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000148 RID: 328
		public struct Columns
		{
			// Token: 0x040007FC RID: 2044
			public static string IdThuoc = "id_thuoc";

			// Token: 0x040007FD RID: 2045
			public static string IdThuoctuongduong = "id_thuoctuongduong";
		}
	}
}
