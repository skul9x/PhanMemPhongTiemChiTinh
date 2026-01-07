using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000137 RID: 311
	[Serializable]
	public class QheNhanvienDanhmuc : ActiveRecord<QheNhanvienDanhmuc>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002721 RID: 10017 RVA: 0x00091D3C File Offset: 0x0008FF3C
		public QheNhanvienDanhmuc()
		{
			QheNhanvienDanhmuc.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x00091D5B File Offset: 0x0008FF5B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x00091D68 File Offset: 0x0008FF68
		public QheNhanvienDanhmuc(bool useDatabaseDefaults)
		{
			QheNhanvienDanhmuc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x00091D9A File Offset: 0x0008FF9A
		public QheNhanvienDanhmuc(object keyID)
		{
			QheNhanvienDanhmuc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x00091DBA File Offset: 0x0008FFBA
		public QheNhanvienDanhmuc(string columnName, object columnValue)
		{
			QheNhanvienDanhmuc.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x00091DDB File Offset: 0x0008FFDB
		protected static void SetSQLProps()
		{
			QheNhanvienDanhmuc.GetTableSchema();
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x00091DE4 File Offset: 0x0008FFE4
		public static Query CreateQuery()
		{
			return new Query(QheNhanvienDanhmuc.Schema);
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06002728 RID: 10024 RVA: 0x00091E00 File Offset: 0x00090000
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

		// Token: 0x06002729 RID: 10025 RVA: 0x00091E2C File Offset: 0x0009002C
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

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x0600272A RID: 10026 RVA: 0x00091FF0 File Offset: 0x000901F0
		// (set) Token: 0x0600272B RID: 10027 RVA: 0x0009200D File Offset: 0x0009020D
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

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x0600272C RID: 10028 RVA: 0x00092024 File Offset: 0x00090224
		// (set) Token: 0x0600272D RID: 10029 RVA: 0x00092041 File Offset: 0x00090241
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

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x00092054 File Offset: 0x00090254
		// (set) Token: 0x0600272F RID: 10031 RVA: 0x00092071 File Offset: 0x00090271
		[XmlAttribute("Loai")]
		[Bindable(true)]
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

		// Token: 0x06002730 RID: 10032 RVA: 0x00092088 File Offset: 0x00090288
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

		// Token: 0x06002731 RID: 10033 RVA: 0x000920F4 File Offset: 0x000902F4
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

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06002732 RID: 10034 RVA: 0x00092168 File Offset: 0x00090368
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return QheNhanvienDanhmuc.Schema.Columns[0];
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06002733 RID: 10035 RVA: 0x0009218C File Offset: 0x0009038C
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return QheNhanvienDanhmuc.Schema.Columns[1];
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x000921B0 File Offset: 0x000903B0
		public static TableSchema.TableColumn LoaiColumn
		{
			get
			{
				return QheNhanvienDanhmuc.Schema.Columns[2];
			}
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x000921D4 File Offset: 0x000903D4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x000921EC File Offset: 0x000903EC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x00092204 File Offset: 0x00090404
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002738 RID: 10040 RVA: 0x0009220C File Offset: 0x0009040C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x00092215 File Offset: 0x00090415
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x0009221E File Offset: 0x0009041E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x00092228 File Offset: 0x00090428
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x00092240 File Offset: 0x00090440
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x00092258 File Offset: 0x00090458
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600273E RID: 10046 RVA: 0x00092270 File Offset: 0x00090470
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x00092288 File Offset: 0x00090488
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002740 RID: 10048 RVA: 0x000922A0 File Offset: 0x000904A0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x000922B7 File Offset: 0x000904B7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002742 RID: 10050 RVA: 0x000922BF File Offset: 0x000904BF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x000922C7 File Offset: 0x000904C7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x000922D0 File Offset: 0x000904D0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002745 RID: 10053 RVA: 0x000922E8 File Offset: 0x000904E8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x00092300 File Offset: 0x00090500
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x00092318 File Offset: 0x00090518
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x0009232F File Offset: 0x0009052F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0009233C File Offset: 0x0009053C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x00092354 File Offset: 0x00090554
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0009236C File Offset: 0x0009056C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x00092384 File Offset: 0x00090584
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x0009239C File Offset: 0x0009059C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x000923B4 File Offset: 0x000905B4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x000923C0 File Offset: 0x000905C0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x000923D7 File Offset: 0x000905D7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x000923E0 File Offset: 0x000905E0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x000923EC File Offset: 0x000905EC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x00092403 File Offset: 0x00090603
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x0009240B File Offset: 0x0009060B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x00092413 File Offset: 0x00090613
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x0009241C File Offset: 0x0009061C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x00092433 File Offset: 0x00090633
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x0009243C File Offset: 0x0009063C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x00092453 File Offset: 0x00090653
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x0009245C File Offset: 0x0009065C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x00092474 File Offset: 0x00090674
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x0009248C File Offset: 0x0009068C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000138 RID: 312
		public struct Columns
		{
			// Token: 0x040007E9 RID: 2025
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040007EA RID: 2026
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040007EB RID: 2027
			public static string Loai = "loai";
		}
	}
}
