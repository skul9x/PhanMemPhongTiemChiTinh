using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AC RID: 428
	[Serializable]
	public class TblKedonthuocTempt : ActiveRecord<TblKedonthuocTempt>, IActiveRecord, IRecordBase
	{
		// Token: 0x060032D2 RID: 13010 RVA: 0x000C8440 File Offset: 0x000C6640
		public TblKedonthuocTempt()
		{
			TblKedonthuocTempt.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060032D3 RID: 13011 RVA: 0x000C845F File Offset: 0x000C665F
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060032D4 RID: 13012 RVA: 0x000C846C File Offset: 0x000C666C
		public TblKedonthuocTempt(bool useDatabaseDefaults)
		{
			TblKedonthuocTempt.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060032D5 RID: 13013 RVA: 0x000C849E File Offset: 0x000C669E
		public TblKedonthuocTempt(object keyID)
		{
			TblKedonthuocTempt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x000C84BE File Offset: 0x000C66BE
		public TblKedonthuocTempt(string columnName, object columnValue)
		{
			TblKedonthuocTempt.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x000C84DF File Offset: 0x000C66DF
		protected static void SetSQLProps()
		{
			TblKedonthuocTempt.GetTableSchema();
		}

		// Token: 0x060032D8 RID: 13016 RVA: 0x000C84E8 File Offset: 0x000C66E8
		public static Query CreateQuery()
		{
			return new Query(TblKedonthuocTempt.Schema);
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x060032D9 RID: 13017 RVA: 0x000C8504 File Offset: 0x000C6704
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TblKedonthuocTempt>.BaseSchema == null)
				{
					TblKedonthuocTempt.SetSQLProps();
				}
				return RecordBase<TblKedonthuocTempt>.BaseSchema;
			}
		}

		// Token: 0x060032DA RID: 13018 RVA: 0x000C8530 File Offset: 0x000C6730
		private static void GetTableSchema()
		{
			if (!RecordBase<TblKedonthuocTempt>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("tbl_kedonthuoc_tempt", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_chitietdonthuoc";
				tableColumn.DataType = DbType.Int64;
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
				tableColumn2.ColumnName = "id_donthuoc";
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
				tableColumn3.ColumnName = "id_kho";
				tableColumn3.DataType = DbType.Int32;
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
				tableColumn4.ColumnName = "id_thuoc";
				tableColumn4.DataType = DbType.Int32;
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
				tableColumn5.ColumnName = "id_thuockho";
				tableColumn5.DataType = DbType.Int64;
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
				tableColumn6.ColumnName = "trang_thai";
				tableColumn6.DataType = DbType.Byte;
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
				tableColumn7.ColumnName = "ngay_kedon";
				tableColumn7.DataType = DbType.DateTime;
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
				tableColumn8.ColumnName = "so_luong";
				tableColumn8.DataType = DbType.Int32;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<TblKedonthuocTempt>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("tbl_kedonthuoc_tempt", table);
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x060032DB RID: 13019 RVA: 0x000C8960 File Offset: 0x000C6B60
		// (set) Token: 0x060032DC RID: 13020 RVA: 0x000C897D File Offset: 0x000C6B7D
		[Bindable(true)]
		[XmlAttribute("IdChitietdonthuoc")]
		public long IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TblKedonthuocTempt.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x060032DD RID: 13021 RVA: 0x000C8994 File Offset: 0x000C6B94
		// (set) Token: 0x060032DE RID: 13022 RVA: 0x000C89B1 File Offset: 0x000C6BB1
		[Bindable(true)]
		[XmlAttribute("IdDonthuoc")]
		public long IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TblKedonthuocTempt.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x060032DF RID: 13023 RVA: 0x000C89C8 File Offset: 0x000C6BC8
		// (set) Token: 0x060032E0 RID: 13024 RVA: 0x000C89E5 File Offset: 0x000C6BE5
		[XmlAttribute("IdKho")]
		[Bindable(true)]
		public int IdKho
		{
			get
			{
				return base.GetColumnValue<int>(TblKedonthuocTempt.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdKho, value);
			}
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x060032E1 RID: 13025 RVA: 0x000C89FC File Offset: 0x000C6BFC
		// (set) Token: 0x060032E2 RID: 13026 RVA: 0x000C8A19 File Offset: 0x000C6C19
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TblKedonthuocTempt.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdThuoc, value);
			}
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x060032E3 RID: 13027 RVA: 0x000C8A30 File Offset: 0x000C6C30
		// (set) Token: 0x060032E4 RID: 13028 RVA: 0x000C8A4D File Offset: 0x000C6C4D
		[XmlAttribute("IdThuockho")]
		[Bindable(true)]
		public long IdThuockho
		{
			get
			{
				return base.GetColumnValue<long>(TblKedonthuocTempt.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.IdThuockho, value);
			}
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x060032E5 RID: 13029 RVA: 0x000C8A64 File Offset: 0x000C6C64
		// (set) Token: 0x060032E6 RID: 13030 RVA: 0x000C8A81 File Offset: 0x000C6C81
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(TblKedonthuocTempt.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x060032E7 RID: 13031 RVA: 0x000C8A98 File Offset: 0x000C6C98
		// (set) Token: 0x060032E8 RID: 13032 RVA: 0x000C8AB5 File Offset: 0x000C6CB5
		[XmlAttribute("NgayKedon")]
		[Bindable(true)]
		public DateTime NgayKedon
		{
			get
			{
				return base.GetColumnValue<DateTime>(TblKedonthuocTempt.Columns.NgayKedon);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.NgayKedon, value);
			}
		}

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x060032E9 RID: 13033 RVA: 0x000C8ACC File Offset: 0x000C6CCC
		// (set) Token: 0x060032EA RID: 13034 RVA: 0x000C8AE9 File Offset: 0x000C6CE9
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TblKedonthuocTempt.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TblKedonthuocTempt.Columns.SoLuong, value);
			}
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x000C8B00 File Offset: 0x000C6D00
		public static void Insert(long varIdChitietdonthuoc, long varIdDonthuoc, int varIdKho, int varIdThuoc, long varIdThuockho, byte varTrangThai, DateTime varNgayKedon, int varSoLuong)
		{
			TblKedonthuocTempt tblKedonthuocTempt = new TblKedonthuocTempt();
			tblKedonthuocTempt.IdChitietdonthuoc = varIdChitietdonthuoc;
			tblKedonthuocTempt.IdDonthuoc = varIdDonthuoc;
			tblKedonthuocTempt.IdKho = varIdKho;
			tblKedonthuocTempt.IdThuoc = varIdThuoc;
			tblKedonthuocTempt.IdThuockho = varIdThuockho;
			tblKedonthuocTempt.TrangThai = varTrangThai;
			tblKedonthuocTempt.NgayKedon = varNgayKedon;
			tblKedonthuocTempt.SoLuong = varSoLuong;
			if (HttpContext.Current != null)
			{
				tblKedonthuocTempt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tblKedonthuocTempt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x000C8B98 File Offset: 0x000C6D98
		public static void Update(long varIdChitietdonthuoc, long varIdDonthuoc, int varIdKho, int varIdThuoc, long varIdThuockho, byte varTrangThai, DateTime varNgayKedon, int varSoLuong)
		{
			TblKedonthuocTempt tblKedonthuocTempt = new TblKedonthuocTempt();
			tblKedonthuocTempt.IdChitietdonthuoc = varIdChitietdonthuoc;
			tblKedonthuocTempt.IdDonthuoc = varIdDonthuoc;
			tblKedonthuocTempt.IdKho = varIdKho;
			tblKedonthuocTempt.IdThuoc = varIdThuoc;
			tblKedonthuocTempt.IdThuockho = varIdThuockho;
			tblKedonthuocTempt.TrangThai = varTrangThai;
			tblKedonthuocTempt.NgayKedon = varNgayKedon;
			tblKedonthuocTempt.SoLuong = varSoLuong;
			tblKedonthuocTempt.IsNew = false;
			if (HttpContext.Current != null)
			{
				tblKedonthuocTempt.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tblKedonthuocTempt.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x060032ED RID: 13037 RVA: 0x000C8C38 File Offset: 0x000C6E38
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[0];
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x060032EE RID: 13038 RVA: 0x000C8C5C File Offset: 0x000C6E5C
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[1];
			}
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x060032EF RID: 13039 RVA: 0x000C8C80 File Offset: 0x000C6E80
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[2];
			}
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x060032F0 RID: 13040 RVA: 0x000C8CA4 File Offset: 0x000C6EA4
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[3];
			}
		}

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x000C8CC8 File Offset: 0x000C6EC8
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[4];
			}
		}

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x060032F2 RID: 13042 RVA: 0x000C8CEC File Offset: 0x000C6EEC
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[5];
			}
		}

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x060032F3 RID: 13043 RVA: 0x000C8D10 File Offset: 0x000C6F10
		public static TableSchema.TableColumn NgayKedonColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[6];
			}
		}

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x060032F4 RID: 13044 RVA: 0x000C8D34 File Offset: 0x000C6F34
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TblKedonthuocTempt.Schema.Columns[7];
			}
		}

		// Token: 0x060032F5 RID: 13045 RVA: 0x000C8D58 File Offset: 0x000C6F58
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x000C8D70 File Offset: 0x000C6F70
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x000C8D88 File Offset: 0x000C6F88
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x000C8D90 File Offset: 0x000C6F90
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x000C8D99 File Offset: 0x000C6F99
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x000C8DA2 File Offset: 0x000C6FA2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x000C8DAC File Offset: 0x000C6FAC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x000C8DC4 File Offset: 0x000C6FC4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x000C8DDC File Offset: 0x000C6FDC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x000C8DF4 File Offset: 0x000C6FF4
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x000C8E0C File Offset: 0x000C700C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x000C8E24 File Offset: 0x000C7024
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x000C8E3B File Offset: 0x000C703B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x000C8E43 File Offset: 0x000C7043
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x000C8E4B File Offset: 0x000C704B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x000C8E54 File Offset: 0x000C7054
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x000C8E6C File Offset: 0x000C706C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x000C8E84 File Offset: 0x000C7084
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x000C8E9C File Offset: 0x000C709C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x000C8EB3 File Offset: 0x000C70B3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x000C8EC0 File Offset: 0x000C70C0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x000C8ED8 File Offset: 0x000C70D8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x000C8EF0 File Offset: 0x000C70F0
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x000C8F08 File Offset: 0x000C7108
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x000C8F20 File Offset: 0x000C7120
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x000C8F38 File Offset: 0x000C7138
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x000C8F44 File Offset: 0x000C7144
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x000C8F5B File Offset: 0x000C715B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x000C8F64 File Offset: 0x000C7164
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x000C8F70 File Offset: 0x000C7170
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x000C8F87 File Offset: 0x000C7187
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x000C8F8F File Offset: 0x000C718F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x000C8F97 File Offset: 0x000C7197
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x000C8FA0 File Offset: 0x000C71A0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x000C8FB7 File Offset: 0x000C71B7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x000C8FC0 File Offset: 0x000C71C0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x000C8FD7 File Offset: 0x000C71D7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x000C8FE0 File Offset: 0x000C71E0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x000C8FF8 File Offset: 0x000C71F8
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x000C9010 File Offset: 0x000C7210
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001AD RID: 429
		public struct Columns
		{
			// Token: 0x04000913 RID: 2323
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000914 RID: 2324
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000915 RID: 2325
			public static string IdKho = "id_kho";

			// Token: 0x04000916 RID: 2326
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000917 RID: 2327
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000918 RID: 2328
			public static string TrangThai = "trang_thai";

			// Token: 0x04000919 RID: 2329
			public static string NgayKedon = "ngay_kedon";

			// Token: 0x0400091A RID: 2330
			public static string SoLuong = "so_luong";
		}
	}
}
