using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013B RID: 315
	[Serializable]
	public class QheNhanvienKho : ActiveRecord<QheNhanvienKho>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600276A RID: 10090 RVA: 0x000927FC File Offset: 0x000909FC
		public QheNhanvienKho()
		{
			QheNhanvienKho.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600276B RID: 10091 RVA: 0x0009281B File Offset: 0x00090A1B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600276C RID: 10092 RVA: 0x00092828 File Offset: 0x00090A28
		public QheNhanvienKho(bool useDatabaseDefaults)
		{
			QheNhanvienKho.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x0009285A File Offset: 0x00090A5A
		public QheNhanvienKho(object keyID)
		{
			QheNhanvienKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0009287A File Offset: 0x00090A7A
		public QheNhanvienKho(string columnName, object columnValue)
		{
			QheNhanvienKho.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x0009289B File Offset: 0x00090A9B
		protected static void SetSQLProps()
		{
			QheNhanvienKho.GetTableSchema();
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x000928A4 File Offset: 0x00090AA4
		public static Query CreateQuery()
		{
			return new Query(QheNhanvienKho.Schema);
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06002771 RID: 10097 RVA: 0x000928C0 File Offset: 0x00090AC0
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

		// Token: 0x06002772 RID: 10098 RVA: 0x000928EC File Offset: 0x00090AEC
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

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06002773 RID: 10099 RVA: 0x00092AB0 File Offset: 0x00090CB0
		// (set) Token: 0x06002774 RID: 10100 RVA: 0x00092ACD File Offset: 0x00090CCD
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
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

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06002775 RID: 10101 RVA: 0x00092AE4 File Offset: 0x00090CE4
		// (set) Token: 0x06002776 RID: 10102 RVA: 0x00092B01 File Offset: 0x00090D01
		[Bindable(true)]
		[XmlAttribute("IdKho")]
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

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06002777 RID: 10103 RVA: 0x00092B18 File Offset: 0x00090D18
		// (set) Token: 0x06002778 RID: 10104 RVA: 0x00092B35 File Offset: 0x00090D35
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

		// Token: 0x06002779 RID: 10105 RVA: 0x00092B48 File Offset: 0x00090D48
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

		// Token: 0x0600277A RID: 10106 RVA: 0x00092BB4 File Offset: 0x00090DB4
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

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x0600277B RID: 10107 RVA: 0x00092C28 File Offset: 0x00090E28
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return QheNhanvienKho.Schema.Columns[0];
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x0600277C RID: 10108 RVA: 0x00092C4C File Offset: 0x00090E4C
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return QheNhanvienKho.Schema.Columns[1];
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x0600277D RID: 10109 RVA: 0x00092C70 File Offset: 0x00090E70
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return QheNhanvienKho.Schema.Columns[2];
			}
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x00092C94 File Offset: 0x00090E94
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x00092CAC File Offset: 0x00090EAC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x00092CC4 File Offset: 0x00090EC4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x00092CCC File Offset: 0x00090ECC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x00092CD5 File Offset: 0x00090ED5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x00092CDE File Offset: 0x00090EDE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x00092CE8 File Offset: 0x00090EE8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x00092D00 File Offset: 0x00090F00
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x00092D18 File Offset: 0x00090F18
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x00092D30 File Offset: 0x00090F30
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x00092D48 File Offset: 0x00090F48
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x00092D60 File Offset: 0x00090F60
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x00092D77 File Offset: 0x00090F77
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x00092D7F File Offset: 0x00090F7F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x00092D87 File Offset: 0x00090F87
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x00092D90 File Offset: 0x00090F90
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x00092DA8 File Offset: 0x00090FA8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x00092DC0 File Offset: 0x00090FC0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x00092DD8 File Offset: 0x00090FD8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x00092DEF File Offset: 0x00090FEF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x00092DFC File Offset: 0x00090FFC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x00092E14 File Offset: 0x00091014
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x00092E2C File Offset: 0x0009102C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x00092E44 File Offset: 0x00091044
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x00092E5C File Offset: 0x0009105C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x00092E74 File Offset: 0x00091074
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x00092E80 File Offset: 0x00091080
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x00092E97 File Offset: 0x00091097
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x00092EA0 File Offset: 0x000910A0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x00092EAC File Offset: 0x000910AC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x00092EC3 File Offset: 0x000910C3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x00092ECB File Offset: 0x000910CB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x00092ED3 File Offset: 0x000910D3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x00092EDC File Offset: 0x000910DC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x00092EF3 File Offset: 0x000910F3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x00092EFC File Offset: 0x000910FC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x00092F13 File Offset: 0x00091113
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x00092F1C File Offset: 0x0009111C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x00092F34 File Offset: 0x00091134
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x00092F4C File Offset: 0x0009114C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200013C RID: 316
		public struct Columns
		{
			// Token: 0x040007EE RID: 2030
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040007EF RID: 2031
			public static string IdKho = "id_kho";

			// Token: 0x040007F0 RID: 2032
			public static string MotaThem = "mota_them";
		}
	}
}
