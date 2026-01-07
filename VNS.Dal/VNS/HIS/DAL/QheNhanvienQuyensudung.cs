using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013F RID: 319
	[Serializable]
	public class QheNhanvienQuyensudung : ActiveRecord<QheNhanvienQuyensudung>, IActiveRecord, IRecordBase
	{
		// Token: 0x060027B3 RID: 10163 RVA: 0x000932B0 File Offset: 0x000914B0
		public QheNhanvienQuyensudung()
		{
			QheNhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x000932CF File Offset: 0x000914CF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x000932DC File Offset: 0x000914DC
		public QheNhanvienQuyensudung(bool useDatabaseDefaults)
		{
			QheNhanvienQuyensudung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x0009330E File Offset: 0x0009150E
		public QheNhanvienQuyensudung(object keyID)
		{
			QheNhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x0009332E File Offset: 0x0009152E
		public QheNhanvienQuyensudung(string columnName, object columnValue)
		{
			QheNhanvienQuyensudung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x0009334F File Offset: 0x0009154F
		protected static void SetSQLProps()
		{
			QheNhanvienQuyensudung.GetTableSchema();
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x00093358 File Offset: 0x00091558
		public static Query CreateQuery()
		{
			return new Query(QheNhanvienQuyensudung.Schema);
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x060027BA RID: 10170 RVA: 0x00093374 File Offset: 0x00091574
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

		// Token: 0x060027BB RID: 10171 RVA: 0x000933A0 File Offset: 0x000915A0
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

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x060027BC RID: 10172 RVA: 0x00093564 File Offset: 0x00091764
		// (set) Token: 0x060027BD RID: 10173 RVA: 0x00093581 File Offset: 0x00091781
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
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

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x060027BE RID: 10174 RVA: 0x00093598 File Offset: 0x00091798
		// (set) Token: 0x060027BF RID: 10175 RVA: 0x000935B5 File Offset: 0x000917B5
		[XmlAttribute("Ma")]
		[Bindable(true)]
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

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x060027C0 RID: 10176 RVA: 0x000935C8 File Offset: 0x000917C8
		// (set) Token: 0x060027C1 RID: 10177 RVA: 0x000935E5 File Offset: 0x000917E5
		[Bindable(true)]
		[XmlAttribute("Loai")]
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

		// Token: 0x060027C2 RID: 10178 RVA: 0x000935F8 File Offset: 0x000917F8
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

		// Token: 0x060027C3 RID: 10179 RVA: 0x00093664 File Offset: 0x00091864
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

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x060027C4 RID: 10180 RVA: 0x000936D8 File Offset: 0x000918D8
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return QheNhanvienQuyensudung.Schema.Columns[0];
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x060027C5 RID: 10181 RVA: 0x000936FC File Offset: 0x000918FC
		public static TableSchema.TableColumn MaColumn
		{
			get
			{
				return QheNhanvienQuyensudung.Schema.Columns[1];
			}
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x00093720 File Offset: 0x00091920
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return QheNhanvienQuyensudung.Schema.Columns[2];
			}
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x00093744 File Offset: 0x00091944
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x0009375C File Offset: 0x0009195C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x00093774 File Offset: 0x00091974
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x0009377C File Offset: 0x0009197C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x00093785 File Offset: 0x00091985
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x0009378E File Offset: 0x0009198E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x00093798 File Offset: 0x00091998
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x000937B0 File Offset: 0x000919B0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x000937C8 File Offset: 0x000919C8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x000937E0 File Offset: 0x000919E0
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x000937F8 File Offset: 0x000919F8
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x00093810 File Offset: 0x00091A10
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x00093827 File Offset: 0x00091A27
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x0009382F File Offset: 0x00091A2F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x00093837 File Offset: 0x00091A37
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x00093840 File Offset: 0x00091A40
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x00093858 File Offset: 0x00091A58
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x00093870 File Offset: 0x00091A70
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x00093888 File Offset: 0x00091A88
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x0009389F File Offset: 0x00091A9F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x000938AC File Offset: 0x00091AAC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x000938C4 File Offset: 0x00091AC4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060027DD RID: 10205 RVA: 0x000938DC File Offset: 0x00091ADC
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060027DE RID: 10206 RVA: 0x000938F4 File Offset: 0x00091AF4
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060027DF RID: 10207 RVA: 0x0009390C File Offset: 0x00091B0C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x00093924 File Offset: 0x00091B24
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x00093930 File Offset: 0x00091B30
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x00093947 File Offset: 0x00091B47
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x00093950 File Offset: 0x00091B50
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x0009395C File Offset: 0x00091B5C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x00093973 File Offset: 0x00091B73
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x0009397B File Offset: 0x00091B7B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x00093983 File Offset: 0x00091B83
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x0009398C File Offset: 0x00091B8C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x000939A3 File Offset: 0x00091BA3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x000939AC File Offset: 0x00091BAC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x000939C3 File Offset: 0x00091BC3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x000939CC File Offset: 0x00091BCC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x000939E4 File Offset: 0x00091BE4
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x000939FC File Offset: 0x00091BFC
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000140 RID: 320
		public struct Columns
		{
			// Token: 0x040007F3 RID: 2035
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040007F4 RID: 2036
			public static string Ma = "MA";

			// Token: 0x040007F5 RID: 2037
			public static string Loai = "LOAI";
		}
	}
}
