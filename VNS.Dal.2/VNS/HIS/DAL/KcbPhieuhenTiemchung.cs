using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000FF RID: 255
	[Serializable]
	public class KcbPhieuhenTiemchung : ActiveRecord<KcbPhieuhenTiemchung>, IActiveRecord, IRecordBase
	{
		// Token: 0x060022DD RID: 8925 RVA: 0x00086478 File Offset: 0x00084678
		public KcbPhieuhenTiemchung()
		{
			KcbPhieuhenTiemchung.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x00086497 File Offset: 0x00084697
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x000864A4 File Offset: 0x000846A4
		public KcbPhieuhenTiemchung(bool useDatabaseDefaults)
		{
			KcbPhieuhenTiemchung.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x000864D6 File Offset: 0x000846D6
		public KcbPhieuhenTiemchung(object keyID)
		{
			KcbPhieuhenTiemchung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000864F6 File Offset: 0x000846F6
		public KcbPhieuhenTiemchung(string columnName, object columnValue)
		{
			KcbPhieuhenTiemchung.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x00086517 File Offset: 0x00084717
		protected static void SetSQLProps()
		{
			KcbPhieuhenTiemchung.GetTableSchema();
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x00086520 File Offset: 0x00084720
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuhenTiemchung.Schema);
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x0008653C File Offset: 0x0008473C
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

		// Token: 0x060022E5 RID: 8933 RVA: 0x00086568 File Offset: 0x00084768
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

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060022E6 RID: 8934 RVA: 0x000868A4 File Offset: 0x00084AA4
		// (set) Token: 0x060022E7 RID: 8935 RVA: 0x000868C1 File Offset: 0x00084AC1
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

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x000868D8 File Offset: 0x00084AD8
		// (set) Token: 0x060022E9 RID: 8937 RVA: 0x000868F5 File Offset: 0x00084AF5
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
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

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x0008690C File Offset: 0x00084B0C
		// (set) Token: 0x060022EB RID: 8939 RVA: 0x00086929 File Offset: 0x00084B29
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

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x0008693C File Offset: 0x00084B3C
		// (set) Token: 0x060022ED RID: 8941 RVA: 0x00086959 File Offset: 0x00084B59
		[Bindable(true)]
		[XmlAttribute("MaLoaidvuTiemchung")]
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

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x060022EE RID: 8942 RVA: 0x0008696C File Offset: 0x00084B6C
		// (set) Token: 0x060022EF RID: 8943 RVA: 0x00086989 File Offset: 0x00084B89
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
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

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x060022F0 RID: 8944 RVA: 0x000869A0 File Offset: 0x00084BA0
		// (set) Token: 0x060022F1 RID: 8945 RVA: 0x000869BD File Offset: 0x00084BBD
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x060022F2 RID: 8946 RVA: 0x000869D0 File Offset: 0x00084BD0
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

		// Token: 0x060022F3 RID: 8947 RVA: 0x00086A4C File Offset: 0x00084C4C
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

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x060022F4 RID: 8948 RVA: 0x00086ADC File Offset: 0x00084CDC
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[0];
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x00086B00 File Offset: 0x00084D00
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[1];
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x060022F6 RID: 8950 RVA: 0x00086B24 File Offset: 0x00084D24
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[2];
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x00086B48 File Offset: 0x00084D48
		public static TableSchema.TableColumn MaLoaidvuTiemchungColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[3];
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x00086B6C File Offset: 0x00084D6C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[4];
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060022F9 RID: 8953 RVA: 0x00086B90 File Offset: 0x00084D90
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbPhieuhenTiemchung.Schema.Columns[5];
			}
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x00086BB4 File Offset: 0x00084DB4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x00086BCC File Offset: 0x00084DCC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x00086BE4 File Offset: 0x00084DE4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x00086BEC File Offset: 0x00084DEC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x00086BF5 File Offset: 0x00084DF5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x00086BFE File Offset: 0x00084DFE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x00086C08 File Offset: 0x00084E08
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x00086C20 File Offset: 0x00084E20
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x00086C38 File Offset: 0x00084E38
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x00086C50 File Offset: 0x00084E50
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x00086C68 File Offset: 0x00084E68
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x00086C80 File Offset: 0x00084E80
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x00086C97 File Offset: 0x00084E97
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x00086C9F File Offset: 0x00084E9F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x00086CA7 File Offset: 0x00084EA7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x00086CB0 File Offset: 0x00084EB0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x00086CC8 File Offset: 0x00084EC8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x00086CE0 File Offset: 0x00084EE0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x00086CF8 File Offset: 0x00084EF8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x00086D0F File Offset: 0x00084F0F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600230E RID: 8974 RVA: 0x00086D1C File Offset: 0x00084F1C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x00086D34 File Offset: 0x00084F34
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002310 RID: 8976 RVA: 0x00086D4C File Offset: 0x00084F4C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002311 RID: 8977 RVA: 0x00086D64 File Offset: 0x00084F64
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002312 RID: 8978 RVA: 0x00086D7C File Offset: 0x00084F7C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002313 RID: 8979 RVA: 0x00086D94 File Offset: 0x00084F94
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x00086DA0 File Offset: 0x00084FA0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x00086DB7 File Offset: 0x00084FB7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x00086DC0 File Offset: 0x00084FC0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x00086DCC File Offset: 0x00084FCC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x00086DE3 File Offset: 0x00084FE3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x00086DEB File Offset: 0x00084FEB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x00086DF3 File Offset: 0x00084FF3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x00086DFC File Offset: 0x00084FFC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x00086E13 File Offset: 0x00085013
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x00086E1C File Offset: 0x0008501C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x00086E33 File Offset: 0x00085033
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x00086E3C File Offset: 0x0008503C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x00086E54 File Offset: 0x00085054
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x00086E6C File Offset: 0x0008506C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000100 RID: 256
		public struct Columns
		{
			// Token: 0x040007AD RID: 1965
			public static string Id = "id";

			// Token: 0x040007AE RID: 1966
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040007AF RID: 1967
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040007B0 RID: 1968
			public static string MaLoaidvuTiemchung = "ma_loaidvu_tiemchung";

			// Token: 0x040007B1 RID: 1969
			public static string NgayTao = "ngay_tao";

			// Token: 0x040007B2 RID: 1970
			public static string NguoiTao = "nguoi_tao";
		}
	}
}
