using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000CB RID: 203
	[Serializable]
	public class KcbPhieuhenTiemchung : ActiveRecord<KcbPhieuhenTiemchung>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001AE2 RID: 6882 RVA: 0x0006759C File Offset: 0x0006579C
		public KcbPhieuhenTiemchung()
		{
			KcbPhieuhenTiemchung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x000675BB File Offset: 0x000657BB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x000675C8 File Offset: 0x000657C8
		public KcbPhieuhenTiemchung(bool useDatabaseDefaults)
		{
			KcbPhieuhenTiemchung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x000675FA File Offset: 0x000657FA
		public KcbPhieuhenTiemchung(object keyID)
		{
			KcbPhieuhenTiemchung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x0006761A File Offset: 0x0006581A
		public KcbPhieuhenTiemchung(string columnName, object columnValue)
		{
			KcbPhieuhenTiemchung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x0006763B File Offset: 0x0006583B
		protected static void SetSQLProps()
		{
			KcbPhieuhenTiemchung.GetTableSchema();
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x00067644 File Offset: 0x00065844
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuhenTiemchung.Schema);
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x00067660 File Offset: 0x00065860
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuhenTiemchung>.BaseSchema == null)
				{
					KcbPhieuhenTiemchung.SetSQLProps();
				}
				return RecordBase<KcbPhieuhenTiemchung>.BaseSchema;
			}
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x0006768C File Offset: 0x0006588C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuhenTiemchung>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieuhen_tiemchung", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id";
				tableColumn.DataType = DbType.Int64;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = true;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = true;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				tableColumn.DefaultSetting = "";
				tableColumn.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_benhnhan";
				tableColumn2.DataType = DbType.Int64;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ma_luotkham";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 10;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_loaidvu_tiemchung";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 20;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ngay_tao";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "nguoi_tao";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 30;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				RecordBase<KcbPhieuhenTiemchung>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieuhen_tiemchung", table);
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x000679C8 File Offset: 0x00065BC8
		// (set) Token: 0x06001AEC RID: 6892 RVA: 0x000679E5 File Offset: 0x00065BE5
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuhenTiemchung.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchung.Columns.Id, value);
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x000679FC File Offset: 0x00065BFC
		// (set) Token: 0x06001AEE RID: 6894 RVA: 0x00067A19 File Offset: 0x00065C19
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuhenTiemchung.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchung.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x00067A30 File Offset: 0x00065C30
		// (set) Token: 0x06001AF0 RID: 6896 RVA: 0x00067A4D File Offset: 0x00065C4D
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuhenTiemchung.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchung.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x00067A60 File Offset: 0x00065C60
		// (set) Token: 0x06001AF2 RID: 6898 RVA: 0x00067A7D File Offset: 0x00065C7D
		[XmlAttribute("MaLoaidvuTiemchung")]
		[Bindable(true)]
		public string MaLoaidvuTiemchung
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung, value);
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00067A90 File Offset: 0x00065C90
		// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x00067AAD File Offset: 0x00065CAD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuhenTiemchung.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchung.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x00067AC4 File Offset: 0x00065CC4
		// (set) Token: 0x06001AF6 RID: 6902 RVA: 0x00067AE1 File Offset: 0x00065CE1
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuhenTiemchung.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuhenTiemchung.Columns.NguoiTao, value);
			}
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x00067AF4 File Offset: 0x00065CF4
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, string varMaLoaidvuTiemchung, DateTime varNgayTao, string varNguoiTao)
		{
			KcbPhieuhenTiemchung kcbPhieuhenTiemchung = new KcbPhieuhenTiemchung();
			kcbPhieuhenTiemchung.IdBenhnhan = varIdBenhnhan;
			kcbPhieuhenTiemchung.MaLuotkham = varMaLuotkham;
			kcbPhieuhenTiemchung.MaLoaidvuTiemchung = varMaLoaidvuTiemchung;
			kcbPhieuhenTiemchung.NgayTao = varNgayTao;
			kcbPhieuhenTiemchung.NguoiTao = varNguoiTao;
			if (HttpContext.Current != null)
			{
				kcbPhieuhenTiemchung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuhenTiemchung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x00067B70 File Offset: 0x00065D70
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, string varMaLoaidvuTiemchung, DateTime varNgayTao, string varNguoiTao)
		{
			KcbPhieuhenTiemchung kcbPhieuhenTiemchung = new KcbPhieuhenTiemchung();
			kcbPhieuhenTiemchung.Id = varId;
			kcbPhieuhenTiemchung.IdBenhnhan = varIdBenhnhan;
			kcbPhieuhenTiemchung.MaLuotkham = varMaLuotkham;
			kcbPhieuhenTiemchung.MaLoaidvuTiemchung = varMaLoaidvuTiemchung;
			kcbPhieuhenTiemchung.NgayTao = varNgayTao;
			kcbPhieuhenTiemchung.NguoiTao = varNguoiTao;
			kcbPhieuhenTiemchung.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuhenTiemchung.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuhenTiemchung.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x00067C00 File Offset: 0x00065E00
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[0];
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x00067C24 File Offset: 0x00065E24
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[1];
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x00067C48 File Offset: 0x00065E48
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[2];
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x00067C6C File Offset: 0x00065E6C
		public static TableSchema.TableColumn MaLoaidvuTiemchungColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[3];
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x00067C90 File Offset: 0x00065E90
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[4];
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x00067CB4 File Offset: 0x00065EB4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[5];
			}
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x00067CD8 File Offset: 0x00065ED8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x00067CF0 File Offset: 0x00065EF0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x00067D08 File Offset: 0x00065F08
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x00067D10 File Offset: 0x00065F10
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x00067D19 File Offset: 0x00065F19
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x00067D22 File Offset: 0x00065F22
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x00067D2C File Offset: 0x00065F2C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x00067D44 File Offset: 0x00065F44
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x00067D5C File Offset: 0x00065F5C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x00067D74 File Offset: 0x00065F74
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x00067D8C File Offset: 0x00065F8C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x00067DA4 File Offset: 0x00065FA4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x00067DBB File Offset: 0x00065FBB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x00067DC3 File Offset: 0x00065FC3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x00067DCB File Offset: 0x00065FCB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x00067DD4 File Offset: 0x00065FD4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x00067DEC File Offset: 0x00065FEC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x00067E04 File Offset: 0x00066004
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x00067E1C File Offset: 0x0006601C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x00067E33 File Offset: 0x00066033
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x00067E40 File Offset: 0x00066040
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x00067E58 File Offset: 0x00066058
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x00067E70 File Offset: 0x00066070
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x00067E88 File Offset: 0x00066088
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x00067EA0 File Offset: 0x000660A0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x00067EB8 File Offset: 0x000660B8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x00067EC4 File Offset: 0x000660C4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x00067EDB File Offset: 0x000660DB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x00067EE4 File Offset: 0x000660E4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x00067EF0 File Offset: 0x000660F0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x00067F07 File Offset: 0x00066107
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x00067F0F File Offset: 0x0006610F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x00067F17 File Offset: 0x00066117
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x00067F20 File Offset: 0x00066120
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x00067F37 File Offset: 0x00066137
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x00067F40 File Offset: 0x00066140
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x00067F57 File Offset: 0x00066157
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x00067F60 File Offset: 0x00066160
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x00067F78 File Offset: 0x00066178
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x00067F90 File Offset: 0x00066190
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000CC RID: 204
		public struct Columns
		{
			// Token: 0x040005D7 RID: 1495
			public static string Id = "id";

			// Token: 0x040005D8 RID: 1496
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040005D9 RID: 1497
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040005DA RID: 1498
			public static string MaLoaidvuTiemchung = "ma_loaidvu_tiemchung";

			// Token: 0x040005DB RID: 1499
			public static string NgayTao = "ngay_tao";

			// Token: 0x040005DC RID: 1500
			public static string NguoiTao = "nguoi_tao";
		}
	}
}
