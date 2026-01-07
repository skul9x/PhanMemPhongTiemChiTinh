using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019F RID: 415
	[Serializable]
	public class QheBacsiKhoaphong : ActiveRecord<QheBacsiKhoaphong>, IActiveRecord, IRecordBase
	{
		// Token: 0x060037EF RID: 14319 RVA: 0x000D4DFC File Offset: 0x000D2FFC
		public QheBacsiKhoaphong()
		{
			QheBacsiKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x000D4E1B File Offset: 0x000D301B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060037F1 RID: 14321 RVA: 0x000D4E28 File Offset: 0x000D3028
		public QheBacsiKhoaphong(bool useDatabaseDefaults)
		{
			QheBacsiKhoaphong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060037F2 RID: 14322 RVA: 0x000D4E5A File Offset: 0x000D305A
		public QheBacsiKhoaphong(object keyID)
		{
			QheBacsiKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060037F3 RID: 14323 RVA: 0x000D4E7A File Offset: 0x000D307A
		public QheBacsiKhoaphong(string columnName, object columnValue)
		{
			QheBacsiKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060037F4 RID: 14324 RVA: 0x000D4E9B File Offset: 0x000D309B
		protected static void SetSQLProps()
		{
			QheBacsiKhoaphong.GetTableSchema();
		}

		// Token: 0x060037F5 RID: 14325 RVA: 0x000D4EA4 File Offset: 0x000D30A4
		public static Query CreateQuery()
		{
			return new Query(QheBacsiKhoaphong.Schema);
		}

		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x060037F6 RID: 14326 RVA: 0x000D4EC0 File Offset: 0x000D30C0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheBacsiKhoaphong>.BaseSchema == null)
				{
					QheBacsiKhoaphong.SetSQLProps();
				}
				return RecordBase<QheBacsiKhoaphong>.BaseSchema;
			}
		}

		// Token: 0x060037F7 RID: 14327 RVA: 0x000D4EEC File Offset: 0x000D30EC
		private static void GetTableSchema()
		{
			if (!RecordBase<QheBacsiKhoaphong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_bacsi_khoaphong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_bacsi";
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
				tableColumn2.ColumnName = "id_khoa";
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
				tableColumn3.ColumnName = "id_phong";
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
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "noitru";
				tableColumn4.DataType = DbType.Byte;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = true;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				RecordBase<QheBacsiKhoaphong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_bacsi_khoaphong", table);
			}
		}

		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x060037F8 RID: 14328 RVA: 0x000D512C File Offset: 0x000D332C
		// (set) Token: 0x060037F9 RID: 14329 RVA: 0x000D5149 File Offset: 0x000D3349
		[XmlAttribute("IdBacsi")]
		[Bindable(true)]
		public int IdBacsi
		{
			get
			{
				return base.GetColumnValue<int>(QheBacsiKhoaphong.Columns.IdBacsi);
			}
			set
			{
				base.SetColumnValue(QheBacsiKhoaphong.Columns.IdBacsi, value);
			}
		}

		// Token: 0x170015B2 RID: 5554
		// (get) Token: 0x060037FA RID: 14330 RVA: 0x000D5160 File Offset: 0x000D3360
		// (set) Token: 0x060037FB RID: 14331 RVA: 0x000D517D File Offset: 0x000D337D
		[XmlAttribute("IdKhoa")]
		[Bindable(true)]
		public int IdKhoa
		{
			get
			{
				return base.GetColumnValue<int>(QheBacsiKhoaphong.Columns.IdKhoa);
			}
			set
			{
				base.SetColumnValue(QheBacsiKhoaphong.Columns.IdKhoa, value);
			}
		}

		// Token: 0x170015B3 RID: 5555
		// (get) Token: 0x060037FC RID: 14332 RVA: 0x000D5194 File Offset: 0x000D3394
		// (set) Token: 0x060037FD RID: 14333 RVA: 0x000D51B1 File Offset: 0x000D33B1
		[Bindable(true)]
		[XmlAttribute("IdPhong")]
		public int IdPhong
		{
			get
			{
				return base.GetColumnValue<int>(QheBacsiKhoaphong.Columns.IdPhong);
			}
			set
			{
				base.SetColumnValue(QheBacsiKhoaphong.Columns.IdPhong, value);
			}
		}

		// Token: 0x170015B4 RID: 5556
		// (get) Token: 0x060037FE RID: 14334 RVA: 0x000D51C8 File Offset: 0x000D33C8
		// (set) Token: 0x060037FF RID: 14335 RVA: 0x000D51E5 File Offset: 0x000D33E5
		[Bindable(true)]
		[XmlAttribute("Noitru")]
		public byte Noitru
		{
			get
			{
				return base.GetColumnValue<byte>(QheBacsiKhoaphong.Columns.Noitru);
			}
			set
			{
				base.SetColumnValue(QheBacsiKhoaphong.Columns.Noitru, value);
			}
		}

		// Token: 0x06003800 RID: 14336 RVA: 0x000D51FC File Offset: 0x000D33FC
		public static void Insert(int varIdBacsi, int varIdKhoa, int varIdPhong, byte varNoitru)
		{
			QheBacsiKhoaphong qheBacsiKhoaphong = new QheBacsiKhoaphong();
			qheBacsiKhoaphong.IdBacsi = varIdBacsi;
			qheBacsiKhoaphong.IdKhoa = varIdKhoa;
			qheBacsiKhoaphong.IdPhong = varIdPhong;
			qheBacsiKhoaphong.Noitru = varNoitru;
			if (HttpContext.Current != null)
			{
				qheBacsiKhoaphong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheBacsiKhoaphong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x000D5270 File Offset: 0x000D3470
		public static void Update(int varIdBacsi, int varIdKhoa, int varIdPhong, byte varNoitru)
		{
			QheBacsiKhoaphong qheBacsiKhoaphong = new QheBacsiKhoaphong();
			qheBacsiKhoaphong.IdBacsi = varIdBacsi;
			qheBacsiKhoaphong.IdKhoa = varIdKhoa;
			qheBacsiKhoaphong.IdPhong = varIdPhong;
			qheBacsiKhoaphong.Noitru = varNoitru;
			qheBacsiKhoaphong.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheBacsiKhoaphong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheBacsiKhoaphong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170015B5 RID: 5557
		// (get) Token: 0x06003802 RID: 14338 RVA: 0x000D52EC File Offset: 0x000D34EC
		public static TableSchema.TableColumn IdBacsiColumn
		{
			get
			{
				return QheBacsiKhoaphong.Schema.Columns[0];
			}
		}

		// Token: 0x170015B6 RID: 5558
		// (get) Token: 0x06003803 RID: 14339 RVA: 0x000D5310 File Offset: 0x000D3510
		public static TableSchema.TableColumn IdKhoaColumn
		{
			get
			{
				return QheBacsiKhoaphong.Schema.Columns[1];
			}
		}

		// Token: 0x170015B7 RID: 5559
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x000D5334 File Offset: 0x000D3534
		public static TableSchema.TableColumn IdPhongColumn
		{
			get
			{
				return QheBacsiKhoaphong.Schema.Columns[2];
			}
		}

		// Token: 0x170015B8 RID: 5560
		// (get) Token: 0x06003805 RID: 14341 RVA: 0x000D5358 File Offset: 0x000D3558
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return QheBacsiKhoaphong.Schema.Columns[3];
			}
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x000D537C File Offset: 0x000D357C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x000D5394 File Offset: 0x000D3594
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x000D53AC File Offset: 0x000D35AC
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x000D53B4 File Offset: 0x000D35B4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x000D53BD File Offset: 0x000D35BD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x000D53C6 File Offset: 0x000D35C6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x000D53D0 File Offset: 0x000D35D0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x000D53E8 File Offset: 0x000D35E8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x000D5400 File Offset: 0x000D3600
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x000D5418 File Offset: 0x000D3618
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x000D5430 File Offset: 0x000D3630
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003811 RID: 14353 RVA: 0x000D5448 File Offset: 0x000D3648
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x000D545F File Offset: 0x000D365F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x000D5467 File Offset: 0x000D3667
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x000D546F File Offset: 0x000D366F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x000D5478 File Offset: 0x000D3678
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x000D5490 File Offset: 0x000D3690
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x000D54A8 File Offset: 0x000D36A8
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x000D54C0 File Offset: 0x000D36C0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x000D54D7 File Offset: 0x000D36D7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x000D54E4 File Offset: 0x000D36E4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x000D54FC File Offset: 0x000D36FC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x000D5514 File Offset: 0x000D3714
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x000D552C File Offset: 0x000D372C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000D5544 File Offset: 0x000D3744
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x000D555C File Offset: 0x000D375C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x000D5568 File Offset: 0x000D3768
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x000D557F File Offset: 0x000D377F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x000D5588 File Offset: 0x000D3788
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x000D5594 File Offset: 0x000D3794
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x000D55AB File Offset: 0x000D37AB
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x000D55B3 File Offset: 0x000D37B3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x000D55BB File Offset: 0x000D37BB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x000D55C4 File Offset: 0x000D37C4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x000D55DB File Offset: 0x000D37DB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x000D55E4 File Offset: 0x000D37E4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x000D55FB File Offset: 0x000D37FB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x000D5604 File Offset: 0x000D3804
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x000D561C File Offset: 0x000D381C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x000D5634 File Offset: 0x000D3834
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001A0 RID: 416
		public struct Columns
		{
			// Token: 0x04000BBA RID: 3002
			public static string IdBacsi = "id_bacsi";

			// Token: 0x04000BBB RID: 3003
			public static string IdKhoa = "id_khoa";

			// Token: 0x04000BBC RID: 3004
			public static string IdPhong = "id_phong";

			// Token: 0x04000BBD RID: 3005
			public static string Noitru = "noitru";
		}
	}
}
