using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B3 RID: 179
	[Serializable]
	public class KcbBienbanTuchoi : ActiveRecord<KcbBienbanTuchoi>, IActiveRecord, IRecordBase
	{
		// Token: 0x060015F8 RID: 5624 RVA: 0x000518D4 File Offset: 0x0004FAD4
		public KcbBienbanTuchoi()
		{
			KcbBienbanTuchoi.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x000518F3 File Offset: 0x0004FAF3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x00051900 File Offset: 0x0004FB00
		public KcbBienbanTuchoi(bool useDatabaseDefaults)
		{
			KcbBienbanTuchoi.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x00051932 File Offset: 0x0004FB32
		public KcbBienbanTuchoi(object keyID)
		{
			KcbBienbanTuchoi.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00051952 File Offset: 0x0004FB52
		public KcbBienbanTuchoi(string columnName, object columnValue)
		{
			KcbBienbanTuchoi.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x00051973 File Offset: 0x0004FB73
		protected static void SetSQLProps()
		{
			KcbBienbanTuchoi.GetTableSchema();
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x0005197C File Offset: 0x0004FB7C
		public static Query CreateQuery()
		{
			return new Query(KcbBienbanTuchoi.Schema);
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x00051998 File Offset: 0x0004FB98
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbBienbanTuchoi>.BaseSchema == null)
				{
					KcbBienbanTuchoi.SetSQLProps();
				}
				return RecordBase<KcbBienbanTuchoi>.BaseSchema;
			}
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x000519C4 File Offset: 0x0004FBC4
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbBienbanTuchoi>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_bienban_tuchoi", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "ma_luotkham";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 30;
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
				tableColumn4.ColumnName = "lydo_tuchoi";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 50;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "ngay_tuchoi";
				tableColumn5.DataType = DbType.DateTime;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = true;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				tableColumn5.DefaultSetting = "";
				tableColumn5.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "nguoi_giao";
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
				tableColumn7.ColumnName = "nguoi_nhan";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 255;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "id_nhanvien";
				tableColumn8.DataType = DbType.Int32;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "nguoi_tao";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 30;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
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
				tableColumn11.ColumnName = "ip_maytao";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 30;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "mac_maytao";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 30;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ip_maysua";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 30;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "mac_maysua";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 30;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_tao";
				tableColumn15.DataType = DbType.DateTime;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ngay_sua";
				tableColumn16.DataType = DbType.DateTime;
				tableColumn16.MaxLength = 0;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "da_in";
				tableColumn17.DataType = DbType.Boolean;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "((0))";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "nguoi_in";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 20;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				RecordBase<KcbBienbanTuchoi>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_bienban_tuchoi", table);
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x000522E8 File Offset: 0x000504E8
		// (set) Token: 0x06001602 RID: 5634 RVA: 0x00052305 File Offset: 0x00050505
		[XmlAttribute("Id")]
		[Bindable(true)]
		public long Id
		{
			get
			{
				return base.GetColumnValue<long>(KcbBienbanTuchoi.Columns.Id);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.Id, value);
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x0005231C File Offset: 0x0005051C
		// (set) Token: 0x06001604 RID: 5636 RVA: 0x00052339 File Offset: 0x00050539
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x0005234C File Offset: 0x0005054C
		// (set) Token: 0x06001606 RID: 5638 RVA: 0x00052369 File Offset: 0x00050569
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbBienbanTuchoi.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x00052380 File Offset: 0x00050580
		// (set) Token: 0x06001608 RID: 5640 RVA: 0x0005239D File Offset: 0x0005059D
		[Bindable(true)]
		[XmlAttribute("LydoTuchoi")]
		public string LydoTuchoi
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.LydoTuchoi);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.LydoTuchoi, value);
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x000523B0 File Offset: 0x000505B0
		// (set) Token: 0x0600160A RID: 5642 RVA: 0x000523CD File Offset: 0x000505CD
		[XmlAttribute("NgayTuchoi")]
		[Bindable(true)]
		public DateTime? NgayTuchoi
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBienbanTuchoi.Columns.NgayTuchoi);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.NgayTuchoi, value);
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x000523E4 File Offset: 0x000505E4
		// (set) Token: 0x0600160C RID: 5644 RVA: 0x00052401 File Offset: 0x00050601
		[Bindable(true)]
		[XmlAttribute("NguoiGiao")]
		public string NguoiGiao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.NguoiGiao);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.NguoiGiao, value);
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x00052414 File Offset: 0x00050614
		// (set) Token: 0x0600160E RID: 5646 RVA: 0x00052431 File Offset: 0x00050631
		[XmlAttribute("NguoiNhan")]
		[Bindable(true)]
		public string NguoiNhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.NguoiNhan);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.NguoiNhan, value);
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x00052444 File Offset: 0x00050644
		// (set) Token: 0x06001610 RID: 5648 RVA: 0x00052461 File Offset: 0x00050661
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public int? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<int?>(KcbBienbanTuchoi.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x00052478 File Offset: 0x00050678
		// (set) Token: 0x06001612 RID: 5650 RVA: 0x00052495 File Offset: 0x00050695
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x000524A8 File Offset: 0x000506A8
		// (set) Token: 0x06001614 RID: 5652 RVA: 0x000524C5 File Offset: 0x000506C5
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x000524D8 File Offset: 0x000506D8
		// (set) Token: 0x06001616 RID: 5654 RVA: 0x000524F5 File Offset: 0x000506F5
		[Bindable(true)]
		[XmlAttribute("IpMaytao")]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x00052508 File Offset: 0x00050708
		// (set) Token: 0x06001618 RID: 5656 RVA: 0x00052525 File Offset: 0x00050725
		[XmlAttribute("MacMaytao")]
		[Bindable(true)]
		public string MacMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.MacMaytao);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.MacMaytao, value);
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001619 RID: 5657 RVA: 0x00052538 File Offset: 0x00050738
		// (set) Token: 0x0600161A RID: 5658 RVA: 0x00052555 File Offset: 0x00050755
		[XmlAttribute("IpMaysua")]
		[Bindable(true)]
		public string IpMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.IpMaysua);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.IpMaysua, value);
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x00052568 File Offset: 0x00050768
		// (set) Token: 0x0600161C RID: 5660 RVA: 0x00052585 File Offset: 0x00050785
		[Bindable(true)]
		[XmlAttribute("MacMaysua")]
		public string MacMaysua
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.MacMaysua);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.MacMaysua, value);
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x0600161D RID: 5661 RVA: 0x00052598 File Offset: 0x00050798
		// (set) Token: 0x0600161E RID: 5662 RVA: 0x000525B5 File Offset: 0x000507B5
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBienbanTuchoi.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x000525CC File Offset: 0x000507CC
		// (set) Token: 0x06001620 RID: 5664 RVA: 0x000525E9 File Offset: 0x000507E9
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbBienbanTuchoi.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06001621 RID: 5665 RVA: 0x00052600 File Offset: 0x00050800
		// (set) Token: 0x06001622 RID: 5666 RVA: 0x0005261D File Offset: 0x0005081D
		[Bindable(true)]
		[XmlAttribute("DaIn")]
		public bool? DaIn
		{
			get
			{
				return base.GetColumnValue<bool?>(KcbBienbanTuchoi.Columns.DaIn);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.DaIn, value);
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x00052634 File Offset: 0x00050834
		// (set) Token: 0x06001624 RID: 5668 RVA: 0x00052651 File Offset: 0x00050851
		[Bindable(true)]
		[XmlAttribute("NguoiIn")]
		public string NguoiIn
		{
			get
			{
				return base.GetColumnValue<string>(KcbBienbanTuchoi.Columns.NguoiIn);
			}
			set
			{
				base.SetColumnValue(KcbBienbanTuchoi.Columns.NguoiIn, value);
			}
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00052664 File Offset: 0x00050864
		public static void Insert(string varMaLuotkham, long varIdBenhnhan, string varLydoTuchoi, DateTime? varNgayTuchoi, string varNguoiGiao, string varNguoiNhan, int? varIdNhanvien, string varNguoiTao, string varNguoiSua, string varIpMaytao, string varMacMaytao, string varIpMaysua, string varMacMaysua, DateTime? varNgayTao, DateTime? varNgaySua, bool? varDaIn, string varNguoiIn)
		{
			KcbBienbanTuchoi kcbBienbanTuchoi = new KcbBienbanTuchoi();
			kcbBienbanTuchoi.MaLuotkham = varMaLuotkham;
			kcbBienbanTuchoi.IdBenhnhan = varIdBenhnhan;
			kcbBienbanTuchoi.LydoTuchoi = varLydoTuchoi;
			kcbBienbanTuchoi.NgayTuchoi = varNgayTuchoi;
			kcbBienbanTuchoi.NguoiGiao = varNguoiGiao;
			kcbBienbanTuchoi.NguoiNhan = varNguoiNhan;
			kcbBienbanTuchoi.IdNhanvien = varIdNhanvien;
			kcbBienbanTuchoi.NguoiTao = varNguoiTao;
			kcbBienbanTuchoi.NguoiSua = varNguoiSua;
			kcbBienbanTuchoi.IpMaytao = varIpMaytao;
			kcbBienbanTuchoi.MacMaytao = varMacMaytao;
			kcbBienbanTuchoi.IpMaysua = varIpMaysua;
			kcbBienbanTuchoi.MacMaysua = varMacMaysua;
			kcbBienbanTuchoi.NgayTao = varNgayTao;
			kcbBienbanTuchoi.NgaySua = varNgaySua;
			kcbBienbanTuchoi.DaIn = varDaIn;
			kcbBienbanTuchoi.NguoiIn = varNguoiIn;
			if (HttpContext.Current != null)
			{
				kcbBienbanTuchoi.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBienbanTuchoi.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x0005274C File Offset: 0x0005094C
		public static void Update(long varId, string varMaLuotkham, long varIdBenhnhan, string varLydoTuchoi, DateTime? varNgayTuchoi, string varNguoiGiao, string varNguoiNhan, int? varIdNhanvien, string varNguoiTao, string varNguoiSua, string varIpMaytao, string varMacMaytao, string varIpMaysua, string varMacMaysua, DateTime? varNgayTao, DateTime? varNgaySua, bool? varDaIn, string varNguoiIn)
		{
			KcbBienbanTuchoi kcbBienbanTuchoi = new KcbBienbanTuchoi();
			kcbBienbanTuchoi.Id = varId;
			kcbBienbanTuchoi.MaLuotkham = varMaLuotkham;
			kcbBienbanTuchoi.IdBenhnhan = varIdBenhnhan;
			kcbBienbanTuchoi.LydoTuchoi = varLydoTuchoi;
			kcbBienbanTuchoi.NgayTuchoi = varNgayTuchoi;
			kcbBienbanTuchoi.NguoiGiao = varNguoiGiao;
			kcbBienbanTuchoi.NguoiNhan = varNguoiNhan;
			kcbBienbanTuchoi.IdNhanvien = varIdNhanvien;
			kcbBienbanTuchoi.NguoiTao = varNguoiTao;
			kcbBienbanTuchoi.NguoiSua = varNguoiSua;
			kcbBienbanTuchoi.IpMaytao = varIpMaytao;
			kcbBienbanTuchoi.MacMaytao = varMacMaytao;
			kcbBienbanTuchoi.IpMaysua = varIpMaysua;
			kcbBienbanTuchoi.MacMaysua = varMacMaysua;
			kcbBienbanTuchoi.NgayTao = varNgayTao;
			kcbBienbanTuchoi.NgaySua = varNgaySua;
			kcbBienbanTuchoi.DaIn = varDaIn;
			kcbBienbanTuchoi.NguoiIn = varNguoiIn;
			kcbBienbanTuchoi.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbBienbanTuchoi.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbBienbanTuchoi.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001627 RID: 5671 RVA: 0x00052848 File Offset: 0x00050A48
		public static TableSchema.TableColumn IdColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[0];
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x0005286C File Offset: 0x00050A6C
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[1];
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001629 RID: 5673 RVA: 0x00052890 File Offset: 0x00050A90
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[2];
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x000528B4 File Offset: 0x00050AB4
		public static TableSchema.TableColumn LydoTuchoiColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[3];
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x0600162B RID: 5675 RVA: 0x000528D8 File Offset: 0x00050AD8
		public static TableSchema.TableColumn NgayTuchoiColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[4];
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x000528FC File Offset: 0x00050AFC
		public static TableSchema.TableColumn NguoiGiaoColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[5];
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x00052920 File Offset: 0x00050B20
		public static TableSchema.TableColumn NguoiNhanColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[6];
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x00052944 File Offset: 0x00050B44
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[7];
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x00052968 File Offset: 0x00050B68
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[8];
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001630 RID: 5680 RVA: 0x0005298C File Offset: 0x00050B8C
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[9];
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x000529B0 File Offset: 0x00050BB0
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[10];
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001632 RID: 5682 RVA: 0x000529D4 File Offset: 0x00050BD4
		public static TableSchema.TableColumn MacMaytaoColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[11];
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x000529F8 File Offset: 0x00050BF8
		public static TableSchema.TableColumn IpMaysuaColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[12];
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x00052A1C File Offset: 0x00050C1C
		public static TableSchema.TableColumn MacMaysuaColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[13];
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x00052A40 File Offset: 0x00050C40
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[14];
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x00052A64 File Offset: 0x00050C64
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[15];
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x00052A88 File Offset: 0x00050C88
		public static TableSchema.TableColumn DaInColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[16];
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x00052AAC File Offset: 0x00050CAC
		public static TableSchema.TableColumn NguoiInColumn
		{
			get
			{
				return KcbBienbanTuchoi.Schema.Columns[17];
			}
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x00052AD0 File Offset: 0x00050CD0
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x00052AE8 File Offset: 0x00050CE8
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x00052B00 File Offset: 0x00050D00
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x00052B08 File Offset: 0x00050D08
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00052B11 File Offset: 0x00050D11
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x00052B1A File Offset: 0x00050D1A
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00052B24 File Offset: 0x00050D24
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x00052B3C File Offset: 0x00050D3C
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00052B54 File Offset: 0x00050D54
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00052B6C File Offset: 0x00050D6C
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00052B84 File Offset: 0x00050D84
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00052B9C File Offset: 0x00050D9C
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x00052BB3 File Offset: 0x00050DB3
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x00052BBB File Offset: 0x00050DBB
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x00052BC3 File Offset: 0x00050DC3
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x00052BCC File Offset: 0x00050DCC
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00052BE4 File Offset: 0x00050DE4
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x00052BFC File Offset: 0x00050DFC
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x00052C14 File Offset: 0x00050E14
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00052C2B File Offset: 0x00050E2B
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00052C38 File Offset: 0x00050E38
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00052C50 File Offset: 0x00050E50
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00052C68 File Offset: 0x00050E68
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00052C80 File Offset: 0x00050E80
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00052C98 File Offset: 0x00050E98
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00052CB0 File Offset: 0x00050EB0
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00052CBC File Offset: 0x00050EBC
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00052CD3 File Offset: 0x00050ED3
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00052CDC File Offset: 0x00050EDC
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00052CE8 File Offset: 0x00050EE8
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00052CFF File Offset: 0x00050EFF
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00052D07 File Offset: 0x00050F07
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00052D0F File Offset: 0x00050F0F
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00052D18 File Offset: 0x00050F18
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00052D2F File Offset: 0x00050F2F
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00052D38 File Offset: 0x00050F38
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00052D4F File Offset: 0x00050F4F
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00052D58 File Offset: 0x00050F58
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00052D70 File Offset: 0x00050F70
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00052D88 File Offset: 0x00050F88
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000B4 RID: 180
		public struct Columns
		{
			// Token: 0x040004CC RID: 1228
			public static string Id = "id";

			// Token: 0x040004CD RID: 1229
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040004CE RID: 1230
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040004CF RID: 1231
			public static string LydoTuchoi = "lydo_tuchoi";

			// Token: 0x040004D0 RID: 1232
			public static string NgayTuchoi = "ngay_tuchoi";

			// Token: 0x040004D1 RID: 1233
			public static string NguoiGiao = "nguoi_giao";

			// Token: 0x040004D2 RID: 1234
			public static string NguoiNhan = "nguoi_nhan";

			// Token: 0x040004D3 RID: 1235
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x040004D4 RID: 1236
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040004D5 RID: 1237
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040004D6 RID: 1238
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040004D7 RID: 1239
			public static string MacMaytao = "mac_maytao";

			// Token: 0x040004D8 RID: 1240
			public static string IpMaysua = "ip_maysua";

			// Token: 0x040004D9 RID: 1241
			public static string MacMaysua = "mac_maysua";

			// Token: 0x040004DA RID: 1242
			public static string NgayTao = "ngay_tao";

			// Token: 0x040004DB RID: 1243
			public static string NgaySua = "ngay_sua";

			// Token: 0x040004DC RID: 1244
			public static string DaIn = "da_in";

			// Token: 0x040004DD RID: 1245
			public static string NguoiIn = "nguoi_in";
		}
	}
}
