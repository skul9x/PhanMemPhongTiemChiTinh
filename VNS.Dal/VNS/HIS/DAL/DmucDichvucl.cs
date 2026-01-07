using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class DmucDichvucl : ActiveRecord<DmucDichvucl>, IActiveRecord, IRecordBase
	{
		// Token: 0x060002FC RID: 764 RVA: 0x0000A5B4 File Offset: 0x000087B4
		public DmucDichvucl()
		{
			DmucDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000A5D3 File Offset: 0x000087D3
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000A5E0 File Offset: 0x000087E0
		public DmucDichvucl(bool useDatabaseDefaults)
		{
			DmucDichvucl.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000A612 File Offset: 0x00008812
		public DmucDichvucl(object keyID)
		{
			DmucDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000A632 File Offset: 0x00008832
		public DmucDichvucl(string columnName, object columnValue)
		{
			DmucDichvucl.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000A653 File Offset: 0x00008853
		protected static void SetSQLProps()
		{
			DmucDichvucl.GetTableSchema();
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000A65C File Offset: 0x0000885C
		public static Query CreateQuery()
		{
			return new Query(DmucDichvucl.Schema);
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000A678 File Offset: 0x00008878
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<DmucDichvucl>.BaseSchema == null)
				{
					DmucDichvucl.SetSQLProps();
				}
				return RecordBase<DmucDichvucl>.BaseSchema;
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000A6A4 File Offset: 0x000088A4
		private static void GetTableSchema()
		{
			if (!RecordBase<DmucDichvucl>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("dmuc_dichvucls", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_dichvu";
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
				tableColumn2.ColumnName = "id_loaidichvu";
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
				tableColumn3.ColumnName = "ma_dichvu";
				tableColumn3.DataType = DbType.String;
				tableColumn3.MaxLength = 20;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "ten_dichvu";
				tableColumn4.DataType = DbType.String;
				tableColumn4.MaxLength = 100;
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
				tableColumn5.DataType = DbType.Decimal;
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
				tableColumn7.ColumnName = "dichvu_ktc";
				tableColumn7.DataType = DbType.Int16;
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
				tableColumn8.IsNullable = false;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "hienthi_chitiet";
				tableColumn9.DataType = DbType.Byte;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "((1))";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "id_khoa_thuchien";
				tableColumn10.DataType = DbType.Int16;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "id_phong_thuchien";
				tableColumn11.DataType = DbType.Int16;
				tableColumn11.MaxLength = 0;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "chi_dan";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 255;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "nhom_baocao";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 20;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nhom_in_cls";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 20;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "mota_them";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 255;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "nguoi_tao";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 50;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ngay_tao";
				tableColumn17.DataType = DbType.DateTime;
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
				tableColumn18.ColumnName = "nguoi_sua";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 50;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "ngay_sua";
				tableColumn19.DataType = DbType.DateTime;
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
				tableColumn20.ColumnName = "id_vungkhaosat";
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
				tableColumn21.ColumnName = "thetich_toithieu";
				tableColumn21.DataType = DbType.Int32;
				tableColumn21.MaxLength = 0;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "tinhthetich_theochitieu";
				tableColumn22.DataType = DbType.Byte;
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
				tableColumn23.ColumnName = "ma_donvichitieu";
				tableColumn23.DataType = DbType.String;
				tableColumn23.MaxLength = 20;
				tableColumn23.AutoIncrement = false;
				tableColumn23.IsNullable = true;
				tableColumn23.IsPrimaryKey = false;
				tableColumn23.IsForeignKey = false;
				tableColumn23.IsReadOnly = false;
				tableColumn23.DefaultSetting = "";
				tableColumn23.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn23);
				TableSchema.TableColumn tableColumn24 = new TableSchema.TableColumn(table);
				tableColumn24.ColumnName = "co_sosanh";
				tableColumn24.DataType = DbType.Byte;
				tableColumn24.MaxLength = 0;
				tableColumn24.AutoIncrement = false;
				tableColumn24.IsNullable = true;
				tableColumn24.IsPrimaryKey = false;
				tableColumn24.IsForeignKey = false;
				tableColumn24.IsReadOnly = false;
				tableColumn24.DefaultSetting = "";
				tableColumn24.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn24);
				TableSchema.TableColumn tableColumn25 = new TableSchema.TableColumn(table);
				tableColumn25.ColumnName = "ma_quychuan_sosanh";
				tableColumn25.DataType = DbType.String;
				tableColumn25.MaxLength = 20;
				tableColumn25.AutoIncrement = false;
				tableColumn25.IsNullable = true;
				tableColumn25.IsPrimaryKey = false;
				tableColumn25.IsForeignKey = false;
				tableColumn25.IsReadOnly = false;
				tableColumn25.DefaultSetting = "";
				tableColumn25.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn25);
				TableSchema.TableColumn tableColumn26 = new TableSchema.TableColumn(table);
				tableColumn26.ColumnName = "songay_traketqua";
				tableColumn26.DataType = DbType.Byte;
				tableColumn26.MaxLength = 0;
				tableColumn26.AutoIncrement = false;
				tableColumn26.IsNullable = true;
				tableColumn26.IsPrimaryKey = false;
				tableColumn26.IsForeignKey = false;
				tableColumn26.IsReadOnly = false;
				tableColumn26.DefaultSetting = "";
				tableColumn26.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn26);
				TableSchema.TableColumn tableColumn27 = new TableSchema.TableColumn(table);
				tableColumn27.ColumnName = "ma_bhyt";
				tableColumn27.DataType = DbType.String;
				tableColumn27.MaxLength = 20;
				tableColumn27.AutoIncrement = false;
				tableColumn27.IsNullable = true;
				tableColumn27.IsPrimaryKey = false;
				tableColumn27.IsForeignKey = false;
				tableColumn27.IsReadOnly = false;
				tableColumn27.DefaultSetting = "";
				tableColumn27.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn27);
				TableSchema.TableColumn tableColumn28 = new TableSchema.TableColumn(table);
				tableColumn28.ColumnName = "ten_bhyt";
				tableColumn28.DataType = DbType.String;
				tableColumn28.MaxLength = 100;
				tableColumn28.AutoIncrement = false;
				tableColumn28.IsNullable = true;
				tableColumn28.IsPrimaryKey = false;
				tableColumn28.IsForeignKey = false;
				tableColumn28.IsReadOnly = false;
				tableColumn28.DefaultSetting = "";
				tableColumn28.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn28);
				TableSchema.TableColumn tableColumn29 = new TableSchema.TableColumn(table);
				tableColumn29.ColumnName = "nhom_inphoiBHYT";
				tableColumn29.DataType = DbType.String;
				tableColumn29.MaxLength = 20;
				tableColumn29.AutoIncrement = false;
				tableColumn29.IsNullable = true;
				tableColumn29.IsPrimaryKey = false;
				tableColumn29.IsForeignKey = false;
				tableColumn29.IsReadOnly = false;
				tableColumn29.DefaultSetting = "";
				tableColumn29.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn29);
				TableSchema.TableColumn tableColumn30 = new TableSchema.TableColumn(table);
				tableColumn30.ColumnName = "la_dvu_kiemnghiem";
				tableColumn30.DataType = DbType.Byte;
				tableColumn30.MaxLength = 0;
				tableColumn30.AutoIncrement = false;
				tableColumn30.IsNullable = true;
				tableColumn30.IsPrimaryKey = false;
				tableColumn30.IsForeignKey = false;
				tableColumn30.IsReadOnly = false;
				tableColumn30.DefaultSetting = "";
				tableColumn30.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn30);
				RecordBase<DmucDichvucl>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("dmuc_dichvucls", table);
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000B5A0 File Offset: 0x000097A0
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000B5BD File Offset: 0x000097BD
		[Bindable(true)]
		[XmlAttribute("IdDichvu")]
		public short IdDichvu
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvucl.Columns.IdDichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdDichvu, value);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000B5D4 File Offset: 0x000097D4
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000B5F1 File Offset: 0x000097F1
		[XmlAttribute("IdLoaidichvu")]
		[Bindable(true)]
		public string IdLoaidichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.IdLoaidichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdLoaidichvu, value);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000B604 File Offset: 0x00009804
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000B621 File Offset: 0x00009821
		[XmlAttribute("MaDichvu")]
		[Bindable(true)]
		public string MaDichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MaDichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MaDichvu, value);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000B634 File Offset: 0x00009834
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000B651 File Offset: 0x00009851
		[XmlAttribute("TenDichvu")]
		[Bindable(true)]
		public string TenDichvu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.TenDichvu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.TenDichvu, value);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000B664 File Offset: 0x00009864
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000B681 File Offset: 0x00009881
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(DmucDichvucl.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.DonGia, value);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000B698 File Offset: 0x00009898
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000B6B5 File Offset: 0x000098B5
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte TrangThai
		{
			get
			{
				return base.GetColumnValue<byte>(DmucDichvucl.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.TrangThai, value);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000B6CC File Offset: 0x000098CC
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0000B6E9 File Offset: 0x000098E9
		[XmlAttribute("DichvuKtc")]
		[Bindable(true)]
		public short? DichvuKtc
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvucl.Columns.DichvuKtc);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.DichvuKtc, value);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000B700 File Offset: 0x00009900
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0000B71D File Offset: 0x0000991D
		[Bindable(true)]
		[XmlAttribute("SttHthi")]
		public short SttHthi
		{
			get
			{
				return base.GetColumnValue<short>(DmucDichvucl.Columns.SttHthi);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.SttHthi, value);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000B734 File Offset: 0x00009934
		// (set) Token: 0x06000316 RID: 790 RVA: 0x0000B751 File Offset: 0x00009951
		[Bindable(true)]
		[XmlAttribute("HienthiChitiet")]
		public byte? HienthiChitiet
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.HienthiChitiet);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.HienthiChitiet, value);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000B768 File Offset: 0x00009968
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000B785 File Offset: 0x00009985
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvucl.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0000B79C File Offset: 0x0000999C
		// (set) Token: 0x0600031A RID: 794 RVA: 0x0000B7B9 File Offset: 0x000099B9
		[XmlAttribute("IdPhongThuchien")]
		[Bindable(true)]
		public short? IdPhongThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(DmucDichvucl.Columns.IdPhongThuchien);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdPhongThuchien, value);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0000B7D0 File Offset: 0x000099D0
		// (set) Token: 0x0600031C RID: 796 RVA: 0x0000B7ED File Offset: 0x000099ED
		[Bindable(true)]
		[XmlAttribute("ChiDan")]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.ChiDan, value);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000B800 File Offset: 0x00009A00
		// (set) Token: 0x0600031E RID: 798 RVA: 0x0000B81D File Offset: 0x00009A1D
		[Bindable(true)]
		[XmlAttribute("NhomBaocao")]
		public string NhomBaocao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NhomBaocao);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NhomBaocao, value);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0000B830 File Offset: 0x00009A30
		// (set) Token: 0x06000320 RID: 800 RVA: 0x0000B84D File Offset: 0x00009A4D
		[XmlAttribute("NhomInCls")]
		[Bindable(true)]
		public string NhomInCls
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NhomInCls);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NhomInCls, value);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000B860 File Offset: 0x00009A60
		// (set) Token: 0x06000322 RID: 802 RVA: 0x0000B87D File Offset: 0x00009A7D
		[Bindable(true)]
		[XmlAttribute("MotaThem")]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MotaThem, value);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000B890 File Offset: 0x00009A90
		// (set) Token: 0x06000324 RID: 804 RVA: 0x0000B8AD File Offset: 0x00009AAD
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NguoiTao, value);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000B8C0 File Offset: 0x00009AC0
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000B8DD File Offset: 0x00009ADD
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvucl.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NgayTao, value);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000B8F4 File Offset: 0x00009AF4
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000B911 File Offset: 0x00009B11
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NguoiSua, value);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000B924 File Offset: 0x00009B24
		// (set) Token: 0x0600032A RID: 810 RVA: 0x0000B941 File Offset: 0x00009B41
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(DmucDichvucl.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NgaySua, value);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000B958 File Offset: 0x00009B58
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0000B975 File Offset: 0x00009B75
		[XmlAttribute("IdVungkhaosat")]
		[Bindable(true)]
		public int? IdVungkhaosat
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvucl.Columns.IdVungkhaosat);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.IdVungkhaosat, value);
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000B98C File Offset: 0x00009B8C
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000B9A9 File Offset: 0x00009BA9
		[XmlAttribute("ThetichToithieu")]
		[Bindable(true)]
		public int? ThetichToithieu
		{
			get
			{
				return base.GetColumnValue<int?>(DmucDichvucl.Columns.ThetichToithieu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.ThetichToithieu, value);
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0000B9DD File Offset: 0x00009BDD
		[XmlAttribute("TinhthetichTheochitieu")]
		[Bindable(true)]
		public byte? TinhthetichTheochitieu
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.TinhthetichTheochitieu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.TinhthetichTheochitieu, value);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000B9F4 File Offset: 0x00009BF4
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0000BA11 File Offset: 0x00009C11
		[Bindable(true)]
		[XmlAttribute("MaDonvichitieu")]
		public string MaDonvichitieu
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MaDonvichitieu);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MaDonvichitieu, value);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0000BA24 File Offset: 0x00009C24
		// (set) Token: 0x06000334 RID: 820 RVA: 0x0000BA41 File Offset: 0x00009C41
		[Bindable(true)]
		[XmlAttribute("CoSosanh")]
		public byte? CoSosanh
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.CoSosanh);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.CoSosanh, value);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0000BA58 File Offset: 0x00009C58
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0000BA75 File Offset: 0x00009C75
		[Bindable(true)]
		[XmlAttribute("MaQuychuanSosanh")]
		public string MaQuychuanSosanh
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MaQuychuanSosanh);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MaQuychuanSosanh, value);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000BA88 File Offset: 0x00009C88
		// (set) Token: 0x06000338 RID: 824 RVA: 0x0000BAA5 File Offset: 0x00009CA5
		[Bindable(true)]
		[XmlAttribute("SongayTraketqua")]
		public byte? SongayTraketqua
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.SongayTraketqua);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.SongayTraketqua, value);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000BABC File Offset: 0x00009CBC
		// (set) Token: 0x0600033A RID: 826 RVA: 0x0000BAD9 File Offset: 0x00009CD9
		[Bindable(true)]
		[XmlAttribute("MaBhyt")]
		public string MaBhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.MaBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.MaBhyt, value);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000BAEC File Offset: 0x00009CEC
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0000BB09 File Offset: 0x00009D09
		[XmlAttribute("TenBhyt")]
		[Bindable(true)]
		public string TenBhyt
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.TenBhyt);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.TenBhyt, value);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000BB1C File Offset: 0x00009D1C
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000BB39 File Offset: 0x00009D39
		[Bindable(true)]
		[XmlAttribute("NhomInphoiBHYT")]
		public string NhomInphoiBHYT
		{
			get
			{
				return base.GetColumnValue<string>(DmucDichvucl.Columns.NhomInphoiBHYT);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.NhomInphoiBHYT, value);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000BB4C File Offset: 0x00009D4C
		// (set) Token: 0x06000340 RID: 832 RVA: 0x0000BB69 File Offset: 0x00009D69
		[Bindable(true)]
		[XmlAttribute("LaDvuKiemnghiem")]
		public byte? LaDvuKiemnghiem
		{
			get
			{
				return base.GetColumnValue<byte?>(DmucDichvucl.Columns.LaDvuKiemnghiem);
			}
			set
			{
				base.SetColumnValue(DmucDichvucl.Columns.LaDvuKiemnghiem, value);
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000BB80 File Offset: 0x00009D80
		public static void Insert(string varIdLoaidichvu, string varMaDichvu, string varTenDichvu, decimal varDonGia, byte varTrangThai, short? varDichvuKtc, short varSttHthi, byte? varHienthiChitiet, short? varIdKhoaThuchien, short? varIdPhongThuchien, string varChiDan, string varNhomBaocao, string varNhomInCls, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varIdVungkhaosat, int? varThetichToithieu, byte? varTinhthetichTheochitieu, string varMaDonvichitieu, byte? varCoSosanh, string varMaQuychuanSosanh, byte? varSongayTraketqua, string varMaBhyt, string varTenBhyt, string varNhomInphoiBHYT, byte? varLaDvuKiemnghiem)
		{
			DmucDichvucl dmucDichvucl = new DmucDichvucl();
			dmucDichvucl.IdLoaidichvu = varIdLoaidichvu;
			dmucDichvucl.MaDichvu = varMaDichvu;
			dmucDichvucl.TenDichvu = varTenDichvu;
			dmucDichvucl.DonGia = varDonGia;
			dmucDichvucl.TrangThai = varTrangThai;
			dmucDichvucl.DichvuKtc = varDichvuKtc;
			dmucDichvucl.SttHthi = varSttHthi;
			dmucDichvucl.HienthiChitiet = varHienthiChitiet;
			dmucDichvucl.IdKhoaThuchien = varIdKhoaThuchien;
			dmucDichvucl.IdPhongThuchien = varIdPhongThuchien;
			dmucDichvucl.ChiDan = varChiDan;
			dmucDichvucl.NhomBaocao = varNhomBaocao;
			dmucDichvucl.NhomInCls = varNhomInCls;
			dmucDichvucl.MotaThem = varMotaThem;
			dmucDichvucl.NguoiTao = varNguoiTao;
			dmucDichvucl.NgayTao = varNgayTao;
			dmucDichvucl.NguoiSua = varNguoiSua;
			dmucDichvucl.NgaySua = varNgaySua;
			dmucDichvucl.IdVungkhaosat = varIdVungkhaosat;
			dmucDichvucl.ThetichToithieu = varThetichToithieu;
			dmucDichvucl.TinhthetichTheochitieu = varTinhthetichTheochitieu;
			dmucDichvucl.MaDonvichitieu = varMaDonvichitieu;
			dmucDichvucl.CoSosanh = varCoSosanh;
			dmucDichvucl.MaQuychuanSosanh = varMaQuychuanSosanh;
			dmucDichvucl.SongayTraketqua = varSongayTraketqua;
			dmucDichvucl.MaBhyt = varMaBhyt;
			dmucDichvucl.TenBhyt = varTenBhyt;
			dmucDichvucl.NhomInphoiBHYT = varNhomInphoiBHYT;
			dmucDichvucl.LaDvuKiemnghiem = varLaDvuKiemnghiem;
			if (HttpContext.Current != null)
			{
				dmucDichvucl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvucl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000BCD4 File Offset: 0x00009ED4
		public static void Update(short varIdDichvu, string varIdLoaidichvu, string varMaDichvu, string varTenDichvu, decimal varDonGia, byte varTrangThai, short? varDichvuKtc, short varSttHthi, byte? varHienthiChitiet, short? varIdKhoaThuchien, short? varIdPhongThuchien, string varChiDan, string varNhomBaocao, string varNhomInCls, string varMotaThem, string varNguoiTao, DateTime? varNgayTao, string varNguoiSua, DateTime? varNgaySua, int? varIdVungkhaosat, int? varThetichToithieu, byte? varTinhthetichTheochitieu, string varMaDonvichitieu, byte? varCoSosanh, string varMaQuychuanSosanh, byte? varSongayTraketqua, string varMaBhyt, string varTenBhyt, string varNhomInphoiBHYT, byte? varLaDvuKiemnghiem)
		{
			DmucDichvucl dmucDichvucl = new DmucDichvucl();
			dmucDichvucl.IdDichvu = varIdDichvu;
			dmucDichvucl.IdLoaidichvu = varIdLoaidichvu;
			dmucDichvucl.MaDichvu = varMaDichvu;
			dmucDichvucl.TenDichvu = varTenDichvu;
			dmucDichvucl.DonGia = varDonGia;
			dmucDichvucl.TrangThai = varTrangThai;
			dmucDichvucl.DichvuKtc = varDichvuKtc;
			dmucDichvucl.SttHthi = varSttHthi;
			dmucDichvucl.HienthiChitiet = varHienthiChitiet;
			dmucDichvucl.IdKhoaThuchien = varIdKhoaThuchien;
			dmucDichvucl.IdPhongThuchien = varIdPhongThuchien;
			dmucDichvucl.ChiDan = varChiDan;
			dmucDichvucl.NhomBaocao = varNhomBaocao;
			dmucDichvucl.NhomInCls = varNhomInCls;
			dmucDichvucl.MotaThem = varMotaThem;
			dmucDichvucl.NguoiTao = varNguoiTao;
			dmucDichvucl.NgayTao = varNgayTao;
			dmucDichvucl.NguoiSua = varNguoiSua;
			dmucDichvucl.NgaySua = varNgaySua;
			dmucDichvucl.IdVungkhaosat = varIdVungkhaosat;
			dmucDichvucl.ThetichToithieu = varThetichToithieu;
			dmucDichvucl.TinhthetichTheochitieu = varTinhthetichTheochitieu;
			dmucDichvucl.MaDonvichitieu = varMaDonvichitieu;
			dmucDichvucl.CoSosanh = varCoSosanh;
			dmucDichvucl.MaQuychuanSosanh = varMaQuychuanSosanh;
			dmucDichvucl.SongayTraketqua = varSongayTraketqua;
			dmucDichvucl.MaBhyt = varMaBhyt;
			dmucDichvucl.TenBhyt = varTenBhyt;
			dmucDichvucl.NhomInphoiBHYT = varNhomInphoiBHYT;
			dmucDichvucl.LaDvuKiemnghiem = varLaDvuKiemnghiem;
			dmucDichvucl.IsNew = false;
			if (HttpContext.Current != null)
			{
				dmucDichvucl.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				dmucDichvucl.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000BE3C File Offset: 0x0000A03C
		public static TableSchema.TableColumn IdDichvuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[0];
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0000BE60 File Offset: 0x0000A060
		public static TableSchema.TableColumn IdLoaidichvuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[1];
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000BE84 File Offset: 0x0000A084
		public static TableSchema.TableColumn MaDichvuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[2];
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000BEA8 File Offset: 0x0000A0A8
		public static TableSchema.TableColumn TenDichvuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[3];
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000BECC File Offset: 0x0000A0CC
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[4];
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000BEF0 File Offset: 0x0000A0F0
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[5];
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000BF14 File Offset: 0x0000A114
		public static TableSchema.TableColumn DichvuKtcColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[6];
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000BF38 File Offset: 0x0000A138
		public static TableSchema.TableColumn SttHthiColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[7];
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000BF5C File Offset: 0x0000A15C
		public static TableSchema.TableColumn HienthiChitietColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[8];
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000BF80 File Offset: 0x0000A180
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[9];
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000BFA4 File Offset: 0x0000A1A4
		public static TableSchema.TableColumn IdPhongThuchienColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[10];
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000BFC8 File Offset: 0x0000A1C8
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[11];
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000BFEC File Offset: 0x0000A1EC
		public static TableSchema.TableColumn NhomBaocaoColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[12];
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000C010 File Offset: 0x0000A210
		public static TableSchema.TableColumn NhomInClsColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[13];
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000C034 File Offset: 0x0000A234
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[14];
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0000C058 File Offset: 0x0000A258
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[15];
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000C07C File Offset: 0x0000A27C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[16];
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000C0A0 File Offset: 0x0000A2A0
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[17];
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000C0C4 File Offset: 0x0000A2C4
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[18];
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000C0E8 File Offset: 0x0000A2E8
		public static TableSchema.TableColumn IdVungkhaosatColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[19];
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000C10C File Offset: 0x0000A30C
		public static TableSchema.TableColumn ThetichToithieuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[20];
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000C130 File Offset: 0x0000A330
		public static TableSchema.TableColumn TinhthetichTheochitieuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[21];
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000C154 File Offset: 0x0000A354
		public static TableSchema.TableColumn MaDonvichitieuColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[22];
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000C178 File Offset: 0x0000A378
		public static TableSchema.TableColumn CoSosanhColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[23];
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0000C19C File Offset: 0x0000A39C
		public static TableSchema.TableColumn MaQuychuanSosanhColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[24];
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		public static TableSchema.TableColumn SongayTraketquaColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[25];
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
		public static TableSchema.TableColumn MaBhytColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[26];
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000C208 File Offset: 0x0000A408
		public static TableSchema.TableColumn TenBhytColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[27];
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0000C22C File Offset: 0x0000A42C
		public static TableSchema.TableColumn NhomInphoiBHYTColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[28];
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000C250 File Offset: 0x0000A450
		public static TableSchema.TableColumn LaDvuKiemnghiemColumn
		{
			get
			{
				return DmucDichvucl.Schema.Columns[29];
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000C274 File Offset: 0x0000A474
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000C28C File Offset: 0x0000A48C
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000C2A4 File Offset: 0x0000A4A4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000C2AC File Offset: 0x0000A4AC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000C2B5 File Offset: 0x0000A4B5
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000C2BE File Offset: 0x0000A4BE
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000C2C8 File Offset: 0x0000A4C8
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000C2E0 File Offset: 0x0000A4E0
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000C2F8 File Offset: 0x0000A4F8
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000C310 File Offset: 0x0000A510
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000C328 File Offset: 0x0000A528
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000C340 File Offset: 0x0000A540
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000C357 File Offset: 0x0000A557
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000C35F File Offset: 0x0000A55F
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000C367 File Offset: 0x0000A567
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000C370 File Offset: 0x0000A570
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000C388 File Offset: 0x0000A588
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000C3A0 File Offset: 0x0000A5A0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000C3B8 File Offset: 0x0000A5B8
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000C3CF File Offset: 0x0000A5CF
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000C3DC File Offset: 0x0000A5DC
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000C40C File Offset: 0x0000A60C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000C424 File Offset: 0x0000A624
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000C43C File Offset: 0x0000A63C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000C454 File Offset: 0x0000A654
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000C460 File Offset: 0x0000A660
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000C477 File Offset: 0x0000A677
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000C480 File Offset: 0x0000A680
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000C48C File Offset: 0x0000A68C
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000C4A3 File Offset: 0x0000A6A3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000C4AB File Offset: 0x0000A6AB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000C4B3 File Offset: 0x0000A6B3
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000C4BC File Offset: 0x0000A6BC
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000C4D3 File Offset: 0x0000A6D3
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000C4DC File Offset: 0x0000A6DC
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000C4F3 File Offset: 0x0000A6F3
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000C4FC File Offset: 0x0000A6FC
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000C514 File Offset: 0x0000A714
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000C52C File Offset: 0x0000A72C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000028 RID: 40
		public struct Columns
		{
			// Token: 0x040000EC RID: 236
			public static string IdDichvu = "id_dichvu";

			// Token: 0x040000ED RID: 237
			public static string IdLoaidichvu = "id_loaidichvu";

			// Token: 0x040000EE RID: 238
			public static string MaDichvu = "ma_dichvu";

			// Token: 0x040000EF RID: 239
			public static string TenDichvu = "ten_dichvu";

			// Token: 0x040000F0 RID: 240
			public static string DonGia = "don_gia";

			// Token: 0x040000F1 RID: 241
			public static string TrangThai = "trang_thai";

			// Token: 0x040000F2 RID: 242
			public static string DichvuKtc = "dichvu_ktc";

			// Token: 0x040000F3 RID: 243
			public static string SttHthi = "stt_hthi";

			// Token: 0x040000F4 RID: 244
			public static string HienthiChitiet = "hienthi_chitiet";

			// Token: 0x040000F5 RID: 245
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x040000F6 RID: 246
			public static string IdPhongThuchien = "id_phong_thuchien";

			// Token: 0x040000F7 RID: 247
			public static string ChiDan = "chi_dan";

			// Token: 0x040000F8 RID: 248
			public static string NhomBaocao = "nhom_baocao";

			// Token: 0x040000F9 RID: 249
			public static string NhomInCls = "nhom_in_cls";

			// Token: 0x040000FA RID: 250
			public static string MotaThem = "mota_them";

			// Token: 0x040000FB RID: 251
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x040000FC RID: 252
			public static string NgayTao = "ngay_tao";

			// Token: 0x040000FD RID: 253
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x040000FE RID: 254
			public static string NgaySua = "ngay_sua";

			// Token: 0x040000FF RID: 255
			public static string IdVungkhaosat = "id_vungkhaosat";

			// Token: 0x04000100 RID: 256
			public static string ThetichToithieu = "thetich_toithieu";

			// Token: 0x04000101 RID: 257
			public static string TinhthetichTheochitieu = "tinhthetich_theochitieu";

			// Token: 0x04000102 RID: 258
			public static string MaDonvichitieu = "ma_donvichitieu";

			// Token: 0x04000103 RID: 259
			public static string CoSosanh = "co_sosanh";

			// Token: 0x04000104 RID: 260
			public static string MaQuychuanSosanh = "ma_quychuan_sosanh";

			// Token: 0x04000105 RID: 261
			public static string SongayTraketqua = "songay_traketqua";

			// Token: 0x04000106 RID: 262
			public static string MaBhyt = "ma_bhyt";

			// Token: 0x04000107 RID: 263
			public static string TenBhyt = "ten_bhyt";

			// Token: 0x04000108 RID: 264
			public static string NhomInphoiBHYT = "nhom_inphoiBHYT";

			// Token: 0x04000109 RID: 265
			public static string LaDvuKiemnghiem = "la_dvu_kiemnghiem";
		}
	}
}
