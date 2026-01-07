using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200026C RID: 620
	[Serializable]
	public class TPhieutrathuocKholeVekhochan : ActiveRecord<TPhieutrathuocKholeVekhochan>, IActiveRecord, IRecordBase
	{
		// Token: 0x06004C93 RID: 19603 RVA: 0x001324F8 File Offset: 0x001306F8
		public TPhieutrathuocKholeVekhochan()
		{
			TPhieutrathuocKholeVekhochan.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004C94 RID: 19604 RVA: 0x00132517 File Offset: 0x00130717
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06004C95 RID: 19605 RVA: 0x00132524 File Offset: 0x00130724
		public TPhieutrathuocKholeVekhochan(bool useDatabaseDefaults)
		{
			TPhieutrathuocKholeVekhochan.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06004C96 RID: 19606 RVA: 0x00132556 File Offset: 0x00130756
		public TPhieutrathuocKholeVekhochan(object keyID)
		{
			TPhieutrathuocKholeVekhochan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06004C97 RID: 19607 RVA: 0x00132576 File Offset: 0x00130776
		public TPhieutrathuocKholeVekhochan(string columnName, object columnValue)
		{
			TPhieutrathuocKholeVekhochan.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06004C98 RID: 19608 RVA: 0x00132597 File Offset: 0x00130797
		protected static void SetSQLProps()
		{
			TPhieutrathuocKholeVekhochan.GetTableSchema();
		}

		// Token: 0x06004C99 RID: 19609 RVA: 0x001325A0 File Offset: 0x001307A0
		public static Query CreateQuery()
		{
			return new Query(TPhieutrathuocKholeVekhochan.Schema);
		}

		// Token: 0x170019F2 RID: 6642
		// (get) Token: 0x06004C9A RID: 19610 RVA: 0x001325BC File Offset: 0x001307BC
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieutrathuocKholeVekhochan>.BaseSchema == null)
				{
					TPhieutrathuocKholeVekhochan.SetSQLProps();
				}
				return RecordBase<TPhieutrathuocKholeVekhochan>.BaseSchema;
			}
		}

		// Token: 0x06004C9B RID: 19611 RVA: 0x001325E8 File Offset: 0x001307E8
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieutrathuocKholeVekhochan>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieutrathuoc_khole_vekhochan", TableType.Table, DataService.GetInstance("ORM"));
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
				tableColumn2.ColumnName = "ma_phieu";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = false;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "ngay_tra";
				tableColumn3.DataType = DbType.DateTime;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
				tableColumn3.DefaultSetting = "";
				tableColumn3.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn3);
				TableSchema.TableColumn tableColumn4 = new TableSchema.TableColumn(table);
				tableColumn4.ColumnName = "id_nhanvien";
				tableColumn4.DataType = DbType.Int16;
				tableColumn4.MaxLength = 0;
				tableColumn4.AutoIncrement = false;
				tableColumn4.IsNullable = true;
				tableColumn4.IsPrimaryKey = false;
				tableColumn4.IsForeignKey = false;
				tableColumn4.IsReadOnly = false;
				tableColumn4.DefaultSetting = "";
				tableColumn4.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "id_khotra";
				tableColumn5.DataType = DbType.Int16;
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
				tableColumn6.ColumnName = "id_khoatra";
				tableColumn6.DataType = DbType.Int16;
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
				tableColumn7.ColumnName = "id_khonhan";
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
				tableColumn8.ColumnName = "id_khoa_thuchien";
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
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "nguoi_tao";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 50;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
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
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ma_nhacungcap";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "loai_phieu";
				tableColumn12.DataType = DbType.Byte;
				tableColumn12.MaxLength = 0;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ten_loaiphieu";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 10;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "trang_thai";
				tableColumn14.DataType = DbType.Byte;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "ngay_sua";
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
				tableColumn16.ColumnName = "nguoi_sua";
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
				tableColumn17.ColumnName = "nguoi_xacnhan";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 50;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "ngay_xacnhan";
				tableColumn18.DataType = DbType.DateTime;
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
				tableColumn19.ColumnName = "kieu_thuocvattu";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 10;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "mota_them";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 255;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				RecordBase<TPhieutrathuocKholeVekhochan>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieutrathuoc_khole_vekhochan", table);
			}
		}

		// Token: 0x170019F3 RID: 6643
		// (get) Token: 0x06004C9C RID: 19612 RVA: 0x00132FFC File Offset: 0x001311FC
		// (set) Token: 0x06004C9D RID: 19613 RVA: 0x00133019 File Offset: 0x00131219
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(TPhieutrathuocKholeVekhochan.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdPhieu, value);
			}
		}

		// Token: 0x170019F4 RID: 6644
		// (get) Token: 0x06004C9E RID: 19614 RVA: 0x00133030 File Offset: 0x00131230
		// (set) Token: 0x06004C9F RID: 19615 RVA: 0x0013304D File Offset: 0x0013124D
		[Bindable(true)]
		[XmlAttribute("MaPhieu")]
		public string MaPhieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.MaPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.MaPhieu, value);
			}
		}

		// Token: 0x170019F5 RID: 6645
		// (get) Token: 0x06004CA0 RID: 19616 RVA: 0x00133060 File Offset: 0x00131260
		// (set) Token: 0x06004CA1 RID: 19617 RVA: 0x0013307D File Offset: 0x0013127D
		[XmlAttribute("NgayTra")]
		[Bindable(true)]
		public DateTime? NgayTra
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochan.Columns.NgayTra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NgayTra, value);
			}
		}

		// Token: 0x170019F6 RID: 6646
		// (get) Token: 0x06004CA2 RID: 19618 RVA: 0x00133094 File Offset: 0x00131294
		// (set) Token: 0x06004CA3 RID: 19619 RVA: 0x001330B1 File Offset: 0x001312B1
		[XmlAttribute("IdNhanvien")]
		[Bindable(true)]
		public short? IdNhanvien
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdNhanvien);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdNhanvien, value);
			}
		}

		// Token: 0x170019F7 RID: 6647
		// (get) Token: 0x06004CA4 RID: 19620 RVA: 0x001330C8 File Offset: 0x001312C8
		// (set) Token: 0x06004CA5 RID: 19621 RVA: 0x001330E5 File Offset: 0x001312E5
		[XmlAttribute("IdKhotra")]
		[Bindable(true)]
		public short? IdKhotra
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdKhotra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdKhotra, value);
			}
		}

		// Token: 0x170019F8 RID: 6648
		// (get) Token: 0x06004CA6 RID: 19622 RVA: 0x001330FC File Offset: 0x001312FC
		// (set) Token: 0x06004CA7 RID: 19623 RVA: 0x00133119 File Offset: 0x00131319
		[XmlAttribute("IdKhoatra")]
		[Bindable(true)]
		public short? IdKhoatra
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdKhoatra);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdKhoatra, value);
			}
		}

		// Token: 0x170019F9 RID: 6649
		// (get) Token: 0x06004CA8 RID: 19624 RVA: 0x00133130 File Offset: 0x00131330
		// (set) Token: 0x06004CA9 RID: 19625 RVA: 0x0013314D File Offset: 0x0013134D
		[XmlAttribute("IdKhonhan")]
		[Bindable(true)]
		public short? IdKhonhan
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdKhonhan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdKhonhan, value);
			}
		}

		// Token: 0x170019FA RID: 6650
		// (get) Token: 0x06004CAA RID: 19626 RVA: 0x00133164 File Offset: 0x00131364
		// (set) Token: 0x06004CAB RID: 19627 RVA: 0x00133181 File Offset: 0x00131381
		[Bindable(true)]
		[XmlAttribute("IdKhoaThuchien")]
		public short? IdKhoaThuchien
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieutrathuocKholeVekhochan.Columns.IdKhoaThuchien);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.IdKhoaThuchien, value);
			}
		}

		// Token: 0x170019FB RID: 6651
		// (get) Token: 0x06004CAC RID: 19628 RVA: 0x00133198 File Offset: 0x00131398
		// (set) Token: 0x06004CAD RID: 19629 RVA: 0x001331B5 File Offset: 0x001313B5
		[Bindable(true)]
		[XmlAttribute("NguoiTao")]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170019FC RID: 6652
		// (get) Token: 0x06004CAE RID: 19630 RVA: 0x001331C8 File Offset: 0x001313C8
		// (set) Token: 0x06004CAF RID: 19631 RVA: 0x001331E5 File Offset: 0x001313E5
		[XmlAttribute("NgayTao")]
		[Bindable(true)]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochan.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NgayTao, value);
			}
		}

		// Token: 0x170019FD RID: 6653
		// (get) Token: 0x06004CB0 RID: 19632 RVA: 0x001331FC File Offset: 0x001313FC
		// (set) Token: 0x06004CB1 RID: 19633 RVA: 0x00133219 File Offset: 0x00131419
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x170019FE RID: 6654
		// (get) Token: 0x06004CB2 RID: 19634 RVA: 0x0013322C File Offset: 0x0013142C
		// (set) Token: 0x06004CB3 RID: 19635 RVA: 0x00133249 File Offset: 0x00131449
		[XmlAttribute("LoaiPhieu")]
		[Bindable(true)]
		public byte? LoaiPhieu
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieutrathuocKholeVekhochan.Columns.LoaiPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.LoaiPhieu, value);
			}
		}

		// Token: 0x170019FF RID: 6655
		// (get) Token: 0x06004CB4 RID: 19636 RVA: 0x00133260 File Offset: 0x00131460
		// (set) Token: 0x06004CB5 RID: 19637 RVA: 0x0013327D File Offset: 0x0013147D
		[Bindable(true)]
		[XmlAttribute("TenLoaiphieu")]
		public string TenLoaiphieu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.TenLoaiphieu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.TenLoaiphieu, value);
			}
		}

		// Token: 0x17001A00 RID: 6656
		// (get) Token: 0x06004CB6 RID: 19638 RVA: 0x00133290 File Offset: 0x00131490
		// (set) Token: 0x06004CB7 RID: 19639 RVA: 0x001332AD File Offset: 0x001314AD
		[Bindable(true)]
		[XmlAttribute("TrangThai")]
		public byte? TrangThai
		{
			get
			{
				return base.GetColumnValue<byte?>(TPhieutrathuocKholeVekhochan.Columns.TrangThai);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.TrangThai, value);
			}
		}

		// Token: 0x17001A01 RID: 6657
		// (get) Token: 0x06004CB8 RID: 19640 RVA: 0x001332C4 File Offset: 0x001314C4
		// (set) Token: 0x06004CB9 RID: 19641 RVA: 0x001332E1 File Offset: 0x001314E1
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochan.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NgaySua, value);
			}
		}

		// Token: 0x17001A02 RID: 6658
		// (get) Token: 0x06004CBA RID: 19642 RVA: 0x001332F8 File Offset: 0x001314F8
		// (set) Token: 0x06004CBB RID: 19643 RVA: 0x00133315 File Offset: 0x00131515
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NguoiSua, value);
			}
		}

		// Token: 0x17001A03 RID: 6659
		// (get) Token: 0x06004CBC RID: 19644 RVA: 0x00133328 File Offset: 0x00131528
		// (set) Token: 0x06004CBD RID: 19645 RVA: 0x00133345 File Offset: 0x00131545
		[XmlAttribute("NguoiXacnhan")]
		[Bindable(true)]
		public string NguoiXacnhan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.NguoiXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NguoiXacnhan, value);
			}
		}

		// Token: 0x17001A04 RID: 6660
		// (get) Token: 0x06004CBE RID: 19646 RVA: 0x00133358 File Offset: 0x00131558
		// (set) Token: 0x06004CBF RID: 19647 RVA: 0x00133375 File Offset: 0x00131575
		[Bindable(true)]
		[XmlAttribute("NgayXacnhan")]
		public DateTime? NgayXacnhan
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieutrathuocKholeVekhochan.Columns.NgayXacnhan);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.NgayXacnhan, value);
			}
		}

		// Token: 0x17001A05 RID: 6661
		// (get) Token: 0x06004CC0 RID: 19648 RVA: 0x0013338C File Offset: 0x0013158C
		// (set) Token: 0x06004CC1 RID: 19649 RVA: 0x001333A9 File Offset: 0x001315A9
		[XmlAttribute("KieuThuocvattu")]
		[Bindable(true)]
		public string KieuThuocvattu
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.KieuThuocvattu);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.KieuThuocvattu, value);
			}
		}

		// Token: 0x17001A06 RID: 6662
		// (get) Token: 0x06004CC2 RID: 19650 RVA: 0x001333BC File Offset: 0x001315BC
		// (set) Token: 0x06004CC3 RID: 19651 RVA: 0x001333D9 File Offset: 0x001315D9
		[XmlAttribute("MotaThem")]
		[Bindable(true)]
		public string MotaThem
		{
			get
			{
				return base.GetColumnValue<string>(TPhieutrathuocKholeVekhochan.Columns.MotaThem);
			}
			set
			{
				base.SetColumnValue(TPhieutrathuocKholeVekhochan.Columns.MotaThem, value);
			}
		}

		// Token: 0x06004CC4 RID: 19652 RVA: 0x001333EC File Offset: 0x001315EC
		public static void Insert(string varMaPhieu, DateTime? varNgayTra, short? varIdNhanvien, short? varIdKhotra, short? varIdKhoatra, short? varIdKhonhan, short? varIdKhoaThuchien, string varNguoiTao, DateTime? varNgayTao, string varMaNhacungcap, byte? varLoaiPhieu, string varTenLoaiphieu, byte? varTrangThai, DateTime? varNgaySua, string varNguoiSua, string varNguoiXacnhan, DateTime? varNgayXacnhan, string varKieuThuocvattu, string varMotaThem)
		{
			TPhieutrathuocKholeVekhochan tphieutrathuocKholeVekhochan = new TPhieutrathuocKholeVekhochan();
			tphieutrathuocKholeVekhochan.MaPhieu = varMaPhieu;
			tphieutrathuocKholeVekhochan.NgayTra = varNgayTra;
			tphieutrathuocKholeVekhochan.IdNhanvien = varIdNhanvien;
			tphieutrathuocKholeVekhochan.IdKhotra = varIdKhotra;
			tphieutrathuocKholeVekhochan.IdKhoatra = varIdKhoatra;
			tphieutrathuocKholeVekhochan.IdKhonhan = varIdKhonhan;
			tphieutrathuocKholeVekhochan.IdKhoaThuchien = varIdKhoaThuchien;
			tphieutrathuocKholeVekhochan.NguoiTao = varNguoiTao;
			tphieutrathuocKholeVekhochan.NgayTao = varNgayTao;
			tphieutrathuocKholeVekhochan.MaNhacungcap = varMaNhacungcap;
			tphieutrathuocKholeVekhochan.LoaiPhieu = varLoaiPhieu;
			tphieutrathuocKholeVekhochan.TenLoaiphieu = varTenLoaiphieu;
			tphieutrathuocKholeVekhochan.TrangThai = varTrangThai;
			tphieutrathuocKholeVekhochan.NgaySua = varNgaySua;
			tphieutrathuocKholeVekhochan.NguoiSua = varNguoiSua;
			tphieutrathuocKholeVekhochan.NguoiXacnhan = varNguoiXacnhan;
			tphieutrathuocKholeVekhochan.NgayXacnhan = varNgayXacnhan;
			tphieutrathuocKholeVekhochan.KieuThuocvattu = varKieuThuocvattu;
			tphieutrathuocKholeVekhochan.MotaThem = varMotaThem;
			if (HttpContext.Current != null)
			{
				tphieutrathuocKholeVekhochan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieutrathuocKholeVekhochan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06004CC5 RID: 19653 RVA: 0x001334E8 File Offset: 0x001316E8
		public static void Update(long varIdPhieu, string varMaPhieu, DateTime? varNgayTra, short? varIdNhanvien, short? varIdKhotra, short? varIdKhoatra, short? varIdKhonhan, short? varIdKhoaThuchien, string varNguoiTao, DateTime? varNgayTao, string varMaNhacungcap, byte? varLoaiPhieu, string varTenLoaiphieu, byte? varTrangThai, DateTime? varNgaySua, string varNguoiSua, string varNguoiXacnhan, DateTime? varNgayXacnhan, string varKieuThuocvattu, string varMotaThem)
		{
			TPhieutrathuocKholeVekhochan tphieutrathuocKholeVekhochan = new TPhieutrathuocKholeVekhochan();
			tphieutrathuocKholeVekhochan.IdPhieu = varIdPhieu;
			tphieutrathuocKholeVekhochan.MaPhieu = varMaPhieu;
			tphieutrathuocKholeVekhochan.NgayTra = varNgayTra;
			tphieutrathuocKholeVekhochan.IdNhanvien = varIdNhanvien;
			tphieutrathuocKholeVekhochan.IdKhotra = varIdKhotra;
			tphieutrathuocKholeVekhochan.IdKhoatra = varIdKhoatra;
			tphieutrathuocKholeVekhochan.IdKhonhan = varIdKhonhan;
			tphieutrathuocKholeVekhochan.IdKhoaThuchien = varIdKhoaThuchien;
			tphieutrathuocKholeVekhochan.NguoiTao = varNguoiTao;
			tphieutrathuocKholeVekhochan.NgayTao = varNgayTao;
			tphieutrathuocKholeVekhochan.MaNhacungcap = varMaNhacungcap;
			tphieutrathuocKholeVekhochan.LoaiPhieu = varLoaiPhieu;
			tphieutrathuocKholeVekhochan.TenLoaiphieu = varTenLoaiphieu;
			tphieutrathuocKholeVekhochan.TrangThai = varTrangThai;
			tphieutrathuocKholeVekhochan.NgaySua = varNgaySua;
			tphieutrathuocKholeVekhochan.NguoiSua = varNguoiSua;
			tphieutrathuocKholeVekhochan.NguoiXacnhan = varNguoiXacnhan;
			tphieutrathuocKholeVekhochan.NgayXacnhan = varNgayXacnhan;
			tphieutrathuocKholeVekhochan.KieuThuocvattu = varKieuThuocvattu;
			tphieutrathuocKholeVekhochan.MotaThem = varMotaThem;
			tphieutrathuocKholeVekhochan.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieutrathuocKholeVekhochan.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieutrathuocKholeVekhochan.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x17001A07 RID: 6663
		// (get) Token: 0x06004CC6 RID: 19654 RVA: 0x001335F4 File Offset: 0x001317F4
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[0];
			}
		}

		// Token: 0x17001A08 RID: 6664
		// (get) Token: 0x06004CC7 RID: 19655 RVA: 0x00133618 File Offset: 0x00131818
		public static TableSchema.TableColumn MaPhieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[1];
			}
		}

		// Token: 0x17001A09 RID: 6665
		// (get) Token: 0x06004CC8 RID: 19656 RVA: 0x0013363C File Offset: 0x0013183C
		public static TableSchema.TableColumn NgayTraColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[2];
			}
		}

		// Token: 0x17001A0A RID: 6666
		// (get) Token: 0x06004CC9 RID: 19657 RVA: 0x00133660 File Offset: 0x00131860
		public static TableSchema.TableColumn IdNhanvienColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[3];
			}
		}

		// Token: 0x17001A0B RID: 6667
		// (get) Token: 0x06004CCA RID: 19658 RVA: 0x00133684 File Offset: 0x00131884
		public static TableSchema.TableColumn IdKhotraColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[4];
			}
		}

		// Token: 0x17001A0C RID: 6668
		// (get) Token: 0x06004CCB RID: 19659 RVA: 0x001336A8 File Offset: 0x001318A8
		public static TableSchema.TableColumn IdKhoatraColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[5];
			}
		}

		// Token: 0x17001A0D RID: 6669
		// (get) Token: 0x06004CCC RID: 19660 RVA: 0x001336CC File Offset: 0x001318CC
		public static TableSchema.TableColumn IdKhonhanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[6];
			}
		}

		// Token: 0x17001A0E RID: 6670
		// (get) Token: 0x06004CCD RID: 19661 RVA: 0x001336F0 File Offset: 0x001318F0
		public static TableSchema.TableColumn IdKhoaThuchienColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[7];
			}
		}

		// Token: 0x17001A0F RID: 6671
		// (get) Token: 0x06004CCE RID: 19662 RVA: 0x00133714 File Offset: 0x00131914
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[8];
			}
		}

		// Token: 0x17001A10 RID: 6672
		// (get) Token: 0x06004CCF RID: 19663 RVA: 0x00133738 File Offset: 0x00131938
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[9];
			}
		}

		// Token: 0x17001A11 RID: 6673
		// (get) Token: 0x06004CD0 RID: 19664 RVA: 0x0013375C File Offset: 0x0013195C
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[10];
			}
		}

		// Token: 0x17001A12 RID: 6674
		// (get) Token: 0x06004CD1 RID: 19665 RVA: 0x00133780 File Offset: 0x00131980
		public static TableSchema.TableColumn LoaiPhieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[11];
			}
		}

		// Token: 0x17001A13 RID: 6675
		// (get) Token: 0x06004CD2 RID: 19666 RVA: 0x001337A4 File Offset: 0x001319A4
		public static TableSchema.TableColumn TenLoaiphieuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[12];
			}
		}

		// Token: 0x17001A14 RID: 6676
		// (get) Token: 0x06004CD3 RID: 19667 RVA: 0x001337C8 File Offset: 0x001319C8
		public static TableSchema.TableColumn TrangThaiColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[13];
			}
		}

		// Token: 0x17001A15 RID: 6677
		// (get) Token: 0x06004CD4 RID: 19668 RVA: 0x001337EC File Offset: 0x001319EC
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[14];
			}
		}

		// Token: 0x17001A16 RID: 6678
		// (get) Token: 0x06004CD5 RID: 19669 RVA: 0x00133810 File Offset: 0x00131A10
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[15];
			}
		}

		// Token: 0x17001A17 RID: 6679
		// (get) Token: 0x06004CD6 RID: 19670 RVA: 0x00133834 File Offset: 0x00131A34
		public static TableSchema.TableColumn NguoiXacnhanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[16];
			}
		}

		// Token: 0x17001A18 RID: 6680
		// (get) Token: 0x06004CD7 RID: 19671 RVA: 0x00133858 File Offset: 0x00131A58
		public static TableSchema.TableColumn NgayXacnhanColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[17];
			}
		}

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x06004CD8 RID: 19672 RVA: 0x0013387C File Offset: 0x00131A7C
		public static TableSchema.TableColumn KieuThuocvattuColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[18];
			}
		}

		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x06004CD9 RID: 19673 RVA: 0x001338A0 File Offset: 0x00131AA0
		public static TableSchema.TableColumn MotaThemColumn
		{
			get
			{
				return TPhieutrathuocKholeVekhochan.Schema.Columns[19];
			}
		}

		// Token: 0x06004CDA RID: 19674 RVA: 0x001338C4 File Offset: 0x00131AC4
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06004CDB RID: 19675 RVA: 0x001338DC File Offset: 0x00131ADC
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06004CDC RID: 19676 RVA: 0x001338F4 File Offset: 0x00131AF4
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06004CDD RID: 19677 RVA: 0x001338FC File Offset: 0x00131AFC
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004CDE RID: 19678 RVA: 0x00133905 File Offset: 0x00131B05
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004CDF RID: 19679 RVA: 0x0013390E File Offset: 0x00131B0E
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06004CE0 RID: 19680 RVA: 0x00133918 File Offset: 0x00131B18
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06004CE1 RID: 19681 RVA: 0x00133930 File Offset: 0x00131B30
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06004CE2 RID: 19682 RVA: 0x00133948 File Offset: 0x00131B48
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06004CE3 RID: 19683 RVA: 0x00133960 File Offset: 0x00131B60
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06004CE4 RID: 19684 RVA: 0x00133978 File Offset: 0x00131B78
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06004CE5 RID: 19685 RVA: 0x00133990 File Offset: 0x00131B90
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06004CE6 RID: 19686 RVA: 0x001339A7 File Offset: 0x00131BA7
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06004CE7 RID: 19687 RVA: 0x001339AF File Offset: 0x00131BAF
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06004CE8 RID: 19688 RVA: 0x001339B7 File Offset: 0x00131BB7
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06004CE9 RID: 19689 RVA: 0x001339C0 File Offset: 0x00131BC0
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06004CEA RID: 19690 RVA: 0x001339D8 File Offset: 0x00131BD8
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06004CEB RID: 19691 RVA: 0x001339F0 File Offset: 0x00131BF0
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06004CEC RID: 19692 RVA: 0x00133A08 File Offset: 0x00131C08
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06004CED RID: 19693 RVA: 0x00133A1F File Offset: 0x00131C1F
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06004CEE RID: 19694 RVA: 0x00133A2C File Offset: 0x00131C2C
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06004CEF RID: 19695 RVA: 0x00133A44 File Offset: 0x00131C44
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06004CF0 RID: 19696 RVA: 0x00133A5C File Offset: 0x00131C5C
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06004CF1 RID: 19697 RVA: 0x00133A74 File Offset: 0x00131C74
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06004CF2 RID: 19698 RVA: 0x00133A8C File Offset: 0x00131C8C
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06004CF3 RID: 19699 RVA: 0x00133AA4 File Offset: 0x00131CA4
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06004CF4 RID: 19700 RVA: 0x00133AB0 File Offset: 0x00131CB0
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06004CF5 RID: 19701 RVA: 0x00133AC7 File Offset: 0x00131CC7
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06004CF6 RID: 19702 RVA: 0x00133AD0 File Offset: 0x00131CD0
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06004CF7 RID: 19703 RVA: 0x00133ADC File Offset: 0x00131CDC
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06004CF8 RID: 19704 RVA: 0x00133AF3 File Offset: 0x00131CF3
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06004CF9 RID: 19705 RVA: 0x00133AFB File Offset: 0x00131CFB
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06004CFA RID: 19706 RVA: 0x00133B03 File Offset: 0x00131D03
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06004CFB RID: 19707 RVA: 0x00133B0C File Offset: 0x00131D0C
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06004CFC RID: 19708 RVA: 0x00133B23 File Offset: 0x00131D23
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06004CFD RID: 19709 RVA: 0x00133B2C File Offset: 0x00131D2C
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06004CFE RID: 19710 RVA: 0x00133B43 File Offset: 0x00131D43
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06004CFF RID: 19711 RVA: 0x00133B4C File Offset: 0x00131D4C
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06004D00 RID: 19712 RVA: 0x00133B64 File Offset: 0x00131D64
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x00133B7C File Offset: 0x00131D7C
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200026D RID: 621
		public struct Columns
		{
			// Token: 0x04000E0E RID: 3598
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000E0F RID: 3599
			public static string MaPhieu = "ma_phieu";

			// Token: 0x04000E10 RID: 3600
			public static string NgayTra = "ngay_tra";

			// Token: 0x04000E11 RID: 3601
			public static string IdNhanvien = "id_nhanvien";

			// Token: 0x04000E12 RID: 3602
			public static string IdKhotra = "id_khotra";

			// Token: 0x04000E13 RID: 3603
			public static string IdKhoatra = "id_khoatra";

			// Token: 0x04000E14 RID: 3604
			public static string IdKhonhan = "id_khonhan";

			// Token: 0x04000E15 RID: 3605
			public static string IdKhoaThuchien = "id_khoa_thuchien";

			// Token: 0x04000E16 RID: 3606
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000E17 RID: 3607
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000E18 RID: 3608
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000E19 RID: 3609
			public static string LoaiPhieu = "loai_phieu";

			// Token: 0x04000E1A RID: 3610
			public static string TenLoaiphieu = "ten_loaiphieu";

			// Token: 0x04000E1B RID: 3611
			public static string TrangThai = "trang_thai";

			// Token: 0x04000E1C RID: 3612
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000E1D RID: 3613
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000E1E RID: 3614
			public static string NguoiXacnhan = "nguoi_xacnhan";

			// Token: 0x04000E1F RID: 3615
			public static string NgayXacnhan = "ngay_xacnhan";

			// Token: 0x04000E20 RID: 3616
			public static string KieuThuocvattu = "kieu_thuocvattu";

			// Token: 0x04000E21 RID: 3617
			public static string MotaThem = "mota_them";
		}
	}
}
