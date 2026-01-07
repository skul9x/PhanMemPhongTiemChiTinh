using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000204 RID: 516
	[Serializable]
	public class TXuatthuocTheodon : ActiveRecord<TXuatthuocTheodon>, IActiveRecord, IRecordBase
	{
		// Token: 0x06003CFC RID: 15612 RVA: 0x000EBE6C File Offset: 0x000EA06C
		public TXuatthuocTheodon()
		{
			TXuatthuocTheodon.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x000EBE8B File Offset: 0x000EA08B
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06003CFE RID: 15614 RVA: 0x000EBE98 File Offset: 0x000EA098
		public TXuatthuocTheodon(bool useDatabaseDefaults)
		{
			TXuatthuocTheodon.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06003CFF RID: 15615 RVA: 0x000EBECA File Offset: 0x000EA0CA
		public TXuatthuocTheodon(object keyID)
		{
			TXuatthuocTheodon.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x000EBEEA File Offset: 0x000EA0EA
		public TXuatthuocTheodon(string columnName, object columnValue)
		{
			TXuatthuocTheodon.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x000EBF0B File Offset: 0x000EA10B
		protected static void SetSQLProps()
		{
			TXuatthuocTheodon.GetTableSchema();
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x000EBF14 File Offset: 0x000EA114
		public static Query CreateQuery()
		{
			return new Query(TXuatthuocTheodon.Schema);
		}

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x06003D03 RID: 15619 RVA: 0x000EBF30 File Offset: 0x000EA130
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<TXuatthuocTheodon>.BaseSchema == null)
				{
					TXuatthuocTheodon.SetSQLProps();
				}
				return RecordBase<TXuatthuocTheodon>.BaseSchema;
			}
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x000EBF5C File Offset: 0x000EA15C
		private static void GetTableSchema()
		{
			if (!RecordBase<TXuatthuocTheodon>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("t_xuatthuoc_theodon", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_phieu";
				tableColumn.DataType = DbType.Int32;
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
				tableColumn2.ColumnName = "id_phieu_xuat";
				tableColumn2.DataType = DbType.Int32;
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
				tableColumn3.ColumnName = "id_thuoc";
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
				tableColumn4.ColumnName = "so_luong";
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
				tableColumn6.ColumnName = "phu_thu";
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
				tableColumn7.ColumnName = "bnhan_chitra";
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
				tableColumn8.ColumnName = "bhyt_chitra";
				tableColumn8.DataType = DbType.Decimal;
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
				tableColumn9.ColumnName = "ptram_bhyt";
				tableColumn9.DataType = DbType.Int32;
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
				tableColumn10.ColumnName = "chi_dan";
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
				tableColumn11.ColumnName = "cach_dung";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 255;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "chidan_them";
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
				tableColumn13.ColumnName = "solan_dung";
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
				tableColumn14.ColumnName = "soluong_dung";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 10;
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
				tableColumn15.DefaultSetting = "(getdate())";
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
				tableColumn17.ColumnName = "id_chitietdonthuoc";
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
				tableColumn18.ColumnName = "id_donthuoc";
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
				RecordBase<TXuatthuocTheodon>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("t_xuatthuoc_theodon", table);
			}
		}

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x06003D05 RID: 15621 RVA: 0x000EC87C File Offset: 0x000EAA7C
		// (set) Token: 0x06003D06 RID: 15622 RVA: 0x000EC899 File Offset: 0x000EAA99
		[Bindable(true)]
		[XmlAttribute("IdPhieu")]
		public int IdPhieu
		{
			get
			{
				return base.GetColumnValue<int>(TXuatthuocTheodon.Columns.IdPhieu);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdPhieu, value);
			}
		}

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x06003D07 RID: 15623 RVA: 0x000EC8B0 File Offset: 0x000EAAB0
		// (set) Token: 0x06003D08 RID: 15624 RVA: 0x000EC8CD File Offset: 0x000EAACD
		[XmlAttribute("IdPhieuXuat")]
		[Bindable(true)]
		public int IdPhieuXuat
		{
			get
			{
				return base.GetColumnValue<int>(TXuatthuocTheodon.Columns.IdPhieuXuat);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdPhieuXuat, value);
			}
		}

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x06003D09 RID: 15625 RVA: 0x000EC8E4 File Offset: 0x000EAAE4
		// (set) Token: 0x06003D0A RID: 15626 RVA: 0x000EC901 File Offset: 0x000EAB01
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return base.GetColumnValue<int>(TXuatthuocTheodon.Columns.IdThuoc);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdThuoc, value);
			}
		}

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x06003D0B RID: 15627 RVA: 0x000EC918 File Offset: 0x000EAB18
		// (set) Token: 0x06003D0C RID: 15628 RVA: 0x000EC935 File Offset: 0x000EAB35
		[Bindable(true)]
		[XmlAttribute("SoLuong")]
		public int SoLuong
		{
			get
			{
				return base.GetColumnValue<int>(TXuatthuocTheodon.Columns.SoLuong);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.SoLuong, value);
			}
		}

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x06003D0D RID: 15629 RVA: 0x000EC94C File Offset: 0x000EAB4C
		// (set) Token: 0x06003D0E RID: 15630 RVA: 0x000EC969 File Offset: 0x000EAB69
		[XmlAttribute("DonGia")]
		[Bindable(true)]
		public decimal DonGia
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.DonGia);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.DonGia, value);
			}
		}

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x06003D0F RID: 15631 RVA: 0x000EC980 File Offset: 0x000EAB80
		// (set) Token: 0x06003D10 RID: 15632 RVA: 0x000EC99D File Offset: 0x000EAB9D
		[Bindable(true)]
		[XmlAttribute("PhuThu")]
		public decimal PhuThu
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.PhuThu);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.PhuThu, value);
			}
		}

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x06003D11 RID: 15633 RVA: 0x000EC9B4 File Offset: 0x000EABB4
		// (set) Token: 0x06003D12 RID: 15634 RVA: 0x000EC9D1 File Offset: 0x000EABD1
		[XmlAttribute("BnhanChitra")]
		[Bindable(true)]
		public decimal BnhanChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.BnhanChitra);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.BnhanChitra, value);
			}
		}

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x06003D13 RID: 15635 RVA: 0x000EC9E8 File Offset: 0x000EABE8
		// (set) Token: 0x06003D14 RID: 15636 RVA: 0x000ECA05 File Offset: 0x000EAC05
		[Bindable(true)]
		[XmlAttribute("BhytChitra")]
		public decimal BhytChitra
		{
			get
			{
				return base.GetColumnValue<decimal>(TXuatthuocTheodon.Columns.BhytChitra);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.BhytChitra, value);
			}
		}

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x06003D15 RID: 15637 RVA: 0x000ECA1C File Offset: 0x000EAC1C
		// (set) Token: 0x06003D16 RID: 15638 RVA: 0x000ECA39 File Offset: 0x000EAC39
		[Bindable(true)]
		[XmlAttribute("PtramBhyt")]
		public int? PtramBhyt
		{
			get
			{
				return base.GetColumnValue<int?>(TXuatthuocTheodon.Columns.PtramBhyt);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.PtramBhyt, value);
			}
		}

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x06003D17 RID: 15639 RVA: 0x000ECA50 File Offset: 0x000EAC50
		// (set) Token: 0x06003D18 RID: 15640 RVA: 0x000ECA6D File Offset: 0x000EAC6D
		[Bindable(true)]
		[XmlAttribute("ChiDan")]
		public string ChiDan
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.ChiDan);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.ChiDan, value);
			}
		}

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x06003D19 RID: 15641 RVA: 0x000ECA80 File Offset: 0x000EAC80
		// (set) Token: 0x06003D1A RID: 15642 RVA: 0x000ECA9D File Offset: 0x000EAC9D
		[XmlAttribute("CachDung")]
		[Bindable(true)]
		public string CachDung
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.CachDung);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.CachDung, value);
			}
		}

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06003D1B RID: 15643 RVA: 0x000ECAB0 File Offset: 0x000EACB0
		// (set) Token: 0x06003D1C RID: 15644 RVA: 0x000ECACD File Offset: 0x000EACCD
		[Bindable(true)]
		[XmlAttribute("ChidanThem")]
		public string ChidanThem
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.ChidanThem);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.ChidanThem, value);
			}
		}

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x06003D1D RID: 15645 RVA: 0x000ECAE0 File Offset: 0x000EACE0
		// (set) Token: 0x06003D1E RID: 15646 RVA: 0x000ECAFD File Offset: 0x000EACFD
		[XmlAttribute("SolanDung")]
		[Bindable(true)]
		public string SolanDung
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.SolanDung);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.SolanDung, value);
			}
		}

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x06003D1F RID: 15647 RVA: 0x000ECB10 File Offset: 0x000EAD10
		// (set) Token: 0x06003D20 RID: 15648 RVA: 0x000ECB2D File Offset: 0x000EAD2D
		[XmlAttribute("SoluongDung")]
		[Bindable(true)]
		public string SoluongDung
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.SoluongDung);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.SoluongDung, value);
			}
		}

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x06003D21 RID: 15649 RVA: 0x000ECB40 File Offset: 0x000EAD40
		// (set) Token: 0x06003D22 RID: 15650 RVA: 0x000ECB5D File Offset: 0x000EAD5D
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(TXuatthuocTheodon.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.NgayTao, value);
			}
		}

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06003D23 RID: 15651 RVA: 0x000ECB74 File Offset: 0x000EAD74
		// (set) Token: 0x06003D24 RID: 15652 RVA: 0x000ECB91 File Offset: 0x000EAD91
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(TXuatthuocTheodon.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06003D25 RID: 15653 RVA: 0x000ECBA4 File Offset: 0x000EADA4
		// (set) Token: 0x06003D26 RID: 15654 RVA: 0x000ECBC1 File Offset: 0x000EADC1
		[Bindable(true)]
		[XmlAttribute("IdChitietdonthuoc")]
		public int? IdChitietdonthuoc
		{
			get
			{
				return base.GetColumnValue<int?>(TXuatthuocTheodon.Columns.IdChitietdonthuoc);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdChitietdonthuoc, value);
			}
		}

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06003D27 RID: 15655 RVA: 0x000ECBD8 File Offset: 0x000EADD8
		// (set) Token: 0x06003D28 RID: 15656 RVA: 0x000ECBF5 File Offset: 0x000EADF5
		[XmlAttribute("IdDonthuoc")]
		[Bindable(true)]
		public int? IdDonthuoc
		{
			get
			{
				return base.GetColumnValue<int?>(TXuatthuocTheodon.Columns.IdDonthuoc);
			}
			set
			{
				base.SetColumnValue(TXuatthuocTheodon.Columns.IdDonthuoc, value);
			}
		}

		// Token: 0x06003D29 RID: 15657 RVA: 0x000ECC0C File Offset: 0x000EAE0C
		public static void Insert(int varIdPhieuXuat, int varIdThuoc, int varSoLuong, decimal varDonGia, decimal varPhuThu, decimal varBnhanChitra, decimal varBhytChitra, int? varPtramBhyt, string varChiDan, string varCachDung, string varChidanThem, string varSolanDung, string varSoluongDung, DateTime? varNgayTao, string varNguoiTao, int? varIdChitietdonthuoc, int? varIdDonthuoc)
		{
			TXuatthuocTheodon txuatthuocTheodon = new TXuatthuocTheodon();
			txuatthuocTheodon.IdPhieuXuat = varIdPhieuXuat;
			txuatthuocTheodon.IdThuoc = varIdThuoc;
			txuatthuocTheodon.SoLuong = varSoLuong;
			txuatthuocTheodon.DonGia = varDonGia;
			txuatthuocTheodon.PhuThu = varPhuThu;
			txuatthuocTheodon.BnhanChitra = varBnhanChitra;
			txuatthuocTheodon.BhytChitra = varBhytChitra;
			txuatthuocTheodon.PtramBhyt = varPtramBhyt;
			txuatthuocTheodon.ChiDan = varChiDan;
			txuatthuocTheodon.CachDung = varCachDung;
			txuatthuocTheodon.ChidanThem = varChidanThem;
			txuatthuocTheodon.SolanDung = varSolanDung;
			txuatthuocTheodon.SoluongDung = varSoluongDung;
			txuatthuocTheodon.NgayTao = varNgayTao;
			txuatthuocTheodon.NguoiTao = varNguoiTao;
			txuatthuocTheodon.IdChitietdonthuoc = varIdChitietdonthuoc;
			txuatthuocTheodon.IdDonthuoc = varIdDonthuoc;
			if (HttpContext.Current != null)
			{
				txuatthuocTheodon.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				txuatthuocTheodon.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06003D2A RID: 15658 RVA: 0x000ECCF4 File Offset: 0x000EAEF4
		public static void Update(int varIdPhieu, int varIdPhieuXuat, int varIdThuoc, int varSoLuong, decimal varDonGia, decimal varPhuThu, decimal varBnhanChitra, decimal varBhytChitra, int? varPtramBhyt, string varChiDan, string varCachDung, string varChidanThem, string varSolanDung, string varSoluongDung, DateTime? varNgayTao, string varNguoiTao, int? varIdChitietdonthuoc, int? varIdDonthuoc)
		{
			TXuatthuocTheodon txuatthuocTheodon = new TXuatthuocTheodon();
			txuatthuocTheodon.IdPhieu = varIdPhieu;
			txuatthuocTheodon.IdPhieuXuat = varIdPhieuXuat;
			txuatthuocTheodon.IdThuoc = varIdThuoc;
			txuatthuocTheodon.SoLuong = varSoLuong;
			txuatthuocTheodon.DonGia = varDonGia;
			txuatthuocTheodon.PhuThu = varPhuThu;
			txuatthuocTheodon.BnhanChitra = varBnhanChitra;
			txuatthuocTheodon.BhytChitra = varBhytChitra;
			txuatthuocTheodon.PtramBhyt = varPtramBhyt;
			txuatthuocTheodon.ChiDan = varChiDan;
			txuatthuocTheodon.CachDung = varCachDung;
			txuatthuocTheodon.ChidanThem = varChidanThem;
			txuatthuocTheodon.SolanDung = varSolanDung;
			txuatthuocTheodon.SoluongDung = varSoluongDung;
			txuatthuocTheodon.NgayTao = varNgayTao;
			txuatthuocTheodon.NguoiTao = varNguoiTao;
			txuatthuocTheodon.IdChitietdonthuoc = varIdChitietdonthuoc;
			txuatthuocTheodon.IdDonthuoc = varIdDonthuoc;
			txuatthuocTheodon.IsNew = false;
			if (HttpContext.Current != null)
			{
				txuatthuocTheodon.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				txuatthuocTheodon.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06003D2B RID: 15659 RVA: 0x000ECDF0 File Offset: 0x000EAFF0
		public static TableSchema.TableColumn IdPhieuColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[0];
			}
		}

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x06003D2C RID: 15660 RVA: 0x000ECE14 File Offset: 0x000EB014
		public static TableSchema.TableColumn IdPhieuXuatColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[1];
			}
		}

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x06003D2D RID: 15661 RVA: 0x000ECE38 File Offset: 0x000EB038
		public static TableSchema.TableColumn IdThuocColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[2];
			}
		}

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x06003D2E RID: 15662 RVA: 0x000ECE5C File Offset: 0x000EB05C
		public static TableSchema.TableColumn SoLuongColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[3];
			}
		}

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x06003D2F RID: 15663 RVA: 0x000ECE80 File Offset: 0x000EB080
		public static TableSchema.TableColumn DonGiaColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[4];
			}
		}

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06003D30 RID: 15664 RVA: 0x000ECEA4 File Offset: 0x000EB0A4
		public static TableSchema.TableColumn PhuThuColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[5];
			}
		}

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x06003D31 RID: 15665 RVA: 0x000ECEC8 File Offset: 0x000EB0C8
		public static TableSchema.TableColumn BnhanChitraColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[6];
			}
		}

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06003D32 RID: 15666 RVA: 0x000ECEEC File Offset: 0x000EB0EC
		public static TableSchema.TableColumn BhytChitraColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[7];
			}
		}

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06003D33 RID: 15667 RVA: 0x000ECF10 File Offset: 0x000EB110
		public static TableSchema.TableColumn PtramBhytColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[8];
			}
		}

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06003D34 RID: 15668 RVA: 0x000ECF34 File Offset: 0x000EB134
		public static TableSchema.TableColumn ChiDanColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[9];
			}
		}

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06003D35 RID: 15669 RVA: 0x000ECF58 File Offset: 0x000EB158
		public static TableSchema.TableColumn CachDungColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[10];
			}
		}

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06003D36 RID: 15670 RVA: 0x000ECF7C File Offset: 0x000EB17C
		public static TableSchema.TableColumn ChidanThemColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[11];
			}
		}

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x06003D37 RID: 15671 RVA: 0x000ECFA0 File Offset: 0x000EB1A0
		public static TableSchema.TableColumn SolanDungColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[12];
			}
		}

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x06003D38 RID: 15672 RVA: 0x000ECFC4 File Offset: 0x000EB1C4
		public static TableSchema.TableColumn SoluongDungColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[13];
			}
		}

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x06003D39 RID: 15673 RVA: 0x000ECFE8 File Offset: 0x000EB1E8
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[14];
			}
		}

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x06003D3A RID: 15674 RVA: 0x000ED00C File Offset: 0x000EB20C
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[15];
			}
		}

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06003D3B RID: 15675 RVA: 0x000ED030 File Offset: 0x000EB230
		public static TableSchema.TableColumn IdChitietdonthuocColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[16];
			}
		}

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06003D3C RID: 15676 RVA: 0x000ED054 File Offset: 0x000EB254
		public static TableSchema.TableColumn IdDonthuocColumn
		{
			get
			{
				return TXuatthuocTheodon.Schema.Columns[17];
			}
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x000ED078 File Offset: 0x000EB278
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06003D3E RID: 15678 RVA: 0x000ED090 File Offset: 0x000EB290
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x000ED0A8 File Offset: 0x000EB2A8
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x000ED0B0 File Offset: 0x000EB2B0
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x000ED0B9 File Offset: 0x000EB2B9
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x000ED0C2 File Offset: 0x000EB2C2
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000ED0CC File Offset: 0x000EB2CC
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000ED0E4 File Offset: 0x000EB2E4
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000ED0FC File Offset: 0x000EB2FC
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x000ED114 File Offset: 0x000EB314
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x000ED12C File Offset: 0x000EB32C
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x000ED144 File Offset: 0x000EB344
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x000ED15B File Offset: 0x000EB35B
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x000ED163 File Offset: 0x000EB363
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x000ED16B File Offset: 0x000EB36B
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x000ED174 File Offset: 0x000EB374
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x000ED18C File Offset: 0x000EB38C
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x000ED1A4 File Offset: 0x000EB3A4
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x000ED1BC File Offset: 0x000EB3BC
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x000ED1D3 File Offset: 0x000EB3D3
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x000ED1E0 File Offset: 0x000EB3E0
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06003D52 RID: 15698 RVA: 0x000ED1F8 File Offset: 0x000EB3F8
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x000ED210 File Offset: 0x000EB410
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x000ED228 File Offset: 0x000EB428
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06003D55 RID: 15701 RVA: 0x000ED240 File Offset: 0x000EB440
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06003D56 RID: 15702 RVA: 0x000ED258 File Offset: 0x000EB458
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06003D57 RID: 15703 RVA: 0x000ED264 File Offset: 0x000EB464
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x000ED27B File Offset: 0x000EB47B
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x000ED284 File Offset: 0x000EB484
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06003D5A RID: 15706 RVA: 0x000ED290 File Offset: 0x000EB490
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x000ED2A7 File Offset: 0x000EB4A7
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x000ED2AF File Offset: 0x000EB4AF
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x000ED2B7 File Offset: 0x000EB4B7
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x000ED2C0 File Offset: 0x000EB4C0
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x000ED2D7 File Offset: 0x000EB4D7
		void IRecordBase.set_IsLoaded(bool A_1)
		{
			base.IsLoaded = A_1;
		}

		// Token: 0x06003D60 RID: 15712 RVA: 0x000ED2E0 File Offset: 0x000EB4E0
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06003D61 RID: 15713 RVA: 0x000ED2F7 File Offset: 0x000EB4F7
		void IRecordBase.set_IsNew(bool A_1)
		{
			base.IsNew = A_1;
		}

		// Token: 0x06003D62 RID: 15714 RVA: 0x000ED300 File Offset: 0x000EB500
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06003D63 RID: 15715 RVA: 0x000ED318 File Offset: 0x000EB518
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06003D64 RID: 15716 RVA: 0x000ED330 File Offset: 0x000EB530
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x02000205 RID: 517
		public struct Columns
		{
			// Token: 0x04000AD3 RID: 2771
			public static string IdPhieu = "id_phieu";

			// Token: 0x04000AD4 RID: 2772
			public static string IdPhieuXuat = "id_phieu_xuat";

			// Token: 0x04000AD5 RID: 2773
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000AD6 RID: 2774
			public static string SoLuong = "so_luong";

			// Token: 0x04000AD7 RID: 2775
			public static string DonGia = "don_gia";

			// Token: 0x04000AD8 RID: 2776
			public static string PhuThu = "phu_thu";

			// Token: 0x04000AD9 RID: 2777
			public static string BnhanChitra = "bnhan_chitra";

			// Token: 0x04000ADA RID: 2778
			public static string BhytChitra = "bhyt_chitra";

			// Token: 0x04000ADB RID: 2779
			public static string PtramBhyt = "ptram_bhyt";

			// Token: 0x04000ADC RID: 2780
			public static string ChiDan = "chi_dan";

			// Token: 0x04000ADD RID: 2781
			public static string CachDung = "cach_dung";

			// Token: 0x04000ADE RID: 2782
			public static string ChidanThem = "chidan_them";

			// Token: 0x04000ADF RID: 2783
			public static string SolanDung = "solan_dung";

			// Token: 0x04000AE0 RID: 2784
			public static string SoluongDung = "soluong_dung";

			// Token: 0x04000AE1 RID: 2785
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000AE2 RID: 2786
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000AE3 RID: 2787
			public static string IdChitietdonthuoc = "id_chitietdonthuoc";

			// Token: 0x04000AE4 RID: 2788
			public static string IdDonthuoc = "id_donthuoc";
		}
	}
}
