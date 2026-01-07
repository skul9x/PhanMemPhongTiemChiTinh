using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C3 RID: 195
	[Serializable]
	public class KcbPhieuchuyenvien : ActiveRecord<KcbPhieuchuyenvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x060019D4 RID: 6612 RVA: 0x000636A8 File Offset: 0x000618A8
		public KcbPhieuchuyenvien()
		{
			KcbPhieuchuyenvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x000636C7 File Offset: 0x000618C7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x000636D4 File Offset: 0x000618D4
		public KcbPhieuchuyenvien(bool useDatabaseDefaults)
		{
			KcbPhieuchuyenvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x00063706 File Offset: 0x00061906
		public KcbPhieuchuyenvien(object keyID)
		{
			KcbPhieuchuyenvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x00063726 File Offset: 0x00061926
		public KcbPhieuchuyenvien(string columnName, object columnValue)
		{
			KcbPhieuchuyenvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x00063747 File Offset: 0x00061947
		protected static void SetSQLProps()
		{
			KcbPhieuchuyenvien.GetTableSchema();
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00063750 File Offset: 0x00061950
		public static Query CreateQuery()
		{
			return new Query(KcbPhieuchuyenvien.Schema);
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x0006376C File Offset: 0x0006196C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KcbPhieuchuyenvien>.BaseSchema == null)
				{
					KcbPhieuchuyenvien.SetSQLProps();
				}
				return RecordBase<KcbPhieuchuyenvien>.BaseSchema;
			}
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x00063798 File Offset: 0x00061998
		private static void GetTableSchema()
		{
			if (!RecordBase<KcbPhieuchuyenvien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("kcb_phieuchuyenvien", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu";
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
				tableColumn2.ColumnName = "so_chuyentuyen";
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
				tableColumn5.ColumnName = "ngay_chuyenvien";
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
				tableColumn6.ColumnName = "id_benhvien_chuyenden";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "dauhieu_cls";
				tableColumn7.DataType = DbType.String;
				tableColumn7.MaxLength = 500;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = true;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				tableColumn7.DefaultSetting = "";
				tableColumn7.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "ketqua_xn_cls";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 500;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "mabenh";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 10;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "chan_doan";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 500;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "thuoc_sudung";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 500;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "trangthai_benhnhan";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 500;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "lydo_chuyen";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 255;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "huong_dieutri";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 255;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "phuongtien_chuyen";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 100;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ten_nguoichuyen";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 100;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "id_khoanoitru";
				tableColumn17.DataType = DbType.Int32;
				tableColumn17.MaxLength = 0;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_buong";
				tableColumn18.DataType = DbType.Int32;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "id_giuong";
				tableColumn19.DataType = DbType.Int32;
				tableColumn19.MaxLength = 0;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "id_ravien";
				tableColumn20.DataType = DbType.Int32;
				tableColumn20.MaxLength = 0;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				TableSchema.TableColumn tableColumn21 = new TableSchema.TableColumn(table);
				tableColumn21.ColumnName = "noi_tru";
				tableColumn21.DataType = DbType.Byte;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = false;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "id_bacsi_chuyenvien";
				tableColumn22.DataType = DbType.Int16;
				tableColumn22.MaxLength = 0;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				TableSchema.TableColumn tableColumn23 = new TableSchema.TableColumn(table);
				tableColumn23.ColumnName = "ngay_tao";
				tableColumn23.DataType = DbType.DateTime;
				tableColumn23.MaxLength = 0;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = false;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "nguoi_tao";
				tableColumn24.DataType = DbType.String;
				tableColumn24.MaxLength = 30;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = false;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ip_maytao";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 30;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "nguoi_sua";
				tableColumn26.DataType = DbType.String;
				tableColumn26.MaxLength = 30;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ngay_sua";
				tableColumn27.DataType = DbType.DateTime;
				tableColumn27.MaxLength = 0;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				RecordBase<KcbPhieuchuyenvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("kcb_phieuchuyenvien", table);
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x060019DD RID: 6621 RVA: 0x00064530 File Offset: 0x00062730
		// (set) Token: 0x060019DE RID: 6622 RVA: 0x0006454D File Offset: 0x0006274D
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuchuyenvien.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdPhieu, value);
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x060019DF RID: 6623 RVA: 0x00064564 File Offset: 0x00062764
		// (set) Token: 0x060019E0 RID: 6624 RVA: 0x00064581 File Offset: 0x00062781
		[Bindable(true)]
		[XmlAttribute("SoChuyentuyen")]
		public long SoChuyentuyen
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuchuyenvien.Columns.SoChuyentuyen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.SoChuyentuyen, value);
			}
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x00064598 File Offset: 0x00062798
		// (set) Token: 0x060019E2 RID: 6626 RVA: 0x000645B5 File Offset: 0x000627B5
		[XmlAttribute("IdBenhnhan")]
		[Bindable(true)]
		public long IdBenhnhan
		{
			get
			{
				return base.GetColumnValue<long>(KcbPhieuchuyenvien.Columns.IdBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdBenhnhan, value);
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x000645CC File Offset: 0x000627CC
		// (set) Token: 0x060019E4 RID: 6628 RVA: 0x000645E9 File Offset: 0x000627E9
		[Bindable(true)]
		[XmlAttribute("MaLuotkham")]
		public string MaLuotkham
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.MaLuotkham);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.MaLuotkham, value);
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x000645FC File Offset: 0x000627FC
		// (set) Token: 0x060019E6 RID: 6630 RVA: 0x00064619 File Offset: 0x00062819
		[Bindable(true)]
		[XmlAttribute("NgayChuyenvien")]
		public DateTime NgayChuyenvien
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuchuyenvien.Columns.NgayChuyenvien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NgayChuyenvien, value);
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x00064630 File Offset: 0x00062830
		// (set) Token: 0x060019E8 RID: 6632 RVA: 0x0006464D File Offset: 0x0006284D
		[XmlAttribute("IdBenhvienChuyenden")]
		[Bindable(true)]
		public short IdBenhvienChuyenden
		{
			get
			{
				return base.GetColumnValue<short>(KcbPhieuchuyenvien.Columns.IdBenhvienChuyenden);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdBenhvienChuyenden, value);
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x00064664 File Offset: 0x00062864
		// (set) Token: 0x060019EA RID: 6634 RVA: 0x00064681 File Offset: 0x00062881
		[XmlAttribute("DauhieuCls")]
		[Bindable(true)]
		public string DauhieuCls
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.DauhieuCls);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.DauhieuCls, value);
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x00064694 File Offset: 0x00062894
		// (set) Token: 0x060019EC RID: 6636 RVA: 0x000646B1 File Offset: 0x000628B1
		[XmlAttribute("KetquaXnCls")]
		[Bindable(true)]
		public string KetquaXnCls
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.KetquaXnCls);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.KetquaXnCls, value);
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060019ED RID: 6637 RVA: 0x000646C4 File Offset: 0x000628C4
		// (set) Token: 0x060019EE RID: 6638 RVA: 0x000646E1 File Offset: 0x000628E1
		[Bindable(true)]
		[XmlAttribute("Mabenh")]
		public string Mabenh
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.Mabenh);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.Mabenh, value);
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x060019EF RID: 6639 RVA: 0x000646F4 File Offset: 0x000628F4
		// (set) Token: 0x060019F0 RID: 6640 RVA: 0x00064711 File Offset: 0x00062911
		[XmlAttribute("ChanDoan")]
		[Bindable(true)]
		public string ChanDoan
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.ChanDoan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.ChanDoan, value);
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x060019F1 RID: 6641 RVA: 0x00064724 File Offset: 0x00062924
		// (set) Token: 0x060019F2 RID: 6642 RVA: 0x00064741 File Offset: 0x00062941
		[XmlAttribute("ThuocSudung")]
		[Bindable(true)]
		public string ThuocSudung
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.ThuocSudung);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.ThuocSudung, value);
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x060019F3 RID: 6643 RVA: 0x00064754 File Offset: 0x00062954
		// (set) Token: 0x060019F4 RID: 6644 RVA: 0x00064771 File Offset: 0x00062971
		[Bindable(true)]
		[XmlAttribute("TrangthaiBenhnhan")]
		public string TrangthaiBenhnhan
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.TrangthaiBenhnhan);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.TrangthaiBenhnhan, value);
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x00064784 File Offset: 0x00062984
		// (set) Token: 0x060019F6 RID: 6646 RVA: 0x000647A1 File Offset: 0x000629A1
		[XmlAttribute("LydoChuyen")]
		[Bindable(true)]
		public string LydoChuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.LydoChuyen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.LydoChuyen, value);
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x000647B4 File Offset: 0x000629B4
		// (set) Token: 0x060019F8 RID: 6648 RVA: 0x000647D1 File Offset: 0x000629D1
		[Bindable(true)]
		[XmlAttribute("HuongDieutri")]
		public string HuongDieutri
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.HuongDieutri);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.HuongDieutri, value);
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x000647E4 File Offset: 0x000629E4
		// (set) Token: 0x060019FA RID: 6650 RVA: 0x00064801 File Offset: 0x00062A01
		[Bindable(true)]
		[XmlAttribute("PhuongtienChuyen")]
		public string PhuongtienChuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.PhuongtienChuyen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.PhuongtienChuyen, value);
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x00064814 File Offset: 0x00062A14
		// (set) Token: 0x060019FC RID: 6652 RVA: 0x00064831 File Offset: 0x00062A31
		[Bindable(true)]
		[XmlAttribute("TenNguoichuyen")]
		public string TenNguoichuyen
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.TenNguoichuyen);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.TenNguoichuyen, value);
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x00064844 File Offset: 0x00062A44
		// (set) Token: 0x060019FE RID: 6654 RVA: 0x00064861 File Offset: 0x00062A61
		[XmlAttribute("IdKhoanoitru")]
		[Bindable(true)]
		public int? IdKhoanoitru
		{
			get
			{
				return base.GetColumnValue<int?>(KcbPhieuchuyenvien.Columns.IdKhoanoitru);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdKhoanoitru, value);
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x00064878 File Offset: 0x00062A78
		// (set) Token: 0x06001A00 RID: 6656 RVA: 0x00064895 File Offset: 0x00062A95
		[Bindable(true)]
		[XmlAttribute("IdBuong")]
		public int? IdBuong
		{
			get
			{
				return base.GetColumnValue<int?>(KcbPhieuchuyenvien.Columns.IdBuong);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdBuong, value);
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x000648AC File Offset: 0x00062AAC
		// (set) Token: 0x06001A02 RID: 6658 RVA: 0x000648C9 File Offset: 0x00062AC9
		[Bindable(true)]
		[XmlAttribute("IdGiuong")]
		public int? IdGiuong
		{
			get
			{
				return base.GetColumnValue<int?>(KcbPhieuchuyenvien.Columns.IdGiuong);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdGiuong, value);
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x000648E0 File Offset: 0x00062AE0
		// (set) Token: 0x06001A04 RID: 6660 RVA: 0x000648FD File Offset: 0x00062AFD
		[Bindable(true)]
		[XmlAttribute("IdRavien")]
		public int? IdRavien
		{
			get
			{
				return base.GetColumnValue<int?>(KcbPhieuchuyenvien.Columns.IdRavien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdRavien, value);
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06001A05 RID: 6661 RVA: 0x00064914 File Offset: 0x00062B14
		// (set) Token: 0x06001A06 RID: 6662 RVA: 0x00064931 File Offset: 0x00062B31
		[Bindable(true)]
		[XmlAttribute("NoiTru")]
		public byte NoiTru
		{
			get
			{
				return base.GetColumnValue<byte>(KcbPhieuchuyenvien.Columns.NoiTru);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NoiTru, value);
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06001A07 RID: 6663 RVA: 0x00064948 File Offset: 0x00062B48
		// (set) Token: 0x06001A08 RID: 6664 RVA: 0x00064965 File Offset: 0x00062B65
		[Bindable(true)]
		[XmlAttribute("IdBacsiChuyenvien")]
		public short? IdBacsiChuyenvien
		{
			get
			{
				return base.GetColumnValue<short?>(KcbPhieuchuyenvien.Columns.IdBacsiChuyenvien);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IdBacsiChuyenvien, value);
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x0006497C File Offset: 0x00062B7C
		// (set) Token: 0x06001A0A RID: 6666 RVA: 0x00064999 File Offset: 0x00062B99
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime>(KcbPhieuchuyenvien.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NgayTao, value);
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06001A0B RID: 6667 RVA: 0x000649B0 File Offset: 0x00062BB0
		// (set) Token: 0x06001A0C RID: 6668 RVA: 0x000649CD File Offset: 0x00062BCD
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06001A0D RID: 6669 RVA: 0x000649E0 File Offset: 0x00062BE0
		// (set) Token: 0x06001A0E RID: 6670 RVA: 0x000649FD File Offset: 0x00062BFD
		[XmlAttribute("IpMaytao")]
		[Bindable(true)]
		public string IpMaytao
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.IpMaytao);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.IpMaytao, value);
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x00064A10 File Offset: 0x00062C10
		// (set) Token: 0x06001A10 RID: 6672 RVA: 0x00064A2D File Offset: 0x00062C2D
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KcbPhieuchuyenvien.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x00064A40 File Offset: 0x00062C40
		// (set) Token: 0x06001A12 RID: 6674 RVA: 0x00064A5D File Offset: 0x00062C5D
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KcbPhieuchuyenvien.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KcbPhieuchuyenvien.Columns.NgaySua, value);
			}
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x00064A74 File Offset: 0x00062C74
		public static void Insert(long varSoChuyentuyen, long varIdBenhnhan, string varMaLuotkham, DateTime varNgayChuyenvien, short varIdBenhvienChuyenden, string varDauhieuCls, string varKetquaXnCls, string varMabenh, string varChanDoan, string varThuocSudung, string varTrangthaiBenhnhan, string varLydoChuyen, string varHuongDieutri, string varPhuongtienChuyen, string varTenNguoichuyen, int? varIdKhoanoitru, int? varIdBuong, int? varIdGiuong, int? varIdRavien, byte varNoiTru, short? varIdBacsiChuyenvien, DateTime varNgayTao, string varNguoiTao, string varIpMaytao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbPhieuchuyenvien kcbPhieuchuyenvien = new KcbPhieuchuyenvien();
			kcbPhieuchuyenvien.SoChuyentuyen = varSoChuyentuyen;
			kcbPhieuchuyenvien.IdBenhnhan = varIdBenhnhan;
			kcbPhieuchuyenvien.MaLuotkham = varMaLuotkham;
			kcbPhieuchuyenvien.NgayChuyenvien = varNgayChuyenvien;
			kcbPhieuchuyenvien.IdBenhvienChuyenden = varIdBenhvienChuyenden;
			kcbPhieuchuyenvien.DauhieuCls = varDauhieuCls;
			kcbPhieuchuyenvien.KetquaXnCls = varKetquaXnCls;
			kcbPhieuchuyenvien.Mabenh = varMabenh;
			kcbPhieuchuyenvien.ChanDoan = varChanDoan;
			kcbPhieuchuyenvien.ThuocSudung = varThuocSudung;
			kcbPhieuchuyenvien.TrangthaiBenhnhan = varTrangthaiBenhnhan;
			kcbPhieuchuyenvien.LydoChuyen = varLydoChuyen;
			kcbPhieuchuyenvien.HuongDieutri = varHuongDieutri;
			kcbPhieuchuyenvien.PhuongtienChuyen = varPhuongtienChuyen;
			kcbPhieuchuyenvien.TenNguoichuyen = varTenNguoichuyen;
			kcbPhieuchuyenvien.IdKhoanoitru = varIdKhoanoitru;
			kcbPhieuchuyenvien.IdBuong = varIdBuong;
			kcbPhieuchuyenvien.IdGiuong = varIdGiuong;
			kcbPhieuchuyenvien.IdRavien = varIdRavien;
			kcbPhieuchuyenvien.NoiTru = varNoiTru;
			kcbPhieuchuyenvien.IdBacsiChuyenvien = varIdBacsiChuyenvien;
			kcbPhieuchuyenvien.NgayTao = varNgayTao;
			kcbPhieuchuyenvien.NguoiTao = varNguoiTao;
			kcbPhieuchuyenvien.IpMaytao = varIpMaytao;
			kcbPhieuchuyenvien.NguoiSua = varNguoiSua;
			kcbPhieuchuyenvien.NgaySua = varNgaySua;
			if (HttpContext.Current != null)
			{
				kcbPhieuchuyenvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuchuyenvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00064BB0 File Offset: 0x00062DB0
		public static void Update(long varIdPhieu, long varSoChuyentuyen, long varIdBenhnhan, string varMaLuotkham, DateTime varNgayChuyenvien, short varIdBenhvienChuyenden, string varDauhieuCls, string varKetquaXnCls, string varMabenh, string varChanDoan, string varThuocSudung, string varTrangthaiBenhnhan, string varLydoChuyen, string varHuongDieutri, string varPhuongtienChuyen, string varTenNguoichuyen, int? varIdKhoanoitru, int? varIdBuong, int? varIdGiuong, int? varIdRavien, byte varNoiTru, short? varIdBacsiChuyenvien, DateTime varNgayTao, string varNguoiTao, string varIpMaytao, string varNguoiSua, DateTime? varNgaySua)
		{
			KcbPhieuchuyenvien kcbPhieuchuyenvien = new KcbPhieuchuyenvien();
			kcbPhieuchuyenvien.IdPhieu = varIdPhieu;
			kcbPhieuchuyenvien.SoChuyentuyen = varSoChuyentuyen;
			kcbPhieuchuyenvien.IdBenhnhan = varIdBenhnhan;
			kcbPhieuchuyenvien.MaLuotkham = varMaLuotkham;
			kcbPhieuchuyenvien.NgayChuyenvien = varNgayChuyenvien;
			kcbPhieuchuyenvien.IdBenhvienChuyenden = varIdBenhvienChuyenden;
			kcbPhieuchuyenvien.DauhieuCls = varDauhieuCls;
			kcbPhieuchuyenvien.KetquaXnCls = varKetquaXnCls;
			kcbPhieuchuyenvien.Mabenh = varMabenh;
			kcbPhieuchuyenvien.ChanDoan = varChanDoan;
			kcbPhieuchuyenvien.ThuocSudung = varThuocSudung;
			kcbPhieuchuyenvien.TrangthaiBenhnhan = varTrangthaiBenhnhan;
			kcbPhieuchuyenvien.LydoChuyen = varLydoChuyen;
			kcbPhieuchuyenvien.HuongDieutri = varHuongDieutri;
			kcbPhieuchuyenvien.PhuongtienChuyen = varPhuongtienChuyen;
			kcbPhieuchuyenvien.TenNguoichuyen = varTenNguoichuyen;
			kcbPhieuchuyenvien.IdKhoanoitru = varIdKhoanoitru;
			kcbPhieuchuyenvien.IdBuong = varIdBuong;
			kcbPhieuchuyenvien.IdGiuong = varIdGiuong;
			kcbPhieuchuyenvien.IdRavien = varIdRavien;
			kcbPhieuchuyenvien.NoiTru = varNoiTru;
			kcbPhieuchuyenvien.IdBacsiChuyenvien = varIdBacsiChuyenvien;
			kcbPhieuchuyenvien.NgayTao = varNgayTao;
			kcbPhieuchuyenvien.NguoiTao = varNguoiTao;
			kcbPhieuchuyenvien.IpMaytao = varIpMaytao;
			kcbPhieuchuyenvien.NguoiSua = varNguoiSua;
			kcbPhieuchuyenvien.NgaySua = varNgaySua;
			kcbPhieuchuyenvien.IsNew = false;
			if (HttpContext.Current != null)
			{
				kcbPhieuchuyenvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kcbPhieuchuyenvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06001A15 RID: 6677 RVA: 0x00064CFC File Offset: 0x00062EFC
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[0];
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06001A16 RID: 6678 RVA: 0x00064D20 File Offset: 0x00062F20
		public static TableSchema.TableColumn SoChuyentuyenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[1];
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06001A17 RID: 6679 RVA: 0x00064D44 File Offset: 0x00062F44
		public static TableSchema.TableColumn IdBenhnhanColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[2];
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06001A18 RID: 6680 RVA: 0x00064D68 File Offset: 0x00062F68
		public static TableSchema.TableColumn MaLuotkhamColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[3];
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06001A19 RID: 6681 RVA: 0x00064D8C File Offset: 0x00062F8C
		public static TableSchema.TableColumn NgayChuyenvienColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[4];
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x00064DB0 File Offset: 0x00062FB0
		public static TableSchema.TableColumn IdBenhvienChuyendenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[5];
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06001A1B RID: 6683 RVA: 0x00064DD4 File Offset: 0x00062FD4
		public static TableSchema.TableColumn DauhieuClsColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[6];
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x00064DF8 File Offset: 0x00062FF8
		public static TableSchema.TableColumn KetquaXnClsColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[7];
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06001A1D RID: 6685 RVA: 0x00064E1C File Offset: 0x0006301C
		public static TableSchema.TableColumn MabenhColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[8];
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x00064E40 File Offset: 0x00063040
		public static TableSchema.TableColumn ChanDoanColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[9];
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x00064E64 File Offset: 0x00063064
		public static TableSchema.TableColumn ThuocSudungColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[10];
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06001A20 RID: 6688 RVA: 0x00064E88 File Offset: 0x00063088
		public static TableSchema.TableColumn TrangthaiBenhnhanColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[11];
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06001A21 RID: 6689 RVA: 0x00064EAC File Offset: 0x000630AC
		public static TableSchema.TableColumn LydoChuyenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[12];
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06001A22 RID: 6690 RVA: 0x00064ED0 File Offset: 0x000630D0
		public static TableSchema.TableColumn HuongDieutriColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[13];
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x00064EF4 File Offset: 0x000630F4
		public static TableSchema.TableColumn PhuongtienChuyenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[14];
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06001A24 RID: 6692 RVA: 0x00064F18 File Offset: 0x00063118
		public static TableSchema.TableColumn TenNguoichuyenColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[15];
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x00064F3C File Offset: 0x0006313C
		public static TableSchema.TableColumn IdKhoanoitruColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[16];
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06001A26 RID: 6694 RVA: 0x00064F60 File Offset: 0x00063160
		public static TableSchema.TableColumn IdBuongColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[17];
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x00064F84 File Offset: 0x00063184
		public static TableSchema.TableColumn IdGiuongColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[18];
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06001A28 RID: 6696 RVA: 0x00064FA8 File Offset: 0x000631A8
		public static TableSchema.TableColumn IdRavienColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[19];
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x00064FCC File Offset: 0x000631CC
		public static TableSchema.TableColumn NoiTruColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[20];
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06001A2A RID: 6698 RVA: 0x00064FF0 File Offset: 0x000631F0
		public static TableSchema.TableColumn IdBacsiChuyenvienColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[21];
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06001A2B RID: 6699 RVA: 0x00065014 File Offset: 0x00063214
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[22];
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x00065038 File Offset: 0x00063238
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[23];
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06001A2D RID: 6701 RVA: 0x0006505C File Offset: 0x0006325C
		public static TableSchema.TableColumn IpMaytaoColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[24];
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06001A2E RID: 6702 RVA: 0x00065080 File Offset: 0x00063280
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[25];
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06001A2F RID: 6703 RVA: 0x000650A4 File Offset: 0x000632A4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KcbPhieuchuyenvien.Schema.Columns[26];
			}
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x000650C8 File Offset: 0x000632C8
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x000650E0 File Offset: 0x000632E0
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x000650F8 File Offset: 0x000632F8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x00065100 File Offset: 0x00063300
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x00065109 File Offset: 0x00063309
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x00065112 File Offset: 0x00063312
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x0006511C File Offset: 0x0006331C
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x00065134 File Offset: 0x00063334
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x0006514C File Offset: 0x0006334C
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x00065164 File Offset: 0x00063364
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x0006517C File Offset: 0x0006337C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x00065194 File Offset: 0x00063394
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x000651AB File Offset: 0x000633AB
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x000651B3 File Offset: 0x000633B3
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x000651BB File Offset: 0x000633BB
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x000651C4 File Offset: 0x000633C4
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x000651DC File Offset: 0x000633DC
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x000651F4 File Offset: 0x000633F4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x0006520C File Offset: 0x0006340C
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x00065223 File Offset: 0x00063423
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x00065230 File Offset: 0x00063430
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x00065248 File Offset: 0x00063448
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x00065260 File Offset: 0x00063460
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x00065278 File Offset: 0x00063478
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00065290 File Offset: 0x00063490
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x000652A8 File Offset: 0x000634A8
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x000652B4 File Offset: 0x000634B4
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x000652CB File Offset: 0x000634CB
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x000652D4 File Offset: 0x000634D4
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x000652E0 File Offset: 0x000634E0
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x000652F7 File Offset: 0x000634F7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x000652FF File Offset: 0x000634FF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x00065307 File Offset: 0x00063507
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x00065310 File Offset: 0x00063510
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00065327 File Offset: 0x00063527
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00065330 File Offset: 0x00063530
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x00065347 File Offset: 0x00063547
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x00065350 File Offset: 0x00063550
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x00065368 File Offset: 0x00063568
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x00065380 File Offset: 0x00063580
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020000C4 RID: 196
		public struct Columns
		{
			// Token: 0x040005A3 RID: 1443
			public static string IdPhieu = "id_phieu";

			// Token: 0x040005A4 RID: 1444
			public static string SoChuyentuyen = "so_chuyentuyen";

			// Token: 0x040005A5 RID: 1445
			public static string IdBenhnhan = "id_benhnhan";

			// Token: 0x040005A6 RID: 1446
			public static string MaLuotkham = "ma_luotkham";

			// Token: 0x040005A7 RID: 1447
			public static string NgayChuyenvien = "ngay_chuyenvien";

			// Token: 0x040005A8 RID: 1448
			public static string IdBenhvienChuyenden = "id_benhvien_chuyenden";

			// Token: 0x040005A9 RID: 1449
			public static string DauhieuCls = "dauhieu_cls";

			// Token: 0x040005AA RID: 1450
			public static string KetquaXnCls = "ketqua_xn_cls";

			// Token: 0x040005AB RID: 1451
			public static string Mabenh = "mabenh";

			// Token: 0x040005AC RID: 1452
			public static string ChanDoan = "chan_doan";

			// Token: 0x040005AD RID: 1453
			public static string ThuocSudung = "thuoc_sudung";

			// Token: 0x040005AE RID: 1454
			public static string TrangthaiBenhnhan = "trangthai_benhnhan";

			// Token: 0x040005AF RID: 1455
			public static string LydoChuyen = "lydo_chuyen";

			// Token: 0x040005B0 RID: 1456
			public static string HuongDieutri = "huong_dieutri";

			// Token: 0x040005B1 RID: 1457
			public static string PhuongtienChuyen = "phuongtien_chuyen";

			// Token: 0x040005B2 RID: 1458
			public static string TenNguoichuyen = "ten_nguoichuyen";

			// Token: 0x040005B3 RID: 1459
			public static string IdKhoanoitru = "id_khoanoitru";

			// Token: 0x040005B4 RID: 1460
			public static string IdBuong = "id_buong";

			// Token: 0x040005B5 RID: 1461
			public static string IdGiuong = "id_giuong";

			// Token: 0x040005B6 RID: 1462
			public static string IdRavien = "id_ravien";

			// Token: 0x040005B7 RID: 1463
			public static string NoiTru = "noi_tru";

			// Token: 0x040005B8 RID: 1464
			public static string IdBacsiChuyenvien = "id_bacsi_chuyenvien";

			// Token: 0x040005B9 RID: 1465
			public static string NgayTao = "ngay_tao";

			// Token: 0x040005BA RID: 1466
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040005BB RID: 1467
			public static string IpMaytao = "ip_maytao";

			// Token: 0x040005BC RID: 1468
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040005BD RID: 1469
			public static string NgaySua = "ngay_sua";
		}
	}
}
