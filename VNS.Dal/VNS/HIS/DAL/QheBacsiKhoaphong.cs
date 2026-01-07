using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000117 RID: 279
	[Serializable]
	public class QheBacsiKhoaphong : ActiveRecord<QheBacsiKhoaphong>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002461 RID: 9313 RVA: 0x00089F40 File Offset: 0x00088140
		public QheBacsiKhoaphong()
		{
			QheBacsiKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x00089F5F File Offset: 0x0008815F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x00089F6C File Offset: 0x0008816C
		public QheBacsiKhoaphong(bool useDatabaseDefaults)
		{
			QheBacsiKhoaphong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x00089F9E File Offset: 0x0008819E
		public QheBacsiKhoaphong(object keyID)
		{
			QheBacsiKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x00089FBE File Offset: 0x000881BE
		public QheBacsiKhoaphong(string columnName, object columnValue)
		{
			QheBacsiKhoaphong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x00089FDF File Offset: 0x000881DF
		protected static void SetSQLProps()
		{
			QheBacsiKhoaphong.GetTableSchema();
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x00089FE8 File Offset: 0x000881E8
		public static Query CreateQuery()
		{
			return new Query(QheBacsiKhoaphong.Schema);
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06002468 RID: 9320 RVA: 0x0008A004 File Offset: 0x00088204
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

		// Token: 0x06002469 RID: 9321 RVA: 0x0008A030 File Offset: 0x00088230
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

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x0600246A RID: 9322 RVA: 0x0008A270 File Offset: 0x00088470
		// (set) Token: 0x0600246B RID: 9323 RVA: 0x0008A28D File Offset: 0x0008848D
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

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x0008A2A4 File Offset: 0x000884A4
		// (set) Token: 0x0600246D RID: 9325 RVA: 0x0008A2C1 File Offset: 0x000884C1
		[Bindable(true)]
		[XmlAttribute("IdKhoa")]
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

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x0600246E RID: 9326 RVA: 0x0008A2D8 File Offset: 0x000884D8
		// (set) Token: 0x0600246F RID: 9327 RVA: 0x0008A2F5 File Offset: 0x000884F5
		[XmlAttribute("IdPhong")]
		[Bindable(true)]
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

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x0008A30C File Offset: 0x0008850C
		// (set) Token: 0x06002471 RID: 9329 RVA: 0x0008A329 File Offset: 0x00088529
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

		// Token: 0x06002472 RID: 9330 RVA: 0x0008A340 File Offset: 0x00088540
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

		// Token: 0x06002473 RID: 9331 RVA: 0x0008A3B4 File Offset: 0x000885B4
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

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06002474 RID: 9332 RVA: 0x0008A430 File Offset: 0x00088630
		public static TableSchema.TableColumn IdBacsiColumn
		{
			get
			{
				return QheBacsiKhoaphong.Schema.Columns[0];
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06002475 RID: 9333 RVA: 0x0008A454 File Offset: 0x00088654
		public static TableSchema.TableColumn IdKhoaColumn
		{
			get
			{
				return QheBacsiKhoaphong.Schema.Columns[1];
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x0008A478 File Offset: 0x00088678
		public static TableSchema.TableColumn IdPhongColumn
		{
			get
			{
				return QheBacsiKhoaphong.Schema.Columns[2];
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06002477 RID: 9335 RVA: 0x0008A49C File Offset: 0x0008869C
		public static TableSchema.TableColumn NoitruColumn
		{
			get
			{
				return QheBacsiKhoaphong.Schema.Columns[3];
			}
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x0008A4C0 File Offset: 0x000886C0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x0008A4D8 File Offset: 0x000886D8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x0008A4F0 File Offset: 0x000886F0
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x0008A4F8 File Offset: 0x000886F8
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x0008A501 File Offset: 0x00088701
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x0008A50A File Offset: 0x0008870A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x0008A514 File Offset: 0x00088714
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x0008A52C File Offset: 0x0008872C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x0008A544 File Offset: 0x00088744
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x0008A55C File Offset: 0x0008875C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x0008A574 File Offset: 0x00088774
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x0008A58C File Offset: 0x0008878C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x0008A5A3 File Offset: 0x000887A3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x0008A5AB File Offset: 0x000887AB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0008A5B3 File Offset: 0x000887B3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x0008A5BC File Offset: 0x000887BC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x0008A5D4 File Offset: 0x000887D4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x0008A5EC File Offset: 0x000887EC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x0008A604 File Offset: 0x00088804
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x0008A61B File Offset: 0x0008881B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x0008A628 File Offset: 0x00088828
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x0008A640 File Offset: 0x00088840
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x0008A658 File Offset: 0x00088858
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x0008A670 File Offset: 0x00088870
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x0008A688 File Offset: 0x00088888
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x0008A6A0 File Offset: 0x000888A0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x0008A6AC File Offset: 0x000888AC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x0008A6C3 File Offset: 0x000888C3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x0008A6CC File Offset: 0x000888CC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x0008A6D8 File Offset: 0x000888D8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x0008A6EF File Offset: 0x000888EF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x0008A6F7 File Offset: 0x000888F7
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x0008A6FF File Offset: 0x000888FF
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x0008A708 File Offset: 0x00088908
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x0008A71F File Offset: 0x0008891F
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x0008A728 File Offset: 0x00088928
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x0008A73F File Offset: 0x0008893F
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x0008A748 File Offset: 0x00088948
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x0008A760 File Offset: 0x00088960
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x0008A778 File Offset: 0x00088978
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000118 RID: 280
		public struct Columns
		{
			// Token: 0x04000798 RID: 1944
			public static string IdBacsi = "id_bacsi";

			// Token: 0x04000799 RID: 1945
			public static string IdKhoa = "id_khoa";

			// Token: 0x0400079A RID: 1946
			public static string IdPhong = "id_phong";

			// Token: 0x0400079B RID: 1947
			public static string Noitru = "noitru";
		}
	}
}
