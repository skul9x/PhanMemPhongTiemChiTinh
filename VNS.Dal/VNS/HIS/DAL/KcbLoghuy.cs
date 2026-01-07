using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BB RID: 187
	[Serializable]
	public class KcbLoghuy : ActiveRecord<KcbLoghuy>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001824 RID: 6180 RVA: 0x0005C140 File Offset: 0x0005A340
		public KcbLoghuy()
		{
			KcbLoghuy.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0005C15F File Offset: 0x0005A35F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0005C16C File Offset: 0x0005A36C
		public KcbLoghuy(bool useDatabaseDefaults)
		{
			KcbLoghuy.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0005C19E File Offset: 0x0005A39E
		public KcbLoghuy(object keyID)
		{
			KcbLoghuy.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0005C1BE File Offset: 0x0005A3BE
		public KcbLoghuy(string columnName, object columnValue)
		{
			KcbLoghuy.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0005C1DF File Offset: 0x0005A3DF
		protected static void SetSQLProps()
		{
			KcbLoghuy.GetTableSchema();
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x0005C1E8 File Offset: 0x0005A3E8
		public static Query CreateQuery()
		{
			return new Query(KcbLoghuy.Schema);
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x0005C204 File Offset: 0x0005A404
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

		// Token: 0x0600182C RID: 6188 RVA: 0x0005C230 File Offset: 0x0005A430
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
				tableColumn5.ColumnName = "ngay_huy";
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
				tableColumn6.ColumnName = "sotien_huy";
				tableColumn6.DataType = DbType.Decimal;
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
				tableColumn7.ColumnName = "loaiphieu_huy";
				tableColumn7.DataType = DbType.Byte;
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
				tableColumn8.ColumnName = "lydo_huy";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 255;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "ngay_tao";
				tableColumn9.DataType = DbType.DateTime;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "nguoi_tao";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = false;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				RecordBase<KcbLoghuy>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_loghuy", table);
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x0005C760 File Offset: 0x0005A960
		// (set) Token: 0x0600182E RID: 6190 RVA: 0x0005C77D File Offset: 0x0005A97D
		[XmlAttribute("Id")]
		[Bindable(true)]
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

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x0005C794 File Offset: 0x0005A994
		// (set) Token: 0x06001830 RID: 6192 RVA: 0x0005C7B1 File Offset: 0x0005A9B1
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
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

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001831 RID: 6193 RVA: 0x0005C7C8 File Offset: 0x0005A9C8
		// (set) Token: 0x06001832 RID: 6194 RVA: 0x0005C7E5 File Offset: 0x0005A9E5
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

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x0005C7FC File Offset: 0x0005A9FC
		// (set) Token: 0x06001834 RID: 6196 RVA: 0x0005C819 File Offset: 0x0005AA19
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

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x0005C82C File Offset: 0x0005AA2C
		// (set) Token: 0x06001836 RID: 6198 RVA: 0x0005C849 File Offset: 0x0005AA49
		[Bindable(true)]
		[XmlAttribute("NgayHuy")]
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

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x0005C860 File Offset: 0x0005AA60
		// (set) Token: 0x06001838 RID: 6200 RVA: 0x0005C87D File Offset: 0x0005AA7D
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

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x0005C894 File Offset: 0x0005AA94
		// (set) Token: 0x0600183A RID: 6202 RVA: 0x0005C8B1 File Offset: 0x0005AAB1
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

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x0005C8C8 File Offset: 0x0005AAC8
		// (set) Token: 0x0600183C RID: 6204 RVA: 0x0005C8E5 File Offset: 0x0005AAE5
		[XmlAttribute("LydoHuy")]
		[Bindable(true)]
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

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x0005C8F8 File Offset: 0x0005AAF8
		// (set) Token: 0x0600183E RID: 6206 RVA: 0x0005C915 File Offset: 0x0005AB15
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

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x0005C92C File Offset: 0x0005AB2C
		// (set) Token: 0x06001840 RID: 6208 RVA: 0x0005C949 File Offset: 0x0005AB49
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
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

		// Token: 0x06001841 RID: 6209 RVA: 0x0005C95C File Offset: 0x0005AB5C
		public static void Insert(short varIdNhanvien, long varIdBenhnhan, string varMaLuotkham, DateTime varNgayHuy, decimal varSotienHuy, byte varLoaiphieuHuy, string varLydoHuy, DateTime varNgayTao, string varNguoiTao)
		{
			KcbLoghuy kcbLoghuy = new KcbLoghuy();
			kcbLoghuy.IdNhanvien = varIdNhanvien;
			kcbLoghuy.IdBenhnhan = varIdBenhnhan;
			kcbLoghuy.MaLuotkham = varMaLuotkham;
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

		// Token: 0x06001842 RID: 6210 RVA: 0x0005C9FC File Offset: 0x0005ABFC
		public static void Update(long varId, short varIdNhanvien, long varIdBenhnhan, string varMaLuotkham, DateTime varNgayHuy, decimal varSotienHuy, byte varLoaiphieuHuy, string varLydoHuy, DateTime varNgayTao, string varNguoiTao)
		{
			KcbLoghuy kcbLoghuy = new KcbLoghuy();
			kcbLoghuy.Id = varId;
			kcbLoghuy.IdNhanvien = varIdNhanvien;
			kcbLoghuy.IdBenhnhan = varIdBenhnhan;
			kcbLoghuy.MaLuotkham = varMaLuotkham;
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

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x0005CAB0 File Offset: 0x0005ACB0
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[0];
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x0005CAD4 File Offset: 0x0005ACD4
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[1];
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x0005CAF8 File Offset: 0x0005ACF8
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[2];
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x0005CB1C File Offset: 0x0005AD1C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[3];
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x0005CB40 File Offset: 0x0005AD40
		public static TableSchema.TableColumn NgayHuyColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[4];
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06001848 RID: 6216 RVA: 0x0005CB64 File Offset: 0x0005AD64
		public static TableSchema.TableColumn SotienHuyColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[5];
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06001849 RID: 6217 RVA: 0x0005CB88 File Offset: 0x0005AD88
		public static TableSchema.TableColumn LoaiphieuHuyColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[6];
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x0005CBAC File Offset: 0x0005ADAC
		public static TableSchema.TableColumn LydoHuyColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[7];
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x0600184B RID: 6219 RVA: 0x0005CBD0 File Offset: 0x0005ADD0
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[8];
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x0005CBF4 File Offset: 0x0005ADF4
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbLoghuy.Schema.Columns[9];
			}
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0005CC18 File Offset: 0x0005AE18
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x0005CC30 File Offset: 0x0005AE30
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0005CC48 File Offset: 0x0005AE48
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0005CC50 File Offset: 0x0005AE50
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x0005CC59 File Offset: 0x0005AE59
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x0005CC62 File Offset: 0x0005AE62
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x0005CC6C File Offset: 0x0005AE6C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x0005CC84 File Offset: 0x0005AE84
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0005CC9C File Offset: 0x0005AE9C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x0005CCB4 File Offset: 0x0005AEB4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x0005CCCC File Offset: 0x0005AECC
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0005CCE4 File Offset: 0x0005AEE4
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x0005CCFB File Offset: 0x0005AEFB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0005CD03 File Offset: 0x0005AF03
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0005CD0B File Offset: 0x0005AF0B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0005CD14 File Offset: 0x0005AF14
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0005CD2C File Offset: 0x0005AF2C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0005CD44 File Offset: 0x0005AF44
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0005CD5C File Offset: 0x0005AF5C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0005CD73 File Offset: 0x0005AF73
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0005CD80 File Offset: 0x0005AF80
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0005CD98 File Offset: 0x0005AF98
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x0005CDB0 File Offset: 0x0005AFB0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x0005CDC8 File Offset: 0x0005AFC8
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0005CDE0 File Offset: 0x0005AFE0
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0005CDF8 File Offset: 0x0005AFF8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0005CE04 File Offset: 0x0005B004
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0005CE1B File Offset: 0x0005B01B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0005CE24 File Offset: 0x0005B024
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0005CE30 File Offset: 0x0005B030
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0005CE47 File Offset: 0x0005B047
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0005CE4F File Offset: 0x0005B04F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x0005CE57 File Offset: 0x0005B057
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0005CE60 File Offset: 0x0005B060
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x0005CE77 File Offset: 0x0005B077
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x0005CE80 File Offset: 0x0005B080
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0005CE97 File Offset: 0x0005B097
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0005CEA0 File Offset: 0x0005B0A0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0005CEB8 File Offset: 0x0005B0B8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0005CED0 File Offset: 0x0005B0D0
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000BC RID: 188
		public struct Columns
		{
			// Token: 0x04000539 RID: 1337
			public static string Id = "Id";

			// Token: 0x0400053A RID: 1338
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x0400053B RID: 1339
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400053C RID: 1340
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400053D RID: 1341
			public static string NgayHuy = "ngay_huy";

			// Token: 0x0400053E RID: 1342
			public static string SotienHuy = "sotien_huy";

			// Token: 0x0400053F RID: 1343
			public static string LoaiphieuHuy = "loaiphieu_huy";

			// Token: 0x04000540 RID: 1344
			public static string LydoHuy = "lydo_huy";

			// Token: 0x04000541 RID: 1345
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000542 RID: 1346
			public static string NguoiTao = "nguoi_tao";
		}
	}
}
