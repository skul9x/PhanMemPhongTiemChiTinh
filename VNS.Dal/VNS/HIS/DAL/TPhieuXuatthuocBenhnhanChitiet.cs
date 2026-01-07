using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E7 RID: 487
	[Serializable]
	public class TPhieuXuatthuocBenhnhanChitiet : ActiveRecord<TPhieuXuatthuocBenhnhanChitiet>, IActiveRecord, IRecordBase
	{
		// Token: 0x0600398B RID: 14731 RVA: 0x000DF5C8 File Offset: 0x000DD7C8
		public TPhieuXuatthuocBenhnhanChitiet()
		{
			TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x000DF5E7 File Offset: 0x000DD7E7
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x000DF5F4 File Offset: 0x000DD7F4
		public TPhieuXuatthuocBenhnhanChitiet(bool useDatabaseDefaults)
		{
			TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x000DF626 File Offset: 0x000DD826
		public TPhieuXuatthuocBenhnhanChitiet(object keyID)
		{
			TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x000DF646 File Offset: 0x000DD846
		public TPhieuXuatthuocBenhnhanChitiet(string columnName, object columnValue)
		{
			TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x000DF667 File Offset: 0x000DD867
		protected static void SetSQLProps()
		{
			TPhieuXuatthuocBenhnhanChitiet.GetTableSchema();
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x000DF670 File Offset: 0x000DD870
		public static Query CreateQuery()
		{
			return new Query(TPhieuXuatthuocBenhnhanChitiet.Schema);
		}

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x000DF68C File Offset: 0x000DD88C
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TPhieuXuatthuocBenhnhanChitiet>.BaseSchema == null)
				{
					TPhieuXuatthuocBenhnhanChitiet.SetSQLProps();
				}
				return RecordBase<TPhieuXuatthuocBenhnhanChitiet>.BaseSchema;
			}
		}

		// Token: 0x06003993 RID: 14739 RVA: 0x000DF6B8 File Offset: 0x000DD8B8
		private static void GetTableSchema()
		{
			if (!RecordBase<TPhieuXuatthuocBenhnhanChitiet>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_phieu_xuatthuoc_benhnhan_chitiet", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu_chitiet";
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
				tableColumn2.ColumnName = "id_phieu";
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
				tableColumn3.DataType = DbType.Int16;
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
				tableColumn5.ColumnName = "so_luong";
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
				tableColumn6.ColumnName = "don_gia";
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
				tableColumn7.ColumnName = "gia_nhap";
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
				tableColumn8.ColumnName = "gia_ban";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "gia_bhyt";
				tableColumn9.DataType = DbType.Decimal;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "phuthu_dungtuyen";
				tableColumn10.DataType = DbType.Decimal;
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
				tableColumn11.ColumnName = "phuthu_traituyen";
				tableColumn11.DataType = DbType.Decimal;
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
				tableColumn12.ColumnName = "so_lo";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "vat";
				tableColumn13.DataType = DbType.Int32;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = false;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "ngay_hethan";
				tableColumn14.DataType = DbType.DateTime;
				tableColumn14.MaxLength = 0;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = false;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
				tableColumn14.DefaultSetting = "";
				tableColumn14.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn14);
				TableSchema.TableColumn tableColumn15 = new TableSchema.TableColumn(table);
				tableColumn15.ColumnName = "id_chitietdonthuoc";
				tableColumn15.DataType = DbType.Int64;
				tableColumn15.MaxLength = 0;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = false;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "id_donthuoc";
				tableColumn16.DataType = DbType.Int64;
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
				tableColumn17.ColumnName = "chi_dan";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 500;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = true;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				tableColumn17.DefaultSetting = "";
				tableColumn17.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "id_thuockho";
				tableColumn18.DataType = DbType.Int64;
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
				tableColumn19.ColumnName = "ma_nhacungcap";
				tableColumn19.DataType = DbType.String;
				tableColumn19.MaxLength = 20;
				tableColumn19.AutoIncrement = false;
				tableColumn19.IsNullable = true;
				tableColumn19.IsPrimaryKey = false;
				tableColumn19.IsForeignKey = false;
				tableColumn19.IsReadOnly = false;
				tableColumn19.DefaultSetting = "";
				tableColumn19.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn19);
				TableSchema.TableColumn tableColumn20 = new TableSchema.TableColumn(table);
				tableColumn20.ColumnName = "ngay_nhap";
				tableColumn20.DataType = DbType.DateTime;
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
				tableColumn21.ColumnName = "so_dky";
				tableColumn21.DataType = DbType.String;
				tableColumn21.MaxLength = 30;
				tableColumn21.AutoIncrement = false;
				tableColumn21.IsNullable = true;
				tableColumn21.IsPrimaryKey = false;
				tableColumn21.IsForeignKey = false;
				tableColumn21.IsReadOnly = false;
				tableColumn21.DefaultSetting = "";
				tableColumn21.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn21);
				TableSchema.TableColumn tableColumn22 = new TableSchema.TableColumn(table);
				tableColumn22.ColumnName = "so_qdinhthau";
				tableColumn22.DataType = DbType.String;
				tableColumn22.MaxLength = 30;
				tableColumn22.AutoIncrement = false;
				tableColumn22.IsNullable = true;
				tableColumn22.IsPrimaryKey = false;
				tableColumn22.IsForeignKey = false;
				tableColumn22.IsReadOnly = false;
				tableColumn22.DefaultSetting = "";
				tableColumn22.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn22);
				RecordBase<TPhieuXuatthuocBenhnhanChitiet>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_phieu_xuatthuoc_benhnhan_chitiet", table);
			}
		}

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06003994 RID: 14740 RVA: 0x000E01C0 File Offset: 0x000DE3C0
		// (set) Token: 0x06003995 RID: 14741 RVA: 0x000E01DD File Offset: 0x000DE3DD
		[Bindable(true)]
		[XmlAttribute("IdPhieuChitiet")]
		public long IdPhieuChitiet
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieuChitiet, value);
			}
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06003996 RID: 14742 RVA: 0x000E01F4 File Offset: 0x000DE3F4
		// (set) Token: 0x06003997 RID: 14743 RVA: 0x000E0211 File Offset: 0x000DE411
		[XmlAttribute("IdPhieu")]
		[Bindable(true)]
		public long IdPhieu
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdPhieu, value);
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06003998 RID: 14744 RVA: 0x000E0228 File Offset: 0x000DE428
		// (set) Token: 0x06003999 RID: 14745 RVA: 0x000E0245 File Offset: 0x000DE445
		[Bindable(true)]
		[XmlAttribute("IdKho")]
		public short? IdKho
		{
			get
			{
				return base.GetColumnValue<short?>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdKho);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdKho, value);
			}
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x0600399A RID: 14746 RVA: 0x000E025C File Offset: 0x000DE45C
		// (set) Token: 0x0600399B RID: 14747 RVA: 0x000E0279 File Offset: 0x000DE479
		[Bindable(true)]
		[XmlAttribute("IdThuoc")]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x0600399C RID: 14748 RVA: 0x000E0290 File Offset: 0x000DE490
		// (set) Token: 0x0600399D RID: 14749 RVA: 0x000E02AD File Offset: 0x000DE4AD
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuXuatthuocBenhnhanChitiet.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.SoLuong, value);
			}
		}

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x0600399E RID: 14750 RVA: 0x000E02C4 File Offset: 0x000DE4C4
		// (set) Token: 0x0600399F RID: 14751 RVA: 0x000E02E1 File Offset: 0x000DE4E1
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieuXuatthuocBenhnhanChitiet.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.DonGia, value);
			}
		}

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x060039A0 RID: 14752 RVA: 0x000E02F8 File Offset: 0x000DE4F8
		// (set) Token: 0x060039A1 RID: 14753 RVA: 0x000E0315 File Offset: 0x000DE515
		[Bindable(true)]
		[XmlAttribute("GiaNhap")]
		public decimal GiaNhap
		{
			get
			{
				return base.GetColumnValue<decimal>(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaNhap);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaNhap, value);
			}
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x060039A2 RID: 14754 RVA: 0x000E032C File Offset: 0x000DE52C
		// (set) Token: 0x060039A3 RID: 14755 RVA: 0x000E0349 File Offset: 0x000DE549
		[XmlAttribute("GiaBan")]
		[Bindable(true)]
		public decimal? GiaBan
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaBan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaBan, value);
			}
		}

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x060039A4 RID: 14756 RVA: 0x000E0360 File Offset: 0x000DE560
		// (set) Token: 0x060039A5 RID: 14757 RVA: 0x000E037D File Offset: 0x000DE57D
		[XmlAttribute("GiaBhyt")]
		[Bindable(true)]
		public decimal? GiaBhyt
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaBhyt);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.GiaBhyt, value);
			}
		}

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x060039A6 RID: 14758 RVA: 0x000E0394 File Offset: 0x000DE594
		// (set) Token: 0x060039A7 RID: 14759 RVA: 0x000E03B1 File Offset: 0x000DE5B1
		[Bindable(true)]
		[XmlAttribute("PhuthuDungtuyen")]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuXuatthuocBenhnhanChitiet.Columns.PhuthuDungtuyen);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.PhuthuDungtuyen, value);
			}
		}

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x060039A8 RID: 14760 RVA: 0x000E03C8 File Offset: 0x000DE5C8
		// (set) Token: 0x060039A9 RID: 14761 RVA: 0x000E03E5 File Offset: 0x000DE5E5
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return base.GetColumnValue<decimal?>(TPhieuXuatthuocBenhnhanChitiet.Columns.PhuthuTraituyen);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.PhuthuTraituyen, value);
			}
		}

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x060039AA RID: 14762 RVA: 0x000E03FC File Offset: 0x000DE5FC
		// (set) Token: 0x060039AB RID: 14763 RVA: 0x000E0419 File Offset: 0x000DE619
		[Bindable(true)]
		[XmlAttribute("SoLo")]
		public string SoLo
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.SoLo);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.SoLo, value);
			}
		}

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x060039AC RID: 14764 RVA: 0x000E042C File Offset: 0x000DE62C
		// (set) Token: 0x060039AD RID: 14765 RVA: 0x000E0449 File Offset: 0x000DE649
		[XmlAttribute("Vat")]
		[Bindable(true)]
		public int Vat
		{
			get
			{
				return base.GetColumnValue<int>(TPhieuXuatthuocBenhnhanChitiet.Columns.Vat);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.Vat, value);
			}
		}

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x060039AE RID: 14766 RVA: 0x000E0460 File Offset: 0x000DE660
		// (set) Token: 0x060039AF RID: 14767 RVA: 0x000E047D File Offset: 0x000DE67D
		[Bindable(true)]
		[XmlAttribute("NgayHethan")]
		public DateTime NgayHethan
		{
			get
			{
				return base.GetColumnValue<DateTime>(TPhieuXuatthuocBenhnhanChitiet.Columns.NgayHethan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.NgayHethan, value);
			}
		}

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x060039B0 RID: 14768 RVA: 0x000E0494 File Offset: 0x000DE694
		// (set) Token: 0x060039B1 RID: 14769 RVA: 0x000E04B1 File Offset: 0x000DE6B1
		[XmlAttribute("IdChitietdonthuoc")]
		[Bindable(true)]
		public long IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<long>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x060039B2 RID: 14770 RVA: 0x000E04C8 File Offset: 0x000DE6C8
		// (set) Token: 0x060039B3 RID: 14771 RVA: 0x000E04E5 File Offset: 0x000DE6E5
		[Bindable(true)]
		[XmlAttribute("IdDonthuoc")]
		public long? IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x060039B4 RID: 14772 RVA: 0x000E04FC File Offset: 0x000DE6FC
		// (set) Token: 0x060039B5 RID: 14773 RVA: 0x000E0519 File Offset: 0x000DE719
		[Bindable(true)]
		[XmlAttribute("ChiDan")]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.ChiDan, value);
			}
		}

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x060039B6 RID: 14774 RVA: 0x000E052C File Offset: 0x000DE72C
		// (set) Token: 0x060039B7 RID: 14775 RVA: 0x000E0549 File Offset: 0x000DE749
		[Bindable(true)]
		[XmlAttribute("IdThuockho")]
		public long? IdThuockho
		{
			get
			{
				return base.GetColumnValue<long?>(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.IdThuockho, value);
			}
		}

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x060039B8 RID: 14776 RVA: 0x000E0560 File Offset: 0x000DE760
		// (set) Token: 0x060039B9 RID: 14777 RVA: 0x000E057D File Offset: 0x000DE77D
		[XmlAttribute("MaNhacungcap")]
		[Bindable(true)]
		public string MaNhacungcap
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.MaNhacungcap);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.MaNhacungcap, value);
			}
		}

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x060039BA RID: 14778 RVA: 0x000E0590 File Offset: 0x000DE790
		// (set) Token: 0x060039BB RID: 14779 RVA: 0x000E05AD File Offset: 0x000DE7AD
		[Bindable(true)]
		[XmlAttribute("NgayNhap")]
		public DateTime? NgayNhap
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TPhieuXuatthuocBenhnhanChitiet.Columns.NgayNhap);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.NgayNhap, value);
			}
		}

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x060039BC RID: 14780 RVA: 0x000E05C4 File Offset: 0x000DE7C4
		// (set) Token: 0x060039BD RID: 14781 RVA: 0x000E05E1 File Offset: 0x000DE7E1
		[Bindable(true)]
		[XmlAttribute("SoDky")]
		public string SoDky
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.SoDky);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.SoDky, value);
			}
		}

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x060039BE RID: 14782 RVA: 0x000E05F4 File Offset: 0x000DE7F4
		// (set) Token: 0x060039BF RID: 14783 RVA: 0x000E0611 File Offset: 0x000DE811
		[XmlAttribute("SoQdinhthau")]
		[Bindable(true)]
		public string SoQdinhthau
		{
			get
			{
				return base.GetColumnValue<string>(TPhieuXuatthuocBenhnhanChitiet.Columns.SoQdinhthau);
			}
			set
			{
				base.SetColumnValue(TPhieuXuatthuocBenhnhanChitiet.Columns.SoQdinhthau, value);
			}
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x000E0624 File Offset: 0x000DE824
		public static void Insert(long varIdPhieu, short? varIdKho, int varIdThuoc, int varSoLuong, decimal varDonGia, decimal varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varSoLo, int varVat, DateTime varNgayHethan, long varIdChitietdonthuoc, long? varIdDonthuoc, string varChiDan, long? varIdThuockho, string varMaNhacungcap, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
		{
			TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = new TPhieuXuatthuocBenhnhanChitiet();
			tphieuXuatthuocBenhnhanChitiet.IdPhieu = varIdPhieu;
			tphieuXuatthuocBenhnhanChitiet.IdKho = varIdKho;
			tphieuXuatthuocBenhnhanChitiet.IdThuoc = varIdThuoc;
			tphieuXuatthuocBenhnhanChitiet.SoLuong = varSoLuong;
			tphieuXuatthuocBenhnhanChitiet.DonGia = varDonGia;
			tphieuXuatthuocBenhnhanChitiet.GiaNhap = varGiaNhap;
			tphieuXuatthuocBenhnhanChitiet.GiaBan = varGiaBan;
			tphieuXuatthuocBenhnhanChitiet.GiaBhyt = varGiaBhyt;
			tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			tphieuXuatthuocBenhnhanChitiet.SoLo = varSoLo;
			tphieuXuatthuocBenhnhanChitiet.Vat = varVat;
			tphieuXuatthuocBenhnhanChitiet.NgayHethan = varNgayHethan;
			tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			tphieuXuatthuocBenhnhanChitiet.IdDonthuoc = varIdDonthuoc;
			tphieuXuatthuocBenhnhanChitiet.ChiDan = varChiDan;
			tphieuXuatthuocBenhnhanChitiet.IdThuockho = varIdThuockho;
			tphieuXuatthuocBenhnhanChitiet.MaNhacungcap = varMaNhacungcap;
			tphieuXuatthuocBenhnhanChitiet.NgayNhap = varNgayNhap;
			tphieuXuatthuocBenhnhanChitiet.SoDky = varSoDky;
			tphieuXuatthuocBenhnhanChitiet.SoQdinhthau = varSoQdinhthau;
			if (HttpContext.Current != null)
			{
				tphieuXuatthuocBenhnhanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuXuatthuocBenhnhanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x000E0730 File Offset: 0x000DE930
		public static void Update(long varIdPhieuChitiet, long varIdPhieu, short? varIdKho, int varIdThuoc, int varSoLuong, decimal varDonGia, decimal varGiaNhap, decimal? varGiaBan, decimal? varGiaBhyt, decimal? varPhuthuDungtuyen, decimal? varPhuthuTraituyen, string varSoLo, int varVat, DateTime varNgayHethan, long varIdChitietdonthuoc, long? varIdDonthuoc, string varChiDan, long? varIdThuockho, string varMaNhacungcap, DateTime? varNgayNhap, string varSoDky, string varSoQdinhthau)
		{
			TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = new TPhieuXuatthuocBenhnhanChitiet();
			tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet = varIdPhieuChitiet;
			tphieuXuatthuocBenhnhanChitiet.IdPhieu = varIdPhieu;
			tphieuXuatthuocBenhnhanChitiet.IdKho = varIdKho;
			tphieuXuatthuocBenhnhanChitiet.IdThuoc = varIdThuoc;
			tphieuXuatthuocBenhnhanChitiet.SoLuong = varSoLuong;
			tphieuXuatthuocBenhnhanChitiet.DonGia = varDonGia;
			tphieuXuatthuocBenhnhanChitiet.GiaNhap = varGiaNhap;
			tphieuXuatthuocBenhnhanChitiet.GiaBan = varGiaBan;
			tphieuXuatthuocBenhnhanChitiet.GiaBhyt = varGiaBhyt;
			tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen = varPhuthuDungtuyen;
			tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen = varPhuthuTraituyen;
			tphieuXuatthuocBenhnhanChitiet.SoLo = varSoLo;
			tphieuXuatthuocBenhnhanChitiet.Vat = varVat;
			tphieuXuatthuocBenhnhanChitiet.NgayHethan = varNgayHethan;
			tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc = varIdChitietdonthuoc;
			tphieuXuatthuocBenhnhanChitiet.IdDonthuoc = varIdDonthuoc;
			tphieuXuatthuocBenhnhanChitiet.ChiDan = varChiDan;
			tphieuXuatthuocBenhnhanChitiet.IdThuockho = varIdThuockho;
			tphieuXuatthuocBenhnhanChitiet.MaNhacungcap = varMaNhacungcap;
			tphieuXuatthuocBenhnhanChitiet.NgayNhap = varNgayNhap;
			tphieuXuatthuocBenhnhanChitiet.SoDky = varSoDky;
			tphieuXuatthuocBenhnhanChitiet.SoQdinhthau = varSoQdinhthau;
			tphieuXuatthuocBenhnhanChitiet.IsNew = false;
			if (HttpContext.Current != null)
			{
				tphieuXuatthuocBenhnhanChitiet.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				tphieuXuatthuocBenhnhanChitiet.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x060039C2 RID: 14786 RVA: 0x000E0850 File Offset: 0x000DEA50
		public static TableSchema.TableColumn IdPhieuChitietColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[0];
			}
		}

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x060039C3 RID: 14787 RVA: 0x000E0874 File Offset: 0x000DEA74
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[1];
			}
		}

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x060039C4 RID: 14788 RVA: 0x000E0898 File Offset: 0x000DEA98
		public static TableSchema.TableColumn IdKhoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[2];
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x060039C5 RID: 14789 RVA: 0x000E08BC File Offset: 0x000DEABC
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[3];
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x060039C6 RID: 14790 RVA: 0x000E08E0 File Offset: 0x000DEAE0
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[4];
			}
		}

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x060039C7 RID: 14791 RVA: 0x000E0904 File Offset: 0x000DEB04
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[5];
			}
		}

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x060039C8 RID: 14792 RVA: 0x000E0928 File Offset: 0x000DEB28
		public static TableSchema.TableColumn GiaNhapColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[6];
			}
		}

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x060039C9 RID: 14793 RVA: 0x000E094C File Offset: 0x000DEB4C
		public static TableSchema.TableColumn GiaBanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[7];
			}
		}

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x060039CA RID: 14794 RVA: 0x000E0970 File Offset: 0x000DEB70
		public static TableSchema.TableColumn GiaBhytColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[8];
			}
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x060039CB RID: 14795 RVA: 0x000E0994 File Offset: 0x000DEB94
		public static TableSchema.TableColumn PhuthuDungtuyenColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[9];
			}
		}

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x060039CC RID: 14796 RVA: 0x000E09B8 File Offset: 0x000DEBB8
		public static TableSchema.TableColumn PhuthuTraituyenColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[10];
			}
		}

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x060039CD RID: 14797 RVA: 0x000E09DC File Offset: 0x000DEBDC
		public static TableSchema.TableColumn SoLoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[11];
			}
		}

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x060039CE RID: 14798 RVA: 0x000E0A00 File Offset: 0x000DEC00
		public static TableSchema.TableColumn VatColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[12];
			}
		}

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x060039CF RID: 14799 RVA: 0x000E0A24 File Offset: 0x000DEC24
		public static TableSchema.TableColumn NgayHethanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[13];
			}
		}

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x060039D0 RID: 14800 RVA: 0x000E0A48 File Offset: 0x000DEC48
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[14];
			}
		}

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x060039D1 RID: 14801 RVA: 0x000E0A6C File Offset: 0x000DEC6C
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[15];
			}
		}

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x060039D2 RID: 14802 RVA: 0x000E0A90 File Offset: 0x000DEC90
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[16];
			}
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x060039D3 RID: 14803 RVA: 0x000E0AB4 File Offset: 0x000DECB4
		public static TableSchema.TableColumn IdThuockhoColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[17];
			}
		}

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x060039D4 RID: 14804 RVA: 0x000E0AD8 File Offset: 0x000DECD8
		public static TableSchema.TableColumn MaNhacungcapColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[18];
			}
		}

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x060039D5 RID: 14805 RVA: 0x000E0AFC File Offset: 0x000DECFC
		public static TableSchema.TableColumn NgayNhapColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[19];
			}
		}

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x060039D6 RID: 14806 RVA: 0x000E0B20 File Offset: 0x000DED20
		public static TableSchema.TableColumn SoDkyColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[20];
			}
		}

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x060039D7 RID: 14807 RVA: 0x000E0B44 File Offset: 0x000DED44
		public static TableSchema.TableColumn SoQdinhthauColumn
		{
			get
			{
				return TPhieuXuatthuocBenhnhanChitiet.Schema.Columns[21];
			}
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x000E0B68 File Offset: 0x000DED68
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x000E0B80 File Offset: 0x000DED80
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x000E0B98 File Offset: 0x000DED98
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x000E0BA0 File Offset: 0x000DEDA0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x000E0BA9 File Offset: 0x000DEDA9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x000E0BB2 File Offset: 0x000DEDB2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x000E0BBC File Offset: 0x000DEDBC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x060039DF RID: 14815 RVA: 0x000E0BD4 File Offset: 0x000DEDD4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x000E0BEC File Offset: 0x000DEDEC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x000E0C04 File Offset: 0x000DEE04
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x000E0C1C File Offset: 0x000DEE1C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x000E0C34 File Offset: 0x000DEE34
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x060039E4 RID: 14820 RVA: 0x000E0C4B File Offset: 0x000DEE4B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x000E0C53 File Offset: 0x000DEE53
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x000E0C5B File Offset: 0x000DEE5B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x000E0C64 File Offset: 0x000DEE64
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x000E0C7C File Offset: 0x000DEE7C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x000E0C94 File Offset: 0x000DEE94
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x000E0CAC File Offset: 0x000DEEAC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x000E0CC3 File Offset: 0x000DEEC3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x000E0CD0 File Offset: 0x000DEED0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x060039ED RID: 14829 RVA: 0x000E0CE8 File Offset: 0x000DEEE8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x060039EE RID: 14830 RVA: 0x000E0D00 File Offset: 0x000DEF00
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x000E0D18 File Offset: 0x000DEF18
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x000E0D30 File Offset: 0x000DEF30
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x000E0D48 File Offset: 0x000DEF48
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x000E0D54 File Offset: 0x000DEF54
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x000E0D6B File Offset: 0x000DEF6B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x000E0D74 File Offset: 0x000DEF74
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x000E0D80 File Offset: 0x000DEF80
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x000E0D97 File Offset: 0x000DEF97
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x000E0D9F File Offset: 0x000DEF9F
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x060039F8 RID: 14840 RVA: 0x000E0DA7 File Offset: 0x000DEFA7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x060039F9 RID: 14841 RVA: 0x000E0DB0 File Offset: 0x000DEFB0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x000E0DC7 File Offset: 0x000DEFC7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x000E0DD0 File Offset: 0x000DEFD0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x000E0DE7 File Offset: 0x000DEFE7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x000E0DF0 File Offset: 0x000DEFF0
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x000E0E08 File Offset: 0x000DF008
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x000E0E20 File Offset: 0x000DF020
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x020001E8 RID: 488
		public struct Columns
		{
			// Token: 0x04000A34 RID: 2612
			public static string IdPhieuChitiet = "id_phieu_chitiet";

			// Token: 0x04000A35 RID: 2613
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000A36 RID: 2614
			public static string IdKho = "id_kho";

			// Token: 0x04000A37 RID: 2615
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000A38 RID: 2616
			public static string SoLuong = "so_luong";

			// Token: 0x04000A39 RID: 2617
			public static string DonGia = "don_gia";

			// Token: 0x04000A3A RID: 2618
			public static string GiaNhap = "gia_nhap";

			// Token: 0x04000A3B RID: 2619
			public static string GiaBan = "gia_ban";

			// Token: 0x04000A3C RID: 2620
			public static string GiaBhyt = "gia_bhyt";

			// Token: 0x04000A3D RID: 2621
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000A3E RID: 2622
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000A3F RID: 2623
			public static string SoLo = "so_lo";

			// Token: 0x04000A40 RID: 2624
			public static string Vat = "vat";

			// Token: 0x04000A41 RID: 2625
			public static string NgayHethan = "ngay_hethan";

			// Token: 0x04000A42 RID: 2626
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000A43 RID: 2627
			public static string IdDonthuoc = "id_donthuoc";

			// Token: 0x04000A44 RID: 2628
			public static string ChiDan = "chi_dan";

			// Token: 0x04000A45 RID: 2629
			public static string IdThuockho = "id_thuockho";

			// Token: 0x04000A46 RID: 2630
			public static string MaNhacungcap = "ma_nhacungcap";

			// Token: 0x04000A47 RID: 2631
			public static string NgayNhap = "ngay_nhap";

			// Token: 0x04000A48 RID: 2632
			public static string SoDky = "so_dky";

			// Token: 0x04000A49 RID: 2633
			public static string SoQdinhthau = "so_qdinhthau";
		}
	}
}
