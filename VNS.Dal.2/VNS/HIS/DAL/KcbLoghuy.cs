using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000EF RID: 239
	[Serializable]
	public class KcbLoghuy : ActiveRecord<KcbLoghuy>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002025 RID: 8229 RVA: 0x0007B22C File Offset: 0x0007942C
		public KcbLoghuy()
		{
			KcbLoghuy.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x0007B24B File Offset: 0x0007944B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x0007B258 File Offset: 0x00079458
		public KcbLoghuy(bool useDatabaseDefaults)
		{
			KcbLoghuy.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x0007B28A File Offset: 0x0007948A
		public KcbLoghuy(object keyID)
		{
			KcbLoghuy.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x0007B2AA File Offset: 0x000794AA
		public KcbLoghuy(string columnName, object columnValue)
		{
			KcbLoghuy.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x0007B2CB File Offset: 0x000794CB
		protected static void SetSQLProps()
		{
			KcbLoghuy.GetTableSchema();
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x0007B2D4 File Offset: 0x000794D4
		public static Query CreateQuery()
		{
			return new Query(KcbLoghuy.Schema);
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x0600202C RID: 8236 RVA: 0x0007B2F0 File Offset: 0x000794F0
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbLoghuy>.BaseSchema == null)
				{
					KcbLoghuy.SetSQLProps();
				}
				return RecordBase<KcbLoghuy>.BaseSchema;
			}
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x0007B31C File Offset: 0x0007951C
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbLoghuy>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_loghuy", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "Id";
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
				tableColumn2.ColumnName = "id_nhanvien";
				tableColumn2.DataType = DbType.Int16;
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
				tableColumn3.ColumnName = "id_benhnhan";
				tableColumn3.DataType = DbType.Int64;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ma_luotkham";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 10;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = false;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ten_benhnhan";
				tableColumn5.DataType = DbType.String;
				tableColumn5.MaxLength = 50;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "ngay_huy";
				tableColumn6.DataType = DbType.DateTime;
				tableColumn6.MaxLength = 0;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "sotien_huy";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "loaiphieu_huy";
				tableColumn8.DataType = DbType.Byte;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "lydo_huy";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 255;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "ngay_tao";
				tableColumn10.DataType = DbType.DateTime;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "nguoi_tao";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 30;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = false;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<KcbLoghuy>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_loghuy", table);
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x0600202E RID: 8238 RVA: 0x0007B8C8 File Offset: 0x00079AC8
		// (set) Token: 0x0600202F RID: 8239 RVA: 0x0007B8E5 File Offset: 0x00079AE5
		[Bindable(true)]
		[XmlAttribute("Id")]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbLoghuy.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.Id, value);
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06002030 RID: 8240 RVA: 0x0007B8FC File Offset: 0x00079AFC
		// (set) Token: 0x06002031 RID: 8241 RVA: 0x0007B919 File Offset: 0x00079B19
		[Bindable(true)]
		[XmlAttribute("IdNhanvien")]
		public short IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short>(KcbLoghuy.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06002032 RID: 8242 RVA: 0x0007B930 File Offset: 0x00079B30
		// (set) Token: 0x06002033 RID: 8243 RVA: 0x0007B94D File Offset: 0x00079B4D
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbLoghuy.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06002034 RID: 8244 RVA: 0x0007B964 File Offset: 0x00079B64
		// (set) Token: 0x06002035 RID: 8245 RVA: 0x0007B981 File Offset: 0x00079B81
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbLoghuy.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06002036 RID: 8246 RVA: 0x0007B994 File Offset: 0x00079B94
		// (set) Token: 0x06002037 RID: 8247 RVA: 0x0007B9B1 File Offset: 0x00079BB1
		[Bindable(true)]
		[XmlAttribute("TenBenhnhan")]
		public string TenBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbLoghuy.Columns.TenBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.TenBenhnhan, value);
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06002038 RID: 8248 RVA: 0x0007B9C4 File Offset: 0x00079BC4
		// (set) Token: 0x06002039 RID: 8249 RVA: 0x0007B9E1 File Offset: 0x00079BE1
		[XmlAttribute("NgayHuy")]
		[Bindable(true)]
		public DateTime NgayHuy
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbLoghuy.Columns.NgayHuy);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.NgayHuy, value);
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x0600203A RID: 8250 RVA: 0x0007B9F8 File Offset: 0x00079BF8
		// (set) Token: 0x0600203B RID: 8251 RVA: 0x0007BA15 File Offset: 0x00079C15
		[XmlAttribute("SotienHuy")]
		[Bindable(true)]
		public decimal SotienHuy
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbLoghuy.Columns.SotienHuy);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.SotienHuy, value);
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x0600203C RID: 8252 RVA: 0x0007BA2C File Offset: 0x00079C2C
		// (set) Token: 0x0600203D RID: 8253 RVA: 0x0007BA49 File Offset: 0x00079C49
		[Bindable(true)]
		[XmlAttribute("LoaiphieuHuy")]
		public byte LoaiphieuHuy
		{
			get
			{
				return base.GetColumnValue<byte>(KcbLoghuy.Columns.LoaiphieuHuy);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.LoaiphieuHuy, value);
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x0600203E RID: 8254 RVA: 0x0007BA60 File Offset: 0x00079C60
		// (set) Token: 0x0600203F RID: 8255 RVA: 0x0007BA7D File Offset: 0x00079C7D
		[Bindable(true)]
		[XmlAttribute("LydoHuy")]
		public string LydoHuy
		{
			get
			{
				return base.GetColumnValue<string>(KcbLoghuy.Columns.LydoHuy);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.LydoHuy, value);
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06002040 RID: 8256 RVA: 0x0007BA90 File Offset: 0x00079C90
		// (set) Token: 0x06002041 RID: 8257 RVA: 0x0007BAAD File Offset: 0x00079CAD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbLoghuy.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06002042 RID: 8258 RVA: 0x0007BAC4 File Offset: 0x00079CC4
		// (set) Token: 0x06002043 RID: 8259 RVA: 0x0007BAE1 File Offset: 0x00079CE1
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbLoghuy.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbLoghuy.Columns.NguoiTao, value);
			}
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x0007BAF4 File Offset: 0x00079CF4
		public static void Insert(short varIdNhanvien, long varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, DateTime varNgayHuy, decimal varSotienHuy, byte varLoaiphieuHuy, string varLydoHuy, DateTime varNgayTao, string varNguoiTao)
		{
			KcbLoghuy kcbLoghuy = new KcbLoghuy();
			kcbLoghuy.IdNhanvien = varIdNhanvien;
			kcbLoghuy.IdBenhnhan = varIdBenhnhan;
			kcbLoghuy.MaLuotkham = varMaLuotkham;
			kcbLoghuy.TenBenhnhan = varTenBenhnhan;
			kcbLoghuy.NgayHuy = varNgayHuy;
			kcbLoghuy.SotienHuy = varSotienHuy;
			kcbLoghuy.LoaiphieuHuy = varLoaiphieuHuy;
			kcbLoghuy.LydoHuy = varLydoHuy;
			kcbLoghuy.NgayTao = varNgayTao;
			kcbLoghuy.NguoiTao = varNguoiTao;
			if (HttpContext.Current != null)
			{
				kcbLoghuy.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLoghuy.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x0007BBA0 File Offset: 0x00079DA0
		public static void Update(long varId, short varIdNhanvien, long varIdBenhnhan, string varMaLuotkham, string varTenBenhnhan, DateTime varNgayHuy, decimal varSotienHuy, byte varLoaiphieuHuy, string varLydoHuy, DateTime varNgayTao, string varNguoiTao)
		{
			KcbLoghuy kcbLoghuy = new KcbLoghuy();
			kcbLoghuy.Id = varId;
			kcbLoghuy.IdNhanvien = varIdNhanvien;
			kcbLoghuy.IdBenhnhan = varIdBenhnhan;
			kcbLoghuy.MaLuotkham = varMaLuotkham;
			kcbLoghuy.TenBenhnhan = varTenBenhnhan;
			kcbLoghuy.NgayHuy = varNgayHuy;
			kcbLoghuy.SotienHuy = varSotienHuy;
			kcbLoghuy.LoaiphieuHuy = varLoaiphieuHuy;
			kcbLoghuy.LydoHuy = varLydoHuy;
			kcbLoghuy.NgayTao = varNgayTao;
			kcbLoghuy.NguoiTao = varNguoiTao;
			kcbLoghuy.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbLoghuy.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbLoghuy.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x0007BC5C File Offset: 0x00079E5C
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[0];
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x0007BC80 File Offset: 0x00079E80
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[1];
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x0007BCA4 File Offset: 0x00079EA4
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[2];
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06002049 RID: 8265 RVA: 0x0007BCC8 File Offset: 0x00079EC8
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[3];
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x0600204A RID: 8266 RVA: 0x0007BCEC File Offset: 0x00079EEC
		public static TableSchema.TableColumn TenBenhnhanColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[4];
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x0007BD10 File Offset: 0x00079F10
		public static TableSchema.TableColumn NgayHuyColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[5];
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x0600204C RID: 8268 RVA: 0x0007BD34 File Offset: 0x00079F34
		public static TableSchema.TableColumn SotienHuyColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[6];
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x0600204D RID: 8269 RVA: 0x0007BD58 File Offset: 0x00079F58
		public static TableSchema.TableColumn LoaiphieuHuyColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[7];
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x0600204E RID: 8270 RVA: 0x0007BD7C File Offset: 0x00079F7C
		public static TableSchema.TableColumn LydoHuyColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[8];
			}
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x0600204F RID: 8271 RVA: 0x0007BDA0 File Offset: 0x00079FA0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[9];
			}
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06002050 RID: 8272 RVA: 0x0007BDC4 File Offset: 0x00079FC4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[10];
			}
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x0007BDE8 File Offset: 0x00079FE8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x0007BE00 File Offset: 0x0007A000
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x0007BE18 File Offset: 0x0007A018
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x0007BE20 File Offset: 0x0007A020
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x0007BE29 File Offset: 0x0007A029
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x0007BE32 File Offset: 0x0007A032
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x0007BE3C File Offset: 0x0007A03C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0007BE54 File Offset: 0x0007A054
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x0007BE6C File Offset: 0x0007A06C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x0007BE84 File Offset: 0x0007A084
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x0007BE9C File Offset: 0x0007A09C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x0007BEB4 File Offset: 0x0007A0B4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x0007BECB File Offset: 0x0007A0CB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x0007BED3 File Offset: 0x0007A0D3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x0007BEDB File Offset: 0x0007A0DB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x0007BEE4 File Offset: 0x0007A0E4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x0007BEFC File Offset: 0x0007A0FC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x0007BF14 File Offset: 0x0007A114
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x0007BF2C File Offset: 0x0007A12C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x0007BF43 File Offset: 0x0007A143
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x0007BF50 File Offset: 0x0007A150
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x0007BF68 File Offset: 0x0007A168
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x0007BF80 File Offset: 0x0007A180
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x0007BF98 File Offset: 0x0007A198
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x0007BFB0 File Offset: 0x0007A1B0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x0007BFC8 File Offset: 0x0007A1C8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x0007BFD4 File Offset: 0x0007A1D4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x0007BFEB File Offset: 0x0007A1EB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x0007BFF4 File Offset: 0x0007A1F4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x0007C000 File Offset: 0x0007A200
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x0007C017 File Offset: 0x0007A217
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x0007C01F File Offset: 0x0007A21F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x0007C027 File Offset: 0x0007A227
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x0007C030 File Offset: 0x0007A230
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x0007C047 File Offset: 0x0007A247
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x0007C050 File Offset: 0x0007A250
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x0007C067 File Offset: 0x0007A267
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x0007C070 File Offset: 0x0007A270
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x0007C088 File Offset: 0x0007A288
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x0007C0A0 File Offset: 0x0007A2A0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000F0 RID: 240
		public struct Columns
		{
			// Token: 0x04000711 RID: 1809
			public static string Id = "Id";

			// Token: 0x04000712 RID: 1810
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000713 RID: 1811
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x04000714 RID: 1812
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x04000715 RID: 1813
			public static string TenBenhnhan = "ten_benhnhan";

			// Token: 0x04000716 RID: 1814
			public static string NgayHuy = "ngay_huy";

			// Token: 0x04000717 RID: 1815
			public static string SotienHuy = "sotien_huy";

			// Token: 0x04000718 RID: 1816
			public static string LoaiphieuHuy = "loaiphieu_huy";

			// Token: 0x04000719 RID: 1817
			public static string LydoHuy = "lydo_huy";

			// Token: 0x0400071A RID: 1818
			public static string NgayTao = "ngay_tao";

			// Token: 0x0400071B RID: 1819
			public static string NguoiTao = "nguoi_tao";
		}
	}
}
