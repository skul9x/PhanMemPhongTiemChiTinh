using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A3 RID: 419
	[Serializable]
	public class QheCamchidinhChungphieu : ActiveRecord<QheCamchidinhChungphieu>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600383B RID: 14395 RVA: 0x000D59D4 File Offset: 0x000D3BD4
		public QheCamchidinhChungphieu()
		{
			QheCamchidinhChungphieu.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x000D59F3 File Offset: 0x000D3BF3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x000D5A00 File Offset: 0x000D3C00
		public QheCamchidinhChungphieu(bool useDatabaseDefaults)
		{
			QheCamchidinhChungphieu.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x000D5A32 File Offset: 0x000D3C32
		public QheCamchidinhChungphieu(object keyID)
		{
			QheCamchidinhChungphieu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x000D5A52 File Offset: 0x000D3C52
		public QheCamchidinhChungphieu(string columnName, object columnValue)
		{
			QheCamchidinhChungphieu.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x000D5A73 File Offset: 0x000D3C73
		protected static void SetSQLProps()
		{
			QheCamchidinhChungphieu.GetTableSchema();
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x000D5A7C File Offset: 0x000D3C7C
		public static Query CreateQuery()
		{
			return new Query(QheCamchidinhChungphieu.Schema);
		}

		// Token: 0x170015BA RID: 5562
		// (get) Token: 0x06003842 RID: 14402 RVA: 0x000D5A98 File Offset: 0x000D3C98
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheCamchidinhChungphieu>.BaseSchema == null)
				{
					QheCamchidinhChungphieu.SetSQLProps();
				}
				return RecordBase<QheCamchidinhChungphieu>.BaseSchema;
			}
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x000D5AC4 File Offset: 0x000D3CC4
		private static void GetTableSchema()
		{
			if (!RecordBase<QheCamchidinhChungphieu>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_camchidinh_chungphieu", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvu";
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
				tableColumn2.ColumnName = "id_dichvu_camchidinhchung";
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
				tableColumn3.ColumnName = "Loai";
				tableColumn3.DataType = DbType.Byte;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = true;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				RecordBase<QheCamchidinhChungphieu>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_camchidinh_chungphieu", table);
			}
		}

		// Token: 0x170015BB RID: 5563
		// (get) Token: 0x06003844 RID: 14404 RVA: 0x000D5C84 File Offset: 0x000D3E84
		// (set) Token: 0x06003845 RID: 14405 RVA: 0x000D5CA1 File Offset: 0x000D3EA1
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public int IdDichvu
		{
			get
			{
				return base.GetColumnValue<int>(QheCamchidinhChungphieu.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(QheCamchidinhChungphieu.Columns.IdDichvu, value);
			}
		}

		// Token: 0x170015BC RID: 5564
		// (get) Token: 0x06003846 RID: 14406 RVA: 0x000D5CB8 File Offset: 0x000D3EB8
		// (set) Token: 0x06003847 RID: 14407 RVA: 0x000D5CD5 File Offset: 0x000D3ED5
		[XmlAttribute("IdDichvuCamchidinhchung")]
		[Bindable(true)]
		public int IdDichvuCamchidinhchung
		{
			get
			{
				return base.GetColumnValue<int>(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung);
			}
			set
			{
				base.SetColumnValue(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung, value);
			}
		}

		// Token: 0x170015BD RID: 5565
		// (get) Token: 0x06003848 RID: 14408 RVA: 0x000D5CEC File Offset: 0x000D3EEC
		// (set) Token: 0x06003849 RID: 14409 RVA: 0x000D5D09 File Offset: 0x000D3F09
		[XmlAttribute("Loai")]
		[Bindable(true)]
		public byte Loai
		{
			get
			{
				return base.GetColumnValue<byte>(QheCamchidinhChungphieu.Columns.Loai);
			}
			set
			{
				base.SetColumnValue(QheCamchidinhChungphieu.Columns.Loai, value);
			}
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x000D5D20 File Offset: 0x000D3F20
		public static void Insert(int varIdDichvu, int varIdDichvuCamchidinhchung, byte varLoai)
		{
			QheCamchidinhChungphieu qheCamchidinhChungphieu = new QheCamchidinhChungphieu();
			qheCamchidinhChungphieu.IdDichvu = varIdDichvu;
			qheCamchidinhChungphieu.IdDichvuCamchidinhchung = varIdDichvuCamchidinhchung;
			qheCamchidinhChungphieu.Loai = varLoai;
			if (HttpContext.Current != null)
			{
				qheCamchidinhChungphieu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheCamchidinhChungphieu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x000D5D8C File Offset: 0x000D3F8C
		public static void Update(int varIdDichvu, int varIdDichvuCamchidinhchung, byte varLoai)
		{
			QheCamchidinhChungphieu qheCamchidinhChungphieu = new QheCamchidinhChungphieu();
			qheCamchidinhChungphieu.IdDichvu = varIdDichvu;
			qheCamchidinhChungphieu.IdDichvuCamchidinhchung = varIdDichvuCamchidinhchung;
			qheCamchidinhChungphieu.Loai = varLoai;
			qheCamchidinhChungphieu.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheCamchidinhChungphieu.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheCamchidinhChungphieu.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170015BE RID: 5566
		// (get) Token: 0x0600384C RID: 14412 RVA: 0x000D5E00 File Offset: 0x000D4000
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return QheCamchidinhChungphieu.Schema.Columns[0];
			}
		}

		// Token: 0x170015BF RID: 5567
		// (get) Token: 0x0600384D RID: 14413 RVA: 0x000D5E24 File Offset: 0x000D4024
		public static TableSchema.TableColumn IdDichvuCamchidinhchungColumn
		{
			get
			{
				return QheCamchidinhChungphieu.Schema.Columns[1];
			}
		}

		// Token: 0x170015C0 RID: 5568
		// (get) Token: 0x0600384E RID: 14414 RVA: 0x000D5E48 File Offset: 0x000D4048
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return QheCamchidinhChungphieu.Schema.Columns[2];
			}
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x000D5E6C File Offset: 0x000D406C
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x000D5E84 File Offset: 0x000D4084
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x000D5E9C File Offset: 0x000D409C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x000D5EA4 File Offset: 0x000D40A4
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x000D5EAD File Offset: 0x000D40AD
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x000D5EB6 File Offset: 0x000D40B6
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x000D5EC0 File Offset: 0x000D40C0
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x000D5ED8 File Offset: 0x000D40D8
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x000D5EF0 File Offset: 0x000D40F0
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x000D5F08 File Offset: 0x000D4108
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x000D5F20 File Offset: 0x000D4120
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x000D5F38 File Offset: 0x000D4138
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x000D5F4F File Offset: 0x000D414F
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x000D5F57 File Offset: 0x000D4157
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x000D5F5F File Offset: 0x000D415F
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x000D5F68 File Offset: 0x000D4168
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x000D5F80 File Offset: 0x000D4180
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x000D5F98 File Offset: 0x000D4198
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x000D5FB0 File Offset: 0x000D41B0
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x000D5FC7 File Offset: 0x000D41C7
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x000D5FD4 File Offset: 0x000D41D4
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x000D5FEC File Offset: 0x000D41EC
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000D6004 File Offset: 0x000D4204
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x000D601C File Offset: 0x000D421C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x000D6034 File Offset: 0x000D4234
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x000D604C File Offset: 0x000D424C
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x000D6058 File Offset: 0x000D4258
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x000D606F File Offset: 0x000D426F
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x000D6078 File Offset: 0x000D4278
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x000D6084 File Offset: 0x000D4284
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x000D609B File Offset: 0x000D429B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x000D60A3 File Offset: 0x000D42A3
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x000D60AB File Offset: 0x000D42AB
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x000D60B4 File Offset: 0x000D42B4
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x000D60CB File Offset: 0x000D42CB
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000D60D4 File Offset: 0x000D42D4
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000D60EB File Offset: 0x000D42EB
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000D60F4 File Offset: 0x000D42F4
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x000D610C File Offset: 0x000D430C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x000D6124 File Offset: 0x000D4324
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001A4 RID: 420
		public struct Columns
		{
			// Token: 0x04000BC0 RID: 3008
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000BC1 RID: 3009
			public static string IdDichvuCamchidinhchung = "id_dichvu_camchidinhchung";

			// Token: 0x04000BC2 RID: 3010
			public static string Loai = "Loai";
		}
	}
}
