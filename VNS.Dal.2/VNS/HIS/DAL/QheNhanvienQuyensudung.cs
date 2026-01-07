using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C7 RID: 455
	[Serializable]
	public class QheNhanvienQuyensudung : ActiveRecord<QheNhanvienQuyensudung>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003B44 RID: 15172 RVA: 0x000DE274 File Offset: 0x000DC474
		public QheNhanvienQuyensudung()
		{
			QheNhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x000DE293 File Offset: 0x000DC493
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x000DE2A0 File Offset: 0x000DC4A0
		public QheNhanvienQuyensudung(bool useDatabaseDefaults)
		{
			QheNhanvienQuyensudung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003B47 RID: 15175 RVA: 0x000DE2D2 File Offset: 0x000DC4D2
		public QheNhanvienQuyensudung(object keyID)
		{
			QheNhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003B48 RID: 15176 RVA: 0x000DE2F2 File Offset: 0x000DC4F2
		public QheNhanvienQuyensudung(string columnName, object columnValue)
		{
			QheNhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x000DE313 File Offset: 0x000DC513
		protected static void SetSQLProps()
		{
			QheNhanvienQuyensudung.GetTableSchema();
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x000DE31C File Offset: 0x000DC51C
		public static Query CreateQuery()
		{
			return new Query(QheNhanvienQuyensudung.Schema);
		}

		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x06003B4B RID: 15179 RVA: 0x000DE338 File Offset: 0x000DC538
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheNhanvienQuyensudung>.BaseSchema == null)
				{
					QheNhanvienQuyensudung.SetSQLProps();
				}
				return RecordBase<QheNhanvienQuyensudung>.BaseSchema;
			}
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x000DE364 File Offset: 0x000DC564
		private static void GetTableSchema()
		{
			if (!RecordBase<QheNhanvienQuyensudung>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_nhanvien_quyensudung", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "MA";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "LOAI";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<QheNhanvienQuyensudung>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_nhanvien_quyensudung", table);
			}
		}

		// Token: 0x17001655 RID: 5717
		// (get) Token: 0x06003B4D RID: 15181 RVA: 0x000DE528 File Offset: 0x000DC728
		// (set) Token: 0x06003B4E RID: 15182 RVA: 0x000DE545 File Offset: 0x000DC745
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short>(QheNhanvienQuyensudung.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(QheNhanvienQuyensudung.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17001656 RID: 5718
		// (get) Token: 0x06003B4F RID: 15183 RVA: 0x000DE55C File Offset: 0x000DC75C
		// (set) Token: 0x06003B50 RID: 15184 RVA: 0x000DE579 File Offset: 0x000DC779
		[Bindable(true)]
		[XmlAttribute("Ma")]
		public string Ma
		{
			get
			{
				return base.GetColumnValue<string>(QheNhanvienQuyensudung.Columns.Ma);
			}
			set
			{
				base.SetColumnValue(QheNhanvienQuyensudung.Columns.Ma, value);
			}
		}

		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x06003B51 RID: 15185 RVA: 0x000DE58C File Offset: 0x000DC78C
		// (set) Token: 0x06003B52 RID: 15186 RVA: 0x000DE5A9 File Offset: 0x000DC7A9
		[XmlAttribute("Loai")]
		[Bindable(true)]
		public string Loai
		{
			get
			{
				return base.GetColumnValue<string>(QheNhanvienQuyensudung.Columns.Loai);
			}
			set
			{
				base.SetColumnValue(QheNhanvienQuyensudung.Columns.Loai, value);
			}
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x000DE5BC File Offset: 0x000DC7BC
		public static void Insert(short varIdNhanvien, string varMa, string varLoai)
		{
			QheNhanvienQuyensudung qheNhanvienQuyensudung = new QheNhanvienQuyensudung();
			qheNhanvienQuyensudung.IdNhanvien = varIdNhanvien;
			qheNhanvienQuyensudung.Ma = varMa;
			qheNhanvienQuyensudung.Loai = varLoai;
			if (HttpContext.Current != null)
			{
				qheNhanvienQuyensudung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheNhanvienQuyensudung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x000DE628 File Offset: 0x000DC828
		public static void Update(short varIdNhanvien, string varMa, string varLoai)
		{
			QheNhanvienQuyensudung qheNhanvienQuyensudung = new QheNhanvienQuyensudung();
			qheNhanvienQuyensudung.IdNhanvien = varIdNhanvien;
			qheNhanvienQuyensudung.Ma = varMa;
			qheNhanvienQuyensudung.Loai = varLoai;
			qheNhanvienQuyensudung.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheNhanvienQuyensudung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheNhanvienQuyensudung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x06003B55 RID: 15189 RVA: 0x000DE69C File Offset: 0x000DC89C
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return QheNhanvienQuyensudung.Schema.Columns[0];
			}
		}

		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x06003B56 RID: 15190 RVA: 0x000DE6C0 File Offset: 0x000DC8C0
		public static TableSchema.TableColumn MaColumn
		{
			get
			{
				return QheNhanvienQuyensudung.Schema.Columns[1];
			}
		}

		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x06003B57 RID: 15191 RVA: 0x000DE6E4 File Offset: 0x000DC8E4
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return QheNhanvienQuyensudung.Schema.Columns[2];
			}
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x000DE708 File Offset: 0x000DC908
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x000DE720 File Offset: 0x000DC920
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x000DE738 File Offset: 0x000DC938
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x000DE740 File Offset: 0x000DC940
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x000DE749 File Offset: 0x000DC949
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x000DE752 File Offset: 0x000DC952
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x000DE75C File Offset: 0x000DC95C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x000DE774 File Offset: 0x000DC974
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x000DE78C File Offset: 0x000DC98C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x000DE7A4 File Offset: 0x000DC9A4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x000DE7BC File Offset: 0x000DC9BC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x000DE7D4 File Offset: 0x000DC9D4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x000DE7EB File Offset: 0x000DC9EB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x000DE7F3 File Offset: 0x000DC9F3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x000DE7FB File Offset: 0x000DC9FB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x000DE804 File Offset: 0x000DCA04
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x000DE81C File Offset: 0x000DCA1C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x000DE834 File Offset: 0x000DCA34
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003B6A RID: 15210 RVA: 0x000DE84C File Offset: 0x000DCA4C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003B6B RID: 15211 RVA: 0x000DE863 File Offset: 0x000DCA63
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x000DE870 File Offset: 0x000DCA70
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x000DE888 File Offset: 0x000DCA88
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x000DE8A0 File Offset: 0x000DCAA0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003B6F RID: 15215 RVA: 0x000DE8B8 File Offset: 0x000DCAB8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x000DE8D0 File Offset: 0x000DCAD0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003B71 RID: 15217 RVA: 0x000DE8E8 File Offset: 0x000DCAE8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x000DE8F4 File Offset: 0x000DCAF4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003B73 RID: 15219 RVA: 0x000DE90B File Offset: 0x000DCB0B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003B74 RID: 15220 RVA: 0x000DE914 File Offset: 0x000DCB14
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x000DE920 File Offset: 0x000DCB20
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003B76 RID: 15222 RVA: 0x000DE937 File Offset: 0x000DCB37
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003B77 RID: 15223 RVA: 0x000DE93F File Offset: 0x000DCB3F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003B78 RID: 15224 RVA: 0x000DE947 File Offset: 0x000DCB47
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003B79 RID: 15225 RVA: 0x000DE950 File Offset: 0x000DCB50
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003B7A RID: 15226 RVA: 0x000DE967 File Offset: 0x000DCB67
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003B7B RID: 15227 RVA: 0x000DE970 File Offset: 0x000DCB70
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003B7C RID: 15228 RVA: 0x000DE987 File Offset: 0x000DCB87
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x000DE990 File Offset: 0x000DCB90
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003B7E RID: 15230 RVA: 0x000DE9A8 File Offset: 0x000DCBA8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x000DE9C0 File Offset: 0x000DCBC0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001C8 RID: 456
		public struct Columns
		{
			// Token: 0x04000C16 RID: 3094
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000C17 RID: 3095
			public static string Ma = "MA";

			// Token: 0x04000C18 RID: 3096
			public static string Loai = "LOAI";
		}
	}
}
