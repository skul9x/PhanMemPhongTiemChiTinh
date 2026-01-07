using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000EB RID: 235
	[Serializable]
	public class KcbLichsuInphoiBhyt : ActiveRecord<KcbLichsuInphoiBhyt>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001FCE RID: 8142 RVA: 0x0007A2C8 File Offset: 0x000784C8
		public KcbLichsuInphoiBhyt()
		{
			KcbLichsuInphoiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x0007A2E7 File Offset: 0x000784E7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x0007A2F4 File Offset: 0x000784F4
		public KcbLichsuInphoiBhyt(bool useDatabaseDefaults)
		{
			KcbLichsuInphoiBhyt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x0007A326 File Offset: 0x00078526
		public KcbLichsuInphoiBhyt(object keyID)
		{
			KcbLichsuInphoiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x0007A346 File Offset: 0x00078546
		public KcbLichsuInphoiBhyt(string columnName, object columnValue)
		{
			KcbLichsuInphoiBhyt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x0007A367 File Offset: 0x00078567
		protected static void SetSQLProps()
		{
			KcbLichsuInphoiBhyt.GetTableSchema();
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x0007A370 File Offset: 0x00078570
		public static Query CreateQuery()
		{
			return new Query(KcbLichsuInphoiBhyt.Schema);
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x0007A38C File Offset: 0x0007858C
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

		// Token: 0x06001FD6 RID: 8150 RVA: 0x0007A3B8 File Offset: 0x000785B8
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

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x0007A7EC File Offset: 0x000789EC
		// (set) Token: 0x06001FD8 RID: 8152 RVA: 0x0007A809 File Offset: 0x00078A09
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

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x0007A820 File Offset: 0x00078A20
		// (set) Token: 0x06001FDA RID: 8154 RVA: 0x0007A83D File Offset: 0x00078A3D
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

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x0007A854 File Offset: 0x00078A54
		// (set) Token: 0x06001FDC RID: 8156 RVA: 0x0007A871 File Offset: 0x00078A71
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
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

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x0007A884 File Offset: 0x00078A84
		// (set) Token: 0x06001FDE RID: 8158 RVA: 0x0007A8A1 File Offset: 0x00078AA1
		[XmlAttribute("IdPhieuDct")]
		[Bindable(true)]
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

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x0007A8B8 File Offset: 0x00078AB8
		// (set) Token: 0x06001FE0 RID: 8160 RVA: 0x0007A8D5 File Offset: 0x00078AD5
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

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x0007A8E8 File Offset: 0x00078AE8
		// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x0007A905 File Offset: 0x00078B05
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

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06001FE3 RID: 8163 RVA: 0x0007A91C File Offset: 0x00078B1C
		// (set) Token: 0x06001FE4 RID: 8164 RVA: 0x0007A939 File Offset: 0x00078B39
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

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x0007A950 File Offset: 0x00078B50
		// (set) Token: 0x06001FE6 RID: 8166 RVA: 0x0007A96D File Offset: 0x00078B6D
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

		// Token: 0x06001FE7 RID: 8167 RVA: 0x0007A980 File Offset: 0x00078B80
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

		// Token: 0x06001FE8 RID: 8168 RVA: 0x0007AA10 File Offset: 0x00078C10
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

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06001FE9 RID: 8169 RVA: 0x0007AAB0 File Offset: 0x00078CB0
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[0];
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06001FEA RID: 8170 RVA: 0x0007AAD4 File Offset: 0x00078CD4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[1];
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06001FEB RID: 8171 RVA: 0x0007AAF8 File Offset: 0x00078CF8
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[2];
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06001FEC RID: 8172 RVA: 0x0007AB1C File Offset: 0x00078D1C
		public static TableSchema.TableColumn IdPhieuDctColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[3];
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06001FED RID: 8173 RVA: 0x0007AB40 File Offset: 0x00078D40
		public static TableSchema.TableColumn HanhDongColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[4];
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x0007AB64 File Offset: 0x00078D64
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[5];
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x0007AB88 File Offset: 0x00078D88
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[6];
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x0007ABAC File Offset: 0x00078DAC
		public static TableSchema.TableColumn NoiDungColumn
		{
			get
			{
				return KcbLichsuInphoiBhyt.Schema.Columns[7];
			}
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x0007ABD0 File Offset: 0x00078DD0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x0007ABE8 File Offset: 0x00078DE8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x0007AC00 File Offset: 0x00078E00
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x0007AC08 File Offset: 0x00078E08
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x0007AC11 File Offset: 0x00078E11
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x0007AC1A File Offset: 0x00078E1A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x0007AC24 File Offset: 0x00078E24
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x0007AC3C File Offset: 0x00078E3C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x0007AC54 File Offset: 0x00078E54
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x0007AC6C File Offset: 0x00078E6C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x0007AC84 File Offset: 0x00078E84
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x0007AC9C File Offset: 0x00078E9C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x0007ACB3 File Offset: 0x00078EB3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x0007ACBB File Offset: 0x00078EBB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x0007ACC3 File Offset: 0x00078EC3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x0007ACCC File Offset: 0x00078ECC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x0007ACE4 File Offset: 0x00078EE4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x0007ACFC File Offset: 0x00078EFC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x0007AD14 File Offset: 0x00078F14
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x0007AD2B File Offset: 0x00078F2B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x0007AD38 File Offset: 0x00078F38
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x0007AD50 File Offset: 0x00078F50
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x0007AD68 File Offset: 0x00078F68
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x0007AD80 File Offset: 0x00078F80
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x0007AD98 File Offset: 0x00078F98
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x0007ADB0 File Offset: 0x00078FB0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x0007ADBC File Offset: 0x00078FBC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x0007ADD3 File Offset: 0x00078FD3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x0007ADDC File Offset: 0x00078FDC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x0007ADE8 File Offset: 0x00078FE8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x0007ADFF File Offset: 0x00078FFF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x0007AE07 File Offset: 0x00079007
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x0007AE0F File Offset: 0x0007900F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x0007AE18 File Offset: 0x00079018
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x0007AE2F File Offset: 0x0007902F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x0007AE38 File Offset: 0x00079038
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x0007AE4F File Offset: 0x0007904F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x0007AE58 File Offset: 0x00079058
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x0007AE70 File Offset: 0x00079070
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x0007AE88 File Offset: 0x00079088
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000EC RID: 236
		public struct Columns
		{
			// Token: 0x04000707 RID: 1799
			public static string Id = "id";

			// Token: 0x04000708 RID: 1800
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000709 RID: 1801
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400070A RID: 1802
			public static string IdPhieuDct = "id_phieu_dct";

			// Token: 0x0400070B RID: 1803
			public static string HanhDong = "hanh_dong";

			// Token: 0x0400070C RID: 1804
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400070D RID: 1805
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400070E RID: 1806
			public static string NoiDung = "noi_dung";
		}
	}
}
