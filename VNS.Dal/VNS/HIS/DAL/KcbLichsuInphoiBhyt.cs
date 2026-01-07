using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B7 RID: 183
	[Serializable]
	public class KcbLichsuInphoiBhyt : ActiveRecord<KcbLichsuInphoiBhyt>, IActiveRecord, IRecordBase
	{
		// Token: 0x060017CD RID: 6093 RVA: 0x0005B1DC File Offset: 0x000593DC
		public KcbLichsuInphoiBhyt()
		{
			KcbLichsuInphoiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0005B1FB File Offset: 0x000593FB
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0005B208 File Offset: 0x00059408
		public KcbLichsuInphoiBhyt(bool useDatabaseDefaults)
		{
			KcbLichsuInphoiBhyt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0005B23A File Offset: 0x0005943A
		public KcbLichsuInphoiBhyt(object keyID)
		{
			KcbLichsuInphoiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0005B25A File Offset: 0x0005945A
		public KcbLichsuInphoiBhyt(string columnName, object columnValue)
		{
			KcbLichsuInphoiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0005B27B File Offset: 0x0005947B
		protected static void SetSQLProps()
		{
			KcbLichsuInphoiBhyt.GetTableSchema();
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0005B284 File Offset: 0x00059484
		public static Query CreateQuery()
		{
			return new Query(KcbLichsuInphoiBhyt.Schema);
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x0005B2A0 File Offset: 0x000594A0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbLichsuInphoiBhyt>.BaseSchema == null)
				{
					KcbLichsuInphoiBhyt.SetSQLProps();
				}
				return RecordBase<KcbLichsuInphoiBhyt>.BaseSchema;
			}
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0005B2CC File Offset: 0x000594CC
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbLichsuInphoiBhyt>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_lichsu_inphoi_bhyt", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn4.ColumnName = "id_phieu_dct";
				tableColumn4.DataType = DbType.Int64;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "hanh_dong";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 5;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "nguoi_tao";
				tableColumn6.DataType = DbType.Int32;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "ngay_tao";
				tableColumn7.DataType = DbType.DateTime;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "noi_dung";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 100;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<KcbLichsuInphoiBhyt>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_lichsu_inphoi_bhyt", table);
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x060017D6 RID: 6102 RVA: 0x0005B700 File Offset: 0x00059900
		// (set) Token: 0x060017D7 RID: 6103 RVA: 0x0005B71D File Offset: 0x0005991D
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichsuInphoiBhyt.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbLichsuInphoiBhyt.Columns.Id, value);
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x060017D8 RID: 6104 RVA: 0x0005B734 File Offset: 0x00059934
		// (set) Token: 0x060017D9 RID: 6105 RVA: 0x0005B751 File Offset: 0x00059951
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichsuInphoiBhyt.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbLichsuInphoiBhyt.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x0005B768 File Offset: 0x00059968
		// (set) Token: 0x060017DB RID: 6107 RVA: 0x0005B785 File Offset: 0x00059985
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuInphoiBhyt.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbLichsuInphoiBhyt.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x060017DC RID: 6108 RVA: 0x0005B798 File Offset: 0x00059998
		// (set) Token: 0x060017DD RID: 6109 RVA: 0x0005B7B5 File Offset: 0x000599B5
		[Bindable(true)]
		[XmlAttribute("IdPhieuDct")]
		public long IdPhieuDct
		{
			get
			{
				return base.GetColumnValue<long>(KcbLichsuInphoiBhyt.Columns.IdPhieuDct);
			}
			set
			{
				base.SetColumnValue(KcbLichsuInphoiBhyt.Columns.IdPhieuDct, value);
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x060017DE RID: 6110 RVA: 0x0005B7CC File Offset: 0x000599CC
		// (set) Token: 0x060017DF RID: 6111 RVA: 0x0005B7E9 File Offset: 0x000599E9
		[Bindable(true)]
		[XmlAttribute("HanhDong")]
		public string HanhDong
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuInphoiBhyt.Columns.HanhDong);
			}
			set
			{
				base.SetColumnValue(KcbLichsuInphoiBhyt.Columns.HanhDong, value);
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x0005B7FC File Offset: 0x000599FC
		// (set) Token: 0x060017E1 RID: 6113 RVA: 0x0005B819 File Offset: 0x00059A19
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public int? NguoiTao
		{
			get
			{
				return base.GetColumnValue<int?>(KcbLichsuInphoiBhyt.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbLichsuInphoiBhyt.Columns.NguoiTao, value);
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x0005B830 File Offset: 0x00059A30
		// (set) Token: 0x060017E3 RID: 6115 RVA: 0x0005B84D File Offset: 0x00059A4D
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbLichsuInphoiBhyt.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbLichsuInphoiBhyt.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0005B864 File Offset: 0x00059A64
		// (set) Token: 0x060017E5 RID: 6117 RVA: 0x0005B881 File Offset: 0x00059A81
		[Bindable(true)]
		[XmlAttribute("NoiDung")]
		public string NoiDung
		{
			get
			{
				return base.GetColumnValue<string>(KcbLichsuInphoiBhyt.Columns.NoiDung);
			}
			set
			{
				base.SetColumnValue(KcbLichsuInphoiBhyt.Columns.NoiDung, value);
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0005B894 File Offset: 0x00059A94
		public static void Insert(long varIdBenhnhan, string varMaLuotkham, long varIdPhieuDct, string varHanhDong, int? varNguoiTao, DateTime? varNgayTao, string varNoiDung)
		{
			KcbLichsuInphoiBhyt kcbLichsuInphoiBhyt = new KcbLichsuInphoiBhyt();
			kcbLichsuInphoiBhyt.IdBenhnhan = varIdBenhnhan;
			kcbLichsuInphoiBhyt.MaLuotkham = varMaLuotkham;
			kcbLichsuInphoiBhyt.IdPhieuDct = varIdPhieuDct;
			kcbLichsuInphoiBhyt.HanhDong = varHanhDong;
			kcbLichsuInphoiBhyt.NguoiTao = varNguoiTao;
			kcbLichsuInphoiBhyt.NgayTao = varNgayTao;
			kcbLichsuInphoiBhyt.NoiDung = varNoiDung;
			if (HttpContext.Current != null)
			{
				kcbLichsuInphoiBhyt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLichsuInphoiBhyt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0005B924 File Offset: 0x00059B24
		public static void Update(long varId, long varIdBenhnhan, string varMaLuotkham, long varIdPhieuDct, string varHanhDong, int? varNguoiTao, DateTime? varNgayTao, string varNoiDung)
		{
			KcbLichsuInphoiBhyt kcbLichsuInphoiBhyt = new KcbLichsuInphoiBhyt();
			kcbLichsuInphoiBhyt.Id = varId;
			kcbLichsuInphoiBhyt.IdBenhnhan = varIdBenhnhan;
			kcbLichsuInphoiBhyt.MaLuotkham = varMaLuotkham;
			kcbLichsuInphoiBhyt.IdPhieuDct = varIdPhieuDct;
			kcbLichsuInphoiBhyt.HanhDong = varHanhDong;
			kcbLichsuInphoiBhyt.NguoiTao = varNguoiTao;
			kcbLichsuInphoiBhyt.NgayTao = varNgayTao;
			kcbLichsuInphoiBhyt.NoiDung = varNoiDung;
			kcbLichsuInphoiBhyt.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbLichsuInphoiBhyt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLichsuInphoiBhyt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x0005B9C4 File Offset: 0x00059BC4
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[0];
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x060017E9 RID: 6121 RVA: 0x0005B9E8 File Offset: 0x00059BE8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[1];
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x0005BA0C File Offset: 0x00059C0C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[2];
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x0005BA30 File Offset: 0x00059C30
		public static TableSchema.TableColumn IdPhieuDctColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[3];
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x060017EC RID: 6124 RVA: 0x0005BA54 File Offset: 0x00059C54
		public static TableSchema.TableColumn HanhDongColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[4];
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x0005BA78 File Offset: 0x00059C78
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[5];
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x0005BA9C File Offset: 0x00059C9C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[6];
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x060017EF RID: 6127 RVA: 0x0005BAC0 File Offset: 0x00059CC0
		public static TableSchema.TableColumn NoiDungColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[7];
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0005BAE4 File Offset: 0x00059CE4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0005BAFC File Offset: 0x00059CFC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0005BB14 File Offset: 0x00059D14
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0005BB1C File Offset: 0x00059D1C
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0005BB25 File Offset: 0x00059D25
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0005BB2E File Offset: 0x00059D2E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0005BB38 File Offset: 0x00059D38
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0005BB50 File Offset: 0x00059D50
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0005BB68 File Offset: 0x00059D68
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0005BB80 File Offset: 0x00059D80
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x0005BB98 File Offset: 0x00059D98
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x0005BBB0 File Offset: 0x00059DB0
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x0005BBC7 File Offset: 0x00059DC7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x0005BBCF File Offset: 0x00059DCF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x0005BBD7 File Offset: 0x00059DD7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x0005BBE0 File Offset: 0x00059DE0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x0005BBF8 File Offset: 0x00059DF8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x0005BC10 File Offset: 0x00059E10
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x0005BC28 File Offset: 0x00059E28
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x0005BC3F File Offset: 0x00059E3F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x0005BC4C File Offset: 0x00059E4C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x0005BC64 File Offset: 0x00059E64
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0005BC7C File Offset: 0x00059E7C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0005BC94 File Offset: 0x00059E94
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x0005BCAC File Offset: 0x00059EAC
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0005BCC4 File Offset: 0x00059EC4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0005BCD0 File Offset: 0x00059ED0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0005BCE7 File Offset: 0x00059EE7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x0005BCF0 File Offset: 0x00059EF0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x0005BCFC File Offset: 0x00059EFC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0005BD13 File Offset: 0x00059F13
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0005BD1B File Offset: 0x00059F1B
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0005BD23 File Offset: 0x00059F23
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x0005BD2C File Offset: 0x00059F2C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0005BD43 File Offset: 0x00059F43
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x0005BD4C File Offset: 0x00059F4C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x0005BD63 File Offset: 0x00059F63
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x0005BD6C File Offset: 0x00059F6C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x0005BD84 File Offset: 0x00059F84
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x0005BD9C File Offset: 0x00059F9C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000B8 RID: 184
		public struct Columns
		{
			// Token: 0x0400052F RID: 1327
			public static string Id = "id";

			// Token: 0x04000530 RID: 1328
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000531 RID: 1329
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000532 RID: 1330
			public static string IdPhieuDct = "id_phieu_dct";

			// Token: 0x04000533 RID: 1331
			public static string HanhDong = "hanh_dong";

			// Token: 0x04000534 RID: 1332
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000535 RID: 1333
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000536 RID: 1334
			public static string NoiDung = "noi_dung";
		}
	}
}
