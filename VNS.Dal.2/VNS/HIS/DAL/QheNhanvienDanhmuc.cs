using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001BF RID: 447
	[Serializable]
	public class QheNhanvienDanhmuc : ActiveRecord<QheNhanvienDanhmuc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003AB2 RID: 15026 RVA: 0x000DCD00 File Offset: 0x000DAF00
		public QheNhanvienDanhmuc()
		{
			QheNhanvienDanhmuc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x000DCD1F File Offset: 0x000DAF1F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x000DCD2C File Offset: 0x000DAF2C
		public QheNhanvienDanhmuc(bool useDatabaseDefaults)
		{
			QheNhanvienDanhmuc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x000DCD5E File Offset: 0x000DAF5E
		public QheNhanvienDanhmuc(object keyID)
		{
			QheNhanvienDanhmuc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003AB6 RID: 15030 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public QheNhanvienDanhmuc(string columnName, object columnValue)
		{
			QheNhanvienDanhmuc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x000DCD9F File Offset: 0x000DAF9F
		protected static void SetSQLProps()
		{
			QheNhanvienDanhmuc.GetTableSchema();
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x000DCDA8 File Offset: 0x000DAFA8
		public static Query CreateQuery()
		{
			return new Query(QheNhanvienDanhmuc.Schema);
		}

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x06003AB9 RID: 15033 RVA: 0x000DCDC4 File Offset: 0x000DAFC4
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<QheNhanvienDanhmuc>.BaseSchema == null)
				{
					QheNhanvienDanhmuc.SetSQLProps();
				}
				return RecordBase<QheNhanvienDanhmuc>.BaseSchema;
			}
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x000DCDF0 File Offset: 0x000DAFF0
		private static void GetTableSchema()
		{
			if (!RecordBase<QheNhanvienDanhmuc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("qhe_nhanvien_danhmuc", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "id_dichvu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 30;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "loai";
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
				RecordBase<QheNhanvienDanhmuc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("qhe_nhanvien_danhmuc", table);
			}
		}

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x06003ABB RID: 15035 RVA: 0x000DCFB4 File Offset: 0x000DB1B4
		// (set) Token: 0x06003ABC RID: 15036 RVA: 0x000DCFD1 File Offset: 0x000DB1D1
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short>(QheNhanvienDanhmuc.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(QheNhanvienDanhmuc.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x06003ABD RID: 15037 RVA: 0x000DCFE8 File Offset: 0x000DB1E8
		// (set) Token: 0x06003ABE RID: 15038 RVA: 0x000DD005 File Offset: 0x000DB205
		[XmlAttribute("IdDichvu")]
		[Bindable(true)]
		public string IdDichvu
		{
			get
			{
				return base.GetColumnValue<string>(QheNhanvienDanhmuc.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(QheNhanvienDanhmuc.Columns.IdDichvu, value);
			}
		}

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x06003ABF RID: 15039 RVA: 0x000DD018 File Offset: 0x000DB218
		// (set) Token: 0x06003AC0 RID: 15040 RVA: 0x000DD035 File Offset: 0x000DB235
		[Bindable(true)]
		[XmlAttribute("Loai")]
		public byte Loai
		{
			get
			{
				return base.GetColumnValue<byte>(QheNhanvienDanhmuc.Columns.Loai);
			}
			set
			{
				base.SetColumnValue(QheNhanvienDanhmuc.Columns.Loai, value);
			}
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x000DD04C File Offset: 0x000DB24C
		public static void Insert(short varIdNhanvien, string varIdDichvu, byte varLoai)
		{
			QheNhanvienDanhmuc qheNhanvienDanhmuc = new QheNhanvienDanhmuc();
			qheNhanvienDanhmuc.IdNhanvien = varIdNhanvien;
			qheNhanvienDanhmuc.IdDichvu = varIdDichvu;
			qheNhanvienDanhmuc.Loai = varLoai;
			if (HttpContext.Current != null)
			{
				qheNhanvienDanhmuc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheNhanvienDanhmuc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x000DD0B8 File Offset: 0x000DB2B8
		public static void Update(short varIdNhanvien, string varIdDichvu, byte varLoai)
		{
			QheNhanvienDanhmuc qheNhanvienDanhmuc = new QheNhanvienDanhmuc();
			qheNhanvienDanhmuc.IdNhanvien = varIdNhanvien;
			qheNhanvienDanhmuc.IdDichvu = varIdDichvu;
			qheNhanvienDanhmuc.Loai = varLoai;
			qheNhanvienDanhmuc.IsNew = false;
			if (HttpContext.Current != null)
			{
				qheNhanvienDanhmuc.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				qheNhanvienDanhmuc.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x06003AC3 RID: 15043 RVA: 0x000DD12C File Offset: 0x000DB32C
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return QheNhanvienDanhmuc.Schema.Columns[0];
			}
		}

		// Token: 0x17001649 RID: 5705
		// (get) Token: 0x06003AC4 RID: 15044 RVA: 0x000DD150 File Offset: 0x000DB350
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return QheNhanvienDanhmuc.Schema.Columns[1];
			}
		}

		// Token: 0x1700164A RID: 5706
		// (get) Token: 0x06003AC5 RID: 15045 RVA: 0x000DD174 File Offset: 0x000DB374
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return QheNhanvienDanhmuc.Schema.Columns[2];
			}
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x000DD198 File Offset: 0x000DB398
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x000DD1B0 File Offset: 0x000DB3B0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x000DD1C8 File Offset: 0x000DB3C8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x000DD1D0 File Offset: 0x000DB3D0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x000DD1D9 File Offset: 0x000DB3D9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x000DD1E2 File Offset: 0x000DB3E2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x000DD1EC File Offset: 0x000DB3EC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003ACD RID: 15053 RVA: 0x000DD204 File Offset: 0x000DB404
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x000DD21C File Offset: 0x000DB41C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x000DD234 File Offset: 0x000DB434
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003AD0 RID: 15056 RVA: 0x000DD24C File Offset: 0x000DB44C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003AD1 RID: 15057 RVA: 0x000DD264 File Offset: 0x000DB464
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003AD2 RID: 15058 RVA: 0x000DD27B File Offset: 0x000DB47B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x000DD283 File Offset: 0x000DB483
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x000DD28B File Offset: 0x000DB48B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003AD5 RID: 15061 RVA: 0x000DD294 File Offset: 0x000DB494
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003AD6 RID: 15062 RVA: 0x000DD2AC File Offset: 0x000DB4AC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x000DD2C4 File Offset: 0x000DB4C4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x000DD2DC File Offset: 0x000DB4DC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x000DD2F3 File Offset: 0x000DB4F3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x000DD300 File Offset: 0x000DB500
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x000DD318 File Offset: 0x000DB518
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003ADC RID: 15068 RVA: 0x000DD330 File Offset: 0x000DB530
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003ADD RID: 15069 RVA: 0x000DD348 File Offset: 0x000DB548
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x000DD360 File Offset: 0x000DB560
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x000DD378 File Offset: 0x000DB578
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003AE0 RID: 15072 RVA: 0x000DD384 File Offset: 0x000DB584
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x000DD39B File Offset: 0x000DB59B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x000DD3A4 File Offset: 0x000DB5A4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x000DD3B0 File Offset: 0x000DB5B0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x000DD3C7 File Offset: 0x000DB5C7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x000DD3CF File Offset: 0x000DB5CF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x000DD3D7 File Offset: 0x000DB5D7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003AE7 RID: 15079 RVA: 0x000DD3E0 File Offset: 0x000DB5E0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x000DD3F7 File Offset: 0x000DB5F7
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06003AE9 RID: 15081 RVA: 0x000DD400 File Offset: 0x000DB600
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003AEA RID: 15082 RVA: 0x000DD417 File Offset: 0x000DB617
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06003AEB RID: 15083 RVA: 0x000DD420 File Offset: 0x000DB620
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003AEC RID: 15084 RVA: 0x000DD438 File Offset: 0x000DB638
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003AED RID: 15085 RVA: 0x000DD450 File Offset: 0x000DB650
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001C0 RID: 448
		public struct Columns
		{
			// Token: 0x04000C0C RID: 3084
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000C0D RID: 3085
			public static string IdDichvu = "id_dichvu";

			// Token: 0x04000C0E RID: 3086
			public static string Loai = "loai";
		}
	}
}
