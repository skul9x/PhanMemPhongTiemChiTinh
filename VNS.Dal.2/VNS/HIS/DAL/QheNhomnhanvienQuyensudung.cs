using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CB RID: 459
	[Serializable]
	public class QheNhomnhanvienQuyensudung : ActiveRecord<QheNhomnhanvienQuyensudung>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003B8D RID: 15245 RVA: 0x000DED2C File Offset: 0x000DCF2C
		public QheNhomnhanvienQuyensudung()
		{
			QheNhomnhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003B8E RID: 15246 RVA: 0x000DED4B File Offset: 0x000DCF4B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003B8F RID: 15247 RVA: 0x000DED58 File Offset: 0x000DCF58
		public QheNhomnhanvienQuyensudung(bool useDatabaseDefaults)
		{
			QheNhomnhanvienQuyensudung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003B90 RID: 15248 RVA: 0x000DED8A File Offset: 0x000DCF8A
		public QheNhomnhanvienQuyensudung(object keyID)
		{
			QheNhomnhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x000DEDAA File Offset: 0x000DCFAA
		public QheNhomnhanvienQuyensudung(string columnName, object columnValue)
		{
			QheNhomnhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x000DEDCB File Offset: 0x000DCFCB
		protected static void SetSQLProps()
		{
			QheNhomnhanvienQuyensudung.GetTableSchema();
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x000DEDD4 File Offset: 0x000DCFD4
		public static Query CreateQuery()
		{
			return new Query(QheNhomnhanvienQuyensudung.Schema);
		}

		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x06003B94 RID: 15252 RVA: 0x000DEDF0 File Offset: 0x000DCFF0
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

		// Token: 0x06003B95 RID: 15253 RVA: 0x000DEE1C File Offset: 0x000DD01C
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

		// Token: 0x1700165D RID: 5725
		// (get) Token: 0x06003B96 RID: 15254 RVA: 0x000DEF6C File Offset: 0x000DD16C
		// (set) Token: 0x06003B97 RID: 15255 RVA: 0x000DEF89 File Offset: 0x000DD189
		[XmlAttribute("MaNhom")]
		[Bindable(true)]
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

		// Token: 0x1700165E RID: 5726
		// (get) Token: 0x06003B98 RID: 15256 RVA: 0x000DEF9C File Offset: 0x000DD19C
		// (set) Token: 0x06003B99 RID: 15257 RVA: 0x000DEFB9 File Offset: 0x000DD1B9
		[XmlAttribute("MaQuyen")]
		[Bindable(true)]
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

		// Token: 0x06003B9A RID: 15258 RVA: 0x000DEFCC File Offset: 0x000DD1CC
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

		// Token: 0x06003B9B RID: 15259 RVA: 0x000DF030 File Offset: 0x000DD230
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

		// Token: 0x1700165F RID: 5727
		// (get) Token: 0x06003B9C RID: 15260 RVA: 0x000DF09C File Offset: 0x000DD29C
		public static TableSchema.TableColumn MaNhomColumn
		{
			get
			{
				return QheNhomnhanvienQuyensudung.Schema.Columns[0];
			}
		}

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x06003B9D RID: 15261 RVA: 0x000DF0C0 File Offset: 0x000DD2C0
		public static TableSchema.TableColumn MaQuyenColumn
		{
			get
			{
				return QheNhomnhanvienQuyensudung.Schema.Columns[1];
			}
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x000DF0E4 File Offset: 0x000DD2E4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003B9F RID: 15263 RVA: 0x000DF0FC File Offset: 0x000DD2FC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x000DF114 File Offset: 0x000DD314
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x000DF11C File Offset: 0x000DD31C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BA2 RID: 15266 RVA: 0x000DF125 File Offset: 0x000DD325
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BA3 RID: 15267 RVA: 0x000DF12E File Offset: 0x000DD32E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x000DF138 File Offset: 0x000DD338
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x000DF150 File Offset: 0x000DD350
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x000DF168 File Offset: 0x000DD368
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x000DF180 File Offset: 0x000DD380
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x000DF198 File Offset: 0x000DD398
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003BA9 RID: 15273 RVA: 0x000DF1B0 File Offset: 0x000DD3B0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003BAA RID: 15274 RVA: 0x000DF1C7 File Offset: 0x000DD3C7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003BAB RID: 15275 RVA: 0x000DF1CF File Offset: 0x000DD3CF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003BAC RID: 15276 RVA: 0x000DF1D7 File Offset: 0x000DD3D7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003BAD RID: 15277 RVA: 0x000DF1E0 File Offset: 0x000DD3E0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x000DF1F8 File Offset: 0x000DD3F8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003BAF RID: 15279 RVA: 0x000DF210 File Offset: 0x000DD410
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x000DF228 File Offset: 0x000DD428
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003BB1 RID: 15281 RVA: 0x000DF23F File Offset: 0x000DD43F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003BB2 RID: 15282 RVA: 0x000DF24C File Offset: 0x000DD44C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003BB3 RID: 15283 RVA: 0x000DF264 File Offset: 0x000DD464
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x000DF27C File Offset: 0x000DD47C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x000DF294 File Offset: 0x000DD494
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x000DF2AC File Offset: 0x000DD4AC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003BB7 RID: 15287 RVA: 0x000DF2C4 File Offset: 0x000DD4C4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x000DF2D0 File Offset: 0x000DD4D0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x000DF2E7 File Offset: 0x000DD4E7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x000DF2F0 File Offset: 0x000DD4F0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x000DF2FC File Offset: 0x000DD4FC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x000DF313 File Offset: 0x000DD513
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x000DF31B File Offset: 0x000DD51B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x000DF323 File Offset: 0x000DD523
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x000DF32C File Offset: 0x000DD52C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x000DF343 File Offset: 0x000DD543
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003BC1 RID: 15297 RVA: 0x000DF34C File Offset: 0x000DD54C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003BC2 RID: 15298 RVA: 0x000DF363 File Offset: 0x000DD563
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x000DF36C File Offset: 0x000DD56C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x000DF384 File Offset: 0x000DD584
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003BC5 RID: 15301 RVA: 0x000DF39C File Offset: 0x000DD59C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001CC RID: 460
		public struct Columns
		{
			// Token: 0x04000C1B RID: 3099
			public static string MaNhom = "ma_nhom";

			// Token: 0x04000C1C RID: 3100
			public static string MaQuyen = "ma_quyen";
		}
	}
}
