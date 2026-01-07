using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E3 RID: 227
	[Serializable]
	public class KcbThanhtoanPhanbotheoPTTT : ActiveRecord<KcbThanhtoanPhanbotheoPTTT>, IActiveRecord, IRecordBase
	{
		// Token: 0x06001E18 RID: 7704 RVA: 0x00073690 File Offset: 0x00071890
		public KcbThanhtoanPhanbotheoPTTT()
		{
			KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x000736AF File Offset: 0x000718AF
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x000736BC File Offset: 0x000718BC
		public KcbThanhtoanPhanbotheoPTTT(bool useDatabaseDefaults)
		{
			KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x000736EE File Offset: 0x000718EE
		public KcbThanhtoanPhanbotheoPTTT(object keyID)
		{
			KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x0007370E File Offset: 0x0007190E
		public KcbThanhtoanPhanbotheoPTTT(string columnName, object columnValue)
		{
			KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x0007372F File Offset: 0x0007192F
		protected static void SetSQLProps()
		{
			KcbThanhtoanPhanbotheoPTTT.GetTableSchema();
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x00073738 File Offset: 0x00071938
		public static Query CreateQuery()
		{
			return new Query(KcbThanhtoanPhanbotheoPTTT.Schema);
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x00073754 File Offset: 0x00071954
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbThanhtoanPhanbotheoPTTT>.BaseSchema == null)
				{
					KcbThanhtoanPhanbotheoPTTT.SetSQLProps();
				}
				return RecordBase<KcbThanhtoanPhanbotheoPTTT>.BaseSchema;
			}
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x00073780 File Offset: 0x00071980
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbThanhtoanPhanbotheoPTTT>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_thanhtoan_phanbotheoPTTT", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_thanhtoan";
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
				tableColumn2.ColumnName = "ma_pttt";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 20;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = true;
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
				tableColumn5.ColumnName = "noi_tru";
				tableColumn5.DataType = DbType.Byte;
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
				tableColumn6.ColumnName = "tong_tien";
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
				tableColumn7.ColumnName = "so_tien";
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
				tableColumn8.ColumnName = "nguoi_tao";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 30;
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
				tableColumn10.ColumnName = "nguoi_sua";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 30;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ngay_sua";
				tableColumn11.DataType = DbType.DateTime;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				RecordBase<KcbThanhtoanPhanbotheoPTTT>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_thanhtoan_phanbotheoPTTT", table);
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x00073D28 File Offset: 0x00071F28
		// (set) Token: 0x06001E22 RID: 7714 RVA: 0x00073D45 File Offset: 0x00071F45
		[Bindable(true)]
		[XmlAttribute("IdThanhtoan")]
		public long IdThanhtoan
		{
			get
			{
				return base.GetColumnValue<long>(KcbThanhtoanPhanbotheoPTTT.Columns.IdThanhtoan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.IdThanhtoan, value);
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x00073D5C File Offset: 0x00071F5C
		// (set) Token: 0x06001E24 RID: 7716 RVA: 0x00073D79 File Offset: 0x00071F79
		[XmlAttribute("MaPttt")]
		[Bindable(true)]
		public string MaPttt
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanPhanbotheoPTTT.Columns.MaPttt);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.MaPttt, value);
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x00073D8C File Offset: 0x00071F8C
		// (set) Token: 0x06001E26 RID: 7718 RVA: 0x00073DA9 File Offset: 0x00071FA9
		[Bindable(true)]
		[XmlAttribute("IdBenhnhan")]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbThanhtoanPhanbotheoPTTT.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x00073DC0 File Offset: 0x00071FC0
		// (set) Token: 0x06001E28 RID: 7720 RVA: 0x00073DDD File Offset: 0x00071FDD
		[XmlAttribute("MaLuotkham")]
		[Bindable(true)]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanPhanbotheoPTTT.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x00073DF0 File Offset: 0x00071FF0
		// (set) Token: 0x06001E2A RID: 7722 RVA: 0x00073E0D File Offset: 0x0007200D
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
		public byte NoiTru
		{
			get
			{
				return base.GetColumnValue<byte>(KcbThanhtoanPhanbotheoPTTT.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x00073E24 File Offset: 0x00072024
		// (set) Token: 0x06001E2C RID: 7724 RVA: 0x00073E41 File Offset: 0x00072041
		[Bindable(true)]
		[XmlAttribute("TongTien")]
		public decimal TongTien
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanPhanbotheoPTTT.Columns.TongTien);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.TongTien, value);
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x00073E58 File Offset: 0x00072058
		// (set) Token: 0x06001E2E RID: 7726 RVA: 0x00073E75 File Offset: 0x00072075
		[XmlAttribute("SoTien")]
		[Bindable(true)]
		public decimal SoTien
		{
			get
			{
				return base.GetColumnValue<decimal>(KcbThanhtoanPhanbotheoPTTT.Columns.SoTien);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.SoTien, value);
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x00073E8C File Offset: 0x0007208C
		// (set) Token: 0x06001E30 RID: 7728 RVA: 0x00073EA9 File Offset: 0x000720A9
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanPhanbotheoPTTT.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x00073EBC File Offset: 0x000720BC
		// (set) Token: 0x06001E32 RID: 7730 RVA: 0x00073ED9 File Offset: 0x000720D9
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbThanhtoanPhanbotheoPTTT.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00073EF0 File Offset: 0x000720F0
		// (set) Token: 0x06001E34 RID: 7732 RVA: 0x00073F0D File Offset: 0x0007210D
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbThanhtoanPhanbotheoPTTT.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x00073F20 File Offset: 0x00072120
		// (set) Token: 0x06001E36 RID: 7734 RVA: 0x00073F3D File Offset: 0x0007213D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbThanhtoanPhanbotheoPTTT.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbThanhtoanPhanbotheoPTTT.Columns.NgaySua, value);
			}
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x00073F54 File Offset: 0x00072154
		public static void Insert(long varIdThanhtoan, string varMaPttt, long varIdBenhnhan, string varMaLuotkham, byte varNoiTru, decimal varTongTien, decimal varSoTien, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbThanhtoanPhanbotheoPTTT kcbThanhtoanPhanbotheoPTTT = new KcbThanhtoanPhanbotheoPTTT();
			kcbThanhtoanPhanbotheoPTTT.IdThanhtoan = varIdThanhtoan;
			kcbThanhtoanPhanbotheoPTTT.MaPttt = varMaPttt;
			kcbThanhtoanPhanbotheoPTTT.IdBenhnhan = varIdBenhnhan;
			kcbThanhtoanPhanbotheoPTTT.MaLuotkham = varMaLuotkham;
			kcbThanhtoanPhanbotheoPTTT.NoiTru = varNoiTru;
			kcbThanhtoanPhanbotheoPTTT.TongTien = varTongTien;
			kcbThanhtoanPhanbotheoPTTT.SoTien = varSoTien;
			kcbThanhtoanPhanbotheoPTTT.NguoiTao = varNguoiTao;
			kcbThanhtoanPhanbotheoPTTT.NgayTao = varNgayTao;
			kcbThanhtoanPhanbotheoPTTT.NguoiSua = varNguoiSua;
			kcbThanhtoanPhanbotheoPTTT.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kcbThanhtoanPhanbotheoPTTT.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoanPhanbotheoPTTT.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x00074008 File Offset: 0x00072208
		public static void Update(long varIdThanhtoan, string varMaPttt, long varIdBenhnhan, string varMaLuotkham, byte varNoiTru, decimal varTongTien, decimal varSoTien, string varNguoiTao, DateTime varNgayTao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbThanhtoanPhanbotheoPTTT kcbThanhtoanPhanbotheoPTTT = new KcbThanhtoanPhanbotheoPTTT();
			kcbThanhtoanPhanbotheoPTTT.IdThanhtoan = varIdThanhtoan;
			kcbThanhtoanPhanbotheoPTTT.MaPttt = varMaPttt;
			kcbThanhtoanPhanbotheoPTTT.IdBenhnhan = varIdBenhnhan;
			kcbThanhtoanPhanbotheoPTTT.MaLuotkham = varMaLuotkham;
			kcbThanhtoanPhanbotheoPTTT.NoiTru = varNoiTru;
			kcbThanhtoanPhanbotheoPTTT.TongTien = varTongTien;
			kcbThanhtoanPhanbotheoPTTT.SoTien = varSoTien;
			kcbThanhtoanPhanbotheoPTTT.NguoiTao = varNguoiTao;
			kcbThanhtoanPhanbotheoPTTT.NgayTao = varNgayTao;
			kcbThanhtoanPhanbotheoPTTT.NguoiSua = varNguoiSua;
			kcbThanhtoanPhanbotheoPTTT.NgaySua = varNgaySua;
			kcbThanhtoanPhanbotheoPTTT.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbThanhtoanPhanbotheoPTTT.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbThanhtoanPhanbotheoPTTT.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x000740C4 File Offset: 0x000722C4
		public static TableSchema.TableColumn IdThanhtoanColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[0];
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x000740E8 File Offset: 0x000722E8
		public static TableSchema.TableColumn MaPtttColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[1];
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x0007410C File Offset: 0x0007230C
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[2];
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x00074130 File Offset: 0x00072330
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[3];
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x00074154 File Offset: 0x00072354
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[4];
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x00074178 File Offset: 0x00072378
		public static TableSchema.TableColumn TongTienColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[5];
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x0007419C File Offset: 0x0007239C
		public static TableSchema.TableColumn SoTienColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[6];
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x000741C0 File Offset: 0x000723C0
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[7];
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x000741E4 File Offset: 0x000723E4
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[8];
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x00074208 File Offset: 0x00072408
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[9];
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x0007422C File Offset: 0x0007242C
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbThanhtoanPhanbotheoPTTT.Schema.Columns[10];
			}
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x00074250 File Offset: 0x00072450
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x00074268 File Offset: 0x00072468
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x00074280 File Offset: 0x00072480
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x00074288 File Offset: 0x00072488
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x00074291 File Offset: 0x00072491
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x0007429A File Offset: 0x0007249A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000742A4 File Offset: 0x000724A4
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000742BC File Offset: 0x000724BC
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x000742D4 File Offset: 0x000724D4
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000742EC File Offset: 0x000724EC
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x00074304 File Offset: 0x00072504
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x0007431C File Offset: 0x0007251C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x00074333 File Offset: 0x00072533
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x0007433B File Offset: 0x0007253B
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x00074343 File Offset: 0x00072543
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0007434C File Offset: 0x0007254C
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x00074364 File Offset: 0x00072564
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x0007437C File Offset: 0x0007257C
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x00074394 File Offset: 0x00072594
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x000743AB File Offset: 0x000725AB
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000743B8 File Offset: 0x000725B8
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x000743D0 File Offset: 0x000725D0
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x000743E8 File Offset: 0x000725E8
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x00074400 File Offset: 0x00072600
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x00074418 File Offset: 0x00072618
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x00074430 File Offset: 0x00072630
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x0007443C File Offset: 0x0007263C
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x00074453 File Offset: 0x00072653
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x0007445C File Offset: 0x0007265C
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x00074468 File Offset: 0x00072668
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0007447F File Offset: 0x0007267F
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x00074487 File Offset: 0x00072687
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x0007448F File Offset: 0x0007268F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x00074498 File Offset: 0x00072698
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x000744AF File Offset: 0x000726AF
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000744B8 File Offset: 0x000726B8
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x000744CF File Offset: 0x000726CF
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x000744D8 File Offset: 0x000726D8
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x000744F0 File Offset: 0x000726F0
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x00074508 File Offset: 0x00072708
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000E4 RID: 228
		public struct Columns
		{
			// Token: 0x04000677 RID: 1655
			public static string IdThanhtoan = "id_thanhtoan";

			// Token: 0x04000678 RID: 1656
			public static string MaPttt = "ma_pttt";

			// Token: 0x04000679 RID: 1657
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x0400067A RID: 1658
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x0400067B RID: 1659
			public static string NoiTru = "noi_tru";

			// Token: 0x0400067C RID: 1660
			public static string TongTien = "tong_tien";

			// Token: 0x0400067D RID: 1661
			public static string SoTien = "so_tien";

			// Token: 0x0400067E RID: 1662
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x0400067F RID: 1663
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000680 RID: 1664
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000681 RID: 1665
			public static string NgaySua = "ngay_sua";
		}
	}
}
