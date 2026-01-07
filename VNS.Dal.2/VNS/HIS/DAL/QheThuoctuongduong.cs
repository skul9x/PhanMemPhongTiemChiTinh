using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CF RID: 463
	[Serializable]
	public class QheThuoctuongduong : ActiveRecord<QheThuoctuongduong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003BD3 RID: 15315 RVA: 0x000DF6E0 File Offset: 0x000DD8E0
		public QheThuoctuongduong()
		{
			QheThuoctuongduong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x000DF6FF File Offset: 0x000DD8FF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x000DF70C File Offset: 0x000DD90C
		public QheThuoctuongduong(bool useDatabaseDefaults)
		{
			QheThuoctuongduong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x000DF73E File Offset: 0x000DD93E
		public QheThuoctuongduong(object keyID)
		{
			QheThuoctuongduong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x000DF75E File Offset: 0x000DD95E
		public QheThuoctuongduong(string columnName, object columnValue)
		{
			QheThuoctuongduong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003BD8 RID: 15320 RVA: 0x000DF77F File Offset: 0x000DD97F
		protected static void SetSQLProps()
		{
			QheThuoctuongduong.GetTableSchema();
		}

		// Token: 0x06003BD9 RID: 15321 RVA: 0x000DF788 File Offset: 0x000DD988
		public static Query CreateQuery()
		{
			return new Query(QheThuoctuongduong.Schema);
		}

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x06003BDA RID: 15322 RVA: 0x000DF7A4 File Offset: 0x000DD9A4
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

		// Token: 0x06003BDB RID: 15323 RVA: 0x000DF7D0 File Offset: 0x000DD9D0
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

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06003BDC RID: 15324 RVA: 0x000DF920 File Offset: 0x000DDB20
		// (set) Token: 0x06003BDD RID: 15325 RVA: 0x000DF93D File Offset: 0x000DDB3D
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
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

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x06003BDE RID: 15326 RVA: 0x000DF954 File Offset: 0x000DDB54
		// (set) Token: 0x06003BDF RID: 15327 RVA: 0x000DF971 File Offset: 0x000DDB71
		[XmlAttribute("IdThuoctuongduong")]
		[Bindable(true)]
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

		// Token: 0x06003BE0 RID: 15328 RVA: 0x000DF988 File Offset: 0x000DDB88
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

		// Token: 0x06003BE1 RID: 15329 RVA: 0x000DF9EC File Offset: 0x000DDBEC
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

		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06003BE2 RID: 15330 RVA: 0x000DFA58 File Offset: 0x000DDC58
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return QheThuoctuongduong.Schema.Columns[0];
			}
		}

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x000DFA7C File Offset: 0x000DDC7C
		public static TableSchema.TableColumn IdThuoctuongduongColumn
		{
			get
			{
				return QheThuoctuongduong.Schema.Columns[1];
			}
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x000DFAA0 File Offset: 0x000DDCA0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003BE5 RID: 15333 RVA: 0x000DFAB8 File Offset: 0x000DDCB8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003BE6 RID: 15334 RVA: 0x000DFAD0 File Offset: 0x000DDCD0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x000DFAD8 File Offset: 0x000DDCD8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x000DFAE1 File Offset: 0x000DDCE1
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x000DFAEA File Offset: 0x000DDCEA
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x000DFAF4 File Offset: 0x000DDCF4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x000DFB0C File Offset: 0x000DDD0C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x000DFB24 File Offset: 0x000DDD24
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003BED RID: 15341 RVA: 0x000DFB3C File Offset: 0x000DDD3C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003BEE RID: 15342 RVA: 0x000DFB54 File Offset: 0x000DDD54
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003BEF RID: 15343 RVA: 0x000DFB6C File Offset: 0x000DDD6C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003BF0 RID: 15344 RVA: 0x000DFB83 File Offset: 0x000DDD83
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x000DFB8B File Offset: 0x000DDD8B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x000DFB93 File Offset: 0x000DDD93
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x000DFB9C File Offset: 0x000DDD9C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x000DFBB4 File Offset: 0x000DDDB4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003BF5 RID: 15349 RVA: 0x000DFBCC File Offset: 0x000DDDCC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003BF6 RID: 15350 RVA: 0x000DFBE4 File Offset: 0x000DDDE4
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003BF7 RID: 15351 RVA: 0x000DFBFB File Offset: 0x000DDDFB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003BF8 RID: 15352 RVA: 0x000DFC08 File Offset: 0x000DDE08
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003BF9 RID: 15353 RVA: 0x000DFC20 File Offset: 0x000DDE20
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x000DFC38 File Offset: 0x000DDE38
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x000DFC50 File Offset: 0x000DDE50
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x000DFC68 File Offset: 0x000DDE68
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x000DFC80 File Offset: 0x000DDE80
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x000DFC8C File Offset: 0x000DDE8C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x000DFCA3 File Offset: 0x000DDEA3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x000DFCAC File Offset: 0x000DDEAC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x000DFCB8 File Offset: 0x000DDEB8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x000DFCCF File Offset: 0x000DDECF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003C03 RID: 15363 RVA: 0x000DFCD7 File Offset: 0x000DDED7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x000DFCDF File Offset: 0x000DDEDF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x000DFCE8 File Offset: 0x000DDEE8
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x000DFCFF File Offset: 0x000DDEFF
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x000DFD08 File Offset: 0x000DDF08
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x000DFD1F File Offset: 0x000DDF1F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x000DFD28 File Offset: 0x000DDF28
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x000DFD40 File Offset: 0x000DDF40
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x000DFD58 File Offset: 0x000DDF58
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001D0 RID: 464
		public struct Columns
		{
			// Token: 0x04000C1F RID: 3103
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000C20 RID: 3104
			public static string IdThuoctuongduong = "id_thuoctuongduong";
		}
	}
}
