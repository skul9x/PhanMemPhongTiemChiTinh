using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000177 RID: 375
	[Serializable]
	public class NoitruDmucBuong : ActiveRecord<NoitruDmucBuong>, IActiveRecord, IRecordBase
	{
		// Token: 0x060032C7 RID: 12999 RVA: 0x000C1CE4 File Offset: 0x000BFEE4
		public NoitruDmucBuong()
		{
			NoitruDmucBuong.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x000C1D03 File Offset: 0x000BFF03
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x000C1D10 File Offset: 0x000BFF10
		public NoitruDmucBuong(bool useDatabaseDefaults)
		{
			NoitruDmucBuong.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060032CA RID: 13002 RVA: 0x000C1D42 File Offset: 0x000BFF42
		public NoitruDmucBuong(object keyID)
		{
			NoitruDmucBuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060032CB RID: 13003 RVA: 0x000C1D62 File Offset: 0x000BFF62
		public NoitruDmucBuong(string columnName, object columnValue)
		{
			NoitruDmucBuong.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x000C1D83 File Offset: 0x000BFF83
		protected static void SetSQLProps()
		{
			NoitruDmucBuong.GetTableSchema();
		}

		// Token: 0x060032CD RID: 13005 RVA: 0x000C1D8C File Offset: 0x000BFF8C
		public static Query CreateQuery()
		{
			return new Query(NoitruDmucBuong.Schema);
		}

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x060032CE RID: 13006 RVA: 0x000C1DA8 File Offset: 0x000BFFA8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<NoitruDmucBuong>.BaseSchema == null)
				{
					NoitruDmucBuong.SetSQLProps();
				}
				return RecordBase<NoitruDmucBuong>.BaseSchema;
			}
		}

		// Token: 0x060032CF RID: 13007 RVA: 0x000C1DD4 File Offset: 0x000BFFD4
		private static void GetTableSchema()
		{
			if (!RecordBase<NoitruDmucBuong>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("noitru_dmuc_buong", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_buong";
				tableColumn.DataType = DbType.Int16;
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
				tableColumn2.ColumnName = "ma_buong";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ten_buong";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 50;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = false;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_khoanoitru";
				tableColumn4.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "don_gia";
				tableColumn5.DataType = DbType.Int32;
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
				tableColumn6.ColumnName = "mota_them";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 255;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "trang_thai";
				tableColumn7.DataType = DbType.Byte;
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
				tableColumn8.ColumnName = "stt_hthi";
				tableColumn8.DataType = DbType.Int16;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				RecordBase<NoitruDmucBuong>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("noitru_dmuc_buong", table);
			}
		}

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x060032D0 RID: 13008 RVA: 0x000C220C File Offset: 0x000C040C
		// (set) Token: 0x060032D1 RID: 13009 RVA: 0x000C2229 File Offset: 0x000C0429
		[XmlAttribute("IdBuong")]
		[Bindable(true)]
		public short IdBuong
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucBuong.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.IdBuong, value);
			}
		}

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x060032D2 RID: 13010 RVA: 0x000C2240 File Offset: 0x000C0440
		// (set) Token: 0x060032D3 RID: 13011 RVA: 0x000C225D File Offset: 0x000C045D
		[Bindable(true)]
		[XmlAttribute("MaBuong")]
		public string MaBuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucBuong.Columns.MaBuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.MaBuong, value);
			}
		}

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x060032D4 RID: 13012 RVA: 0x000C2270 File Offset: 0x000C0470
		// (set) Token: 0x060032D5 RID: 13013 RVA: 0x000C228D File Offset: 0x000C048D
		[Bindable(true)]
		[XmlAttribute("TenBuong")]
		public string TenBuong
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucBuong.Columns.TenBuong);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.TenBuong, value);
			}
		}

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x060032D6 RID: 13014 RVA: 0x000C22A0 File Offset: 0x000C04A0
		// (set) Token: 0x060032D7 RID: 13015 RVA: 0x000C22BD File Offset: 0x000C04BD
		[Bindable(true)]
		[XmlAttribute("IdKhoanoitru")]
		public short IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<short>(NoitruDmucBuong.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x060032D8 RID: 13016 RVA: 0x000C22D4 File Offset: 0x000C04D4
		// (set) Token: 0x060032D9 RID: 13017 RVA: 0x000C22F1 File Offset: 0x000C04F1
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public int DonGia
		{
			get
			{
				return base.GetColumnValue<int>(NoitruDmucBuong.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.DonGia, value);
			}
		}

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x060032DA RID: 13018 RVA: 0x000C2308 File Offset: 0x000C0508
		// (set) Token: 0x060032DB RID: 13019 RVA: 0x000C2325 File Offset: 0x000C0525
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(NoitruDmucBuong.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.MotaThem, value);
			}
		}

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x060032DC RID: 13020 RVA: 0x000C2338 File Offset: 0x000C0538
		// (set) Token: 0x060032DD RID: 13021 RVA: 0x000C2355 File Offset: 0x000C0555
		[XmlAttribute("TrangThai")]
		[Bindable(true)]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(NoitruDmucBuong.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.TrangThai, value);
			}
		}

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x060032DE RID: 13022 RVA: 0x000C236C File Offset: 0x000C056C
		// (set) Token: 0x060032DF RID: 13023 RVA: 0x000C2389 File Offset: 0x000C0589
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short? SttHthi
		{
			get
			{
				return base.GetColumnValue<short?>(NoitruDmucBuong.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(NoitruDmucBuong.Columns.SttHthi, value);
			}
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x000C23A0 File Offset: 0x000C05A0
		public static void Insert(string varMaBuong, string varTenBuong, short varIdKhoanoitru, int varDonGia, string varMotaThem, byte? varTrangThai, short? varSttHthi)
		{
			NoitruDmucBuong noitruDmucBuong = new NoitruDmucBuong();
			noitruDmucBuong.MaBuong = varMaBuong;
			noitruDmucBuong.TenBuong = varTenBuong;
			noitruDmucBuong.IdKhoanoitru = varIdKhoanoitru;
			noitruDmucBuong.DonGia = varDonGia;
			noitruDmucBuong.MotaThem = varMotaThem;
			noitruDmucBuong.TrangThai = varTrangThai;
			noitruDmucBuong.SttHthi = varSttHthi;
			if (HttpContext.Current != null)
			{
				noitruDmucBuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruDmucBuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x000C2430 File Offset: 0x000C0630
		public static void Update(short varIdBuong, string varMaBuong, string varTenBuong, short varIdKhoanoitru, int varDonGia, string varMotaThem, byte? varTrangThai, short? varSttHthi)
		{
			NoitruDmucBuong noitruDmucBuong = new NoitruDmucBuong();
			noitruDmucBuong.IdBuong = varIdBuong;
			noitruDmucBuong.MaBuong = varMaBuong;
			noitruDmucBuong.TenBuong = varTenBuong;
			noitruDmucBuong.IdKhoanoitru = varIdKhoanoitru;
			noitruDmucBuong.DonGia = varDonGia;
			noitruDmucBuong.MotaThem = varMotaThem;
			noitruDmucBuong.TrangThai = varTrangThai;
			noitruDmucBuong.SttHthi = varSttHthi;
			noitruDmucBuong.IsNew = false;
			if (HttpContext.Current != null)
			{
				noitruDmucBuong.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				noitruDmucBuong.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x060032E2 RID: 13026 RVA: 0x000C24D0 File Offset: 0x000C06D0
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[0];
			}
		}

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x060032E3 RID: 13027 RVA: 0x000C24F4 File Offset: 0x000C06F4
		public static TableSchema.TableColumn MaBuongColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[1];
			}
		}

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x060032E4 RID: 13028 RVA: 0x000C2518 File Offset: 0x000C0718
		public static TableSchema.TableColumn TenBuongColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[2];
			}
		}

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x060032E5 RID: 13029 RVA: 0x000C253C File Offset: 0x000C073C
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[3];
			}
		}

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x060032E6 RID: 13030 RVA: 0x000C2560 File Offset: 0x000C0760
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[4];
			}
		}

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x060032E7 RID: 13031 RVA: 0x000C2584 File Offset: 0x000C0784
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[5];
			}
		}

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x060032E8 RID: 13032 RVA: 0x000C25A8 File Offset: 0x000C07A8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[6];
			}
		}

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x060032E9 RID: 13033 RVA: 0x000C25CC File Offset: 0x000C07CC
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return NoitruDmucBuong.Schema.Columns[7];
			}
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x000C25F0 File Offset: 0x000C07F0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x000C2608 File Offset: 0x000C0808
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x000C2620 File Offset: 0x000C0820
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x000C2628 File Offset: 0x000C0828
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x000C2631 File Offset: 0x000C0831
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x000C263A File Offset: 0x000C083A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x000C2644 File Offset: 0x000C0844
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x000C265C File Offset: 0x000C085C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x000C2674 File Offset: 0x000C0874
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x000C268C File Offset: 0x000C088C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x000C26A4 File Offset: 0x000C08A4
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060032F5 RID: 13045 RVA: 0x000C26BC File Offset: 0x000C08BC
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x000C26D3 File Offset: 0x000C08D3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x000C26DB File Offset: 0x000C08DB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x000C26E3 File Offset: 0x000C08E3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x000C26EC File Offset: 0x000C08EC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x000C2704 File Offset: 0x000C0904
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x000C271C File Offset: 0x000C091C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x000C2734 File Offset: 0x000C0934
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x000C274B File Offset: 0x000C094B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x000C2758 File Offset: 0x000C0958
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x000C2770 File Offset: 0x000C0970
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x000C2788 File Offset: 0x000C0988
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x000C27A0 File Offset: 0x000C09A0
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x000C27B8 File Offset: 0x000C09B8
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x000C27D0 File Offset: 0x000C09D0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x000C27DC File Offset: 0x000C09DC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x000C27F3 File Offset: 0x000C09F3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x000C27FC File Offset: 0x000C09FC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x000C2808 File Offset: 0x000C0A08
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x000C281F File Offset: 0x000C0A1F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x000C2827 File Offset: 0x000C0A27
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x000C282F File Offset: 0x000C0A2F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x000C2838 File Offset: 0x000C0A38
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x000C284F File Offset: 0x000C0A4F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x000C2858 File Offset: 0x000C0A58
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x000C286F File Offset: 0x000C0A6F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x000C2878 File Offset: 0x000C0A78
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x000C2890 File Offset: 0x000C0A90
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x000C28A8 File Offset: 0x000C0AA8
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000178 RID: 376
		public struct Columns
		{
			// Token: 0x04000AC0 RID: 2752
			public static string IdBuong = "id_buong";

			// Token: 0x04000AC1 RID: 2753
			public static string MaBuong = "ma_buong";

			// Token: 0x04000AC2 RID: 2754
			public static string TenBuong = "ten_buong";

			// Token: 0x04000AC3 RID: 2755
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x04000AC4 RID: 2756
			public static string DonGia = "don_gia";

			// Token: 0x04000AC5 RID: 2757
			public static string MotaThem = "mota_them";

			// Token: 0x04000AC6 RID: 2758
			public static string TrangThai = "trang_thai";

			// Token: 0x04000AC7 RID: 2759
			public static string SttHthi = "stt_hthi";
		}
	}
}
