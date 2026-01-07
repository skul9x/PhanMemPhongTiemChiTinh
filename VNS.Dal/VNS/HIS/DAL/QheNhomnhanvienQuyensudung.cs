using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000143 RID: 323
	[Serializable]
	public class QheNhomnhanvienQuyensudung : ActiveRecord<QheNhomnhanvienQuyensudung>, IActiveRecord, IRecordBase
	{
		// Token: 0x060027FC RID: 10236 RVA: 0x00093D68 File Offset: 0x00091F68
		public QheNhomnhanvienQuyensudung()
		{
			QheNhomnhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x00093D87 File Offset: 0x00091F87
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x00093D94 File Offset: 0x00091F94
		public QheNhomnhanvienQuyensudung(bool useDatabaseDefaults)
		{
			QheNhomnhanvienQuyensudung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x00093DC6 File Offset: 0x00091FC6
		public QheNhomnhanvienQuyensudung(object keyID)
		{
			QheNhomnhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x00093DE6 File Offset: 0x00091FE6
		public QheNhomnhanvienQuyensudung(string columnName, object columnValue)
		{
			QheNhomnhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x00093E07 File Offset: 0x00092007
		protected static void SetSQLProps()
		{
			QheNhomnhanvienQuyensudung.GetTableSchema();
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x00093E10 File Offset: 0x00092010
		public static Query CreateQuery()
		{
			return new Query(QheNhomnhanvienQuyensudung.Schema);
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06002803 RID: 10243 RVA: 0x00093E2C File Offset: 0x0009202C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheNhomnhanvienQuyensudung>.BaseSchema == null)
				{
					QheNhomnhanvienQuyensudung.SetSQLProps();
				}
				return RecordBase<QheNhomnhanvienQuyensudung>.BaseSchema;
			}
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x00093E58 File Offset: 0x00092058
		private static void GetTableSchema()
		{
			if (!RecordBase<QheNhomnhanvienQuyensudung>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_nhomnhanvien_quyensudung", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "ma_nhom";
				tableColumn.DataType = DbType.String;
				tableColumn.MaxLength = 20;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "ma_quyen";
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
				RecordBase<QheNhomnhanvienQuyensudung>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_nhomnhanvien_quyensudung", table);
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06002805 RID: 10245 RVA: 0x00093FA8 File Offset: 0x000921A8
		// (set) Token: 0x06002806 RID: 10246 RVA: 0x00093FC5 File Offset: 0x000921C5
		[Bindable(true)]
		[XmlAttribute("MaNhom")]
		public string MaNhom
		{
			get
			{
				return base.GetColumnValue<string>(QheNhomnhanvienQuyensudung.Columns.MaNhom);
			}
			set
			{
				base.SetColumnValue(QheNhomnhanvienQuyensudung.Columns.MaNhom, value);
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x00093FD8 File Offset: 0x000921D8
		// (set) Token: 0x06002808 RID: 10248 RVA: 0x00093FF5 File Offset: 0x000921F5
		[Bindable(true)]
		[XmlAttribute("MaQuyen")]
		public string MaQuyen
		{
			get
			{
				return base.GetColumnValue<string>(QheNhomnhanvienQuyensudung.Columns.MaQuyen);
			}
			set
			{
				base.SetColumnValue(QheNhomnhanvienQuyensudung.Columns.MaQuyen, value);
			}
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x00094008 File Offset: 0x00092208
		public static void Insert(string varMaNhom, string varMaQuyen)
		{
			QheNhomnhanvienQuyensudung qheNhomnhanvienQuyensudung = new QheNhomnhanvienQuyensudung();
			qheNhomnhanvienQuyensudung.MaNhom = varMaNhom;
			qheNhomnhanvienQuyensudung.MaQuyen = varMaQuyen;
			if (HttpContext.Current != null)
			{
				qheNhomnhanvienQuyensudung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheNhomnhanvienQuyensudung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x0009406C File Offset: 0x0009226C
		public static void Update(string varMaNhom, string varMaQuyen)
		{
			QheNhomnhanvienQuyensudung qheNhomnhanvienQuyensudung = new QheNhomnhanvienQuyensudung();
			qheNhomnhanvienQuyensudung.MaNhom = varMaNhom;
			qheNhomnhanvienQuyensudung.MaQuyen = varMaQuyen;
			qheNhomnhanvienQuyensudung.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheNhomnhanvienQuyensudung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheNhomnhanvienQuyensudung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x000940D8 File Offset: 0x000922D8
		public static TableSchema.TableColumn MaNhomColumn
		{
			get
			{
				return QheNhomnhanvienQuyensudung.Schema.Columns[0];
			}
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x000940FC File Offset: 0x000922FC
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return QheNhomnhanvienQuyensudung.Schema.Columns[1];
			}
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x00094120 File Offset: 0x00092320
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x00094138 File Offset: 0x00092338
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x00094150 File Offset: 0x00092350
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x00094158 File Offset: 0x00092358
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x00094161 File Offset: 0x00092361
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x0009416A File Offset: 0x0009236A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x00094174 File Offset: 0x00092374
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x0009418C File Offset: 0x0009238C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x000941A4 File Offset: 0x000923A4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x000941BC File Offset: 0x000923BC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x000941D4 File Offset: 0x000923D4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x000941EC File Offset: 0x000923EC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x00094203 File Offset: 0x00092403
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600281A RID: 10266 RVA: 0x0009420B File Offset: 0x0009240B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x00094213 File Offset: 0x00092413
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x0009421C File Offset: 0x0009241C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x00094234 File Offset: 0x00092434
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x0009424C File Offset: 0x0009244C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x00094264 File Offset: 0x00092464
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0009427B File Offset: 0x0009247B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x00094288 File Offset: 0x00092488
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x000942A0 File Offset: 0x000924A0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x000942B8 File Offset: 0x000924B8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x000942D0 File Offset: 0x000924D0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x000942E8 File Offset: 0x000924E8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x00094300 File Offset: 0x00092500
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x0009430C File Offset: 0x0009250C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x00094323 File Offset: 0x00092523
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x0009432C File Offset: 0x0009252C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x00094338 File Offset: 0x00092538
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x0009434F File Offset: 0x0009254F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x00094357 File Offset: 0x00092557
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0009435F File Offset: 0x0009255F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x00094368 File Offset: 0x00092568
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x0009437F File Offset: 0x0009257F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x00094388 File Offset: 0x00092588
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x0009439F File Offset: 0x0009259F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000943A8 File Offset: 0x000925A8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x000943C0 File Offset: 0x000925C0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x000943D8 File Offset: 0x000925D8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000144 RID: 324
		public struct Columns
		{
			// Token: 0x040007F8 RID: 2040
			public static string MaNhom = "ma_nhom";

			// Token: 0x040007F9 RID: 2041
			public static string MaQuyen = "ma_quyen";
		}
	}
}
