using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C3 RID: 451
	[Serializable]
	public class QheNhanvienKho : ActiveRecord<QheNhanvienKho>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003AFB RID: 15099 RVA: 0x000DD7C0 File Offset: 0x000DB9C0
		public QheNhanvienKho()
		{
			QheNhanvienKho.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x000DD7DF File Offset: 0x000DB9DF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x000DD7EC File Offset: 0x000DB9EC
		public QheNhanvienKho(bool useDatabaseDefaults)
		{
			QheNhanvienKho.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x000DD81E File Offset: 0x000DBA1E
		public QheNhanvienKho(object keyID)
		{
			QheNhanvienKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x000DD83E File Offset: 0x000DBA3E
		public QheNhanvienKho(string columnName, object columnValue)
		{
			QheNhanvienKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x000DD85F File Offset: 0x000DBA5F
		protected static void SetSQLProps()
		{
			QheNhanvienKho.GetTableSchema();
		}

		// Token: 0x06003B01 RID: 15105 RVA: 0x000DD868 File Offset: 0x000DBA68
		public static Query CreateQuery()
		{
			return new Query(QheNhanvienKho.Schema);
		}

		// Token: 0x1700164C RID: 5708
		// (get) Token: 0x06003B02 RID: 15106 RVA: 0x000DD884 File Offset: 0x000DBA84
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheNhanvienKho>.BaseSchema == null)
				{
					QheNhanvienKho.SetSQLProps();
				}
				return RecordBase<QheNhanvienKho>.BaseSchema;
			}
		}

		// Token: 0x06003B03 RID: 15107 RVA: 0x000DD8B0 File Offset: 0x000DBAB0
		private static void GetTableSchema()
		{
			if (!RecordBase<QheNhanvienKho>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_nhanvien_kho", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_nhanvien";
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
				tableColumn2.ColumnName = "id_kho";
				tableColumn2.DataType = DbType.Int16;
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
				tableColumn3.ColumnName = "mota_them";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<QheNhanvienKho>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_nhanvien_kho", table);
			}
		}

		// Token: 0x1700164D RID: 5709
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x000DDA74 File Offset: 0x000DBC74
		// (set) Token: 0x06003B05 RID: 15109 RVA: 0x000DDA91 File Offset: 0x000DBC91
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
		public short IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short>(QheNhanvienKho.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(QheNhanvienKho.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x1700164E RID: 5710
		// (get) Token: 0x06003B06 RID: 15110 RVA: 0x000DDAA8 File Offset: 0x000DBCA8
		// (set) Token: 0x06003B07 RID: 15111 RVA: 0x000DDAC5 File Offset: 0x000DBCC5
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public short IdKho
		{
			get
			{
				return base.GetColumnValue<short>(QheNhanvienKho.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(QheNhanvienKho.Columns.IdKho, value);
			}
		}

		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x06003B08 RID: 15112 RVA: 0x000DDADC File Offset: 0x000DBCDC
		// (set) Token: 0x06003B09 RID: 15113 RVA: 0x000DDAF9 File Offset: 0x000DBCF9
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(QheNhanvienKho.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(QheNhanvienKho.Columns.MotaThem, value);
			}
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x000DDB0C File Offset: 0x000DBD0C
		public static void Insert(short varIdNhanvien, short varIdKho, string varMotaThem)
		{
			QheNhanvienKho qheNhanvienKho = new QheNhanvienKho();
			qheNhanvienKho.IdNhanvien = varIdNhanvien;
			qheNhanvienKho.IdKho = varIdKho;
			qheNhanvienKho.MotaThem = varMotaThem;
			if (HttpContext.Current != null)
			{
				qheNhanvienKho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheNhanvienKho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003B0B RID: 15115 RVA: 0x000DDB78 File Offset: 0x000DBD78
		public static void Update(short varIdNhanvien, short varIdKho, string varMotaThem)
		{
			QheNhanvienKho qheNhanvienKho = new QheNhanvienKho();
			qheNhanvienKho.IdNhanvien = varIdNhanvien;
			qheNhanvienKho.IdKho = varIdKho;
			qheNhanvienKho.MotaThem = varMotaThem;
			qheNhanvienKho.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheNhanvienKho.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheNhanvienKho.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x06003B0C RID: 15116 RVA: 0x000DDBEC File Offset: 0x000DBDEC
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return QheNhanvienKho.Schema.Columns[0];
			}
		}

		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x06003B0D RID: 15117 RVA: 0x000DDC10 File Offset: 0x000DBE10
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return QheNhanvienKho.Schema.Columns[1];
			}
		}

		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x06003B0E RID: 15118 RVA: 0x000DDC34 File Offset: 0x000DBE34
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return QheNhanvienKho.Schema.Columns[2];
			}
		}

		// Token: 0x06003B0F RID: 15119 RVA: 0x000DDC58 File Offset: 0x000DBE58
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003B10 RID: 15120 RVA: 0x000DDC70 File Offset: 0x000DBE70
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x000DDC88 File Offset: 0x000DBE88
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x000DDC90 File Offset: 0x000DBE90
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x000DDC99 File Offset: 0x000DBE99
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x000DDCA2 File Offset: 0x000DBEA2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x000DDCAC File Offset: 0x000DBEAC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x000DDCC4 File Offset: 0x000DBEC4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x000DDCDC File Offset: 0x000DBEDC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x000DDCF4 File Offset: 0x000DBEF4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x000DDD0C File Offset: 0x000DBF0C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x000DDD24 File Offset: 0x000DBF24
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x000DDD3B File Offset: 0x000DBF3B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x000DDD43 File Offset: 0x000DBF43
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003B1D RID: 15133 RVA: 0x000DDD4B File Offset: 0x000DBF4B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003B1E RID: 15134 RVA: 0x000DDD54 File Offset: 0x000DBF54
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003B1F RID: 15135 RVA: 0x000DDD6C File Offset: 0x000DBF6C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003B20 RID: 15136 RVA: 0x000DDD84 File Offset: 0x000DBF84
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003B21 RID: 15137 RVA: 0x000DDD9C File Offset: 0x000DBF9C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x000DDDB3 File Offset: 0x000DBFB3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x000DDDC0 File Offset: 0x000DBFC0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x000DDDD8 File Offset: 0x000DBFD8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x000DDDF0 File Offset: 0x000DBFF0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x000DDE08 File Offset: 0x000DC008
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x000DDE20 File Offset: 0x000DC020
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x000DDE38 File Offset: 0x000DC038
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x000DDE44 File Offset: 0x000DC044
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003B2A RID: 15146 RVA: 0x000DDE5B File Offset: 0x000DC05B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003B2B RID: 15147 RVA: 0x000DDE64 File Offset: 0x000DC064
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003B2C RID: 15148 RVA: 0x000DDE70 File Offset: 0x000DC070
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x000DDE87 File Offset: 0x000DC087
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x000DDE8F File Offset: 0x000DC08F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003B2F RID: 15151 RVA: 0x000DDE97 File Offset: 0x000DC097
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003B30 RID: 15152 RVA: 0x000DDEA0 File Offset: 0x000DC0A0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003B31 RID: 15153 RVA: 0x000DDEB7 File Offset: 0x000DC0B7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x000DDEC0 File Offset: 0x000DC0C0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003B33 RID: 15155 RVA: 0x000DDED7 File Offset: 0x000DC0D7
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x000DDEE0 File Offset: 0x000DC0E0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x000DDEF8 File Offset: 0x000DC0F8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003B36 RID: 15158 RVA: 0x000DDF10 File Offset: 0x000DC110
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001C4 RID: 452
		public struct Columns
		{
			// Token: 0x04000C11 RID: 3089
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000C12 RID: 3090
			public static string IdKho = "id_kho";

			// Token: 0x04000C13 RID: 3091
			public static string MotaThem = "mota_them";
		}
	}
}
